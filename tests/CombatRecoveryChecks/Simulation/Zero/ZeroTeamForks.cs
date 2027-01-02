using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private sealed record TeamCase(LeaguePet[] A,LeaguePet[] B,int Seed,int Action,int Fallen=0);

    // Only the intervention differs. Keep panels, pre-action opponent policy and
    // natural-turn randomness identical. Never use a terminal value approximation.
    private void TeamForks(string scenarios,string networkFile,string output,int repeats)
    {
        var cases=JsonSerializer.Deserialize<TeamCase[]>(File.ReadAllText(scenarios))!;
        if(cases.Length==0 || repeats is <1 or >512 || File.Exists(output))
            throw new ArgumentException("Invalid trial size or existing output");
        networkFile=Path.GetFullPath(networkFile);
        var model=ReadExternal(Path.GetDirectoryName(networkFile)!,Path.GetFileNameWithoutExtension(networkFile));
        Vocabulary(model.Keys,model.Panels);
        string[] plans=["use","alternative","switch","useThenSwitch","useThenStay"];
        int lanes=checked(cases.Length*repeats*plans.Length);
        var scores=new int?[lanes];
        var moves=new int[lanes];
        var replies=new int[lanes];
        var second=new int?[lanes];
        IEnumerable<Leaf> Play(int lane)
        {
            int trial=lane/plans.Length,plan=lane%plans.Length;
            var item=cases[trial/repeats];
            int seed=unchecked(item.Seed+100000007*(trial%repeats));
            var start=MixedStart(item.A,item.B,item.Seed);
            if(item.Fallen!=0)start.MySpirits[item.Fallen-1].Hp=0;
            var live=new Frame(this,start,seed);
            if(live.Sim.PartialMoves.Length!=0 || !live.Sim.LegalActions(true).Contains(item.Action))
                throw new InvalidDataException($"Unmodeled or illegal case {trial/repeats}");
            var leaf=new Leaf{Engine=this,Position=live.Sim};
            var rng=new Random(seed);
            int turn=0;
            for(int step=0;step<LadderSteps && turn<LadderRounds;step++)
            {
                yield return leaf;
                var own=leaf.Result.A.OrderByDescending(x=>x.Prior).Select(x=>x.Move).ToArray();
                int a=own[0],b=leaf.Result.B.MaxBy(x=>x.Prior)!.Move;
                if(step==0)
                {
                    replies[lane]=b;
                    a=plan switch {
                        1=>own.First(x=>x!=item.Action),
                        2=>own.First(x=>x<0),
                        _=>item.Action
                    };
                    moves[lane]=a;
                }
                else if(step==1 && plan>=3)
                {
                    // A forced replacement is not voluntary retirement.
                    if(start.MyActiveIndex!=1 || live.Sim.State.MyActiveIndex!=1 ||
                       !own.Any(x=>x<0) || !own.Any(x=>x>0))yield break;
                    a=own.First(x=>plan==3?x<0:x>0);
                    second[lane]=a;
                }
                live.Play(a,b,ref turn,rng,catalog);
                if(live.Sim.Unresolved || live.Sim.AppliedPartial)yield break;
                if(Done(live.Sim.State,out int score))
                {
                    if(plan<3 || second[lane]!=null)scores[lane]=Math.Sign(score);
                    yield break;
                }
            }
        }
        var stats=BatchArena(networkFile,networkFile,this,lanes,Play);
        for(int i=0;i<lanes;i++)
            if(replies[i]!=replies[i-i%plans.Length])throw new InvalidDataException("Unpaired opening reply");
        using var stream=new FileStream(output,FileMode.CreateNew);
        JsonSerializer.Serialize(stream,new {plans,repeats,stats,scores,moves,replies,second,
            network=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(networkFile)))},Options);
    }
}

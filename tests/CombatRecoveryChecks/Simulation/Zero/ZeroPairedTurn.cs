using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    // Reproduce an arena loss, then intervene on just the first different decision.
    // Both arms of each pair use the candidate after that turn.
    private void PairedTurn(string report,string folder,string candidate,int game,int repeats)
    {
        var root=JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(report));
        var mine=root.GetProperty("mine").Deserialize<BagMember[]>()!;
        var teams=root.GetProperty("validation").Deserialize<LeaguePet[][]>()!;
        int i=game-1;
        if(i<0 || i>=teams.Length || repeats is <1 or >512)throw new ArgumentOutOfRangeException();
        int seed=331+100000+i;
        const int visits=128;
        var initial=new BagTrainer(catalog).Start(mine,teams[i],seed);
        var reference=new ZeroTrial(catalog);
        Network LoadInto(ZeroTrial engine,string name)
        {
            var (keys,net,panels)=ReadExternal(folder,name);
            engine.Vocabulary(keys,panels);
            return net;
        }
        var old=LoadInto(reference,"reference");
        var next=LoadInto(this,candidate);
        var common=new List<(int A,int B)>();
        int Key(int step,int trial=0)=>unchecked(seed*397+step*7919+trial*100003);
        int Decide(Frame probe,Frame actual,bool useOld,bool own,int key,int budget=visits)
        {
            var node=(useOld?reference:this).Search(probe,actual.Sim,actual.Sim.SimulatedTurns,
                null,useOld?old:next,budget,new Random(own?key:~key));
            return Choose(own?node.A:node.B);
        }
        void Apply(Frame actual,int a,int b,Random env)
        {
            int turn=actual.Sim.SimulatedTurns;
            actual.Play(a,b,ref turn,env,catalog);
            if(actual.Sim.Unresolved || actual.Sim.AppliedPartial)throw new InvalidDataException("incomplete simulation");
        }
        var original=new Frame(this,initial);
        var search=new Frame(this,initial);
        var draws=new Random(seed);
        int before,after,reply;
        while(true)
        {
            int key=Key(common.Count);
            before=Decide(search,original,true,true,key);
            after=Decide(search,original,false,true,key);
            reply=Decide(search,original,true,false,key);
            if(before!=after)break;
            common.Add((before,reply));
            Apply(original,before,reply,draws);
            if(Done(original.Sim.State,out _) || common.Count>=LadderSteps || original.Sim.SimulatedTurns>=LadderRounds)
                throw new InvalidDataException("no differing choice");
        }
        var state=original.Sim.State;
        string Name(int action,bool own=true)=>TwoPlyBattleSearch.Name(action,state,own,catalog);
        string Pet(SpiritState p)=>catalog.Spirit(p.Id)!.Name+" "+p.Hp+"/"+p.MaxHp;
        var pivot=new {game,decision=common.Count+1,turn=original.Sim.SimulatedTurns+1,
            mine=Pet(state.MyActive!),enemy=Pet(state.RivalActive!),reference=Name(before),
            candidateMove=Name(after),opponent=Name(reply),
            deepReference=Name(Decide(search,original,true,true,Key(common.Count),DefaultVisits)),
            deepCandidate=Name(Decide(search,original,false,true,Key(common.Count),DefaultVisits))};
        Console.WriteLine(JsonSerializer.Serialize(pivot,Options));

        int Finish(int forced,int trial,bool continueOld=false)
        {
            var actual=new Frame(this,initial);
            var probe=new Frame(this,initial);
            var env=new Random(seed);
            foreach(var (a,b) in common)Apply(actual,a,b,env);
            if(trial!=0)env=new Random(unchecked(seed+trial*7919));
            for(int step=common.Count;step<LadderSteps && actual.Sim.SimulatedTurns<LadderRounds;step++)
            {
                int key=Key(step,trial);
                int a=step==common.Count?forced:Decide(probe,actual,continueOld,true,key);
                int b=step==common.Count?reply:Decide(probe,actual,true,false,key);
                Apply(actual,a,b,env);
                if(Done(actual.Sim.State,out int score))return score switch {1=>0,-1=>1,_=>2};
            }
            return 3;
        }
        int Expected(string name)=>JsonSerializer.Deserialize<JsonElement>(
            File.ReadAllText(Path.Combine(folder,name+".arena.json"))).GetProperty("outcomes")[i].GetInt32();
        int baseline=Finish(before,0,true),observed=Finish(after,0);
        if(baseline!=Expected("reference") || observed!=Expected(candidate))
            throw new InvalidDataException("mismatch with saved game");
        int intervention=Finish(before,0);
        Console.WriteLine($"original {baseline}/{observed}, single change {intervention}");
        var aScores=new int[repeats];
        var bScores=new int[repeats];
        Parallel.For(0,2*repeats,new ParallelOptions{MaxDegreeOfParallelism=6},j=>{
            int t=j/2;
            if(j%2==0)aScores[t]=Finish(before,t+1);
            else bScores[t]=Finish(after,t+1);
        });
        int[] Score(int[] a)=>Enumerable.Range(0,4).Select(k=>a.Count(x=>x==k)).ToArray();
        var scores=new {referenceMove=Score(aScores),candidateMove=Score(bScores),
            onlyReferenceWins=aScores.Where((x,t)=>x==0 && bScores[t]!=0).Count(),
            onlyCandidateWins=bScores.Where((x,t)=>x==0 && aScores[t]!=0).Count()};
        Console.WriteLine(JsonSerializer.Serialize(scores,Options));
        var result=new {candidate,seed,visits,pivot,baseline,observed,intervention,scores,aScores,bScores};
        File.WriteAllText(Path.Combine(folder,$"turn-{game}-{candidate}-{repeats}.json"),JsonSerializer.Serialize(result,Options));
    }
}

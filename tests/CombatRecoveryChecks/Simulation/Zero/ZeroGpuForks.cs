using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private sealed record Fork(GpuStart Game, int[][] Prefix, int Row, bool Mine, int Reply,
        int[] Moves, int[] Keys, int Seed, int?[] Outcomes);

    // Take one decision per completed training game. Condition both alternatives
    // on the same simultaneous reply. Neither player sees the other's future moves.
    private void GpuForks(string dir,int repeats,int visits,bool uncertainty=false)
    {
        if(repeats is <2 or >64 || visits is <1 or >256)throw new ArgumentOutOfRangeException();
        var model=ReadExternal(dir,"parent");
        Vocabulary(model.Keys,model.Panels);
        string network=Path.Combine(dir,"parent.net"), path=Path.Combine(dir,"play");
        string starts=Path.Combine(path,"starts.json"), output=Path.Combine(path,"forks.json");
        if(File.Exists(output))throw new IOException("forks already evaluated");
        static string Hash(string file)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file)));
        string parent=Hash(network), source=Hash(starts);
        var meta=JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(starts));
        if(!meta.GetProperty("ordinaryOnly").GetBoolean() || !meta.GetProperty("keys").Deserialize<int[]>()!.SequenceEqual(ids))
            throw new InvalidDataException("invalid training vocabulary");
        var games=meta.GetProperty("starts").Deserialize<GpuStart[]>()!;
        var forks=new List<Fork>();
        int size=Width+TeamWidth, stride=size+Actions+1;
        foreach(var game in games)
        {
            var record=JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(Path.Combine(path,$"game-{game.i:D4}.json")));
            if(record.GetProperty("result").ValueKind==JsonValueKind.Null)continue;
            var steps=record.GetProperty("steps").Deserialize<int[][]>()!;
            var rng=new Random(unchecked(game.seed*37+130009));
            int count=record.GetProperty("choices").GetArrayLength();
            // Offline only. Reservoir sampling over the whole trajectory gives
            // uncertain decisions more trials without using the game's winner.
            int row=uncertainty ? -1 : (game.i%3) switch {0=>rng.Next(Math.Min(2,count)),1=>rng.Next(Math.Min(20,count)),_=>rng.Next(count)};
            var data=new float[stride];
            using(var input=File.OpenRead(Path.Combine(path,$"turns-{game.i:D4}.bin.gz")))
            using(var gzip=new GZipStream(input,CompressionMode.Decompress))
            {
                var sample=new float[stride];
                double total=0;
                for(int j=0;j<(uncertainty?count:row+1);j++)
                {
                    gzip.ReadExactly(MemoryMarshal.AsBytes(sample.AsSpan()));
                    if(!uncertainty){if(j==row)data=sample;continue;}
                    double weight=1;
                    foreach(float p in sample.AsSpan(size,Actions))if(p>0)weight-=p*p;
                    weight=Math.Max(0,weight)+1d/meta.GetProperty("visits").GetInt32();
                    total+=weight;
                    if(rng.NextDouble()*total<weight){row=j;sample.CopyTo(data,0);}
                }
            }
            var initial=RestoreGpuStart(game);
            var replay=new Frame(this,initial);
            var draws=new Random(game.seed);
            int index=0,turn=0;
            bool found=false;
            for(int step=0;step<steps.Length && !found;step++)
            {
                foreach(bool mine in new[]{true,false})
                {
                    int[] legal=replay.Sim.LegalActions(mine);
                    if(legal.Length<2 || index++!=row)continue;
                    var state=replay.Sim.State;
                    var check=new float[size];
                    Encode(state,mine,check,simulation:replay.Sim);
                    EncodeTeams(state,mine,check.AsSpan(Width));
                    if(!check.AsSpan().SequenceEqual(data.AsSpan(0,size)))
                        throw new InvalidDataException($"fork diverged from training row {game.i}/{row}");
                    var arms=PolicyArms(state,mine,legal,new float[Actions]);
                    var chosen=arms.Single(x=>x.Move==steps[step][mine?0:1]);
                    var alternatives=arms.Where(x=>x.Move!=chosen.Move).ToArray();
                    // A zero-visit switch or skill can still win. Sample all legal
                    // alternatives, with more evidence for frequently visited moves.
                    var other=uncertainty ? alternatives.MinBy(x=>-Math.Log(1-rng.NextDouble())/
                        (data[size+x.Key]+1d/meta.GetProperty("visits").GetInt32()))! :
                        alternatives.MaxBy(x=>data[size+x.Key])!;
                    if(data[size+chosen.Key]<0 || data[size+other.Key]<0 || other.Key==chosen.Key)
                        throw new InvalidDataException("invalid fork actions");
                    forks.Add(new(game,steps[..step],row,mine,steps[step][mine?1:0],
                        [chosen.Move,other.Move],[chosen.Key,other.Key],rng.Next(),new int?[2*repeats]));
                    found=true;
                    break;
                }
                if(!found)replay.Play(steps[step][0],steps[step][1],ref turn,draws,catalog);
            }
            if(!found)throw new InvalidDataException("missing decision row");
        }
        int complete=0;
        IEnumerable<Leaf> Play(int lane)
        {
            var fork=forks[lane/(2*repeats)];
            int index=lane%(2*repeats),seed=unchecked(fork.Seed+7919*(index/2));
            var g=fork.Game;
            var initial=RestoreGpuStart(g);
            var live=new Frame(this,initial);
            var probe=new Frame(this,initial);
            var draws=new Random(g.seed);
            int turn=0;
            foreach(var pair in fork.Prefix)live.Play(pair[0],pair[1],ref turn,draws,catalog);
            var env=new Random(seed);
            var leaf=new Leaf();
            for(int step=fork.Prefix.Length;step<LadderSteps && turn<LadderRounds;step++)
            {
                int a,b;
                if(step==fork.Prefix.Length)
                {
                    int move=fork.Moves[index%2];
                    a=fork.Mine?move:fork.Reply;
                    b=fork.Mine?fork.Reply:move;
                }
                else
                {
                    using var search=SearchCuda(leaf,probe,live.Sim,true,visits,
                        new Random(unchecked(seed*397+step*7919))).GetEnumerator();
                    if(!search.MoveNext())throw new InvalidDataException("missing root");
                    yield return search.Current;
                    var root=leaf.Result;
                    while(search.MoveNext())yield return search.Current;
                    a=Choose(root.A);
                    b=Choose(root.B);
                }
                live.Play(a,b,ref turn,env,catalog);
                if(live.Sim.Unresolved || live.Sim.AppliedPartial)throw new InvalidDataException("incomplete fork");
                if(Done(live.Sim.State,out int score))
                {
                    fork.Outcomes[index]=fork.Mine?score:-score;
                    break;
                }
            }
            if(Interlocked.Increment(ref complete)%512==0)Console.WriteLine($"CUDA forks {complete}/{forks.Count*2*repeats}");
        }
        var cuda=BatchArena(network,network,this,checked(forks.Count*2*repeats),Play);
        if(parent!=Hash(network) || source!=Hash(starts))throw new InvalidDataException("fork inputs changed");
        using var dest=new FileStream(output,FileMode.CreateNew);
        JsonSerializer.Serialize(dest,new {parent,source,repeats,visits,cuda,uncertainty,
            cases=forks.Select(x=>new {x.Game.i,x.Row,x.Mine,step=x.Prefix.Length,x.Reply,x.Keys,x.Moves,x.Seed,x.Outcomes})},Options);
    }
}

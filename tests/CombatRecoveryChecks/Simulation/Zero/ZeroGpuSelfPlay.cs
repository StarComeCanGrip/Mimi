using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private sealed record GpuStart(int i, LeaguePet[] a, LeaguePet[] b, int seed);

    private void GpuSelfPlay(string folder,int seed,int games,bool compareLoadouts,int visits)
    {
        if(games<1)
            throw new ArgumentOutOfRangeException(nameof(games));

        if(visits is <1 or >DefaultVisits)throw new ArgumentOutOfRangeException(nameof(visits));
        var (keys,_,panels)=ReadExternal(folder,"parent");
        Vocabulary(keys,panels);
        var known=keys.ToHashSet();
        var loadouts=JsonSerializer.Deserialize<LeaguePet[]>(
            File.ReadAllText(Path.Combine(folder,"builds.json")))!;
        if(loadouts.Any(p=>!known.Contains(-(int)p.Id) || p.Moves.Any(m=>!known.Contains(m))))
            throw new InvalidDataException("CUDA self-play loadout is absent from the parent vocabulary");
        var species=loadouts.GroupBy(p=>p.Id).ToDictionary(g=>g.Key,g=>g.ToArray());
        if(species.Count<6 || species.Count!=keys.Skip(2).Count(k=>k<0))
            throw new InvalidDataException("CUDA self-play roster does not match the parent vocabulary");

        var orderedSpecies=species.Keys.Order().ToArray();
        var names=orderedSpecies.ToDictionary(id=>id,id=>catalog.Spirit(id)!.Name);
        var conflicts=BagLeague.DefaultGroups.Split('\n')
            .Select(line=>line.Split(' ',StringSplitOptions.RemoveEmptyEntries).ToHashSet()).ToArray();
        bool Compat(uint left,uint right)=>left!=right &&
            !conflicts.Any(group=>group.Contains(names[left]) && group.Contains(names[right]));

        var rosterRng=new Random(seed);
        var rotation=orderedSpecies.ToArray();
        rosterRng.Shuffle(rotation.AsSpan());
        var variants=species.ToDictionary(g=>g.Key,g=>g.Value.ToArray());
        foreach(var list in variants.Values)rosterRng.Shuffle(list.AsSpan());
        var leadVisits=orderedSpecies.ToDictionary(id=>id,_=>0);
        var usedTeams=new HashSet<string>();
        LeaguePet[] Draw(uint lead)
        {
            var options=orderedSpecies.Where(id=>Compat(id,lead)).ToArray();
            var list=variants[lead];
            var leadPet=list[leadVisits[lead]++%list.Length];
            for(int attempt=0;attempt<10000;attempt++)
            {
                rosterRng.Shuffle(options.AsSpan());
                var lineup=new List<uint>(6){lead};
                foreach(uint id in options)
                {
                    if(!lineup.All(other=>Compat(id,other)))continue;
                    lineup.Add(id);
                    if(lineup.Count==6)break;
                }
                if(lineup.Count!=6 || !usedTeams.Add(string.Join(",",lineup.Order())))continue;
                return [leadPet,..lineup.Skip(1).Select(id=>variants[id][rosterRng.Next(variants[id].Length)])];
            }
            throw new InvalidDataException($"Could not draw a distinct lineup for species {lead}");
        }

        // Pairing adjacent elements of a fixed rotation repeats the same opponents
        // every cycle. Change the offset after each sweep of both lead seats.
        int opening=0;
        var pairedWith=new Dictionary<int,int>();
        var changes=orderedSpecies.ToDictionary(id=>id,_=>0);
        GpuStart[] Starts(int offset,int count,bool training=false)
        {
            var starts=new GpuStart[count];
            for(int j=0;j<count;j++)
            {
                int i=offset+j;
                if(training && compareLoadouts && j%6==5)
                {
                    var original=starts[j-1];
                    var team=original.a.Concat(original.b).ToArray();
                    var candidates=Enumerable.Range(0,team.Length).Where(k=>variants[team[k].Id].Length>1).ToArray();
                    if(candidates.Length>0)
                    {
                        // Same builds, environment and initial search RNG. Change one
                        // loadout only, keeping both games' policy and outcome targets.
                        rosterRng.Shuffle(candidates);
                        int slot=candidates.MinBy(k=>changes[team[k].Id]);
                        var current=team[slot];
                        var alternatives=variants[current.Id].Where(p=>p!=current).ToArray();
                        team[slot]=alternatives[rosterRng.Next(alternatives.Length)];
                        changes[current.Id]++;
                        pairedWith.Add(i,original.i);
                        starts[j]=new(i,team[..6],team[6..],original.seed);
                        continue;
                    }
                }
                int n=rotation.Length, shift=1+opening/n%(n-1);
                var left=Draw(rotation[opening%n]);
                var right=Draw(rotation[(opening%n+shift)%n]);
                opening++;
                starts[j]=new(i,left,right,rosterRng.Next());
            }
            return starts;
        }
        void WriteStarts(string dir,GpuStart[] starts,bool training=false)
        {
            Directory.CreateDirectory(dir);
            using var output=new FileStream(Path.Combine(dir,"starts.json"),FileMode.CreateNew);
            JsonSerializer.Serialize(output,new
            {
                keys,visits,continuation=0,repeats=0,unified=true,league=false,
                backend="cuda",ordinaryOnly=true,seed,starts,pairedWith=training?pairedWith:new Dictionary<int,int>()
            },Options);
        }

        string playFolder=Path.Combine(folder,"play");
        var playStarts=Starts(0,games,true);
        var heldStarts=Starts(games,species.Count);
        var verifyStarts=Starts(games+species.Count,species.Count);
        WriteStarts(playFolder,playStarts,true);
        WriteStarts(Path.Combine(folder,"held"),heldStarts);
        WriteStarts(Path.Combine(folder,"verify","held"),verifyStarts);

        int complete=0,finished=0;
        long decisions=0;
        IEnumerable<Leaf> Play(int index)
        {
            var game=playStarts[index];
            var initial=MixedStart(game.a,game.b,game.seed);
            var live=new Frame(this,initial);
            var probe=new Frame(this,initial);
            if(live.Sim.PartialMoves.Length!=0)
                throw new InvalidDataException("CUDA self-play roster contains partial moves");

            var environment=new Random(game.seed);
            var explore=new Random(unchecked(game.seed+3));
            var leaf=new Leaf();
            var samples=new List<(float[] Row,int Side)>();
            var choices=new List<int>();
            var steps=new List<int[]>();
            int? result=null;
            for(int step=0;step<190 && live.Sim.SimulatedTurns<150;step++)
            {
                int turn=live.Sim.SimulatedTurns;
                var rng=new Random(unchecked(game.seed+step*7919));
                using var search=SearchCuda(leaf,probe,live.Sim,true,visits,rng).GetEnumerator();
                if(!search.MoveNext())
                    throw new InvalidDataException("CUDA search did not request the starting position");
                yield return search.Current;
                var root=leaf.Result;
                AddSelfPlayNoise(root.A,rng);
                AddSelfPlayNoise(root.B,rng);
                while(search.MoveNext())yield return search.Current;

                var noise=turn<12 || explore.NextDouble()<.15?explore:null;
                int a=Choose(root.A,noise),b=Choose(root.B,noise);
                // Keep sampled choices aligned with decision rows. Greedy and
                // forced actions give no randomized evidence about alternatives.
                void Record(Arm[] arms,bool mine,int move)
                {
                    if(arms.Length<2)return;
                    RecordSelfPlayActions(live.Sim,arms,mine,visits,samples);
                    choices.Add(noise==null?-1:arms.Single(x=>x.Move==move).Key);
                }
                Record(root.A,true,a);
                Record(root.B,false,b);
                steps.Add([a,b]);
                live.Play(a,b,ref turn,environment,catalog);
                if(live.Sim.Unresolved || live.Sim.AppliedPartial)
                    throw new InvalidDataException($"CUDA self-play reached an incomplete turn {game.i}/{step} moves {a},{b} partial {string.Join(',',live.Sim.PartialMoves)}");
                if(Done(live.Sim.State,out int score)){result=score;break;}
            }

            if(result.HasValue && samples.Count!=0)
            {
                using var output=new FileStream(Path.Combine(playFolder,$"turns-{game.i:D4}.bin.gz"),FileMode.CreateNew);
                using var zip=new GZipStream(output,CompressionLevel.Fastest);
                WriteSelfPlaySamples(zip,samples,result.Value);
                Interlocked.Add(ref decisions,samples.Count);
                Interlocked.Increment(ref finished);
            }
            else result=null;

            using(var output=new FileStream(Path.Combine(playFolder,$"game-{game.i:D4}.json"),FileMode.CreateNew))
                JsonSerializer.Serialize(output,new {game.i,vsLive=false,steps,result,choices,rows=Array.Empty<object>()},Options);
            int done=Interlocked.Increment(ref complete);
            if(done%12==0 || done==games)Console.WriteLine($"CUDA self-play {done}/{games}");
        }

        string network=Path.Combine(folder,"parent.net");
        var cuda=BatchArena(network,network,this,games,Play);
        using var proof=new FileStream(Path.Combine(playFolder,"cuda.json"),FileMode.CreateNew);
        JsonSerializer.Serialize(proof,new {backend="cuda",ordinaryOnly=true,seed,games,finished,decisions,visits,cuda},Options);
    }

    private static void AddSelfPlayNoise(Arm[] arms,Random rng)
    {
        if(arms.Length<2)return;
        Span<double> noise=stackalloc double[arms.Length];
        double total=0;
        for(int i=0;i<arms.Length;i++)total+=noise[i]=-Math.Log(1-rng.NextDouble());
        if(total<=0)return;
        for(int i=0;i<arms.Length;i++)arms[i].Prior=.75*arms[i].Prior+.25*noise[i]/total;
    }

    private void RecordSelfPlayActions(BattleSimulation sim,Arm[] arms,bool mine,int visits,
        List<(float[] Row,int Side)> samples)
    {
        if(arms.Length<2)return;
        int width=Width+TeamWidth;
        var row=new float[width+Actions+1];
        Encode(sim.State,mine,row,simulation:sim);
        EncodeTeams(sim.State,mine,row.AsSpan(Width,TeamWidth));
        row.AsSpan(width,Actions).Fill(-1);
        foreach(var arm in arms)
        {
            if(arm.Key<=0 || row[width+arm.Key]>=0)
                throw new InvalidDataException("CUDA self-play encountered an illegal or duplicate label");
            row[width+arm.Key]=(float)arm.Visits/visits;
        }
        samples.Add((row,mine?1:-1));
    }

    private static void WriteSelfPlaySamples(Stream output,List<(float[] Row,int Side)> samples,int score)
    {
        foreach(var (row,side) in samples)
        {
            row[^1]=side*score;
            output.Write(MemoryMarshal.AsBytes(row.AsSpan()));
        }
    }
}

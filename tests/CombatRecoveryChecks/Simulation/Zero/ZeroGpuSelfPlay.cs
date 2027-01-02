using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private sealed record GpuStart(int i, LeaguePet[] a, LeaguePet[] b, int seed,
        [property: JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] bool lightSnowBelow20=false);

    private BattleState RestoreGpuStart(GpuStart game) =>
        MixedStart(game.a,game.b,game.seed,game.lightSnowBelow20);

    private void GpuSelfPlay(string folder,int seed,int games,bool compareLoadouts,int visits,bool adaptive=false,
        bool policyOnly=false,double temperature=1,bool startsOnly=false,bool sharedTypes=false,bool league=false)
    {
        if(!(temperature>=.1 && temperature<=2))throw new ArgumentOutOfRangeException(nameof(temperature));
        double? samplingTemperature=policyOnly?temperature:null;
        if(games<1)
            throw new ArgumentOutOfRangeException(nameof(games));

        if(policyOnly?visits!=0:visits is <1 or >DefaultVisits)
            throw new ArgumentOutOfRangeException(nameof(visits));
        if(policyOnly && adaptive)throw new ArgumentException("Policy-only self-play cannot use adaptive search",nameof(adaptive));
        var (keys,_,panels)=ReadExternal(folder,"parent");
        Vocabulary(keys,panels);
        var rivalEngine=this;
        string network=Path.Combine(folder,"parent.net");
        string opponent=network;
        string? rivalHash=null;
        if(league)
        {
            if(!policyOnly || startsOnly || compareLoadouts)throw new ArgumentException("league requires policy sampling");
            var frozen=ReadExternal(folder,"opponent");
            if(frozen.Panels!=panels || !frozen.Keys.All(keys.Contains))throw new InvalidDataException("opponent vocabulary");
            rivalEngine=new ZeroTrial(catalog);
            rivalEngine.Vocabulary(frozen.Keys,panels);
            opponent=Path.Combine(folder,"opponent.net");
            rivalHash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(opponent)));
        }
        var known=keys.ToHashSet();
        var loadouts=ReadTrainingLoadouts(folder);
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
        var types=orderedSpecies.ToDictionary(id=>id,id=>catalog.Spirit(id)!.Features.Where(t=>t>0).ToHashSet());
        LeaguePet[] Draw(uint lead,bool related)
        {
            var options=orderedSpecies.Where(id=>Compat(id,lead)).ToArray();
            var list=variants[lead];
            var leadPet=list[leadVisits[lead]++%list.Length];
            for(int attempt=0;attempt<10000;attempt++)
            {
                rosterRng.Shuffle(options.AsSpan());
                var lineup=new List<uint>(6){lead};
                // Half of training games try two same-type partners, for every lead in the
                // same rotation. No species, move or reward weights. Held games stay random.
                if(related && attempt<64)
                {
                    foreach(uint id in options)
                    {
                        if(!types[lead].Overlaps(types[id]) || !lineup.All(other=>Compat(id,other)))continue;
                        lineup.Add(id);
                        if(lineup.Count==3)break;
                    }
                }
                foreach(uint id in options)
                {
                    if(!lineup.All(other=>Compat(id,other)))continue;
                    lineup.Add(id);
                    if(lineup.Count==6)break;
                }
                if(lineup.Count!=6 || !usedTeams.Add(string.Join(",",lineup.Order())))continue;
                if(related)
                {
                    var bench=lineup.GetRange(1,5).ToArray();
                    rosterRng.Shuffle(bench);
                    lineup=[lead,..bench];
                }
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
                        starts[j]=new(i,team[..6],team[6..],original.seed,original.lightSnowBelow20);
                        continue;
                    }
                }
                int n=rotation.Length, shift=1+opening/n%(n-1);
                bool related=training && sharedTypes && (opening/n)%2==1;
                var left=Draw(rotation[opening%n],related);
                var right=Draw(rotation[(opening%n+shift)%n],related);
                opening++;
                starts[j]=new(i,left,right,rosterRng.Next(),training);
            }
            return starts;
        }
        var runOptions=new JsonSerializerOptions(Options){DefaultIgnoreCondition=JsonIgnoreCondition.WhenWritingNull};
        void WriteStarts(string dir,GpuStart[] starts,bool training=false)
        {
            Directory.CreateDirectory(dir);
            using var output=new FileStream(Path.Combine(dir,"starts.json"),FileMode.CreateNew);
            JsonSerializer.Serialize(output,new
            {
                keys,visits,continuation=0,repeats=0,unified=true,league=training && league,
                opponentHash=training?rivalHash:null,
                backend="cuda",ordinaryOnly=true,seed,starts,pairedWith=training?pairedWith:new Dictionary<int,int>(),
                adaptive=training && adaptive?true:(bool?)null,policyOnly=training && policyOnly?true:(bool?)null,
                temperature=training?samplingTemperature:null, useStartSeed=startsOnly?true:(bool?)null,
                sharedTypes=training && sharedTypes?true:(bool?)null
            },runOptions);
        }

        if(startsOnly)
        {
            WriteStarts(Path.Combine(folder,"held"),Starts(0,games));
            return;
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
        var endings=new int[Enum.GetValues<BattleEndReason>().Length];
        var searchStats=adaptive?new (int Positions,int MinVisits,int MaxVisits,long TotalVisits,int Deepened)[games]:null;
        IEnumerable<Leaf> Play(int index)
        {
            var game=playStarts[index];
            // Both seats learn in mirror games. In sparring games only the learner
            // supplies PPO rows. Alternate seats independently of the combat RNG.
            bool spar=league && index%4>=2;
            bool learnerLeft=index%2==0;
            bool scripted=spar && index%16>=14;
            var initial=RestoreGpuStart(game);
            var live=new Frame(this,initial);
            var probe=policyOnly?null:new Frame(this,initial);
            if(live.Sim.PartialMoves.Length!=0)
                throw new InvalidDataException("CUDA self-play roster contains partial moves");

            var environment=new Random(game.seed);
            var explore=new Random(unchecked(game.seed+3));
            var leaf=new Leaf();
            var samples=new List<(float[] Row,int Side)>();
            var choices=new List<int>();
            var decisionsAt=new List<int[]>();
            var responses=new List<int[]>();
            var steps=new List<int[]>();
            int minVisits=int.MaxValue,maxVisits=0,deepened=0;
            long totalVisits=0;
            int? result=null;
            BattleEndReason reason=BattleEndReason.Playing;
            for(int step=0;step<LadderSteps && live.Sim.SimulatedTurns<LadderRounds;step++)
            {
                int turn=live.Sim.SimulatedTurns;
                Node root;
                if(policyOnly)
                {
                    leaf.Engine=spar && !learnerLeft?rivalEngine:this;
                    leaf.RightEngine=spar && learnerLeft?rivalEngine:this;
                    leaf.Position=live.Sim;
                    yield return leaf;
                    root=leaf.Result;
                    if(temperature!=1)
                    {
                        if(!spar || learnerLeft)Temper(root.A,temperature);
                        if(!spar || !learnerLeft)Temper(root.B,temperature);
                    }
                }
                else
                {
                    var rng=new Random(unchecked(game.seed+step*7919));
                    using var search=SearchCuda(leaf,probe!,live.Sim,true,visits,rng,adaptive:adaptive,both:adaptive).GetEnumerator();
                    if(!search.MoveNext())
                        throw new InvalidDataException("CUDA search did not request the starting position");
                    yield return search.Current;
                    root=leaf.Result;
                    AddSelfPlayNoise(root.A,rng);
                    AddSelfPlayNoise(root.B,rng);
                    while(search.MoveNext())yield return search.Current;
                }

                int actualVisits=root.Visits;
                if(adaptive)
                {
                    if(actualVisits<visits || actualVisits>4*visits)
                        throw new InvalidDataException($"CUDA self-play completed {actualVisits} visits at {game.i}/{step}");
                    minVisits=Math.Min(minVisits,actualVisits);
                    maxVisits=Math.Max(maxVisits,actualVisits);
                    totalVisits+=actualVisits;
                    if(actualVisits>visits)deepened++;
                }

                var noise=!policyOnly && (turn<12 || explore.NextDouble()<.15)?explore:null;
                int Decide(Arm[] arms,bool left)
                {
                    if(!policyOnly)return Choose(arms,noise);
                    if(!spar || learnerLeft==left)return SamplePolicy(arms,explore);
                    // Training opponents only. Alternate speed and power pressure,
                    // using the frozen policy to break ties or choose replacements.
                    if(scripted)
                    {
                        bool speed=(index/16)%2==0;
                        var moves=arms.Where(a=>a.Move>0 && catalog.Skill((uint)a.Move)?.DamageType is 1 or 2);
                        var pick=moves.OrderByDescending(a=>speed?(int)catalog.Skill((uint)a.Move)!.Speed:
                            int.TryParse(catalog.Skill((uint)a.Move)!.Power,out int power)?power:0)
                            .ThenByDescending(a=>a.Prior).FirstOrDefault();
                        if(pick!=null)return pick.Move;
                    }
                    return arms.MaxBy(a=>a.Prior)!.Move;
                }
                int a=Decide(root.A,true),b=Decide(root.B,false);
                // Slots are labels only. Do not train on forced replacements or single legal replies.
                int Response(bool left,int move,Arm[] arms)
                {
                    var s=live.Sim.State;
                    if(s.MyActive!.Died || s.RivalActive!.Died || arms.Length<2 || move==0)return -1;
                    if(move<0)return 4-move-1;
                    return Array.IndexOf((left?s.MyActive:s.RivalActive).SkillIds,(ushort)move);
                }
                responses.Add([Response(true,a,root.A),Response(false,b,root.B)]);
                // Keep sampled choices aligned with decision rows. Greedy and
                // forced actions give no randomized evidence about alternatives.
                void Record(Arm[] arms,bool mine,int move)
                {
                    if(arms.Length<2 || spar && mine!=learnerLeft)return;
                    RecordSelfPlayActions(live.Sim,arms,mine,actualVisits,samples);
                    decisionsAt.Add([step,mine?0:1]);
                    choices.Add(policyOnly || noise!=null?arms.Single(x=>x.Move==move).Key:-1);
                }
                Record(root.A,true,a);
                Record(root.B,false,b);
                steps.Add([a,b]);
                live.Play(a,b,ref turn,environment,catalog);
                if(live.Sim.Unresolved || live.Sim.AppliedPartial)
                    throw new InvalidDataException($"CUDA self-play reached an incomplete turn {game.i}/{step} moves {a},{b} partial {string.Join(',',live.Sim.PartialMoves)}");
                if(BattleResultRules.Resolve(live.Sim.State,out int score,out reason)){result=score;break;}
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

            Interlocked.Increment(ref endings[(int)reason]);
            using(var output=new FileStream(Path.Combine(playFolder,$"game-{game.i:D4}.json"),FileMode.CreateNew))
                JsonSerializer.Serialize(output,new {game.i,vsLive=spar,scripted,learnerLeft,steps,result,choices,decisionsAt,responses,rows=Array.Empty<object>(),
                    endReason=reason.ToString(),rounds=live.Sim.State.Round},Options);
            if(searchStats!=null)searchStats[index]=(steps.Count,minVisits,maxVisits,totalVisits,deepened);
            int done=Interlocked.Increment(ref complete);
            if(done%12==0 || done==games)Console.WriteLine($"CUDA self-play {done}/{games}");
        }

        var cuda=BatchArena(network,opponent,rivalEngine,games,Play);
        var summary=searchStats==null?null:new
        {
            positions=searchStats.Sum(x=>(long)x.Positions),
            minVisits=searchStats.Min(x=>x.MinVisits),maxVisits=searchStats.Max(x=>x.MaxVisits),
            totalVisits=searchStats.Sum(x=>x.TotalVisits),deepened=searchStats.Sum(x=>(long)x.Deepened)
        };
        using var proof=new FileStream(Path.Combine(playFolder,"cuda.json"),FileMode.CreateNew);
        JsonSerializer.Serialize(proof,new {backend="cuda",roundLimit=LadderRounds,adjudication=BattleResultRules.Protocol,
            endings=Enum.GetValues<BattleEndReason>().ToDictionary(k=>k.ToString(),k=>endings[(int)k]),
            ordinaryOnly=true,seed,games,finished,decisions,visits,cuda,league,opponentHash=rivalHash,
            adaptive=adaptive?true:(bool?)null,search=summary,policyOnly=policyOnly?true:(bool?)null,temperature=samplingTemperature},runOptions);
    }

    private static void Temper(Arm[] arms,double temperature)
    {
        double sum=0;
        foreach(var arm in arms)sum+=arm.Prior=Math.Pow(arm.Prior,1/temperature);
        foreach(var arm in arms)arm.Prior/=sum;
    }

    private static int SamplePolicy(Arm[] arms,Random rng)
    {
        if(arms.Length==1)return arms[0].Move;
        double draw=rng.NextDouble()*arms.Sum(a=>a.Prior);
        foreach(var arm in arms)
            if((draw-=arm.Prior)<0)return arm.Move;
        return arms.Last(a=>a.Prior>0).Move;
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
        int recorded=0;
        foreach(var arm in arms)
        {
            if(arm.Key<=0 || row[width+arm.Key]>=0)
                throw new InvalidDataException("CUDA self-play encountered an illegal or duplicate label");
            row[width+arm.Key]=visits==0?(float)arm.Prior:(float)arm.Visits/visits;
            recorded+=arm.Visits;
        }
        if(recorded!=visits)throw new InvalidDataException("CUDA self-play action visits differ from root visits");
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

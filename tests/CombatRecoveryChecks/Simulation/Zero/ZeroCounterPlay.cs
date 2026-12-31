using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    // Swap only the policies. Both matches share teams, initial panels and seeds.
    private void CounterArena(string report,string held,string folder,string challenger="paired",string defender="ordinary",int visits=64,bool gpu=true,bool compareReplies=false)
    {
        if(visits is <1 or >DefaultVisits)throw new ArgumentOutOfRangeException(nameof(visits));
        bool mixed=report.Length==0;
        BagMember[] template=mixed?[]:JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(report))
            .GetProperty("mine").Deserialize<BagMember[]>()!;
        string HashFile(string path)=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(path)));
        string Hash(string id)=>HashFile(Path.Combine(folder,id+".net"));
        string openings=Path.Combine(held,"starts.json");
        string startsHash=HashFile(openings);
        var starts=JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(openings))
            .GetProperty("starts").EnumerateArray().ToArray();
        var (keys,paired,panels)=ReadExternal(folder,challenger);
        var (other,ordinary,samePanels)=ReadExternal(folder,defender);
        string challengerHash=Hash(challenger),defenderHash=Hash(defender);
        if(panels!=samePanels || !other.All(keys.Contains))throw new InvalidDataException("vocabulary mismatch");
        Vocabulary(keys,panels);
        // Give each policy its own mapping. Missing species or moves must use
        // the deployed network's unknown slot, never the challenger's column.
        var opponent=new ZeroTrial(catalog);
        opponent.Vocabulary(other,samePanels);
        string suffix=visits==64?"":$"-v{visits}";
        string name=mixed?$"{challenger}-vs-{defender}{suffix}":"head";
        string target=Path.Combine(folder,name+".json");
        if(File.Exists(target))throw new IOException("result already exists: "+target);
        using var log=visits==64?null:new StreamWriter(new FileStream(Path.Combine(folder,name+".jsonl"),
            FileMode.CreateNew,FileAccess.Write,FileShare.Read)){AutoFlush=true};
        int completed=0;
        var scores=new int[starts.Length*2];
        int workers=visits==64?(mixed?11:8):Math.Clamp(Environment.ProcessorCount-2,1,18);
        IEnumerable<Leaf> PlayGame(int j)
        {
            var g=starts[j/2];
            var a=g.GetProperty("a").Deserialize<LeaguePet[]>()!;
            var b=g.GetProperty("b").Deserialize<LeaguePet[]>()!;
            int seed=704003+g.GetProperty("i").GetInt32()*7919;
            var builder=new BagTrainer(catalog);
            BagMember[] own=mixed?[]:builder.Start(template,a,seed+1).RivalSpirits.Select((p,i)=>
                new BagMember(a[i],p.MaxHp,p.OwnStats??throw new InvalidDataException(),
                    p.OwnPanelSpeed!.Value,p.Affiliation,p.Sex,p.Closeness,"arena")).ToArray();
            var initial=mixed?MixedStart(a,b,seed):builder.Start(own,b,seed+2);
            var actual=new Frame(this,initial);
            var probe=new Frame(this,initial);
            if(actual.Sim.PartialMoves.Length!=0)throw new InvalidDataException("incomplete roster");
            bool first=j%2==0;
            var env=new Random(seed);
            var leaf=new Leaf();
            scores[j]=3;
            for(int k=0;k<190 && actual.Sim.SimulatedTurns<150;k++)
            {
                int turn=actual.Sim.SimulatedTurns;
                int token=unchecked(seed*397+k*7919);
                int moveA=0,moveB=0;
                for(int side=0;side<2;side++)
                {
                    bool left=side==0;
                    var legal=actual.Sim.LegalActions(left);
                    bool candidate=first==left;
                    var engine=candidate?this:opponent;
                    int move;
                    if(legal.Length==1)move=legal[0];
                    else if(gpu)
                    {
                        foreach(var request in engine.SearchCuda(leaf,probe,actual.Sim,left,visits,new Random(left?token:~token),compareReplies && candidate))
                            yield return request;
                        move=leaf.Move;
                    }
                    else
                    {
                        var root=engine.Search(probe,actual.Sim,turn,null,candidate?paired:ordinary,
                            visits,new Random(left?token:~token));
                        if(root.Visits!=visits)throw new InvalidDataException("incomplete search");
                        move=Choose(left?root.A:root.B);
                    }
                    if(left)moveA=move;else moveB=move;
                }
                actual.Play(moveA,moveB,ref turn,env,catalog);
                if(actual.Sim.PartialMoves.Length!=0 || actual.Sim.AppliedPartial || actual.Sim.Unresolved)
                    throw new InvalidDataException("partial turn");
                if(!Done(actual.Sim.State,out int score))continue;
                scores[j]=score==0?2:(score>0)==first?0:1;
                break;
            }
            if(log!=null)lock(log)
            {
                log.WriteLine(JsonSerializer.Serialize(new{j,seed,first,turns=actual.Sim.SimulatedTurns,score=scores[j]}));
                Console.WriteLine($"arena {++completed}/{scores.Length}");
            }
        }
        GpuRun? cuda=null;
        if(gpu)cuda=BatchArena(Path.Combine(folder,challenger+".net"),Path.Combine(folder,defender+".net"),
            opponent,scores.Length,PlayGame);
        else Parallel.For(0,scores.Length,new ParallelOptions{MaxDegreeOfParallelism=workers},j=>{
            using var game=PlayGame(j).GetEnumerator();
            if(game.MoveNext())throw new InvalidOperationException("unexpected GPU request");
        });
        var totals=Enumerable.Range(0,4).Select(k=>scores.Count(x=>x==k)).ToArray();
        Console.WriteLine($"{challenger} vs {defender} {string.Join('/',totals)}");
        if(Hash(challenger)!=challengerHash || Hash(defender)!=defenderHash || HashFile(openings)!=startsHash)
            throw new InvalidDataException("arena inputs changed during evaluation");
        using var file=new FileStream(target,FileMode.CreateNew);
        JsonSerializer.Serialize(file,new {challenger,defender,visits,scores,totals,backend=gpu?"cuda":"cpu",cuda,
            startsHash,challengerHash,defenderHash,compareReplies,
            challengerPets=keys.Skip(2).Count(x=>x<0),defenderPets=other.Skip(2).Count(x=>x<0)},Options);
    }

    // Use the same simulator, checkpoint and continuation policy in paired rollouts.
    private void CounterPlay(string report,string folder,string output,int games,int skip=0,bool unified=false,bool resume=false,bool league=false)
    {
        if(games is <1 or >2048 || skip<0)throw new ArgumentOutOfRangeException(nameof(games));
        int visits=league?64:unified?96:64,continuation=unified?32:16,repeats=unified?16:3;
        var root=unified?default:JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(report));
        var rule=unified?null:new BagLeague(catalog,root.GetProperty("Allowed").GetString()!,root.GetProperty("Excluded").GetString()!);
        BagMember[] template=unified?[]:root.GetProperty("mine").Deserialize<BagMember[]>()!;
        var (keys,net,panels)=ReadExternal(folder,unified?"parent":"addition-413");
        Vocabulary(keys,panels);
        var sparring=new ZeroTrial(catalog);
        Network? incumbent=null;
        if(league)
        {
            var other=ReadExternal(folder,"live3072");
            sparring.Vocabulary(other.Keys,other.Panels);
            incumbent=other.Net;
        }
        string Key(LeaguePet[] t)=>string.Join(",",t.Select(p=>p.Id).Order());
        HashSet<string> seen=unified?[]:root.GetProperty("validation").Deserialize<LeaguePet[][]>()!.Select(Key).ToHashSet();
        seen.Add(Key(template.Select(m=>m.Pet).ToArray()));
        var options=JsonSerializer.Deserialize<LeaguePet[]>(File.ReadAllText(Path.Combine(folder,"builds.json")))!
            .Where(p=>(unified || p.Id!=2179 && rule!.Issue(p)==null) && keys.Contains(-(int)p.Id)
                && p.Moves.All(m=>keys.Contains((int)m))).GroupBy(p=>p.Id).Select(g=>g.ToArray()).ToArray();
        var rng=new Random(44013);
        var rotation=options.ToArray();
        if(unified)
        {
            rng.Shuffle(rotation);
            games=rotation.Length;
            if(games!=keys.Skip(2).Count(k=>k<0))throw new InvalidDataException("missing species");
        }
        var conflicts=BagLeague.DefaultGroups.Split('\n').Select(line=>line.Split(' ').ToHashSet()).ToArray();
        LeaguePet[] Draw(int order)
        {
            for(int tries=0;tries<10000;tries++)
            {
                rng.Shuffle(options);
                var lineup=unified?options.Where(g=>g!=rotation[order%games]).Prepend(rotation[order%games]):options.AsEnumerable();
                var team=lineup.Take(6).Select(g=>g[rng.Next(g.Length)]).ToArray();
                if(unified && conflicts.Any(c=>team.Count(p=>c.Contains(catalog.Spirit(p.Id)!.Name))>1))continue;
                if(rule?.Check(team)==null && seen.Add(Key(team)))return team;
            }
            throw new InvalidDataException("cannot generate distinct teams");
        }
        // Continue the same deterministic roster stream past earlier train and holdout sets.
        int count=resume?2*games:games;
        var starts=Enumerable.Range(0,count+skip).Select(i=>new {i,a=Draw(i),b=Draw(i+1+i/games),seed=(unified?4100017:550001)+i*1009})
            .Where(g=>g.i>=skip).ToArray();
        Directory.CreateDirectory(output);
        using(var stream=new FileStream(Path.Combine(output,"starts.json"),FileMode.CreateNew))
            JsonSerializer.Serialize(stream,new {keys,visits,continuation,repeats,unified,league,starts},Options);
        if(unified && skip>0 && !resume)return;
        int complete=0;
        Parallel.ForEach(starts,new ParallelOptions{MaxDegreeOfParallelism=unified?12:9},game=>{
            var builder=new BagTrainer(catalog);
            BagMember[] own=unified?[]:builder.Start(template,game.a,game.seed+1).RivalSpirits.Select((p,i)=>
                new BagMember(game.a[i],p.MaxHp,p.OwnStats??throw new InvalidDataException(),
                    p.OwnPanelSpeed!.Value,p.Affiliation,p.Sex,p.Closeness,"self-play")).ToArray();
            var initial=unified?MixedStart(game.a,game.b,game.seed):builder.Start(own,game.b,game.seed+2);
            var live=new Frame(this,initial);
            var probe=new Frame(this,initial);
            if(live.Sim.PartialMoves.Length!=0)throw new InvalidDataException("incomplete rules");
            var draws=new Random(game.seed);
            var explore=new Random(game.seed+3);
            bool vsLive=league && (game.i-skip)%2==1;
            var steps=new List<int[]>();
            var samples=new List<(float[] Row,int Side)>();
            void Record(Arm[] actions,bool mine)
            {
                if(!unified || actions.Length<2)return;
                int w=Width+TeamWidth;
                float[] row=new float[w+Actions+1];
                Encode(live.Sim.State,mine,row,simulation:live.Sim);
                EncodeTeams(live.Sim.State,mine,row.AsSpan(Width,TeamWidth));
                row.AsSpan(w,Actions).Fill(-1);
                foreach(var a in actions)
                {
                    if(a.Key<=0 || row[w+a.Key]>=0)throw new InvalidDataException("illegal label");
                    row[w+a.Key]=(float)a.Visits/visits;
                }
                samples.Add((row,mine?1:-1));
            }
            var candidates=new List<(int Step,Arm[] Actions,int[] Replies,int Interest)>();
            void Apply(Frame f,int a,int b,Random env)
            {
                int turn=f.Sim.SimulatedTurns;
                f.Play(a,b,ref turn,env,catalog);
                if(f.Sim.AppliedPartial || f.Sim.Unresolved)throw new InvalidDataException("incomplete turn");
            }
            int? result=null;
            for(int step=0;step<190 && live.Sim.SimulatedTurns<150;step++)
            {
                int turn=live.Sim.SimulatedTurns;
                int token=unchecked(game.seed+step*7919);
                var n=Search(probe,live.Sim,turn,null,net,visits,new Random(token),selfPlay:!vsLive);
                Record(n.A,true);
                if(!vsLive)Record(n.B,false);
                var noise=!vsLive && (turn<12 || explore.NextDouble()<.15)?explore:null;
                int a=Choose(n.A,noise),b=vsLive?
                    Choose(sparring.Search(probe,live.Sim,turn,null,incumbent,visits,new Random(~token)).B):Choose(n.B,noise);
                var pet=live.Sim.State.MyActive!;
                int slot=a>0?Array.IndexOf(pet.SkillIds,(ushort)a):-1;
                bool last=slot>=0 && pet.KnownPpAt(slot)==1;
                bool replacing=pet.Died;
                steps.Add([a,b]);
                Apply(live,a,b,draws);
                var ranked=n.A.OrderByDescending(x=>x.Visits).ThenByDescending(x=>x.Sum/Math.Max(1,x.Visits)).ToArray();
                if(ranked.Length>1 && ranked[1].Visits>0 && ranked.All(x=>x.Key>0))
                {
                    var replies=n.B.OrderByDescending(x=>x.Visits).ThenByDescending(x=>x.Sum/Math.Max(1,x.Visits))
                        .Take(2).Select(x=>x.Move).ToArray();
                    bool ko=live.Sim.State.MyActive!.Died || live.Sim.State.RivalActive!.Died;
                    int interest=unified?visits-ranked[0].Visits+ranked[1].Visits+(n.B.Length>1?8:0)
                        :(last || replacing || ko || a<0 ? visits:0)+ranked[1].Visits;
                    candidates.Add((step,ranked,replies,interest));
                }
                if(Done(live.Sim.State,out int score)){result=score;break;}
            }
            var rows=new List<object>();
            if(result!=null && (!resume || (game.i-skip)%(league?6:2)==0))
            foreach(var segment in candidates.GroupBy(c=>unified?0:3*c.Step/steps.Count))
            {
                var pick=segment.MaxBy(c=>c.Interest);
                if(resume)
                {
                    // Alternate reviews of close endgames and switch vs stay choices.
                    // Sampling determines what gets replayed, never who should win.
                    bool switching=(game.i-skip)%4==0;
                    int threshold=switching?steps.Count/3:2*steps.Count/3;
                    var choices=segment.Where(c=>c.Step>=threshold);
                    if(!choices.Any())choices=segment;
                    pick=choices.MaxBy(c=>c.Interest);
                    if(switching)
                    {
                        var both=choices.Where(c=>c.Actions.Any(a=>a.Move<0 && a.Visits>0)
                            && c.Actions.Any(a=>a.Move>0 && a.Visits>0)).ToArray();
                        if(both.Length!=0)
                        {
                            int Difference(Arm[] a)=>Math.Abs(a.First(m=>m.Move<0).Visits-a.First(m=>m.Move>0).Visits);
                            pick=both.MinBy(c=>Difference(c.Actions));
                            var armsForReview=pick.Actions.ToArray();
                            int second=Array.FindIndex(armsForReview,a=>(a.Move<0)!=(armsForReview[0].Move<0));
                            (armsForReview[1],armsForReview[second])=(armsForReview[second],armsForReview[1]);
                            pick.Actions=armsForReview;
                        }
                    }
                }
                var replay=new Frame(this,initial);
                var env=new Random(game.seed);
                for(int j=0;j<pick.Step;j++)Apply(replay,steps[j][0],steps[j][1],env);
                var sim=replay.Sim;
                var x=new float[Width+TeamWidth];
                Encode(sim.State,true,x,simulation:sim);
                EncodeTeams(sim.State,true,x.AsSpan(Width));
                var arms=pick.Actions;
                if(!sim.LegalActions(true).Order().SequenceEqual(arms.Select(a=>a.Move).Order())
                    || !pick.Replies.All(sim.LegalActions(false).Contains))throw new InvalidDataException("replay divergence");
                int? Finish(int a,int b,int seed)
                {
                    var f=new Frame(this,initial);
                    f.Sim.ResetSearchFrame(sim);
                    var random=new Random(seed);
                    for(int step=pick.Step;step<190 && f.Sim.SimulatedTurns<150;step++)
                    {
                        if(step!=pick.Step)
                        {
                            var n=Search(probe,f.Sim,f.Sim.SimulatedTurns,null,net,continuation,
                                new Random(unchecked(seed+step*31337)));
                            a=Choose(n.A);
                            b=Choose(n.B);
                        }
                        Apply(f,a,b,random);
                        if(Done(f.Sim.State,out int score))return score;
                    }
                    return null;
                }
                var pairs=new List<object>();
                int rounds=repeats;
                int margin=0,discordant=0;
                for(int r=0;r<pick.Replies.Length*rounds;r++)
                {
                    int b=pick.Replies[r%pick.Replies.Length];
                    int seed=unified?unchecked(21000031+game.i*20011+pick.Step*83+r):unchecked(9900031+game.i*4001+pick.Step*19+r);
                    var left=Finish(arms[0].Move,b,seed);
                    var right=Finish(arms[1].Move,b,seed);
                    pairs.Add(new {b,seed,left,right});
                    if(left.HasValue && right.HasValue && left!=right){margin+=left.Value-right.Value;discordant++;}
                    if(unified && r+1==repeats*pick.Replies.Length && discordant>0 && Math.Abs(margin)<=8)rounds=32;
                }
                rows.Add(new {step=pick.Step,x,arms=arms.Select(a=>new {a.Move,a.Key,a.Visits}),pairs});
            }
            if(unified && result.HasValue)
            {
                using var dest=new FileStream(Path.Combine(output,$"turns-{game.i:D4}.bin.gz"),FileMode.CreateNew);
                using var zip=new System.IO.Compression.GZipStream(dest,System.IO.Compression.CompressionLevel.Fastest);
                foreach(var (row,side) in samples)
                {
                    row[^1]=side*result.Value;
                    zip.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes(row.AsSpan()));
                }
            }
            using(var f=new FileStream(Path.Combine(output,$"game-{game.i:D4}.json"),FileMode.CreateNew))
                JsonSerializer.Serialize(f,new {game.i,vsLive,steps,result,rows},Options);
            int done=Interlocked.Increment(ref complete);
            if(done%12==0 || done==count)Console.WriteLine($"self-play {done}/{count}");
        });
    }
}

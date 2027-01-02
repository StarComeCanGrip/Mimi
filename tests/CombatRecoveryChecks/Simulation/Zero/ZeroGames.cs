using System.Diagnostics;
using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private sealed record Result(int Source,int Step,int Seed,int NetworkSide,int? Outcome,int Rounds,int Samples,int Switches,int PlainVisits,int GuidedVisits);
    private Result Game(Start start,int seed,int visits,Network? net,int side,BinaryWriter? file,int? forced=null,int milliseconds=0,int? forcedRival=null,
        int? secondMine=null,int? secondRival=null,List<string>? trace=null)
    {
        var actual=new Frame(this,start.State,file==null && side!=0?seed:null);
        if(actual.Sim.PartialMoves.Length!=0) throw new InvalidDataException(string.Join(",",actual.Sim.PartialMoves));
        var search=new Frame(this,start.State);
        var s=actual.Sim.State;
        var env=new Random(seed);
        var moves=new Random(seed^137);
        var samples=new List<(float[] row,int sign)>();
        int turn=0,switches=0,plainVisits=0,guidedVisits=0;
        Node Decide(int[]? legal,Network? model,int key)
        {
            // Paired comparison uses the baseline's own vocabulary for both seats in its tree.
            var owner=model==null && baseline!=null?baseline:this;
            var node=owner.Search(search,actual.Sim,turn,legal,model??baselineNet,visits,new Random(key),
                milliseconds>0?Stopwatch.StartNew():null,milliseconds,selfPlay:file!=null);
            if(model==null) plainVisits+=node.Visits;
            else guidedVisits+=node.Visits;
            return node;
        }
        void Save(Arm[] arms,bool mine)
        {
            if(file==null || arms.Length<2) return;
            int input=Width+(saveTeams?TeamWidth:0);
            float[] row=new float[input+Actions];
            Encode(s,mine,row,simulation:actual.Sim);
            if(saveTeams)EncodeTeams(s,mine,row.AsSpan(Width,TeamWidth));
            row.AsSpan(input).Fill(-1);
            foreach(var arm in arms)
            {
                int i=input+arm.Key;
                row[i]=Math.Max(row[i],0)+(float)arm.Visits/visits;
            }
            samples.Add((row,mine?1:-1));
        }
        for(int step=0;turn<LadderRounds && step<LadderSteps;step++)
        {
            int[]? legal=step==0?start.Legal:null;
            // Separate RNG streams by seat so a policy swap doesn't also swap chance outcomes.
            int key=unchecked(seed*397+(file==null && side!=0?actual.DecisionKey:step)*7919);
            var first=Decide(legal,side<0?null:net,key);
            var other=side==0?first:Decide(legal,side>0?null:net,~key);
            Save(first.A,true);
            Save(other.B,false);
            Random? explore=file!=null && (turn<12 || moves.NextDouble()<.15)?moves:null;
            int a=step==0 && forced.HasValue?forced.Value:Choose(first.A,explore);
            int b=step==0 && forcedRival.HasValue?forcedRival.Value:Choose(other.B,explore);
            if(step==1 && secondMine.HasValue)
            {
                if(!first.A.Any(x=>x.Move==secondMine))throw new InvalidDataException("我方次动不合法");
                a=secondMine.Value;
            }
            if(step==1 && secondRival.HasValue)
            {
                if(!other.B.Any(x=>x.Move==secondRival))throw new InvalidDataException("对方次动不合法");
                b=secondRival.Value;
            }
            if(!s.MyActive!.Died && !s.RivalActive!.Died) switches+=(a<0?1:0)+(b<0?1:0);
            if(trace!=null)
            {
                string Describe(bool own,int move,Arm[] arms)
                {
                    var p=(own?s.MyActive:s.RivalActive)!;
                    string Name(int m)=>TwoPlyBattleSearch.Name(m,s,own,catalog);
                    var top=arms.OrderByDescending(x=>x.Visits).Take(3).Select(x=>$"{Name(x.Move)} {x.Visits}");
                    return $"{catalog.Spirit(p.Id)?.Name} {p.Hp} {Name(move)} [{string.Join(", ",top)}]";
                }
                trace.Add($"R{turn+1} {Describe(true,a,first.A)} / {Describe(false,b,other.B)}");
            }
            actual.Play(a,b,ref turn,env,catalog);
            if(!Done(s,out int result)) continue;
            foreach(var sample in samples)
            {
                file!.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes(sample.row.AsSpan()));
                file.Write((float)(sample.sign*result));
            }
            return new(start.Match,start.Step,seed,side,result,turn,samples.Count,switches,plainVisits,guidedVisits);
        }
        return new(start.Match,start.Step,seed,side,null,turn,0,switches,plainVisits,guidedVisits);
    }
    private void Batch(string name,List<Start> starts,int count,int visits,int seed,Network? net,bool arena,int milliseconds)
    {
        var timer=Stopwatch.StartNew();
        using var stream=arena?null:new BinaryWriter(File.Create($"{Dir}/{name}.bin"));
        var stats=new Result[count*(arena?2:1)];
        var builds=new TrainingBuild[stats.Length][];
        var options=new ParallelOptions{MaxDegreeOfParallelism=Math.Min(Environment.ProcessorCount,12)};
        // Stable ordering for the training split, independent of worker completion order.
        for(int offset=0;offset<stats.Length;offset+=48)
        {
            int n=Math.Min(48,stats.Length-offset);
            byte[][] chunks=new byte[n][];
            Parallel.For(0,n,options,i=>
            {
                int id=offset+i;
                int game=arena?id/2:id;
                int roll=seed+game;
                var start=starts[arena?game%starts.Count:new Random(roll^673).Next(starts.Count)];
                if(!arena || name.StartsWith("universal/") || name.StartsWith("ladder10/") || name.StartsWith("league35/") || name.StartsWith("league35plus/") || name.StartsWith("league36/") || name.StartsWith("league37/") || name.StartsWith("league38/"))
                    start=RandomBuilds(start,roll,out builds[id]);
                using var buffer=new MemoryStream();
                using var writer=new BinaryWriter(buffer);
                stats[id]=Game(start,roll,visits,net,arena?(id%2==0?1:-1):0,arena?null:writer,milliseconds:milliseconds);
                chunks[i]=buffer.ToArray();
            });
            foreach(var chunk in chunks) stream?.Write(chunk);
            Console.WriteLine($"{name} {offset+n}/{stats.Length} finished {stats.Take(offset+n).Count(r=>r.Outcome.HasValue)} elapsed {timer.Elapsed.TotalSeconds:F1}s");
        }
        if(builds[0]!=null)
            File.WriteAllText($"{Dir}/{name}.builds.json",JsonSerializer.Serialize(builds));
        File.WriteAllText($"{Dir}/{name}.json",JsonSerializer.Serialize(new{visits,milliseconds,seconds=timer.Elapsed.TotalSeconds,stats}));
        Console.WriteLine($"rows {stats.Sum(x=>x.Samples)}, turns {stats.Average(x=>x.Rounds):F1}, switches {stats.Average(x=>x.Switches):F1}");
    }
    partial void Experiment(string[] args)
    {
        if(args.Length<2) throw new ArgumentException("use inspect, train, valid, arena or review");
        var schema=$"{Dir}/schema.json";
        bool init=args[0]=="train" && args.Length==5;
        List<Start> starts=args[0] switch
        {
            "train"=>Enumerable.Range(0,5).SelectMany(Positions).ToList(),
            "valid"=>Positions(5),
            "arena" or "timed"=>Positions(6),
            _=>[]
        };
        if(init)
        {
            var keys=starts.SelectMany(x=>x.State.MySpirits.Concat(x.State.RivalSpirits))
                .SelectMany(p=>p.SkillIds.Select(id=>(int)id).Append(-(int)p.Id))
                .Where(k=>k!=0).Distinct().Order().Prepend(0).Prepend(int.MinValue).ToArray();
            Vocabulary(keys);
            File.WriteAllText(schema,JsonSerializer.Serialize(new{ids,Width}));
        }
        else Vocabulary(JsonDocument.Parse(File.ReadAllText(schema)).RootElement.GetProperty("ids").Deserialize<int[]>()!);
        if(args[0]=="deep")
        {
            Deep(new Network($"{Dir}/{args[1]}.net",ids,Width),int.Parse(args[2]));
            return;
        }
        if(args[0]=="responses")
        {
            Responses(new Network($"{Dir}/{args[1]}.net",ids,Width),int.Parse(args[2]));
            return;
        }
        if(args[0]=="continue")
        {
            Continue(new Network($"{Dir}/{args[1]}.net",ids,Width),int.Parse(args[2]),int.Parse(args[3]));
            return;
        }
        if(args[0]=="review")
        {
            Review(new Network($"{Dir}/{args[1]}.net",ids,Width),int.Parse(args[2]));
            return;
        }
        bool arena=args[0] is "arena" or "timed";
        if(!arena && args[0] is not ("train" or "valid") || args.Length is not (5 or 6)
            || arena && args.Length!=6) throw new ArgumentException("mode name count visits seed [model]");
        Network? net=args.Length==6?new Network($"{Dir}/{args[5]}.net",ids,Width):null;
        int count=int.Parse(args[2]),budget=int.Parse(args[3]);
        if(count<=0 || budget<=0 || (args[0]=="timed" && budget>14900)) throw new ArgumentOutOfRangeException();
        Batch(args[1],starts,count,args[0]=="timed"?int.MaxValue:budget,int.Parse(args[4]),net,arena,
            args[0]=="timed"?budget:0);
    }
    partial void Review(Network net,int visits);
}

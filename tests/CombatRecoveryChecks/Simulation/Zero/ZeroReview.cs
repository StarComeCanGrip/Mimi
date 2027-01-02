using System.Diagnostics;
using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private sealed record Previous(string prefix,int i,int Round,int selected,double ms);
    private IEnumerable<Previous> Baseline()
    {
        foreach(string file in new[]{"openings","adaptive"})
        foreach(string line in File.ReadLines($"artifacts/BattleLab20261229/{file}.jsonl"))
            yield return JsonSerializer.Deserialize<Previous>(line)!;
    }
    private sealed record Decision(int move,string name,double ms,int visits,object[] distribution);
    private void ReviewPlus(string prefix,string folder=Dir+"/league30plus")
    {
        var model=LoadModel(folder,"gen2");
        int match=Array.IndexOf(Matches,prefix);
        if(match<0)throw new InvalidDataException("未知战报");
        var log=Load(prefix);
        WeeklyRules(log.Steps[0].Before.Mine);
        WeeklyRules(log.Steps[0].Before.Rival);
        if(match==10)CheckTigerOpening(Restore(match,log,0),model,folder);
        var rows=new List<object>();
        for(int i=0;i<log.Steps.Length;i++)
        {
            var start=Restore(match,log,i);
            var s=start.State;
            if(Done(s,out _))continue;
            bool replace=s.MyActive!.Died;
            s.Bar=CombatBar.From(replace?1:17);
            var forecast=BattleForecast.Build(s,catalog);
            var board=AdviceBoard.Capture(s,catalog,null,forecast)
                with {Simulation=new(s,catalog)};
            var sim=Create(s,new("live",[]));
            if(sim.PartialMoves.Length!=0)throw new InvalidDataException(string.Join(",",sim.PartialMoves));
            int Slot(int a)=>a<=0?a:Array.IndexOf(s.MyActive.SkillIds,(ushort)a)+1;
            var legal=sim.LegalActions(true).Where(a=>a!=0 && board.SearchLegal(board,Slot(a))).ToArray();
            if(legal.Length==0){Console.WriteLine($"R{s.Round+1} 无决策");continue;}
            var estimate=EstimatePosition(sim.State,model,sim);
            var choice=Decide(start with{Legal=legal},model,DefaultVisits,unchecked((int)s.Round*7919));
            if(choice.visits!=DefaultVisits || !legal.Contains(choice.move))throw new InvalidDataException("决策未完成");
            // Read this step's actual commands only after the recommendation is locked.
            var step=log.Steps[i];
            string Describe(ExperienceAction a)
            {
                if(a.Skill is not uint id)return a.SwitchTo is int j?"换"+j+"号":"其他";
                var name=catalog.Skill(id)?.Name??id.ToString();
                if(a.Kind!="Continuation" && a.Continuation==null)return name;
                string phase=a.Continuation?.Phase is int n?$"第{n}段":"续段";
                string result=a.Miss?"未命中":a.CriticalFlag is >1?"暴击标志未知":
                    a.Critical?"暴击":"未标暴击";
                return $"{name}（{phase}，{result}）";
            }
            var played=step.Actions.Where(a=>a.Side=="Mine").Select(Describe).ToArray();
            var opponent=step.Actions.Where(a=>a.Side=="Rival").Select(Describe).ToArray();
            string actor=catalog.Spirit(s.MyActive.Id)!.Name,rival=catalog.Spirit(s.RivalActive!.Id)!.Name;
            rows.Add(new{step.Round,replace,actor,hp=s.MyActive.Hp,rival,enemyHp=s.RivalActive.Hp,estimate,choice,played,opponent});
            Console.WriteLine($"R{step.Round} {actor} {s.MyActive.Hp} vs {rival} {s.RivalActive.Hp} {estimate?.Percent} -> {choice.name} / {string.Join("+",played)}");
        }
        File.WriteAllText($"{folder}/review-{prefix}.json",JsonSerializer.Serialize(rows,Options));
    }

    private void CheckTigerOpening(Start start,Network model,string folder)
    {
        var game=Create(start.State,new("白虎开场",[]));
        var queen=game.State.MySpirits.Single(p=>p.Id==2378);
        if(!start.Legal.Contains(-queen.Index)||!game.LegalActions(false).Contains(1648))
            throw new InvalidDataException("开局状态不符");
        var turn=game.Play(-queen.Index,1648);
        var state=game.State;
        if(state.MyActive!=queen || state.RivalActive!.Stages[0]!=2 || game.Unresolved)
            throw new InvalidDataException("换宠分支未正确结算");
        // Keep the complete simulated branch, including the tiger's most recent skill.
        Decision PickAfterSwitch(int seed)
        {
            var timer=Stopwatch.StartNew();
            // The switch already consumed the first natural turn's random draws.
            var root=Search(new Frame(this,state),game,1,null,model,DefaultVisits,new Random(seed));
            int move=Choose(root.A);
            string Name(int m)=>TwoPlyBattleSearch.Name(m,state,true,catalog);
            return new(move,Name(move),timer.Elapsed.TotalMilliseconds,root.Visits,
                root.A.OrderByDescending(a=>a.Visits).Select(a=>(object)new{move=a.Move,name=Name(a.Move),
                    a.Visits,q=a.Sum/Math.Max(1,a.Visits)}).ToArray());
        }
        var trials=Enumerable.Range(0,8).AsParallel().AsOrdered().WithDegreeOfParallelism(4)
            .Select(i=>new{first=Decide(start,model,DefaultVisits,i*104729),second=PickAfterSwitch(7919+i*104729)}).ToArray();
        var seal=game.Fork().Play(1761,1448);
        Console.WriteLine($"换毒后接黑翼后 {trials[0].second.name}，8个种子首动切毒后 {trials.Count(t=>t.first.move==-queen.Index)}，次动寂灭 {trials.Count(t=>t.second.move==1761)}");
        File.WriteAllText($"{folder}/tiger-opening.json",JsonSerializer.Serialize(new{turn,trials,seal},Options));
    }
    private void TigerMiddle()
    {
        const string folder=Dir+"/league30plus";
        var net=LoadModel(folder,"gen2");
        var log=Load(Matches[10]);
        var r2=Restore(10,log,1);
        var r3=Restore(10,log,2);
        Decision[] Repeat(Start start)=>Enumerable.Range(0,8).AsParallel().AsOrdered().WithDegreeOfParallelism(4)
            .Select(i=>Decide(start,net,DefaultVisits,unchecked((int)start.State.Round*7919+i*104729))).ToArray();
        var second=Repeat(r2);
        var third=Repeat(r3);
        // Separately test sensitivity to the HP actually recorded on the outgoing lead.
        var trials=Enumerable.Range(0,24).AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(i=>
        {
            var game=Create(r2.State,new("接续第二回合",[],Roll:i<16?i/15d:.5));
            var turn=game.Play(second[0].move,1448);
            if(game.Unresolved || game.State.MyActive!.Died)throw new InvalidDataException();
            var outgoing=game.State.MySpirits.Single(p=>p.Index==r2.State.MyActiveIndex);
            if(i>=16)outgoing.Hp=r3.State.MyActive!.Hp;
            int hpAtSearch=outgoing.Hp;
            var timer=Stopwatch.StartNew();
            var node=Search(new Frame(this,game.State),game,1,null,net,DefaultVisits,new Random(15838+Math.Max(0,i-16)*104729));
            int move=Choose(node.A);
            string Name(int m)=>TwoPlyBattleSearch.Name(m,game.State,true,catalog);
            var decision=new Decision(move,Name(move),timer.Elapsed.TotalMilliseconds,node.Visits,
                node.A.OrderByDescending(a=>a.Visits).Select(a=>(object)new{move=a.Move,name=Name(a.Move),
                    a.Visits,q=a.Sum/Math.Max(1,a.Visits)}).ToArray());
            var response=game.Fork().Play(move,2910);
            return new{turn,hpAtSearch,decision,response};
        }).ToArray();
        var next=trials[..16];
        var sensitivity=trials[16..];
        File.WriteAllText(folder+"/tiger-23.json",JsonSerializer.Serialize(new{second,third,next,sensitivity},Options));
        foreach(var set in new[]{second,third,next.Select(x=>x.decision).ToArray(),sensitivity.Select(x=>x.decision).ToArray()})
            Console.WriteLine(string.Join(" ",set.GroupBy(x=>x.name).Select(g=>$"{g.Key} {g.Count()}")));
    }
    private void TigerLines()
    {
        const string folder=Dir+"/league30plus";
        var net=LoadModel(folder,"gen2");
        var start=Restore(10,Load(Matches[10]),0);
        const int visits=192, count=48;
        var lines=new[]{(2636,-4),(-2,1761),(-2,-4),(2636,2636)};
        var groups=new List<object>();
        foreach(bool recorded in new[]{true,false})
        foreach(var (first,second) in lines)
        {
            var results=new Result[count];
            Parallel.For(0,count,new ParallelOptions{MaxDegreeOfParallelism=8},i=>
                results[i]=Game(start,82000+i,visits,net,0,null,first,forcedRival:1648,
                    secondMine:second,secondRival:recorded?1448:null));
            Console.WriteLine($"R2 {(recorded?"狂乱":"自由")} {first}/{second} 胜{results.Count(r=>r.Outcome==1)} 负{results.Count(r=>r.Outcome==-1)} 未决{results.Count(r=>r.Outcome==null)}");
            groups.Add(new{recorded,first,second,results});
        }
        File.WriteAllText(folder+"/tiger-lines.json",JsonSerializer.Serialize(new{visits,count,groups},Options));
    }
    private Decision Decide(Start start,Network? net,int visits,int seed)
    {
        var clock=Stopwatch.StartNew();
        var actual=new Frame(this,start.State);
        if(actual.Sim.PartialMoves.Length!=0) throw new InvalidDataException();
        var node=Search(new Frame(this,start.State),actual.Sim,0,start.Legal,net,visits,new Random(seed),clock);
        int move=Choose(node.A);
        clock.Stop();
        string Name(int m)=>TwoPlyBattleSearch.Name(m,start.State,true,catalog);
        return new(move,Name(move),clock.Elapsed.TotalMilliseconds,node.Visits,
            node.A.OrderByDescending(a=>a.Visits).Select(a=>(object)new{move=a.Move,name=Name(a.Move),
                a.Visits,q=a.Sum/Math.Max(1,a.Visits)}).ToArray());
    }
    private void Deep(Network net,int visits)
    {
        var log=Load(Matches[6]);
        using var file=new StreamWriter($"{Dir}/deep.jsonl"){AutoFlush=true};
        foreach(int step in new[]{4,47})
        {
            var start=Restore(6,log,step);
            foreach(int seed in new[]{701,702,703})
            {
                var choice=Decide(start,net,visits,seed);
                Console.WriteLine($"step {step} {seed} {choice.name} {choice.visits} {choice.ms:F1}ms");
                file.WriteLine(JsonSerializer.Serialize(new{step,seed,choice},Options));
            }
        }
    }
    partial void Review(Network net,int visits)
    {
        var seen=new HashSet<(string,int)>();
        using var file=new StreamWriter($"{Dir}/review.jsonl"){AutoFlush=true};
        foreach(var old in Baseline())
        {
            if(!seen.Add((old.prefix,old.i))) throw new InvalidDataException();
            int source=Array.IndexOf(Matches,old.prefix);
            var start=Restore(source,Load(old.prefix),old.i);
            if(!start.Legal.Contains(old.selected)) throw new InvalidDataException("baseline mismatch");
            var s=start.State;
            string prior=TwoPlyBattleSearch.Name(old.selected,s,true,catalog);
            string pets=catalog.Spirit(s.MyActive!.Id)!.Name+" / "+catalog.Spirit(s.RivalActive!.Id)!.Name;
            var plain=Decide(start,null,visits,701);
            var guided=Decide(start,net,visits,701);
            Console.WriteLine($"{source} R{old.Round} {pets} {prior} | {plain.name} | {guided.name} {guided.ms:F1}ms");
            file.WriteLine(JsonSerializer.Serialize(new{source,old.i,old.Round,pets,prior,old.selected,old.ms,plain,guided},Options));
        }
        var mirror=Restore(6,Load(Matches[6]),47);
        var repeat=Enumerable.Range(702,9).Select(seed=>Decide(mirror,net,visits,seed)).ToArray();
        File.WriteAllText($"{Dir}/mirror.json",JsonSerializer.Serialize(repeat,Options));
    }
}

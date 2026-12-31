using System.Text;
using System.Text.Json;
using MxClient.Core.Combat;

internal static class EntryComparison
{
    private sealed record Variation(double Score,int A=0,int B=0,Variation? Next=null,Variation? Other=null);
    private sealed record Cell(int Mine,int Rival,Variation Line,long Nodes,bool Guard);
    private const double Min=double.NegativeInfinity, Max=double.PositiveInfinity;

    internal static void Run(DateOnly day,CombatCatalog catalog,int depth,bool exhaustive=false)
    {
        if(depth is <1 or >4) throw new ArgumentOutOfRangeException(nameof(depth));
        string mode=exhaustive?"full":"tree";
        var lines=new List<string>{$"# 首发双方自由选招 · {depth} 回合","",
            "只读首回合行动前快照。逐对计算所有合法首招组合，之后双方每轮重新选择，允许换宠，阵亡补位不耗行动。同速均分两序。分数相对初始局面，越高越好。开防和其他回应按各组最低分分别占 75% 和 25%。",
            exhaustive?"每一层完整遍历，不剪枝。":"首层不剪枝，子树使用 alpha-beta 排除无法改变本格最优值的分支。没有时间或节点上限。",
            "技能随机效果按模拟器默认情景，伤害取区间中值。表中路径只列搜索得出的最坏回应及相应续招，同分时取其中一条。",""};
        Directory.CreateDirectory("artifacts/BattleLab");
        foreach(var path in new[]{day.AddDays(-1),day}.SelectMany(x=>Directory.GetFiles(BattleExperienceStore.Root,$"{x:yyyyMMdd}-*.json")).Order())
        {
            var match=JsonSerializer.Deserialize<BattleExperience>(File.ReadAllText(path))!;
            var time=match.EndedUtc.AddHours(8);
            if(DateOnly.FromDateTime(time)!=day || match.Steps.Length==0) continue;
            var state=BattleAdviceChecks.RestorePosition(match.Steps[0]);
            if(state.RivalActive!.Id!=2941 || state.MyActive!.Id!=2378) continue;
            var root=new BattleSimulation(catalog,state,new("choices",[]));
            root.PrepareOutlook();
            double basis=root.Score();
            var mine=root.LegalActions(true);
            var rival=root.LegalActions(false);
            var jobs=(from a in mine from b in rival select (a,b)).ToArray();
            var cells=jobs.AsParallel().AsOrdered().WithDegreeOfParallelism(exhaustive?Math.Min(14,Environment.ProcessorCount):6).Select(job=>
            {
                long count=0;
                var line=Pair(root,depth,job.a,job.b,Min,Max,ref count,exhaustive);
                return new Cell(job.a,job.b,line,count,BattleSearch.OpeningGuard(state,catalog,job.b));
            }).ToArray();
            string Name(int action,bool own)=>TwoPlyBattleSearch.Name(action,state,own,catalog);
            string Show(Variation? line)
            {
                if(line?.Next==null) return "";
                string path=Name(line.A,true)+" / "+Name(line.B,false);
                if(line.Other!=null) return path+"〔同速我先 "+Show(line.Next)+"；敌先 "+Show(line.Other)+"〕";
                return path+(line.Next.Next==null?"":" → "+Show(line.Next));
            }
            var rows=cells.GroupBy(x=>x.Mine).Select(group=>
            {
                double? guard=group.Where(x=>x.Guard).Select(x=>(double?)x.Line.Score-basis).Min();
                double? other=group.Where(x=>!x.Guard).Select(x=>(double?)x.Line.Score-basis).Min();
                return (Move:group.Key,Guard:guard,Other:other,Score:BattleSearch.Combine(other,guard),
                    Worst:group.MinBy(x=>x.Line.Score)!,GuardLine:group.Where(x=>x.Guard).MinBy(x=>x.Line.Score));
            }).OrderByDescending(x=>x.Score).ToArray();
            string summary=$"{time:HH:mm:ss} · {mine.Length}×{rival.Length} · {cells.Sum(x=>x.Nodes):N0} 节点";
            Console.WriteLine(summary+" "+string.Join("，",rows.Select(x=>$"{Name(x.Move,true)} {x.Score:F1}")));
            lines.Add("## "+summary+"\n");
            lines.Add("|我方|综合|对面开防|其他|开防时的搜索路径（我 / 敌）|全局最坏回应路径（我 / 敌）|");
            lines.Add("|---|---:|---:|---:|---|---|");
            foreach(var r in rows) lines.Add($"|{Name(r.Move,true)}|{r.Score:F1}|{r.Guard:F1}|{r.Other:F1}|{Show(r.GuardLine?.Line)}|{Show(r.Worst.Line)}|");
            lines.Add("");
            lines.Add("|我方 / 敌方|"+string.Join("|",rival.Select(r=>Name(r,false)))+"|");
            lines.Add("|---|"+string.Concat(rival.Select(_=>"---:|")));
            foreach(int m in mine)
                lines.Add("|"+Name(m,true)+"|"+string.Join("|",cells.Where(x=>x.Mine==m).Select(x=>(x.Line.Score-basis).ToString("F2")))+"|");
            lines.Add("");
            // Display each final decision on the computed principal variations.
            // Recompute the full move matrix here, including moves not selected.
            if(depth==4)
            {
                lines.Add("### 开防组各条搜索路径的第四回合候选\n");
                lines.Add("每行从该首招在开防组的最坏路径重新走到第四回合，同速取我方先动这一支作展示。各候选独立比较全部合法回应，分数相对首发。魔攻与速度列给出最坏回应后原宠仍持有的强化等级。\n");
                foreach(var row in rows)
                {
                    if(row.GuardLine==null) continue;
                    var branch=root.Fork();
                    var line=row.GuardLine.Line;
                    for(int moves=0;moves<3 && line.Next!=null;line=line.Next)
                    {
                        branch.WinTie=true;
                        if(branch.Advance(line.A,line.B)) moves++;
                    }
                    if(line.Next==null || branch.State.MyActive!.Died || branch.State.RivalActive!.Died) continue;
                    var actor=branch.State.MyActive;
                    lines.Add($"**{Name(row.Move,true)}** · 第四回合 {catalog.Spirit(actor.Id)!.Name} 对 {catalog.Spirit(branch.State.RivalActive.Id)!.Name}，魔攻 {actor.Stages[2]}，速度 {actor.Stages[4]}\n");
                    lines.Add("|我方候选|保底|对方回应|魔攻|速度|");
                    lines.Add("|---|---:|---|---:|---:|");
                    foreach(var a in branch.LegalActions(true))
                    {
                        long count=0;
                        var worst=branch.LegalActions(false).Select(b=>Pair(branch,1,a,b,Min,Max,ref count,true)).MinBy(x=>x.Score)!;
                        var end=branch.Fork();
                        end.WinTie=true;
                        end.Advance(a,worst.B);
                        var current=end.State.MySpirits.First(x=>x.Index==actor.Index);
                        lines.Add($"|{Name(a,true)}|{worst.Score-basis:F1}|{Name(worst.B,false)}|{current.Stages[2]}|{current.Stages[4]}|");
                    }
                    lines.Add("");
                }
            }
            File.WriteAllLines($"artifacts/BattleLab/{mode}-{day:yyyyMMdd}-{depth}.md",lines,new UTF8Encoding(true));
        }
    }

    internal static void Review(DateOnly day,CombatCatalog catalog)
    {
        string folder="artifacts/BattleLab/";
        string[] Load(string prefix)=>File.ReadAllLines($"{folder}{prefix}local-{day:yyyyMMdd}.md")
            .Where(s=>!s.StartsWith("#") && s.Contains(" 本地cuda推理")).Select(s=>s.Split(" 本地cuda推理")[0]).ToArray();
        var old=Load("before-trade-");
        var current=Load("");
        if(old.Length!=current.Length || current.Length==0) throw new InvalidOperationException("对照记录不完整");
        int k=0,changes=0;
        var lines=new List<string>{"# 调整换子评分前后对照","",
            "仅列推荐有变化的行动前快照。两种候选统一按新版评分，首轮分别指定候选，敌方自由回应，此后双方自由选招及换宠。按四回合重新计算，无时间或节点上限。首轮开防组占 75%，其他回应组占 25%，没有分组时取最坏回应。路径展示综合评分之外的全局最差回应，同速取我方先动一支展示，评分仍均分。括号内为此步后双方存活数。分差不能解释为胜率提升。",""};
        foreach(var file in new[]{day.AddDays(-1),day}.SelectMany(x=>Directory.GetFiles(BattleExperienceStore.Root,$"{x:yyyyMMdd}-*.json")).Order())
        {
            var match=JsonSerializer.Deserialize<BattleExperience>(File.ReadAllText(file))!;
            var time=match.EndedUtc.AddHours(8);
            if(DateOnly.FromDateTime(time)!=day) continue;
            for(int i=0;i<match.Steps.Length;i++)
            {
                var step=match.Steps[i];
                var state=BattleAdviceChecks.RestorePosition(step);
                if(!state.MyActive!.Died && (state.RivalActive!.Died || HardControl.Active(state.MyActive))) continue;
                string prefix=$"{time:HH:mm:ss} R{step.Round} ";
                string previous=old[k],updated=current[k++];
                if(!previous.StartsWith(prefix) || !updated.StartsWith(prefix)) throw new InvalidOperationException(prefix);
                if(previous==updated) continue;
                changes++;
                state.SimHistory=BattleSimulation.RecordedEvents(match.Steps.Take(i));
                var sim=new BattleSimulation(catalog,state,new("trade",[]));
                var board=AdviceBoard.Capture(state,catalog,null);
                sim.PrepareOutlook();
                double basis=sim.Score();
                string Name(int x,bool own)=>TwoPlyBattleSearch.Name(x,state,own,catalog);
                string Label(int x)=>prefix+AdviceSummary.ActionName(board,new(x<0?x:Array.IndexOf(state.MyActive.SkillIds,(ushort)x)+1,""));
                lines.Add($"## {prefix} {catalog.Spirit(state.MyActive.Id)?.Name} 对 {catalog.Spirit(state.RivalActive!.Id)?.Name}\n");
                foreach(var choice in new[]{previous,updated})
                {
                    int a=sim.LegalActions(true).Single(x=>Label(x)==choice);
                    long count=0;
                    var cells=sim.LegalActions(false).Select(b=>Pair(sim,4,a,b,Min,Max,ref count,false)).ToArray();
                    double? Group(bool guard)=>cells.Where(x=>BattleSearch.OpeningGuard(state,catalog,x.B)==guard)
                        .Select(x=>(double?)x.Score-basis).Min();
                    double score=BattleSearch.Combine(Group(false),Group(true));
                    string Falls(BattleSimulation end,bool mine)
                    {
                        var origin=mine?state.MySpirits:state.RivalSpirits;
                        var team=mine?end.State.MySpirits:end.State.RivalSpirits;
                        var lost=team.Where(p=>p.Died && origin.Any(q=>q.Index==p.Index && !q.Died))
                            .Select(p=>catalog.Spirit(p.Id)?.Name).ToArray();
                        return lost.Length==0?"":$" {(mine?"我方":"敌方")}阵亡 {string.Join("、",lost)}。";
                    }
                    var path=new List<string>();
                    var branch=sim.Fork();
                    for(var line=cells.MinBy(x=>x.Score);line?.Next!=null;line=line.Next)
                    {
                        branch.WinTie=true;
                        bool played=branch.Advance(line.A,line.B);
                        path.Add((played?"":"补位 ")+Name(line.A,true)+" / "+Name(line.B,false)+
                            $"（{branch.State.MySpirits.Count(p=>!p.Died)} 对 {branch.State.RivalSpirits.Count(p=>!p.Died)}）");
                    }
                    lines.Add($"- {(choice==previous?"原建议":"新建议")} {Name(a,true)}，新版评分 {score:F1}，最低 {cells.Min(x=>x.Score)-basis:F1}。{Falls(branch,true)}{Falls(branch,false)} {string.Join(" → ",path)}");
                }
                lines.Add("");
            }
        }
        if(k!=current.Length) throw new InvalidOperationException("局面数量不一致");
        Console.WriteLine($"对比 {k} 次决策，变化 {changes} 次");
        lines.Insert(2,$"共 {k} 次决策，变化 {changes} 次。\n");
        File.WriteAllLines($"{folder}trade-{day:yyyyMMdd}.md",lines,new UTF8Encoding(true));
    }

    private static Variation Pair(BattleSimulation sim,int left,int a,int b,double low,double high,ref long nodes,bool all)
    {
        nodes++;
        var next=sim.Fork();
        next.WinTie=true;
        int remaining=next.Advance(a,b)?left-1:left;
        if(!next.Tied)
        {
            var tail=Solve(next,remaining,low,high,ref nodes,all);
            return new(tail.Score,a,b,tail);
        }
        nodes++;
        var alt=sim.Fork();
        alt.WinTie=false;
        alt.Advance(a,b);
        var first=Solve(next,remaining,Min,Max,ref nodes,all);
        var second=Solve(alt,remaining,Min,Max,ref nodes,all);
        return new((first.Score+second.Score)/2,a,b,first,second);
    }

    private static Variation Solve(BattleSimulation sim,int left,double low,double high,ref long nodes,bool all)
    {
        if(left==0 || sim.State.MySpirits.All(p=>p.Died) || sim.State.RivalSpirits.All(p=>p.Died)) return new(sim.Score());
        Variation? best=null;
        var replies=sim.LegalActions(false);
        foreach(int a in sim.LegalActions(true))
        {
            Variation? worst=null;
            foreach(int b in replies)
            {
                var value=Pair(sim,left,a,b,low,Math.Min(high,worst?.Score??Max),ref nodes,all);
                if(worst==null || value.Score<worst.Score) worst=value;
                if(!all && worst.Score<=low) break;
            }
            if(best==null || worst!.Score>best.Score) best=worst;
            if(!all && best!.Score>=high) break;
            low=Math.Max(best!.Score,low);
        }
        return best!;
    }
}

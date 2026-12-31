using System.Diagnostics;
using System.Text;
using System.Text.Json;
using MxClient.Core.Combat;

internal static class DaySearch
{
    internal static void Run(DateOnly day,CombatCatalog catalog,CudaSearch? gpu)
    {
        var timer=Stopwatch.StartNew();
        var reports=new List<string>();
        var loadouts=new SortedDictionary<uint,SortedSet<ushort>>();
        int matches=0,steps=0,compared=0,same=0,failures=0,replacements=0,swaps=0;
        long leaves=0;
        int pairs=0, kos=0, predicted=0, matched=0;
        long error=0;
        var executed=new HashSet<int>();
        var tested=new HashSet<ushort>();
        var times=new List<double>();
        string Skill(uint id)=>catalog.Skill(id)?.Name??id.ToString();
        string Pet(uint id)=>catalog.Spirit(id)?.Name??id.ToString();
        var paths=new[]{day.AddDays(-1),day}.SelectMany(date=>Directory.GetFiles(BattleExperienceStore.Root,$"{date:yyyyMMdd}-*.json")).Order();
        foreach(var path in paths)
        {
            using var stream=File.OpenRead(path);
            var match=JsonSerializer.Deserialize<BattleExperience>(stream)!;
            var local=match.EndedUtc.AddHours(8);
            if(DateOnly.FromDateTime(local)!=day) continue;
            matches++;
            foreach(var s in match.Steps)
            foreach(var board in new[]{s.Before,s.After})
            foreach(var p in board.Mine.Concat(board.Rival))
            {
                if(!loadouts.TryGetValue(p.Species,out var ids)) loadouts[p.Species]=ids=[];
                foreach(var m in p.Moves()) if(m.Id!=0) ids.Add(m.Id);
            }
            // Exercise even bench-only actions with a fresh, full-PP copy of the recorded loadout.
            if(match.Steps.Length>0)
            {
                var seed=BattleAdviceChecks.RestorePosition(match.Steps[0]);
                foreach(bool own in new[]{true,false})
                foreach(var p in own?seed.MySpirits:seed.RivalSpirits)
                {
                    foreach(ushort move in p.SkillIds.Where(x=>x>0 && !tested.Contains(x)))
                    {
                        var test=seed.Copy();
                        if(own) test.MyActiveIndex=p.Index; else test.RivalActiveIndex=p.Index;
                        var caster=own?test.MyActive!:test.RivalActive!;
                        var opponent=own?test.RivalActive!:test.MyActive!;
                        caster.SetKnownPp(Array.IndexOf(caster.SkillIds,move),(byte)catalog.Skill(move)!.PpMax);
                        opponent.Hp=opponent.MaxHp;
                        opponent.SkillIds[0]=1763;opponent.SetKnownPp(0,5);
                        var smoke=new BattleSimulation(catalog,test,new("loadout",[]));
                        smoke.Play(own?move:1763,own?1763:move);
                        tested.Add(move);
                    }
                }
            }
            reports.Add($"\n## {local:HH:mm:ss} · {match.Outcome}\n");
            reports.Add("| 回合 | 对位 | 两回合搜索 | 该行动最坏回应 | 下一步示例（我 / 敌） | 记录动作 | 记录动作与首选的保底分差 |");
            reports.Add("|---|---|---|---|---|---|---:|");
            for(int i=0;i<match.Steps.Length;i++)
            {
                var step=match.Steps[i];
                steps++;
                try
                {
                    var state=BattleAdviceChecks.RestorePosition(step);
                    var a=state.MyActive!;var b=state.RivalActive!;
                    if(!state.MySpirits.Any(q=>!q.Died) || !state.RivalSpirits.Any(q=>!q.Died)) continue;
                    var sim=new BattleSimulation(catalog,state,new("day",[]));
                    sim.History(match.Steps.Take(i),step.Before);
                    var watch=Stopwatch.StartNew();
                    var result=TwoPlyBattleSearch.Search(sim,catalog,gpu);
                    times.Add(watch.Elapsed.TotalMilliseconds);
                    leaves+=result.EvaluatedLeaves;
                    int row=result.RootMinIndex,col=result.RootReplyIndex;
                    var selected=result.MineActions[row];
                    foreach(int candidate in result.Commands) if(candidate>0) executed.Add(candidate);
                    if(a.Died) replacements++;
                    else if(result.Commands[row]<0) swaps++;
                    var actual=step.Actions.FirstOrDefault(x=>x.Side=="Mine" && x.Kind is "Skill" or "Switch");
                    int? command=actual?.Kind=="Switch"?-actual.SwitchTo:(int?)actual?.Skill;
                    int index=command==null?-1:Array.IndexOf(result.Commands,command.Value);
                    string observed=command is null?"—":command<0?$"换#{-command}":Skill((uint)command);
                    string diff="—";
                    if(index>=0)
                    {
                        compared++;
                        if(index==row) same++;
                        double floor=Enumerable.Range(0,result.RivalActions.Length).Min(j=>result.Opening[index,j]);
                        diff=(result.Value-floor).ToString("0.0");
                    }
                    // Held-out outcomes are read only after choosing, never used by Search.
                    var enemy=step.Actions.FirstOrDefault(x=>x.Side=="Rival" && x.Kind is "Skill" or "Switch");
                    if(!a.Died && !b.Died && index>=0 && command is >0 && enemy?.Skill is uint skill &&
                        sim.LegalActions(false).Contains((int)skill) && actual is {Miss:false,Critical:false} &&
                        !enemy.Miss && !enemy.Critical)
                    {
                        var trial=sim.Fork();
                        trial.Play(command.Value,(int)skill);
                        pairs++;
                        foreach(bool own in new[]{true,false})
                        {
                            var active=own?a:b;
                            var expected=(own?step.After.Mine:step.After.Rival).Single(q=>q.Index==active.Index);
                            var simulated=(own?trial.State.MySpirits:trial.State.RivalSpirits).Single(q=>q.Index==active.Index);
                            error+=Math.Abs(simulated.Hp-expected.Hp);
                            if(expected.Hp==0) kos++;
                            if(simulated.Died) predicted++;
                            if(simulated.Died && expected.Hp==0) matched++;
                        }
                    }
                    string label=$"R{step.Round}"+(a.Died?" 补位":b.Died?" 敌补位":"");
                    string line=$"| {label} | {Pet(a.Id)} / {Pet(b.Id)} | {selected} | {result.RivalActions[col]} | {result.ContinuationPlans[row*result.RivalActions.Length+col]} | {observed} | {diff} |";
                    reports.Add(line);
                    if((step.Round==1 || a.Id==2378 && b.Id==2378) && !a.Died && !b.Died)
                    {
                        var alternatives=Enumerable.Range(0,result.Commands.Length).Select(k=>
                            (Name:result.MineActions[k],Floor:Enumerable.Range(0,result.RivalActions.Length).Min(j=>result.Opening[k,j])));
                        reports.Add("| 备选保底分 | "+string.Join("，",alternatives.OrderByDescending(x=>x.Floor).Select(x=>$"{x.Name} {x.Floor:F1}"))+" | | | | | |");
                    }
                    if(i==0) Console.WriteLine($"{local:HH:mm:ss} {line}");
                }
                catch(Exception ex) when(ex is ArgumentException or InvalidOperationException or NotSupportedException)
                {
                    failures++;
                    Console.Error.WriteLine($"{local:HH:mm:ss} R{step.Round} {ex.Message}");
                    reports.Add($"| R{step.Round} | 推演失败 | {ex.Message} | | | | |");
                }
            }
        }
        var skills=loadouts.Values.SelectMany(v=>v).Distinct().ToArray();
        int missing=skills.Count(x=>catalog.Skill(x)==null);
        if(matches==0 || missing>0 || failures>0) Environment.ExitCode=2;
        times.Sort();
        double Time(double q)=>times.Count==0?0:times[(int)((times.Count-1)*q)];
        string summary=$"{matches} 局，{loadouts.Count} 种宠物，{skills.Length} 个技能，独立试放 {tested.Count}，缺少分支 {missing}。{steps} 条记录，完成 {times.Count}，失败 {failures}，其中我方补位 {replacements}，建议主动换宠 {swaps}。可比 {compared}，同选 {same}。";
        string speed=$"{(gpu==null?"CPU":"CPU 结算 + CUDA 矩阵校验")}，次轮组合 {leaves:N0}，单局面中位 {Time(.5):F1} ms，P95 {Time(.95):F1} ms，批次 {timer.Elapsed.TotalSeconds:F1} s。";
        Console.WriteLine(summary);Console.WriteLine(speed);
        string validation=$"对照 {pairs} 组双方有明确技能且首个技能未标注未中或暴击的记录，按记录招式单独推演一次。前台每只精力平均绝对误差 {error/Math.Max(1,2.0*pairs):F1}，实际阵亡 {kos}，预测阵亡 {predicted}，命中 {matched}。我方首层候选覆盖 {executed.Count} 个技能。";
        Console.WriteLine(validation);
        var head=new List<string>{$"# {day:yyyy-MM-dd} 对局选择复算（北京时间）","",summary,"",speed,"",validation,"",
            "逐步从行动前状态重新推演。分差按同一局面两种选择各自最差回应计算，正值表示搜索首选的估分较高。记录动作取首个己方技能或换宠，可能包含被动触发。空白和无法核对的动作不参与比较。没有实际出招的局面仅供试算。","",
            "同速各半，按纯策略保底分选招。取中间伤害，随机标记、驱逐与部分续段使用单一情景，缺失对手面板用种族估算。技能覆盖按主动分支统计，未验证全部血脉、联动和随机效果。分值不能换算成胜率。","",
            "## 双方出现过的配招（按种族合并）",""};
        foreach(var (id,ids) in loadouts)
            head.Add($"- {Pet(id)}　"+string.Join("、",ids.Select(x=>$"{Skill(x)}（{x}）"+(catalog.Skill(x)==null?"缺失":BattleSimulation.HasDedicatedRule(x)?"":"通用解析"))));
        Directory.CreateDirectory("artifacts/BattleLab");
        File.WriteAllLines($"artifacts/BattleLab/choices-{day:yyyyMMdd}.md",head.Concat(reports),new UTF8Encoding(true));
    }
}


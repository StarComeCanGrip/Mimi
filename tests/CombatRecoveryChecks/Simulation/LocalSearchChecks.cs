using System.Diagnostics;
using System.Text;
using System.Text.Json;
using MxClient.Core.Combat;

internal static class LocalSearchChecks
{
    internal static void Run(DateOnly day,CombatCatalog catalog,bool full,string output)
    {
        var stats=new List<double>();
        var lines=new List<string>{"# 本地cuda推理复算", "", "逐次使用行动前状态。综合分按首发防控组最低分 75% 和非防控组最低分 25% 计算。无防控候选时只用最低分。",""};
        int failed=0,waiting=0,replacements=0,four=0,fallback=0,partial=0;
        foreach(var path in new[]{day.AddDays(-1),day}.SelectMany(x=>Directory.GetFiles(BattleExperienceStore.Root,$"{x:yyyyMMdd}-*.json")).Order())
        {
            var match=JsonSerializer.Deserialize<BattleExperience>(File.ReadAllText(path))!;
            var time=match.EndedUtc.AddHours(8);
            if(DateOnly.FromDateTime(time)!=day) continue;
            for(int i=0;i<match.Steps.Length;i++)
            {
                var step=match.Steps[i];
                if(!full && i>0) continue;
                var state=BattleAdviceChecks.RestorePosition(step);
                if(state.RivalActive!.Died && !state.MyActive!.Died) continue;
                state.SimHistory=BattleSimulation.RecordedEvents(match.Steps.Take(i));
                var watch=Stopwatch.StartNew();
                try
                {
                    var board=AdviceBoard.Capture(state,catalog,null) with {Simulation=new(state,catalog)};
                    if(!state.MyActive!.Died && HardControl.Active(state.MyActive))
                    {
                        var sim=new BattleSimulation(catalog,state,new("control",[]));
                        if(board.HasActions || sim.LegalActions(true) is not [0])
                            throw new InvalidOperationException("受控时仍有出招或换宠选项");
                        waiting++;
                        lines.Add($"{time:HH:mm:ss} R{step.Round} 硬控停动，无技能或换宠指令。\n");
                        continue;
                    }
                    var result=AdviceProviders.CudaOnly.DecideAsync(board,default).GetAwaiter().GetResult()!;
                    if(!board.StillLegal(board,result) || state.MyActive!.Died && result.Slot>=0)
                        throw new InvalidOperationException("未通过行动栏复核");
                    if(state.MyActive.Died) replacements++;
                    if(result.SearchDepth>=4) four++;
                    if(result.LocalFallback) fallback++;
                    if(result.PartialMoves.Length!=0) partial++;
                    stats.Add(watch.Elapsed.TotalMilliseconds);
                    string line=$"{time:HH:mm:ss} R{step.Round} {AdviceSummary.ActionName(board,result)} {result.Reason}，耗时 {stats[^1]:F0} ms";
                    if(i==0 || state.MyActive.Died) Console.WriteLine(line);
                    lines.Add(line+"\n");
                    if(i==0 && !result.LocalFallback && !result.Reason.Contains("估算")) Opening(state,catalog,lines);
                }
                catch(Exception e)
                {
                    failed++;
                    string line=$"{time:HH:mm:ss} R{step.Round} {e.Message}";
                    Console.WriteLine(line);
                    lines.Add(line+"\n");
                }
            }
        }
        if(stats.Count==0) throw new InvalidOperationException("无可复算的记录");
        double cold=stats[0];
        stats.Sort();
        string summary=$"复算 {stats.Count}，至少四回合 {four}，含未定效果 {partial}，回退 {fallback}，其中补位 {replacements}，另有硬控停动 {waiting}，失败 {failed}，首次 {cold:F0} ms，中位 {(stats[(stats.Count-1)/2]+stats[stats.Count/2])/2:F0} ms，P95 {stats[(int)Math.Ceiling(.95*stats.Count)-1]:F0} ms，最大 {stats[^1]:F0} ms";
        Console.WriteLine(summary);
        lines.Insert(2,summary+"\n");
        Directory.CreateDirectory(output);
        File.WriteAllLines(Path.Combine(output,$"local-{day:yyyyMMdd}.md"),lines,new UTF8Encoding(true));
        if(failed>0) Environment.ExitCode=2;
    }

    private static void Opening(BattleState state,CombatCatalog catalog,List<string> lines)
    {
        var sim=new BattleSimulation(catalog,state,new("opening",[]));
        var replies=sim.LegalActions(false);
        var trial=TwoPlyBattleSearch.Search(sim,catalog);
        var guard=Enumerable.Range(0,replies.Length).Where(j=>BattleSearch.OpeningGuard(state,catalog,replies[j])).ToArray();
        lines.Add("两回合对照，识别到的防控为 "+string.Join("、",guard.Select(j=>trial.RivalActions[j]))+"\n");
        lines.Add("|动作|原保底|对防控|不开防|综合|对防控时的第二回合示例|");
        lines.Add("|---|---:|---:|---:|---:|---|");
        for(int i=0;i<trial.Commands.Length;i++)
        {
            double floor=Enumerable.Range(0,replies.Length).Min(j=>trial.Opening[i,j]);
            double? g=guard.Select(j=>(double?)trial.Opening[i,j]).Min();
            double? other=Enumerable.Range(0,replies.Length).Except(guard).Select(j=>(double?)trial.Opening[i,j]).Min();
            string follow=guard.Length==0?"":trial.ContinuationPlans[i*replies.Length+guard.MinBy(j=>trial.Opening[i,j])];
            lines.Add($"|{trial.MineActions[i]}|{floor:F1}|{g:F1}|{other:F1}|{BattleSearch.Combine(other,g):F1}|{follow}|");
        }
        lines.Add("");
    }
}

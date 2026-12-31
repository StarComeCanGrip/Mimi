using System.Text;
using System.Text.Json;
using MxClient.Core.Combat;

internal static class CatalogMoveChecks
{
    internal static void Run(CombatCatalog catalog,string output)
    {
        var rows=new List<string>{"编号\t名称\t检查结果"};
        int skipped=0,partial=0,unknown=0,dedicated=0,failed=0;
        var seed=BattleLab.Load(new([], [new(2811,1000,[1994],410)], [new(2378,1000,[247],250)]),catalog);
        foreach(var move in catalog.AllSkills.OrderBy(m=>m.Id))
        {
            string label;
            if(move.Id>ushort.MaxValue || move.PpMax<=0)
            {
                skipped++;
                label="非可选槽位（无PP或超出技能编号范围）";
            }
            else try
            {
                var state=seed.Copy();
                state.MyActive!.SkillIds[0]=(ushort)move.Id;
                state.MyActive.SetKnownPp(0,(byte)move.PpMax);
                var sim=new BattleSimulation(catalog,state,new("catalog",[]));
                if(!sim.LegalActions(true).Contains((int)move.Id)) throw new Exception("候选缺失");
                var turn=sim.Play((int)move.Id,247);
                if(!turn.Actions.Any(x=>x.StartsWith("我"+move.Name))) throw new Exception("未出手");
                if(sim.Unresolved) { unknown++; label="效果未定"; }
                else if(sim.PartialMoves.Length>0) { partial++;label="部分效果"; }
                else if(BattleSimulation.HasDedicatedRule((int)move.Id)) {dedicated++;label="专用分支"; }
                else label="通用规则";
            }
            catch(Exception e)
            {
                label="失败 "+e.Message;
                failed++;
                Console.WriteLine($"{move.Id} {move.Name} {label}");
            }
            rows.Add($"{move.Id}\t{move.Name}\t{label}");
        }
        Directory.CreateDirectory(output);
        File.WriteAllLines(Path.Combine(output,"catalog-check.tsv"),rows,new UTF8Encoding(true));
        int casts=catalog.SkillCount-skipped;
        Console.WriteLine($"目录 {catalog.SkillCount}，非可选 {skipped}，试放 {casts}，专用 {dedicated}，通用 {casts-dedicated-partial-unknown-failed}，部分 {partial}，效果未定 {unknown}，异常 {failed}");
        var seen=new HashSet<(uint,ushort)>();
        int battles=0,stopped=0,projected=0;
        var historical=new List<string>{"种族\t技能编号\t技能\t结果"};
        foreach(var path in Directory.GetFiles(BattleExperienceStore.Root,"*.json"))
        {
            var match=JsonSerializer.Deserialize<BattleExperience>(File.ReadAllText(path))!;
            battles++;
            foreach(var step in match.Steps)
            foreach(var pet in step.Before.Mine.Concat(step.Before.Rival))
            foreach(var m in pet.Moves())
            {
                if(m.Id==0 || !seen.Add((pet.Species,m.Id))) continue;
                try
                {
                    var state=seed.Copy();
                    var actor=state.MyActive!;
                    actor.Id=pet.Species;
                    actor.SkillIds[0]=m.Id;
                    actor.SetKnownPp(0,(byte)(catalog.Skill(m.Id)?.PpMax??1));
                    var sim=new BattleSimulation(catalog,state,new("historical",[]));
                    sim.Play(m.Id,247);
                    string status=sim.Unresolved?"效果未定":sim.PartialMoves.Length>0?"部分效果":"已执行";
                    historical.Add($"{pet.Species}\t{m.Id}\t{catalog.Skill(m.Id)?.Name}\t{status}");
                    if(sim.Unresolved) stopped++;
                    else if(sim.PartialMoves.Length>0) projected++;
                }
                catch(Exception e) {failed++;Console.WriteLine($"{pet.Species} {m.Id} {e.Message}");}
            }
        }
        File.WriteAllLines(Path.Combine(output,"loadout-check.tsv"),historical,new UTF8Encoding(true));
        Console.WriteLine($"战报 {battles}，不同配对 {seen.Count}，技能 {seen.Select(x=>x.Item2).Distinct().Count()}，部分 {projected}，效果未定 {stopped}，累计异常 {failed}");
        if(failed>0) Environment.ExitCode=2;
    }
}

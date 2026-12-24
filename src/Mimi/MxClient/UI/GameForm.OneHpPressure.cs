using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Huiying;
using MxClient.Core.Combat;
using MxClient.UI.Recovered;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private async Task<(string Message, bool Ok)> RunOneHpHealthPressureAsync(BattleRoutineSession fight, HealthPressurePlanForm.Selection[] selected, CancellationToken ct)
    {
        TeamPet[] originalTeam = JJbV0t7Qwi();
        if (originalTeam.Length == 0 || originalTeam.Any(p => p.CatchTime == 0) || selected.Length == 0)
            throw new InvalidOperationException("请先刷新背包并勾选需要压1血的宠物");
        var roster = new OneHpRecoverySession(this, fight, originalTeam);
        var completed = new List<OneHpPetKey>();
        var missingSkills = new HashSet<(int Species, ushort Skill)>();
        var missingPp = new HashSet<string>();
        bool missingRevivePotion = false;
        OneHpPetKey[] previousHelpers = [];
        string? failure = null;

        string RevivalWarning() => missingRevivePotion ? "\n有候选辅助为0血且缺小瓶HP药剂，已跳过。" : "";
        string PpWarning() => missingPp.Count == 0 ? "" : "\n\nPP准备未完成：\n" + string.Join("\n", missingPp.Take(5))
            + "\n请补充普通PP泉水/巫医PP药，或在游戏中补好辅助技能PP后重试。";
        void RecordMissingPp(TeamPet pet, ushort skill, int minimum) => missingPp.Add(
            $"{gVLVK0sgtU(pet.Species)}【{fight.GetRoutineWatcher().Catalog?.Skill(skill)?.Name ?? "技能"}】剩余{pet.Skills.First(s => s.Id == skill).Pp}PP，需要{minimum}PP");
        string SkillName(ushort skill) => fight.GetRoutineWatcher().Catalog?.Skill(skill)?.Name ?? skill switch
        {
            1734 => "金铠破阵",
            1710 => "春暖花开",
            1449 => "压榨",
            _ => "引商和弦"
        };
        string SkillWarning() => missingSkills.Count == 0 ? "" : "\n\n检测到以下辅助尚未携带对应技能：\n"
            + string.Join("\n", missingSkills.Take(5).Select(p => gVLVK0sgtU(p.Species) + " →【" + SkillName(p.Skill) + "】"))
            + "\n请在游戏【宠物 → 技能配置】中，为其中任意一只手动配置对应技能，再重新点击【压1血】。未到学习等级时，请先升级或换一只辅助。";
        int[]? Features(int species) => fight.GetRoutineWatcher().Catalog?.Spirit((uint)species)?.Features;

        try
        {
            try
            {
                if (await roster.ResumeRosterRecoveryAsync(ct))
                    return ("已恢复上次中断任务的原阵容，请重新勾选压血目标。", false);
                TeamPet[] freshTeam = await roster.ReadRoutineRosterAsync(ct);
                if (!PressureOneHp.HasExactRoster(freshTeam, originalTeam.OrderBy(p => p.Slot).Select(OneHpPetKey.Of).ToArray()))
                    throw new InvalidOperationException("切场后背包阵容已变化，请刷新后重选。");
                OneHpPetKey[] goals = selected.Select(s => OneHpPetKey.Of(s.Pet)).ToArray();
                Dictionary<OneHpPetKey, TeamPet> originalPets = freshTeam.ToDictionary(OneHpPetKey.Of);
                if (goals.Distinct().Count() != goals.Length || goals.Any(key => !originalPets.ContainsKey(key)))
                    throw new InvalidOperationException("目标实例已变化，请刷新后重选");
                completed.AddRange(goals.Where(key => originalPets[key].BagHp == 1));
                if (completed.Count == goals.Length)
                    return ($"已核对背包，勾选的{completed.Count}只宠物都已是裸1血。", true);
                SetStatus("压1血 · 正在收齐仓库列表…");
                ArchivePet[] warehouse = await roster.ReadRoutineWarehouseAsync(ct);
                ArchivePet[] pool = freshTeam.Select(p => new ArchivePet((uint)p.Species, gVLVK0sgtU(p.Species), p.Level, 0, p.CatchTime))
                    .Concat(warehouse).DistinctBy(p => (p.Species, p.Instance)).Where(p => p.Instance.HasValue && p.Instance.Value != 0).ToArray();
                foreach (OneHpPetKey goal in goals.Except(completed).ToArray())
                {
                    missingSkills.Clear();
                    missingPp.Clear();
                    missingRevivePotion = false;
                    ct.ThrowIfCancellationRequested();
                    TeamPet[] currentTeam = await roster.SetRoutineRosterAsync(previousHelpers.Length == 3
                        ? [previousHelpers[0], goal, previousHelpers[1], previousHelpers[2]] : [goal], ct);
                    if (currentTeam.Single(p => OneHpPetKey.Of(p) == goal).BagHp == 1)
                    {
                        completed.Add(goal);
                        continue;
                    }
                    await roster.ReviveRoutinePetAsync(goal, ct);
                    SetStatus("压1血 · " + gVLVK0sgtU(goal.Species) + " · 自动查找压血宠…");
                    TeamPet? drain = null;
                    ushort drainSkill = 0;
                    foreach (ArchivePet candidate in pool.Where(p => PressureOneHp.DrainSpecies.Contains((int)p.Species) && !goals.Contains(GetRequiredArchivePetKey(p)))
                        .OrderBy(p => previousHelpers.Length == 3 && GetRequiredArchivePetKey(p) == previousHelpers[0] ? 0 : 1)
                        .ThenByDescending(p => originalPets.TryGetValue(GetRequiredArchivePetKey(p), out TeamPet pet) && pet.BagHp > 0 && PressureOneHp.DrainSkill(pet) != 0)
                        .ThenByDescending(p => originalPets.ContainsKey(GetRequiredArchivePetKey(p))).ThenByDescending(p => p.Level))
                    {
                        OneHpPetKey key = GetRequiredArchivePetKey(candidate);
                        roster.RegisterRecoveryPet(key);
                        TeamPet[] team = await roster.SetRoutineRosterAsync(new[] { key, goal }.Concat(previousHelpers.Skip(1)).Distinct().ToArray(), ct);
                        TeamPet current = team.Single(p => OneHpPetKey.Of(p) == key);
                        ushort wanted = PressureOneHp.DrainSkill(current);
                        if (wanted == 0)
                            wanted = PressureOneHp.DrainSkill(current, 0);
                        if (wanted == 0)
                        {
                            missingSkills.Add((key.Species, (ushort)(key.Species is 2330 or 2604 ? 1734 : 1449)));
                            continue;
                        }
                        TeamPet? prepared = PressureOneHp.HasSkill(current, wanted, 3) ? current
                            : await roster.EnsureRoutineSkillPpAsync(key, wanted, 3, ct);
                        if (prepared == null)
                        {
                            RecordMissingPp(current, wanted, 3);
                            continue;
                        }
                        drain = await roster.PrepareLivingRoutinePetAsync(prepared, ct);
                        if (drain != null)
                        {
                            drainSkill = wanted;
                            break;
                        }
                        missingRevivePotion = true;
                    }
                    if (drain == null)
                        throw new InvalidOperationException("压血辅助未准备完成。" + PpWarning() + SkillWarning() + RevivalWarning()
                            + (missingPp.Count == 0 && missingSkills.Count == 0 && !missingRevivePotion ? "\n仓库需准备一只携带【压榨】或【金铠破阵】的非目标辅助。" : ""));
                    OneHpPetKey drainKey = OneHpPetKey.Of(drain);
                    missingSkills.Clear();
                    missingPp.Clear();
                    missingRevivePotion = false;
                    TeamPet? transition = null;
                    foreach (ArchivePet candidate in warehouse.Where(p => !originalPets.ContainsKey(GetRequiredArchivePetKey(p)) && GetRequiredArchivePetKey(p) != drainKey &&
                        p.Level >= 1 && p.Level <= 20 && !PressureOneHp.IsGrass(Features((int)p.Species)) &&
                        !PressureOneHp.DrainSpecies.Contains((int)p.Species) && !PressureOneHp.HealerSpecies.Contains((int)p.Species))
                        .OrderBy(p => previousHelpers.Length == 3 && GetRequiredArchivePetKey(p) == previousHelpers[2] ? 0 : 1)
                        .ThenBy(p => p.Level).ThenBy(_ => Random.Shared.Next()))
                    {
                        OneHpPetKey key = GetRequiredArchivePetKey(candidate);
                        roster.RegisterRecoveryPet(key);
                        TeamPet[] team = await roster.SetRoutineRosterAsync(new[] { drainKey, goal }
                            .Concat(previousHelpers.Skip(1).Take(1).Where(k => k != key)).Append(key).Distinct().ToArray(), ct);
                        transition = await roster.PrepareLivingRoutinePetAsync(team.Single(p => OneHpPetKey.Of(p) == key), ct);
                        if (transition != null)
                            break;
                        missingRevivePotion = true;
                    }
                    if (transition == null)
                        throw new InvalidOperationException("没有可用的1～20级非草过渡宠（不挑原队伍或辅助）。" + RevivalWarning());
                    OneHpPetKey transitionKey = OneHpPetKey.Of(transition);
                    missingRevivePotion = false;
                    OneHpHealer? healer = null;
                    foreach (ArchivePet candidate in pool.Where(p => PressureOneHp.HealerSpecies.Contains((int)p.Species) && !goals.Contains(GetRequiredArchivePetKey(p)) &&
                        GetRequiredArchivePetKey(p) != drainKey && GetRequiredArchivePetKey(p) != transitionKey)
                        .OrderBy(p => previousHelpers.Length == 3 && GetRequiredArchivePetKey(p) == previousHelpers[1] ? 0 : 1)
                        .ThenByDescending(p => originalPets.TryGetValue(GetRequiredArchivePetKey(p), out TeamPet pet) && pet.BagHp > 0 && PressureOneHp.HasSkill(pet, (ushort)(p.Species == 3244 ? 3453 : 1710)))
                        .ThenBy(p => p.Species == 3244 ? 1 : 0).ThenByDescending(p => originalPets.ContainsKey(GetRequiredArchivePetKey(p))).ThenByDescending(p => p.Level))
                    {
                        OneHpPetKey key = GetRequiredArchivePetKey(candidate);
                        if (key.Species != 3244 && PressureOneHp.IsGrass(Features(goal.Species)))
                            continue;
                        roster.RegisterRecoveryPet(key);
                        TeamPet[] team = await roster.SetRoutineRosterAsync([drainKey, goal, key, transitionKey], ct);
                        ushort wanted = (ushort)(key.Species == 3244 ? 3453 : 1710);
                        TeamPet current = team.Single(p => OneHpPetKey.Of(p) == key);
                        if (!PressureOneHp.HasSkill(current, wanted, 0))
                        {
                            missingSkills.Add((key.Species, wanted));
                            continue;
                        }
                        SetStatus("压1血 · 核对补50宠 " + gVLVK0sgtU(key.Species) + "…");
                        if (key.Species == 3244 && (!current.BagMaxHp.HasValue || PressureOneHp.ChordAmount(current.BagMaxHp.Value + 50) != 50))
                            continue;
                        TeamPet? prepared = PressureOneHp.HasSkill(current, wanted) ? current
                            : await roster.EnsureRoutineSkillPpAsync(key, wanted, 1, ct);
                        if (prepared == null)
                        {
                            RecordMissingPp(current, wanted, 1);
                            continue;
                        }
                        prepared = await roster.PrepareLivingRoutinePetAsync(prepared, ct);
                        if (prepared == null)
                        {
                            missingRevivePotion = true;
                            continue;
                        }
                        healer = PressureOneHp.SelectHealer(prepared, team, Features);
                        if (healer != null)
                            break;
                    }
                    if (healer == null)
                        throw new InvalidOperationException("仓库中没有可用的固定补50宠：需已携带春暖花开且场下无草/神草，或俄尔普斯的15%回复量恰好为50。" + PpWarning() + SkillWarning() + RevivalWarning());
                    OneHpPetKey healerKey = OneHpPetKey.Of(healer.Pet);
                    OneHpPetKey[] expectedRoster = [drainKey, goal, healerKey, transitionKey];
                    TeamPet[] battleTeam = await roster.SetRoutineRosterAsync(expectedRoster, ct);
                    previousHelpers = [drainKey, healerKey, transitionKey];
                    fight.SetExpectedRoutineRoster(battleTeam);
                    SetStatus($"压1血 · {gVLVK0sgtU(drainKey.Species)} → {gVLVK0sgtU(goal.Species)} → {gVLVK0sgtU(healerKey.Species)}");
                    await fight.StartRoutineBattleAsync(117000u, ct);
                    if (fight.GetRoutineBattleState().MyGuardian != 50)
                        throw new InvalidOperationException($"本局守护加成是{fight.GetRoutineBattleState().MyGuardian}，当前固定补50方案仅适用守护加50");
                    if (fight.GetRoutineBattleState().MySpirits.Any(p => p.Hp == 0) || fight.Pet(4, transitionKey.Species).TalentId != 0)
                        throw new InvalidOperationException("辅助入场状态异常，或低级过渡宠有未知血脉，未继续压血");
                    if (healer.Kind == OneHpHealKind.Spring && battleTeam.Where(p => p.Slot != 3).Any(p => PressureOneHp.IsGrass(Features(p.Species))))
                        throw new InvalidOperationException("实际阵容含场下草/神草，春暖不能固定补50");
                    if (healer.Kind == OneHpHealKind.Chord && PressureOneHp.ChordAmount(fight.Pet(3, healerKey.Species).MaxHp) != 50)
                        throw new InvalidOperationException("俄尔普斯实际战斗精力上限不满足固定补50");
                    for (int cast = 0; cast < 3; cast++)
                    {
                        (int, int)[] bench = fight.GetRoutineBattleState().MySpirits.Where(p => p.Index != 1).Select(p => ((int)p.Index, (int)p.Hp)).ToArray();
                        int drainSlot = PressureOneHp.NextDrainSlot(drainSkill, bench);
                        if (drainSlot == 0)
                            break;
                        await fight.UseRoutineSkillAsync(1, drainKey.Species, drainSkill, ct);
                        if (fight.Pet(drainSlot, battleTeam.Single(p => p.Slot == drainSlot).Species).Hp != 1 ||
                            fight.GetRoutineBattleState().MySpirits.Any(p => p.Index != 1 && p.Hp == 0))
                            throw new InvalidOperationException("压血结算与预期不符，已停止继续出招");
                    }
                    if (fight.GetRoutineBattleState().MySpirits.Where(p => p.Index != 1).Any(p => p.Hp != 1))
                        throw new InvalidOperationException("没有确认目标、奶宠与过渡宠均到战内1血");
                    SetStatus("压1血 · 切低级过渡宠，等待阵亡后免费换入奶宠…");
                    await fight.SwitchRoutinePetAsync(4, transitionKey.Species, ct);
                    for (int cast = 0; fight.Pet(4, transitionKey.Species).Hp > 0 && cast < 2; cast++)
                    {
                        ushort skill = fight.Pet(4, transitionKey.Species).SkillIds.FirstOrDefault(id => id != 0 && IsSafeTransitionAttack(fight, id));
                        if (skill == 0)
                            throw new InvalidOperationException("过渡宠未阵亡且无合适普通攻击，已停止，请改用更低级的过渡宠");
                        await fight.UseRoutineSkillAsync(4, transitionKey.Species, skill, ct);
                    }
                    if (fight.Pet(4, transitionKey.Species).Hp != 0)
                        throw new InvalidOperationException("过渡宠仍未阵亡，未冒险换入1血奶宠");
                    await fight.SwitchRoutinePetAsync(3, healerKey.Species, ct);
                    if (fight.Pet(2, goal.Species).Hp != 1)
                        throw new InvalidOperationException("补血前目标已不为1血");
                    SetStatus("压1血 · 补50并核对目标51血…");
                    await fight.UseRoutineSkillAsync(3, healerKey.Species, healer.Skill, ct);
                    if (fight.Pet(2, goal.Species).Hp != 51)
                        throw new InvalidOperationException("补血后目标不是51血，可能有回血修正或技能条件变化；未标记成功");
                    await fight.CloseRoutineBattleAsync();
                    ushort? finalHp = await PressureOneHp.ReadSettledHpAsync(goal, expectedRoster, roster.ReadRoutineRosterAsync, ct);
                    if (finalHp != 1)
                        throw new InvalidOperationException("退战目标为" + (finalHp?.ToString() ?? "未知") + "血，未通过裸1血验收");
                    completed.Add(goal);
                    SetStatus($"压1血 · 已完成 {completed.Count}/{goals.Length}，{(completed.Count == goals.Length ? "正在归还辅助…" : "继续处理下一只…")}");
                }
            }
            catch (Exception ex)
            {
                failure = ct.IsCancellationRequested ? "已停止压1血" : ex.Message;
            }
        }
        finally
        {
            try
            {
                await fight.CloseOneHpBattleAsync();
                await roster.RestoreRoutineRosterAsync();
            }
            catch (Exception ex)
            {
                failure = (failure == null ? "" : failure + "\n") + "未完成原阵容恢复：" + ex.Message + "。恢复单已保留，下次点压1血会先恢复。";
            }
        }
        if (failure != null)
            return ($"已确认{completed.Count}只裸1血。{failure}", false);
        TeamPet[] finalTeam = await roster.ReadRoutineRosterAsync(ct);
        if (PressureOneHp.HasExactRoster(finalTeam, originalTeam.OrderBy(p => p.Slot).Select(OneHpPetKey.Of).ToArray()) &&
            !completed.Any(key => finalTeam.Single(p => OneHpPetKey.Of(p) == key).BagHp != 1))
            return ($"已完成{completed.Count}只压1血；已归还借出的辅助，并恢复原来的宠物和顺序。辅助配招保留。", true);
        return ("归还后血量或原队伍未通过最终核对，请检查背包。", false);
    }
}

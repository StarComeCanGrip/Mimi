using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Huiying;
using MxClient.Core.Combat;
using MxClient.Core.Pet.Recovered;
using MxClient.UI.Recovered;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private async Task<(string Message, bool Ok)> RunCustomHealthPressureAsync(BattleRoutineSession fight, PressurePlan plan, HealthPressurePlanForm.Selection[] selected, int guardianHp, CancellationToken ct)
    {
        if (selected.Length == 0)
            throw new InvalidOperationException("没有勾选宠物");
        TeamPet[] originalTeam = JJbV0t7Qwi();
        TeamPet? originalLead = originalTeam.FirstOrDefault(p => p.Slot == 1);
        if (originalLead == null || originalLead.CatchTime == 0 || selected.Any(s =>
            s.Pet.CatchTime == 0 || !originalTeam.Any(now => CyOVDXXsej(now, s.Pet) && now.Slot == s.Pet.Slot)))
            throw new InvalidOperationException("背包宠物或位置已变化，请刷新后重新选择");

        var bagTargets = new Dictionary<int, int>();
        foreach (var selection in selected)
        {
            TeamPet pet = selection.Pet;
            TeamPet current = originalTeam.Single(p => CyOVDXXsej(p, pet));
            if (!current.BagHp.HasValue || !current.BagMaxHp.HasValue || current.BagMaxHp.Value <= 0 || current.BagHp > current.BagMaxHp)
                throw new InvalidOperationException("未能确认目标宠物的背包精力");
            if (!PressurePotions.CanPrepareBattleTarget(selection.Ert0JXN0SRY(), guardianHp, current.BagMaxHp, current.BagHp))
                throw new InvalidOperationException($"{pet.Slot}号位的对局目标无法精确配药，请核对守护+{guardianHp}与背包上限");
            bagTargets.Add(pet.Slot, PressurePotions.BagTargetForBattle(selection.Ert0JXN0SRY(), guardianHp).Value);
        }

        var results = new List<string>();
        foreach (var selection in selected)
        {
            ct.ThrowIfCancellationRequested();
            TeamPet pet = selection.Pet;
            string name = t6FVuD9k15(pet);
            int bagTarget = bagTargets[pet.Slot];
            try
            {
                TeamPet current = await fight.ReadPressureBagPetAsync(pet);
                if (!current.BagHp.HasValue || !current.BagMaxHp.HasValue || current.BagMaxHp.Value <= 0 || current.BagHp.Value > current.BagMaxHp.Value)
                    throw new InvalidOperationException("未能确认当前背包血量或上限");
                ushort hp = current.BagHp.Value;
                cl5atN1WIo($"custom pressure prepare slot={pet.Slot} species={pet.Species} targetBattle={selection.Ert0JXN0SRY()} targetBag={bagTarget} bagHp={hp}/{current.BagMaxHp}");
                Dictionary<uint, int> stock = hp < bagTarget ? await fight.ReadPressureInventoryAsync(ct) : new Dictionary<uint, int>();
                PressurePotion[]? potions = PressurePotions.ForBagTargetFrom(hp, bagTarget, current.BagMaxHp.Value, stock);
                if (potions == null && hp > 0)
                {
                    int hpBefore = hp;
                    PetRoutineScope? scope = null;
                    try
                    {
                        if (pet.Slot != 1)
                            await fight.ApplyBagOperationAsync(new PlanOp(PlanAction.BagSwap, pet.Slot, pet.Species, 1u, (uint)originalLead.Species, pet.CatchTime, 1, 0u, 0, 0), CancellationToken.None, originalLead.CatchTime);
                        if (PetTalentCache.zb7yYG2I6WR((uint)pet.Species).Count > 0)
                        {
                            TeamPet lead = pet.Clone();
                            lead.Slot = 1;
                            scope = new PetRoutineScope(this, fight, lead);
                            await scope.PausePetRoutineAsync(ct);
                        }
                        ct.ThrowIfCancellationRequested();
                        SetStatus($"自定义压血 · {name} · 仅此1场，目标背包{bagTarget}血");
                        await fight.StartRoutineBattleAsync(800501u, ct, pet);
                        SpiritState spirit = fight.Pet(1, pet.Species);
                        if (spirit.MaxHp == 0)
                            throw new InvalidOperationException(name + " 未读到有效血量");
                        if (selection.Ert0JXN0SRY() > 0 && fight.GetRoutineBattleState().MyGuardian != guardianHp)
                            throw new InvalidOperationException($"本局守护加成{fight.GetRoutineBattleState().MyGuardian}，与准备时{guardianHp}不符，已停止并还原");
                        int battleHpBefore = spirit.Hp;
                        if (battleHpBefore > 0)
                            await fight.PressLeadHealthAsync(pet.Species, ct);
                        await fight.ClosePressureBattleAsync();
                        int battleHpAfter = fight.Pet(1, pet.Species).Hp;
                        TeamPet movedPet = pet.Clone();
                        movedPet.Slot = 1;
                        TeamPet settled = await fight.ReadPressureBagPetAsync(movedPet);
                        hp = settled.BagHp ?? throw new InvalidOperationException(name + " 未读到结算后的背包血量");
                        cl5atN1WIo($"custom pressure slot={pet.Slot} attempt=1 battleHp={battleHpBefore}->{battleHpAfter} bagHp={hpBefore}->{hp} targetBattle={selection.Ert0JXN0SRY()} targetBag={bagTarget}");
                    }
                    finally
                    {
                        string? restoreMessage = null;
                        try
                        {
                            try
                            {
                                await fight.ClosePressureBattleAsync();
                            }
                            finally
                            {
                                if (scope != null)
                                    restoreMessage = await scope.RestorePetRoutineAsync();
                            }
                        }
                        finally
                        {
                            try
                            {
                                if (pet.Slot != 1)
                                    await fight.RestorePressureLeadAsync(pet, originalLead, originalTeam);
                            }
                            finally
                            {
                                scope?.Dispose();
                                if (restoreMessage != null)
                                    throw new InvalidOperationException(restoreMessage);
                            }
                        }
                    }
                    current = await fight.ReadPressureBagPetAsync(pet);
                    if (current.BagHp != hp || !current.BagMaxHp.HasValue || current.BagMaxHp.Value <= 0 || hp > current.BagMaxHp.Value)
                        throw new InvalidOperationException("归位后的背包血量或上限已变化");
                    stock = hp < bagTarget ? await fight.ReadPressureInventoryAsync(ct) : new Dictionary<uint, int>();
                    potions = PressurePotions.ForBagTargetFrom(hp, bagTarget, current.BagMaxHp.Value, stock);
                }
                if (potions == null)
                    throw new InvalidOperationException($"背包{hp}血，目标{bagTarget}血，无法用HP药剂精确补齐（每只最多压1场）");
                await pnwW5Nhdd9(fight, potions, ct);
                foreach (PressurePotion potion in potions)
                {
                    ct.ThrowIfCancellationRequested();
                    TeamPet beforePotion = await fight.ReadPressureBagPetAsync(pet);
                    if (beforePotion.BagHp != hp || beforePotion.BagMaxHp != current.BagMaxHp || !beforePotion.BagMaxHp.HasValue || beforePotion.BagMaxHp.Value <= 0)
                        throw new InvalidOperationException("用药前的背包血量或上限已变化");
                    int expectedHp = PressurePotions.AfterPotion(hp, beforePotion.BagMaxHp.Value, potion);
                    if (expectedHp > bagTarget)
                        throw new InvalidOperationException("本次药剂会超过背包目标，已停止");
                    SetStatus("自定义压血 · " + name + " · 使用" + potion.Name);
                    await fight.ApplyBagOperationAsync(new PlanOp(PlanAction.BagItem, pet.Slot, pet.Species, potion.ItemId, 0u, pet.CatchTime, 1, 0u, 0, 0), ct, 0u, hp);
                    ushort? actualHp = (await fight.ReadPressureBagPetAsync(pet)).BagHp;
                    if (actualHp != expectedHp)
                        throw new InvalidOperationException($"用药后读到 {actualHp?.ToString() ?? "未知"} HP，预期 {expectedHp} HP");
                    cl5atN1WIo($"custom pressure potion slot={pet.Slot} item=0x{potion.ItemId:X8} bagHp={hp}->{actualHp.Value} targetBag={bagTarget}");
                    hp = actualHp.Value;
                }
                if (hp != bagTarget)
                    throw new InvalidOperationException("背包血量未达到目标");
                results.Add(selection.Ert0JXN0SRY() == 0 ? name + " · 背包0血 ✓" : $"{name} · 背包{hp}血／对局目标{selection.Ert0JXN0SRY()}（守护+{guardianHp}）✓");
            }
            catch (InvalidOperationException ex)
            {
                results.Add(name + " · " + ex.Message + "，已停止");
                return (string.Join("\n", results), false);
            }
        }
        ct.ThrowIfCancellationRequested();
        await fight.ReadPressureBagPetAsync(selected[0].Pet);
        TeamPet[] finalTeam = JJbV0t7Qwi();
        if (fight.IsRoutineSessionCurrent() && fight.IsRoutineSessionIdle() && !selected.Any(s =>
            !finalTeam.Any(p => p.Slot == s.Pet.Slot && CyOVDXXsej(p, s.Pet) && p.BagHp == bagTargets[s.Pet.Slot])))
            return (string.Join("\n", results), true);
        return (string.Join("\n", results) + "\n最终背包精力核对不符，请检查宠物。", false);
    }

    private async Task<(string Message, bool Ok)> RunSnowHealthPressureAsync(BattleRoutineSession fight, HealthPressurePlanForm.Selection[] selected, CancellationToken ct)
    {
        TeamPet[] originalTeam = JJbV0t7Qwi();
        OneHpPetKey[] goals = selected.Select(s => OneHpPetKey.Of(s.Pet)).ToArray();
        if (originalTeam.Length < 1 || originalTeam.Length > 6 || originalTeam.Any(p => p.CatchTime == 0) || goals.Length == 0 ||
            goals.Distinct().Count() != goals.Length || goals.Any(key => !originalTeam.Any(p => OneHpPetKey.Of(p) == key && SnowPressurePlan.IsTarget(p))))
            throw new InvalidOperationException("请刷新背包，并勾选需要压40血的光之雪莉。");
        var roster = new OneHpRecoverySession(this, fight, originalTeam);
        var completed = new HashSet<OneHpPetKey>();
        string? failure = null;
        try
        {
            try
            {
                if (await roster.ResumeRosterRecoveryAsync(ct))
                    return ("已恢复上次中断任务的原阵容，请重新勾选光雪压90血。", false);
                TeamPet[] currentTeam = await roster.ReadRoutineRosterAsync(ct);
                foreach (OneHpPetKey key in goals)
                    if (currentTeam.Single(p => OneHpPetKey.Of(p) == key).BagHp == 40)
                        completed.Add(key);
                ArchivePet[] pool = Array.Empty<ArchivePet>();
                if (completed.Count != goals.Length)
                {
                    SetStatus("光雪压90血 · 正在收齐仓库，查找固定扣血辅助…");
                    ArchivePet[] archive = await roster.ReadRoutineWarehouseAsync(ct);
                    pool = originalTeam.Select(p => new ArchivePet((uint)p.Species, gVLVK0sgtU(p.Species), p.Level, 0, p.CatchTime))
                        .Concat(archive).Where(p => p.Instance.HasValue && p.Instance.Value != 0)
                        .DistinctBy(p => (p.Species, p.Instance)).ToArray();
                }
                OneHpPetKey? previousHelper = null;
                foreach (OneHpPetKey goal in goals.Where(key => !completed.Contains(key)))
                {
                    ct.ThrowIfCancellationRequested();
                    if (previousHelper.HasValue)
                        await roster.SetRoutineRosterAsync([previousHelper.Value, goal], ct);
                    fight.SetExpectedRoutineRoster(await roster.SetRoutineRosterAsync([goal], ct));
                    TeamPet target = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == goal);
                    if (!target.BagHp.HasValue || !target.BagMaxHp.HasValue)
                        throw new InvalidOperationException("未读到光雪当前精力及上限，已停止。");
                    if (target.BagHp != 0)
                    {
                        if (!PressureOneHp.HasSkill(target, 1750, 0))
                            throw new InvalidOperationException(Dnwj84Mio6("光之雪莉需要携带【圣光祝福】以执行录制的归零步骤。"));
                        target = await roster.EnsureRoutineSkillPpAsync(goal, 1750, 1, ct, "光雪压90血")
                            ?? throw new InvalidOperationException("光雪【圣光祝福】PP不足，且没有可用的普通PP药，请先补好PP。");
                    }
                    SnowPressureHelper? helper = null;
                    var missing = new HashSet<string>();
                    var unavailable = new HashSet<string>();
                    foreach (ArchivePet candidate in pool.Where(p => SnowPressurePlan.CandidateSpecies.Contains((int)p.Species) && !goals.Contains(YftjOVMAxa(p)))
                        .OrderBy(p => Array.IndexOf(SnowPressurePlan.CandidateSpecies.ToArray(), (int)p.Species)).ThenByDescending(p => p.Level))
                    {
                        OneHpPetKey key = YftjOVMAxa(candidate);
                        roster.RegisterRecoveryPet(key);
                        fight.SetExpectedRoutineRoster(await roster.SetRoutineRosterAsync([goal, key], ct));
                        TeamPet helperPet = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == key);
                        SnowPressureRoute? route = SnowPressurePlan.RouteFor(helperPet, requirePp: false);
                        if (route == null)
                        {
                            missing.Add(gVLVK0sgtU(key.Species) + " →【" + L8MjLUyjvX(SnowPressurePlan.ExpectedSkill(key.Species)) + "】");
                            continue;
                        }
                        if (!SnowPressurePlan.ValidateTarget(target, route, target.BagHp != 0))
                        {
                            unavailable.Add($"{route.Name}方案需要光雪精力上限至少{route.InitialBagHp}");
                            continue;
                        }
                        TeamPet? prepared = await roster.EnsureRoutineSkillPpAsync(key, route.Skill, route.Casts, ct, "光雪压90血");
                        if (prepared == null)
                        {
                            unavailable.Add($"{gVLVK0sgtU(key.Species)}【{route.Name}】需{route.Casts}PP，请补充普通PP药或手动补好PP");
                            continue;
                        }
                        if (!prepared.BagHp.HasValue || !prepared.BagMaxHp.HasValue || prepared.BagMaxHp.Value == 0 || prepared.BagHp.Value > prepared.BagMaxHp.Value)
                        {
                            unavailable.Add("未读到" + gVLVK0sgtU(key.Species) + "当前精力");
                            continue;
                        }
                        if (prepared.BagHp == 0)
                        {
                            await Ps8W8AavS2(fight, [PressurePotions.ForTarget(30)[0]], ct);
                            await roster.ReviveRoutinePetAsync(key, ct);
                        }
                        helper = new SnowPressureHelper(prepared, route);
                        break;
                    }
                    if (helper == null)
                        throw new InvalidOperationException("未找到可用的固定扣血辅助。" + (missing.Count == 0 ? "" : "\n" + Dnwj84Mio6(string.Join("\n", missing.Take(7))))
                            + (unavailable.Count == 0 ? "" : "\n" + string.Join("\n", unavailable.Take(5)))
                            + (missing.Count + unavailable.Count == 0 ? "\n请准备西圣兽白鄂、元夕白鄂、西圣兽白虎、海皇波塞冬或冥焱炼狱犬等辅助。" : ""));
                    OneHpPetKey helperKey = OneHpPetKey.Of(helper.Pet);
                    previousHelper = helperKey;
                    SnowPressureRoute chosen = helper.Route;
                    PressurePotion[] potions = SnowPressurePlan.Potions(chosen);
                    await Ps8W8AavS2(fight, potions, ct);
                    fight.SetExpectedRoutineRoster(await roster.SetRoutineRosterAsync([goal, helperKey], ct));
                    target = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == goal);
                    if (target.BagHp != 0)
                    {
                        SetStatus("光雪压90血 · 执行录制的圣光祝福归零步骤…");
                        await fight.StartRoutineBattleAsync(800501u, ct);
                        await fight.UseRoutineSkillAsync(1, goal.Species, 1750, ct);
                        if (fight.Pet(1, goal.Species).Hp != 0)
                            throw new InvalidOperationException("本次NPC结算未将光雪归零，未继续用药或扣血。请检查录制方案及光雪状态。");
                        await fight.CloseOneHpBattleAsync();
                    }
                    TeamPet afterZero = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == goal);
                    if (!SnowPressurePlan.VerifyZeroBag(target, afterZero))
                        throw new InvalidOperationException("退战后未确认同一只光雪为0血，未继续用药。");
                    foreach (PressurePotion potion in potions)
                    {
                        ct.ThrowIfCancellationRequested();
                        TeamPet before = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == goal);
                        SetStatus($"光雪压90血 · 准备{chosen.InitialBagHp}血，使用{potion.Name}…");
                        await fight.ApplyBagOperationAsync(new PlanOp(PlanAction.BagItem, before.Slot, before.Species, potion.ItemId, 0u, before.CatchTime, 1, 0u, 0, 0), ct, 0u, before.BagHp);
                        TeamPet after = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == goal);
                        if (!SnowPressurePlan.VerifyPotion(before, after, potion))
                            throw new InvalidOperationException("用药回读与实际药效不符，已停止继续用药。");
                    }
                    TeamPet[] battleTeam = await roster.SetRoutineRosterAsync([helperKey, goal], ct);
                    fight.SetExpectedRoutineRoster(battleTeam);
                    target = battleTeam.Single(p => OneHpPetKey.Of(p) == goal);
                    if (target.BagHp != chosen.InitialBagHp)
                        throw new InvalidOperationException("光雪准备血量不符，未开始扣血。");
                    SetStatus($"光雪压90血 · {gVLVK0sgtU(helperKey.Species)}【{chosen.Name}】固定扣血…");
                    await fight.StartRoutineBattleAsync(117000u, ct);
                    if (fight.GetRoutineBattleState().MyGuardian != 50 || fight.GetRoutineBattleState().MySpirits.Count != 2 ||
                        fight.Pet(2, goal.Species).MaxHp != target.BagMaxHp + 50 || !SnowPressurePlan.VerifyBattleHp(chosen, 0, fight.Pet(2, goal.Species).Hp))
                        throw new InvalidOperationException("入场精力或守护加成不是已验证的+50方案，已停止扣血。");
                    for (int cast = 1; cast <= chosen.Casts; cast++)
                    {
                        await fight.UseRoutineSkillAsync(1, helperKey.Species, chosen.Skill, ct);
                        if (!SnowPressurePlan.VerifyBattleHp(chosen, cast, fight.Pet(2, goal.Species).Hp))
                            throw new InvalidOperationException($"第{cast}次【{chosen.Name}】后精力与固定扣血预期不符，未追加出招。");
                    }
                    await fight.CloseOneHpBattleAsync();
                    TeamPet finalTarget = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == goal);
                    if (!SnowPressurePlan.VerifyFinalBag(target, finalTarget))
                        throw new InvalidOperationException("退战后光雪为" + (finalTarget.BagHp?.ToString() ?? "未知") + "血，未通过裸40血验收。");
                    completed.Add(goal);
                    SetStatus($"光雪压90血 · 已确认{completed.Count}/{goals.Length}只，正在归还辅助…");
                }
            }
            catch (OperationCanceledException)
            {
                failure = "已停止光雪压90血。";
            }
            catch (Exception ex)
            {
                failure = ex.Message;
            }
        }
        finally
        {
            try
            {
                await fight.CloseOneHpBattleAsync();
            }
            catch (Exception ex)
            {
                failure = (failure == null ? "" : failure + "\n") + "收尾未确认：" + ex.Message;
            }
            try
            {
                await roster.RestoreRoutineRosterAsync();
            }
            catch (Exception ex)
            {
                failure = (failure == null ? "" : failure + "\n") + "原阵容尚未恢复：" + ex.Message + "。恢复单已保留，下次执行【光雪压90血】会先恢复；请先核对背包。";
            }
        }
        if (failure != null)
            return ($"已确认{completed.Count}只裸40血。\n{failure}", false);
        using var verify = new CancellationTokenSource(TimeSpan.FromSeconds(5.0));
        TeamPet[] finalTeam = await roster.ReadRoutineRosterAsync(verify.Token);
        if (PressureOneHp.HasExactRoster(finalTeam, originalTeam.OrderBy(p => p.Slot).Select(OneHpPetKey.Of).ToArray()) && completed.Count == goals.Length &&
            !completed.Any(key => !SnowPressurePlan.VerifyFinalBag(originalTeam.Single(p => OneHpPetKey.Of(p) == key), finalTeam.Single(p => OneHpPetKey.Of(p) == key))))
            return ($"已完成{completed.Count}只光雪压90血，已恢复原背包的宠物和顺序，并归还借出的辅助。", true);
        return ("归还后精力或原队伍未通过最终核对，请检查背包。", false);
    }

    private async Task<(string Message, bool Ok)> RunAodenuoSuppressionAsync(BattleRoutineSession fight, OneHpPetKey goal, CancellationToken ct)
    {
        TeamPet[] originalTeam = JJbV0t7Qwi();
        RoutineGate gate = AodenuoSuppression.CheckTeam(originalTeam, goal);
        if (gate.Blocked)
            throw new InvalidOperationException(gate.Reason);
        var roster = new OneHpRecoverySession(this, fight, originalTeam);
        string? failure = null;
        TeamPet? usedBefore = null;
        bool ppEmpty = false;
        ushort? settledHp = null;
        try
        {
            try
            {
                if (await roster.ResumeRosterRecoveryAsync(ct))
                    return ("已恢复上次压血任务的原阵容，请重新点击压防控。", false);
                TeamPet[] refreshed = await roster.ReadRoutineRosterAsync(ct);
                if (!AodenuoSuppression.TeammatesUnchanged(originalTeam, refreshed, goal))
                    throw new InvalidOperationException("背包已变化，请刷新后重试。");
                TeamPet target = refreshed.Single(p => OneHpPetKey.Of(p) == goal);
                ppEmpty = AodenuoSuppression.Pp(target) == 0;
                if (!ppEmpty || target.BagHp > 0)
                {
                    int potions = ppEmpty ? 0 : (await fight.ReadPressureInventoryAsync(ct)).GetValueOrDefault(16842754u);
                    if (!ppEmpty && potions < 1)
                        throw new InvalidOperationException("需要一瓶小瓶HP药剂供奥德诺归零后复活，请先补充药剂。");
                    if (target.BagHp > 0)
                    {
                        SetStatus("奥德诺压防控 · 暂存其他原队友，查找仓库替补…");
                        HashSet<OneHpPetKey> originalKeys = originalTeam.Select(OneHpPetKey.Of).ToHashSet();
                        ArchivePet[] warehouse = await roster.ReadRoutineWarehouseAsync(ct, reserveOnly: true);
                        var candidates = warehouse.Where(p => p.Instance.GetValueOrDefault() != 0 && p.Species != 0 &&
                            p.Level >= 20 && p.Level <= 100 && !originalKeys.Contains(new OneHpPetKey((int)p.Species, p.Instance.Value)))
                            .OrderBy(p => p.Hp > 0 ? 0 : p.Hp.HasValue ? 2 : 1)
                            .ThenByDescending(p => p.Hp.GetValueOrDefault()).ThenByDescending(p => p.Level).Take(12).ToArray();
                        if (candidates.Length == 0)
                            throw new InvalidOperationException("仓库没有20级以上的可借替补，未移动原队友。");
                        fight.SetExpectedRoutineRoster(await roster.SetRoutineRosterAsync([goal], ct));
                        TeamPet? reserve = null;
                        foreach (ArchivePet candidate in candidates)
                        {
                            var key = new OneHpPetKey((int)candidate.Species, candidate.Instance.Value);
                            roster.RegisterRecoveryPet(key);
                            fight.SetExpectedRoutineRoster(await roster.SetRoutineRosterAsync([goal, key], ct));
                            TeamPet helper = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == key);
                            if (!helper.BagHp.HasValue || !helper.BagMaxHp.HasValue || helper.BagMaxHp.Value == 0 || helper.BagHp > helper.BagMaxHp)
                                continue;
                            if (helper.BagHp == 0)
                            {
                                if (potions < 2)
                                    continue;
                                await roster.ReviveRoutinePetAsync(key, ct);
                                helper = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == key);
                                if (helper.BagHp is not > 0 || helper.BagMaxHp is not > 0 || helper.BagHp > helper.BagMaxHp)
                                    throw new InvalidOperationException("替补复活后精力异常，已停止。");
                            }
                            reserve = helper;
                            break;
                        }
                        if (reserve == null)
                            throw new InvalidOperationException("未找到可借的20级以上存活替补；请先恢复一只仓库替补，不会拿原队友承伤。");
                        int stalled = 0;
                        for (int attempt = 1; attempt <= 6; attempt++)
                        {
                            ct.ThrowIfCancellationRequested();
                            target = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == goal);
                            if (target.BagHp == 0)
                                break;
                            SetStatus($"奥德诺压防控 · 仅压目标精力，第{attempt}场…");
                            await fight.StartRoutineBattleAsync(800501u, ct, target);
                            await fight.PressLeadHealthAsync(goal.Species, ct);
                            await fight.ClosePressureBattleAsync();
                            TeamPet afterBattle = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == goal);
                            if (!afterBattle.BagHp.HasValue)
                                throw new InvalidOperationException("未读到奥德诺退战精力，已停止。");
                            if (afterBattle.BagHp >= target.BagHp && ++stalled >= 2)
                                throw new InvalidOperationException("连续两场未压低奥德诺精力，已停止。");
                            if (afterBattle.BagHp < target.BagHp)
                                stalled = 0;
                        }
                    }
                }
                if (!ppEmpty)
                {
                    fight.SetExpectedRoutineRoster(await roster.SetRoutineRosterAsync([goal], ct));
                    target = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == goal);
                    if (target.BagHp != 0)
                        throw new InvalidOperationException("奥德诺尚未实际归零，未继续补药和压防控。");
                    SetStatus("奥德诺压防控 · 仅给奥德诺补一瓶30血药…");
                    await roster.ReviveRoutinePetAsync(goal, ct);
                    usedBefore = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == goal);
                    if (usedBefore.BagMaxHp is not > 0 || usedBefore.BagHp != Math.Min(30, (int)usedBefore.BagMaxHp.Value) ||
                        AodenuoSuppression.Pp(usedBefore) <= 0)
                        throw new InvalidOperationException("奥德诺补药后的精力或震引明光PP不符，已停止。");
                    SetStatus("奥德诺压防控 · 单独使用震引明光…");
                    await fight.StartRoutineBattleAsync(ControlPressureNpc, ct);
                    await fight.UseRoutineSkillAsync(1, goal.Species, 3383, ct);
                    await fight.ClosePressureBattleAsync();
                    target = (await roster.ReadRoutineRosterAsync(ct)).Single(p => OneHpPetKey.Of(p) == goal);
                    if (!AodenuoSuppression.UsedOnce(usedBefore, target))
                        throw new InvalidOperationException("未确认震引明光实际消耗1PP，未标记压防控成功。");
                    settledHp = target.BagHp;
                }
            }
            catch (OperationCanceledException)
            {
                failure = "已停止奥德诺压防控。";
            }
            catch (Exception ex)
            {
                failure = ex.Message;
            }
        }
        finally
        {
            try
            {
                await fight.ClosePressureBattleAsync(true);
            }
            catch (Exception ex)
            {
                failure = (failure == null ? "" : failure + "\n") + "收尾未确认：" + ex.Message;
            }
            try
            {
                await roster.RestoreRoutineRosterAsync();
            }
            catch (Exception ex)
            {
                failure = (failure == null ? "" : failure + "\n") + "原阵容未恢复：" + ex.Message + "。恢复单已保留，下次执行奥德诺压防控、压背包一血或光雪压90血会先恢复。";
            }
        }
        try
        {
            using var verify = new CancellationTokenSource(TimeSpan.FromSeconds(5.0));
            TeamPet[] finalTeam = await roster.ReadRoutineRosterAsync(verify.Token);
            if (!AodenuoSuppression.TeammatesUnchanged(originalTeam, finalTeam, goal))
                failure = (failure == null ? "" : failure + "\n") + "原队友的精力或队列发生变化，请核对背包，未标记成功。";
            if (failure != null)
                return (failure, false);
            TeamPet finalTarget = finalTeam.Single(p => OneHpPetKey.Of(p) == goal);
            if (ppEmpty)
            {
                if (AodenuoSuppression.Pp(finalTarget) != 0 || finalTarget.BagHp != 0)
                    return ("恢复后震引明光PP或奥德诺精力未归零，请检查背包。", false);
                return ("已核对震引明光0PP、奥德诺0血，未用药，原队伍顺序和其他队友精力保持不变。", true);
            }
            if (!settledHp.HasValue || finalTarget.BagHp != settledHp)
                return ("恢复后奥德诺精力与退战结算不符，请检查背包。", false);
            if (usedBefore != null && AodenuoSuppression.UsedOnce(usedBefore, finalTarget))
                return ($"震引明光已使用1次，剩{AodenuoSuppression.Pp(finalTarget)}PP，奥德诺剩{settledHp}血；原背包宠物和顺序已恢复，其他队友精力保持原值。", true);
            return ("恢复后未确认奥德诺技能PP，请检查背包。", false);
        }
        catch (Exception ex)
        {
            return ((failure == null ? "" : failure + "\n") + "未能核对原队友精力：" + ex.Message, false);
        }
    }
}

using MxClient.UI.Theming;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MxClient.Core.Combat;
using MxClient.Core.Sniff;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private const uint ControlPressureNpc = 803648u;

    private async Task RunBattleRoutineAsync(string name, uint encounterId, ushort skill, OneHpPetKey? selectedTarget = null)
    {
        if (_battleWatcher == null)
            return;
        if (IsRoutineRunning())
        {
            SetStatus(name + "：已有例程在跑");
            return;
        }
        if (!await EnsureIntimacyTeamReadyAsync(name) || IsRoutineRunning() || _battleWatcher == null)
            return;
        if (C6SUb93R86() || _battleWatcher.MatchRequestAt != 0)
        {
            SetStatus(name + "：请等当前匹配或回放结束");
            return;
        }
        if (_battleWatcher.InBattle)
        {
            cl5atN1WIo(name + " refused: inBattle");
            SetStatus(name + "：请在当前对局结束后执行");
            return;
        }
        if (name == "压防控")
        {
            if (!selectedTarget.HasValue && await GZ27EcnIxI())
                return;
            if (IsRoutineRunning() || C6SUb93R86() || _battleWatcher == null ||
                _battleWatcher.InBattle || _battleWatcher.MatchRequestAt != 0)
                return;
            if (!SupportsSpecialSkillPressure(_battleWatcher.TeamPetsSnapshot()))
            {
                ji8aU2Dg5W("压防控", "压防控只支持「诺格佩勒 / 圣湮伊莱娜 / 钧霆奥德诺」。\n队伍里没有这三只（或它们的技能 0x0A7A / 0x0981 / 0x0D37）——其它宠物请用「战前微操」，或点「自定义压血」。");
                return;
            }
        }
        RoutineGate gate = RoutineGuard.CheckTeam(_battleWatcher.TeamPetsSnapshot());
        if (gate.Blocked)
        {
            ji8aU2Dg5W(name, gate.Reason);
            return;
        }
        int selectedSlot = 0;
        int selectedPp = -1;
        if (selectedTarget.HasValue)
        {
            OneHpPetKey key = selectedTarget.GetValueOrDefault();
            TeamPet[] matches = _battleWatcher.TeamPetsSnapshot().Where(p => OneHpPetKey.Of(p) == key).ToArray();
            TeamSkill selectedSkill = matches.Length == 1 ? matches[0].Skills.FirstOrDefault(s => s.Id == skill) : default;
            if (skill == 0 || selectedSkill.Id != skill)
            {
                ji8aU2Dg5W(name, "所选宠物或技能已变化，请回微操助手刷新队伍。");
                return;
            }
            selectedSlot = matches[0].Slot;
            selectedPp = selectedSkill.Pp;
        }

        using IDisposable lease = _battleWatcher.TakeRoutineBattleLease();
        var recovery = new ScheduledBattleRoutine(this, _battleWatcher);
        BattleWatcher routineBattle = _battleWatcher;
        var routineTicket = YxwUjXNJWl;
        var routineIdentity = (routineBattle.MyUin, routineBattle.Room);
        ushort fallbackReturnScene = 0;
        try
        {
            l9NZGLksA6(P_0: true);
            try
            {
                if (name == "压防控" && !await ClearStuckBattleIfAnyAsync(name))
                    return;
                if (!await EnsureNotInTheaterAsync(CancellationToken.None))
                {
                    SetStatus(name + "：在大剧院里开不了战，自动切图失败（先手动点一次「跳转」）");
                    return;
                }
                await recovery.PauseVipRecoveryAsync();
                await j3PaqkoaPy(ControlPressureNpc, skill, 0, 0);
                if (!_battleWatcher.InBattle && _battleWatcher.LastStartCode == 10)
                {
                    fallbackReturnScene = _battleWatcher.Scene;
                    if (!await JumpToAsync(446, CancellationToken.None))
                    {
                        SetStatus(name + "：服务端拒绝开战，备用场景切换失败，已停止");
                        return;
                    }
                    cl5atN1WIo($"{name} busy-0xA scene={_battleWatcher.Scene} → {446} retry");
                    await j3PaqkoaPy(ControlPressureNpc, skill, 0, 0);
                }
                if (!_battleWatcher.InBattle)
                {
                    SetStatus(name + "：" + GetRoutineStartFailureMessage(_battleWatcher));
                    return;
                }
                if (selectedTarget.HasValue)
                {
                    OneHpPetKey key = selectedTarget.GetValueOrDefault();
                    if (!_battleWatcher.TeamPetsSnapshot().Any(p => p.Slot == selectedSlot && OneHpPetKey.Of(p) == key))
                    {
                        SetStatus(name + "：所选宠物的队伍位已变化，请刷新后重试");
                        return;
                    }
                }

                (ushort Skill, int Rounds)[] preferences = [(2682, 3), (3383, 1), (2433, 3)];
                int spiritIndex = -1;
                int rounds = 1;
                ushort useSkill = 0;
                for (int i = 0; i < _battleWatcher.Model.MySpirits.Count && spiritIndex < 0; i++)
                {
                    SpiritState spirit = _battleWatcher.Model.MySpirits[i];
                    if (selectedTarget.HasValue && (spirit.Index != selectedSlot || spirit.Id != selectedTarget.GetValueOrDefault().Species))
                        continue;
                    foreach (var preference in preferences)
                    {
                        if ((!selectedTarget.HasValue || preference.Skill == skill) && Array.IndexOf(spirit.SkillIds, preference.Skill) >= 0)
                        {
                            spiritIndex = i;
                            useSkill = preference.Skill;
                            rounds = preference.Rounds;
                            break;
                        }
                    }
                }
                if (spiritIndex < 0)
                {
                    SetStatus(name + "：所选宠物或技能与开战回包不一致，请刷新队伍后重试");
                    return;
                }
                for (int i = 0; i < _battleWatcher.Model.MySpirits.Count; i++)
                {
                    SpiritState spirit = _battleWatcher.Model.MySpirits[i];
                    cl5atN1WIo($"spirit[{i}] idx={spirit.Index} species=0x{spirit.Id:X} skills=" + string.Join(",", spirit.SkillIds.Select(x => "0x" + x.ToString("X"))));
                }
                int slot = _battleWatcher.Model.MySpirits[spiritIndex].Index;
                bool ok;
                switch (useSkill)
                {
                    case 2682:
                    {
                        int ppBefore = GetRoutineSkillPp(routineBattle.Model, slot, useSkill);
                        if (ppBefore < 0)
                            ppBefore = selectedPp;
                        if (ppBefore < 0)
                        {
                            SetStatus(name + "：未能确认乾明四至当前 PP，请刷新后重试");
                            return;
                        }
                        int casts = Math.Min(rounds, ppBefore);
                        SetStatus(name + $"：诺格佩勒 槽{slot} 乾明四至 ×{casts}");
                        if (!await RunBattleActionStageAsync(slot, useSkill, casts, stopAtZero: true))
                        {
                            SetStatus(name + "：未确认乾明四至出招与脱战结算，请刷新背包查看");
                            return;
                        }
                        int ppLeft = GetRoutineSkillPp(routineBattle.Model, slot, useSkill);
                        if (selectedTarget is { } target && await RequestPetBagAsync(routineBattle))
                        {
                            TeamPet[] matches = routineBattle.TeamPetsSnapshot().Where(p => OneHpPetKey.Of(p) == target).ToArray();
                            TeamSkill current = matches.Length == 1 ? matches[0].Skills.FirstOrDefault(s => s.Id == useSkill) : default;
                            ppLeft = current.Id == useSkill ? current.Pp : -1;
                        }
                        cl5atN1WIo($"fangkong nogeperle slot={slot} ppBefore={ppBefore} ppAfter={ppLeft}");
                        if (ppLeft == 0)
                        {
                            SetStatus(name + "：乾明四至剩余 0 PP");
                            FiramkOc3j(ClientBrand.Name + " · 压防控", "诺格佩勒：乾明四至剩余 0 PP。", P_2: true);
                        }
                        else if (ppLeft > 0)
                        {
                            SetStatus($"{name}：乾明四至剩余 {ppLeft} PP");
                            FiramkOc3j(ClientBrand.Name + " · 压防控", $"诺格佩勒：乾明四至剩余 {ppLeft} PP。\n可再次执行「诺格佩勒 · 压 0 PP」。", P_2: false);
                        }
                        else
                        {
                            SetStatus(name + "：未能核实乾明四至剩余 PP，请刷新背包查看");
                            FiramkOc3j(ClientBrand.Name + " · 压防控", "未能核实乾明四至剩余 PP，请刷新背包查看。", P_2: false);
                        }
                        return;
                    }
                    case 2433:
                        if (!await RunBattleActionStageAsync(slot, 0, 0))
                        {
                            SetStatus(name + "：探测场尚未确认结束");
                            return;
                        }
                        SetStatus(name + "：伊莱娜 第1场 C3FD6");
                        await j3PaqkoaPy(802774u, useSkill, slot, 0);
                        ok = _battleWatcher.InBattle && await RunBattleActionStageAsync(slot, useSkill, 1);
                        SetStatus(name + "：伊莱娜 第2场 C3FD6");
                        await j3PaqkoaPy(802774u, useSkill, slot, 0);
                        // 前一场失败也继续后续战斗；等本场完成后再合并结果。
                        ok &= _battleWatcher.InBattle && await RunBattleActionStageAsync(slot, useSkill, 1);
                        SetStatus(name + "：伊莱娜 第3场 C4340");
                        await j3PaqkoaPy(803648u, useSkill, slot, 0);
                        ok &= _battleWatcher.InBattle && await RunBattleActionStageAsync(slot, useSkill, 3);
                        break;
                    case 3383:
                        throw new InvalidOperationException("奥德诺队伍信息已变化，请刷新背包后重新执行安全压防控流程。");
                    default:
                        SetStatus(name + $"：槽{slot} 技能0x{useSkill:X}×{rounds}");
                        await j3PaqkoaPy(803648u, useSkill, slot, 0);
                        ok = _battleWatcher.InBattle && await RunBattleActionStageAsync(slot, useSkill, rounds);
                        break;
                }
                SetStatus(name + (ok ? "：已压好" : "：没压成"));
                cl5atN1WIo($"fangkong done name={name} ok={ok} acks={_battleWatcher.ActionAcks} last={_battleWatcher.LastActionCode}");
                FiramkOc3j(ClientBrand.Name + " · " + name, ok ? name + "：压好了。" : $"{name}：这次没压成（服务端拒绝码 0x{_battleWatcher.LastActionCode:X}）。\n再点一次；还不行就把日志发我。", ok);
            }
            catch (Exception ex)
            {
                SetStatus(name + "：异常 " + ex.Message);
            }
        }
        finally
        {
            try
            {
                try
                {
                    if (CanEscapeRoutineBattle(out _) && !await RoutineEscapeOrSkipAsync(name))
                        SetStatus(name + "：未收到脱战结算");
                }
                catch (Exception error)
                {
                    cl5atN1WIo(name + "：脱战确认失败 " + error.Message);
                }
                string? recoveryMessage = await recovery.RestoreVipRecoveryAsync();
                if (recoveryMessage != null)
                    SetStatus(name + "：" + recoveryMessage);
                if (routineIdentity == (routineBattle.MyUin, routineBattle.Room))
                    await RestoreRoutineFallbackSceneAsync(name, routineBattle, routineTicket, fallbackReturnScene);
            }
            finally
            {
                l9NZGLksA6(P_0: false);
            }
        }
    }

    private static bool SupportsSpecialSkillPressure(IReadOnlyList<TeamPet>? team)
    {
        if (team == null)
            return false;
        foreach (TeamPet pet in team)
        {
            if (pet.Species is 1654 or 2810 or 2962 or 3220)
                return true;
            foreach (TeamSkill skill in pet.Skills)
                if (skill.Id is 2433 or 2682 or 3383)
                    return true;
        }
        return false;
    }

    private static int GetRoutineSkillPp(CombatModel model, int slot, ushort skill)
    {
        SpiritState? spirit = model.MySpirits.FirstOrDefault(s => s.Index == slot);
        if (spirit == null)
            return -1;
        for (int i = 0; i < 4 && i < spirit.SkillIds.Length; i++)
            if (spirit.SkillIds[i] == skill)
                return spirit.KnownPpAt(i) ?? -1;
        return -1;
    }

    private static string GetRoutineStartFailureMessage(BattleWatcher battle)
    {
        if (battle.LastStartMessage.Length <= 0)
            return BattleRecovery.Hint(battle.LastStartCode);
        return $"开战被拒绝（0x{battle.LastStartCode:X}）：{battle.LastStartMessage}";
    }

    private bool CanEscapeRoutineBattle(out string reason)
    {
        reason = "";
        BattleWatcher battle = _battleWatcher;
        if (battle == null || !battle.InBattle)
        {
            reason = "不在战斗";
            return false;
        }
        if (!_battleWatcher.CurrentBattleByRoutine)
        {
            reason = "这场不是例程开的";
            return false;
        }
        reason = RoutineAutoEscape.Why(currentBattleByRoutine: true, _battleWatcher.CurrentCombatType);
        return reason.Length == 0;
    }

    private async Task<string> ExecuteBattleRoutineAsync(string title, Func<BattleRoutineSession, CancellationToken, Task<(string Message, bool Ok)>> run,
        ushort? theaterDestination = null, bool toolbarPressure = false, bool requireDestination = false,
        (BattleWatcher Source, uint Account, int Hp)? pressureGuardian = null, bool pauseVipRecovery = false,
        Action<bool>? onRoutineFinished = null)
    {
        if (!await EnsureIntimacyTeamReadyAsync(title))
            return "未能同步培养后的队伍数据。";
        BattleWatcher battle;
        if (IsRoutineRunning() || C6SUb93R86() || _teamOperationCancellation != null || (battle = _battleWatcher) == null ||
            !battle.CanInject || battle.InBattle || battle.MyUin == 0 || battle.MatchRequestAt != 0)
        {
            SetStatus(title + " · 请进入游戏场景，等当前对局和例程结束后再执行。");
            return "请进入游戏场景，等当前对局和例程结束后再执行。";
        }
        if (pressureGuardian is { } guardian)
        {
            LSQwRFaOjk = true;
            try
            {
                if (battle != guardian.Source || battle.MyUin != guardian.Account || await cyVV5XPiMs(battle) != guardian.Hp)
                {
                    SetStatus(title + " · 守护加血已变化或未读到，请重新打开自定义压血。");
                    return "守护加血已变化或未读到，请重新打开自定义压血。";
                }
            }
            finally
            {
                LSQwRFaOjk = false;
            }
            if (IsRoutineRunning() || C6SUb93R86() || _teamOperationCancellation != null || _battleWatcher != battle ||
                battle.MyUin != guardian.Account || !battle.CanInject || battle.InBattle || battle.MatchRequestAt != 0)
                return "当前状态已变化，请脱战后重新打开自定义压血。";
        }

        using var cancellation = new CancellationTokenSource();
        using IDisposable lease = battle.TakeRoutineBattleLease();
        ScheduledBattleRoutine? recovery = theaterDestination.HasValue || pauseVipRecovery ? new ScheduledBattleRoutine(this, battle) : null;
        using var fight = new BattleRoutineSession(this, battle, toolbarPressure ? 1200 : 0, theaterDestination.HasValue);
        ushort initialScene = battle.Scene;
        bool moved = false;
        string message = "已停止。";
        bool ok = false;
        try
        {
            j32whrlev0 = true;
            x65wXKKFis = theaterDestination.HasValue && !toolbarPressure;
            bustDIvOYT = cancellation;
            l9NZGLksA6(true);
            try
            {
                ahqVYRokSN(battle.MyUin);
                if (toolbarPressure && !await ClearStuckBattleIfAnyAsync(title))
                    return "服务端上一场对局尚未结束。";
                if (recovery != null)
                    await recovery.PauseVipRecoveryAsync();
                bool rosterReady = await RequestPetBagAsync(battle);
                if (!rosterReady && theaterDestination.HasValue && bg5tHJhQPx && fight.IsRoutineSessionCurrent() && initialScene != 144 && battle.Scene == 144)
                {
                    initialScene = 144;
                    rosterReady = await RequestPetBagAsync(battle);
                }
                if (!rosterReady || !fight.IsRoutineSessionCurrent())
                    throw new InvalidOperationException("未能核实当前背包，请刷新后重试");
                if (theaterDestination.HasValue && battle.Scene == 144)
                    initialScene = 144;
                if ((initialScene == 144 || requireDestination) && theaterDestination.HasValue && initialScene != theaterDestination.Value)
                {
                    if (battle.InBattle || battle.MatchRequestAt != 0)
                        throw new InvalidOperationException("当前正在匹配或战斗");
                    cancellation.Token.ThrowIfCancellationRequested();
                    moved = true;
                    if (!await JumpToAsync(theaterDestination.Value, CancellationToken.None))
                        throw new InvalidOperationException("未能切到压血场景");
                }
                (message, ok) = await run(fight, cancellation.Token);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
        }
        finally
        {
            try
            {
                await FinishRoutineAsync();
            }
            finally
            {
                bustDIvOYT = null;
                try { l9NZGLksA6(false); }
                finally
                {
                    x65wXKKFis = false;
                    j32whrlev0 = false;
                }
            }
        }

        async Task FinishRoutineAsync()
        {
            try
            {
                await fight.CloseRoutineBattleAsync();
            }
            catch (Exception ex)
            {
                if (!message.EndsWith(ex.Message, StringComparison.Ordinal))
                    message += "\n" + ex.Message;
                ok = false;
            }
            try
            {
                if (moved && fight.IsRoutineSessionCurrent() && !battle.InBattle && battle.MatchRequestAt == 0 && !battle.ServerBattleStuck &&
                    !await JumpToAsync(initialScene, CancellationToken.None))
                    throw new InvalidOperationException("没有收到切场回包");
            }
            catch (Exception ex)
            {
                message += "\n返回原场景失败：" + ex.Message;
                ok = false;
            }
            if (recovery != null)
            {
                string? warning = await recovery.RestoreVipRecoveryAsync();
                if (warning != null)
                {
                    message += "\n" + warning;
                    ok = false;
                }
            }
        }
        onRoutineFinished?.Invoke(ok);
        cl5atN1WIo($"{title} ok={ok} {message.Replace('\n', ' ')}");
        if (!IsDisposed && !Disposing)
        {
            SetStatus(title + " · " + message.Split('\n')[0]);
            if (onRoutineFinished == null) FiramkOc3j(ClientBrand.Name + " · " + title, message, ok);
        }
        return message.Replace('\n', ' ');
    }

	private async Task<bool> RunBattleActionStageAsync(int slot, ushort skill, int rounds, bool stopAtZero = false)
	{
		BattleWatcher watcher = _battleWatcher;
		long startedAt = watcher.BattleStartedAt;
		int activeSlot = watcher.Model.MyActive?.Index ?? 1;
		if (rounds > 0 && activeSlot != slot)
		{
			await SendActionOnceAsync([2, (byte)activeSlot, 0, 0, 0, (byte)slot], 1297630810u);
			long deadline = Environment.TickCount64 + 1200;
			while (rounds > 0 && watcher == _battleWatcher && watcher.BattleStartedAt == startedAt && watcher.InBattle)
			{
				SpiritState? active = watcher.Model.MyActive;
				if ((active != null && active.Index == slot) || Environment.TickCount64 >= deadline)
					break;
				await Task.Delay(15);
			}
		}

		int completedRounds = 0;
		for (int round = 0; round < rounds; round++)
		{
			if (watcher != _battleWatcher || watcher.BattleStartedAt != startedAt)
				break;
			SpiritState? active = watcher.Model.MyActive;
			if (active == null || active.Index != slot || !active.SkillIds.Contains(skill)
				|| (stopAtZero && GetRoutineSkillPp(watcher.Model, slot, skill) == 0))
				break;
			if (!await SendActionOnceAsync([1, (byte)slot, (byte)(skill >> 24), (byte)(skill >> 16), (byte)(skill >> 8), (byte)skill], 1297630810u))
				break;
			completedRounds++;
			if (await RoutineEscapeIfSilentAsync("例程"))
				break;
		}
		cl5atN1WIo($"skills {completedRounds}/{rounds} acks={_battleWatcher.ActionAcks} last={_battleWatcher.LastActionCode}");

		for (int attempt = 0; attempt < 5; attempt++)
		{
			if (watcher != _battleWatcher || watcher.BattleStartedAt != startedAt || !watcher.InBattle
				|| !RoutineAutoEscape.MayEscape(watcher.CurrentBattleByRoutine, watcher.CurrentCombatType))
				break;
			int currentSlot = watcher.Model.MyActive?.Index ?? slot;
			await SendActionOnceAsync([4, (byte)currentSlot, 0, 0, 0, 0], 1297630810u);
			for (int poll = 0; poll < 8 && watcher.InBattle && watcher.BattleStartedAt == startedAt; poll++)
				await Task.Delay(60);
		}
		return watcher == _battleWatcher && watcher.BattleStartedAt == startedAt &&
			startedAt != 0 && watcher.SettledRoutineBattle == startedAt &&
			(completedRounds == rounds || (stopAtZero && completedRounds > 0 && GetRoutineSkillPp(watcher.Model, slot, skill) == 0));
	}

	private async Task<bool> EscapeBattleWithRetriesAsync(bool force = false, bool routineOnly = false, int? pressureReserve = null)
	{
		BattleWatcher watcher = _battleWatcher;
		if (watcher == null)
			return false;
		if (!watcher.InBattle && !force)
			return true;
		uint account = watcher.MyUin;
		bool wasInBattle = watcher.InBattle;
		long endedAt = watcher.BattleEndedAt;
		long serverClosedAt = watcher.ServerBattleClosedAt;
		long startedAt = watcher.BattleStartedAt;
		bool HasBattleFinished()
		{
			if (routineOnly)
				return startedAt != 0 && watcher.SettledRoutineBattle == startedAt;
			return watcher.BattleEndedAt != endedAt || watcher.ServerBattleClosedAt != serverClosedAt;
		}
		int activeSlot = watcher.Model.MyActive?.Index ?? 1;
		BattleRecovery.Frame[] frames = pressureReserve.HasValue
			? new[] { activeSlot, pressureReserve.GetValueOrDefault() }.Where(slot => slot >= 1 && slot <= 6).Distinct()
				.SelectMany(slot => new[] { BattleRecovery.Escape(slot), BattleRecovery.MvEnd() })
				.Prepend(BattleRecovery.MvEnd()).ToArray()
			: BattleRecovery.Round(activeSlot);
		int maxRounds = pressureReserve.HasValue ? 1 : 3;
		for (int round = 0; round < maxRounds; round++)
		{
			foreach (BattleRecovery.Frame frame in frames)
			{
				if (watcher != _battleWatcher || watcher.MyUin != account || C6SUb93R86())
					return HasBattleFinished();
				if (force && !wasInBattle && (watcher.InBattle || watcher.MatchRequestAt != 0))
					return HasBattleFinished();
				if (routineOnly && (watcher != _battleWatcher || watcher.BattleStartedAt != startedAt
					|| !watcher.InBattle || !RoutineAutoEscape.MayEscape(watcher.CurrentBattleByRoutine, watcher.CurrentCombatType)))
					return HasBattleFinished();
				watcher.z2eym50wUFa(frame.Cmd, frame.Body, frame.Serial);
				await Task.Delay(120);
				if (HasBattleFinished())
				{
					cl5atN1WIo($"escape ok round={round} {frame.Name} finished=true");
					return true;
				}
				if (!watcher.InBattle && !force)
					return !routineOnly;
			}
			for (int poll = 0; poll < 24; poll++)
			{
				if (HasBattleFinished())
				{
					cl5atN1WIo($"escape ok round={round} finished=true");
					return true;
				}
				if (!watcher.InBattle && !force)
					return !routineOnly;
				await Task.Delay(50);
			}
			cl5atN1WIo($"escape round={round} cur={activeSlot} inBattle={watcher.InBattle} code=0x{watcher.LastStartCode:X}");
		}
		return HasBattleFinished() || ((!routineOnly & wasInBattle) && !watcher.InBattle);
	}
}

using MxClient.Core.Behavior.Recovered;
using MxClient.Core.Sniff;
using MxClient.Core.Combat;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private sealed record ManualReservation(BattleWatcher Watcher, int Generation, uint Round,
		int Actor, ushort Skill, int Target, uint Species, string Name)
	{
		public string Description => $"已预约第 {Round + 1} 回合【{Name}】";
		public bool ClosedNoticeShown { get; set; }
	}

	private ManualReservation? _manualReservation;
	private bool _barClickInProgress;

	private void ReserveManualAction(int actor, ushort skill, int target)
	{
		bool switching = target != 0;
		var watcher = _battleWatcher;
		if (!CanUseEmergencyPanel() || watcher == null || watcher.GetActionWindow(actor, skill, target) is not { } window)
		{
			FinishManualReservation(switching ? "只能预约换上仍然存活的后排宠物" : "只能预约当前存活出战宠物的技能");
			return;
		}
		_adviceGate.CancelReservation();
		_manualReservation = null;
		var host = _gameFlashHost;
		if (host == null || !(switching ? host.SupportsReservedSwitch() : host.SupportsReservedSkill()))
		{
			FinishManualReservation(switching ? "当前游戏画面不支持预约换宠" : "当前游戏画面不支持预约执行");
			return;
		}
		string name = switching
			? $"换上 {target} 号 · {watcher.Catalog?.Spirit(window.Species)?.Name ?? window.Species.ToString()}"
			: watcher.Catalog?.Skill(skill)?.Name ?? $"#{skill}";
		_manualReservation = new(watcher, window.Generation, window.ManualReservationRound(switching),
			actor, skill, target, window.Species, name);
		ShowEmergencyResult("应急操作：" + _manualReservation.Description);
	}

	private void FinishManualReservation(string message)
	{
		_manualReservation = null;
		_emergencyForm?.ResetReservation();
		ShowEmergencyResult("应急操作：" + message);
	}

	private void ProcessReservedAction()
	{
		if (_barClickInProgress) return;
		if (_manualReservation is not { } pending)
		{
			// 只有操作栏明确返回等待时才复用原有预约检查。AI 仍需通过本回合的全部校验。
			if (_adviceLink.Linked && _adviceGate.Reserved && _queuedAdviceClick == null)
				ExecuteAdvice(automatic: true, retryReservation: true);
			return;
		}

		if (pending.Watcher != _battleWatcher || !CanUseEmergencyPanel() ||
			pending.Watcher.GetActionWindow(pending.Actor, pending.Skill, pending.Target) is not { } window ||
			window.Generation != pending.Generation || window.Species != pending.Species)
		{
			FinishManualReservation("预约已取消，对局或所选宠物已变化");
			return;
		}
		if (window.Round < pending.Round) return;
		if (window.Round > pending.Round) FinishManualReservation("预约的回合已结束");
		else if (window.Submitted) FinishManualReservation("本回合已选行动，预约已取消");
		else if (!window.Ready) return;
		else if (window.Allowed) ClickManualReservation(pending, window);
		else if (pending.Target != 0) FinishManualReservation("本回合不能换宠，预约已取消");
	}

	private void ClickManualReservation(ManualReservation pending, BattleWatcher.EmergencyActionWindow window)
	{
		_barClickInProgress = true;
		try
		{
			var result = pending.Watcher.TrackClick(window, pending.Actor, pending.Skill, pending.Target,
				DecisionSource.ManualReservation, () => _gameFlashHost?.ClickCombatBar(
					window.MyUin, window.RivalUin, pending.Round + 1, pending.Actor, pending.Skill, pending.Target, pending.Species));
			// Flash 调用期间可能重入 UI，不能清除用户刚刚替换的预约。
			if (!ReferenceEquals(_manualReservation, pending)) return;
			switch (result)
			{
				case CombatBarClickResult.Waiting:
					return;
				case CombatBarClickResult.SelectionBarClosed:
					if (pending.ClosedNoticeShown) return;
					pending.ClosedNoticeShown = true;
					ShowEmergencyResult("应急操作：游戏已关闭选招，本回合重开时会补点");
					return;
				case CombatBarClickResult.ActionChosen:
					FinishManualReservation("本回合已选过行动，等待游戏结算");
					return;
				case CombatBarClickResult.Clicked:
					FinishManualReservation($"已点选【{pending.Name}】");
					return;
				default:
					FinishManualReservation($"【{pending.Name}】当前不可用，本次点选已取消");
					return;
			}
		}
		finally { _barClickInProgress = false; }
	}
}

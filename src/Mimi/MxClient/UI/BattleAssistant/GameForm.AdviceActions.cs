using System;
using System.Windows.Forms;
using MxClient.Core.Behavior.Recovered;
using MxClient.Core.Combat;
using MxClient.Core.Sniff;
using MxClient.Startup;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private readonly AdviceActionGate _adviceGate = new();
	private (BattleSnapshot Snapshot, BattleAdvice Advice)? _shownAdvice;
	private readonly AdviceLinkSession _adviceLink = new();
	private BattleWatcher? _linkWatcher;
	private uint? _manualNoticeRound;
	private object? _queuedAdviceClick;

	private void ReportAdviceAction(string message)
	{
		SetStatus(message);
		_adviceConsole?.Write(message);
	}

	private bool CanArmAdvice() => !IsDisposed && !Disposing && !SnapshotMode &&
		ApplicationStartup.GetConfig() is { ShowBattleAdvice: true, UseCodexAdvice: true } &&
		_battleWatcher is { ReplayActive: false, RoutineBattleLease: false } && !IsRoutineRunning() && !C6SUb93R86();

	private bool CanLinkAdvice() => CanArmAdvice() && CanUseEmergencyPanel();

	private void ToggleAdviceLink()
	{
		if (_adviceLink.Enabled)
		{
			StopAdviceLink(!_adviceLink.Linked ? "已取消下一局联动" : "联动已停止，恢复手动操作");
			return;
		}
		if (!CanArmAdvice() || _battleWatcher is not { } watcher || watcher.InBattle && !CanLinkAdvice())
		{
			SetStatus("请先开启 AI推荐，回放或自动任务期间无法联动");
			return;
		}
		var snapshot = watcher.InBattle ? watcher.Snapshot : null;
		bool currentGame = snapshot is { InBattle: true, State.Finished: 0 };
		string scope = currentGame ? "仅本局" : "等待下一局实战，开局后仅联动一局";
		if (MessageBox.Show(this, scope + "。自动点选推荐技能、主动换宠和阵亡补位。加载或战报结算后提前推理。当前决策仍有效时等待 AI，调用失败用本地建议。唯一替补直接换入。操作栏延迟开放时只在本回合预约补点，手动预约优先。模型卡住时请及时手动选招，估算 PP 仍需手动核对。\n\n切到其他窗口仍会联动，最小化时暂停点选。点击「停止联动」可随时取消，对局结束即停止。关闭推荐控制台不能停止联动。确认开启？",
			"AI联动", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
		var current = watcher.Snapshot;
		if (!CanArmAdvice() || watcher != _battleWatcher || watcher.InBattle && !CanLinkAdvice() ||
			currentGame && (!watcher.InBattle || current is not { InBattle: true, State.Finished: 0 } ||
			current.BroadcastGeneration != snapshot!.BroadcastGeneration || current.State.StartedAt != snapshot.State.StartedAt))
		{
			SetStatus("对局已变化，未开启联动");
			return;
		}
		_linkWatcher = watcher;
		_adviceLink.Arm();
		if (current != null && watcher.InBattle) _adviceLink.Observe(current, true, true);
		_manualNoticeRound = null;
		Resize += ResumeAdviceClick;
		VisibleChanged += ResumeAdviceClick;
		EnabledChanged += ResumeAdviceClick;
		rQSUAayTSL.CckDyTrlav();
		ReportAdviceAction(!_adviceLink.Linked ? "联动已就绪，等待下一局实战，点击「停止联动」可取消" :
			"本局联动已开启，切出窗口仍会联动，点击「停止联动」可停止");
		RefreshBattleAdvice();
	}

	private void ObserveAdviceLink(BattleSnapshot snapshot)
	{
		if (!_adviceLink.Enabled) return;
		var watcher = _battleWatcher;
		bool linked = _adviceLink.Linked;
		bool current = watcher?.Snapshot == snapshot;
		bool allowed = watcher == _linkWatcher && CanArmAdvice() &&
			(!current || !snapshot.InBattle || snapshot.State.Finished != 0 || CanLinkAdvice());
		_adviceLink.Observe(snapshot, current, allowed);
		if (!_adviceLink.Enabled)
		{
			StopAdviceLink(!allowed ? "对战模式已变化，联动已停止" : "对局结束或已切换，本局联动已停止");
			return;
		}
		if (linked || !_adviceLink.Linked) return;
		ReportAdviceAction("已进入实战，本局联动已开启");
	}

	private void StopAdviceLink(string message)
	{
		_adviceGate.CancelReservation();
		if (_linkWatcher == null) return;
		_linkWatcher = null;
		_adviceLink.Stop();
		_queuedAdviceClick = null;
		Resize -= ResumeAdviceClick;
		VisibleChanged -= ResumeAdviceClick;
		EnabledChanged -= ResumeAdviceClick;
		if (Disposing || IsDisposed) return;
		rQSUAayTSL.CckDyTrlav();
		ReportAdviceAction(message);
	}

	private void ResumeAdviceClick(object? sender, EventArgs args)
	{
		if (Visible && Enabled && WindowState != FormWindowState.Minimized && _shownAdvice != null)
			QueueAdviceClick();
	}

	private void QueueAdviceClick()
	{
		if (_queuedAdviceClick != null || !_adviceLink.Linked || IsDisposed || Disposing || !IsHandleCreated) return;
		var queued = _queuedAdviceClick = new object();
		BeginInvoke(() =>
		{
			if (_queuedAdviceClick != queued) return;
			_queuedAdviceClick = null;
			if (_adviceLink.Linked) ExecuteAdvice(true);
		});
	}

	private void ExecuteAdvice(bool automatic, bool retryReservation = false)
	{
		try
		{
			var watcher = _battleWatcher;
			var snapshot = watcher?.Snapshot;
			if (!CanLinkAdvice() || watcher == null || snapshot is not { InBattle: true, State.Finished: 0 } ||
				(!automatic && ActiveForm != this) ||
				(automatic || _adviceLink.Enabled) && (_linkWatcher != watcher || !_adviceLink.Matches(snapshot)))
			{
				if (automatic) StopAdviceLink("联动已停止：窗口或对局已变化");
				else SetStatus("请先开启 AI推荐，并在实战选招时操作");
				return;
			}
			if (!Visible || !Enabled || WindowState == FormWindowState.Minimized) return;
			if (_shownAdvice is not { } shown || shown.Snapshot != snapshot || (!automatic && _frostSwordSkillOverlay is not { Visible: true }) ||
				_battleRefreshPump?.HasPending == true ||
				_manualReservation != null || _barClickInProgress || _gameFlashHost is not { IsDisposed: false, Disposing: false } host || !host.EdH4C2Oew8())
			{
				if (!automatic) SetStatus("当前无可执行推荐、正在刷新或已有预约，未点选");
				return;
			}
			var advice = shown.Advice;
			var actor = snapshot.State.MyActive;
			if (actor == null || (actor.Died && advice.Slot >= 0)) return;
			if (advice.Slot is >= 1 and <= 4 && actor.KnownPpAt(advice.Slot - 1) is not > 0)
			{
				if (!automatic || _manualNoticeRound != snapshot.State.Round)
				{
					_manualNoticeRound = snapshot.State.Round;
					ReportAdviceAction("推荐技能的剩余PP未确认，请手动核对");
				}
				return;
			}
			bool hadReservation = _adviceGate.Reserved;
			var result = _adviceGate.TryClick(snapshot, advice, automatic && _adviceSession?.WaitingForModel == true,
				automatic ? snapshot.DecisionRevision : null, action =>
				{
					var window = watcher.GetActionWindow(action.Actor, action.Skill, action.Target, action.Replacement);
					if (window is not { } bar || bar.Generation != snapshot.BroadcastGeneration ||
						bar.Round != snapshot.State.Round || bar.Species != action.Species ||
						!bar.Allowed || (!action.Replacement && !bar.Ready && snapshot.State.Round != 0) || watcher.Snapshot != snapshot) return null;
					if (bar.Submitted) return CombatBarClickResult.ActionChosen;
					_barClickInProgress = true;
					try
					{
						return watcher.TrackClick(bar, action.Actor, action.Skill, action.Target,
							automatic ? DecisionSource.Linked : DecisionSource.ManualAdvice,
							() => host.ClickCombatBar(bar.MyUin, bar.RivalUin, snapshot.State.Round + 1,
								action.Actor, action.Skill, action.Target, action.Species));
					}
					finally { _barClickInProgress = false; }
				}, retryReservation);
			if (result == CombatBarClickResult.Clicked)
			{
				string choice = advice.Slot > 0 ? $"技能 {advice.Slot}" : $"{(actor.Died ? "阵亡补位" : "换入")} {-advice.Slot} 号 {advice.SwitchName}";
				ReportAdviceAction($"第 {snapshot.State.Round + 1} 回合已点选{choice}（{(advice.FromCodex ? "AI" : "本地")}），等待游戏结算");
			}
			else if (result == CombatBarClickResult.Unknown)
				ReportAdviceAction($"第 {snapshot.State.Round + 1} 回合点选返回异常，无法确认是否已选，不重复点击，请手动核对");
			else if (result == CombatBarClickResult.Unavailable)
				ReportAdviceAction("当前操作不可用，请手动核对技能或换宠目标");
			else if (result == CombatBarClickResult.Waiting && (!automatic || !hadReservation && _adviceGate.Reserved))
				ReportAdviceAction(automatic ? "操作栏尚未开放，已预约本回合补点，也可手动操作" : "操作栏尚不可用，请稍后手动操作");
			else if (!automatic) SetStatus("当前不能重复点选、PP未确认或选招栏未开放，请核对后手动操作");
		}
		catch (Exception)
		{
			if (_adviceLink.Linked) StopAdviceLink("点选异常，联动已停止，请手动核对本回合");
			else SetStatus("点选异常，请手动核对本回合");
		}
	}
}

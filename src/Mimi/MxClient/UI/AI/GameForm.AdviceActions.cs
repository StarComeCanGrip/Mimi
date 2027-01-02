using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core.Behavior.Recovered;
using MxClient.Core.Combat;
using MxClient.Core.Diagnostics;
using MxClient.Core.Sniff;
using MxClient.Startup;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private static string AdviceWaitText => $"灿灿号开栏后搜索预算 {ZeroSearch.DecisionBudgetMs / 1000.0:0.#} 秒，本地 CUDA 普通出招最多等待 {AdviceSession.CudaLinkedWaitMs / 1000.0:0.#} 秒，其他 AI 和阵亡补位最多等待 {AdviceSession.LinkedWaitMs / 1000.0:0.#} 秒";
	private readonly AdviceActionGate _adviceGate = new();
	private (BattleSnapshot Snapshot, BattleAdvice Advice)? _shownAdvice;
	private readonly AdviceLinkSession _adviceLink = new();
	private BattleWatcher? _linkWatcher;
	private uint? _manualNoticeRound;
	private object? _queuedAdviceClick;
	private CancellationTokenSource? _adviceClock;

	private void RecordAdviceAction(BattleSnapshot snapshot, BattleAdvice advice, string phase, string? result = null)
	{
		if (snapshot.State.MyActive is not { } actor) return;
		try
		{
			ExceptionDiagnostics.neggxWHy6IB("battle_advice", ExceptionDiagnostics.SFPgxqJyY4E(
				("phase", phase), ("generation", snapshot.BroadcastGeneration), ("round", snapshot.State.Round),
				("snapshot", snapshot.Version), ("actor", actor.Index), ("slot", advice.Slot), ("replacement", actor.Died),
				("fromAI", advice.FromCodex), ("linked", _adviceLink.Linked),
				("localSlot", _adviceSession?.Local?.Slot), ("fallback", _adviceSession?.FallbackReason?.ToString()),
				("waitingForModel", _adviceSession?.WaitingForModel == true), ("result", result),
				("sinceReadyMs", snapshot.DecisionOpenedAtMs is long opened ? Environment.TickCount64 - opened : (long?)null)));
		}
		catch (Exception) { /* 诊断失败不能影响点选或去重。 */ }
	}

	private void StopAdviceClock()
	{
		_adviceClock?.Cancel();
		_adviceClock?.Dispose();
		_adviceClock = null;
	}

	// 游戏繁忙时 WM_TIMER 会积压。由线程池计时，逐次投递回 UI，不堆积补点任务。
	private async Task RunAdviceClockAsync(CancellationToken token)
	{
		try
		{
			while (!token.IsCancellationRequested)
			{
				await Task.Delay(300, token);
				if (token.IsCancellationRequested || IsDisposed || Disposing) return;
				if (!_adviceLink.Linked || _barClickInProgress || _queuedAdviceClick != null ||
					_manualReservation != null || _battleRefreshPump?.HasPending == true ||
					_lastBattleSnapshot is not { } snapshot || _battleWatcher != _linkWatcher ||
					_battleWatcher?.Snapshot != snapshot || !_adviceLink.Matches(snapshot)) continue;
				ReportReplacement(snapshot);
				if (_adviceSession is { Local: { } local } session &&
					session.TryExpireLinkedRequest(snapshot, Environment.TickCount64))
				{
					RecordAdviceAction(snapshot, local, "timeout");
					ReportAdviceAction($"等待 AI 已达 {session.CurrentLinkedWaitMs / 1000.0:0.#} 秒，转用本地建议", AdviceKind.Warning);
					RefreshBattleAdvice();
				}
				else if (_adviceGate.Reserved && _shownAdvice != null) ExecuteAdvice(automatic: true, retryReservation: true);
			}
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested) { }
		catch (Exception)
		{
			if (!token.IsCancellationRequested) StopAdviceLink("联动计时异常，请手动接管");
		}
	}

	private void ReportReplacement(BattleSnapshot snapshot)
	{
		if (_adviceGate.CheckReplacement(snapshot, Environment.TickCount64) is { } notice)
			ReportAdviceAction(notice.Text, notice.Kind);
	}

	private void ReportAdviceAction(string message, AdviceKind kind = AdviceKind.Info)
	{
		SetStatus(message);
		_adviceConsole?.Write(message, kind);
	}

	private bool CanArmAdvice() => !IsDisposed && !Disposing && !SnapshotMode &&
		ApplicationStartup.GetConfig() is { ShowBattleAdvice: true, UseCodexAdvice: true } &&
		_battleWatcher is { ReplayActive: false, RoutineBattleLease: false } && !IsRoutineRunning() && !C6SUb93R86();

	private bool CanLinkAdvice() => CanArmAdvice() && CanUseEmergencyPanel();

	private void ToggleAdviceLink()
	{
		if (_adviceLink.Enabled)
		{
			StopAdviceLink("联动已停止，恢复手动操作");
			return;
		}
		if (!CanArmAdvice() || _battleWatcher is not { } watcher || watcher.InBattle && !CanLinkAdvice())
		{
			SetStatus("请先在「AI助手」选择 AI推荐、本地 CUDA 或灿灿号，回放或自动任务期间无法联动");
			return;
		}
		var snapshot = watcher.InBattle ? watcher.Snapshot : null;
		bool currentGame = snapshot is { InBattle: true, State.Finished: 0 };
		string scope = currentGame ? "从本局起" : "从下一局实战起";
		if (MessageBox.Show(this, scope + "持续联动，每局结束后等待你手动开下一局，不自动匹配。自动点选推荐技能、主动换宠和阵亡补位。加载或战报结算后提前推理。" + AdviceWaitText + "，超时或调用失败时使用可执行的本地建议。唯一替补直接换入。操作栏延迟开放时只在本回合预约补点，手动预约优先。模型卡住时请及时手动选招，估算 PP 仍需手动核对。\n\n切到其他窗口仍会联动，最小化时暂停点选。点击「停止联动」可随时取消。关闭推荐控制台不能停止联动。确认开启？",
			"AI联动", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
		var current = watcher.Snapshot;
		if (!CanArmAdvice() || watcher != _battleWatcher || watcher.InBattle && !CanLinkAdvice() ||
			currentGame && (!watcher.InBattle || current is not { InBattle: true, State.Finished: 0 } ||
			current.BroadcastGeneration != snapshot!.BroadcastGeneration || current.State.StartedAt != snapshot.State.StartedAt))
		{
			SetStatus("对局已变化，未开启联动");
			return;
		}
		ArmAdviceLink(watcher, current);
		ReportAdviceAction(!_adviceLink.Linked ? "联动已就绪，等待下一局实战，点击「停止联动」可取消" :
			"持续联动已开启，点击「停止联动」可停止");
		RefreshBattleAdvice();
	}

	private void ArmAdviceLink(BattleWatcher watcher, BattleSnapshot? current)
	{
		_linkWatcher = watcher;
		_adviceLink.Arm();
		StopAdviceClock();
		_adviceClock = new CancellationTokenSource();
		_ = RunAdviceClockAsync(_adviceClock.Token);
		if (current != null && watcher.InBattle) _adviceLink.Observe(current, true, true);
		_manualNoticeRound = null;
		Resize += ResumeAdviceClick;
		VisibleChanged += ResumeAdviceClick;
		EnabledChanged += ResumeAdviceClick;
		RefreshAiControls();
	}

	private void ObserveAdviceLink(BattleSnapshot snapshot)
	{
		if (!_adviceLink.Enabled) return;
		var watcher = _battleWatcher;
		bool linked = _adviceLink.Linked;
		bool current = watcher?.Snapshot == snapshot;
		// The watcher can already be out of battle while its final snapshot is being published.
		if (current && linked && _adviceLink.Matches(snapshot) && watcher is { InBattle: false }) return;
		bool allowed = watcher == _linkWatcher && CanArmAdvice() &&
			(!current || !snapshot.InBattle || snapshot.State.Finished != 0 || CanLinkAdvice());
		if (allowed && current && _autoMatch is { } run)
		{
			if (!CheckAutoMatch(run)) return;
			if (!run.Session.Observe(snapshot, _adviceLink))
			{
				StopAdviceLink("对局或模式变化，AI挂机已停止");
				return;
			}
		}
		bool leaving = current && linked && !_adviceLink.Matches(snapshot);
		_adviceLink.Observe(snapshot, current, allowed);
		if (!_adviceLink.Enabled)
		{
			StopAdviceLink("对战模式已变化，联动已停止");
			return;
		}
		if (leaving)
		{
			_adviceGate.CancelReservation();
			_queuedAdviceClick = null;
			_manualNoticeRound = null;
			if (!_adviceLink.Linked)
				ReportAdviceAction(_autoMatch is { } match
					? $"AI挂机已打完 {match.Session.Completed} 局，等待结算画面"
					: "本局结束，AI联动保持开启，等待下一局");
		}
		if ((!linked || leaving) && _adviceLink.Linked)
			ReportAdviceAction("已进入实战，AI联动中");
	}

	private void StopAdviceLink(string message)
	{
		StopAdviceClock();
		if (_autoMatch != null)
		{
			DisposeAutoMatch();
			message = "AI挂机已停止。" + message;
		}
		_adviceGate.CancelReservation();
		if (_linkWatcher == null) return;
		_linkWatcher = null;
		_adviceLink.Stop();
		_queuedAdviceClick = null;
		Resize -= ResumeAdviceClick;
		VisibleChanged -= ResumeAdviceClick;
		EnabledChanged -= ResumeAdviceClick;
		if (Disposing || IsDisposed) return;
		RefreshAiControls();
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
			// 已投递的旧回合回调可能比结算或下一局的 UI 刷新更早到达。
			if (automatic && watcher != null && watcher == _linkWatcher &&
				(!watcher.InBattle || snapshot == null || !_adviceLink.Matches(snapshot))) return;
			if (!CanLinkAdvice() || watcher == null || snapshot is not { InBattle: true, State.Finished: 0 } ||
				(!automatic && ActiveForm != this && (ActiveForm == null || !_aiAssistantPanel.Visible || ActiveForm != _aiAssistantPanel.FindForm())) ||
				(automatic || _adviceLink.Enabled) && (_linkWatcher != watcher || !_adviceLink.Matches(snapshot)))
			{
				if (automatic) StopAdviceLink("联动已停止：窗口或对局已变化");
				else SetStatus("请先在「AI助手」选择 AI推荐、本地 CUDA 或灿灿号，并在实战选招时操作");
				return;
			}
			if (_autoMatch is { } run && !CheckAutoMatch(run)) return;
			if (!Visible || !Enabled || WindowState == FormWindowState.Minimized) return;
			var advice = _shownAdvice?.Advice;
			bool emergencyReplacement = snapshot.State.MyActive is { Died: true } && advice is { Slot: < 0 };
			var host = _gameFlashHost;
			if (_shownAdvice is not { } shown || shown.Snapshot != snapshot || (!automatic && _frostSwordSkillOverlay is not { Visible: true }) ||
				_battleRefreshPump?.HasPending == true ||
				_manualReservation != null || _barClickInProgress ||
				(!emergencyReplacement && (host is not { IsDisposed: false, Disposing: false } || !host.EdH4C2Oew8())))
			{
				if (!automatic) SetStatus("当前无可执行推荐、正在刷新或已有预约，未点选");
				return;
			}
			advice = shown.Advice;
			var actor = snapshot.State.MyActive;
			if (actor == null || (actor.Died && advice.Slot >= 0)) return;
			if (advice.Slot is >= 1 and <= 4 && actor.KnownPpAt(advice.Slot - 1) is not > 0)
			{
				if (!automatic || _manualNoticeRound != snapshot.State.Round)
				{
					_manualNoticeRound = snapshot.State.Round;
					ReportAdviceAction($"第 {snapshot.State.Round + 1} 回合  ·  技能 {advice.Slot} 的 PP 未确认，请手动核对", AdviceKind.Warning);
				}
				return;
			}
			bool hadReservation = _adviceGate.Reserved;
			string? emergencyReplacementFailure = null;
			var result = _adviceGate.TryClick(snapshot, advice, automatic && _adviceSession?.WaitingForModel == true,
				automatic ? snapshot.DecisionRevision : null, action =>
				{
					if (action.Replacement)
					{
						var submission = watcher.SubmitEmergencySwitch(snapshot, action.Target, source:
							automatic ? DecisionSource.Linked : DecisionSource.ManualAdvice, replacement: action);
						emergencyReplacementFailure = submission.Message;
						RecordAdviceAction(snapshot, advice, retryReservation ? "replacement_retry" : "replacement_send",
							$"emergency_switch:{submission.Status}");
						return submission.Status switch
						{
							BattleWatcher.SwitchStatus.Sent => CombatBarClickResult.Clicked,
							BattleWatcher.SwitchStatus.AlreadySubmitted => CombatBarClickResult.ActionChosen,
							BattleWatcher.SwitchStatus.Changed => null,
							BattleWatcher.SwitchStatus.Unavailable => CombatBarClickResult.Unavailable,
							_ => CombatBarClickResult.Unknown
						};
					}
					var window = watcher.GetActionWindow(action.Actor, action.Skill, action.Target, action.Replacement);
					if (window is not { } bar || bar.Generation != snapshot.BroadcastGeneration ||
						bar.Round != snapshot.State.Round || bar.Species != action.Species ||
						!bar.Allowed || (!action.Replacement && !bar.Ready && snapshot.State.Round != 0) || watcher.Snapshot != snapshot)
					{
						RecordAdviceAction(snapshot, advice, "skipped", "window_changed");
						return null;
					}
					if (bar.Submitted)
					{
						RecordAdviceAction(snapshot, advice, "skipped", "submitted");
						return CombatBarClickResult.ActionChosen;
					}
					_barClickInProgress = true;
					try
					{
						var clicked = watcher.TrackClick(bar, action.Actor, action.Skill, action.Target,
							automatic ? DecisionSource.Linked : DecisionSource.ManualAdvice,
							() => host!.ClickCombatBar(bar.MyUin, bar.RivalUin, snapshot.State.Round + 1,
								action.Actor, action.Skill, action.Target, action.Species));
						RecordAdviceAction(snapshot, advice, retryReservation ? "retry" : "click", clicked?.ToString());
						return clicked;
					}
					finally { _barClickInProgress = false; }
				}, retryReservation);
			if (result == CombatBarClickResult.Clicked)
			{
				string choice = advice.Slot > 0 ? $"[{advice.Slot}]{watcher.Catalog?.Skill(actor.SkillIds[advice.Slot - 1])?.Name ?? $"#{actor.SkillIds[advice.Slot - 1]}"}" :
					$"{(actor.Died ? "阵亡补位" : "换入")} {-advice.Slot} 号 {advice.SwitchName}";
				string source = advice.FromCodex ? "AI" : advice.LocalFallback ? "本地，推演回退" : !automatic ? "本地" : _adviceSession?.FallbackReason switch
				{
					AdviceSession.Fallback.Timeout => "本地，AI 超时",
					AdviceSession.Fallback.Failed => "本地，AI 调用失败",
					AdviceSession.Fallback.Invalidated => "本地，AI 选招失效",
					_ => "唯一替补"
				};
				string actionStatus = actor.Died ? "已提交阵亡补位" : "已点选";
				SetStatus($"第 {snapshot.State.Round + 1} 回合{actionStatus} {choice.TrimEnd()}（{source}），等待游戏确认");
				_adviceConsole?.Write($"第 {snapshot.State.Round + 1} 回合  ·  {actionStatus} {choice.TrimEnd()}  ·  {source}  ·  等待确认", AdviceKind.Clicked);
			}
			else if (result == CombatBarClickResult.Unknown)
				ReportAdviceAction($"第 {snapshot.State.Round + 1} 回合  ·  无法确认是否已选，不重复点击，请手动核对", AdviceKind.Warning);
			else if (result == CombatBarClickResult.Unavailable)
				ReportAdviceAction(emergencyReplacementFailure is null
					? "当前操作不可用，请手动核对技能或换宠目标"
					: $"阵亡补位应急换宠失败：{emergencyReplacementFailure}", AdviceKind.Warning);
			else if (result == CombatBarClickResult.Waiting && (!automatic || !hadReservation && _adviceGate.Reserved))
				ReportAdviceAction(automatic ? "操作栏尚未开放，本回合已预约补点" : "操作栏尚不可用，请稍后手动操作", AdviceKind.Waiting);
			else if (!automatic) SetStatus("当前不能重复点选、PP未确认或选招栏未开放，请核对后手动操作");
		}
		catch (Exception)
		{
			if (_adviceLink.Linked) StopAdviceLink("点选异常，联动已停止，请手动核对本回合");
			else SetStatus("点选异常，请手动核对本回合");
		}
	}
}

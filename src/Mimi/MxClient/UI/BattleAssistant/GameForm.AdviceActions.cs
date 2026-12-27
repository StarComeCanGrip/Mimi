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
	private (BattleWatcher Watcher, int Generation, DateTime Start)? _linkedBattle;
	private uint? _manualNoticeRound;
	private Timer? _adviceTimer;
	private bool _adviceClickQueued;

	private void ReportAdviceAction(string message)
	{
		SetStatus(message);
		_adviceConsole?.Write(message);
	}

	private bool CanLinkAdvice() => !IsDisposed && !Disposing && !SnapshotMode &&
		ApplicationStartup.GetConfig() is { ShowBattleAdvice: true, UseCodexAdvice: true } &&
		_battleWatcher is { InBattle: true, ReplayActive: false, RoutineBattleLease: false } && aUqVmdQcfx();

	private void ToggleAdviceLink()
	{
		if (_linkedBattle != null)
		{
			StopAdviceLink("联动已停止，恢复手动操作");
			return;
		}
		if (!CanLinkAdvice() || _battleWatcher?.Snapshot is not { InBattle: true, State.Finished: 0 } snapshot)
		{
			SetStatus("请先开启 AI推荐，进入实战后再开启本局联动");
			return;
		}
		var watcher = _battleWatcher;
		if (MessageBox.Show(this, $"仅本局：自动点选推荐技能、主动换宠和阵亡补位。加载时推理首招，后续在战报结算后提前推理，开栏后最多再等{AdviceActionGate.ModelWaitMs / 1000}秒，超时采用本地建议。只剩一只可补位时直接换入；有多只时最多等模型2秒。估算PP仍需手动核对。\n\n切到其他窗口仍会联动，最小化时暂停点选。点击「停止联动」或本局结束即停止。关闭推荐控制台不能停止联动。确认开启？",
			"AI联动", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
		if (!CanLinkAdvice() || watcher != _battleWatcher || watcher.Snapshot is not { InBattle: true, State.Finished: 0 } current ||
			current.BroadcastGeneration != snapshot.BroadcastGeneration || current.State.StartedAt != snapshot.State.StartedAt)
		{
			SetStatus("对局已变化，未开启联动");
			return;
		}
		_linkedBattle = (watcher, current.BroadcastGeneration, current.State.StartedAt);
		_manualNoticeRound = null;
		_adviceTimer = new Timer { Interval = 250 };
		_adviceTimer.Tick += OnAdviceTick;
		_adviceTimer.Start();
		rQSUAayTSL.CckDyTrlav();
		ReportAdviceAction("本局联动已开启，切出窗口仍会联动，点击「停止联动」可停止");
	}

	private void StopAdviceLink(string message)
	{
		if (_linkedBattle == null) return;
		_linkedBattle = null;
		_adviceTimer?.Dispose();
		_adviceTimer = null;
		if (Disposing || IsDisposed) return;
		rQSUAayTSL.CckDyTrlav();
		ReportAdviceAction(message);
	}

	private void OnAdviceTick(object? sender, EventArgs args)
	{
		if (sender == _adviceTimer && _linkedBattle != null) ExecuteAdvice(true);
	}
	private void QueueAdviceClick()
	{
		if (_adviceClickQueued || _adviceTimer is not { } timer) return;
		_adviceClickQueued = true;
		BeginInvoke(() =>
		{
			_adviceClickQueued = false;
			if (timer == _adviceTimer && _linkedBattle != null) ExecuteAdvice(true);
		});
	}

	private void ExecuteAdvice(bool automatic)
	{
		try
		{
			var watcher = _battleWatcher;
			var snapshot = watcher?.Snapshot;
			if (!CanLinkAdvice() || watcher == null || snapshot is not { InBattle: true, State.Finished: 0 } ||
				(!automatic && ActiveForm != this) ||
				(_linkedBattle is { } link && (link.Watcher != watcher || link.Generation != snapshot.BroadcastGeneration ||
				link.Start != snapshot.State.StartedAt)))
			{
				if (automatic) StopAdviceLink("联动已停止：窗口或对局已变化");
				else SetStatus("请先开启 AI推荐，并在实战选招时操作");
				return;
			}
			if (!Visible || !Enabled || WindowState == FormWindowState.Minimized) return;
			if (_shownAdvice is not { } shown || shown.Snapshot != snapshot || (!automatic && _frostSwordSkillOverlay is not { Visible: true }) ||
				_battleRefreshPump?.HasPending == true ||
				ItyCuYe0Hr != null || hUZCKNgZe4 || _gameFlashHost is not { IsDisposed: false, Disposing: false } host || !host.EdH4C2Oew8())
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
			var result = _adviceGate.TryClick(snapshot, advice, automatic && _adviceSession?.WaitingForModel == true,
				Environment.TickCount64, action =>
				{
					var window = watcher.qE8yUfep33I(action.Actor, action.Skill, action.Target, action.Replacement);
					if (window is not { } bar || bar.kA20lJhoZMg() != snapshot.BroadcastGeneration ||
						bar.Jv20l46T4Dq() != snapshot.State.Round || bar.Cra0lmZ5BEk() != action.Species ||
						!bar.rKc0llyhrIX() || (!action.Replacement && !bar.icf0lFybBqF() && snapshot.State.Round != 0) || watcher.Snapshot != snapshot) return null;
					if (bar.n0w0lahq6BY()) return CombatBarClickResult.ActionChosen;
					hUZCKNgZe4 = true;
					try
					{
						return host.cwx4L27DE8(bar.U5K0lqJWNVL(), bar.RXY0ljccm1q(), snapshot.State.Round + 1,
							action.Actor, action.Skill, action.Target, action.Species);
					}
					finally { hUZCKNgZe4 = false; }
				});
			if (result == CombatBarClickResult.Clicked)
			{
				string choice = advice.Slot > 0 ? $"技能 {advice.Slot}" : $"{(actor.Died ? "阵亡补位" : "换入")} {-advice.Slot} 号 {advice.SwitchName}";
				ReportAdviceAction($"第 {snapshot.State.Round + 1} 回合已点选{choice}（{(advice.FromCodex ? "AI" : "本地")}），等待游戏结算");
			}
			else if (result == CombatBarClickResult.Unknown)
				ReportAdviceAction($"第 {snapshot.State.Round + 1} 回合点选返回异常，无法确认是否已选，不重复点击，请手动核对");
			else if (result is CombatBarClickResult.Unavailable or CombatBarClickResult.SelectionBarClosed)
				ReportAdviceAction(actor.Died ? "补位栏未开放或目标不可用，请手动补位" : "选招栏关闭或动作不可用，本回合请手动操作");
			else if (!automatic) SetStatus("当前不能重复点选、PP未确认或选招栏未开放，请核对后手动操作");
		}
		catch (Exception)
		{
			if (_linkedBattle != null) StopAdviceLink("点选异常，联动已停止，请手动核对本回合");
			else SetStatus("点选异常，请手动核对本回合");
		}
	}
}

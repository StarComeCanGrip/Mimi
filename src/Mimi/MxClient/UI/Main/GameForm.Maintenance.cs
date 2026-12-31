using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using MxClient.Core.Audio;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Diagnostics;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private const int RefreshQueued = 1;
	private const int FlushImmediately = 2;
	private const int TraceIntervalMs = 10000;

	private void QueueBattleRefresh(BattleSnapshot snapshot)
	{
		if (IsDisposed || Disposing || SnapshotMode) return;
		_battleRefreshPump?.Post(snapshot);
		if (!IsHandleCreated) return;
		int request = snapshot.Urgent || AreWindowsMerged() ? FlushImmediately : RefreshQueued;
		if (Interlocked.Or(ref _refreshRequests, request) != 0) return;
		try
		{
			BeginInvoke(new Action(DispatchBattleRefresh));
		}
		catch (InvalidOperationException)
		{
			Interlocked.Exchange(ref _refreshRequests, 0);
		}
	}

	private void DispatchBattleRefresh()
	{
		int requests = Interlocked.Exchange(ref _refreshRequests, 0);
		if (IsDisposed || Disposing || !IsHandleCreated) return;
		if ((requests & FlushImmediately) != 0 || _adviceLink.Enabled || AreWindowsMerged()) FlushBattleRefresh();
		else ScheduleBattleRefresh();
	}

	private void FlushBattleRefresh()
	{
		if (!IsDisposed && !Disposing && IsHandleCreated && _battleRefreshPump?.FlushNow() == true)
			PaintBattleWindows();
	}

	private void ScheduleBattleRefresh()
	{
		if (IsDisposed || Disposing || !IsHandleCreated || _battleRefreshPump?.HasPending != true) return;
		if (AreWindowsMerged())
		{
			FlushBattleRefresh();
			return;
		}
		_battleRefreshTimer.Interval = Math.Clamp(_battleRefreshPump.ThrottleMs, 10, 40);
		if (!_battleRefreshTimer.Enabled) _battleRefreshTimer.Start();
	}

	private void UpdateBattleRefreshRate()
	{
		if (_battleRefreshPump == null) return;
		_battleRefreshPump.ThrottleMs = _windowRuntime?.RepaintInterval ?? 33;
		if (_battleRefreshPump.HasPending) ScheduleBattleRefresh();
	}

	private void OnBattleRefreshTick(object? sender, EventArgs args)
	{
		if (IsDisposed || Disposing || !IsHandleCreated || _battleRefreshPump == null)
		{
			_battleRefreshTimer.Stop();
			return;
		}
		if (_battleRefreshPump.TryFlush()) PaintBattleWindows();
		if (!_battleRefreshPump.HasPending) _battleRefreshTimer.Stop();
	}

	private void PaintBattleWindows()
	{
		if (IsDisposed || Disposing) return;
		try
		{
			using var measurement = _uiWorkMeter?.Measure(UiWorkKind.BattlePaint) ?? default;
			rQSUAayTSL?.Update();
			FPMhhTaG9A?.Update();
			XtNIkVsITL();
			var overview = _embeddedOverview ?? _teamOverviewWindow;
			if (overview is { IsDisposed: false, Visible: true }) overview.Update();
			var report = _embeddedReport ?? _battleReportWindow;
			if (report is { IsDisposed: false, Visible: true }) report.R1gLAcQ4Pw();
			EiVV4mJ5GN();
			if (overview is { IsDisposed: false, Visible: true }) overview.Sh0eu7ngDG();
			if (!wRCjAOrmVC()) return;
			var control = _tooltipController.nSDMyUv1bS();
			if (control is not { IsDisposed: false, Disposing: false, IsHandleCreated: true, Visible: true }) return;
			var point = mJD7nEKuUy(control.PointToClient(System.Windows.Forms.Cursor.Position));
			_tooltipController.JSWoAUWs1t(control, _petCardRenderer.cYlyVtpjeRU(point), n8MUvkLxHJ);
		}
		catch (Exception error)
		{
			Trace.WriteLine(error.Message);
		}
	}

	private bool IsGameInForeground() => !SnapshotMode && !IsDisposed && Visible &&
		WindowState != FormWindowState.Minimized && !i2PUUPwuH8 && _battleWatcher?.SceneReady == true &&
		_gameFlashHost is { IsDisposed: false, IsHandleCreated: true, Visible: true } &&
		RifeDisplaySurfaceForm.gDwHTzNry1X() == Handle;

	private bool ShouldDeferMemoryTrim()
	{
		var watcher = _battleWatcher;
		long lastBattle = Math.Max(_lastFlashBattleAt, Math.Max(watcher?.BattleEndedAt ?? 0, watcher?.ServerBattleClosedAt ?? 0));
		return IsGameInForeground() || _replayCancellation != null || _flashBattleLocked || IsRoutineRunning() ||
			watcher?.InBattle == true || MemoryPolicy.HoldForBattleTransition(Environment.TickCount64, lastBattle, watcher?.MatchRequestAt ?? 0);
	}

	private void OnMaintenanceTick(object? sender, EventArgs args)
	{
		if (IsDisposed || Disposing) return;
		using var measurement = _uiWorkMeter?.Measure(UiWorkKind.MaintenanceTick) ?? default;
		hAinmwglIi();
		R0M3XHv3hO();
		DRv3R8ORFH();
		uv5VaC4u8p();
		gcdqrBQwEn();
		ubXl2wGnVY();
		_battleAssistantPanel.RefreshPreparationStatus();
		if (JSLWA2fwNd(Environment.TickCount64)) nUwWf49GUM();
		RefreshFlashPlayback();
		if (IsDisposed || Disposing) return;
		RefreshRankDisplay();
		UpdateEmergencyButton();
		if (_windowRuntime?.Memory.EvaluateAutomatic(ShouldDeferMemoryTrim()) is { Trim: true } plan)
			SetStatus(MemoryPolicy.Describe(plan) + "（内存自动优化）");
		if (_replayCancellation == null) RefreshLiveSession();
		RefreshScreenRecording();
		SessionMute.MuteGame();
	}

	private void RefreshLiveSession()
	{
		KUD3OC0lmA();
		q31Ff19by8();
		if (_battleWatcher != null && _battleWatcher.TryTakeThreadNotice(out string notice)) SetStatus(notice);
		MnZ3L5qfx8();
		_battleWatcher?.rRkyUkX9J6L();
		NTF3506Nh5();
		YHeapRJLOQ();
		WriteMaintenanceTrace();
		RefreshIdleBattleData();
	}

	private void WriteMaintenanceTrace()
	{
		long now = Environment.TickCount64;
		if (now - _lastMaintenanceTrace < TraceIntervalMs) return;
		_lastMaintenanceTrace = now;
		try
		{
			var watcher = _battleWatcher;
			ClientTraceLogs.bCogxsfAeOh($"{DateTime.Now:HH:mm:ss.fff} battle={(watcher == null ? "null" : "ok")} " +
				$"inBattle={watcher?.InBattle} replay={_replayCancellation != null} routine={IsRoutineRunning()} " +
				$"scene={watcher?.Scene} ready={watcher?.SceneReady}{Environment.NewLine}");
		}
		catch (Exception error)
		{
			Trace.WriteLine(error.Message);
		}
	}

	private void RefreshIdleBattleData()
	{
		var watcher = _battleWatcher;
		if (watcher == null || watcher.InBattle) return;
		if (!IsRoutineRunning())
		{
			if (_intimacyCancellation == null)
			{
				watcher.RefreshTeamPanelsIfNeeded();
				_ = watcher.RefreshOwnElementRankAsync();
				_ = watcher.RefreshSettledRankAsync();
			}
			_ = watcher.PrewarmLadderAsync();
			_ = watcher.BackfillRivalRanksAsync();
		}
		watcher.GetQueryObservations().nxuyQjKEcrQ();
	}
}

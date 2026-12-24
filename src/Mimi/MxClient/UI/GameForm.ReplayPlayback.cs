using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Combat;
using MxClient.Core.Net;
using MxClient.Core.Replay;
using MxClient.Core.Replay.Recovered;
using MxClient.Core.Sniff;
using MxClient.UI.Recovered;
using MxClient.UI.Theming;
using MxClient.Startup;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private async Task PlayReplayAsync(string file, bool mirror)
	{
		if (!IsSelectedReplayCurrent(file))
			return;
		var watcher = _battleWatcher;
		if (watcher == null)
		{
			SetStatus("回放助手：尚未连接游戏");
			return;
		}
		if (watcher.InBattle || watcher.MatchRequestAt != 0 || IsRoutineRunning())
		{
			SetStatus("回放助手：请等对局、匹配或例程结束后再回放");
			return;
		}
		if (_replayCancellation != null)
			return;
		ReplayPlan plan;
		try
		{
			plan = ReplayPlan.Load(file);
		}
		catch (Exception ex)
		{
			SetStatus("回放助手：读取失败（" + ex.Message + "）");
			return;
		}
		int start = plan.FirstStart();
		if (start < 0)
		{
			SetStatus("回放助手：这份录制里没有开战帧，无法回放");
			return;
		}
		int displayMode = ApplicationStartup.GetConfig().CombatModeData;
		if (mirror)
		{
			try
			{
				plan = ReplayPerspectiveTransformer.MirrorBattle(plan, start);
			}
			catch (CombatDecodeException ex)
			{
				SetStatus("回放助手：镜像失败（" + ex.Message + "）");
				return;
			}
		}
		try
		{
			plan = ReplayDisplayModeTransformer.ApplyMode(plan, start, displayMode);
		}
		catch (CombatDecodeException ex)
		{
			SetStatus("回放助手：显示模式设置失败（" + ex.Message + "）");
			return;
		}
		if (watcher != _battleWatcher || watcher.InBattle || watcher.MatchRequestAt != 0 || IsRoutineRunning())
			return;

		using var session = new CancellationTokenSource();
		_replayCancellation = session;
		_replayPaused = false;
		_pendingReplaySkipRounds = 0;
		_replayTargetRound = 0;
		_recordingPanel?.SetPlaybackState(true, false);
		try
		{
			if (watcher.ReplayInGameReady && _playbackResources != null && _playbackResources.ROGgHmRlpN6() && !fnbmRB1gFY)
				await PlayReplayInGameAsync(file, watcher, plan, start, mirror, session.Token);
			else
				await PlayReplayBroadcastAsync(file, watcher, plan.SliceBattle(start), mirror, 0, session.Token);
		}
		finally
		{
			_replayCancellation = null;
			if (_recordingPanel is { IsDisposed: false } panel)
				panel.SetPlaybackState(false, false);
		}
	}

	private async Task PlayReplayBroadcastAsync(string file, BattleWatcher watcher, ReplayPlan plan, bool mirror, int resume, CancellationToken ct)
	{
		if (ct.IsCancellationRequested || IsDisposed || watcher != _battleWatcher || watcher.InBattle)
			return;
		var session = new BroadcastReplaySession { Owner = this, Mirror = mirror };
		session.Replay = new BattleReplay { Catalog = watcher.Catalog };
		session.Replay.Broadcast.ShowExtras = watcher.Broadcast.ShowExtras;
		session.Replay.Broadcast.ShowHits = watcher.Broadcast.ShowHits;
		session.Replay.Broadcast.ShowGuard = watcher.Broadcast.ShowGuard;
		int totalRounds = plan.Steps.Count(step => step.Cmd == 720900);
		watcher.FrameIn += session.OnLiveFrame;
		string reason = "战报回放结束";
		try
		{
			SetStatus(resume > 0 ? "回放助手：游戏画面卡住，继续播放普通战报" : "回放助手：正在播放普通战报");
			for (int position = 0; position < resume; position++)
			{
				ct.ThrowIfCancellationRequested();
				session.Feed(plan.Steps[position]);
				if ((position + 1) % 32 == 0)
					await Task.Yield();
			}
			ct.ThrowIfCancellationRequested();
			var report = new BattleReportForm(session.Replay.Broadcast, false, true, ApplicationStartup.GetConfig().BroadcastFontPt);
			var previousReport = _replayReport;
			_replayReport = report;
			previousReport?.Close();
			report.FormClosed += (_, _) =>
			{
				if (_replayReport == report)
					_replayReport = null;
				var currentSession = _replayCancellation;
				if (currentSession != null && currentSession.Token == ct)
					currentSession.Cancel();
			};
			report.MIHLWpJ5Ij(n8MUvkLxHJ);
			ClientThemeManager.j9Ey0EZQ9HN(report);
			report.UA0LUSE4Ae();
			report.QF3LtAN6wQ(this);
			report.Show(this);
			if (session.Replay.Snapshot is { } initialSnapshot)
				report.mBLLTaYEck(initialSnapshot);
			_recordingPanel?.SetProgress(session.Rounds, totalRounds);

			for (int position = resume; position < plan.Steps.Count; position++)
			{
				ct.ThrowIfCancellationRequested();
				if (IsDisposed || watcher != _battleWatcher || watcher.InBattle)
					throw new OperationCanceledException();
				int wait = position == resume ? 0 : plan.DelayBefore(position);
				while (true)
				{
					int skipRounds = Interlocked.Exchange(ref _pendingReplaySkipRounds, 0);
					if (skipRounds > 0)
						_replayTargetRound = Math.Max(_replayTargetRound, Math.Min(totalRounds, session.Rounds + skipRounds));
					if (_replayTargetRound > session.Rounds || (wait <= 0 && !_replayPaused))
						break;
					int interval = _replayPaused ? 100 : Math.Min(wait, 100);
					await Task.Delay(interval, ct);
					if (!_replayPaused)
						wait -= interval;
				}
				ct.ThrowIfCancellationRequested();
				if (IsDisposed || watcher != _battleWatcher || watcher.InBattle)
					throw new OperationCanceledException();
				var step = plan.Steps[position];
				session.Feed(step);
				if (session.Replay.Snapshot is { } snapshot)
					report.mBLLTaYEck(snapshot);
				_recordingPanel?.SetStatus($"战报回放：{Path.GetFileName(file)}\n第 {session.Rounds} / {totalRounds} 回合");
				_recordingPanel?.SetProgress(session.Rounds, totalRounds);
				if (step.Cmd == 720900 && !session.Replay.InBattle)
					break;
				if ((position + 1) % 32 == 0)
					await Task.Yield();
			}
			if (session.Replay.InBattle)
				reason = "已播完现有记录，原录缺终局";
			if (session.UnreadableRounds > 0)
				reason += $"，有 {session.UnreadableRounds} 段结算无法读取";
		}
		catch (OperationCanceledException)
		{
			reason = Volatile.Read(in session.LiveBattleDetected) != 0 ? "检测到真实开战，已停止战报回放" : "战报回放已停止";
		}
		catch (Exception ex)
		{
			reason = "战报回放出错：" + ex.Message;
		}
		finally
		{
			watcher.FrameIn -= session.OnLiveFrame;
			if (!IsDisposed && IsSelectedReplayCurrent(file))
			{
				if (_recordingPanel is { IsDisposed: false } panel)
					panel.SetStatus($"{reason}（{session.Rounds}/{totalRounds} 回合）");
				SetStatus("回放助手：" + reason);
			}
		}
	}

	private sealed class BroadcastReplaySession
	{
		public GameForm Owner = null!;
		public BattleReplay Replay = null!;
		public bool Mirror;
		public int Rounds;
		public int UnreadableRounds;
		public int LiveBattleDetected;

		internal void OnLiveFrame(Adf.Frame frame)
		{
			if (frame.Head.CmdId == 720897 && frame.Body.Length >= 4 && BinaryPrimitives.ReadInt32BigEndian(frame.Body) == 0)
			{
				Interlocked.Exchange(ref LiveBattleDetected, 1);
				Owner._replayCancellation?.Cancel();
			}
		}

		internal void Feed(ReplayPlan.Step step)
		{
			if (Mirror && step.Cmd == 720899)
				return;
			try
			{
				Replay.Feed(step.Cmd, step.Body);
			}
			catch (CombatDecodeException) when (step.Cmd != 720897)
			{
				if (step.Cmd == 720900)
					UnreadableRounds++;
			}
			if (step.Cmd == 720900)
				Rounds++;
		}

		static BroadcastReplaySession() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

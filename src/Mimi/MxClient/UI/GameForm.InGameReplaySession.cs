using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Net;
using MxClient.Core.Replay;
using MxClient.Core.Sniff;
using MxClient.UI.Controls;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private sealed class InGameReplaySession
	{
		public GameForm Owner = null!;
		public BattleWatcher Watcher = null!;
		public FlashActiveXHost Host = null!;
		public string File = null!;
		public CancellationToken Cancellation;
		public bool Mirror;
		public bool OriginalRecordFrames;
		public int LiveBattleDetected;
		public int TotalRounds;
		public int Rounds;
		public bool AwaitingAnimation;
		public InGameReplay.ReplayCommandTracker ClientCommands = null!;
		public bool StartDelivered;
		public int BroadcastGeneration;
		public bool ReadyDelivered;
		public byte[]? LastResultBody;
		public ReplayPlan.Step? LastResultStep;
		public bool FinishDelivered;

		internal void OnLiveFrame(Adf.Frame frame)
		{
			if (frame.Head.CmdId == 720897 && frame.Body.Length >= 4 && BinaryPrimitives.ReadInt32BigEndian(frame.Body) == 0)
			{
				Interlocked.Exchange(ref LiveBattleDetected, 1);
				Watcher.ReplayActive = false;
				Watcher.RecordFrames = OriginalRecordFrames;
				Owner._replayCancellation?.Cancel();
			}
		}

		// User cancellation still allows the current animation and local stop frames to finish.
		internal bool IsCurrent() => Volatile.Read(in LiveBattleDetected) == 0 && Watcher.ReplayActive
			&& Owner.HpiUMc0B8j() && !Owner.IsDisposed
			&& Owner._battleWatcher == Watcher && Owner._gameFlashHost == Host;

		internal bool HasExitedBattle()
		{
			var health = Host?.eR046edm8w();
			if (health.HasValue && health.GetValueOrDefault().World)
				return !health.GetValueOrDefault().Battle;
			if (Host == null || Owner._playbackResources == null || !Owner._playbackResources.ROGgHmRlpN6())
				return false;
			try
			{
				return Host.W1448ZK02E(null) == false;
			}
			finally
			{
				Host.W1448ZK02E(Watcher.InBattle);
			}
		}

		internal void SetFastForward(bool enabled)
		{
			if (Owner._replayFastForward == enabled)
				return;
			Owner._replayFastForward = enabled;
			Owner.SetSpeed(Owner.TU0mqVXT13);
		}

		internal void UpdateFastForward()
		{
			int skipRounds = Owner.TakePendingReplaySkipRounds();
			if (skipRounds > 0)
				Owner._replayTargetRound = Math.Max(Owner._replayTargetRound, Math.Min(TotalRounds, Rounds + skipRounds));
			if (!AwaitingAnimation && Owner._replayTargetRound <= Rounds)
				Owner._replayTargetRound = 0;
			SetFastForward(!Cancellation.IsCancellationRequested
				&& (Owner._replayTargetRound > Rounds || (AwaitingAnimation && Owner._replayFastForward)));
		}

		internal async Task DeliverFramesAsync(List<ReplayPlan.Step> frames, bool localStop = false)
		{
			for (int index = 0; index < frames.Count; index++)
			{
				var step = frames[index];
				if (!IsCurrent())
					throw new OperationCanceledException();
				if (Mirror && step.Cmd == 720899)
					continue;
				bool isResult = step.Cmd == 720900;
				if (isResult && !localStop && !InGameReplay.HasCompleteRoundResult(step))
					throw new IOException("原录有一段结算不完整");
				if (step.Cmd == 720897)
					ClientCommands.MarkCurrent(720898u);
				if (isResult)
					ClientCommands.MarkCurrent(720902u);
				int generation = Watcher.ReplayEnqueue(step.Cmd, step.Body, 0u);
				if (generation < 0)
					throw new OperationCanceledException();
				if (step.Cmd == 720897)
				{
					StartDelivered = true;
					BroadcastGeneration = generation;
				}
				long deadline = Environment.TickCount64 + 5000;
				while (Watcher.ReplayPending > 0 && Environment.TickCount64 < deadline)
				{
					if (!IsCurrent())
						throw new OperationCanceledException();
					if (Watcher.ReplayPings < 2 && !Watcher.ReplayPing())
						break;
					await Task.Delay(60);
				}
				if (!IsCurrent())
					throw new OperationCanceledException();
				if (Watcher.ReplayPending > 0)
					throw new IOException($"游戏未收到回放帧 0x{step.Cmd:X6}");
				if (step.Cmd == 720898)
					ReadyDelivered = true;
				if (isResult)
				{
					LastResultBody = step.Body;
					if (!localStop)
					{
						Rounds++;
						LastResultStep = step;
					}
					FinishDelivered = R3DjWNeXsH(step.Body);
					AwaitingAnimation = !FinishDelivered;
				}
				if (index < frames.Count - 1)
					await Task.Delay(350);
			}
			if (localStop)
				return;
			int targetRound = Owner._replayTargetRound;
			Owner._recordingPanel?.SetStatus($"游戏内回放：{Path.GetFileName(File)}\n第 {Rounds} / {TotalRounds} 回合"
				+ (targetRound > Rounds ? $"（快进中 → 第 {targetRound} 回合）" : (Owner._replayPaused ? "（已暂停）" : "")));
			Owner._recordingPanel?.SetProgress(Rounds, TotalRounds);
		}

		internal async Task<bool> WaitForClientCommandAsync(uint command, int timeoutMs)
		{
			long deadline = Environment.TickCount64 + timeoutMs;
			while (Environment.TickCount64 < deadline)
			{
				if (!IsCurrent())
					throw new OperationCanceledException();
				UpdateFastForward();
				if (ClientCommands.TryObserveNew(command))
					return true;
				await Task.Delay(60);
			}
			return false;
		}

		internal async Task<bool> WaitForNotificationAsync(Task notification, int timeoutMs)
		{
			try
			{
				await notification.WaitAsync(TimeSpan.FromMilliseconds(timeoutMs), Cancellation);
				return true;
			}
			catch (TimeoutException)
			{
				return false;
			}
		}

		internal async Task WaitForRoundAnimationAsync()
		{
			if (!AwaitingAnimation)
				return;
			if (!await WaitForClientCommandAsync(720902u, 30000))
				throw new TimeoutException("游戏未确认本回合动画结束，已停止推进");
			AwaitingAnimation = false;
			UpdateFastForward();
		}

		static InGameReplaySession() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

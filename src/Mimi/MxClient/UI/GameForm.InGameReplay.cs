using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MxClient.Core.Combat;
using MxClient.Core.Replay;
using MxClient.Core.Sniff;
using MxClient.Startup;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private async Task PlayReplayInGameAsync(string file, BattleWatcher watcher, ReplayPlan plan, int start, bool mirror, CancellationToken ct)
	{
		var session = new InGameReplaySession { Watcher = watcher, Owner = this, Cancellation = ct, Mirror = mirror, File = file };
		var segments = InGameReplay.Segments(plan, start);
		byte[]? terminalBody = segments.SelectMany(group => group)
			.Where(step => ReplayPlan.IsFinish(step, body =>
			{
				try
				{
					var result = CombatCodec.DecodeFightResult(body).CombatResInfo;
					return result != null && result.Finished != 0;
				}
				catch
				{
					return false;
				}
			})).Select(step => step.Body).FirstOrDefault();
		session.TotalRounds = segments.Sum(group => group.Count(step => step.Cmd == 720900));
		_recordingPanel?.SetProgress(0, session.TotalRounds);
		session.OriginalRecordFrames = watcher.RecordFrames;
		watcher.RecordFrames = false;
		watcher.FrameIn += session.OnLiveFrame;
		session.ClientCommands = new InGameReplay.ReplayCommandTracker();
		var opening = new InGameReplay.ReplayStartSignal();
		watcher.ReplayClientFrame += session.ClientCommands.OnClientCommand;
		watcher.ReplayClientFrameBody += opening.OnClientFrame;
		bool npcEntered = false;
		bool flashExited = false;
		bool playbackFailed = false;
		session.Host = _gameFlashHost;
		session.BroadcastGeneration = watcher.Broadcast.Generation;
		string reason = "回放结束";
		SetSpeed(ApplicationStartup.GetConfig().ReplayOnly ? ApplicationStartup.GetConfig().SpeedFactor : TU0mqVXT13);
		_recordingPanel?.SetPlaybackState(true, false);
		try
		{
			try
			{
				if (ct.IsCancellationRequested || !watcher.AUYymetvZ6l())
				{
					reason = "游戏正在开始其他对局，回放已取消";
					throw new OperationCanceledException();
				}
				Interlocked.Exchange(ref AvIRCn5JeZ, 1);
				try
				{
					if (watcher.Scene != 144 && watcher.TryJumpNow(144, keepCurrentScene: false, 1))
					{
						for (int attempt = 0; attempt < 60 && watcher.Scene != 144; attempt++)
							await Task.Delay(100, ct);
						Hysqqyyf9H();
						await Task.Delay(1500, ct);
					}
					else
					{
						Hysqqyyf9H();
					}
					ct.ThrowIfCancellationRequested();
					await session.DeliverFramesAsync(new List<ReplayPlan.Step>
					{
						new(0, 196621u, InGameReplay.NpcRoleBody(watcher.SelfRoleRecord))
					});
					npcEntered = true;
					await Task.Delay(500);
					opening.ArmInvitation();
					await session.DeliverFramesAsync(new List<ReplayPlan.Step>
					{
						new(0, 721155u, InGameReplay.InviteBody(2053767492u, 6))
					});
					cl5atN1WIo($"replay: npc entered (self-record={((watcher.SelfRoleRecord == null) ? "no" : "yes")}) + pk invite pushed inviter=0x{2053767492u:X8}");
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception ex)
				{
					cl5atN1WIo("replay: pk invite failed " + ex.Message);
				}

				_recordingPanel?.SetStatus("「奶龙回放NPC」向你发起了对战邀请：在游戏弹框里点「接受」开始回放\n（本地回放，不会真的打，服务端不知道）");
				SetStatus("回放助手：在游戏弹出的对战邀请里点「接受」开始回放（2 分钟内有效）");
				if (!await session.WaitForNotificationAsync(opening.Decision, 3000))
				{
					cl5atN1WIo("replay: no answer to invite in 3s (popup suppressed?) → hint: click the NPC");
					_recordingPanel?.SetStatus("邀请框没弹出来？直接点剧院里的「奶龙回放NPC」→ 选「对战」也能开始回放\n（本地回放，不会真的打，服务端不知道）");
					SetStatus("回放助手：没弹邀请框的话，点剧院里的「奶龙回放NPC」发起对战即可开始回放（2 分钟内有效）");
					await session.WaitForNotificationAsync(opening.Decision, 117000);
				}
				ct.ThrowIfCancellationRequested();
				if (!opening.Decision.IsCompleted)
				{
					reason = "2 分钟内没有接受邀请，回放已取消";
					throw new OperationCanceledException();
				}
				var decision = await opening.Decision;
				if (decision != InGameReplay.ReplayWaitOutcome.BattleStarted)
					await session.DeliverFramesAsync(new List<ReplayPlan.Step>(1) { InGameReplay.CreateInvitationReset() }, localStop: true);
				if (decision == InGameReplay.ReplayWaitOutcome.InvitationDeclined)
				{
					reason = "回放邀请已取消";
					throw new OperationCanceledException();
				}
				if (decision == InGameReplay.ReplayWaitOutcome.InvitationAccepted)
				{
					await session.WaitForNotificationAsync(opening.BattleStarted, 1200);
					cl5atN1WIo("replay: invite accepted → deliver start frame");
				}
				if (ct.IsCancellationRequested)
				{
					reason = "回放已取消";
					throw new OperationCanceledException();
				}

				var script = InGameReplay.Script(plan, start);
				foreach (var group in script)
				{
					if (!session.IsCurrent())
						throw new OperationCanceledException();
					if (ct.IsCancellationRequested && !session.StartDelivered)
						break;
					if (ct.IsCancellationRequested)
						_recordingPanel?.SetStatus("正在为您停止回放，请等待本回合动画结束~");
					await session.WaitForRoundAnimationAsync();
					if (ct.IsCancellationRequested & session.ReadyDelivered)
						break;
					session.UpdateFastForward();
					if (!session.FinishDelivered && group.WaitFor != 720897)
					{
						while (_replayPaused && !_replayFastForward && !ct.IsCancellationRequested)
						{
							if (!session.IsCurrent())
								throw new OperationCanceledException();
							_recordingPanel?.SetStatus("已暂停（本回合动画已结束），点继续接着放");
							await Task.Delay(150);
							session.UpdateFastForward();
						}
					}
					if (group.WaitFor == 720898 && !await session.WaitForClientCommandAsync(720898u, 45000))
						throw new TimeoutException("游戏未确认回放开战就绪");
					var frames = ct.IsCancellationRequested
						? group.Frames.TakeWhile(step => step.Cmd != 720899 && step.Cmd != 720900).ToList()
						: group.Frames;
					if (session.FinishDelivered)
						frames = frames.Where(step => step.Cmd == 720927 || step.Cmd == 720994).ToList();
					await session.DeliverFramesAsync(frames);
				}
				await session.WaitForRoundAnimationAsync();
				if (ct.IsCancellationRequested && !session.FinishDelivered)
				{
					if (!session.StartDelivered)
					{
						reason = "回放已取消";
						return;
					}
					byte[]? stopBody = terminalBody != null ? InGameReplay.CreateLocalStopResult(terminalBody, watcher.Model.Round + 1) : null;
					if (stopBody == null && session.LastResultBody != null)
						stopBody = InGameReplay.CreateLocalStopResult(session.LastResultBody, watcher.Model.Round + 1);
					if (!session.ReadyDelivered || stopBody == null)
					{
						reason = "回放已停止，缺少可用的本地终局，未确认游戏退出战斗";
						return;
					}
					await session.DeliverFramesAsync(new List<ReplayPlan.Step> { new(0, 720900u, stopBody) }, localStop: true);
				}
				session.SetFastForward(false);
				if (session.FinishDelivered)
				{
					long deadline = Environment.TickCount64 + 5000;
					while (session.IsCurrent() && Environment.TickCount64 < deadline)
					{
						if (session.HasExitedBattle())
						{
							flashExited = true;
							break;
						}
						await Task.Delay(100);
					}
					if (!session.IsCurrent())
						throw new OperationCanceledException();
				}
				reason = ct.IsCancellationRequested ? "回放已停止" : "回放结束";
				if (!flashExited)
					reason += "，未确认游戏退出战斗";
			}
			catch (OperationCanceledException)
			{
				if (!reason.Contains("取消"))
					reason = Volatile.Read(in session.LiveBattleDetected) != 0 ? "检测到真实开战，已取消回放" : "回放已取消";
			}
			catch (Exception ex)
			{
				playbackFailed = session.StartDelivered && (ex is TimeoutException or IOException);
				reason = "回放出错：" + ex.Message;
				cl5atN1WIo("replay error: " + ex);
			}
		}
		finally
		{
			cl5atN1WIo($"replay: end file={Path.GetFileName(file)} rounds={session.Rounds}/{session.TotalRounds} why={reason} cancelled={ct.IsCancellationRequested}");
			watcher.ReplayClientFrame -= session.ClientCommands.OnClientCommand;
			watcher.ReplayClientFrameBody -= opening.OnClientFrame;
			if (npcEntered && Volatile.Read(in session.LiveBattleDetected) == 0)
			{
				try
				{
					watcher.ReplayEnqueue(196622u, InGameReplay.NpcLeaveBody(), 0u);
					long deadline = Environment.TickCount64 + 3000;
					while (watcher.ReplayPending > 0 && Environment.TickCount64 < deadline
						&& Volatile.Read(in session.LiveBattleDetected) == 0 && watcher.ReplayActive
						&& (watcher.ReplayPings >= 2 || watcher.ReplayPing()))
						await Task.Delay(60);
				}
				catch
				{
				}
			}
			if (session.StartDelivered && Volatile.Read(in session.LiveBattleDetected) == 0)
				watcher.ForceEndBattle("replay " + reason, session.BroadcastGeneration);
			watcher.ReplayActive = false;
			Interlocked.Exchange(ref AvIRCn5JeZ, 0);
			Hysqqyyf9H();
			watcher.RecordFrames = session.OriginalRecordFrames;
			cZKtJahxHJ = watcher.BattleEndedAt;
			if (ApplicationStartup.GetConfig().ReplayOnly)
				SetSpeed(1m);
			_replayFastForward = false;
			SetSpeed(TU0mqVXT13);
			watcher.FrameIn -= session.OnLiveFrame;
			var fallback = playbackFailed && !ct.IsCancellationRequested && Volatile.Read(in session.LiveBattleDetected) == 0
				&& !IsDisposed && _battleWatcher == watcher && !watcher.InBattle ? plan.SliceBattle(start) : null;
			int resume = fallback?.ResumeAfter(session.LastResultStep) ?? -1;
			if (fallback != null && resume >= 0 && fallback.NextRound(resume) >= 0)
				await PlayReplayBroadcastAsync(file, watcher, fallback, mirror, resume, ct);
			else if (!IsDisposed && IsSelectedReplayCurrent(file))
			{
				_recordingPanel?.SetStatus($"{reason}（{session.Rounds} 回合）");
				SetStatus("回放助手：" + reason);
			}
		}
	}
}

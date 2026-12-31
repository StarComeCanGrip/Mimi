using System;
using System.Threading;
using MxClient.Core.Combat;
using MxClient.Core.Diagnostics;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private long _nextManualSwitchAt;
	private long _nextManualEntryAt;
	private long _emergencyUiRequest;

	private void SubmitManualSkill(int actor, ushort skill)
	{
		_adviceGate.CancelReservation();
		var watcher = _battleWatcher;
		var snapshot = watcher?.Snapshot;
		long request = BeginManualRequest("skill", actor, skill, snapshot);
		if (watcher == null || !watcher.InBattle)
		{
			ShowEmergencyResult("应急操作：当前不在战斗", request);
			return;
		}
		if (snapshot == null || watcher != _battleWatcher || C6SUb93R86() || IsRoutineRunning())
		{
			ShowEmergencyResult("应急操作：当前无法应急出招", request);
			return;
		}

		string result;
		try
		{
			ShowEmergencyResult("应急操作：正在提交所选技能", request);
			result = watcher.SubmitEmergencySkill(actor, skill, snapshot, request);
		}
		catch (Exception error)
		{
			ExceptionDiagnostics.mnOgxveYiC5(error, "emergency_skill", false);
			result = "提交失败，请查看诊断记录";
		}
		if (watcher == _battleWatcher && snapshot.BroadcastGeneration == watcher.Snapshot?.BroadcastGeneration)
			ShowEmergencyResult("应急操作：" + result, request);
	}

	private void SubmitManualSwitch(int target)
	{
		_adviceGate.CancelReservation();
		var watcher = _battleWatcher;
		long request = BeginManualRequest("swap", target, snapshot: watcher?.Snapshot);
		if (watcher == null || !watcher.InBattle)
		{
			ShowEmergencyResult("应急操作：当前不在战斗", request);
			return;
		}
		if (watcher.Snapshot is not { } snapshot || !CanSwitchManually(watcher, snapshot))
		{
			ShowEmergencyResult("应急换宠：当前无法换宠", request);
			return;
		}
		var state = snapshot.State;
		if (target is < 1 or > 6 || target == state.MyActiveIndex ||
			BattleState.Find(state.MySpirits, target) is not { Id: not 0, Hp: > 0, Died: false })
		{
			ShowEmergencyResult("应急换宠：请选择存活的后排宠物", request);
			return;
		}
		long now = Environment.TickCount64;
		if (now < _nextManualSwitchAt)
		{
			ShowEmergencyResult("应急换宠：请求刚提交，请等待游戏确认", request);
			return;
		}
		_nextManualSwitchAt = now + 700;
		if (_manualReservation != null) FinishManualReservation("已选换宠，预约已取消");
		ShowEmergencyResult("应急换宠：" + watcher.SubmitEmergencySwitch(snapshot, target, request).Message, request);
	}

	private void SubmitManualEntry()
	{
		long request = BeginManualRequest("force_enter");
		var watcher = _battleWatcher;
		long now = Environment.TickCount64;
		if (watcher == null) ShowEmergencyResult("应急操作：连接尚未准备好", request);
		else if (watcher.InBattle) ShowEmergencyResult("应急操作：当前对局已建立，请使用出招或换宠，不要重复开战", request);
		else if (!CanEnterManually()) ShowEmergencyResult("应急操作：当前无法强进对局", request);
		else if (now < _nextManualEntryAt) ShowEmergencyResult("应急操作：强进请求刚提交，请等待回执", request);
		else
		{
			_nextManualEntryAt = now + 1500;
			uint rival = ((watcher.Model.RivalUin != 0) ? watcher.Model.RivalUin : 800501u);
			byte entryType = (byte)((watcher.Model.RivalUin != 0) ? 1 : 2);
			byte[] body = new byte[9]
			{
				entryType,
				(byte)(rival >> 24),
				(byte)(rival >> 16),
				(byte)(rival >> 8),
				(byte)rival,
				0,
				0,
				0,
				0
			};
			bool sent = watcher.InjectRaw(720897u, body, 0u, "manual_force_enter");
			cl5atN1WIo($"emergency force-enter type={entryType} rival=0x{rival:X} sent={sent}");
			ShowEmergencyResult(sent ? "应急操作：强进请求已发送，等待回执" : "应急操作：强进请求发送失败", request);
		}
	}

	private long BeginManualRequest(string action, int index = 0, ushort? skill = null, BattleSnapshot? snapshot = null)
	{
		long request = Interlocked.Increment(ref _emergencyUiRequest);
		if (ExceptionDiagnostics.XdngxwFs8pH())
		{
			if (snapshot == null)
			{
				snapshot = _battleWatcher?.Snapshot;
			}
			ExceptionDiagnostics.neggxWHy6IB("emergency_ui", new
			{
				action,
				request,
				index,
				skill,
				generation = snapshot?.BroadcastGeneration,
				round = snapshot?.State.Round,
				active = snapshot?.State.MyActiveIndex,
				inBattle = (_battleWatcher?.InBattle ?? false),
				replay = C6SUb93R86(),
				routine = IsRoutineRunning(),
				playbackBridge = (_playbackResources?.ROGgHmRlpN6() ?? false)
			});
		}
		return request;
	}

	private void ShowEmergencyResult(string message, long request = 0)
	{
		if (IsDisposed || request != 0 && request != Volatile.Read(ref _emergencyUiRequest)) return;
		SetStatus(message);
		_emergencyForm?.ShowStatus(message);
		if (ExceptionDiagnostics.XdngxwFs8pH())
			ExceptionDiagnostics.neggxWHy6IB("emergency_ui_result", new { request, text = message });
	}
}

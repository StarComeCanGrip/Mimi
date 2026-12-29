using System;
using System.Linq;
using MxClient.Core.Combat;
using MxClient.Core.Diagnostics;

namespace MxClient.Core.Sniff;

public sealed partial class BattleWatcher
{
	private readonly record struct EmergencyRequest(long Token, long UiRequest, int Generation,
		uint Round, int Slot, ushort Skill);

	internal readonly record struct EmergencyActionWindow(int Generation, uint Round, bool Ready,
		bool Submitted, bool Allowed, uint MyUin, uint RivalUin, uint Species)
	{
		// 游戏显示的回合从 1 开始。手动预约在可选招时指向下一回合，开局换宠也延后一回合。
		internal uint ManualReservationRound(bool switching) =>
			Ready || (switching && Round == 0) ? Round + 1 : Round;
	}

	// 与战斗模型共用 _stateLock。Ready 可以早于操作栏显示，提交记录也可能来自游戏本身。
	private int _emergencyGeneration = -1;
	private uint _emergencyRound;
	private uint? _readyRound;
	private uint? _submittedRound;
	private uint? _skillSubmittedRound;
	private int _confirmedSlot;
	private uint? _followupRound;
	private int _followupSlot;
	private long _emergencyToken;
	private EmergencyRequest _currentRequest;
	private EmergencyRequest _sentRequest;

	internal EmergencyActionWindow? GetActionWindow(int actor, ushort skill, int target = 0, bool replacement = false)
	{
		lock (_stateLock)
		{
			if (_disposed || !InBattle || !SceneReady || Model.Finished != 0 || _socketTap.ReplayActive ||
				CurrentBattleByRoutine || RoutineBattleLease || actor is < 1 or > 6 ||
				Model.MyActiveIndex != actor || Model.MyActive is not { } active) return null;

			var bar = Model.State.Bar;
			if (replacement)
			{
				if (!active.Died || skill != 0 || target == 0 || !bar.CanChangeSpirit) return null;
			}
			else if (active.Hp <= 0 || active.Died) return null;

			uint species = 0;
			if (target != 0)
			{
				if (LivingReserve(actor, target) is not { } reserve) return null;
				species = reserve.Id;
			}
			else if (skill == 0 || !active.SkillIds.Contains(skill)) return null;

			bool submitted = _submittedRound == Model.Round ||
				replacement && _submittedReplacement == (Broadcast.Generation, Model.Round, actor);
			return new(Broadcast.Generation, Model.Round, _readyRound == Model.Round,
				submitted, target == 0 ? bar.CanAttack : bar.CanChangeSpirit,
				Model.MyUin, Model.RivalUin, species);
		}
	}

	private SpiritState? LivingReserve(int actor, int target)
	{
		if (target is < 1 or > 6 || actor == target) return null;
		var pet = CombatModel.Find(Model.MySpirits, target);
		return pet is { Id: not 0, Hp: > 0, Died: false } ? pet : null;
	}

	private void ResetEmergencyState(bool resetReady)
	{
		_emergencyGeneration = Broadcast.Generation;
		_emergencyRound = Model.Round;
		_emergencyToken++;
		_submittedRound = _skillSubmittedRound = null;
		_submittedReplacement = null;
		_confirmedSlot = 0;
		_currentRequest = _sentRequest = default;
		ClearSwitchFollowup();
		if (resetReady) _readyRound = null;
	}

	private void SyncEmergencyRound()
	{
		bool newBattle = _emergencyGeneration != Broadcast.Generation;
		if (newBattle || _emergencyRound != Model.Round) ResetEmergencyState(resetReady: newBattle);
	}

	private void ObserveEmergencyReady(bool record)
	{
		SyncEmergencyRound();
		_readyRound = Model.Round;
		if (record) RecordEmergency("ready", _currentRequest);
	}

	private void ObserveEmergencySwitch(ReplaceSpirit change)
	{
		SyncEmergencyRound();
		if (!Model.IsMine(change.Id)) return;
		_submittedReplacement = null;
		if (_followupSlot != 0 && _followupSlot != change.NewIndex)
		{
			_emergencyToken++;
			ClearSwitchFollowup();
		}
		_confirmedSlot = change.NewIndex;
	}

	private void ClearSwitchFollowup()
	{
		_followupRound = null;
		_followupSlot = 0;
	}

	private void MarkSkillSubmitted(uint round)
	{
		_submittedRound = _skillSubmittedRound = round;
		ClearSwitchFollowup();
	}

	private void ObserveNativeSkill(int slot, uint skill)
	{
		if (!InBattle || CurrentBattleByRoutine || RoutineBattleLease || _socketTap.ReplayActive) return;
		SyncEmergencyRound();
		MarkSkillSubmitted(Model.Round);
		NoteSubmission(slot, skill, 0);
		_currentRequest = _sentRequest = new(++_emergencyToken, 0, Broadcast.Generation, Model.Round,
			slot, skill <= ushort.MaxValue ? (ushort)skill : (ushort)0);
		RecordEmergency("native_sent", _sentRequest, "normal_game_request", 1);
	}

	// 下面两个提交入口仅供手动应急操作。预约和 AI 联动只点选游戏操作栏。
	private bool CanSubmitEmergency() => !_disposed && InBattle && CanInject &&
		!CurrentBattleByRoutine && !RoutineBattleLease && !_socketTap.ReplayActive;

	private EmergencyRequest BeginEmergencyRequest(int slot, ushort skill, long uiRequest)
	{
		SyncEmergencyRound();
		_currentRequest = new(++_emergencyToken, uiRequest, Broadcast.Generation, Model.Round, slot, skill);
		RecordEmergency("request", _currentRequest);
		return _currentRequest;
	}

	internal string SubmitEmergencySkill(int slot, ushort skill, BattleSnapshot snapshot, long uiRequest = 0)
	{
		lock (_stateLock)
		{
			var request = BeginEmergencyRequest(slot, skill, uiRequest);
			if (!CanSubmitEmergency()) return EmergencyResult(request, "当前无法应急出招");
			if (!snapshot.InBattle || snapshot.BroadcastGeneration != request.Generation || snapshot.State.Round != request.Round)
				return EmergencyResult(request, "对局或回合已变化，本次未提交，请确认后重新点击");
			if (Model.MyActiveIndex != slot)
				return EmergencyResult(request, "请先点换宠，确认目标上场后再点技能");
			var active = CombatModel.Find(Model.MySpirits, slot);
			if (active is not { Id: not 0, Hp: > 0, Died: false } || skill == 0 || !active.SkillIds.Contains(skill))
				return EmergencyResult(request, "所选宠物或技能当前不可用");
			return SendEmergencySkill(request);
		}
	}

	internal string SubmitEmergencySwitch(int target, long uiRequest = 0)
	{
		lock (_stateLock)
		{
			var request = BeginEmergencyRequest(target, 0, uiRequest);
			if (!CanSubmitEmergency()) return EmergencyResult(request, "当前无法应急换宠");
			uint round = Model.Round;
			if (_submittedRound == round)
				return EmergencyResult(request, "本回合已提交应急操作，请等待游戏确认");
			int actor = Model.MyActiveIndex;
			if (actor is < 1 or > 6 || !Model.State.Bar.CanChangeSpirit)
				return EmergencyResult(request, "当前无法换宠");
			if (LivingReserve(actor, target) == null)
				return EmergencyResult(request, "请选择存活的后排宠物");
			if (!SendManualAction(2, actor, (uint)target))
				return EmergencyResult(request, "换宠请求发送失败，可重试");

			_submittedRound = _followupRound = round;
			_confirmedSlot = 0;
			_followupSlot = target;
			_sentRequest = request;
			RecordEmergency("sent", request, type: 2);
			NoteSubmission(actor, 0, target, DecisionSource.ManualEmergency);
			Log?.Invoke($"emergency swap from={actor} to={target} round={round + 1} playback=client");
			return EmergencyResult(request, $"已发送换上 {target} 号宠物的请求，等待游戏确认");
		}
	}

	private string SendEmergencySkill(EmergencyRequest request)
	{
		if (request.Token != _emergencyToken || request.Generation != Broadcast.Generation || request.Round != Model.Round)
		{
			return EmergencyResult(request, "请求已替代或回合已变化，本次未提交");
		}
		if (!SendManualAction(1, request.Slot, request.Skill))
		{
			return EmergencyResult(request, (_submittedRound == request.Round) ? "换宠请求已发送，补招发送失败，可人工重试" : "技能发送失败，可重试");
		}
		MarkSkillSubmitted(request.Round);
		NoteSubmission(request.Slot, request.Skill, 0, DecisionSource.ManualEmergency);
		dKpywoERfBn.SpiritLure.NoteRequestedUse((byte)request.Slot, request.Skill);
		dKpywoERfBn.Morpheus.NoteRequestedUse((byte)request.Slot, request.Skill);
		_sentRequest = request;
		RecordEmergency("sent", request, type: 1);
		Log?.Invoke($"emergency skill pet={request.Slot} skill=0x{request.Skill:X} round={request.Round + 1} playback=client");
		return EmergencyResult(request, "技能请求已发送，等待游戏结算（不代表服务端已接受）");
	}

	private bool SendManualAction(byte type, int slot, uint value)
	{
		if (!CanSubmitEmergency() || type is not (1 or 2)) return false;
		var body = CombatCodec.EncodeReqFight(type, (byte)slot, value);
		return m1MyUzcGdUP(720899u, body, 1297630810u, "manual_emergency");
	}

	private string EmergencyResult(EmergencyRequest request, string message)
	{
		RecordEmergency("result", request, message);
		return message;
	}

	private void RecordEmergency(string phase, EmergencyRequest request, string? result = null,
		byte? type = null, int? code = null, FightAck? ack = null, int? observedIndex = null)
	{
		try
		{
			UqhywG3sNBd.AhLgSDL2DLM(Model, ExceptionDiagnostics.SFPgxqJyY4E(
				("phase", phase), ("generation", Broadcast.Generation),
				("token", request.Token), ("currentToken", _emergencyToken),
				("uiRequest", request.UiRequest), ("requestGeneration", request.Generation),
				("requestRound", request.Round), ("slot", request.Slot),
				("skill", request.Skill), ("type", type),
				("inBattle", InBattle), ("canInject", CanInject),
				("sceneReady", SceneReady), ("routine", CurrentBattleByRoutine),
				("lease", RoutineBattleLease), ("replay", _socketTap.ReplayActive),
				("readySeen", _readyRound.HasValue), ("readyRound", _readyRound.GetValueOrDefault()),
				("submittedRound", _submittedRound), ("skillSubmittedRound", _skillSubmittedRound),
				("active", Model.MyActiveIndex), ("bar", Model.State.Bar.Raw),
				("confirmed", _confirmedSlot), ("followupRound", _followupRound),
				("followupSlot", _followupSlot), ("result", result),
				("code", code), ("ackType", ack?.ReqType),
				("ackIndex", ack?.SpiritIndex), ("ackSkillSlot", ack?.SkillIndex),
				("ackPp", ack?.PpLeft), ("ackPaired", false),
				("observedIndex", observedIndex), ("localWriteOnly", phase is "sent" or "native_sent")));
		}
		catch
		{
			// 诊断失败不影响操作结果。
		}
	}
}

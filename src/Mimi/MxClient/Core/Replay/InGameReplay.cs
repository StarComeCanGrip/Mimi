using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

namespace MxClient.Core.Replay;

public static class InGameReplay
{
	internal enum ReplayWaitOutcome
	{
		BattleStarted = 0,
		InvitationAccepted = 1,
		InvitationDeclined = 2
	}

	internal sealed class ReplayStartSignal
	{
		private readonly TaskCompletionSource<ReplayWaitOutcome> _decision = new(TaskCreationOptions.RunContinuationsAsynchronously);
		private readonly TaskCompletionSource _battleStarted = new(TaskCreationOptions.RunContinuationsAsynchronously);
		private int _invitationArmed;

		internal Task<ReplayWaitOutcome> Decision => _decision.Task;
		internal Task BattleStarted => _battleStarted.Task;

		internal void ArmInvitation() => Volatile.Write(ref _invitationArmed, 1);

		internal void OnClientFrame(uint command, byte[] body)
		{
			if (command == ReplayPlan.CmdStart)
			{
				_decision.TrySetResult(ReplayWaitOutcome.BattleStarted);
				_battleStarted.TrySetResult();
				return;
			}
			if (Volatile.Read(in _invitationArmed) == 0)
				return;
			switch (InviteAnswer(command, body))
			{
				case 2u:
					_decision.TrySetResult(ReplayWaitOutcome.InvitationDeclined);
					break;
				case 1u:
					_decision.TrySetResult(ReplayWaitOutcome.InvitationAccepted);
					break;
			}
		}

		static ReplayStartSignal() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	public sealed record Group(uint WaitFor, List<ReplayPlan.Step> Frames)
	{
		static Group() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	internal sealed class ReplayCommandTracker
	{
		private readonly int[] _received = new int[2];
		private readonly int[] _observed = new int[2];

		private static int CommandIndex(uint command) => command switch
		{
			720898u => 0,
			720902u => 1,
			_ => -1
		};

		internal void OnClientCommand(uint command)
		{
			int index = CommandIndex(command);
			if (index >= 0)
				Interlocked.Increment(ref _received[index]);
		}

		internal void MarkCurrent(uint command)
		{
			int index = CommandIndex(command);
			_observed[index] = Volatile.Read(in _received[index]);
		}

		internal bool TryObserveNew(uint command)
		{
			int index = CommandIndex(command);
			if (index < 0)
				return false;
			int received = Volatile.Read(in _received[index]);
			if (received == _observed[index])
				return false;
			_observed[index] = received;
			return true;
		}

		static ReplayCommandTracker() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	public const uint NpcUin = 2053767492u;
	public const string NpcName = "奶龙回放NPC";
	public const uint CmdRoleEnter = 196621u;
	public const uint CmdRoleLeave = 196622u;
	public const uint CmdInvite = 721155u;
	public const uint CmdInviteReply = 721156u;
	public const int RoleDataLen = 181;

	public static bool Feedable(uint cmd) => cmd is 720897u or 720898u or 720900u or 720903u or 720904u or 720927u or 720994u;

	public static bool DropOutgoing(uint cmd) => cmd is >= 720897u and <= 720899u or >= 720901u and <= 720902u || IsPkFrame(cmd);

	public static bool IsPkFrame(uint cmd) => cmd is >= 721152u and <= 721407u;

	public static byte[] InviteBody(uint inviter, byte sNum)
	{
		byte[] body = new byte[5];
		BinaryPrimitives.WriteUInt32BigEndian(body, inviter);
		body[4] = sNum;
		return body;
	}

	public static byte[] NpcRoleBody(byte[]? selfRecord, uint uin = NpcUin, string name = NpcName)
	{
		byte[] body = new byte[RoleDataLen];
		bool copiedSelf = selfRecord != null && selfRecord.Length >= RoleDataLen;
		if (copiedSelf)
		{
			Array.Copy(selfRecord, body, RoleDataLen);
		}
		else
		{
			BinaryPrimitives.WriteUInt16BigEndian(body.AsSpan(20), 100);
			BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(22), 34144257u);
			BinaryPrimitives.WriteInt16BigEndian(body.AsSpan(60), 464);
			BinaryPrimitives.WriteInt16BigEndian(body.AsSpan(62), 418);
		}
		BinaryPrimitives.WriteUInt32BigEndian(body, uin);
		body.AsSpan(4, 16).Clear();
		byte[] encodedName = CombatText.Encode(name);
		encodedName.AsSpan(0, Math.Min(encodedName.Length, 15)).CopyTo(body.AsSpan(4));
		BinaryPrimitives.WriteUInt16BigEndian(body.AsSpan(26), 0);
		if (copiedSelf)
		{
			short x = BinaryPrimitives.ReadInt16BigEndian(body.AsSpan(60));
			BinaryPrimitives.WriteInt16BigEndian(body.AsSpan(60), (short)Math.Clamp(x + 90, 40, 920));
		}
		body.AsSpan(66, 19).Clear();
		body.AsSpan(85, 13).Clear();
		body.AsSpan(105, 16).Clear();
		body.AsSpan(121, 60).Clear();
		return body;
	}

	public static byte[] NpcLeaveBody(uint uin = NpcUin)
	{
		byte[] body = new byte[4];
		BinaryPrimitives.WriteUInt32BigEndian(body, uin);
		return body;
	}

	public static byte[]? SelfRecord(byte[] roleList, uint self)
	{
		if (self == 0 || roleList.Length < 10)
			return null;
		int count = BinaryPrimitives.ReadUInt16BigEndian(roleList.AsSpan(8));
		for (int index = 0; index < count; index++)
		{
			int offset = 10 + index * RoleDataLen;
			if (offset + RoleDataLen > roleList.Length)
				break;
			if (BinaryPrimitives.ReadUInt32BigEndian(roleList.AsSpan(offset)) == self)
				return roleList.AsSpan(offset, RoleDataLen).ToArray();
		}
		return null;
	}

	public static uint InviteAnswer(uint cmd, byte[] body) => cmd != CmdInviteReply || body.Length < 4
		? 0u : BinaryPrimitives.ReadUInt32BigEndian(body);

	internal static ReplayPlan.Step CreateInvitationReset() => new(0, CmdInviteReply, new byte[6]);

	public static List<List<ReplayPlan.Step>> Segments(ReplayPlan plan, int startIndex)
	{
		var segments = new List<List<ReplayPlan.Step>>();
		if (startIndex < 0 || startIndex >= plan.Steps.Count)
			return segments;
		segments.Add(new List<ReplayPlan.Step> { plan.Steps[startIndex] });
		var frames = new List<ReplayPlan.Step>();
		for (int index = startIndex + 1; index < plan.Steps.Count; index++)
		{
			var step = plan.Steps[index];
			if (step.Cmd == ReplayPlan.CmdStart)
				break;
			if (!Feedable(step.Cmd))
				continue;
			frames.Add(step);
			if (step.Cmd == ReplayPlan.CmdRound)
			{
				segments.Add(frames);
				frames = new List<ReplayPlan.Step>();
			}
		}
		if (frames.Count > 0)
			segments.Add(frames);
		return segments;
	}

	internal static bool HasCompleteRoundResult(ReplayPlan.Step step)
	{
		if (step.Cmd != ReplayPlan.CmdRound)
			return false;
		try
		{
			var result = CombatCodec.DecodeFightResult(step.Body);
			return result.Trailing == 0 && result.CombatResInfo != null;
		}
		catch (CombatDecodeException)
		{
			return false;
		}
	}

	internal static bool IsSuccessfulFightAck(ReplayPlan.Step step)
	{
		if (step.Cmd != 720899)
			return false;
		try
		{
			var ack = CombatCodec.DecodeFightAck(step.Body);
			return ack != null && ack.Code != null && ack.Code.Code == 0 && ack.Trailing == 0;
		}
		catch (CombatDecodeException)
		{
			return false;
		}
	}

	internal static byte[]? CreateLocalStopResult(byte[] resultBody, uint round)
	{
		CombatResultInfo result;
		try
		{
			result = CombatCodec.DecodeFightResult(resultBody).CombatResInfo;
			if (result == null || result.Finished > 3)
				return null;
		}
		catch (CombatDecodeException)
		{
			return null;
		}
		byte[] body = new byte[63];
		BinaryPrimitives.WriteUInt32BigEndian(body, round);
		body[4] = 3;
		body[6] = 3;
		BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(7), result.Version);
		return body;
	}

	public static List<Group> Script(ReplayPlan plan, int startIndex)
	{
		var groups = new List<Group>();
		if (startIndex < 0 || startIndex >= plan.Steps.Count)
			return groups;
		groups.Add(new Group(ReplayPlan.CmdStart, new List<ReplayPlan.Step> { plan.Steps[startIndex] }));
		uint waitFor = 720898u;
		var frames = new List<ReplayPlan.Step>();
		for (int index = startIndex + 1; index < plan.Steps.Count; index++)
		{
			var step = plan.Steps[index];
			if (step.Cmd == ReplayPlan.CmdStart)
				break;
			if (!Feedable(step.Cmd) && !IsSuccessfulFightAck(step))
				continue;
			frames.Add(step);
			if (step.Cmd == ReplayPlan.CmdRound)
			{
				groups.Add(new Group(waitFor, frames));
				frames = new List<ReplayPlan.Step>();
				waitFor = 720902u;
			}
		}
		if (frames.Count > 0)
			groups.Add(new Group(waitFor, frames));
		return groups;
	}

	public static bool HasFinish(List<ReplayPlan.Step> segment, Func<byte[], bool> finished)
		=> segment.Any(step => ReplayPlan.IsFinish(step, finished));

	public static int FinishSegment(List<List<ReplayPlan.Step>> segments, Func<byte[], bool> finished)
	{
		for (int index = 0; index < segments.Count; index++)
			if (HasFinish(segments[index], finished))
				return index;
		return -1;
	}

	public static byte[] SwapUin(byte[] body, uint from, uint to)
	{
		if (from == 0 || to == 0 || from == to || body.Length < 4)
			return body;
		byte[] swapped = (byte[])body.Clone();
		for (int offset = 0; offset + 4 <= swapped.Length; offset++)
		{
			if (BinaryPrimitives.ReadUInt32BigEndian(swapped.AsSpan(offset)) != from)
				continue;
			BinaryPrimitives.WriteUInt32BigEndian(swapped.AsSpan(offset), to);
			offset += 3;
		}
		return swapped;
	}

	public static uint RecorderUin(ReplayPlan plan, int startIndex) => startIndex < 0 || startIndex >= plan.Steps.Count
		? 0u : plan.Steps[startIndex].Uin;

	static InGameReplay() => MainObfuscationRuntime.y9vKDXS2hFZ();
}

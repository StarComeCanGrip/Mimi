using System;
using System.Buffers.Binary;
using System.Linq;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

namespace MxClient.Core.Replay.Recovered;

internal static class ReplayPerspectiveTransformer
{
	public static ReplayPlan MirrorBattle(ReplayPlan plan, int startIndex)
	{
		var frames = plan.Steps.Take(startIndex + 1).ToList();
		frames[startIndex] = frames[startIndex] with { Body = MirrorStart(frames[startIndex].Body) };
		for (int index = startIndex + 1; index < plan.Steps.Count; index++)
		{
			var step = plan.Steps[index];
			if (step.Cmd == ReplayPlan.CmdStart)
				break;
			if (step.Cmd is 720927u or 720994u)
				continue;
			frames.Add(step.Cmd == ReplayPlan.CmdRound ? step with { Body = MirrorResult(step.Body) } : step);
		}
		return new ReplayPlan(frames);
	}

	private static byte[] MirrorStart(byte[] body)
	{
		var reader = new CombatReader(body);
		if (CombatCodec.ReadReturnCode(reader).Code != 0)
			throw new CombatDecodeException("开战帧无效");
		reader.U8();
		reader.U8();
		int selfOffset = reader.Position;
		var self = CombatCodec.ReadObjCombatInfo(reader);
		int rivalOffset = reader.Position;
		var rival = CombatCodec.ReadObjCombatInfo(reader);
		int statsOffset = reader.Position;
		if (self.Type is not (3 or 9 or 17 or 21) || rival.Type is not (3 or 9 or 17 or 21)
			|| self.Id == 0 || rival.Id == 0 || reader.Remaining < 168)
			throw new CombatDecodeException("该录制缺少可交换的双方资料");
		uint rivalId = rival.Id ^ self.Id;
		if (rivalId == 0)
			throw new CombatDecodeException("对手资料无效");

		byte[] mirrored = (byte[])body.Clone();
		int rivalLength = statsOffset - rivalOffset;
		int mirroredRivalOffset = selfOffset + rivalLength;
		body.AsSpan(rivalOffset, rivalLength).CopyTo(mirrored.AsSpan(selfOffset));
		body.AsSpan(selfOffset, rivalOffset - selfOffset).CopyTo(mirrored.AsSpan(mirroredRivalOffset));
		BinaryPrimitives.WriteUInt32BigEndian(mirrored.AsSpan(selfOffset + 1), rivalId);
		BinaryPrimitives.WriteUInt32BigEndian(mirrored.AsSpan(mirroredRivalOffset + 1), self.Id ^ rivalId);
		int modeOffset = selfOffset + 7 + BinaryPrimitives.ReadUInt16BigEndian(mirrored.AsSpan(selfOffset + 5));
		mirrored[modeOffset] = (byte)((rival.ModeData & 7) | (self.ModeData & 0xF8));
		SwapAdjacentBlocks(mirrored, statsOffset, 24);
		for (int offset = statsOffset + 48; offset < statsOffset + 168; offset += 24)
			SwapAdjacentBlocks(mirrored, offset, 12);
		return mirrored;
	}

	private static byte[] MirrorResult(byte[] body)
	{
		byte[] mirrored = (byte[])body.Clone();
		var result = CombatCodec.F0Ag3z14YSN(body, (kind, offset) =>
		{
			switch (kind)
			{
				case FightBlockKind.Attack:
					SwapAdjacentBlocks(mirrored, offset + 23, 2);
					SwapAdjacentBlocks(mirrored, offset + 27, 1);
					SwapAdjacentBlocks(mirrored, offset + 29, 1);
					SwapAdjacentBlocks(mirrored, offset + 31, 2);
					SwapAdjacentBlocks(mirrored, offset + 35, 2);
					break;
				case FightBlockKind.Result:
					byte finished = body[offset + 1];
					if (body[offset] != 0 || finished == 0)
						mirrored[offset] = byte.MaxValue;
					else
						mirrored[offset + 1] = (byte)(finished == 2 ? 1 : 2);
					break;
			}
		});
		if (result.CombatResInfo == null)
			throw new CombatDecodeException("镜像回放缺少回合结算");
		SwapAdjacentBlocks(mirrored, mirrored.Length - result.Trailing - 32, 16);
		return mirrored;
	}

	private static void SwapAdjacentBlocks(byte[] body, int offset, int width)
	{
		for (int index = offset; index < offset + width; index++)
		{
			ref byte left = ref body[index];
			ref byte right = ref body[index + width];
			byte savedRight = right;
			byte savedLeft = left;
			left = savedRight;
			right = savedLeft;
		}
	}

	static ReplayPerspectiveTransformer() => MainObfuscationRuntime.y9vKDXS2hFZ();
}

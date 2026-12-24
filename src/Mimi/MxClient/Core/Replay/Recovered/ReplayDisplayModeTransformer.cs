using System;
using System.Buffers.Binary;
using System.Linq;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

namespace MxClient.Core.Replay.Recovered;

internal static class ReplayDisplayModeTransformer
{
	internal static byte NormalizeMode(int mode)
	{
		int normalized = mode & 0xF9;
		if ((normalized & 0x18) > 8)
			normalized &= ~0x18;
		if ((normalized & 0x60) > 64)
			normalized &= ~0x60;
		return (byte)normalized;
	}

	internal static ReplayPlan ApplyMode(ReplayPlan plan, int startIndex, int mode)
	{
		byte normalized = NormalizeMode(mode);
		if ((normalized & 1) != 0)
			return plan;
		if (startIndex < 0 || startIndex >= plan.Steps.Count || plan.Steps[startIndex].Cmd != ReplayPlan.CmdStart)
			throw new CombatDecodeException("回放开战位置无效");

		byte[] body = plan.Steps[startIndex].Body;
		if (CombatCodec.DecodeStartResponse(body).Code.Code != 0)
			throw new CombatDecodeException("回放开战帧失败，不能更改显示模式");
		var reader = new CombatReader(body);
		CombatCodec.ReadReturnCode(reader);
		reader.U8();
		reader.U8();
		int selfOffset = reader.Position;
		CombatCodec.ReadObjCombatInfo(reader);
		int modeOffset = selfOffset + 7 + BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(selfOffset + 5));
		byte[] updated = (byte[])body.Clone();
		updated[modeOffset] = (byte)((body[modeOffset] & 7) | (normalized & 0xF8));
		var frames = plan.Steps.ToArray();
		frames[startIndex] = frames[startIndex] with { Body = updated };
		return new ReplayPlan(frames);
	}

	static ReplayDisplayModeTransformer() => MainObfuscationRuntime.y9vKDXS2hFZ();
}

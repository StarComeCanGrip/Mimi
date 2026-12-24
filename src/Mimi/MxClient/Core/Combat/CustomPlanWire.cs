using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public static class CustomPlanWire
{
	[CompilerGenerated]
	private sealed class CallbackScope7_0
	{
		public PlanOp HZxEiZNfB5J;

		public CallbackScope7_0()
		{
		}

		static CallbackScope7_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const ushort SkyCity = 20;

	public const uint SkyDragonBoss = 117000u;

	public static bool IsSkyDragonStart(ReadOnlySpan<byte> body)
	{
		if (TryReadNpcStart(body, out var boss))
		{
			return boss == 117000;
		}
		return false;
	}

	public static bool TryReadNpcStart(ReadOnlySpan<byte> body, out uint boss)
	{
		boss = 0u;
		if (body.Length == 9 && body[0] == 2)
		{
			ref ReadOnlySpan<byte> reference = ref body;
			if (BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(5, reference.Length - 5)) == 0)
			{
				reference = ref body;
				boss = BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(1, reference.Length - 1));
				return boss != 0;
			}
		}
		return false;
	}

	public static PlanOp? ReadBagItem(byte[] body)
	{
		bool flag = body.Length != 12;
		if (!flag)
		{
			byte b = body[4];
			bool flag2;
			if (b < 1 || b > 6)
			{
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			flag = flag2;
		}
		if (flag || body[5] != 1)
		{
			return null;
		}
		uint num2 = BinaryPrimitives.ReadUInt32BigEndian(body);
		uint num3 = BinaryPrimitives.ReadUInt32BigEndian(body.AsSpan(6));
		ushort num4 = BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(10));
		if (num2 == 0 || num2 > int.MaxValue || !PlanOp.IsMedicine(num3) || num4 <= 0)
		{
			return null;
		}
		return new PlanOp(PlanAction.BagItem, body[4], (int)num2, num3, 0u, 0u, num4, 0u, 0, 0);
	}

	public static byte[] EncodeBagItem(PlanOp op)
	{
		byte[] array = CombatCodec.EncodeSpiritUseItem((uint)op.Species, (byte)(op.Slot - 1), op.Value);
		BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(10), op.Count);
		return array;
	}

	public static bool ConfirmsBagItem(PlanOp op, byte[]? body)
	{
		if (body != null)
		{
			bool result;
			try
			{
				CombatReader combatReader = new CombatReader(body);
				result = CombatCodec.ReadReturnCode(combatReader).Code == 0 && combatReader.Remaining >= 5 && combatReader.U32() == op.Species && combatReader.U8() == op.Slot;
			}
			catch (CombatDecodeException)
			{
				result = false;
			}
			return result;
		}
		return false;
	}

	public static bool ConfirmsBagSwap(PlanOp op, IReadOnlyList<TeamPet> team)
	{
		CallbackScope7_0 CS_0024_003C_003E8__locals9 = new CallbackScope7_0();
		CS_0024_003C_003E8__locals9.HZxEiZNfB5J = op;
		if (team.Any(delegate(TeamPet p)
		{
			return p.Slot == CS_0024_003C_003E8__locals9.HZxEiZNfB5J.Value && p.Species == CS_0024_003C_003E8__locals9.HZxEiZNfB5J.Species && (CS_0024_003C_003E8__locals9.HZxEiZNfB5J.CatchTime == 0 || p.CatchTime == CS_0024_003C_003E8__locals9.HZxEiZNfB5J.CatchTime);
		}))
		{
			return team.Any((TeamPet p) => p.Slot == CS_0024_003C_003E8__locals9.HZxEiZNfB5J.Slot && p.Species == CS_0024_003C_003E8__locals9.HZxEiZNfB5J.Extra && (CS_0024_003C_003E8__locals9.HZxEiZNfB5J.OtherCatchTime == 0 || p.CatchTime == CS_0024_003C_003E8__locals9.HZxEiZNfB5J.OtherCatchTime));
		}
		return false;
	}

	public static bool ConfirmsBagItemInstance(PlanOp op, byte[] body)
	{
		if (body.Length == 118 && body[11] == 1 && BinaryPrimitives.ReadUInt32BigEndian(body.AsSpan(43)) == op.Species && op.CatchTime != 0)
		{
			return BinaryPrimitives.ReadUInt32BigEndian(body.AsSpan(54)) == op.CatchTime;
		}
		return false;
	}

	static CustomPlanWire()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

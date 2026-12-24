using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

namespace MxClient.Core.Pet;

public static class EquipWire
{
	[CompilerGenerated]
	private sealed class CallbackScope7_0
	{
		public uint[] zSn0CDhRGfk;

		static CallbackScope7_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint CmdList = 721028u;

	public const uint CmdWear = 721029u;

	public const uint CmdTakeOff = 721030u;

	public const int RecLen = 20;

	public static List<EquipItem>? ParseList(byte[]? body)
	{
		ulong P_ = 0uL;
		ulong P_2 = 0uL;
		if (body != null)
		{
			byte[] array = null;
			int P_3 = 0;
			while (P_3 < body.Length)
			{
				if (!JnXy1h12Vgo(body, ref P_3, out P_))
				{
					return null;
				}
				int num = (int)(P_ >> 3);
				switch ((int)(P_ & 7))
				{
				case 0:
				{
					if (!JnXy1h12Vgo(body, ref P_3, out var _))
					{
						return null;
					}
					break;
				}
				default:
					return null;
				case 2:
					if (!JnXy1h12Vgo(body, ref P_3, out P_2) || P_2 > (ulong)(body.Length - P_3))
					{
						return null;
					}
					if (num == 3 && array == null)
					{
						array = body.AsSpan(P_3, (int)P_2).ToArray();
					}
					P_3 += (int)P_2;
					break;
				}
			}
			if (array == null || array.Length % 20 != 0)
			{
				return null;
			}
			List<EquipItem> list = new List<EquipItem>(array.Length / 20);
			for (int i = 0; i < array.Length; i += 20)
			{
				Span<byte> span = array.AsSpan(i, 20);
				uint serverId = BinaryPrimitives.ReadUInt32BigEndian(span);
				ref Span<byte> reference = ref span;
				uint uid = BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(4, reference.Length - 4));
				byte baseAttr = span[8];
				byte baseValue = span[9];
				byte specialAttr = span[10];
				byte specialValue = span[11];
				reference = ref span;
				uint wearerSpecies = BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(12, reference.Length - 12));
				reference = ref span;
				list.Add(new EquipItem(serverId, uid, baseAttr, baseValue, specialAttr, specialValue, (int)wearerSpecies, BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(16, reference.Length - 16))));
			}
			return list;
		}
		return null;
	}

	public static byte[] WearBody(EquipItem e, int bagIndex, int species, uint catchTime)
	{
		return lQHy1wMeEbK((1, e.ServerId), (2, e.Uid), (3, (ulong)Math.Max(0, bagIndex)), (4, (ulong)species), (5, catchTime));
	}

	public static byte[] TakeOffBody(EquipItem e)
	{
		return lQHy1wMeEbK((1, e.ServerId), (2, e.Uid), (3, (ulong)e.WearerSpecies), (4, e.WearerCatch));
	}

	internal static PlanOp? dlRy1mQa4Hf(uint P_0, byte[] P_1, IReadOnlyList<TeamPet> P_2)
	{
		CallbackScope7_0 CS_0024_003C_003E8__locals10 = new CallbackScope7_0();
		bool flag = P_0 == 721029;
		int num = (flag ? 5 : 4);
		CS_0024_003C_003E8__locals10.zSn0CDhRGfk = new uint[num];
		int P_3 = 0;
		for (int i = 0; i < num; i++)
		{
			if (!JnXy1h12Vgo(P_1, ref P_3, out var P_4) || P_4 != (ulong)(i + 1 << 3) || !JnXy1h12Vgo(P_1, ref P_3, out var P_5) || P_5 > uint.MaxValue)
			{
				return null;
			}
			CS_0024_003C_003E8__locals10.zSn0CDhRGfk[i] = (uint)P_5;
		}
		if (P_3 != P_1.Length || CS_0024_003C_003E8__locals10.zSn0CDhRGfk[0] == 0 || CS_0024_003C_003E8__locals10.zSn0CDhRGfk[1] == 0 || CS_0024_003C_003E8__locals10.zSn0CDhRGfk[^1] == 0)
		{
			return null;
		}
		TeamPet teamPet = P_2.FirstOrDefault((TeamPet p) => p.Species == CS_0024_003C_003E8__locals10.zSn0CDhRGfk[^2] && p.CatchTime == CS_0024_003C_003E8__locals10.zSn0CDhRGfk[^1]);
		if ((object)teamPet != null && (!flag || CS_0024_003C_003E8__locals10.zSn0CDhRGfk[2] == teamPet.Slot - 1))
		{
			return new PlanOp(flag ? PlanAction.Equip : PlanAction.Unequip, teamPet.Slot, teamPet.Species, CS_0024_003C_003E8__locals10.zSn0CDhRGfk[0], CS_0024_003C_003E8__locals10.zSn0CDhRGfk[1], teamPet.CatchTime, 1, 0u, 0, 0);
		}
		return null;
	}

	internal static bool d9ny1tmLIJx(byte[] P_0)
	{
		return P_0.AsSpan().SequenceEqual(new byte[6] { 10, 4, 8, 0, 18, 0 });
	}

	private static byte[] lQHy1wMeEbK(params (int, ulong)[] fields)
	{
		MemoryStream memoryStream = new MemoryStream();
		for (int i = 0; i < fields.Length; i++)
		{
			var (num, p_) = fields[i];
			S0Zy1CIZtWr(memoryStream, (ulong)(num << 3));
			S0Zy1CIZtWr(memoryStream, p_);
		}
		return memoryStream.ToArray();
	}

	private static void S0Zy1CIZtWr(Stream P_0, ulong P_1)
	{
		while (P_1 >= 128)
		{
			P_0.WriteByte((byte)(P_1 | 0x80));
			P_1 >>= 7;
		}
		P_0.WriteByte((byte)P_1);
	}

	private static bool JnXy1h12Vgo(byte[] P_0, ref int P_1, out ulong P_2)
	{
		P_2 = 0uL;
		int num = 0;
		while (true)
		{
			if (num >= 64 || P_1 >= P_0.Length)
			{
				return false;
			}
			byte b = P_0[P_1++];
			P_2 |= (ulong)((long)(b & 0x7F) << num);
			if ((b & 0x80) == 0)
			{
				break;
			}
			num += 7;
		}
		return true;
	}

	static EquipWire()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

namespace MxClient.Core.Pet.Recovered;

internal static class EffortAllocationPlanner
{
	[CompilerGenerated]
	private sealed class CallbackScope6_0
	{
		public TeamPet Iib0C8nxaBs;

		static CallbackScope6_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly uint[] jW7y1nNunQy;

	private static readonly int[] vE0y1atG8Ft;

	public static string? s6Ny14UooON(TeamPet P_0, IReadOnlyList<int> P_1, out EffortPlan? plan)
	{
		CallbackScope6_0 CS_0024_003C_003E8__locals9 = new CallbackScope6_0();
		CS_0024_003C_003E8__locals9.Iib0C8nxaBs = P_0;
		plan = null;
		int slot = CS_0024_003C_003E8__locals9.Iib0C8nxaBs.Slot;
		if (slot >= 1 && slot <= 6 && 0 == 0 && CS_0024_003C_003E8__locals9.Iib0C8nxaBs.CatchTime != 0 && CS_0024_003C_003E8__locals9.Iib0C8nxaBs.Efforts.Count == 6)
		{
			ushort? effortAvailable = CS_0024_003C_003E8__locals9.Iib0C8nxaBs.EffortAvailable;
			if (effortAvailable.HasValue)
			{
				ushort valueOrDefault = effortAvailable.GetValueOrDefault();
				if (P_1.Count != 6 || P_1.Any((int n) => (n < 0 || n > 255) ? true : false) || P_1.Sum() > 510)
				{
					return $"单项最多 {255}，六项合计最多 {510}";
				}
				if (P_1.SequenceEqual(((IEnumerable<byte>)CS_0024_003C_003E8__locals9.Iib0C8nxaBs.Efforts).Select((Func<byte, int>)((byte n) => n))))
				{
					return "目标与当前努力值相同";
				}
				bool flag = P_1.Where((int value, int stat) => value < CS_0024_003C_003E8__locals9.Iib0C8nxaBs.Efforts[stat]).Any();
				int num = CS_0024_003C_003E8__locals9.Iib0C8nxaBs.Efforts.Sum((byte n) => n);
				int num2 = ((flag && num > 50) ? (num - num * 9 / 10) : 0);
				int num3 = valueOrDefault + (flag ? (num - num2) : 0);
				int[] array = new int[6];
				List<EffortFruit> list = new List<EffortFruit>();
				int[] array2 = vE0y1atG8Ft;
				int[] array3 = array2;
				foreach (int num5 in array3)
				{
					int num6 = P_1[num5] - ((!flag) ? CS_0024_003C_003E8__locals9.Iib0C8nxaBs.Efforts[num5] : 0);
					array[num5] = Math.Min(num6, num3);
					num3 -= array[num5];
					int num7 = num6 - array[num5];
					if (num7 > 0)
					{
						list.Add(new EffortFruit(jW7y1nNunQy[num5], num7, num5));
					}
				}
				plan = new EffortPlan(flag, num2, array, list.ToArray());
				return null;
			}
		}
		return "请先核实背包宠物和剩余努力值";
	}

	public static byte[] bGuy1eT8Rqs(TeamPet P_0, uint P_1, int P_2)
	{
		byte[] array = CombatCodec.EncodeSpiritUseItem((uint)P_0.Species, (byte)(P_0.Slot - 1), P_1);
		BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(10), checked((ushort)P_2));
		return array;
	}

	public static byte[] PVby1i9IDkY(TeamPet P_0, IReadOnlyList<int> P_1)
	{
		byte[] array = new byte[7]
		{
			(byte)P_0.Slot,
			0,
			0,
			0,
			0,
			0,
			0
		};
		for (int i = 0; i < 6; i++)
		{
			array[i + 1] = checked((byte)P_1[i]);
		}
		return array;
	}

	public static ReturnCode? CjEy1F9PcR9(byte[]? P_0)
	{
		if (P_0 != null)
		{
			try
			{
				return CombatCodec.ReadReturnCode(new CombatReader(P_0));
			}
			catch (CombatDecodeException)
			{
				return null;
			}
		}
		return null;
	}

	public static (ReturnCode, TeamPet?)? nDdy17DGmHO(byte[]? body, TeamPet P_1)
	{
		if (body == null)
		{
			return null;
		}
		try
		{
			CombatReader combatReader = new CombatReader(body);
			ReturnCode returnCode = CombatCodec.ReadReturnCode(combatReader);
			if (returnCode.Code != 0)
			{
				return (returnCode, null);
			}
			uint num = combatReader.U32();
			combatReader.U8();
			int P_2;
			TeamPet teamPet = TeamSnapshotCodec.RP3HOXwbZZd(body, combatReader.Position, P_1.Slot, out P_2);
			return (num != P_1.Species || (object)teamPet == null || teamPet.Species != P_1.Species || teamPet.CatchTime != P_1.CatchTime) ? (((ReturnCode, TeamPet)?)null) : new(ReturnCode, TeamPet)?((returnCode, teamPet));
		}
		catch (CombatDecodeException)
		{
			return null;
		}
	}

	static EffortAllocationPlanner()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		jW7y1nNunQy = new uint[6] { 17563652u, 17563651u, 17563655u, 17563654u, 17563656u, 17563653u };
		vE0y1atG8Ft = new int[6] { 1, 0, 5, 3, 2, 4 };
	}
}

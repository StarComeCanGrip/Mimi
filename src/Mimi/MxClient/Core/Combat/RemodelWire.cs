using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class RemodelWire
{
	public const uint StartCmd = 720897u;

	public const uint UpgradeCmd = 720927u;

	public static int RewriteBuffer(byte[] data, RemodelConfig cfg)
	{
		if (cfg == null || !cfg.Active || data.Length < 20)
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		while (num + 20 <= data.Length)
		{
			if (BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(num)) != 38183)
			{
				return num2;
			}
			uint num3 = BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(num + 4));
			int num4 = BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(num + 18));
			int num5 = num + 20;
			if (num5 + num4 <= data.Length)
			{
				switch (num3)
				{
				case 720897u:
					num2 += RewriteStart(data, num5, num4, cfg);
					break;
				case 720927u:
					num2 += RewriteUpgrade(data, num5, num4, cfg);
					break;
				}
				num = num5 + num4;
				continue;
			}
			return num2;
		}
		return num2;
	}

	public static bool MentionsStart(ReadOnlySpan<byte> data)
	{
		for (int i = 0; i + 8 <= data.Length; i++)
		{
			if (data[i] == 149 && data[i + 1] == 39)
			{
				int num = i + 4;
				if (BinaryPrimitives.ReadUInt32BigEndian(data.Slice(num, data.Length - num)) == 720897)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static int RewriteStart(byte[] data, int off, int len, RemodelConfig cfg)
	{
		byte[] array = data.AsSpan(off, len).ToArray();
		List<(bool, int)> list = new List<(bool, int)>();
		List<(bool, int)> list2 = new List<(bool, int)>();
		try
		{
			CombatReader combatReader = new CombatReader(array);
			if (combatReader.I32() != 0)
			{
				return 0;
			}
			combatReader.Skip(combatReader.U16());
			combatReader.U8();
			combatReader.U8();
			int[] array2 = new int[2];
			for (int i = 0; i < 2; i++)
			{
				combatReader.U8();
				combatReader.U32();
				combatReader.Skip(combatReader.U16());
				combatReader.U8();
				int num = (array2[i] = combatReader.U16());
				for (int j = 0; j < num; j++)
				{
					list.Add((i == 0, combatReader.Position));
					CombatCodec.ReadSpiritInfo(combatReader, j, withEquip: true);
				}
				combatReader.Skip(10);
			}
			combatReader.Skip(48);
			for (int k = 0; k < 2; k++)
			{
				for (int l = 0; l < 6; l++)
				{
					if (l < array2[k])
					{
						list2.Add((k == 0, combatReader.Position));
					}
					combatReader.U16();
				}
			}
		}
		catch
		{
			return 0;
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		List<(uint, uint)> list3 = new List<(uint, uint)>();
		List<(uint, uint)> list4 = new List<(uint, uint)>();
		for (int m = 0; m < list.Count; m++)
		{
			(bool, int) tuple = list[m];
			bool item = tuple.Item1;
			int item2 = tuple.Item2;
			uint num5 = BinaryPrimitives.ReadUInt32BigEndian(array.AsSpan(item2));
			uint num6 = (cfg.AppliesTo(item) ? cfg.Map(num5) : num5);
			if (num6 != num5)
			{
				BinaryPrimitives.WriteUInt32BigEndian(data.AsSpan(off + item2), num6);
				num2++;
			}
			(item ? list3 : list4).Add((num5, num6));
		}
		foreach (var item7 in list2)
		{
			bool item3 = item7.Item1;
			int item4 = item7.Item2;
			int num7 = (item3 ? num3++ : num4++);
			List<(uint, uint)> list5 = (item3 ? list3 : list4);
			if (num7 >= list5.Count)
			{
				continue;
			}
			(uint, uint) tuple2 = list5[num7];
			uint item5 = tuple2.Item1;
			uint item6 = tuple2.Item2;
			ushort? num8 = cfg.SkinFor(item3, item6);
			if (!num8.HasValue && item5 != item6)
			{
				num8 = 0;
			}
			if (num8.HasValue)
			{
				ushort valueOrDefault = num8.GetValueOrDefault();
				if (BinaryPrimitives.ReadUInt16BigEndian(array.AsSpan(item4)) != valueOrDefault)
				{
					BinaryPrimitives.WriteUInt16BigEndian(data.AsSpan(off + item4), valueOrDefault);
					num2++;
				}
			}
		}
		return num2;
	}

	public static int RewriteUpgrade(byte[] data, int off, int len, RemodelConfig cfg)
	{
		if (len < 9 || !cfg.AppliesTo(mine: true))
		{
			return 0;
		}
		int start = off + 5;
		uint num = BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(start));
		uint num2 = cfg.Map(num);
		if (num2 == num)
		{
			return 0;
		}
		BinaryPrimitives.WriteUInt32BigEndian(data.AsSpan(start), num2);
		return 1;
	}

	static RemodelWire()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

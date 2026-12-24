using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using Mimi.Deobfuscation;

namespace MxClient.Core.Pet;

public static class WarehouseList
{
	public const int HeadLen = 14;

	public const int RecLen = 16;

	public static List<WarehousePet>? Parse(byte[]? body)
	{
		if (body == null || body.Length < 14)
		{
			return null;
		}
		int num2 = BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(6));
		if (num2 > 5000 || 14 + num2 * 16 > body.Length)
		{
			return null;
		}
		List<WarehousePet> list = new List<WarehousePet>(num2);
		int num3 = 0;
		while (true)
		{
			if (num3 >= num2)
			{
				return list;
			}
			Span<byte> span = body.AsSpan(14 + num3 * 16, 16);
			uint num4 = BinaryPrimitives.ReadUInt32BigEndian(span);
			if (num4 == 0 || num4 > 100000)
			{
				break;
			}
			ref Span<byte> reference = ref span;
			uint time = BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(4, reference.Length - 4));
			reference = ref span;
			list.Add(new WarehousePet((int)num4, time, BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(8, reference.Length - 8)), span[12]));
			num3++;
		}
		return null;
	}

	static WarehouseList()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

using System;
using System.Buffers.Binary;
using Mimi.Deobfuscation;

namespace MxClient.Core.Pet;

public static class TeamWire
{
	public const uint CmdStore = 720916u;

	public const uint CmdCarry = 720915u;

	public const uint CmdCarryAck = 722195u;

	public const uint CmdBag = 722458u;

	public const uint CmdCarryDone = 722513u;

	public const uint CmdWarehouse = 720999u;

	public const uint SerialMxfz = 1297630810u;

	public const uint SerialMxpb = 1297633346u;

	public static byte[] StoreBody(int slot1Based)
	{
		return new byte[1] { (byte)Math.Clamp(slot1Based, 1, 6) };
	}

	public static byte[] CarryBody(int species, uint catchTime)
	{
		byte[] array = new byte[9];
		BinaryPrimitives.WriteUInt32BigEndian(array, (uint)species);
		BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(4), catchTime);
		return array;
	}

	public static byte[] BagBody()
	{
		return new byte[4];
	}

	public static int BagCount(byte[]? body)
	{
		if (body == null || body.Length <= 8 || body[8] > 6)
		{
			return -1;
		}
		return body[8];
	}

	static TeamWire()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

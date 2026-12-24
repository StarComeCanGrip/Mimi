using System;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class CombatReader
{
	private readonly byte[] isKgUc7o5xD;

	private int J2QgUruXAAV;

	public int Position => J2QgUruXAAV;

	public int Remaining => isKgUc7o5xD.Length - J2QgUruXAAV;

	public CombatReader(byte[] buffer)
	{
		isKgUc7o5xD = buffer;
	}

	private void FJRgUx56b0R(int P_0)
	{
		if (J2QgUruXAAV + P_0 > isKgUc7o5xD.Length)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 3);
			defaultInterpolatedStringHandler.AppendLiteral("need ");
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(" byte(s) at ");
			defaultInterpolatedStringHandler.AppendFormatted(J2QgUruXAAV);
			defaultInterpolatedStringHandler.AppendLiteral(", remaining ");
			defaultInterpolatedStringHandler.AppendFormatted(Remaining);
			throw new CombatDecodeException(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	public byte U8()
	{
		FJRgUx56b0R(1);
		return isKgUc7o5xD[J2QgUruXAAV++];
	}

	public sbyte I8()
	{
		FJRgUx56b0R(1);
		return (sbyte)isKgUc7o5xD[J2QgUruXAAV++];
	}

	public ushort U16()
	{
		FJRgUx56b0R(2);
		ushort result = BinaryPrimitives.ReadUInt16BigEndian(isKgUc7o5xD.AsSpan(J2QgUruXAAV));
		J2QgUruXAAV += 2;
		return result;
	}

	public short I16()
	{
		FJRgUx56b0R(2);
		short result = BinaryPrimitives.ReadInt16BigEndian(isKgUc7o5xD.AsSpan(J2QgUruXAAV));
		J2QgUruXAAV += 2;
		return result;
	}

	public uint U32()
	{
		FJRgUx56b0R(4);
		uint result = BinaryPrimitives.ReadUInt32BigEndian(isKgUc7o5xD.AsSpan(J2QgUruXAAV));
		J2QgUruXAAV += 4;
		return result;
	}

	public int I32()
	{
		FJRgUx56b0R(4);
		int result = BinaryPrimitives.ReadInt32BigEndian(isKgUc7o5xD.AsSpan(J2QgUruXAAV));
		J2QgUruXAAV += 4;
		return result;
	}

	public byte[] Bytes(int n)
	{
		FJRgUx56b0R(n);
		byte[] result = isKgUc7o5xD.AsSpan(J2QgUruXAAV, n).ToArray();
		J2QgUruXAAV += n;
		return result;
	}

	public string Str()
	{
		ushort n = U16();
		return CombatText.Decode(Bytes(n));
	}

	public void Skip(int n)
	{
		FJRgUx56b0R(n);
		J2QgUruXAAV += n;
	}

	static CombatReader()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

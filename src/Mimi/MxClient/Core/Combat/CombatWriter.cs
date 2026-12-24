using System;
using System.Collections.Generic;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class CombatWriter
{
	private readonly List<byte> JFwgU5qMSr2;

	public int Length => JFwgU5qMSr2.Count;

	public CombatWriter U8(byte v)
	{
		JFwgU5qMSr2.Add(v);
		return this;
	}

	public CombatWriter I8(sbyte v)
	{
		JFwgU5qMSr2.Add((byte)v);
		return this;
	}

	public CombatWriter U16(ushort v)
	{
		JFwgU5qMSr2.Add((byte)(v >> 8));
		JFwgU5qMSr2.Add((byte)v);
		return this;
	}

	public CombatWriter I16(short v)
	{
		return U16((ushort)v);
	}

	public CombatWriter U32(uint v)
	{
		JFwgU5qMSr2.Add((byte)(v >> 24));
		JFwgU5qMSr2.Add((byte)(v >> 16));
		JFwgU5qMSr2.Add((byte)(v >> 8));
		JFwgU5qMSr2.Add((byte)v);
		return this;
	}

	public CombatWriter I32(int v)
	{
		return U32((uint)v);
	}

	public CombatWriter Bytes(ReadOnlySpan<byte> v)
	{
		ReadOnlySpan<byte> readOnlySpan = v;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			byte item = readOnlySpan[i];
			JFwgU5qMSr2.Add(item);
		}
		return this;
	}

	public CombatWriter Str(string s)
	{
		byte[] array = CombatText.Encode(s);
		U16((ushort)array.Length);
		return Bytes(array);
	}

	public byte[] ToArray()
	{
		return JFwgU5qMSr2.ToArray();
	}

	public CombatWriter()
	{
		JFwgU5qMSr2 = new List<byte>(64);
	}

	static CombatWriter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

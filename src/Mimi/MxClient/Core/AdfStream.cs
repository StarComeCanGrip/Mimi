using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;

namespace MxClient.Core;

public sealed class AdfStream
{
	private readonly List<byte> U4XyIl4rk4P;

	public int Resyncs { get; private set; }

	public int BufferedBytes => U4XyIl4rk4P.Count;

	public IReadOnlyList<Adf.Frame> Push(ReadOnlySpan<byte> chunk)
	{
		Adf.Frame frame = default(Adf.Frame);
		ReadOnlySpan<byte> readOnlySpan = chunk;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			byte item = readOnlySpan[i];
			U4XyIl4rk4P.Add(item);
		}
		List<Adf.Frame> list = new List<Adf.Frame>();
		Span<byte> span = CollectionsMarshal.AsSpan(U4XyIl4rk4P);
		int num = 0;
		while (num < span.Length)
		{
			int i = num;
			int num2 = Adf.TryRead(span.Slice(i, span.Length - i), out frame);
			if (num2 != 0)
			{
				if (num2 >= 0)
				{
					list.Add(frame);
					num += num2;
				}
				else
				{
					num++;
					Resyncs++;
				}
				continue;
			}
			break;
		}
		if (num > 0)
		{
			U4XyIl4rk4P.RemoveRange(0, num);
		}
		return list;
	}

	public static List<Adf.Frame> Split(ReadOnlySpan<byte> raw)
	{
		return new List<Adf.Frame>(new AdfStream().Push(raw));
	}

	public AdfStream()
	{
		U4XyIl4rk4P = new List<byte>();
	}

	static AdfStream()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

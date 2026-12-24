using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net.Recovered;

internal sealed class PacketByteBuffer
{
	private byte[] yrmggxm0FZB;

	private int eR7ggc0BmT5;

	private int o9Eggr5kfo0;

	public ReadOnlySpan<byte> Span => yrmggxm0FZB.AsSpan(eR7ggc0BmT5, o9Eggr5kfo0);

	public PacketByteBuffer(int P_0)
	{
		yrmggxm0FZB = new byte[Math.Max(64, P_0)];
	}

	[SpecialName]
	public int oGjggojVLe3()
	{
		return o9Eggr5kfo0;
	}

	public void aWDggPCOw42(ReadOnlySpan<byte> P_0)
	{
		if (P_0.Length == 0)
		{
			return;
		}
		int num = eR7ggc0BmT5 + o9Eggr5kfo0 + P_0.Length;
		if (num > yrmggxm0FZB.Length)
		{
			int num2;
			for (num2 = yrmggxm0FZB.Length; num2 < num; num2 <<= 1)
			{
			}
			byte[] array = new byte[num2];
			Span<byte> span = yrmggxm0FZB.AsSpan(eR7ggc0BmT5, o9Eggr5kfo0);
			span.CopyTo(array);
			yrmggxm0FZB = array;
			eR7ggc0BmT5 = 0;
		}
		P_0.CopyTo(yrmggxm0FZB.AsSpan(eR7ggc0BmT5 + o9Eggr5kfo0, P_0.Length));
		o9Eggr5kfo0 += P_0.Length;
	}

	public byte[] hC4ggGvpN3W()
	{
		return qNfgg6tUHSs(o9Eggr5kfo0);
	}

	public byte[] qNfgg6tUHSs(int P_0)
	{
		byte[] result = yrmggxm0FZB.AsSpan(eR7ggc0BmT5, P_0).ToArray();
		eR7ggc0BmT5 += P_0;
		o9Eggr5kfo0 -= P_0;
		if (o9Eggr5kfo0 == 0)
		{
			eR7ggc0BmT5 = 0;
		}
		return result;
	}

	static PacketByteBuffer()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

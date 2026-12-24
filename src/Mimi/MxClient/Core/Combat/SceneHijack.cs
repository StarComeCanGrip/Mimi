using System;
using System.Collections.Generic;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class SceneHijack
{
	public const uint CmdChangeScene = 196612u;

	private static int PLOHxcOOXwF(ReadOnlySpan<byte> P_0)
	{
		for (int i = 0; i + 1 < P_0.Length; i++)
		{
			if (P_0[i] == 149)
			{
				if (P_0[i + 1] == 39)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public static bool TryRewrite(ReadOnlySpan<byte> input, ushort target, out byte[] output)
	{
		output = input.ToArray();
		if (input.Length < 20)
		{
			return false;
		}
		int num2 = PLOHxcOOXwF(input);
		if (num2 < 0)
		{
			return false;
		}
		int num3 = num2;
		if (!CombatModeWire.TryParseAll(input.Slice(num3, input.Length - num3), out List<Adf.Frame> frames))
		{
			return false;
		}
		bool flag = false;
		List<Adf.Frame> list = new List<Adf.Frame>(frames.Count);
		foreach (Adf.Frame item in frames)
		{
			if (item.Head.CmdId != 196612 || item.Body.Length < 4)
			{
				list.Add(item);
				continue;
			}
			byte[] array = (byte[])item.Body.Clone();
			array[2] = (byte)(target >> 8);
			array[3] = (byte)target;
			Adf.Head head = item.Head;
			head.Length = (ushort)array.Length;
			list.Add(new Adf.Frame(head, array));
			flag = true;
		}
		if (flag)
		{
			int num5 = num2;
			foreach (Adf.Frame item2 in list)
			{
				num5 += 20 + item2.Body.Length;
			}
			byte[] array2 = new byte[num5];
			input.Slice(0, num2).CopyTo(array2);
			int num6 = num2;
			foreach (Adf.Frame item3 in list)
			{
				byte[] array3 = item3.ToBytes();
				array3.CopyTo(array2, num6);
				num6 += array3.Length;
			}
			output = array2;
			return true;
		}
		return false;
	}

	static SceneHijack()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

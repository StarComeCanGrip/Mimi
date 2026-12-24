using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Resources;

internal sealed class ImageRetryBackoff
{
	private readonly Dictionary<string, (long, int)> JTTHbypNI2e;

	[SpecialName]
	internal int nHHgzzvmF8F()
	{
		return JTTHbypNI2e.Count;
	}

	internal bool kHvgzTbSOk8(string P_0, long P_1)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return false;
		}
		if (JTTHbypNI2e.TryGetValue(P_0, out var value))
		{
			if (P_1 >= value.Item1)
			{
				return P_1 - value.Item1 >= ptogzfIhlJR(value.Item2);
			}
			return false;
		}
		return true;
	}

	internal void LIUgzAsfSTe(string P_0, long P_1)
	{
		if (!string.IsNullOrEmpty(P_0))
		{
			(long, int) value;
			int item = ((!JTTHbypNI2e.TryGetValue(P_0, out value)) ? 1 : Math.Min(5, value.Item2 + 1));
			JTTHbypNI2e[P_0] = (P_1, item);
		}
	}

	internal void A2lgz1X2iDc(string P_0)
	{
		JTTHbypNI2e.Remove(P_0);
	}

	private static int ptogzfIhlJR(int P_0)
	{
		return Math.Min(30000, 2000 << Math.Clamp(P_0 - 1, 0, 4));
	}

	public ImageRetryBackoff()
	{
		JTTHbypNI2e = new Dictionary<string, (long, int)>(StringComparer.Ordinal);
	}

	static ImageRetryBackoff()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

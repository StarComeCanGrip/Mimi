using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class YakRageHpReduction
{

	internal static (int, int) NXyHFJC0jT7(int P_0, int P_1)
	{
		P_0 = Math.Max(0, P_0);
		P_1 = Math.Max(P_0, P_1);
		return (P_0 - Math.Min(120, P_0 / 4), P_1 - Math.Min(120, P_1 / 4));
	}

	static YakRageHpReduction()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

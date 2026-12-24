using System.Collections.Generic;
using System.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class PetSlotListFormatter
{

	public static string gKtgCpeKWUS(IEnumerable<int> P_0)
	{
		int[] array = P_0.Distinct().Order().ToArray();
		if (array.Length == 0)
		{
			return "?";
		}
		if (array.Length == 1)
		{
			return array[0].ToString();
		}
		if ((long)array[^1] - (long)array[0] + 1 != array.Length)
		{
			return string.Join("或", array);
		}
		return array[0] + "～" + array[^1];
	}

	public static string TmTgCsfTxWl(int P_0, int P_1)
	{
		if (P_0 <= P_1)
		{
			if (P_0 != P_1)
			{
				return P_0 + "～" + P_1;
			}
			return P_0.ToString();
		}
		return "?";
	}

	public static string tXVgCTWAK91(IEnumerable<int> P_0, int P_1)
	{
		string text = gKtgCpeKWUS(P_0);
		return (text.Contains('或') ? ("(" + text + ")") : text) + "/" + P_1;
	}

	static PetSlotListFormatter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

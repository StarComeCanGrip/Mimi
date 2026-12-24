using Mimi.Deobfuscation;
using MxClient.Core.Combat;

namespace MxClient.Core.Combat.Recovered;

internal static class HealingBlockDisplayPolicy
{

	internal static bool ahTHqxMWrFo(TalentDisplayMark P_0, bool P_1, bool P_2)
	{
		if (!P_0.HealingPreviewHidden)
		{
			if (!(P_0.Key == "healing_block"))
			{
				return P_2;
			}
			return P_1;
		}
		return false;
	}

	static HealingBlockDisplayPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

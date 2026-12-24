using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat.Recovered;

internal static class RoutineEscapeEligibility
{

	internal static bool cllHoR3eZrh(RoutineBattleStamp P_0, RoutineBattleStamp P_1, bool P_2, bool P_3, bool P_4, byte P_5, bool P_6, bool P_7)
	{
		int num2;
		if (P_0.I02HoIGH2Iw() > 0 && P_0.v2cHovw5kp8() > 0)
		{
			if (P_0.sUSHoZtveBX() != 0)
			{
				num2 = ((P_0 == P_1) ? 1 : 0);
				goto IL_0050;
			}
		}
		num2 = 0;
		goto IL_0050;
		IL_0050:
		if (((uint)num2 & (P_2 ? 1u : 0u) & (P_3 ? 1u : 0u)) != 0 && !P_6 && !P_7)
		{
			return RoutineAutoEscape.MayEscape(P_4, P_5);
		}
		return false;
	}

	static RoutineEscapeEligibility()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

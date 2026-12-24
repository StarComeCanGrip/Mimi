using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal sealed class RoutineBattleExecutionGuard
{
	private long xMcHMxwSQZN;

	private long QBwHMcRC0oP;

	private uint MEeHMrpnOaT;

	private RoutineBattleStamp TmPHM5b3qhT;

	[SpecialName]
	public long GEsHMMhQibX()
	{
		return QBwHMcRC0oP;
	}

	public void bJ7HMKGSLD4(uint P_0)
	{
		QBwHMcRC0oP = ((P_0 == 0) ? 0 : (++xMcHMxwSQZN));
		MEeHMrpnOaT = P_0;
		TmPHM5b3qhT = default(RoutineBattleStamp);
	}

	public bool U32HMPS6Ym8(long P_0, RoutineBattleStamp P_1, uint P_2, bool P_3, bool P_4, bool P_5, byte P_6)
	{
		uint mEeHMrpnOaT = MEeHMrpnOaT;
		if (P_0 != 0L && P_0 == QBwHMcRC0oP && mEeHMrpnOaT != 0 && P_2 == mEeHMrpnOaT && P_1.sUSHoZtveBX() == mEeHMrpnOaT)
		{
			QBwHMcRC0oP = 0L;
			MEeHMrpnOaT = 0u;
			bool flag = P_5 || P_3 || P_4;
			if (!flag)
			{
				bool flag2 = ((P_6 == 3 || P_6 == 17 || P_6 == 21) ? true : false);
				flag = !flag2;
			}
			if (flag || P_1.I02HoIGH2Iw() <= 0 || P_1.v2cHovw5kp8() <= 0)
			{
				return false;
			}
			TmPHM5b3qhT = P_1;
			return true;
		}
		return false;
	}

	public bool jomHMG3hVVn(long P_0, uint P_1)
	{
		if (P_0 != 0L && P_0 == QBwHMcRC0oP && P_1 != 0 && P_1 == MEeHMrpnOaT)
		{
			QBwHMcRC0oP = 0L;
			MEeHMrpnOaT = 0u;
			return true;
		}
		return false;
	}

	public bool PpDHM6uZn4T(RoutineBattleStamp P_0, bool P_1, bool P_2)
	{
		if (!P_2 && P_0.sUSHoZtveBX() != 0)
		{
			if (QBwHMcRC0oP == 0L || MEeHMrpnOaT != P_0.sUSHoZtveBX())
			{
				if (P_1 && TmPHM5b3qhT.I02HoIGH2Iw() > 0)
				{
					return TmPHM5b3qhT == P_0;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public void bcAHMoj5m7r()
	{
		QBwHMcRC0oP = 0L;
		MEeHMrpnOaT = 0u;
		TmPHM5b3qhT = default(RoutineBattleStamp);
	}

	static RoutineBattleExecutionGuard()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

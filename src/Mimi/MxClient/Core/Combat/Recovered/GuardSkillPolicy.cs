using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class GuardSkillPolicy
{
	internal static int? Wq7HoPIJbaZ(uint P_0)
	{
		if (P_0 <= 2549)
		{
			if (P_0 <= 1870)
			{
				if (P_0 > 1434)
				{
					if (P_0 <= 1617)
					{
						if (P_0 == 1576)
						{
							goto IL_0451;
						}
						if (P_0 == 1617)
						{
							goto IL_0467;
						}
					}
					else
					{
						if (P_0 == 1620)
						{
							goto IL_0467;
						}
						if (P_0 == 1833)
						{
							goto IL_045c;
						}
						if (P_0 == 1870)
						{
							goto IL_0472;
						}
					}
				}
				else if (P_0 <= 1163)
				{
					if (P_0 == 1085)
					{
						goto IL_0446;
					}
					if (P_0 == 1163)
					{
						return 99;
					}
				}
				else if (P_0 == 1391 || P_0 == 1434)
				{
					goto IL_0467;
				}
			}
			else if (P_0 > 2385)
			{
				if (P_0 > 2403)
				{
					if (P_0 == 2414)
					{
						goto IL_0446;
					}
					if (P_0 == 2482)
					{
						goto IL_0472;
					}
					if (P_0 == 2549)
					{
						goto IL_047d;
					}
				}
				else if (P_0 == 2397 || P_0 == 2403)
				{
					goto IL_0467;
				}
			}
			else if (P_0 > 2228)
			{
				if (P_0 == 2307 || P_0 == 2315 || P_0 == 2385)
				{
					goto IL_0467;
				}
			}
			else
			{
				if (P_0 == 1983)
				{
					goto IL_047d;
				}
				if (P_0 - 2227 <= 1)
				{
					goto IL_0451;
				}
			}
		}
		else if (P_0 <= 3038)
		{
			if (P_0 > 2679)
			{
				if (P_0 > 2864)
				{
					if (P_0 == 2881)
					{
						goto IL_0467;
					}
					if (P_0 == 2966)
					{
						goto IL_0451;
					}
					if (P_0 == 3038)
					{
						goto IL_0446;
					}
				}
				else
				{
					if (P_0 == 2861)
					{
						goto IL_0446;
					}
					if (P_0 == 2864)
					{
						return 5;
					}
				}
			}
			else if (P_0 > 2629)
			{
				if (P_0 == 2632)
				{
					goto IL_0472;
				}
				if (P_0 == 2653 || P_0 == 2679)
				{
					goto IL_0467;
				}
			}
			else
			{
				if (P_0 == 2611)
				{
					goto IL_0467;
				}
				if (P_0 == 2629)
				{
					goto IL_0446;
				}
			}
		}
		else if (P_0 > 3212)
		{
			if (P_0 <= 3623)
			{
				if (P_0 == 3216)
				{
					goto IL_0451;
				}
				if (P_0 == 3623)
				{
					goto IL_0467;
				}
			}
			else
			{
				if (P_0 == 3661)
				{
					goto IL_0451;
				}
				if (P_0 == 3989 || P_0 == 3993)
				{
					goto IL_0467;
				}
			}
		}
		else if (P_0 > 3045)
		{
			if (P_0 == 3074)
			{
				goto IL_0451;
			}
			if (P_0 == 3188)
			{
				goto IL_045c;
			}
			if (P_0 == 3212)
			{
				goto IL_0467;
			}
		}
		else
		{
			if (P_0 == 3044)
			{
				goto IL_0451;
			}
			if (P_0 == 3045)
			{
				goto IL_0467;
			}
		}
		return null;
		IL_0446:
		return 3;
		IL_047d:
		return 1;
		IL_0472:
		return 2;
		IL_0467:
		return 5;
		IL_0451:
		return 6;
		IL_045c:
		return 4;
	}

	internal static string nVoHoGHQWQo(uint P_0)
	{
		string result;
		switch (P_0)
		{
		case 900u:
			result = "PureShield";
			break;
		case 1163u:
			result = "AllExceptCurse";
			break;
		case 2414u:
			result = "NonControl";
			break;
		case 3216u:
			result = "ControlAndCurse";
			break;
		case 2629u:
			result = "AllExceptPoisonParasite";
			break;
		case 2864u:
		case 3821u:
			result = "ControlOnly";
			break;
		default:
			result = "AllAbnormal";
			break;
		}
		return result;
	}

	internal static bool mA1Ho6SMeU3(uint P_0)
	{
		if (P_0 <= 2632)
		{
			if (P_0 <= 1983)
			{
				if (P_0 == 1085 || P_0 == 1983)
				{
					goto IL_00dc;
				}
			}
			else if (P_0 == 2549 || P_0 == 2632)
			{
				goto IL_00dc;
			}
		}
		else if (P_0 <= 2797)
		{
			if (P_0 == 2683 || P_0 == 2797)
			{
				goto IL_00dc;
			}
		}
		else if (P_0 == 2861 || P_0 == 3045 || P_0 == 3214)
		{
			goto IL_00dc;
		}
		return false;
		IL_00dc:
		return true;
	}

	internal static int wrXHooM6msM(uint P_0)
	{
		int result = 0;
		while (true)
		{
			if (P_0 <= 2521)
			{
				goto IL_0291;
			}
			goto IL_0024;
			IL_0024:
			if (P_0 > 2797)
			{
				if (P_0 > 3188)
				{
					goto IL_00ce;
				}
				goto IL_0221;
			}
			if (P_0 > 2683)
			{
				if (P_0 != 2733)
				{
					goto IL_027d;
				}
				goto IL_0218;
			}
			goto IL_024f;
			IL_007d:
			if (P_0 != 1870)
			{
				goto IL_02f2;
			}
			goto IL_0218;
			IL_00ce:
			if (P_0 == 3271)
			{
				goto IL_0218;
			}
			goto IL_00e5;
			IL_00e5:
			int num;
			if (P_0 == 3403)
			{
				num = 28;
				goto IL_011c;
			}
			goto IL_02f2;
			IL_0221:
			if (P_0 == 3038)
			{
				goto IL_0218;
			}
			goto IL_0235;
			IL_011c:
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 21:
					break;
				case 10:
					goto IL_0024;
				case 13:
					goto IL_007d;
				case 15:
					goto IL_009a;
				case 19:
					goto IL_00b4;
				case 5:
					goto IL_00ce;
				case 1:
					goto IL_00e5;
				case 16:
					goto IL_00ff;
				case 3:
				case 12:
					return result;
				case 1009:
					continue;
				case 28:
					goto IL_0218;
				case 0:
					goto IL_0221;
				case 18:
					goto IL_0235;
				case 2:
					goto IL_024f;
				case 8:
					goto IL_0274;
				case 7:
					goto IL_027d;
				case 20:
					goto IL_0291;
				case 6:
					goto IL_02d0;
				default:
					goto IL_02f2;
				case 9:
					goto end_IL_000c;
				}
				break;
			}
			continue;
			IL_0235:
			if (P_0 == 3188)
			{
				break;
			}
			goto IL_02f2;
			IL_0291:
			if (P_0 > 1870)
			{
				goto IL_00b4;
			}
			if (P_0 == 1085)
			{
				goto IL_0218;
			}
			if (P_0 == 1833)
			{
				break;
			}
			goto IL_007d;
			IL_027d:
			if (P_0 == 2797)
			{
				break;
			}
			goto IL_02f2;
			IL_024f:
			if (P_0 != 2632 && P_0 != 2683)
			{
				goto IL_02f2;
			}
			goto IL_0218;
			IL_00b4:
			if (P_0 <= 2414)
			{
				goto IL_009a;
			}
			goto IL_02d0;
			IL_02d0:
			if (P_0 != 2482 && P_0 != 2521)
			{
				goto IL_02f2;
			}
			goto IL_0274;
			IL_0218:
			return 3;
			IL_0274:
			return 5;
			IL_009a:
			if (P_0 != 1983)
			{
				goto IL_00ff;
			}
			goto IL_0218;
			IL_00ff:
			if (P_0 != 2414)
			{
				num = 11;
				goto IL_011c;
			}
			goto IL_0218;
			IL_02f2:
			return 0;
			end_IL_000c:
			break;
		}
		return 4;
	}

	static GuardSkillPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

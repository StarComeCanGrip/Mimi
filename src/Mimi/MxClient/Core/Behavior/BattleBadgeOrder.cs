using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class BattleBadgeOrder
{

	public static int Priority(string? key, bool actualStatus = false)
	{
		int num = 53;
		bool flag = default(bool);
		int num2 = default(int);
		int length = default(int);
		char c = default(char);
		while (!actualStatus)
		{
			while (true)
			{
				IL_0386:
				if (key == null)
				{
					goto IL_0226;
				}
				goto IL_0352;
				IL_0226:
				flag = false;
				goto IL_01ab;
				IL_01ab:
				if (flag)
				{
					goto IL_038e;
				}
				if (!(key == "status_immune"))
				{
					goto IL_0135;
				}
				goto IL_0178;
				IL_0347:
				num2 = 407;
				goto IL_03ea;
				IL_0178:
				flag = true;
				goto IL_0210;
				IL_0210:
				if (flag)
				{
					goto IL_029f;
				}
				if (key != null)
				{
					goto IL_0154;
				}
				goto IL_021b;
				IL_0115:
				if (key == "healing_down")
				{
					goto IL_017f;
				}
				goto IL_0226;
				IL_0154:
				length = key.Length;
				if (length != 8)
				{
					num = 63;
					goto IL_0127;
				}
				goto IL_016b;
				IL_017f:
				flag = true;
				goto IL_01ab;
				IL_016b:
				c = key[7];
				goto IL_02c7;
				IL_02c7:
				switch (c)
				{
				case 'e':
					break;
				default:
					goto IL_0203;
				case 'b':
				case 'c':
					goto IL_021b;
				case 'a':
					goto IL_0332;
				case 'f':
					goto IL_035b;
				case 'd':
					goto IL_03d8;
				}
				goto IL_01c5;
				IL_035b:
				if (key == "stat_def")
				{
					num2 = 401;
					goto IL_03ea;
				}
				goto IL_021b;
				IL_021b:
				num2 = 300;
				goto IL_03ea;
				IL_0332:
				if (key == "stat_spa")
				{
					goto IL_01d4;
				}
				int num3;
				if (!(key == "stat_eva"))
				{
					num3 = 17;
					goto IL_000a;
				}
				num2 = 406;
				goto IL_03ea;
				IL_01d4:
				num2 = 402;
				goto IL_03ea;
				IL_0203:
				if (c != 'k')
				{
					if (c != 't')
					{
						goto IL_021b;
					}
					goto IL_028a;
				}
				goto IL_03c3;
				IL_000a:
				num = num3;
				while (true)
				{
					switch (num)
					{
					case 1044:
						break;
					case 53:
						goto end_IL_000b;
					case 43:
						goto IL_0115;
					case 63:
						goto IL_0127;
					case 55:
						goto IL_0135;
					case 15:
						goto IL_0154;
					case 39:
						goto IL_016b;
					case 0:
						goto IL_0178;
					case 14:
					case 47:
					case 54:
						goto IL_017f;
					case 33:
						goto IL_0183;
					case 38:
						goto IL_018e;
					default:
						goto IL_01ab;
					case 36:
						goto IL_01c5;
					case 4:
						goto IL_01d4;
					case 27:
						goto IL_01ee;
					case 35:
						goto IL_0203;
					case 1:
					case 51:
						goto IL_0210;
					case 12:
					case 17:
					case 30:
					case 32:
					case 40:
					case 44:
					case 46:
						goto IL_021b;
					case 5:
					case 16:
					case 20:
					case 23:
					case 25:
					case 34:
					case 48:
					case 56:
						goto IL_0226;
					case 22:
						goto IL_022a;
					case 28:
						goto IL_0278;
					case 7:
						goto IL_028a;
					case 24:
						goto IL_029f;
					case 8:
						goto IL_02c7;
					case 37:
						goto IL_0332;
					case 29:
						goto IL_0347;
					case 19:
						goto IL_0352;
					case 52:
						goto IL_0386;
					case 45:
						goto IL_038e;
					case 31:
						goto IL_03a6;
					case 42:
						goto IL_03bb;
					case 26:
						goto IL_03c3;
					case 21:
						goto IL_03d8;
					case 2:
					case 3:
					case 6:
					case 11:
					case 13:
					case 41:
					case 50:
						goto IL_03ea;
					case 18:
						goto IL_03ec;
					case 10:
						goto IL_0416;
					}
					continue;
					end_IL_000b:
					break;
				}
				break;
				IL_028a:
				if (!(key == "stat_hit"))
				{
					goto IL_021b;
				}
				goto IL_03bb;
				IL_03d8:
				if (!(key == "stat_spd"))
				{
					goto IL_021b;
				}
				num2 = 403;
				goto IL_03ea;
				IL_03bb:
				num2 = 405;
				goto IL_03ea;
				IL_038e:
				return 100;
				IL_0352:
				num2 = key.Length;
				switch (num2)
				{
				case 14:
					break;
				case 15:
					goto IL_01b6;
				case 17:
					goto IL_01df;
				default:
					goto IL_0226;
				case 4:
					goto IL_022a;
				case 8:
					goto IL_02ed;
				case 13:
					goto IL_0304;
				case 12:
					goto IL_0416;
				}
				goto IL_018e;
				IL_0416:
				c = key[8];
				if (c == 'd')
				{
					goto IL_0115;
				}
				if (c != 's')
				{
					goto IL_0226;
				}
				goto IL_03a6;
				IL_01c5:
				if (key == "stat_spe")
				{
					goto IL_0183;
				}
				goto IL_021b;
				IL_03a6:
				if (key == "healing_stop")
				{
					goto IL_017f;
				}
				goto IL_0226;
				IL_0304:
				if (key == "healing_block")
				{
					num3 = 14;
					goto IL_000a;
				}
				goto IL_0226;
				IL_03c3:
				if (key == "stat_atk")
				{
					num2 = 400;
					num = 6;
					goto IL_03ea;
				}
				goto IL_021b;
				IL_02ed:
				if (!(key == "suoqiang"))
				{
					num3 = 16;
					goto IL_000a;
				}
				goto IL_017f;
				IL_03ea:
				return num2;
				IL_01df:
				if (key == "healing_rate_down")
				{
					goto IL_017f;
				}
				goto IL_0226;
				IL_01b6:
				if (key == "status_extra_pp")
				{
					goto IL_017f;
				}
				goto IL_0226;
				IL_029f:
				return 200;
				IL_022a:
				if (key == "seal")
				{
					goto IL_017f;
				}
				goto IL_0226;
				IL_018e:
				if (key == "healing_invert")
				{
					goto IL_017f;
				}
				goto IL_0226;
				IL_0135:
				if (key == "status_immune_debuff")
				{
					goto IL_0178;
				}
				goto IL_01ee;
				IL_01ee:
				if (key == "status_immune_expel")
				{
					goto IL_0178;
				}
				goto IL_03ec;
				IL_03ec:
				if (!(key == "status_shield"))
				{
					flag = false;
					goto IL_0210;
				}
				goto IL_0178;
				IL_0183:
				num2 = 404;
				goto IL_03ea;
				IL_0127:
				if (length != 9)
				{
					goto IL_021b;
				}
				goto IL_0278;
				IL_0278:
				if (!(key == "stat_crit"))
				{
					goto IL_021b;
				}
				goto IL_0347;
			}
		}
		return 0;
	}

	static BattleBadgeOrder()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

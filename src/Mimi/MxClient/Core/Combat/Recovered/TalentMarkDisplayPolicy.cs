using System;
using System.Collections.Generic;
using System.Linq;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat.Recovered;

internal static class TalentMarkDisplayPolicy
{

	internal static bool ShouldShowBuff(bool P_0, byte P_1, bool P_2, bool P_3)
	{
		if (!BuffNames.IsControl(P_1))
		{
			return !P_0 && P_3;
		}
		return P_2;
	}

	internal static bool FWqHvqu26aL(string? P_0)
	{
		bool flag = BloodlineResourceDefinition.kOXHuLBd9Cf(P_0);
		if (!flag)
		{
			int num = 117;
			bool flag2 = default(bool);
			while (true)
			{
				IL_0686:
				if (P_0 != null)
				{
					char c;
					int num2;
					switch (P_0.Length)
					{
					case 8:
						c = P_0[0];
						num = 84;
						goto IL_043d;
					case 14:
						goto IL_044b;
					case 5:
						goto IL_0456;
					case 17:
						if (!(P_0 == "blood_inheritance"))
						{
							break;
						}
						goto IL_09b5;
					case 10:
						goto IL_05b8;
					case 16:
						c = P_0[0];
						goto IL_098c;
					case 6:
						goto IL_0613;
					case 12:
						goto IL_0815;
					case 7:
						goto IL_08e4;
					case 9:
						goto IL_0909;
					case 11:
						goto IL_0917;
					case 13:
						goto IL_097b;
					case 15:
						goto IL_0ac5;
					case 4:
						{
							c = P_0[0];
							goto IL_0464;
						}
						IL_043d:
						if ((uint)c > 108u)
						{
							goto IL_072a;
						}
						if (c == 'e')
						{
							goto IL_08f2;
						}
						num = 73;
						goto IL_09ca;
						IL_02fc:
						if (c != 's')
						{
							goto IL_0a32;
						}
						if (!(P_0 == "shadow_rewind"))
						{
							break;
						}
						goto IL_09b5;
						IL_0969:
						if (!(P_0 == "salem"))
						{
							break;
						}
						goto IL_09b5;
						IL_08f2:
						if (!(P_0 == "equation"))
						{
							break;
						}
						num2 = 33;
						goto IL_0005;
						IL_0a32:
						if (c != 't')
						{
							break;
						}
						goto IL_0ae1;
						IL_0005:
						num = num2;
						while (true)
						{
							switch (num)
							{
							case 1133:
								break;
							case 136:
								goto end_IL_0006;
							case 114:
								goto IL_0295;
							case 55:
								goto IL_02aa;
							case 25:
								goto IL_02bf;
							case 59:
								goto IL_02fc;
							case 6:
								goto IL_030a;
							case 88:
								goto IL_031f;
							case 78:
								goto IL_0349;
							case 43:
								goto IL_039a;
							case 15:
								goto IL_03bd;
							case 135:
								goto IL_0403;
							case 61:
								goto IL_041a;
							case 83:
								goto IL_0428;
							case 84:
								goto IL_043d;
							case 102:
								goto IL_044b;
							case 144:
								goto IL_0456;
							case 93:
								goto IL_0464;
							case 107:
								goto IL_0472;
							case 126:
								goto IL_0480;
							case 2:
								goto IL_048e;
							case 115:
								goto IL_0512;
							case 92:
								goto IL_0525;
							case 42:
								goto IL_053a;
							case 127:
								goto IL_054f;
							case 21:
								goto IL_0564;
							case 50:
								goto IL_0579;
							case 18:
								goto IL_0587;
							case 103:
								goto IL_05aa;
							case 54:
								goto IL_05b8;
							case 109:
								goto IL_05c6;
							case 29:
								goto IL_05fd;
							case 72:
								goto IL_0613;
							case 13:
								goto IL_0623;
							case 56:
								goto IL_064e;
							default:
								goto end_IL_04c2;
							case 48:
								goto IL_0672;
							case 117:
								goto IL_0686;
							case 121:
								goto IL_068e;
							case 112:
								goto IL_06a0;
							case 67:
								goto end_IL_0686;
							case 100:
								goto IL_06cd;
							case 75:
								goto IL_06df;
							case 7:
								goto IL_06ed;
							case 94:
								goto IL_072a;
							case 69:
								goto IL_0738;
							case 65:
								goto IL_074d;
							case 123:
								goto IL_0785;
							case 106:
								goto IL_07af;
							case 63:
								goto IL_07bd;
							case 45:
								goto IL_07e0;
							case 34:
								goto IL_080a;
							case 4:
								goto IL_0815;
							case 66:
								goto IL_086d;
							case 35:
								goto IL_0882;
							case 105:
								goto IL_0890;
							case 37:
								goto IL_089e;
							case 38:
								goto IL_08ac;
							case 141:
								goto IL_08c1;
							case 39:
								goto IL_08e4;
							case 9:
								goto IL_08f2;
							case 81:
								goto IL_0909;
							case 70:
								goto IL_0917;
							case 131:
								goto IL_0925;
							case 47:
								goto IL_0945;
							case 20:
								goto IL_0969;
							case 76:
								goto IL_097b;
							case 58:
								goto IL_098c;
							case 134:
								goto IL_099a;
							case 0:
							case 24:
							case 33:
							case 49:
							case 57:
							case 68:
							case 80:
							case 85:
							case 95:
							case 96:
							case 101:
							case 120:
							case 138:
								goto IL_09b5;
							case 73:
								goto IL_09ca;
							case 132:
								goto IL_09ea;
							case 74:
								goto IL_09fc;
							case 30:
								goto IL_0a0e;
							case 125:
								goto IL_0a32;
							case 10:
								goto IL_0a40;
							case 23:
								goto IL_0a78;
							case 122:
								goto IL_0aa2;
							case 60:
								goto IL_0ab0;
							case 116:
								goto IL_0ac5;
							case 104:
								goto IL_0ae1;
							}
							continue;
							end_IL_0006:
							break;
						}
						goto IL_0280;
						IL_044b:
						c = P_0[0];
						goto IL_0472;
						IL_0ac5:
						c = P_0[1];
						goto IL_0890;
						IL_09ca:
						if (c != 'l')
						{
							break;
						}
						goto IL_031f;
						IL_098c:
						if (c == 'd')
						{
							if (!(P_0 == "data_computation"))
							{
								break;
							}
							goto IL_09b5;
						}
						goto IL_07e0;
						IL_0472:
						if (c != 'e')
						{
							goto IL_0587;
						}
						goto IL_09fc;
						IL_097b:
						c = P_0[0];
						num = 75;
						goto IL_06df;
						IL_0917:
						c = P_0[1];
						if ((uint)c > 105u)
						{
							goto IL_039a;
						}
						goto IL_048e;
						IL_0909:
						c = P_0[0];
						if ((uint)c <= 106u)
						{
							goto IL_064e;
						}
						if (c == 'm')
						{
							if (!(P_0 == "moon_flux"))
							{
								break;
							}
							goto IL_09b5;
						}
						goto IL_0aa2;
						IL_0587:
						switch (c)
						{
						case 'i':
							break;
						case 'l':
							goto IL_030a;
						case 'm':
							goto IL_0334;
						default:
							goto end_IL_04c2;
						}
						goto IL_0280;
						IL_0aa2:
						if (c != 'z' || !(P_0 == "zhuandiao"))
						{
							break;
						}
						goto IL_09b5;
						IL_09fc:
						if (!(P_0 == "entry_immunity"))
						{
							break;
						}
						goto IL_09b5;
						IL_0334:
						if (!(P_0 == "mirror_phoenix"))
						{
							break;
						}
						goto IL_09b5;
						IL_08e4:
						c = P_0[1];
						goto IL_06a0;
						IL_0890:
						if ((uint)c > 101u)
						{
							if (c != 'o')
							{
								goto IL_0a40;
							}
							if (!(P_0 == "morpheus_energy"))
							{
								break;
							}
							goto IL_09b5;
						}
						goto IL_03bd;
						IL_0428:
						if (!(P_0 == "lingya"))
						{
							break;
						}
						goto IL_09b5;
						IL_0a40:
						if (c == 'r')
						{
							goto IL_0785;
						}
						if (c != 'u')
						{
							break;
						}
						goto IL_0925;
						IL_0ae1:
						if (!(P_0 == "thunder_angel"))
						{
							break;
						}
						goto IL_09b5;
						IL_0925:
						if (!(P_0 == "guard_permanent"))
						{
							break;
						}
						goto IL_09b5;
						IL_041a:
						if (c == 'v')
						{
							if (!(P_0 == "veil_fog"))
							{
								break;
							}
							goto IL_09b5;
						}
						if (c != 'y')
						{
							break;
						}
						goto IL_0a78;
						IL_0815:
						c = P_0[0];
						goto IL_07bd;
						IL_07e0:
						if (c != 'f' || !(P_0 == "fairytale_petals"))
						{
							break;
						}
						goto IL_09b5;
						IL_0a78:
						if (!(P_0 == "yak_rage"))
						{
							break;
						}
						goto IL_09b5;
						IL_07bd:
						if (c != 'd')
						{
							goto IL_0349;
						}
						goto IL_06ed;
						IL_0785:
						if (!(P_0 == "crane_resonance"))
						{
							break;
						}
						goto IL_09b5;
						IL_072a:
						if (c != 's')
						{
							goto IL_041a;
						}
						goto IL_0ab0;
						IL_0ab0:
						if (!(P_0 == "sea_fury"))
						{
							break;
						}
						goto IL_09b5;
						IL_06ed:
						if (!(P_0 == "demon_energy"))
						{
							break;
						}
						goto IL_09b5;
						IL_06df:
						if ((uint)c > 103u)
						{
							goto IL_02fc;
						}
						goto IL_05fd;
						IL_06a0:
						if (c != 'a')
						{
							num = 141;
							goto IL_08c1;
						}
						if (!(P_0 == "caihong") && !(P_0 == "satiety"))
						{
							break;
						}
						goto IL_09b5;
						IL_09b5:
						flag2 = true;
						goto end_IL_0686;
						IL_08c1:
						switch (c)
						{
						case 'f':
						case 'g':
							goto end_IL_04c2;
						case 'h':
							goto IL_086d;
						case 'i':
							goto IL_09ea;
						case 'e':
							goto IL_0a20;
						}
						goto IL_0579;
						IL_0a20:
						if (!(P_0 == "feitian"))
						{
							break;
						}
						goto IL_09b5;
						IL_09ea:
						if (!(P_0 == "yinyang"))
						{
							break;
						}
						goto IL_09b5;
						IL_086d:
						if (!(P_0 == "shiyuan"))
						{
							break;
						}
						goto IL_09b5;
						IL_0403:
						if (!(P_0 == "zhanye"))
						{
							num2 = 79;
							goto IL_0005;
						}
						goto IL_09b5;
						IL_02bf:
						if (!(P_0 == "baiduo"))
						{
							break;
						}
						goto IL_09b5;
						IL_064e:
						if (c != 'c')
						{
							goto IL_089e;
						}
						goto IL_08ac;
						IL_089e:
						if (c != 'j')
						{
							break;
						}
						goto IL_053a;
						IL_08ac:
						if (!(P_0 == "chongneng"))
						{
							break;
						}
						goto IL_09b5;
						IL_0613:
						c = P_0[0];
						if ((uint)c <= 103u)
						{
							if (c == 'b')
							{
								goto IL_02bf;
							}
							if (c != 'g')
							{
								break;
							}
							goto IL_0a0e;
						}
						if (c == 'l')
						{
							goto IL_0428;
						}
						goto IL_099a;
						IL_03bd:
						if (c != 'a')
						{
							goto IL_0480;
						}
						goto IL_0525;
						IL_06cd:
						if (!(P_0 == "red_jade_energy"))
						{
							break;
						}
						goto IL_09b5;
						IL_0a0e:
						if (!(P_0 == "gangqi"))
						{
							break;
						}
						goto IL_09b5;
						IL_0480:
						if (c != 'e')
						{
							break;
						}
						goto IL_06cd;
						IL_099a:
						switch (c)
						{
						case 'y':
							break;
						case 'z':
							goto IL_0403;
						default:
							goto end_IL_04c2;
						case 'x':
							goto IL_0a4e;
						}
						goto IL_02aa;
						IL_0a4e:
						if (!(P_0 == "xuanlv"))
						{
							break;
						}
						goto IL_09b5;
						IL_05fd:
						if (c != 'd')
						{
							if (c != 'g')
							{
								break;
							}
							goto IL_0564;
						}
						goto IL_0738;
						IL_0525:
						if (!(P_0 == "garuru_missiles"))
						{
							break;
						}
						goto IL_09b5;
						IL_0738:
						if (!(P_0 == "diana_eclipse"))
						{
							break;
						}
						goto IL_09b5;
						IL_05b8:
						c = P_0[0];
						if (c != 'a')
						{
							goto IL_0623;
						}
						if (!(P_0 == "a101_guard"))
						{
							break;
						}
						goto IL_09b5;
						IL_0623:
						switch (c)
						{
						case 's':
							break;
						case 't':
							goto IL_065c;
						default:
							goto end_IL_04c2;
						case 'v':
							goto IL_074d;
						case 'r':
							goto IL_0858;
						}
						goto IL_054f;
						IL_0858:
						if (!(P_0 == "refraction"))
						{
							break;
						}
						goto IL_09b5;
						IL_074d:
						if (!(P_0 == "veil_blade"))
						{
							break;
						}
						goto IL_09b5;
						IL_065c:
						if (!(P_0 == "time_wheel"))
						{
							break;
						}
						goto IL_09b5;
						IL_039a:
						if (c != 'r')
						{
							if (c != 'w' || !(P_0 == "twin_sonata"))
							{
								break;
							}
						}
						else if (!(P_0 == "dragon_soul"))
						{
							break;
						}
						goto IL_09b5;
						IL_0579:
						if (c != 'o' || !(P_0 == "youling"))
						{
							break;
						}
						goto IL_09b5;
						IL_02aa:
						if (!(P_0 == "yidiao"))
						{
							break;
						}
						goto IL_09b5;
						IL_0564:
						if (!(P_0 == "gangqi_cunjin"))
						{
							break;
						}
						goto IL_09b5;
						IL_054f:
						if (!(P_0 == "soul_chain"))
						{
							break;
						}
						goto IL_09b5;
						IL_053a:
						if (!(P_0 == "jade_deer"))
						{
							break;
						}
						goto IL_09b5;
						IL_048e:
						if (c != 'h')
						{
							goto IL_07af;
						}
						if (!(P_0 == "photography"))
						{
							break;
						}
						goto IL_09b5;
						IL_07af:
						if (c != 'i')
						{
							break;
						}
						goto IL_0672;
						IL_0672:
						if (!(P_0 == "time_rewind"))
						{
							break;
						}
						num2 = 57;
						goto IL_0005;
						IL_0295:
						if (!(P_0 == "thunder_tail"))
						{
							break;
						}
						goto IL_09b5;
						IL_0280:
						if (!(P_0 == "immortal_seals"))
						{
							break;
						}
						goto IL_09b5;
						IL_0464:
						if (c == 'l')
						{
							goto IL_05c6;
						}
						goto IL_0882;
						IL_0882:
						if (c != 'q')
						{
							break;
						}
						goto IL_0945;
						IL_0945:
						if (!(P_0 == "qiwu"))
						{
							break;
						}
						goto IL_09b5;
						IL_05c6:
						if (!(P_0 == "lies"))
						{
							num2 = 98;
							goto IL_0005;
						}
						goto IL_09b5;
						IL_0349:
						if (c != 't')
						{
							break;
						}
						goto IL_0295;
						IL_0456:
						c = P_0[0];
						if ((uint)c <= 106u)
						{
							goto IL_05aa;
						}
						goto IL_080a;
						IL_05aa:
						if (c != 'd')
						{
							goto IL_0512;
						}
						if (!(P_0 == "douqi"))
						{
							break;
						}
						goto IL_09b5;
						IL_0512:
						if (c != 'j')
						{
							num2 = 153;
							goto IL_0005;
						}
						goto IL_068e;
						IL_030a:
						if (!(P_0 == "lingneng_count"))
						{
							break;
						}
						goto IL_09b5;
						IL_068e:
						if (!(P_0 == "jinyu"))
						{
							break;
						}
						goto IL_09b5;
						IL_031f:
						if (!(P_0 == "lingneng"))
						{
							break;
						}
						goto IL_09b5;
						IL_080a:
						if (c == 'm')
						{
							if (!(P_0 == "medea"))
							{
								break;
							}
							goto IL_09b5;
						}
						if (c != 's')
						{
							break;
						}
						goto IL_0969;
						end_IL_04c2:
						break;
					}
				}
				flag2 = false;
				break;
				end_IL_0686:
				break;
			}
			flag = flag2;
		}
		return flag;
	}

	internal static TalentDisplayMark? BuildYinYangMark(SpiritState pet, SharedNumericEnum disclosure, bool showWhenEmpty, bool mine)
	{
		if (pet.Died || !RuleBook.Is(pet, PassiveKind.YinYang))
		{
			return null;
		}
		bool hasConfirmedTalent = disclosure == (SharedNumericEnum)0 && pet.TalentId == 122;
		bool hasMarks = pet.Yang > 0 || pet.Yin > 0;
		if (!hasConfirmedTalent && disclosure != (SharedNumericEnum)1)
		{
			return null;
		}
		if (!hasMarks && (!(hasConfirmedTalent && showWhenEmpty) || (!mine && !pet.SkillIds.All(id => id != 0))))
		{
			return null;
		}
		return new TalentDisplayMark("yinyang", $"阴阳：阳 {pet.Yang} · 阴 {pet.Yin}", null, HoverOnly: true, $"阳{pet.Yang}·阴{pet.Yin}")
		{
			Origin = MarkOrigin.Self
		};
	}

	internal static bool voKHvBR8bGW(bool P_0, bool P_1, bool P_2)
	{
		if (!P_2)
		{
			return !P_0 && P_1;
		}
		return true;
	}

	internal static string U4RHvjv4RVQ(string P_0, IEnumerable<string?> details)
	{
		string[] array = (from tip in details
			where !string.IsNullOrWhiteSpace(tip)
			select tip.Trim()).Distinct<string>(StringComparer.Ordinal).ToArray();
		return P_0 + "\n\n标记\n" + ((array.Length == 0) ? "暂无已显示的标记。" : string.Join("\n\n", array));
	}

	static TalentMarkDisplayPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

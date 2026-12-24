using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class BattleSummaryCatalog
{
	[CompilerGenerated]
	private sealed class CallbackScope11_0
	{
		public string LbgKGITC6fa;

		static CallbackScope11_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope12_0
	{
		public string[] Hx8KGBLqXwJ;

		public IReadOnlyDictionary<string, bool> viLKGjLqUKW;

		internal int wh6KGWdW98e(string? key)
		{
			if (key == null || Array.IndexOf<string>(Hx8KGBLqXwJ, key) < 0)
			{
				return Hx8KGBLqXwJ.Length;
			}
			return Array.IndexOf<string>(Hx8KGBLqXwJ, key);
		}

		static CallbackScope12_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope8_0
	{
		public string T5AKGUFPiMJ;

		static CallbackScope8_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal static readonly BattleSummaryCategory[] FfEHISLVs2x;

	internal static string FormatSummaryText(string? P_0, string tip, string? P_2, string? P_3)
	{
		switch (P_0)
		{
		case "bud_2":
			return "滋养2层";
		case "time_wheel":
			if (P_3 != null && !P_3.StartsWith("时轮值", StringComparison.Ordinal))
			{
				return BattleMarkTextNormalizer.JoinSummaryLines(new string[2]
				{
					"时轮",
					BattleMarkTextNormalizer.FormatMarkText(P_0, tip, P_2, P_3)
				});
			}
			goto default;
		default:
			return BattleMarkTextNormalizer.FormatMarkText(P_0, tip, P_2, P_3);
		case "bud":
			return "滋养1层";
		case "bud_done":
			return "已采撷";
		case "pandora_healing_flat":
		case "healing_down":
		case "healing_rate_up":
		case "healing_rate_down":
			return erRHIKloN3d(BattleMarkTextNormalizer.FormatMarkText(P_0, tip, P_2, P_3));
		case "bud_3":
			return "滋养3层";
		}
	}

	private static string erRHIKloN3d(string P_0)
	{
		if (!(P_0 == "回复-80点下一次回复"))
		{
			string text;
			if (!P_0.StartsWith("回复-", StringComparison.Ordinal))
			{
				if (P_0.EndsWith('%') && (P_0.StartsWith("增疗", StringComparison.Ordinal) || P_0.StartsWith("减疗", StringComparison.Ordinal)))
				{
					text = P_0;
					return "回复" + text.Substring(2, text.Length - 2);
				}
				return P_0;
			}
			text = P_0;
			int length = "回复-".Length;
			return "减疗" + text.Substring(length, text.Length - length).Replace("点任一方换下失效", "点", StringComparison.Ordinal).Replace("点剩余", "点", StringComparison.Ordinal);
		}
		return "减疗80点1次";
	}

	internal static string[] AaqHIPtDNUx(IEnumerable<string>? order)
	{
		return (order ?? Array.Empty<string>()).Where(delegate(string key)
		{
			CallbackScope8_0 CS_0024_003C_003E8__locals2 = new CallbackScope8_0();
			CS_0024_003C_003E8__locals2.T5AKGUFPiMJ = key;
			return FfEHISLVs2x.Any((BattleSummaryCategory c) => c.CNyHl1fuFbJ() == CS_0024_003C_003E8__locals2.T5AKGUFPiMJ);
		}).Concat(FfEHISLVs2x.Select((BattleSummaryCategory c) => c.CNyHl1fuFbJ())).Distinct<string>(StringComparer.Ordinal)
			.ToArray();
	}

	internal static string? GetSummaryCategory(string? P_0, bool P_1, uint P_2, MarkOrigin P_3 = MarkOrigin.Unspecified)
	{
		bool flag;
		if ((!(P_0 == "guard_permanent") && !(P_0 == "a101_guard") && !(P_0 == "entry_immunity")) || 1 == 0)
		{
			if (P_0 != null)
			{
				switch (P_0.Length)
				{
				case 19:
					if (!(P_0 == "healing_rate_window"))
					{
						break;
					}
					goto IL_0136;
				case 14:
					if (!(P_0 == "healing_invert"))
					{
						break;
					}
					goto IL_0136;
				case 17:
					if (!(P_0 == "healing_rate_down"))
					{
						break;
					}
					goto IL_0136;
				case 15:
					if (!(P_0 == "healing_rate_up"))
					{
						break;
					}
					goto IL_0136;
				case 20:
					if (!(P_0 == "pandora_healing_flat"))
					{
						break;
					}
					goto IL_0136;
				case 13:
					if (!(P_0 == "healing_block"))
					{
						break;
					}
					goto IL_0136;
				case 12:
					{
						if (!(P_0 == "healing_down"))
						{
							break;
						}
						goto IL_0136;
					}
					IL_0136:
					flag = true;
					goto IL_0224;
				}
			}
			flag = false;
			goto IL_0224;
		}
		return "guard";
		IL_0224:
		if (flag)
		{
			return "healing";
		}
		switch (P_3)
		{
		case MarkOrigin.Unspecified:
			if (!(P_0 == "pandora_shadow") || P_1)
			{
				string text = V5aHI6dS89g(P_0);
				if (text == null)
				{
					if (P_0 == "qingfu")
					{
						if (P_1)
						{
							return "self";
						}
						return "enemy";
					}
					if (P_0 == "dance" && !P_1)
					{
						return null;
					}
					if (!(P_0 == "phoenix_link"))
					{
						if (!P_1 && !BattleMarkCatalog.IsBloodlineKey(P_0) && !TalentMarkDisplayPolicy.FWqHvqu26aL(P_0))
						{
							return null;
						}
						return "self";
					}
					return null;
				}
				return text;
			}
			if (P_2 == 3407)
			{
				return "self";
			}
			return "ally";
		case MarkOrigin.Enemy:
			return "enemy";
		case MarkOrigin.Self:
			return "self";
		default:
			return null;
		case MarkOrigin.Ally:
			return "ally";
		}
	}

	internal static string? V5aHI6dS89g(string? P_0)
	{
		if (P_0 != null)
		{
			switch (P_0.Length)
			{
			case 10:
			{
				char c6 = P_0[0];
				if (c6 != 'c')
				{
					if (c6 == 'g')
					{
						if (!(P_0 == "gangqi_b_2"))
						{
							break;
						}
					}
					else if (c6 != 's' || !(P_0 == "soul_ghost"))
					{
						break;
					}
				}
				else if (!(P_0 == "crane_hunt"))
				{
					break;
				}
				goto IL_0518;
			}
			case 4:
				if (!(P_0 == "seal"))
				{
					break;
				}
				goto IL_0518;
			case 15:
				if (!(P_0 == "morpheus_sketch"))
				{
					break;
				}
				goto IL_0522;
			case 3:
				if (!(P_0 == "bud"))
				{
					break;
				}
				goto IL_0518;
			case 16:
			{
				char c5 = P_0[0];
				if (c5 == 'o')
				{
					if (!(P_0 == "orpheus_concerto"))
					{
						break;
					}
				}
				else if (c5 != 's' || !(P_0 == "slaughter_shadow"))
				{
					break;
				}
				goto IL_0518;
			}
			case 12:
			{
				char c8 = P_0[0];
				if (c8 == 'b')
				{
					if (!(P_0 == "bright_light"))
					{
						break;
					}
				}
				else if (c8 != 't' || !(P_0 == "time_weather"))
				{
					break;
				}
				goto IL_0518;
			}
			case 11:
			{
				char c2 = P_0[0];
				if (c2 == 'h')
				{
					if (!(P_0 == "heaven_fire"))
					{
						break;
					}
				}
				else if (c2 == 'i')
				{
					if (!(P_0 == "ileana_lock"))
					{
						break;
					}
				}
				else if (c2 != 's' || !(P_0 == "spirit_lure"))
				{
					break;
				}
				goto IL_0518;
			}
			case 14:
			{
				char c7 = P_0[0];
				if (c7 != 'm')
				{
					if (c7 != 't' || !(P_0 == "time_departure"))
					{
						break;
					}
				}
				else if (!(P_0 == "morpheus_color"))
				{
					break;
				}
				goto IL_0518;
			}
			case 13:
				if (!(P_0 == "orpheus_scale"))
				{
					break;
				}
				goto IL_0518;
			case 6:
			{
				char c3 = P_0[0];
				if (c3 == 'f')
				{
					if (!(P_0 == "fuying"))
					{
						break;
					}
				}
				else
				{
					if (c3 != 'l')
					{
						if (c3 != 'y' || !(P_0 == "youhun"))
						{
							break;
						}
						goto IL_0522;
					}
					if (!(P_0 == "linglu"))
					{
						break;
					}
				}
				goto IL_0518;
			}
			case 5:
			{
				char c4 = P_0[4];
				if ((uint)c4 <= 51u)
				{
					if (c4 != '2')
					{
						if (c4 != '3' || !(P_0 == "bud_3"))
						{
							break;
						}
					}
					else if (!(P_0 == "bud_2"))
					{
						break;
					}
				}
				else if (c4 == 'm')
				{
					if (!(P_0 == "charm"))
					{
						break;
					}
				}
				else if (c4 != 'n')
				{
					if (c4 != 'r' || !(P_0 == "layer"))
					{
						break;
					}
				}
				else if (!(P_0 == "demon"))
				{
					break;
				}
				goto IL_0518;
			}
			case 8:
			{
				char c = P_0[0];
				if (c == 'b')
				{
					if (!(P_0 == "bud_done"))
					{
						break;
					}
				}
				else if (c == 'g')
				{
					if (!(P_0 == "gangqi_b"))
					{
						break;
					}
				}
				else if (c != 'i' || !(P_0 == "ice_mark"))
				{
					break;
				}
				goto IL_0518;
			}
			case 7:
				{
					if (!(P_0 == "rewound"))
					{
						break;
					}
					goto IL_0518;
				}
				IL_0522:
				return "ally";
				IL_0518:
				return "enemy";
			}
		}
		return null;
	}

	internal static bool B06HIoA24cH(string? P_0, IReadOnlyDictionary<string, bool>? visibility)
	{
		CallbackScope11_0 CS_0024_003C_003E8__locals4 = new CallbackScope11_0();
		CS_0024_003C_003E8__locals4.LbgKGITC6fa = P_0;
		bool value = false;
		int num = ((CS_0024_003C_003E8__locals4.LbgKGITC6fa == null || !FfEHISLVs2x.Any((BattleSummaryCategory c) => c.CNyHl1fuFbJ() == CS_0024_003C_003E8__locals4.LbgKGITC6fa) || visibility == null || !visibility.TryGetValue(CS_0024_003C_003E8__locals4.LbgKGITC6fa, out value)) ? 1 : 0);
		return (byte)(num | (value ? 1 : 0)) != 0;
	}

	internal static string FormatSummary(IEnumerable<(string?, string)> parts, IEnumerable<string>? order, IReadOnlyDictionary<string, bool>? visibility = null)
	{
		CallbackScope12_0 CS_0024_003C_003E8__locals4 = new CallbackScope12_0();
		CS_0024_003C_003E8__locals4.viLKGjLqUKW = visibility;
		CS_0024_003C_003E8__locals4.Hx8KGBLqXwJ = AaqHIPtDNUx(order);
		return BattleMarkTextNormalizer.JoinSummaryLines(from p in parts
			where B06HIoA24cH(p.Item1, CS_0024_003C_003E8__locals4.viLKGjLqUKW)
			orderby CS_0024_003C_003E8__locals4.wh6KGWdW98e(p.Item1)
			select p.Item2);
	}

	static BattleSummaryCatalog()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		FfEHISLVs2x = new BattleSummaryCategory[5]
		{
			new BattleSummaryCategory("guard", "防控回合提醒"),
			new BattleSummaryCategory("self", "自身标记"),
			new BattleSummaryCategory("ally", "队友来源标记"),
			new BattleSummaryCategory("enemy", "敌方来源标记"),
			new BattleSummaryCategory("healing", "精力回复")
		};
	}
}

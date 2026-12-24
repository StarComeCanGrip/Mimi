using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class BattleMarkTextNormalizer
{
	[CompilerGenerated]
	private sealed class CallbackScope13_0
	{
		public string KC2K6K8YSYZ;

		static CallbackScope13_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope14_0
	{
		public string RKxK6GiD7s9;

		static CallbackScope14_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope23_0
	{
		public string ThJK6SCWbmS;

		static CallbackScope23_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope8_0
	{
		public int XksK6cjANvJ;

		public string tnpK6r7T85O;

		static CallbackScope8_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope9_0
	{
		public string o6AK6Lp3mmX;

		static CallbackScope9_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Regex qPsHWH2uXF9;

	private static readonly Regex EglHW0vjcIO;

	private static readonly Regex QHcHWEUqqkd;

	private static readonly Regex YTQHWuuZeiX;

	private static readonly Regex Ps6HWKP3R18;

	private static readonly Regex peoHWPrCG1O;

	internal static bool IsSummaryKey(string? P_0)
	{
		if ((P_0 == null || !P_0.StartsWith("status_", StringComparison.Ordinal)) && (P_0 == null || !P_0.StartsWith("stat_", StringComparison.Ordinal)) && P_0 != "suoqiang")
		{
			return P_0 != "healing_block";
		}
		return false;
	}

	internal static string[] tmgHIX1jkwE(string[] P_0)
	{
		CallbackScope8_0 CS_0024_003C_003E8__locals6 = new CallbackScope8_0();
		double num = 1.0;
		CS_0024_003C_003E8__locals6.XksK6cjANvJ = -1;
		int num2 = 0;
		for (int i = 0; i < P_0.Length; i++)
		{
			Match match = peoHWPrCG1O.Match(P_0[i]);
			if (match.Success)
			{
				num *= 1.0 + double.Parse(match.Groups["value"].Value, CultureInfo.InvariantCulture) / 100.0;
				if (CS_0024_003C_003E8__locals6.XksK6cjANvJ < 0)
				{
					CS_0024_003C_003E8__locals6.XksK6cjANvJ = i;
				}
				num2++;
			}
		}
		if (num2 <= 1)
		{
			return P_0;
		}
		CS_0024_003C_003E8__locals6.tnpK6r7T85O = ((num - 1.0) * 100.0).ToString("0.##", CultureInfo.InvariantCulture);
		return (from field in P_0.Select((string field, int index) => (index == CS_0024_003C_003E8__locals6.XksK6cjANvJ) ? peoHWPrCG1O.Replace(field, "易伤" + CS_0024_003C_003E8__locals6.tnpK6r7T85O + "%", 1) : ((!peoHWPrCG1O.IsMatch(field)) ? field : ""))
			where field.Length > 0
			select field).ToArray();
	}

	internal static string bYfHIROlV2w(IEnumerable<string?> marks)
	{
		CallbackScope9_0 CS_0024_003C_003E8__locals2 = new CallbackScope9_0();
		string[] array = tmgHIX1jkwE((from x in marks
			where !string.IsNullOrWhiteSpace(x)
			select x.Trim()).Distinct<string>(StringComparer.Ordinal).ToArray());
		string text = array.FirstOrDefault((string field) => field.StartsWith("被回溯", StringComparison.Ordinal) || field.StartsWith("已回溯", StringComparison.Ordinal));
		if (text != null)
		{
			CS_0024_003C_003E8__locals2.o6AK6Lp3mmX = text.Split('·').FirstOrDefault((string part) => part.StartsWith("易伤", StringComparison.Ordinal));
			return string.Join(" · ", array.Where((string field) => field != CS_0024_003C_003E8__locals2.o6AK6Lp3mmX));
		}
		return string.Join(" · ", array);
	}

	internal static string JoinSummaryLines(IEnumerable<string?> fields)
	{
		return bYfHIROlV2w(fields.Select((string text) => (text == null || (!text.Contains(':') && !text.Contains('：'))) ? text : qPsHWH2uXF9.Replace(text, ":"))).Replace(" · ", "·", StringComparison.Ordinal);
	}

	internal static string? XIpHINxBr0R(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0) || EglHW0vjcIO.IsMatch(P_0))
		{
			return null;
		}
		return P_0;
	}

	private static bool jQLHI2HKs4O(string P_0, string? key)
	{
		string input = ((key == "yak_rage") ? YTQHWuuZeiX.Replace(P_0, "") : ((key == "jade_deer") ? Ps6HWKP3R18.Replace(P_0, "") : P_0));
		return EglHW0vjcIO.IsMatch(input);
	}

	internal static string eqZHI9t2mUv(string P_0, string? key = null)
	{
		CallbackScope13_0 CS_0024_003C_003E8__locals3 = new CallbackScope13_0();
		CS_0024_003C_003E8__locals3.KC2K6K8YSYZ = key;
		if (!jQLHI2HKs4O(P_0, CS_0024_003C_003E8__locals3.KC2K6K8YSYZ))
		{
			return P_0;
		}
		return string.Join("\n", from line in P_0.Split('\n')
			select Y0EHIkJRC4a(line, CS_0024_003C_003E8__locals3.KC2K6K8YSYZ, '；', '·') into line
			where line.Length > 0
			select line);
	}

	private static string Y0EHIkJRC4a(string P_0, string? key, params char[] separators)
	{
		CallbackScope14_0 CS_0024_003C_003E8__locals3 = new CallbackScope14_0();
		CS_0024_003C_003E8__locals3.RKxK6GiD7s9 = key;
		if (!jQLHI2HKs4O(P_0, CS_0024_003C_003E8__locals3.RKxK6GiD7s9))
		{
			return P_0;
		}
		return string.Join(separators[0], from field in P_0.Split(separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			select (!jQLHI2HKs4O(field.Contains('≤') ? QHcHWEUqqkd.Replace(field, "") : field, CS_0024_003C_003E8__locals3.RKxK6GiD7s9)) ? field : ((!field.StartsWith("回溯待触发", StringComparison.Ordinal)) ? "" : "回溯待触发") into field
			where field.Length > 0
			select field);
	}

	private static bool e5XHIp8Bhok(string? P_0, string? P_1, string? P_2)
	{
		if ((P_0 == "yidiao" || P_0 == "zhuandiao") && P_1 == "?")
		{
			return true;
		}
		return P_2?.StartsWith("携带时·", StringComparison.Ordinal) ?? false;
	}

	internal static string oQ0HIsyA2cq(string? P_0, string tip, string? P_2, string? P_3)
	{
		bool flag;
		if (!e5XHIp8Bhok(P_0, P_2, P_3))
		{
			if (!(P_0 == "xuanwu_reversal"))
			{
				if (P_0 != null)
				{
					switch (P_0.Length)
					{
					case 10:
						if (!(P_0 == "crane_hunt"))
						{
							break;
						}
						goto IL_0249;
					case 12:
					{
						char c = P_0[0];
						if (c != 'e')
						{
							if (c != 't')
							{
								if (c != 'w' || !(P_0 == "war_illusion"))
								{
									break;
								}
							}
							else if (!(P_0 == "thunder_tail"))
							{
								break;
							}
						}
						else if (!(P_0 == "earth_hatred"))
						{
							break;
						}
						goto IL_0249;
					}
					case 9:
						if (!(P_0 == "jade_deer"))
						{
							break;
						}
						goto IL_0249;
					case 6:
						if (!(P_0 == "fuying"))
						{
							break;
						}
						goto IL_0249;
					case 20:
						{
							if (!(P_0 == "reincarnation_circle"))
							{
								break;
							}
							goto IL_0249;
						}
						IL_0249:
						flag = true;
						goto IL_0253;
					}
				}
				flag = false;
				goto IL_0253;
			}
			return eqZHI9t2mUv(tip.Trim());
		}
		return "";
		IL_0253:
		if (!flag)
		{
			object obj = P_3;
			if (obj == null)
			{
				obj = "";
			}
			string text = Y0EHIkJRC4a((string)obj, P_0, '·', '；');
			if (P_3 != null && text.Length == 0)
			{
				return Name(P_0);
			}
			P_2 = XIpHINxBr0R(P_2);
			flag = ((P_0 == "time_departure" || P_0 == "rewound") ? true : false);
			if (flag && P_2 == null && text.Length > 0)
			{
				return Name(P_0) + "\n" + text.Trim();
			}
			string text2 = eqZHI9t2mUv(EdhHI1xk4Do(P_0, eqZHI9t2mUv(tip, P_0), P_2, text), P_0);
			if (text2.Length <= 0)
			{
				return Name(P_0);
			}
			return text2;
		}
		return eqZHI9t2mUv(tip.Trim(), P_0);
	}

	internal static string FormatMarkText(string? P_0, string tip, string? P_2 = null, string? P_3 = null)
	{
		if (e5XHIp8Bhok(P_0, P_2, P_3))
		{
			return "";
		}
		string text = Y0EHIkJRC4a(P_3 ?? "", P_0, '·', '；');
		if (P_3 != null && text.Length == 0)
		{
			return "";
		}
		return Y0EHIkJRC4a(FormatCompactMark(P_0, eqZHI9t2mUv(tip, P_0), XIpHINxBr0R(P_2), (P_3 == null) ? null : text), P_0, '·', '；');
	}

	private static string FormatCompactMark(string? key, string tip, string? value, string? marks)
	{
		string text = EdhHI1xk4Do(key, tip, value, marks);
		if (text.Length == 0)
			return "";
		if (key == "pandora_shadow")
			return text;
		if (key == "yinyang" && text.StartsWith("阴阳", StringComparison.Ordinal))
			text = text.Substring("阴阳".Length).TrimStart(' ', ':', '：');
		if (key == "qingfu")
		{
			string compact = EdhHI1xk4Do(null, tip, null, marks).Replace(" ", "", StringComparison.Ordinal);
			foreach (string prefix in new[] { "鬻财：已回收青蚨", "鬻财:已回收青蚨", "鬻财已回收青蚨" })
				if (compact.StartsWith(prefix, StringComparison.Ordinal))
					return "鬻财：" + compact.Substring(prefix.Length);
			if (compact.StartsWith("鬻财：", StringComparison.Ordinal))
				return compact;
		}
		if (key == "rewound")
		{
			if (text.StartsWith("回溯待触发", StringComparison.Ordinal))
				return "待回溯" + text.Substring("回溯待触发".Length).Replace(" ", "", StringComparison.Ordinal);
			if (text.StartsWith("待回溯", StringComparison.Ordinal) || text.StartsWith("被回溯", StringComparison.Ordinal)
				|| text.StartsWith("已回溯", StringComparison.Ordinal))
				return text.Replace(" ", "", StringComparison.Ordinal);
			if (marks != null && text.StartsWith("易伤", StringComparison.Ordinal))
				return "被回溯·" + text;
		}
		if (key == "healing_down" || key == "pandora_healing_flat")
			text = text.Replace("点 · ", "点", StringComparison.Ordinal).Replace("点·", "点", StringComparison.Ordinal);
		if (key is "thunder_tail" or "jade_deer" or "time_wheel" or "soul_chain")
			return text;
		if (key == "zhanye" && string.IsNullOrWhiteSpace(marks))
		{
			var fields = new List<string>();
			foreach (string field in text.Split(" · ", StringSplitOptions.RemoveEmptyEntries))
			{
				int separator = field.IndexOf(' ');
				string name = separator >= 0 ? field.Substring(0, separator) : field;
				string amount = separator < 0 ? "" : field.Substring(separator + 1).Trim();
				if (name == "斩业")
				{
					if (int.TryParse(value, out int layers) && layers >= 0 && layers <= 4)
						amount = layers + "/4";
					else if (amount.Length != 3 || amount[0] < '0' || amount[0] > '4' || !amount.EndsWith("/4", StringComparison.Ordinal))
						continue;
				}
				else
				{
					if (amount != "0" && amount != "1")
						continue;
					if (name == "造成抵抗")
						name = "抵抗";
					if (name == "受克制")
						name = "克制";
				}
				fields.Add(name + amount);
			}
			return string.Join("·", fields);
		}
		if ((key == "seal" || key == "suoqiang") && !string.IsNullOrEmpty(value))
			return (key == "seal" ? "禁锢" : "锁强") + value + "回合";
		if (key == "youhun")
			return "游魂";
		if (key == "demon")
			return "魔障";
		if (key == "demon_energy" && !string.IsNullOrEmpty(value))
			return "魔能" + value;
		if (key == "lingya")
			return "灵芽✓";
		if (key == "chongneng")
		{
			string mode = tip.Contains("奇数回合登场", StringComparison.Ordinal) ? "减伤形态"
				: tip.Contains("偶数回合登场", StringComparison.Ordinal) ? "限伤形态" : "";
			return bYfHIROlV2w(new[] { mode, tip.Contains("\n永久免控：", StringComparison.Ordinal) ? "永久免控" : "" })
				.Replace(" · ", "·", StringComparison.Ordinal);
		}
		if (key == "dance")
		{
			if (value != null && value.EndsWith("/3", StringComparison.Ordinal))
				return "舞伴" + value;
			if (tip.StartsWith("舞伴（", StringComparison.Ordinal))
				return tip.Contains("按共舞推算", StringComparison.Ordinal) ? "舞伴" : "舞伴" + (value == "+" ? "0" : value);
		}
		if (key is "dance" or "caihong" or "jinyu")
		{
			string partnerLine = tip.Split('\n').FirstOrDefault(line => line.StartsWith("当前舞伴：", StringComparison.Ordinal));
			string label = key == "caihong" ? "裁虹" : key == "jinyu" ? "烬羽" : value == "0" ? "妙舞PP0" : "";
			if (partnerLine == null)
				return label;
			string partners = partnerLine.Substring("当前舞伴：".Length).Replace("、敌方 ", "，(敌)", StringComparison.Ordinal);
			if (partners.StartsWith("己方 ", StringComparison.Ordinal))
				partners = "(己)" + partners.Substring(3);
			else if (partners.StartsWith("敌方 ", StringComparison.Ordinal))
				partners = "(敌)" + partners.Substring(3);
			return JoinSummaryLines(new[] { label, "舞伴[" + partners + "]" });
		}
		foreach ((string original, string replacement) in new (string, string)[]
		{
			("怒火值", "怒火"),
			("完美照片", "完美"),
			("残影照片", "残影"),
			("茄子额外回合", "茄子额外"),
			("剩余罡气", "罡气"),
			("充能机甲", "充能"),
			("塞勒姆·旋律", "旋律"),
			("天火印记", "天火"),
			("遗音印记", "遗音"),
			("火羽印记", "火羽"),
			("音阶·俄尔普斯", "音阶"),
			("协奏·俄尔普斯", "协奏"),
			("物攻增益", "物攻"),
			("回溯印记 已确认", "回溯印记"),
			("花蕾：已采撷", "花蕾已采"),
			("花蕾：滋养", "花蕾")
		})
			text = text.Replace(original, replacement, StringComparison.Ordinal);
		if (key == "equation")
			text = text.Replace(":", "", StringComparison.Ordinal);
		return text.Replace(" ", "", StringComparison.Ordinal).Replace("：", "", StringComparison.Ordinal);
	}

	internal static string EdhHI1xk4Do(string? P_0, string tip, string? P_2 = null, string? P_3 = null)
	{
		string[] array;
		char c;
		if (!(P_0 == "demon"))
		{
			if (P_0 == "pandora_shadow")
			{
				string text = (string.IsNullOrWhiteSpace(P_3) ? tip : P_3);
				string text2 = text.Trim();
				object obj;
				if (text2.StartsWith("厄影队友", StringComparison.Ordinal))
				{
					string text3 = text2;
					int length = "厄影队友".Length;
					obj = text3.Substring(length, text3.Length - length).TrimStart(' ', ':', '：');
				}
				else if (!text2.StartsWith("厄影：", StringComparison.Ordinal) && !text2.StartsWith("厄影:", StringComparison.Ordinal))
				{
					obj = null;
				}
				else
				{
					string text3 = text2;
					obj = text3.Substring(3, text3.Length - 3).TrimStart();
				}
				string text4 = (string)obj;
				if (text4 != null)
				{
					if (!(text4 == "无"))
					{
						return "厄影[" + text4.Replace(" ", "", StringComparison.Ordinal).Replace('，', '、').Replace(',', '、') + "]";
					}
					return "厄影×";
				}
			}
			if (string.IsNullOrWhiteSpace(P_3))
			{
				if (P_0 == "shiyuan")
				{
					string text5 = XIpHINxBr0R(P_2);
					if (text5 == null)
					{
						return "噬元";
					}
					return "增威" + text5 + "点";
				}
				if (!string.IsNullOrWhiteSpace(tip))
				{
					if (P_0 == null)
					{
						goto IL_04a8;
					}
					switch (P_0.Length)
					{
					case 8:
						break;
					case 15:
						goto IL_01b1;
					case 10:
						goto IL_01c7;
					case 9:
						goto IL_0201;
					case 11:
						goto IL_0248;
					case 16:
						goto IL_0317;
					case 6:
						goto IL_035f;
					case 13:
						goto IL_0487;
					default:
						goto IL_04a8;
					}
					c = P_0[0];
					if (c == 's')
					{
						if (!(P_0 == "sea_fury"))
						{
							goto IL_04a8;
						}
						array = new string[2] { "怒气", "战意" };
					}
					else
					{
						if (c != 'y' || !(P_0 == "yak_rage"))
						{
							goto IL_04a8;
						}
						array = new string[2] { "怒火值", "焰影" };
					}
					goto IL_0511;
				}
				return "";
			}
			string text6 = P_3.Trim();
			if (!(P_0 == "shiyuan"))
			{
				return text6;
			}
			return cUIHIfdqlPC(text6);
		}
		return "魔障";
		IL_01c7:
		if (!(P_0 == "refraction"))
		{
			goto IL_04a8;
		}
		array = new string[2] { "光彩", "折射" };
		goto IL_0511;
		IL_01b1:
		if (P_0 == "crane_resonance")
		{
			array = new string[1] { "共鸣之势" };
			goto IL_0511;
		}
		goto IL_04a8;
		IL_0317:
		if (!(P_0 == "data_computation"))
		{
			goto IL_04a8;
		}
		array = new string[1] { "演算" };
		goto IL_0511;
		IL_0201:
		if (!(P_0 == "moon_flux"))
		{
			goto IL_04a8;
		}
		array = new string[4] { "望月", "无望月累计增幅", "血脉固伤", "血脉自身回复效果" };
		goto IL_0511;
		IL_0248:
		c = P_0[1];
		if (c != 'h')
		{
			if (c == 'i')
			{
				if (!(P_0 == "time_rewind"))
				{
					goto IL_04a8;
				}
				array = new string[2] { "回溯次数", "协律" };
			}
			else
			{
				if (c != 'w' || !(P_0 == "twin_sonata"))
				{
					goto IL_04a8;
				}
				array = new string[1] { "冰晶" };
			}
		}
		else
		{
			if (!(P_0 == "photography"))
			{
				goto IL_04a8;
			}
			array = new string[5] { "相纸", "完美照片", "残影照片", "满幅", "茄子额外回合" };
		}
		goto IL_0511;
		IL_04a8:
		array = Array.Empty<string>();
		goto IL_0511;
		IL_0487:
		c = P_0[0];
		if (c != 's')
		{
			if (c != 't' || !(P_0 == "thunder_angel"))
			{
				goto IL_04a8;
			}
			array = new string[2] { "瑜华", "力天使" };
		}
		else
		{
			if (!(P_0 == "shadow_rewind"))
			{
				goto IL_04a8;
			}
			array = new string[2] { "回溯次数", "湮影" };
		}
		goto IL_0511;
		IL_0511:
		string[] array2 = array;
		bool flag;
		if (array2.Length == 0)
		{
			switch (P_0)
			{
			case "status_immune_debuff":
				return "免负面";
			default:
				flag = false;
				goto IL_05cc;
			case "crane_hunt":
			case "bright_light":
				flag = true;
				goto IL_05cc;
			case "ice_mark":
				return "冰雪";
			case "status_immune":
				{
					if (!tip.Contains("所有异常状态", StringComparison.Ordinal))
					{
						return tip.Replace("免疫异常：", "免疫 ", StringComparison.Ordinal).Split('\n')[0].Trim();
					}
					return "免异常";
				}
				IL_05cc:
				if (flag)
				{
					object obj2 = ((!(P_0 == "crane_hunt")) ? "明光 " : "狩猎 ");
					int result;
					return (string)obj2 + (int.TryParse(P_2, out result) ? (result + "层") : "待确认");
				}
				if (P_0 == "healing_down" && P_2 == "?")
				{
					return "减疗 待确认";
				}
				if (!(P_0 == "healing_down"))
				{
					if (P_0 != null && TalentMarkDisplayPolicy.FWqHvqu26aL(P_0) && !string.IsNullOrEmpty(P_2))
					{
						return Name(P_0) + " " + P_2;
					}
					return imAHWgNt09Z(tip.Split('\n')[0]);
				}
				return imAHWgNt09Z(tip.Split('\n')[0]) + (string.IsNullOrEmpty(P_2) ? "" : (" · " + P_2 + "回合"));
			}
		}
		List<string> list = new List<string>();
		array = array2;
		foreach (string kBQK6oLs57V in array)
		{
			string text7 = (from x in tip.Split('\n')
				select x.Trim()).FirstOrDefault((string x) => x.StartsWith(kBQK6oLs57V + "：", StringComparison.Ordinal));
			if (text7 == null)
			{
				continue;
			}
			string text8 = kBQK6oLs57V;
			string text3;
			if (text8 != null)
			{
				switch (text8.Length)
				{
				case 8:
					break;
				case 7:
					goto IL_09cd;
				case 4:
					goto IL_09f2;
				default:
					goto IL_0b7b;
				}
				if (text8 == "血脉自身回复效果")
				{
					text3 = "回复";
					goto IL_04be;
				}
			}
			goto IL_0b7b;
			IL_09f2:
			c = text8[0];
			if ((uint)c > 22238u)
			{
				if (c != '当')
				{
					if (c != '血')
					{
						if (c == '行' && text8 == "行动次数")
						{
							text3 = "行动";
							goto IL_04be;
						}
					}
					else if (text8 == "血脉固伤")
					{
						text3 = "固伤层";
						goto IL_04be;
					}
				}
				else if (text8 == "当前斩业")
				{
					text3 = "斩业";
					goto IL_04be;
				}
			}
			else if (c != '共')
			{
				if (c == '回' && text8 == "回溯次数")
				{
					text3 = "回溯";
					goto IL_04be;
				}
			}
			else if (text8 == "共鸣之势")
			{
				text3 = "共鸣";
				goto IL_04be;
			}
			goto IL_0b7b;
			IL_09cd:
			if (!(text8 == "无望月累计增幅"))
			{
				goto IL_0b7b;
			}
			text3 = "增威";
			goto IL_04be;
			IL_04be:
			string text9 = text3;
			text3 = text7;
			int num = kBQK6oLs57V.Length + 1;
			string p_ = text3.Substring(num, text3.Length - num).Trim();
			string text10 = ((!(kBQK6oLs57V == "冰晶")) ? ((P_0 == "yak_rage") ? NkFHWyX2wID(p_) : PXWHWbhOEMm(p_)) : tq3HIzPLOt1(p_));
			string text11 = text10;
			flag = kBQK6oLs57V == "力天使";
			if (flag)
			{
				bool flag2 = ((text11 == "否" || text11 == "未生效") ? true : false);
				flag = flag2;
			}
			if (!flag && (!(kBQK6oLs57V == "满幅") || !(text11 == "未进入")))
			{
				flag = kBQK6oLs57V == "力天使";
				if (flag)
				{
					bool flag2 = ((text11 == "是" || text11 == "已生效") ? true : false);
					flag = flag2;
				}
				if (flag || (kBQK6oLs57V == "满幅" && text11 == "已进入"))
				{
					list.Add(text9);
				}
				else
				{
					list.Add(text9 + " " + text11);
				}
			}
			continue;
			IL_0b7b:
			text3 = kBQK6oLs57V;
			goto IL_04be;
		}
		if (list.Count > 0)
		{
			return bYfHIROlV2w(list);
		}
		return Name(P_0) + " ?";
		IL_035f:
		if (!(P_0 == "zhanye"))
		{
			goto IL_04a8;
		}
		array = new string[4] { "当前斩业", "行动次数", "受克制", "造成抵抗" };
		goto IL_0511;
	}

	private static string cUIHIfdqlPC(string P_0)
	{
		if (P_0.StartsWith("噬元", StringComparison.Ordinal))
		{
			int num = P_0.IndexOf("·属性:", StringComparison.Ordinal);
			if (num > 2 && int.TryParse(P_0.AsSpan(2, num - 2), out var result))
			{
				string text = P_0;
				int num2 = num + "·属性:".Length;
				string value = text.Substring(num2, text.Length - num2).Replace("恶魔", "恶魇", StringComparison.Ordinal);
				return $"增威{result}点·属性[{value}]";
			}
			int num3 = P_0.IndexOf("·增威", StringComparison.Ordinal);
			if (num3 >= 0 && P_0.EndsWith("点", StringComparison.Ordinal))
			{
				string text2 = P_0;
				int num4 = num3 + 1;
				P_0 = text2.Substring(num4, text2.Length - num4) + "·" + P_0.Substring(0, num3);
			}
		}
		return P_0.Replace("噬元[]", "属性×", StringComparison.Ordinal).Replace("噬元[", "属性[", StringComparison.Ordinal).Replace("噬元×", "属性×", StringComparison.Ordinal)
			.Replace("护主", "噬元", StringComparison.Ordinal);
	}

	private static string Name(string? key)
	{
		switch (key)
		{
		default:
		{
			string text = MarkIcons.NameOf(key);
			if (text != null && text.Length > 0)
			{
				return text;
			}
			return "标记";
		}
		case null:
			return "标记";
		case "salem":
			return "吟唱";
		case "shiyuan":
			return "噬元";
		}
	}

	private static string tq3HIzPLOt1(string P_0)
	{
		if (P_0.EndsWith("层", StringComparison.Ordinal))
		{
			string text = P_0;
			P_0 = text.Substring(0, text.Length - 1);
		}
		if (P_0.Length > 0 && P_0.All((char c) => c >= '0' && c <= '9') && int.TryParse(P_0, out var result))
		{
			return result + "层";
		}
		return "待确认";
	}

	private static string PXWHWbhOEMm(string P_0)
	{
		CallbackScope23_0 CS_0024_003C_003E8__locals10 = new CallbackScope23_0();
		CS_0024_003C_003E8__locals10.ThJK6SCWbmS = P_0;
		int num = CS_0024_003C_003E8__locals10.ThJK6SCWbmS.IndexOfAny(new char[2] { '（', '(' });
		string text = ((num <= 0) ? CS_0024_003C_003E8__locals10.ThJK6SCWbmS : CS_0024_003C_003E8__locals10.ThJK6SCWbmS.Substring(0, num).Trim());
		string text2 = text;
		int num2 = ((text2.Length > 0 && (char.IsDigit(text2[0]) || text2[0] == '+')) ? 1 : 0);
		bool flag = (byte)num2 != 0;
		bool flag2 = CS_0024_003C_003E8__locals10.ThJK6SCWbmS.Contains("最多", StringComparison.Ordinal) || CS_0024_003C_003E8__locals10.ThJK6SCWbmS.Contains("至多", StringComparison.Ordinal);
		if (new string[5] { "可能", "候选", "待确认", "未知", "范围" }.Any((string word) => CS_0024_003C_003E8__locals10.ThJK6SCWbmS.Contains(word, StringComparison.Ordinal)) || (flag2 && !flag) || CS_0024_003C_003E8__locals10.ThJK6SCWbmS.Count((char c) => c == '/') > 1 || Regex.IsMatch(CS_0024_003C_003E8__locals10.ThJK6SCWbmS, "\\d\\s*[～~–]\\s*\\d"))
		{
			return "待确认";
		}
		return imAHWgNt09Z(CS_0024_003C_003E8__locals10.ThJK6SCWbmS);
	}

	private static string NkFHWyX2wID(string P_0)
	{
		string text = P_0.Split('（', '(')[0].Trim();
		if (!Regex.IsMatch(text, "^\\d+(?:[～~–]\\d+)?/\\d+$"))
		{
			return PXWHWbhOEMm(P_0);
		}
		return text;
	}

	private static string imAHWgNt09Z(string P_0)
	{
		P_0 = P_0.Split('（', '(', '；', ';')[0].Trim().Replace("可能为 ", "", StringComparison.Ordinal);
		if (P_0.Contains("待确认", StringComparison.Ordinal) || P_0.Contains("未知", StringComparison.Ordinal))
		{
			return "?";
		}
		if (P_0.Length != 0)
		{
			return P_0;
		}
		return "?";
	}

	static BattleMarkTextNormalizer()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		qPsHWH2uXF9 = new Regex("[ \\t\u3000]*[:：][ \\t\u3000]*", RegexOptions.Compiled);
		EglHW0vjcIO = new Regex("[?？~～≈≥≤]|待确认|未确认|待核实|待核对|未知|未定|不确定|未明确|不唯一|可能|候选|范围|未记录|未公开|[\\d%％]\\s*[-–—−至到]\\s*[-−]?\\d|\\d\\s*或|\\d+(?:\\s*/\\s*\\d+){2,}|\\d\\s*(?:以上|以下|起|\\+(?!\\s*\\d))|(?:^|[:：])\\s*(?:约|至少(?:剩)?|最多(?:剩)?|至多(?:剩)?)\\s*\\d", RegexOptions.Compiled);
		QHcHWEUqqkd = new Regex("(?<=斩杀)≤(?=[0-9]+血(?:$|[（；·]))", RegexOptions.Compiled);
		YTQHWuuZeiX = new Regex("(?:^|(?<=[\\n·；]))[ \\t]*怒火(?:值)?[ ：:]*[0-9]+～[0-9]+/[1-9][0-9]*(?=[ \\t\\r]*(?:$|[\\n·；]))", RegexOptions.Compiled);
		Ps6HWKP3R18 = new Regex("(?:^|(?<=[\\n·；]))灵气(?:0|[1-6]00)\\+·增威[0-9]{1,3}(?:~[0-9]{1,3})?点(?=[\\r\\n·；]|$)", RegexOptions.Compiled);
		peoHWPrCG1O = new Regex("(?<!威力)易伤(?<value>\\d+(?:\\.\\d+)?)%", RegexOptions.Compiled);
	}
}

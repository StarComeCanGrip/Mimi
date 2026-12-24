using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Resources;

internal static class ExtremeSmoothResourcePolicy
{
	internal sealed class SceneRoute : IEquatable<SceneRoute>
	{

		[CompilerGenerated]
		private Type KRE0Qj7dJWd
		{
			[CompilerGenerated]
			get
			{
				return typeof(SceneRoute);
			}
		}

		public string Resource { get; init; }

		public bool Original { get; init; }

		[CompilerGenerated]
		private bool PlQ0QQvRdBK;

		public SceneRoute(string P_0, bool P_1, bool P_2)
		{
			this.Resource = P_0;
			this.Original = P_1;
			PlQ0QQvRdBK = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool bD70QwwLeMk()
		{
			return PlQ0QQvRdBK;
		}

		[SpecialName]
		[CompilerGenerated]
		public void aWv0QC7XvHr(bool P_0)
		{
			PlQ0QQvRdBK = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SceneRoute");
			stringBuilder.Append(" { ");
			if (goo0QWvIUu8(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool goo0QWvIUu8(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Resource = ");
			P_0.Append((object?)Resource);
			P_0.Append(", Original = ");
			P_0.Append(Original.ToString());
			P_0.Append(", Swf = ");
			P_0.Append(bD70QwwLeMk().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(SceneRoute? P_0, SceneRoute? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(SceneRoute? P_0, SceneRoute? P_1)
		{
			if ((object)P_0 == P_1)
			{
				return true;
			}
			return P_0?.Equals(P_1) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(KRE0Qj7dJWd) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Resource)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Original)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(PlQ0QQvRdBK);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as SceneRoute);
		}

		[CompilerGenerated]
		public bool Equals(SceneRoute? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && KRE0Qj7dJWd == P_0.KRE0Qj7dJWd && EqualityComparer<string>.Default.Equals(this.Resource, P_0.Resource) && EqualityComparer<bool>.Default.Equals(this.Original, P_0.Original))
				{
					return EqualityComparer<bool>.Default.Equals(PlQ0QQvRdBK, P_0.PlQ0QQvRdBK);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public SceneRoute okI0QqhleRn()
		{
			return new SceneRoute(this);
		}

		[CompilerGenerated]
		private SceneRoute(SceneRoute P_0)
		{
			this.Resource = P_0.Resource;
			this.Original = P_0.Original;
			PlQ0QQvRdBK = P_0.PlQ0QQvRdBK;
		}

		[CompilerGenerated]
		public void DWj0QvrAiiO(out string P_0, out bool P_1, out bool P_2)
		{
			P_0 = Resource;
			P_1 = Original;
			P_2 = bD70QwwLeMk();
		}

		static SceneRoute()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal static readonly HashSet<string> NbagHcxVWx0;

	internal static bool PAogHHeReD2(bool P_0, bool P_1, bool P_2, bool P_3, bool P_4, bool P_5)
	{
		if (!P_0 && !P_1 && !P_2 && !P_3 && !P_4)
		{
			return !P_5;
		}
		return false;
	}

	internal static bool xHxgH08q1Pb(bool P_0, bool P_1, bool P_2, int P_3)
	{
		if (!P_0)
		{
			if (P_1 && !P_2)
			{
				return P_3 == 0;
			}
			return false;
		}
		return true;
	}

	internal static int iEpgHENryCX(bool P_0, int P_1)
	{
		if (!P_0)
		{
			return P_1;
		}
		return 144;
	}

	internal static bool mwdgHuG10JZ(bool P_0, bool P_1, int P_2, bool P_3 = false)
	{
		bool flag = !P_3 && P_0 && P_1;
		if (flag)
		{
			bool flag2 = ((P_2 == 0 || P_2 == 144 || P_2 == 10009) ? true : false);
			flag = !flag2;
		}
		return flag;
	}

	internal static bool RVHgHKUvRxw(int P_0, bool P_1, bool P_2, bool P_3, bool P_4, bool P_5, bool P_6, bool P_7 = false)
	{
		bool flag = ((P_0 == 0 || P_0 == 144) ? true : false);
		if (!flag && !P_2 && !P_3 && !P_5 && !P_6)
		{
			if (!(P_4 && P_7))
			{
				if (!P_1)
				{
					return !P_4;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static string[] e5SgHPx1EqA(bool P_0)
	{
		if (P_0)
		{
			return new string[8] { "battle", "nature", "bag", "paradise", "shop", "settings", "ladder", "types" };
		}
		return new string[1] { "nature" };
	}

	internal static string qCigHGL9w3E(string P_0, string P_1)
	{
		if (!Regex.IsMatch(P_0, "^https://res\\.17roco\\.qq\\.com/tianji-native/[0-9a-f]{32}/$") || !e5SgHPx1EqA(P_0: true).Contains<string>(P_1, StringComparer.Ordinal))
		{
			throw new ArgumentException("原版导航图标地址不兼容");
		}
		return P_0 + P_1 + ".png?fileVersion=tjnative";
	}

	internal static bool H9bgH62O9SE(ReadOnlySpan<byte> P_0)
	{
		int length = P_0.Length;
		if (length >= 33 && length <= 262144 && P_0.Slice(0, 8).SequenceEqual(new byte[8] { 137, 80, 78, 71, 13, 10, 26, 10 }) && P_0[12] == 73 && P_0[13] == 72 && P_0[14] == 68 && P_0[15] == 82)
		{
			length = BinaryPrimitives.ReadInt32BigEndian(P_0.Slice(16, 4));
			if (length > 0 && length <= 512)
			{
				length = BinaryPrimitives.ReadInt32BigEndian(P_0.Slice(20, 4));
				if (length <= 0)
				{
					return false;
				}
				return length <= 512;
			}
		}
		return false;
	}

	internal static SceneRoute? PlagHolY1mu(string P_0)
	{
		Match match = Regex.Match(P_0, "^scene/([0-9]{1,5})(\\.[0-9]{1,3})?/(scene\\.swf|npc\\.xml)$");
		if (!match.Success)
		{
			return null;
		}
		int num = int.Parse(match.Groups[1].Value);
		bool flag = match.Groups[3].Value == "scene.swf";
		string p_ = "res/" + P_0;
		return new SceneRoute(p_, num switch
		{
			102 => !flag, 
			10009 => true, 
			_ => false, 
		}, flag);
	}

	internal static string C8xgHM9l0U6(string P_0, string P_1)
	{
		if (!Regex.IsMatch(P_0, "\\Ahttps://res\\.17roco\\.qq\\.com/tianji-extreme/[0-9a-f]{32}/scene/[0-9]{1,5}(\\.[0-9]{1,3})?/(scene\\.swf|npc\\.xml)\\z") || !Regex.IsMatch(P_1, "\\A[0-9]{1,20}\\z"))
		{
			throw new ArgumentException("极限流畅资源参数不兼容");
		}
		return P_0 + "?fileVersion=" + P_1;
	}

	internal static byte[] MYugHSxBRKo(string P_0, byte[] P_1)
	{
		if (P_0.Equals("plugins/ActiveSystem/ActiveConfig.xml", StringComparison.OrdinalIgnoreCase))
		{
			string input = Encoding.UTF8.GetString(P_1);
			input = Regex.Replace(input, "<!--[\\s\\S]*?-->|<!\\[CDATA\\[[\\s\\S]*?\\]\\]>|<\\?[\\s\\S]*?\\?>|<Item\\b(?:\"[^\"]*\"|'[^']*'|[^'\"<>])*>", delegate(Match m)
			{
				if (!m.Value.StartsWith("<Item", StringComparison.Ordinal))
				{
					return m.Value;
				}
				string value = m.Value;
				bool flag;
				switch (Regex.Match(value, "\\sid\\s*=\\s*([\"'])([0-9]+)\\1").Groups[2].Value)
				{
				case "2356":
				case "1112":
				case "3101":
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				object obj = (flag ? "1" : "0");
				string text = (string)obj;
				return (!Regex.IsMatch(value, "\\sauto_start\\s*=")) ? value.Insert(5, " auto_start=\"" + text + "\"") : Regex.Replace(value, "(\\sauto_start\\s*=\\s*)([\"'])(.*?)\\2", "${1}\"" + text + "\"", RegexOptions.Singleline);
			});
			return Encoding.UTF8.GetBytes(input);
		}
		return P_1;
	}

	internal static void jVqgHxPMd4i(XElement P_0)
	{
		XElement[] array = P_0.Elements().ToArray();
		foreach (XElement xElement in array)
		{
			jVqgHxPMd4i(xElement);
			if (xElement.Name.LocalName == "PluginNode" && NbagHcxVWx0.Contains(((string?)xElement.Attribute("name")) ?? ""))
			{
				object[] array2 = xElement.Elements().ToArray();
				object[] content = array2;
				xElement.ReplaceWith(content);
			}
		}
	}

	static ExtremeSmoothResourcePolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		NbagHcxVWx0 = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"ControlBar", "TopIconBar", "Home", "Manor", "SpiritBooks", "DiscoveryTravel", "TaskV5", "TaskPanel", "DailyTask", "DiamondTask",
			"NoviceTask", "NewbieGuide", "NewsTimes", "WowCombat", "BossPanel", "WorldBoss", "CastleCombat", "TreasureHunter", "Works", "ExbnScript",
			"ExtMiniBattleGame"
		};
	}
}

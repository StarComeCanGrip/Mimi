using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net;

public static class GuideResourcePolicy
{
	[CompilerGenerated]
	private sealed class CallbackScope11_0
	{
		public int lAL0NYl1jH4;

		public bool DAJ0N4uKWjo;

		public int aEZ0NejD5c3;

		public CallbackScope11_0()
		{
		}

		static CallbackScope11_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope17_0
	{
		public string s1d0NFtWfEX;

		public string jMt0N7BFBrf;

		public string x8F0Nno1FkJ;

		public CallbackScope17_0()
		{
		}

		static CallbackScope17_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const string TopConfig = "plugins/TopIconBar/TopIconBarConfig.xml";

	public const string ActiveConfig = "plugins/ActiveSystem/ActiveConfig.xml";

	public const string Movie = "activity/2539/ui2539.swf";

	public const string Script = "activity/2539/s2539.swf";

	public const string TopIcon = "plugins/TopIconBar/icons/icon2539.swf";

	public const string ActivityIcon = "activity/2539/icons/icon.swf";

	public const string PrivateVersionPrefix = "tjguide_";

	public static bool IsBlocked(string? value)
	{
		string text = ResourcePath(value);
		if (!text.StartsWith("activity/2539/", StringComparison.OrdinalIgnoreCase))
		{
			return text.Equals("plugins/TopIconBar/icons/icon2539.swf", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static bool IsConfiguration(string? value)
	{
		string text = ResourcePath(value);
		if (!text.Equals("plugins/TopIconBar/TopIconBarConfig.xml", StringComparison.OrdinalIgnoreCase))
		{
			return text.Equals("plugins/ActiveSystem/ActiveConfig.xml", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static string ResourcePath(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "";
		}
		string text = value.Trim();
		if (text.Contains("://", StringComparison.Ordinal) || text.StartsWith("//", StringComparison.Ordinal))
		{
			if (text.StartsWith("//", StringComparison.Ordinal))
			{
				text = "https:" + text;
			}
			else
			{
			}
			if (!Uri.TryCreate(text, UriKind.Absolute, out Uri result) || (result.Scheme != Uri.UriSchemeHttp && result.Scheme != Uri.UriSchemeHttps) || (!result.Host.Equals("res.17roco.qq.com", StringComparison.OrdinalIgnoreCase) && !result.IsLoopback))
			{
				return "";
			}
			text = result.AbsolutePath;
		}
		else
		{
			text = text.Split('?', '#')[0];
		}
		try
		{
			return Uri.UnescapeDataString(text).Replace('\\', '/').TrimStart('/');
		}
		catch (UriFormatException)
		{
			return "";
		}
	}

	public static byte[] DisabledContent(string value)
	{
		string text = ResourcePath(value);
		if (text.EndsWith(".swf", StringComparison.OrdinalIgnoreCase))
		{
			return new byte[15]
			{
				70, 87, 83, 6, 15, 0, 0, 0, 0, 0,
				12, 1, 0, 0, 0
			};
		}
		if (text.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
		{
			return Encoding.UTF8.GetBytes("<disabled/>");
		}
		return Array.Empty<byte>();
	}

	public static byte[] FilterContent(string value, byte[] body)
	{
		if (IsBlocked(value))
		{
			return DisabledContent(value);
		}
		if (!IsConfiguration(value))
		{
			return body;
		}
		string text = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(body);
		bool flag = ResourcePath(value).Equals("plugins/ActiveSystem/ActiveConfig.xml", StringComparison.OrdinalIgnoreCase);
		byte[] bytes;
		using (StringReader input = new StringReader((flag ? Regex.Replace(text, "&(?!#(?:[0-9]+|x[0-9a-fA-F]+);|(?:amp|lt|gt|apos|quot);)", "&amp;") : text).TrimStart('\ufeff')))
		{
			using XmlReader reader = XmlReader.Create(input, new XmlReaderSettings
			{
				DtdProcessing = DtdProcessing.Prohibit,
				XmlResolver = null,
				MaxCharactersInDocument = 2097152L
			});
			XDocument xDocument = XDocument.Load(reader, LoadOptions.PreserveWhitespace);
			XElement xElement = xDocument.Root ?? throw new InvalidDataException("游玩指南入口配置为空。");
			if (flag)
			{
				if (xElement.Name != "ActiveList")
				{
					throw new InvalidDataException("活动启动配置格式已变化。");
				}
				int num3 = xElement.Elements("Item").Count((XElement x) => (string?)x.Attribute("id") == "2539");
				bytes = Encoding.UTF8.GetBytes(J67g0naClTR(text, num3));
			}
			else
			{
				if (xElement.Name != "TopIconBarConfig")
				{
					throw new InvalidDataException("顶部入口配置格式已变化。");
				}
				XElement[] array = xElement.Descendants("items").Where(vQ9g0agsybI).ToArray();
				for (int num4 = 0; num4 < array.Length; num4++)
				{
					array[num4].Remove();
				}
				bytes = Encoding.UTF8.GetBytes(xDocument.ToString(SaveOptions.DisableFormatting));
			}
		}
		return bytes;
	}

	private static string J67g0naClTR(string P_0, int P_1)
	{
		CallbackScope11_0 CS_0024_003C_003E8__locals10 = new CallbackScope11_0();
		CS_0024_003C_003E8__locals10.lAL0NYl1jH4 = P_1;
		CS_0024_003C_003E8__locals10.aEZ0NejD5c3 = 0;
		CS_0024_003C_003E8__locals10.DAJ0N4uKWjo = false;
		string result = Regex.Replace(P_0, "<!--[\\s\\S]*?-->|<!\\[CDATA\\[[\\s\\S]*?\\]\\]>|<\\?[\\s\\S]*?\\?>|<Item\\b(?:\"[^\"]*\"|'[^']*'|[^'\"<>])*>|</ActiveList\\s*>", delegate(Match match)
		{
			string value = match.Value;
			if (value.StartsWith("</ActiveList", StringComparison.Ordinal) && CS_0024_003C_003E8__locals10.lAL0NYl1jH4 == 0)
			{
				CS_0024_003C_003E8__locals10.DAJ0N4uKWjo = true;
				return "<Item id=\"2539\" auto_start=\"0\"/>" + value;
			}
			if (value.StartsWith("<Item", StringComparison.Ordinal))
			{
				Match[] source = Regex.Matches(value, "\\s+(?<name>[A-Za-z_][\\w.:-]*)\\s*=\\s*(?<quote>[\"'])(?<value>.*?)\\k<quote>", RegexOptions.Singleline).Cast<Match>().ToArray();
				if (!source.Any((Match x) => x.Groups["name"].Value == "id" && x.Groups["value"].Value == "2539"))
				{
					return value;
				}
				CS_0024_003C_003E8__locals10.aEZ0NejD5c3++;
				Match match2 = source.FirstOrDefault((Match x) => x.Groups["name"].Value == "auto_start");
				if (match2 != null)
				{
					Group obj = match2.Groups["value"];
					string text = value.Substring(0, obj.Index);
					string text2 = value;
					int num3 = obj.Index + obj.Length;
					return text + "0" + text2.Substring(num3, text2.Length - num3);
				}
				return value.Insert("<Item".Length, " auto_start=\"0\"");
			}
			return value;
		});
		if (CS_0024_003C_003E8__locals10.aEZ0NejD5c3 != CS_0024_003C_003E8__locals10.lAL0NYl1jH4 || (CS_0024_003C_003E8__locals10.lAL0NYl1jH4 == 0 && !CS_0024_003C_003E8__locals10.DAJ0N4uKWjo))
		{
			throw new InvalidDataException("游玩指南活动条目无法唯一定位。");
		}
		return result;
	}

	private static bool vQ9g0agsybI(XElement P_0)
	{
		string text = (((string?)P_0.Attribute("app")) ?? "").Trim();
		string text2 = (((string?)P_0.Attribute("icon")) ?? "").Split('?', '#')[0];
		if (!text.StartsWith("activityApp://2539/", StringComparison.OrdinalIgnoreCase))
		{
			return text2.Equals("icon2539.swf", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static bool IsPrivateUrl(string? value)
	{
		if (Uri.TryCreate(value, UriKind.Absolute, out Uri result))
		{
			if (Jkgg03t2udn(result) && (IsBlocked(value) || IsConfiguration(value)))
			{
				return Regex.IsMatch(result.Query, "^\\?fileVersion=[0-9]{1,20}_tjguide_[0-9a-f]{32}$");
			}
		}
		return false;
	}

	public static bool IsSharedGuideUrl(string? value)
	{
		if (Uri.TryCreate(value, UriKind.Absolute, out Uri result))
		{
			if (Jkgg03t2udn(result) && (IsBlocked(value) || IsConfiguration(value)))
			{
				return !IsPrivateUrl(value);
			}
		}
		return false;
	}

	private static bool Jkgg03t2udn(Uri P_0)
	{
		if ((P_0.Scheme == "http" || P_0.Scheme == "https") && P_0.Host.Equals("res.17roco.qq.com", StringComparison.OrdinalIgnoreCase) && P_0.UserInfo.Length == 0)
		{
			return P_0.IsDefaultPort;
		}
		return false;
	}

	public static IReadOnlyList<string> CacheUrls(string path, string stamp, string nonce)
	{
		CallbackScope17_0 CS_0024_003C_003E8__locals12 = new CallbackScope17_0();
		CS_0024_003C_003E8__locals12.s1d0NFtWfEX = path;
		CS_0024_003C_003E8__locals12.jMt0N7BFBrf = stamp;
		CS_0024_003C_003E8__locals12.x8F0Nno1FkJ = nonce;
		if ((!IsBlocked(CS_0024_003C_003E8__locals12.s1d0NFtWfEX) && !IsConfiguration(CS_0024_003C_003E8__locals12.s1d0NFtWfEX)) || CS_0024_003C_003E8__locals12.s1d0NFtWfEX != ResourcePath(CS_0024_003C_003E8__locals12.s1d0NFtWfEX) || !Regex.IsMatch(CS_0024_003C_003E8__locals12.jMt0N7BFBrf, "^[0-9]{1,20}$") || !Regex.IsMatch(CS_0024_003C_003E8__locals12.x8F0Nno1FkJ, "^[0-9a-f]{32}$"))
		{
			throw new ArgumentException("游玩指南私有缓存参数无效。");
		}
		return new string[2] { "https://", "http://" }.Select((string scheme) => scheme + "res.17roco.qq.com/" + CS_0024_003C_003E8__locals12.s1d0NFtWfEX + "?fileVersion=" + CS_0024_003C_003E8__locals12.jMt0N7BFBrf + "_tjguide_" + CS_0024_003C_003E8__locals12.x8F0Nno1FkJ).ToArray();
	}

	public static bool IsLegacyPollution(string url, byte[] body)
	{
		if (!IsSharedGuideUrl(url))
		{
			return false;
		}
		string text = ResourcePath(url);
		if (IsBlocked(url))
		{
			if (text.EndsWith(".swf", StringComparison.OrdinalIgnoreCase))
			{
				return body.AsSpan().SequenceEqual(DisabledContent(text));
			}
			return false;
		}
		string text2 = Convert.ToHexString(SHA256.HashData(body));
		if (!text.Equals("plugins/TopIconBar/TopIconBarConfig.xml", StringComparison.OrdinalIgnoreCase))
		{
			return text2 == "BADE3B69D56DA1EF4CEC7985C6072DF3861FFAEAAF3E61946A88C46DC3ED3933";
		}
		return text2 == "95BE115C133DC8F1F7788DA51BC357A6382F9B31BF6F8E4862457F00B584B126";
	}

	static GuideResourcePolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;


namespace MxClient.Core.Chat;

internal static class ChatProfanityFilter
{
	[CompilerGenerated]
	private sealed class CallbackScope2_0
	{
		public string THmHUo8hRkr;

		public CallbackScope2_0()
		{
		}

		static CallbackScope2_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly string[] HZvPrCVXCv;

	private static readonly Regex MJwP5bMBKa;

	internal static bool ymlPcRmggJ(string P_0)
	{
		CallbackScope2_0 CS_0024_003C_003E8__locals2 = new CallbackScope2_0();
		StringBuilder stringBuilder = new StringBuilder(P_0.Length);
		StringBuilder stringBuilder2 = new StringBuilder(P_0.Length);
		string text;
		try
		{
			text = P_0.Normalize(NormalizationForm.FormKC);
		}
		catch (ArgumentException)
		{
			return true;
		}
		foreach (Rune item in text.EnumerateRunes())
		{
			if (Rune.GetUnicodeCategory(item) != UnicodeCategory.Format)
			{
				string value = item.ToString();
				stringBuilder.Append(value);
				if (Rune.IsLetterOrDigit(item))
				{
					stringBuilder2.Append(value);
				}
			}
		}
		CS_0024_003C_003E8__locals2.THmHUo8hRkr = stringBuilder2.ToString();
		if (!HZvPrCVXCv.Any((string term) => CS_0024_003C_003E8__locals2.THmHUo8hRkr.Contains(term, StringComparison.OrdinalIgnoreCase)))
		{
			return MJwP5bMBKa.IsMatch(stringBuilder.ToString());
		}
		return true;
	}

	static ChatProfanityFilter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		HZvPrCVXCv = new string[32]
		{
			"傻逼", "傻屄", "傻比", "傻b", "煞笔", "煞筆", "脑残", "腦殘", "狗杂种", "狗雜種",
			"狗东西", "狗東西", "狗儿子", "狗兒子", "废物东西", "廢物東西", "你是废物", "你是廢物", "操你妈", "操你媽",
			"草你妈", "草你媽", "艹你妈", "艹你媽", "去你妈", "去你媽", "你妈死了", "你媽死了", "死全家", "全家死光",
			"妈的逼", "媽的逼"
		};
		MJwP5bMBKa = new Regex("(?<![a-z0-9])(?:s[\\W_]*b|n[\\W_]*m[\\W_]*s[\\W_]*l|c[\\W_]*n[\\W_]*m|fuck[\\W_]*you|motherfucker|asshole)(?![a-z0-9])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
	}
}

using System;
using System.Globalization;
using System.Linq;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Chat;

internal static class ChatPrivacyPolicy
{

	public static bool U0WHnEEnny5(byte P_0)
	{
		bool result;
		if (P_0 != 3 && P_0 != 17)
		{
			if (P_0 != 21)
			{
				result = false;
				goto IL_000d;
			}
		}
		result = true;
		goto IL_000d;
		IL_000d:
		return result;
	}

	public static bool r15HnuSX9Gd(uint P_0, uint P_1)
	{
		if (P_0 != 0 && P_1 >= 10000)
		{
			return P_1 != P_0;
		}
		return false;
	}

	public static string RQJHnKnlQY7(uint P_0)
	{
		string text = P_0.ToString(CultureInfo.InvariantCulture);
		if (text.Length > 4)
		{
			int num2;
			int length;
			if (text.Length <= 6)
			{
				string text2 = text.Substring(0, 1);
				length = text.Length;
				num2 = length - 1;
				return text2 + "***" + text.Substring(num2, length - num2);
			}
			string text3 = text.Substring(0, 3);
			num2 = text.Length;
			length = num2 - 3;
			return text3 + "****" + text.Substring(length, num2 - length);
		}
		if (text.Length > 1)
		{
			return text.Substring(0, 1) + "***";
		}
		return "***";
	}

	public static string? hXeHnPchgg2(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(Math.Min(P_0.Length, 200));
		int num = 0;
		bool flag = false;
		foreach (Rune item in P_0.EnumerateRunes())
		{
			if (!Rune.IsWhiteSpace(item))
			{
				if (!Rune.IsControl(item))
				{
					if (flag)
					{
						stringBuilder.Append(' ');
						flag = false;
					}
					if (++num > 100)
					{
						break;
					}
					stringBuilder.Append(item);
				}
			}
			else
			{
				flag = stringBuilder.Length > 0;
			}
		}
		string text = stringBuilder.ToString().Trim();
		if (text.Length != 0)
		{
			return text;
		}
		return null;
	}

	public static int l0RHnG7P1TF(string? P_0)
	{
		if (!string.IsNullOrEmpty(P_0))
		{
			return P_0.EnumerateRunes().Count();
		}
		return 0;
	}

	static ChatPrivacyPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

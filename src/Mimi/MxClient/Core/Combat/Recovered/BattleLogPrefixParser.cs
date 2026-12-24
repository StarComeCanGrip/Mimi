using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class BattleLogPrefixParser
{

	public static (string, string) XCXOjoykRX(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return ("", "");
		}
		int num2 = P_0.LastIndexOf("]  ", StringComparison.Ordinal);
		if (num2 >= 0)
		{
			string item = P_0.Substring(0, num2 + 3);
			string text = P_0;
			int num3 = num2 + 3;
			return (item, text.Substring(num3, text.Length - num3));
		}
		num2 = P_0.LastIndexOf("] ", StringComparison.Ordinal);
		if (num2 >= 0)
		{
			string item2 = P_0.Substring(0, num2 + 2);
			string text = P_0;
			int num3 = num2 + 2;
			return (item2, text.Substring(num3, text.Length - num3));
		}
		num2 = P_0.LastIndexOf("  ", StringComparison.Ordinal);
		if (num2 >= 0)
		{
			string item3 = P_0.Substring(0, num2 + 2);
			string text = P_0;
			int num3 = num2 + 2;
			return (item3, text.Substring(num3, text.Length - num3));
		}
		return ("", P_0);
	}

	public static (string, string) atwOZ8LDmc(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return ("", "");
		}
		char c = P_0[0];
		if ((c == '♀' || c == '♂') ? true : false)
		{
			int i;
			for (i = 1; i < P_0.Length && P_0[i] == ' '; i++)
			{
			}
			string item = P_0.Substring(0, i);
			int num2 = i;
			return (item, P_0.Substring(num2, P_0.Length - num2));
		}
		return ("", P_0);
	}

	static BattleLogPrefixParser()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

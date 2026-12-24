using System;
using System.Globalization;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class TargetSpec
{
	public static int Parse(string? text, int maxHp)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			string text2 = text.Trim();
			bool flag = text2.EndsWith("%", StringComparison.Ordinal);
			if (flag)
			{
				string text3 = text2;
				text2 = text3.Substring(0, text3.Length - 1).Trim();
			}
			if (text2.Length == 0)
			{
				return -1;
			}
			if (!double.TryParse(text2, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				return -1;
			}
			if (!double.IsFinite(result))
			{
				return -1;
			}
			if (!(result < 0.0))
			{
				if (flag)
				{
					if (maxHp <= 0)
					{
						return -1;
					}
					return (int)Math.Round((double)maxHp * (Math.Min(result, 100.0) / 100.0));
				}
				if (!(Math.Round(result) <= 2147483647.0))
				{
					return -1;
				}
				return (int)Math.Round(result);
			}
			return -1;
		}
		return -1;
	}

	public static string Describe(int value, int maxHp)
	{
		if (maxHp <= 0)
		{
			return value.ToString(CultureInfo.InvariantCulture);
		}
		return value + "／" + maxHp + "（" + ((double)value * 100.0 / (double)maxHp).ToString("0.#", CultureInfo.InvariantCulture) + "%）";
	}

	static TargetSpec()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

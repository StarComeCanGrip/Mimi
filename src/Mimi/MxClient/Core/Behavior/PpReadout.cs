using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class PpReadout
{

	public static (int Cur, int Max) Parse(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return (Cur: 0, Max: 0);
		}
		string text2 = text.Trim();
		int num = text2.IndexOf('/');
		if (num >= 0)
		{
			int result;
			int item = (int.TryParse(text2.AsSpan(0, num), out result) ? result : 0);
			int result2;
			int item2 = (int.TryParse(text2.AsSpan(num + 1), out result2) ? result2 : 0);
			return (Cur: item, Max: item2);
		}
		int result3;
		return (Cur: int.TryParse(text2, out result3) ? result3 : 0, Max: 0);
	}

	public static PpLevel Classify(string? text)
	{
		var (num2, num3) = Parse(text);
		if (num3 <= 0)
		{
			if (num2 <= 0)
			{
				return PpLevel.Unknown;
			}
			return PpLevel.Full;
		}
		if (num2 > 0)
		{
			if (num2 < num3)
			{
				return PpLevel.Low;
			}
			return PpLevel.Full;
		}
		return PpLevel.Empty;
	}

	public static string Describe(string? text)
	{
		switch (Classify(text))
		{
		case PpLevel.Low:
			return "PP 偏低";
		case PpLevel.Empty:
			return "PP 耗尽";
		default:
			return "无 PP 数据";
		case PpLevel.Full:
			return "PP 充足";
		}
	}

	static PpReadout()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

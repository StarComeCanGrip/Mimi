using System;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class RoutineThrottle
{

	public static bool IsBusyMessage(string? message)
	{
		if (!string.IsNullOrEmpty(message))
		{
			if (!message.Contains("频繁") && !message.Contains("1个小时"))
			{
				return message.Contains("稍后再");
			}
			return true;
		}
		return false;
	}

	public static int DelayFor(int attempt, string? message)
	{
		int num2 = ParseSuggestedSeconds(message);
		if (num2 > 0)
		{
			return Math.Min(num2, 3600) * 1000;
		}
		int result;
		if (attempt == 0)
		{
			result = 15000;
		}
		else
		{
			result = ((attempt == 1) ? 45000 : 120000);
		}
		return result;
	}

	public static int ParseSuggestedSeconds(string? message)
	{
		if (string.IsNullOrEmpty(message))
		{
			return 0;
		}
		Match match = Regex.Match(message, "(\\d+)\\s*(秒|s|S)");
		if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
		{
			return result;
		}
		match = Regex.Match(message, "(\\d+)\\s*分钟");
		if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result2))
		{
			match = Regex.Match(message, "(\\d+)\\s*个?小时");
			if (match.Success)
			{
				if (int.TryParse(match.Groups[1].Value, out var result3))
				{
					return result3 * 3600;
				}
			}
			return 0;
		}
		return result2 * 60;
	}

	static RoutineThrottle()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

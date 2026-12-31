using System;
using System.Text.RegularExpressions;

namespace MxClient.Core.Combat;

public static partial class ControlGuard
{
	private const string ChineseDigits = "一二三四五六七八九十";
	private static readonly Regex NumericTurns = new Regex("([0-9]+)\\s*回合", RegexOptions.Compiled);
	private static readonly Regex ExplicitGuard = new Regex("(?<turns>[0-9]{1,2}|[一二三四五六七八九十])\\s*回合(?:(?:内|中)[，、]?)?\\s*(?:自身|自己)?\\s*(?:免疫(?:所有)?(?:异常(?:状态)?|控制(?:类?异常)?)|不会被控制|获得防控)|(?:免疫(?:所有)?(?:异常(?:状态)?|控制(?:类?异常)?)|不会被控制|获得防控)(?:(?:及|与|和|、)负面(?:强化)?)?(?:(?:并)?召唤[^，。；、：]{1,18}?(?:均持续|持续)|[，,]?(?:均持续|持续))?\\s*(?<turns>[0-9]{1,2}|[一二三四五六七八九十])\\s*回合", RegexOptions.Compiled);
	private static readonly Regex ConditionalPrefix = new Regex("若|如果|则|几率|概率|先手时|后手时|成功时|失败时|首回合|次回合|末回合|后续回合|短暂|暂时|短时间|对手(?:可|会)?$|使对手|忽视对手", RegexOptions.Compiled);
	private static readonly char[] ClauseSeparators = { '。', '！', '；', ';', '：', ':', '\n' };

	public static int SpecifiedTurns(string? description)
	{
		if (string.IsNullOrEmpty(description) || !(description.Contains("免疫") || description.Contains("防控") || description.Contains("不会被控制"))) return 0;
		int duration = 0;
		foreach (Match match in ExplicitGuard.Matches(description))
		{
			int start = description.LastIndexOfAny(ClauseSeparators, match.Index) + 1;
			if (ConditionalPrefix.IsMatch(description.AsSpan(start, match.Index - start))) continue;
			string value = match.Groups["turns"].Value;
			int turns = int.TryParse(value, out int parsed) ? parsed : ChineseDigits.IndexOf(value, StringComparison.Ordinal) + 1;
			if (turns is < 1 or > 12) continue;
			if (duration != 0 && duration != turns) return 0;
			duration = turns;
		}
		return duration;
	}

	public static bool IsControlSkill(string? description) => description != null && description.Contains("免疫异常") && description.Contains("回合");

	public static int ParseTurns(string? description, int fallback = 5)
	{
		if (string.IsNullOrEmpty(description)) return fallback;
		var match = NumericTurns.Match(description);
		if (match.Success && int.TryParse(match.Groups[1].Value, out int turns) && turns is >= 1 and <= 12) return turns;
		for (int index = 0; index < ChineseDigits.Length; index++)
		{
			if (description.Contains(ChineseDigits[index] + "回合")) return index + 1;
		}
		return fallback;
	}
}

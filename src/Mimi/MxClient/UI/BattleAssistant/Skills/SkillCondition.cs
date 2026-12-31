using System;
using System.Drawing;

namespace MxClient.UI.BattleAssistant;

internal static class SkillCondition
{
	private const string Met = "✓ ";
	private const string Unmet = "○ ";

	internal static string Line(bool met, string effect) => (met ? Met : Unmet) + effect;

	internal static Color TextColor(string line)
	{
		if (line.StartsWith("★ ", StringComparison.Ordinal)) return Color.FromArgb(255, 202, 65);
		if (line.StartsWith(Met, StringComparison.Ordinal)) return Color.FromArgb(95, 248, 153);
		if (line.StartsWith(Unmet, StringComparison.Ordinal)) return Color.FromArgb(161, 179, 199);
		return Color.Empty;
	}
}

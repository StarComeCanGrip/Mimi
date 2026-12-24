using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;

namespace MxClient.UI.Rendering;

internal static class BattleReportLineMetrics
{
	internal static float ClampReportScale(float scale) => float.IsFinite(scale) ? Math.Clamp(scale, 6f, 18f) : 10.5f;
	internal static float CalculateReportTextScale(float baseScale, float availableWidth, float requestedWidth) => baseScale * Math.Min(1f, Math.Max(1f, requestedWidth) / Math.Max(1f, availableWidth));
	internal static int MapTextIndex(int index, int startIndex, int offset, int textLength) => Math.Clamp(index >= startIndex ? index - startIndex + offset : 0, 0, Math.Max(0, textLength));

	internal static int ClampReportHeight(int desiredHeight, int availableHeight, int minimumHeight, int topInset, int bottomInset)
	{
		int maximumHeight = Math.Max(0, availableHeight - Math.Max(0, topInset) - Math.Max(0, bottomInset));
		return Math.Clamp(desiredHeight, Math.Min(Math.Max(0, minimumHeight), maximumHeight), maximumHeight);
	}

	internal static RecoveredFlagsEnum GetResizeEdge(Point pointer, Size clientSize, int edgeSize)
	{
		if (pointer.X < 0 || pointer.Y < 0 || pointer.X >= clientSize.Width || pointer.Y >= clientSize.Height) return (RecoveredFlagsEnum)0;
		int thickness = Math.Max(1, edgeSize);
		RecoveredFlagsEnum edge = 0;
		if (pointer.X < thickness) edge |= (RecoveredFlagsEnum)1;
		else if (pointer.X >= clientSize.Width - thickness) edge |= (RecoveredFlagsEnum)2;
		if (pointer.Y < thickness) edge |= (RecoveredFlagsEnum)4;
		else if (pointer.Y >= clientSize.Height - thickness) edge |= (RecoveredFlagsEnum)8;
		return edge;
	}

	internal static Rectangle MoveResizeBounds(Rectangle bounds, Point delta, RecoveredFlagsEnum edge, Size minimumSize)
	{
		int left = bounds.Left, top = bounds.Top, right = bounds.Right, bottom = bounds.Bottom;
		int minWidth = Math.Max(1, minimumSize.Width), minHeight = Math.Max(1, minimumSize.Height);
		if ((edge & (RecoveredFlagsEnum)1) == 0)
		{
			if ((edge & (RecoveredFlagsEnum)2) != 0) right = Math.Max(right + delta.X, left + minWidth);
		}
		else left = Math.Min(left + delta.X, right - minWidth);
		if ((edge & (RecoveredFlagsEnum)4) != 0) top = Math.Min(top + delta.Y, bottom - minHeight);
		else if ((edge & (RecoveredFlagsEnum)8) != 0) bottom = Math.Max(bottom + delta.Y, top + minHeight);
		return Rectangle.FromLTRB(left, top, right, bottom);
	}

	internal static bool IsBattleActionLine(string line)
	{
		return (line.StartsWith("我方", StringComparison.Ordinal) || line.StartsWith("对方", StringComparison.Ordinal)) &&
			(line.Contains("先手使用", StringComparison.Ordinal) || line.Contains("后手使用", StringComparison.Ordinal) ||
			 line.Contains("先手发动", StringComparison.Ordinal) || line.Contains("后手发动", StringComparison.Ordinal));
	}

	internal static bool IsBattleActionOrSwitchLine(string line) => IsBattleActionLine(line) || line.Contains("切换为", StringComparison.Ordinal);

	internal static IEnumerable<(int Index, int Length)> FindImplicitSettlementRanges(string text)
	{
		string[] patterns =
		[
			"带出技能“[^”]*”第(?<number>[0-9]+)回合",
			"(?:段|回合|”)×(?<number>[0-9]+) 段",
			"技能“[^”]*”(?:先手|后手)?(?:防控)?触发第(?<number>[0-9]+)次隐式结算",
			"带出技能“[^”]*”延迟结算（第(?<number>[0-9]+)次发动）"
		];
		foreach (string pattern in patterns)
			foreach (Match match in Regex.Matches(text, pattern, RegexOptions.CultureInvariant))
			{
				Group number = match.Groups["number"];
				yield return (number.Index, number.Length);
			}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class MarkTipParser
{
	public const string AllyLabel = "厄影队友";

	public const string AllyPrefix = "厄影队友：";

	public const string ShortAllyPrefix = "厄影[";

	public const string DeadSuffix = "（已阵亡）";

	public const string GhostPrefix = "幽魂[";

	public const string DeadGhostSuffix = "（幽魂阵亡）";

	public static (string Clean, (int Start, int Length)[] Strikes) Parse(string? raw)
	{
		if (!string.IsNullOrEmpty(raw))
		{
			if (!raw.Contains("（已阵亡）", StringComparison.Ordinal) && !raw.Contains("（幽魂阵亡）", StringComparison.Ordinal))
			{
				return (Clean: raw, Strikes: Array.Empty<(int, int)>());
			}
			(int, int, int, int)[] array = FVGHvZAXnS8(raw);
			if (array.Length == 0)
			{
				return (Clean: raw, Strikes: Array.Empty<(int, int)>());
			}
			StringBuilder stringBuilder = new StringBuilder(raw.Length);
			List<(int, int)> list = new List<(int, int)>(array.Length);
			int num = 0;
			(int, int, int, int)[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				var (num2, num3, num4, num5) = array2[i];
				stringBuilder.Append(raw, num, num2 - num);
				int length = stringBuilder.Length;
				stringBuilder.Append(raw, num2, num3);
				list.Add((length, num3));
				int num6 = num2 + num3;
				stringBuilder.Append(raw, num6, num4 - num6);
				num = num4 + num5;
			}
			stringBuilder.Append(raw, num, raw.Length - num);
			return (Clean: stringBuilder.ToString(), Strikes: list.ToArray());
		}
		return (Clean: raw ?? "", Strikes: Array.Empty<(int, int)>());
	}

	private static (int, int, int, int)[] FVGHvZAXnS8(string P_0)
	{
		List<(int, int, int, int)> list = new List<(int, int, int, int)>();
		int num = 0;
		while (num < P_0.Length)
		{
			int num2 = P_0.IndexOf('\n', num);
			int num3 = ((num2 < 0) ? P_0.Length : num2);
			int num4 = num3;
			int num5 = P_0.IndexOf("（幽魂阵亡）", num, num4 - num, StringComparison.Ordinal);
			if (num5 >= 0)
			{
				int count = num5 - num + 1;
				int num6 = num5 + "（幽魂阵亡）".Length;
				bool flag = num6 < num4 && P_0[num6] == ']';
				int num7 = (flag ? P_0.LastIndexOf("幽魂[", num5, count, StringComparison.Ordinal) : Math.Max(P_0.LastIndexOf("幽魂:", num5, count, StringComparison.Ordinal), P_0.LastIndexOf("幽魂：", num5, count, StringComparison.Ordinal)));
				int num8 = num7 + "幽魂[".Length;
				if (num7 >= 0 && num8 < num5 && (!flag || P_0.IndexOf(']', num8, num5 - num8) < 0))
				{
					list.Add((num8, num5 - num8, num5, "（幽魂阵亡）".Length));
				}
			}
			int i;
			for (i = num; i < num4 && char.IsWhiteSpace(P_0[i]); i++)
			{
			}
			int num9 = P_0.IndexOf("厄影队友", i, num4 - i, StringComparison.Ordinal);
			int length = "厄影队友".Length;
			string[] array = new string[3] { "厄影[", "厄影：", "厄影:" };
			foreach (string text in array)
			{
				int num10 = P_0.IndexOf(text, i, num4 - i, StringComparison.Ordinal);
				if (num10 >= 0 && (num9 < 0 || num10 < num9))
				{
					num9 = num10;
					length = text.Length;
				}
			}
			if (num9 >= 0)
			{
				int k;
				for (k = num9 + length; k < num4 && char.IsWhiteSpace(P_0[k]); k++)
				{
				}
				bool flag2 = k < num4;
				if (flag2)
				{
					char c = P_0[k];
					bool flag3 = ((c == ':' || c == '：') ? true : false);
					flag2 = flag3;
				}
				if (flag2)
				{
					k++;
				}
				bool flag4 = P_0[num9 + length - 1] == '[';
				int num11 = P_0.IndexOf(flag4 ? ']' : '·', k, num4 - k);
				if (num11 < 0)
				{
					int num12 = (flag4 ? k : num4);
					num11 = num12;
				}
				for (int l = k; l <= num11; l++)
				{
					flag2 = l < num11;
					if (flag2)
					{
						char c = P_0[l];
						bool flag3 = ((c == ',' || c == '、' || c == '，') ? true : false);
						flag2 = !flag3;
					}
					if (flag2)
					{
						continue;
					}
					int m = k;
					int num13;
					for (num13 = l; m < num13 && char.IsWhiteSpace(P_0[m]); m++)
					{
					}
					while (num13 > m && char.IsWhiteSpace(P_0[num13 - 1]))
					{
						num13--;
					}
					if (P_0.AsSpan(m, num13 - m).EndsWith("（已阵亡）", StringComparison.Ordinal))
					{
						int num14 = num13 - "（已阵亡）".Length;
						while (num14 > m && char.IsWhiteSpace(P_0[num14 - 1]))
						{
							num14--;
						}
						if (num14 > m)
						{
							list.Add((m, num14 - m, num13 - "（已阵亡）".Length, "（已阵亡）".Length));
						}
					}
					k = l + 1;
				}
			}
			if (num2 < 0)
			{
				break;
			}
			num = num2 + 1;
		}
		return list.OrderBy<(int, int, int, int), int>(((int NameStart, int NameLength, int SuffixStart, int SuffixLength) range) => range.NameStart).ToArray();
	}

	static MarkTipParser()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

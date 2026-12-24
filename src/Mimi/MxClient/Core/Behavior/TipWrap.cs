using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class TipWrap
{
	public const int DefaultUnits = 48;

	public static string Wrap(string? text, int maxUnits = 48)
	{
		if (!string.IsNullOrEmpty(text))
		{
			if (maxUnits < 2)
			{
				maxUnits = 2;
			}
			StringBuilder stringBuilder = new StringBuilder(text.Length + 16);
			bool flag = true;
			string[] array = text.Replace("\r\n", "\n").Split('\n');
			foreach (string obj in array)
			{
				if (!flag)
				{
					stringBuilder.Append('\n');
				}
				flag = false;
				int num2 = 0;
				string text2 = obj;
				foreach (char c in text2)
				{
					int num3 = ((c <= '\u007f') ? 1 : 2);
					if (num2 > 0 && num2 + num3 > maxUnits && "，。、；：！？）》」』”’,.;:!?)".IndexOf(c) < 0)
					{
						stringBuilder.Append('\n');
						num2 = 0;
					}
					stringBuilder.Append(c);
					num2 += num3;
				}
			}
			return stringBuilder.ToString();
		}
		return text ?? "";
	}

	static TipWrap()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

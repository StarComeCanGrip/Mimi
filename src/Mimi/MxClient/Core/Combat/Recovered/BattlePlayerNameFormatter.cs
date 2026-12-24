using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class BattlePlayerNameFormatter
{
	internal static string Format(bool mine, string? name, uint uin, string? rank)
	{
		object obj = name?.Replace('\r', ' ').Replace('\n', ' ').Trim();
		if (obj == null)
		{
			obj = "";
		}
		name = (string)obj;
		object obj2 = rank?.Trim();
		rank = (string)obj2;
		if (name.Length == 0 && uin == 0)
		{
			return "";
		}
		object obj3 = ((!mine) ? "对方:" : "我方:");
		string text = (string)obj3;
		if (!string.IsNullOrEmpty(rank))
		{
			return text + ((name.Length > 0) ? name : uin.ToString()) + "(" + rank + ")";
		}
		if (name.Length != 0)
		{
			return text + name + ((uin == 0) ? "" : ("(" + uin + ")"));
		}
		return text + uin;
	}

	static BattlePlayerNameFormatter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

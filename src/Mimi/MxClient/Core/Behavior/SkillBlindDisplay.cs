using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Behavior;

public static class SkillBlindDisplay
{

	internal static (int, int) UjdHjwXlGHG(uint P_0, int P_1, int P_2)
	{
		if (!SkillBlindImmunityCatalog.ncAHrusO56c(P_0))
		{
			return (Math.Max(0, P_1), Math.Max(0, P_2));
		}
		return default((int, int));
	}

	public static string Suffix(int remaining)
	{
		return Suffix(remaining, SkillBlindKind.Uses);
	}

	public static string Suffix(int remaining, SkillBlindKind kind)
	{
		if (remaining > 0)
		{
			if (kind != SkillBlindKind.Rounds)
			{
				return $"({remaining})";
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
			defaultInterpolatedStringHandler.AppendLiteral("(");
			defaultInterpolatedStringHandler.AppendFormatted(remaining);
			defaultInterpolatedStringHandler.AppendLiteral("回合)");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return "";
	}

	public static string Tip(int remaining)
	{
		return Tip(remaining, SkillBlindKind.Uses);
	}

	public static string Tip(int remaining, SkillBlindKind kind)
	{
		if (remaining > 0)
		{
			if (kind != SkillBlindKind.Rounds)
			{
				return $"抓瞎剩余次数：{remaining}（双方换下均保留。主动、带出连段或触发隐式结算各消耗一次，条件必中时也消耗）";
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 1);
			defaultInterpolatedStringHandler.AppendLiteral("抓瞎剩余");
			defaultInterpolatedStringHandler.AppendFormatted(remaining);
			defaultInterpolatedStringHandler.AppendLiteral("回合（每回合初减1，到0或任一方换下时解除）");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return "";
	}

	public static string Tip(int remainingUses, int remainingRounds)
	{
		string text = Tip(remainingUses);
		string text2 = Tip(remainingRounds, SkillBlindKind.Rounds);
		if (text.Length != 0)
		{
			if (text2.Length != 0)
			{
				return text + "\n" + text2;
			}
			return text;
		}
		return text2;
	}

	static SkillBlindDisplay()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

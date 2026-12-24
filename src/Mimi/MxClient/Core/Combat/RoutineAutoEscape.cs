using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class RoutineAutoEscape
{
	public const int SilentMs = 4000;

	public static bool IsPlayerBattle(byte combatType)
	{
		if (combatType != 3 && combatType != 17 && combatType != 21)
		{
			return false;
		}
		return true;
	}

	public static bool MayEscape(bool currentBattleByRoutine, byte combatType)
	{
		bool flag = currentBattleByRoutine;
		if (flag)
		{
			bool flag2 = (uint)(combatType - 1) <= 1u;
			flag = flag2;
		}
		return flag;
	}

	public static string Why(bool currentBattleByRoutine, byte combatType)
	{
		if (!MayEscape(currentBattleByRoutine, combatType))
		{
			if (currentBattleByRoutine)
			{
				if (IsPlayerBattle(combatType))
				{
					return $"玩家对战（combatType={combatType}），不自动逃";
				}
				return $"类型未知（combatType={combatType}），不自动逃";
			}
			return $"这场不是例程开的（combatType={combatType}）";
		}
		return "";
	}

	static RoutineAutoEscape()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

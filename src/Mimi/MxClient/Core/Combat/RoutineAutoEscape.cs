namespace MxClient.Core.Combat;

public static class RoutineAutoEscape
{
	public const int SilentMs = 4000;

	public static bool IsPlayerBattle(byte combatType) => combatType is 3 or 17 or 21;

	public static bool MayEscape(bool currentBattleByRoutine, byte combatType) => currentBattleByRoutine && combatType is 1 or 2;

	public static string Why(bool currentBattleByRoutine, byte combatType)
	{
		if (!currentBattleByRoutine) return $"这场不是例程开的（combatType={combatType}）";
		if (MayEscape(currentBattleByRoutine, combatType)) return "";
		return IsPlayerBattle(combatType) ? $"玩家对战（combatType={combatType}），不自动逃" : $"类型未知（combatType={combatType}），不自动逃";
	}
}

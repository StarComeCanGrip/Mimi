using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class RecoveryPolicy
{
	public enum MatchRecovery
	{
		None,
		PerPet,
		VipTeam
	}

	public enum HospitalStep
	{
		InBattle,
		NoScene,
		Jump,
		Heal
	}

	public const ushort HospitalScene = 57;

	public const int AutoRecoverDelayMs = 1500;

	public const int AutoRecoverMaxAgeMs = 10000;

	public static bool IsWildBattle(byte combatType, uint rivalUin)
	{
		if (combatType != 2)
		{
			if (rivalUin >= 800000)
			{
				return rivalUin <= 1048575;
			}
			return false;
		}
		return true;
	}

	public static bool ShouldAutoRecover(bool enabled, bool inBattle, bool wild, bool alreadyDone, long endedAt, long now, int delayMs = 1500, int maxAgeMs = 10000, bool includePvp = false)
	{
		if (enabled && !inBattle && (wild || includePvp) && !alreadyDone && endedAt != 0 && now - endedAt >= delayMs)
		{
			return now - endedAt <= maxAgeMs;
		}
		return false;
	}

	public static bool IsLadderOrFree(byte combatType, uint rival, bool byRoutine)
	{
		bool flag = !byRoutine && rival >= 10000000;
		if (flag)
		{
			bool flag2 = ((combatType == 3 || combatType == 17) ? true : false);
			flag = flag2;
		}
		return flag;
	}

	public static MatchRecovery PlanMatchRecovery(byte combatType, uint rival, bool byRoutine, int realVip, bool imitateVip)
	{
		bool flag = byRoutine || rival < 10000000;
		if (!flag)
		{
			if (combatType == 3 || combatType == 17 || combatType == 21)
			{
			}
			bool flag2 = false;
			flag = !flag2;
		}
		if (flag)
		{
			return MatchRecovery.None;
		}
		if (realVip != 0)
		{
			if (realVip == 1)
			{
				return MatchRecovery.VipTeam;
			}
		}
		else if (imitateVip)
		{
			return MatchRecovery.PerPet;
		}
		return MatchRecovery.None;
	}

	public static HospitalStep PlanHospital(bool inBattle, bool sceneReady, ushort scene, ushort hospital = 57)
	{
		if (!inBattle)
		{
			if (sceneReady && scene != 0)
			{
				if (scene != hospital)
				{
					return HospitalStep.Jump;
				}
				return HospitalStep.Heal;
			}
			return HospitalStep.NoScene;
		}
		return HospitalStep.InBattle;
	}

	static RecoveryPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

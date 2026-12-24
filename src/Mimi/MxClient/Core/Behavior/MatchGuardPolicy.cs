using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class MatchGuardPolicy
{
	public static bool ShouldReport(long now, long requested, long handled, long replied, long closed, bool inBattle, bool routine, bool replaying)
	{
		if (!inBattle && !routine && !replaying && requested > 0 && requested != handled && replied < requested && closed < requested && now >= requested)
		{
			return now - requested >= 5000;
		}
		return false;
	}

	static MatchGuardPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

using System.Linq;

namespace MxClient.Core.Combat;

// Re-evaluate at the moment of impact. Immunity and damage reduction are separate checks.
internal enum HitRule { Normal, GuaranteedEffects, Guaranteed }

internal static class BattleAccuracy
{
	internal static HitRule Rule(uint skill, SpiritState source, SpiritState target, int field) => skill switch
	{
		2208 => HitRule.Guaranteed,
		2591 when source.Hp < target.Hp => HitRule.Guaranteed,
		2592 when field != 18 => HitRule.Guaranteed,
		3456 when source.Stages.Any(x => x != 0) || target.Stages.Any(x => x != 0) => HitRule.Guaranteed,
		1401 or 2398 or 2592 => HitRule.GuaranteedEffects,
		_ => HitRule.Normal
	};

	internal static bool Lands(HitRule rule, bool guaranteedPart, bool dodge, bool miss) =>
		rule == HitRule.Guaranteed || rule == HitRule.GuaranteedEffects && guaranteedPart || !dodge && !miss;
}

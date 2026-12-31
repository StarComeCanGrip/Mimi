namespace MxClient.Core.Combat.Recovered;

internal static partial class ImplicitContinuationCatalog
{
	internal static Window[] Windows(uint skill) => skill switch
	{
		500 =>
		[
			new("temporary-dual-defense", 5, ActivationCondition.DemonShieldDefense, TargetBound: false, MissApplies: true, EmptyStart: true)
		],
		1097 => [new("guard", 5, TargetBound: false, EmptyStart: true, GuardReceipt: true)],
		1148 or 2008 => [new("weakness", GetWeaknessDuration(skill), ActivationCondition.Always)],
		1247 or 1405 or 1415 or 1640 or 1646 => [new("weakness", GetWeaknessDuration(skill), ActivationCondition.Unresolved)],
		1252 => [new("weakness", 2, TargetActionReceipt: true)],
		1400 => [new("weakness", GetWeaknessDuration(skill), EmptyStart: true)],
		1409 => [new("weakness", 3, ActivationCondition.GodTarget)],
		1426 =>
		[
			new("weakness", 3, EmptyStart: true, TargetActionReceipt: true),
			new("self-weakness", 3, TargetBound: false, EmptyStart: true)
		],
		1437 => [new("weakness", 2), new("shield-and-guard", 2, TargetBound: false)],
		1438 => [new("weakness", 3, TargetActionReceipt: true)],
		1455 => [new("weakness", GetWeaknessDuration(skill), TargetActionReceipt: true)],
		1513 => [new("weakness-and-switch-lock", 4, EmptyStart: true)],
		1565 => [new("feather-dust", 1, TargetBound: false, EmptyStart: true)],
		1593 =>
		[
			new("guard", 4, ActivationCondition.OwnGuard, TargetBound: false, EmptyStart: true, GuardReceipt: true)
		],
		1596 => [new("tsunami-guard", 1, ActivationCondition.Always, TargetBound: false, MissApplies: true)],
		1650 => [new("flame-shadow", 2, TargetBound: false)],
		1661 => [new("evasion", 1, ActivationCondition.Always, TargetBound: false, EmptyStart: true)],
		1674 => [new("weakness", 3, ActivationCondition.BloodMoon)],
		1734 => [new("armor-shield", 3, ActivationCondition.ArmorShieldOpening, TargetBound: false)],
		1749 => [new("damage-cap", 4, TargetBound: false, IncomingDamageReceipt: true)],
		1757 => [new("induce-repeat", 2)],
		1758 => [new("evasion", 1, TargetBound: false)],
		1762 =>
		[
			new("weakness", 1, ActivationCondition.Rose, MissApplies: true, TargetActionReceipt: true)
		],
		1791 => [new("weakness", 3), new("shield", 3, TargetBound: false)],
		1842 or 2437 => [new("extra-pp", 3, ActivationCondition.ExtraPp)],
		1880 => [new("grass-spirit-dodge", 1, TargetBound: false, EmptyStart: true)],
		1933 => [new("weakness", 3, ActivationCondition.Lightning)],
		2035 =>
		[
			new("power-damage-immunity", 2, ActivationCondition.Always, TargetBound: false),
			new("extra-pp", 3, ActivationCondition.PurpleBarrierExtraPp, MissApplies: true)
		],
		2105 => [new("power-damage-reduction", 1, ActivationCondition.DawnFlowOpening, TargetBound: false)],
		2134 => [new("self-recovery", 4, TargetBound: false)],
		2136 => [new("healing-reduction", 2, ActivationCondition.Rate70, HealingReceipt: true)],
		2137 => [new("survival-expiry", 1, ActivationCondition.Always, TargetBound: false)],
		2152 => [new("healing-reduction", 5, ActivationCondition.Always, HealingReceipt: true, MissApplies: true)],
		2269 =>
		[
			new("delayed-mark-detonation", 4, ActivationCondition.Always, TargetBound: false, Kind: BroadcastContinuationKind.DelayedSettlement)
		],
		2398 => [new("evasion", 1, TargetBound: false), new("extra-pp", 3, ActivationCondition.ExtraPp, MissApplies: true)],
		2436 => [new("healing-reduction", 4, HealingReceipt: true)],
		2502 => [new("healing-reduction", 3, ActivationCondition.NegativeImmune)],
		2528 =>
		[
			new("same-type-trigger", 6, ActivationCondition.OwnGuard, TargetBound: false, Kind: BroadcastContinuationKind.ConditionalSettlement)
		],
		2565 =>
		[
			new("target-defense", 5, MissApplies: true),
			new("fear-refund", 1, ActivationCondition.FearImmuneRefund, TargetBound: false)
		],
		2591 => [new("self-stage-lock", 3, ActivationCondition.OwnStageLock, TargetBound: false)],
		2302 => [new("weakness", 3, EmptyStart: true)],
		2600 => [new("weakness", GetWeaknessDuration(skill), ActivationCondition.FreezeImmune, TargetActionReceipt: true)],
		2622 => [new("a101-overdrive", 4, ActivationCondition.A101Overdrive, TargetBound: false)],
		2623 or 3047 => [new("extra-pp", 4, ActivationCondition.ExtraPp)],
		2625 =>
		[
			new("healing-reduction", 3, ActivationCondition.ShirleyFogReduction),
			new("weakness", 3, ActivationCondition.ShirleyFogWeakness)
		],
		2647 =>
		[
			new("guard", 3, ActivationCondition.OwnGuard, TargetBound: false, GuardReceipt: true, MinimumTurns: 4)
		],
		2673 => [new("fire-power-boost", 5, ActivationCondition.FirePowerBoost, TargetBound: false)],
		2674 => [new("fire-double-pp", 4, ActivationCondition.FirePpPair)],
		2675 => [new("weakness", 1, ActivationCondition.FireWeakening, MissApplies: true)],
		2682 or 3044 => [new("guard", 6, ActivationCondition.OwnGuard, TargetBound: false, GuardReceipt: true)],
		2684 => [new("healing-reduction", 3, ActivationCondition.HealingDrops25, HealingReceipt: true)],
		2711 => [new("healing-reduction", 3, ActivationCondition.NoPriorDamageReduction, HealingReceipt: true)],
		2903 => [new("weakness", 2, ActivationCondition.MagicAboveTwo)],
		2939 => [new("power-damage-boost", 6, ActivationCondition.Always, TargetBound: false)],
		2941 => [new("resisted-healing-reduction", 3, ActivationCondition.ResistedPower)],
		2963 => [new("weakness", GetWeaknessDuration(skill), ActivationCondition.FreezeImmune)],
		2970 =>
		[
			new("guard", GuardDuration(skill), TargetBound: false, EmptyStart: true, GuardReceipt: true),
			new("extra-pp", 4, ActivationCondition.RhythmExtraPp)
		],
		3198 =>
		[
			new("potion-healing-reduction", 3, ActivationCondition.PotionHealingReduction, EmptyStart: true),
			new("potion-healing-reduction", 3, ActivationCondition.PotionHealingReduction, TargetBound: false, EmptyStart: true)
		],
		3228 => [new("coercion-window", 2, TargetBound: false)],
		3229 => [new("lion-stage-lock", 3, ActivationCondition.LionStageLock)],
		3308 => [new("weakness", 3, ActivationCondition.PreviousPower)],
		3309 =>
		[
			new("negative-immunity", 6, ActivationCondition.OwnNegativeGuard, TargetBound: false, GuardReceipt: true, MinimumTurns: 6)
		],
		3350 => [new("induced-action", 1, ActivationCondition.KaliArgumentOpening, EmptyStart: true)],
		3370 => [new("healing-increase", 5, ActivationCondition.Always, TargetBound: false)],
		3457 => [new("weakness-and-healing", 3, ActivationCondition.FreezeImmune)],
		3466 => [new("healing-reduction", 4)],
		3484 => [new("damage-reduction-or-immunity", 1)],
		3494 =>
		[
			new("negative-immunity", 4, ActivationCondition.OwnNegativeGuard, TargetBound: false, GuardReceipt: true, MinimumTurns: 5)
		],
		3665 =>
		[
			new("puppet-mask", 4, ActivationCondition.PuppetMaskOpening, TargetBound: false, MissApplies: true, Kind: BroadcastContinuationKind.ConditionalSettlement)
		],
		3666 => [new("power-bonus", 2, ActivationCondition.LowerAfterRecovery, TargetBound: false, MissApplies: true)],
		3697 => [new("power-drain", 2, ActivationCondition.Always, TargetBound: false)],
		3723 => [new("weakness", 3, ActivationCondition.SuperEffectiveHit)],
		3736 => [new("evasion", 1, ActivationCondition.LowerCurrentHp, TargetBound: false)],
		3746 => [new("power-defense", 1, TargetBound: false)],
		3771 => [new("negative-immunity", 1, TargetBound: false), new("lemon-accuracy", 4, TargetBound: false)],
		3791 => [new("soul-prison", 3, EmptyStart: true)],
		3814 => [new("healing-reduction", 3, ActivationCondition.CharmedTargetReduction, HealingReceipt: true)],
		3886 => [new("weakness", 3, ActivationCondition.NegativeTarget)],
		3915 => [new("guard", 8, ActivationCondition.OwnGuard, TargetBound: false, GuardReceipt: true, MinimumTurns: 2)],
		3955 => [new("healing-reduction", 5, ActivationCondition.AfterTargetAction)],
		3965 =>
		[
			new("negative-stage-reversal", 5, ActivationCondition.DragonHorseOpening, TargetBound: false, Kind: BroadcastContinuationKind.ConditionalSettlement)
		],
		_ => DefaultWindows(skill)
	};

	private static Window[] DefaultWindows(uint skill)
	{
		int weakness = GetWeaknessDuration(skill);
		if (weakness > 0) return [new("weakness", weakness)];
		int guard = GuardDuration(skill);
		if (guard <= 0 || IsContinuousSkill(skill)) return [];
		return [new("guard", guard, TargetBound: false, EmptyStart: true, GuardReceipt: true, UseGuardDuration: true)];
	}
}

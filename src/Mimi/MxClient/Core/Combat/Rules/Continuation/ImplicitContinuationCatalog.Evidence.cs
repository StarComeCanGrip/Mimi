using System.Linq;

namespace MxClient.Core.Combat.Recovered;

internal static partial class ImplicitContinuationCatalog
{
	internal static ushort? ExpectedImmunity(uint skillId) => skillId switch
	{
		2710 or 3240 => 0,
		3598 => 48,
		3694 => 128,
		3807 => 264,
		3489 or 3490 => 385,
		3044 or 3495 or 3497 => 515,
		3790 => 1600,
		3810 => 4747,
		3673 => 5323,
		_ => null
	};

	internal static bool HasWeather2684(AttackResInfo action) => action is { SkillId: 2684, Weather: 1, SkillBgFlag: 6 };

	internal static bool HasHit1805(AttackResInfo action) => action is
		{ SkillId: 1805, SkillType: 1, IsHurt: true, IsMiss: false, Weather: 1 or 11, SkillBgFlag: 6 };

	internal static bool IsInductionSkill(uint skillId) => skillId is 3695 or 3696 or 3698;

	internal static bool HasHeal2134(AttackResInfo action) => action is { SkillId: 2134, IsMiss: false } &&
		action.AttackAffects.Any(effect => IsSelf(effect, action) && effect.HpVar.HitTimes > 0 && effect.HpVar.HpV > 0);

	internal static bool HasDefenseShift(AttackResInfo action, int amount)
	{
		bool physical = false;
		bool magical = false;
		foreach (var effect in action.AttackAffects)
		{
			if (!IsSelf(effect, action) || effect.IsPp || effect.HpVar.HpV != 0) continue;
			physical |= effect.ProVars.Pd == amount;
			magical |= effect.ProVars.Md == amount;
			if (physical && magical) return true;
		}
		return false;
	}

	internal static bool HasGuardMask(ushort immunity) => (immunity & 0x14CB) == 0x14CB;

	internal static bool HasThoughtWeather(AttackResInfo action) => action is
		{ SkillId: 3915, SkillType: 1, IsMiss: false, Weather: 4, SkillBgFlag: >= 2 and <= 6 } && (action.MyImbuff & 0x8000) != 0;

	internal static bool IsPaired3146(uint skillId) => skillId is 3146 or 3147;

	internal static bool IsCycle3228(uint skillId) => skillId == 3228;

	internal static bool HasTargetExpiry(uint skillId) => skillId is 2437 or 2623;

	internal static bool HasHit2105(AttackResInfo action) => action is
		{ SkillId: 2105, SkillType: 1, Weather: 100, SkillBgFlag: 0, IsHurt: true, IsShaut: true, IsMiss: false };

	internal static bool HasGuard2997(AttackResInfo action, bool primary)
	{
		if (action is not { SkillId: 2997, SkillType: 1, IsMiss: false }) return false;
		bool weather = action.Weather == 4 && action.SkillBgFlag == 3;
		if (HasGuardMask(action.MyImbuff) && (primary || weather || Healed())) return true;
		return action.IsHurt && weather && action.AttackAffects.Any(effect => effect.Id == action.DefenseId &&
			effect.Index == action.DefenseIndex && effect.HpVar is { HitTimes: > 0, HpV: <= 0 }) && Healed();

		bool Healed() => action.AttackAffects.Any(effect => IsSelf(effect, action) && effect.HpVar is { HitTimes: > 0, HpV: >= 50 });
	}

	internal static bool HasRecovery3673(AttackResInfo action)
	{
		if (action is not { SkillId: 3673, SkillType: 1, IsHurt: true, IsMiss: false } ||
			!action.AttackAffects.Any(effect => effect.Id == action.OffenseId && effect.HasAllHp)) return false;
		int minimum = action.Weather == 22 && action.SkillBgFlag == 6 ? 51 : 260;
		return action.AttackAffects.Any(effect => IsSelf(effect, action) && effect.HpVar.HitTimes > 0 && effect.HpVar.HpV >= minimum);
	}

	internal static bool SameDamageType(int? left, int? right) => left is 1 or 2 or 3 && left == right;

	private static bool IsSelf(AttackAffect effect, AttackResInfo action) => effect.Id == action.OffenseId && effect.Index == action.OffenseIndex;
}

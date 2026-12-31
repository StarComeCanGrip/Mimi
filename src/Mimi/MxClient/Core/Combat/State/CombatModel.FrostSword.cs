using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Combat.Rules;

namespace MxClient.Core.Combat;

public sealed partial class CombatModel
{
	private void ApplyFrostSwordResources(AttackResInfo attack, SpiritState attacker, bool mine, CombatCatalog? catalog)
	{
		if (attack.SkillType != 1 || attack.OffenseIndex != State.ActiveIndexOf(mine) ||
			!RuleBook.Is(attacker, PassiveKind.FrostSword)) return;

		var skill = catalog?.Skill(attack.SkillId);
		bool power = attack.SkillId is FrostSwordRules.ComboSkill or 4005 || (IsPowerSkill?.Invoke(attack.SkillId) ?? skill?.PowerValue > 0);
		bool change = attack.SkillId is FrostSwordRules.ConversionSkill or FrostSwordRules.DrainSkill ||
			(IsChangeSkill?.Invoke(attack.SkillId) ?? skill?.DamageType == 3);
		if (power || change)
			FrostSwordRules.ApplySkill(Round, attack.SkillId, attacker, State.SpiritsOf(!mine), State.ActiveOf(!mine), power, change);
	}

	private void ObserveFrostSwordConversion(AttackResInfo attack, SpiritState attacker, SpiritState? defender, bool mine)
	{
		if (FirstActorSkillId != FrostSwordRules.ConversionSkill || FirstActorUin != attack.DefenseId ||
			attack.OffenseId == FirstActorUin || attack.SkillType != 1 || attack.IsMiss || defender?.Id != 3448 ||
			defender.Index != State.ActiveIndexOf(!mine) || attacker.Index != State.ActiveIndexOf(mine)) return;
		FrostSwordRules.ObserveConversion(attack, attacker, defender, State.SpiritsOf(mine));
	}

	private void OnFrostSwordFaint(bool mine, SpiritState fallen)
	{
		if (fallen.Index != State.ActiveIndexOf(mine)) return;
		var opponent = State.ActiveOf(!mine);
		if (opponent == null || !RuleBook.Is(opponent, PassiveKind.FrostSword) ||
			!opponent.SkillIds.Contains(FrostSwordRules.ConversionSkill)) return;
		fallen.FrostSwordQi = 0;
		opponent.FrostSwordEntrySkillId = 0;
	}

	internal static int FrostSwordQiGain(IReadOnlyList<SpiritState> team, SpiritState target, int layers, bool apply = false) =>
		FrostSwordRules.QiGain(team, target, layers, apply);
}

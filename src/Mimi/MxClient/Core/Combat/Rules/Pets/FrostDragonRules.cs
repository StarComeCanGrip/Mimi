using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat.Rules;

internal static class FrostDragonRules
{
	internal const uint Species = 3447;
	internal const ushort Ice = 3997;
	internal const ushort Jade = 3998;
	internal const ushort Mirror = 3999;
	internal const ushort Mountain = 4000;
	internal const ushort Tide = 4001;
	internal const int OverflowThreshold = 12;
	private const int IceElement = 6;

	internal static bool HasOverflow(int pact) => pact > OverflowThreshold;

	internal static bool HasJadeLoopSkills(SpiritState pet) =>
		pet.SkillIds[0] == Jade && pet.SkillIds.Contains(Ice) && pet.SkillIds.Contains(Mountain);

	internal static (bool Now, bool NextEntry) PreviewLoop(SpiritState pet, bool active)
	{
		if (pet.Id != Species || pet.Died || !HasJadeLoopSkills(pet) || pet.KnownPpAt(0) == 0 || pet.ExtraPp)
			return default;
		int pact = pet.FrostPact + (pet.Hp is > 0 and <= 200 ? 2 : 0);
		return (active && HasOverflow(pact + (pet.FrostDragonIceFrost ? 1 : 0)),
			pet.FrostDragonIceFrost && HasOverflow(pact));
	}

	internal static bool InMirror(SpiritState pet, uint round) =>
		pet.FrostDragonComboStart > 0 && round < pet.FrostDragonComboStart + pet.FrostDragonComboLength;

	internal static void ResetCombo(SpiritState pet)
	{
		pet.FrostDragonComboStart = 0;
		pet.FrostDragonComboLength = 0;
	}

	internal static void TrackCombo(FightResult result, SpiritState? active, uint owner)
	{
		if (active?.Id != Species || result.Round == 0) return;
		var action = result.Blocks.Select(block => block.Value).OfType<AttackResInfo>()
			.FirstOrDefault(item => item.OffenseId == owner && item.OffenseIndex == active.Index && item.SkillType == 1);
		if (action == null) return;
		if (action.SkillId != Mirror)
		{
			ResetCombo(active);
			return;
		}
		if (InMirror(active, result.Round)) return;
		active.FrostDragonComboStart = result.Round;
		active.FrostDragonComboLength = 3;
	}

	internal static void Enter(SpiritState pet)
	{
		if (pet.Id != Species) return;
		bool opening = pet.IsOpeningEntry && !pet.FrostDragonFirstEntryGranted;
		if (opening) AddPact(pet, 6);
		pet.FrostDragonFirstEntryGranted = true;
		// 登场增益按消耗前的霜契算，首发的六层不能在第二次登场时再结算一次。
		pet.FrostDragonEntryTier = Math.Min(OverflowThreshold, pet.FrostPact);
		if (!pet.FrostDragonIceFrost)
			pet.FrostPact = Math.Max(0, pet.FrostPact - OverflowThreshold);
		pet.FrostDragonIceFrost = false;
		ResetCombo(pet);
		pet.FrostDragonRecordedPower = 0;
		pet.FrostDragonBonusPending = false;
	}

	internal static void ChargeBench(IReadOnlyList<SpiritState> team, SpiritState attacker, CombatCatalog catalog)
	{
		int iceTeammates = team.Count(pet => pet.Hp > 0 && pet.Id != Species && catalog.Spirit(pet.Id)?.Element == IceElement);
		foreach (var dragon in team)
			if (dragon.Id == Species && dragon.Hp > 0 && dragon.Index != attacker.Index)
				AddPact(dragon, (iceTeammates + 1) / 2);
	}

	internal static void ApplySkill(BattleState state, AttackResInfo attack, SpiritState dragon, bool mine,
		bool power, CombatCatalog? catalog)
	{
		var team = state.SpiritsOf(mine);
		bool passive = dragon.SkillIds.Contains(Ice);
		bool firstSlot = passive && attack.SkillId == dragon.SkillIds[0];
		bool lowHpJade = attack.SkillId == Jade && dragon.Hp <= 200;
		if (attack.SkillId == Jade)
		{
			if (dragon.FrostDragonIceFrost) AddPact(dragon, 1);
			dragon.FrostDragonIceFrost = true;
			if (dragon.FrostPact >= 6) SpendForTeamRefunds(dragon, team, attack);
			if (lowHpJade) AddPact(dragon, 2);
		}
		if (attack.SkillId == Tide)
		{
			if (!InMirror(dragon, state.Round)) dragon.FrostDragonBonusPending = true;
			if (!team.Any(pet => pet.Index != dragon.Index && pet.Hp > 0 && catalog?.Spirit(pet.Id)?.Element == IceElement))
				AddPact(dragon, 2);
		}
		if (passive && power && attack.SkillId != Jade && state.WeatherId == 0) AddPact(dragon, 2);
		if (attack.SkillId == Mountain && HasOverflow(dragon.FrostPact))
		{
			dragon.FrostPact = OverflowThreshold;
			EstimateRefund(dragon, 0, 1, attack, catalog);
		}
		int otherRefund = (firstSlot ? 1 : 0) + (lowHpJade ? 1 : 0);
		if (otherRefund > 0)
		{
			for (int slot = 0; slot < dragon.SkillIds.Length; slot++)
				if (dragon.SkillIds[slot] != attack.SkillId)
					EstimateRefund(dragon, slot, otherRefund, attack, catalog);
		}
		if (attack.SkillId == Jade && state.ActiveOf(!mine) is { } opponent)
			dragon.FrostDragonRecordedPower = catalog?.Skill(opponent.SkillIds.FirstOrDefault())?.PowerValue ?? 0;
	}

	private static void SpendForTeamRefunds(SpiritState dragon, IReadOnlyList<SpiritState> team, AttackResInfo attack)
	{
		foreach (var ally in team)
		{
			if (dragon.FrostPact < 4) break;
			if (ally == dragon || ally.Hp == 0) continue;
			if (RestoredEmptySkill(ally, attack)) dragon.FrostPact -= 4;
		}
	}

	private static bool RestoredEmptySkill(SpiritState ally, AttackResInfo attack)
	{
		foreach (var effect in attack.AttackAffects)
		{
			if (!effect.IsPp || effect.Id != attack.OffenseId || effect.Index != ally.Index) continue;
			int slots = Math.Min(ally.SkillIds.Length, effect.PpVar.Length);
			for (int slot = 0; slot < slots; slot++)
				if (ally.SkillIds[slot] != 0 && ally.KnownPpAt(slot) == 0 && effect.PpVar[slot] > 0)
					return true;
		}
		return false;
	}

	private static void EstimateRefund(SpiritState pet, int slot, int amount, AttackResInfo attack, CombatCatalog? catalog)
	{
		uint skillId = pet.SkillIds[slot];
		if (skillId == 0 || attack.AttackAffects.Any(effect => effect.IsPp && effect.Id == attack.OffenseId &&
			effect.Index == pet.Index && slot < effect.PpVar.Length)) return;
		int maximum = catalog?.Skill(skillId)?.PpMax ?? 0;
		if (maximum == 0) maximum = skillId switch { Jade => 10, Mountain => 12, _ => 0 };
		pet.IncreasePpEstimate(slot, amount, maximum);
	}

	private static void AddPact(SpiritState pet, int amount) =>
		pet.FrostPact = Math.Clamp(pet.FrostPact + Math.Max(0, amount), 0, 15);
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

public sealed partial class CombatModel
{
	private const uint FrostDragonSpecies = 3447;
	private const uint FrostDragonIceSkill = 3997;
	private const uint FrostDragonJadeSkill = 3998;
	private const uint FrostDragonMirrorSkill = 3999;
	private const uint FrostDragonMountainSkill = 4000;
	private const uint FrostDragonTideSkill = 4001;

	private static void TrackFrostDragonCombo(FightResult result, SpiritState? active, uint owner)
	{
		if (active?.Id != FrostDragonSpecies || result.Round == 0) return;
		var action = result.Blocks.Select(block => block.Value).OfType<AttackResInfo>()
			.FirstOrDefault(item => item.OffenseId == owner && item.OffenseIndex == active.Index && item.SkillType == 1);
		if (action == null) return;
		if (action.SkillId != FrostDragonMirrorSkill)
		{
			active.FrostDragonComboStart = 0;
			active.FrostDragonComboLength = 0;
			return;
		}
		if (active.FrostDragonComboStart > 0 && result.Round < active.FrostDragonComboStart + active.FrostDragonComboLength)
			return;
		active.FrostDragonComboStart = result.Round;
		active.FrostDragonComboLength = 3;
	}

	private void ApplyFrostDragonEntry(SpiritState? pet)
	{
		if (pet?.Id != FrostDragonSpecies) return;
		bool opening = pet.IsOpeningEntry && !pet.FrostDragonFirstEntryGranted;
		if (opening) AddFrostPact(pet, 6);
		pet.FrostDragonFirstEntryGranted = true;
		pet.FrostDragonEntryTier = pet.FrostPact >= 12 ? 12 : pet.FrostPact >= 6 ? 6 : 1;
		if (!opening && !pet.FrostDragonIceFrost)
			pet.FrostPact = Math.Max(0, pet.FrostPact - 12);
		pet.FrostDragonIceFrost = false;
		pet.FrostDragonComboStart = 0;
		pet.FrostDragonComboLength = 0;
		pet.FrostDragonRecordedPower = 0;
		pet.FrostDragonBonusPending = false;
	}

	private void ApplyFrostDragonResources(AttackResInfo attack, SpiritState attacker, bool mine, CombatCatalog? catalog)
	{
		if (attack.SkillType != 1 || attack.OffenseIndex != (mine ? MyActiveIndex : RivalActiveIndex))
			return;

		List<SpiritState> ownTeam = mine ? MySpirits : RivalSpirits;
		var skill = catalog?.Skill(attack.SkillId);
		bool power = attack.SkillId is FrostDragonMirrorSkill or FrostDragonMountainSkill or FrostDragonTideSkill ||
			(IsPowerSkill?.Invoke(attack.SkillId) ?? (skill?.PowerValue > 0));

		if (power && skill?.Property == 6)
		{
			int iceTeammates = ownTeam.Count(pet => pet.Hp > 0 && pet.Id != FrostDragonSpecies && catalog?.Spirit(pet.Id)?.Element == 6);
			foreach (SpiritState dragon in ownTeam.Where(pet => pet.Id == FrostDragonSpecies && pet.Hp > 0 && pet.Index != attacker.Index))
				AddFrostPact(dragon, (iceTeammates + 1) / 2);
		}

		if (attacker.Id != FrostDragonSpecies)
			return;

		List<SpiritState> opponentTeam = mine ? RivalSpirits : MySpirits;
		SpiritState? opponent = Find(opponentTeam, mine ? RivalActiveIndex : MyActiveIndex);
		bool hasIcePassive = attacker.SkillIds.Contains((ushort)FrostDragonIceSkill);
		bool firstSlotPassive = hasIcePassive && attack.SkillId == attacker.SkillIds[0];
		if (attack.SkillId == FrostDragonJadeSkill)
		{
			if (attacker.FrostDragonIceFrost)
				AddFrostPact(attacker, 1);
			attacker.FrostDragonIceFrost = true;
			if (attacker.FrostPact >= 6)
			{
				foreach (var ally in ownTeam)
				{
					if (attacker.FrostPact < 4) break;
					if (ally == attacker || ally.Hp == 0) continue;
					if (attack.AttackAffects.Any(effect => effect.IsPp && effect.Id == attack.OffenseId && effect.Index == ally.Index &&
						Enumerable.Range(0, Math.Min(ally.SkillIds.Length, effect.PpVar.Length)).Any(slot =>
							ally.SkillIds[slot] != 0 && ally.KnownPpAt(slot) == 0 && effect.PpVar[slot] > 0)))
						attacker.FrostPact -= 4;
				}
			}
			if (attacker.Hp <= 200)
				AddFrostPact(attacker, 2);
		}

		if (attack.SkillId == FrostDragonTideSkill)
		{
			if (attacker.FrostDragonComboStart == 0 || Round >= attacker.FrostDragonComboStart + attacker.FrostDragonComboLength)
				attacker.FrostDragonBonusPending = true;
			if (!HasLivingIceBench(ownTeam, attacker, catalog))
				AddFrostPact(attacker, 2);
		}

		if (hasIcePassive && power && attack.SkillId != FrostDragonJadeSkill && State.WeatherId == 0)
			AddFrostPact(attacker, 2);

		if (attack.SkillId == FrostDragonMountainSkill && attacker.FrostPact > 12)
		{
			attacker.FrostPact = 12;
			EstimateDragonRefund(attacker, 0, 1, attack, catalog);
		}
		int otherRefund = (firstSlotPassive ? 1 : 0) + (attack.SkillId == FrostDragonJadeSkill && attacker.Hp <= 200 ? 1 : 0);
		if (otherRefund > 0)
		{
			for (int slot = 0; slot < attacker.SkillIds.Length; slot++)
			{
				if (attacker.SkillIds[slot] != attack.SkillId)
					EstimateDragonRefund(attacker, slot, otherRefund, attack, catalog);
			}
		}

		if (attack.SkillId == FrostDragonJadeSkill && opponent != null)
			attacker.FrostDragonRecordedPower = catalog?.Skill(opponent.SkillIds.FirstOrDefault())?.PowerValue ?? 0;
	}

	private static void EstimateDragonRefund(SpiritState pet, int slot, int amount, AttackResInfo attack, CombatCatalog? catalog)
	{
		uint skillId = pet.SkillIds[slot];
		if (skillId == 0 || attack.AttackAffects.Any(effect => effect.IsPp && effect.Id == attack.OffenseId &&
			effect.Index == pet.Index && slot < effect.PpVar.Length)) return;
		int maximum = catalog?.Skill(skillId)?.PpMax ?? 0;
		if (maximum == 0) maximum = skillId switch { FrostDragonJadeSkill => 10, FrostDragonMountainSkill => 12, _ => 0 };
		pet.IncreasePpEstimate(slot, amount, maximum);
	}

	private static bool HasLivingIceBench(IReadOnlyList<SpiritState> team, SpiritState active, CombatCatalog? catalog) =>
		team.Any(pet => pet.Index != active.Index && pet.Hp > 0 && catalog?.Spirit(pet.Id)?.Element == 6);

	private static void AddFrostPact(SpiritState pet, int amount) =>
		pet.FrostPact = Math.Clamp(pet.FrostPact + Math.Max(0, amount), 0, 15);
}

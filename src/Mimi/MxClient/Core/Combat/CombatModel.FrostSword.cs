using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

public sealed partial class CombatModel
{
	private static void TrackFrostSwordCombo(FightResult result, CombatCatalog? catalog, SpiritState? active, uint owner, uint enemy)
	{
		if (active?.Id != 3448 || result.Round == 0) return;
		var actions = result.Blocks.Select(block => block.Value).OfType<AttackResInfo>();
		var action = actions.FirstOrDefault(item => item.OffenseId == owner && item.OffenseIndex == active.Index && item.SkillType is 1 or 2 or 5);
		if (action == null) return;
		if (action.SkillId != 4004)
		{
			active.FrostSwordComboStart = 0;
			return;
		}
		if (active.FrostSwordComboStart > 0 && result.Round < active.FrostSwordComboStart + active.FrostSwordComboLength) return;
		if (action.SkillType != 1) return;
		var opposing = actions.FirstOrDefault(item => item.OffenseId == enemy && item.SkillType == 1);
		bool extended = opposing != null && (opposing.SkillId is 4002 or 4004 || catalog?.Skill(opposing.SkillId)?.Speed >= 12);
		active.FrostSwordComboStart = result.Round;
		active.FrostSwordComboLength = extended ? 3 : 2;
	}
	private void ObserveFrostSwordConversion(AttackResInfo attack, SpiritState? attacker, SpiritState? defender, bool mine)
	{
		if (FirstActorSkillId != 4002 || FirstActorUin != attack.DefenseId || attack.OffenseId == FirstActorUin ||
			attack.SkillType != 1 || attack.IsMiss || attacker == null || defender?.Id != 3448 ||
			defender.Index != (mine ? RivalActiveIndex : MyActiveIndex) || attacker.Index != (mine ? MyActiveIndex : RivalActiveIndex)) return;
		bool damaged = false;
		foreach (var effect in attack.AttackAffects)
		{
			bool onDefender = effect.Id == attack.DefenseId && effect.Index == defender.Index;
			if (onDefender && effect.HpVar.HpV < 0) damaged = true;
			if (!damaged) continue;
			if (defender.FrostSwordIntent >= 2 && attacker.FrostSwordQi == 0 && effect.Id == attack.OffenseId &&
				effect.Index == attacker.Index && effect.HpVar.HpV == -100)
			{
				defender.FrostSwordIntent--;
				AddFrostSwordQi(mine ? MySpirits : RivalSpirits, attacker, 1);
				return;
			}
			if (defender.FrostSwordIntent == 0 && attacker.FrostSwordQi >= 2 && onDefender && effect.HpVar.HpV == 100)
			{
				attacker.FrostSwordQi--;
				defender.FrostSwordIntent++;
				return;
			}
		}
	}

	private void ApplyFrostSwordResources(AttackResInfo attack, SpiritState attacker, bool mine, CombatCatalog? catalog)
	{
		if (attack.SkillType != 1 || attack.OffenseIndex != (mine ? MyActiveIndex : RivalActiveIndex) || !RuleBook.Is(attacker, PassiveKind.FrostSword))
			return;

		var skill = catalog?.Skill(attack.SkillId);
		bool isPowerSkill = attack.SkillId is 4004 or 4005 || (IsPowerSkill?.Invoke(attack.SkillId) ?? (skill?.PowerValue > 0));
		bool isChangeSkill = attack.SkillId is 4002 or 4003 || (IsChangeSkill?.Invoke(attack.SkillId) ?? (skill?.DamageType == 3));
		if (!isPowerSkill && !isChangeSkill)
			return;

		List<SpiritState> opponentTeam = mine ? RivalSpirits : MySpirits;
		int opponentActiveIndex = mine ? RivalActiveIndex : MyActiveIndex;
		SpiritState? opponent = Find(opponentTeam, opponentActiveIndex);
		if (attack.SkillId == 4004 && attacker.FrostSwordComboStart > 0 && attacker.FrostSwordComboStart < Round)
		{
			if (Round == attacker.FrostSwordComboStart + 2 && attacker.FrostSwordComboLength == 3 &&
				attacker.FrostSwordComboRewardRound != Round && opponent != null)
			{
				if (attacker.FrostSwordIntent <= opponent.FrostSwordQi)
					attacker.FrostSwordIntent = Math.Min(6, attacker.FrostSwordIntent + 1);
				else
					AddFrostSwordQi(opponentTeam, opponent, 1);
				attacker.FrostSwordComboRewardRound = Round;
			}
			return;
		}

		if (attacker.FrostSwordEntrySkillId == 0)
		{
			attacker.FrostSwordEntrySkillId = attack.SkillId;
			int layers = FrostSwordEntryLayers(opponent);
			if (isPowerSkill && opponent != null)
				AddFrostSwordQi(opponentTeam, opponent, layers);
			else if (isChangeSkill)
				attacker.FrostSwordIntent = Math.Min(6, attacker.FrostSwordIntent + layers);
		}

		if (attack.SkillId == 4003 && opponent != null)
		{
			foreach (SpiritState benchPet in opponentTeam)
			{
				if (benchPet.Index == opponentActiveIndex || !benchPet.Died || benchPet.FrostSwordQi <= 0)
					continue;
				int transfer = Math.Min(benchPet.FrostSwordQi, 6 - opponent.FrostSwordQi);
				if (transfer <= 0) break;
				opponent.FrostSwordQi += transfer;
				benchPet.FrostSwordQi -= transfer;
			}
		}
	}

	private void OnFrostSwordFaint(bool mine, SpiritState fallen)
	{
		if (fallen.Index != (mine ? MyActiveIndex : RivalActiveIndex)) return;
		var opponent = mine ? RivalActive : MyActive;
		if (opponent == null || !RuleBook.Is(opponent, PassiveKind.FrostSword) || !opponent.SkillIds.Contains((ushort)4002)) return;
		fallen.FrostSwordQi = 0;
		opponent.FrostSwordEntrySkillId = 0;
	}

	internal static int FrostSwordEntryLayers(SpiritState? opponent) =>
		1 + (opponent?.Stages.Sum(stage => Math.Max(0, stage)) ?? 0);

	internal static int FrostSwordQiGain(IReadOnlyList<SpiritState> team, SpiritState target, int layers, bool apply = false)
	{
		int capacity = 6 - Math.Clamp(target.FrostSwordQi, 0, 6);
		if (capacity == 0) return 0;
		int total = team.Sum(pet => Math.Max(0, pet.FrostSwordQi));
		if (total < 6) return Math.Min(Math.Min(layers, 6 - total), capacity);
		int gain = 0;
		foreach (SpiritState benchPet in team)
		{
			if (gain >= capacity) break;
			if (benchPet.Index == target.Index || benchPet.Hp == 0 || benchPet.FrostSwordQi == 0)
				continue;
			if (apply) benchPet.FrostSwordQi--;
			gain++;
		}
		return gain;
	}

private static void AddFrostSwordQi(IReadOnlyList<SpiritState> team, SpiritState target, int layers) =>
		target.FrostSwordQi = Math.Min(6, target.FrostSwordQi + FrostSwordQiGain(team, target, layers, apply: true));
}

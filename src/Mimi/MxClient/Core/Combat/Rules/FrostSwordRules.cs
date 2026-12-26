using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat.Rules;

internal static class FrostSwordRules
{
	private const int LayerLimit = 6;
	internal const ushort ConversionSkill = 4002;
	internal const ushort DrainSkill = 4003;
	internal const ushort ComboSkill = 4004;

	internal static int EntryLayers(SpiritState? opponent) =>
		1 + (opponent?.Stages.Sum(stage => Math.Max(0, stage)) ?? 0);

	internal static int IntentGain(int intent, int layers) => Math.Min(LayerLimit - intent, layers);

	internal static int DamageReduction(int intent) => Math.Min(50, 30 + 5 * intent);

	internal static bool RewardsIntent(int intent, int qi) => intent <= qi;

	internal static void ResetEntry(SpiritState pet)
	{
		pet.FrostSwordIntent = 0;
		pet.FrostSwordEntrySkillId = 0;
		pet.FrostSwordComboStart = 0;
		pet.FrostSwordComboRewardRound = 0;
	}

	internal static void TrackCombo(FightResult result, CombatCatalog? catalog, SpiritState? active, uint owner, uint enemy)
	{
		if (active?.Id != 3448 || result.Round == 0) return;
		var actions = result.Blocks.Select(block => block.Value).OfType<AttackResInfo>();
		var action = actions.FirstOrDefault(item => item.OffenseId == owner && item.OffenseIndex == active.Index &&
			item.SkillType is 1 or 2 or 5);
		if (action == null) return;
		if (action.SkillId != ComboSkill)
		{
			active.FrostSwordComboStart = 0;
			return;
		}
		if (action.SkillType != 1 || (active.FrostSwordComboStart > 0 &&
			result.Round < active.FrostSwordComboStart + active.FrostSwordComboLength)) return;
		var opposing = actions.FirstOrDefault(item => item.OffenseId == enemy && item.SkillType == 1);
		bool extended = opposing != null && (opposing.SkillId is ConversionSkill or ComboSkill || catalog?.Skill(opposing.SkillId)?.Speed >= 12);
		active.FrostSwordComboStart = result.Round;
		active.FrostSwordComboLength = extended ? 3 : 2;
	}

	internal static void ApplySkill(uint round, uint skillId, SpiritState attacker, IReadOnlyList<SpiritState> enemies,
		SpiritState? opponent, bool power, bool change)
	{
		if (skillId == ComboSkill && attacker.FrostSwordComboStart > 0 && attacker.FrostSwordComboStart < round)
		{
			if (opponent != null && round == attacker.FrostSwordComboStart + 2 &&
				attacker.FrostSwordComboLength == 3 && attacker.FrostSwordComboRewardRound != round)
			{
				if (RewardsIntent(attacker.FrostSwordIntent, opponent.FrostSwordQi))
					attacker.FrostSwordIntent += IntentGain(attacker.FrostSwordIntent, 1);
				else
					AddQi(enemies, opponent, 1);
				attacker.FrostSwordComboRewardRound = round;
			}
			return;
		}

		if (attacker.FrostSwordEntrySkillId == 0)
		{
			attacker.FrostSwordEntrySkillId = skillId;
			int layers = EntryLayers(opponent);
			if (power && opponent != null) AddQi(enemies, opponent, layers);
			else if (change) attacker.FrostSwordIntent += IntentGain(attacker.FrostSwordIntent, layers);
		}
		if (skillId == DrainSkill && opponent != null) TransferFallenQi(enemies, opponent);
	}

	internal static int QiGain(IReadOnlyList<SpiritState> team, SpiritState target, int layers, bool apply = false)
	{
		int capacity = LayerLimit - Math.Clamp(target.FrostSwordQi, 0, LayerLimit);
		if (capacity == 0) return 0;
		int total = team.Sum(pet => Math.Max(0, pet.FrostSwordQi));
		if (total < LayerLimit) return Math.Min(Math.Min(layers, LayerLimit - total), capacity);
		int gain = 0;
		foreach (var bench in team)
		{
			if (gain >= capacity) break;
			if (bench.Index == target.Index || bench.Hp == 0 || bench.FrostSwordQi == 0) continue;
			if (apply) bench.FrostSwordQi--;
			gain++;
		}
		return gain;
	}

	private static void AddQi(IReadOnlyList<SpiritState> team, SpiritState target, int layers) =>
		target.FrostSwordQi = Math.Min(LayerLimit, target.FrostSwordQi + QiGain(team, target, layers, apply: true));

	private static void TransferFallenQi(IReadOnlyList<SpiritState> team, SpiritState target)
	{
		foreach (var bench in team)
		{
			if (bench.Index == target.Index || !bench.Died || bench.FrostSwordQi <= 0) continue;
			int transfer = Math.Min(bench.FrostSwordQi, LayerLimit - target.FrostSwordQi);
			if (transfer <= 0) break;
			target.FrostSwordQi += transfer;
			bench.FrostSwordQi -= transfer;
		}
	}

	internal static void ObserveConversion(AttackResInfo attack, SpiritState attacker, SpiritState defender,
		IReadOnlyList<SpiritState> attackingTeam)
	{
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
				AddQi(attackingTeam, attacker, 1);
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
}

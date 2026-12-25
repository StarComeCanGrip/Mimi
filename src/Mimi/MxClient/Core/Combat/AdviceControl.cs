using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace MxClient.Core.Combat;

internal sealed record AdviceControl(string Summary, int[] AtRisk, int GuardSlot, int CounterSlot, int[] ImmuneSwitches)
{
	private sealed record Threat(CombatSkill Skill, byte Status, string Name, bool Uncertain);
	private static readonly Regex Inflicts = new(
		@"(?<![免疫解除])(?<effect>冰冻|睡眠|沉睡|恐惧|麻醉|混乱|迷惑|束缚|石化|眩晕)对手|(?:令|使|让)?对手(?:陷入|进入)(?<effect>冰冻|睡眠|沉睡|恐惧|麻醉|混乱|迷惑|束缚|石化|眩晕)|[令使让]对手(?<effect>冰冻|睡眠|沉睡|恐惧|麻醉|混乱|迷惑|束缚|石化|眩晕)", RegexOptions.Compiled);

	internal static AdviceControl? Evaluate(BattleState state, CombatCatalog? catalog)
	{
		if (catalog == null || state.MyActive is not { Died: false } pet || state.RivalActive is not { } rival) return null;
		int field = state.WeatherLeft > 0 ? state.WeatherId : 0;
		var threats = new List<Threat>();
		var notes = new List<string>();
		for (int slot = 0; slot < 4; slot++)
		{
			if (rival.KnownPpAt(slot) == 0 || catalog.Skill(rival.SkillIds[slot]) is not { } move) continue;
			foreach (var threat in Controls(move, rival.KnownPpAt(slot) == null))
			{
				bool immune = Immune(pet, threat.Status, field);
				notes.Add($"{move.Name}{move.Speed}速{threat.Name}" + (immune ? "（已免疫）" : threat.Uncertain ? "（PP未确认）" : ""));
				if (!immune) threats.Add(threat);
			}
		}
		if (notes.Count == 0) return null;
		var risks = new List<int>();
		int guard = 0, counter = 0;
		if (state.Bar.CanAttack && threats.Count > 0)
		{
			for (int slot = 0; slot < 4; slot++)
			{
				if (!BattleAdvisor.Available(pet, slot) || catalog.Skill(pet.SkillIds[slot]) is not { } move) continue;
				if (threats.Any(threat => field == 7 ? threat.Skill.Speed <= move.Speed : threat.Skill.Speed >= move.Speed))
				{
					risks.Add(slot + 1);
					continue;
				}
				var rule = RuleBook.Skill(move.Id);
				bool grants = rule?.GuardTurns > 0 || ControlGuard.IsControlSkill(move.Description) ||
					(pet.Id == 3448 && (pet.FrostSwordEntrySkillId == 0 || pet.FrostSwordEntrySkillId == move.Id));
				string scope = GuardFormulaObserver.Supports(move.Id) ? GuardFormulaObserver.Scope(move.Id) : rule?.GuardKnowledgeScope ?? "AllAbnormal";
				if (grants && threats.All(threat => Covers(scope, threat.Status)) && (guard == 0 || move.Speed > catalog.Skill(pet.SkillIds[guard - 1])!.Speed)) guard = slot + 1;
				if (counter == 0 && Controls(move, false).Any(effect => effect.Status is 1 or 4 or 8 && !Immune(rival, effect.Status, field))) counter = slot + 1;
			}
		}
		int[] switches = threats.Count == 0 ? [] : state.MySpirits.Where(candidate => BattleAdvisor.CanEnter(state, candidate) &&
			threats.All(threat => Immune(candidate, threat.Status, field))).Select(candidate => candidate.Index).ToArray();
		if (risks.Count > 0) notes.Add($"第{string.Join('、', risks)}格可能先被控（含同速）");
		if (guard != 0) notes.Add($"第{guard}格可尝试先开防控");
		if (switches.Length != 0) notes.Add($"可检查{string.Join('、', switches)}号免控换入");
		return new AdviceControl(string.Join("；", notes), risks.ToArray(), guard, counter, switches);
	}

	private static IEnumerable<Threat> Controls(CombatSkill skill, bool uncertain)
	{
		string description = string.IsNullOrWhiteSpace(skill.Description) ? Codex.SkillDesc(skill.Id)?.Desc ?? "" : skill.Description;
		var names = Inflicts.Matches(description).Select(match => match.Groups["effect"].Value).Distinct().ToArray();
		if (names.Length == 0 && SkillTraits.IsHardControl(skill.Id, description)) yield return new Threat(skill, 0, "控制类型未定", uncertain);
		foreach (string name in names)
		{
			byte status = name switch { "睡眠" or "沉睡" => 1, "麻醉" => 2, "冰冻" => 4, "混乱" => 7, "恐惧" => 8, "迷惑" => 11, "束缚" => 13, _ => 0 };
			yield return new Threat(skill, status, name, uncertain);
		}
	}

	private static bool Immune(SpiritState pet, byte status, int field)
	{
		if (status == 0) return false;
		if (field == 12 || (status is 8 or 13 && pet.SkillIds.Contains((ushort)3810))) return true;
		if (pet.FieldStatusKnown) return (pet.ImmuneStatus & (0x8000 | (1 << (status - 1)))) != 0;
		return pet.Guards.Any(guard => guard.Active && (!guard.CountdownUnknown || guard.MinimumTurns > 0) && Covers(guard.Scope, status));
	}

	private static bool Covers(string scope, byte status) => status != 0 && scope switch
	{
		"AllAbnormal" or "ControlOnly" or "ControlAndCurse" or "AllExceptBurn" or "AllExceptPoisonParasite" or "AllExceptCurse" => true,
		"ControlExceptBind" or "ControlExceptBindAndDebuff" => status != 13,
		"PureShield" => status is 1 or 4,
		"SleepFreezeFear" => status is 1 or 4 or 8,
		"SleepFreezeFearBindAndDebuff" => status is 1 or 4 or 8 or 13,
		"ConfusionAndCurse" => status == 7,
		"ControlExceptConfusion" => status != 7,
		_ => false
	};
}

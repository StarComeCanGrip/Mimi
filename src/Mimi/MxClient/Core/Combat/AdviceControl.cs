using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace MxClient.Core.Combat;

internal sealed record AdviceControl(string Summary, int[] AtRisk, int GuardSlot, int CounterSlot, int[] ImmuneSwitches)
{
	internal string? PriorityThreat { get; init; }
	internal int TiedGuardSlot { get; init; }
	internal int TomeMissRisk { get; init; }
	internal bool RiskBeforeSwitch { get; init; }
	internal int ExposedOnEntry { get; init; }
	private sealed record Threat(CombatSkill Skill, byte Status, string Name);
	private const string StatusPattern = @"(?<effect>冰冻|睡眠|沉睡|催眠|恐惧|麻醉|混乱|迷惑|束缚|石化|眩晕)";
	private const string Target = @"(?:对手|对方|对面|敌方|敌人|目标)";
	private static readonly Regex Inflicts = new(
		@"(?<![免疫解除])" + StatusPattern + Target + "|" + Target + @"(?:(?:极大|一定|较大)?(?:几率|概率))?(?:陷入|进入)" + StatusPattern +
		@"|(?:令|使|让|赋予)" + Target + StatusPattern, RegexOptions.Compiled);

	internal static AdviceControl? Evaluate(BattleState state, CombatCatalog? catalog)
	{
		if (catalog == null || state.MyActive is not { } pet || state.RivalActive is not { Died: false } rival) return null;
		int field = state.Weather.ActiveId;
		var all = new List<Threat>();
		var notes = new List<string>();
		for (int slot = 0; slot < 4; slot++)
		{
			if (rival.KnownPpAt(slot) == 0 || catalog.Skill(rival.SkillIds[slot]) is not { } move) continue;
			foreach (var threat in Controls(move))
			{
				all.Add(threat);
				notes.Add($"{move.Name}{move.Speed}速{threat.Name}（{AdviceStrategy.Pp(rival, slot)}" +
					(!pet.Died && Immune(pet, threat.Status, field) ? "，已免疫" : "") + "）");
			}
		}
		if (notes.Count == 0) return null;
		var threats = all.Where(threat => threat.Status != 13 && !Immune(pet, threat.Status, field)).ToArray();
		bool? forcedFirst = state.ForcedMineFirst;
		int tomeMissRisk = 0;
		if (!pet.Died && all.Any(threat => threat.Skill.Id == 2798))
		{
			bool CouldFollow(int speed) => forcedFirst.HasValue ? !forcedFirst.Value : field == 7 ? speed >= 10 : speed <= 10;
			if (pet.ContractSelfDamage > 0)
				notes.Add("典籍若在契约闪避结束前出手则整招失效；先行动会结束闪避");
			else if (!Immune(pet, 8, field))
			{
				notes.Add("典籍命中会恐惧，快招未击倒且未防控仍会吃后手控");
				if (CouldFollow(8) && state.Bar.CanChangeSpirit) notes.Add("8速换宠前原宠可能先被恐惧");
			}
			else
			{
				notes.Add("典籍命中且免恐仍群删1PP并封后手非必中；典籍miss才整招失效");
				if (pet.Guards.Any(guard => guard.Turns == 1 && Covers(guard.Scope, 8)))
					notes.Add("先动结算末次防控后若无其他免疫仍可能吃恐惧");
				for (int slot = 0; slot < 4; slot++)
				{
					if (!BattleAdvisor.Available(pet, slot) || catalog.Skill(pet.SkillIds[slot]) is not { } move || !CouldFollow(move.Speed)) continue;
					if (move.Id == 3652 || move.Id == 3456 && !pet.Stages.Any(stage => stage != 0) && !rival.Stages.Any(stage => stage != 0))
						tomeMissRisk |= 1 << (slot + 1);
				}
			}
		}
		if (threats.Any(threat => threat.Status is 2 or 11)) notes.Add("麻醉/迷惑生效后每回合50%不能行动");
		var risks = new List<int>();
		string? priorityThreat = null;
		int guard = 0, tiedGuard = 0, counter = 0, guardScore = int.MinValue;
		if (!pet.Died && state.Bar.CanAttack && threats.Length > 0)
		{
			var first = threats.OrderByDescending(threat => field == 7 ? -threat.Skill.Speed : threat.Skill.Speed).First();
			int fastest = first.Skill.Speed;
			for (int slot = 0; slot < 4; slot++)
			{
				if (!BattleAdvisor.Available(pet, slot) || catalog.Skill(pet.SkillIds[slot]) is not { } move) continue;
				bool atRisk = forcedFirst.HasValue ? !forcedFirst.Value : field == 7 ? fastest <= move.Speed : fastest >= move.Speed;
				if (atRisk) risks.Add(slot + 1);
				if (pet.KnownPpAt(slot) is not > 0 || atRisk && (forcedFirst == false || move.Speed != fastest)) continue;
				if (AdviceGuard.For(pet, move, field) is { Conditional: false } protection && threats.All(threat => Covers(protection.Scope, threat.Status)))
				{
					if (atRisk) { tiedGuard = slot + 1; continue; }
					int score = (field == 7 ? -move.Speed : move.Speed) + (protection.Direct ? 12 : 0) +
						(AdviceGuard.CanTriggerCounter(pet, rival, catalog, move, field) ? 6 : 0) +
						(pet.Hp * 2 <= pet.MaxHp && AdviceGuard.HealsOnUse(move) ? 16 : 0);
					if (score > guardScore) { guard = slot + 1; guardScore = score; }
				}
				if (!atRisk && counter == 0 && Controls(move).Any(effect => effect.Status is 1 or 4 or 8 && !Immune(rival, effect.Status, field))) counter = slot + 1;
			}
			if (threats.Any(threat => threat.Status is not (2 or 11)) &&
				(risks.Count > 0 || threats.Any(threat => threat.Status is 0 or 1 or 4 or 8) || field != 7 && fastest >= 10))
				priorityThreat = $"{fastest}速{first.Name}";
		}
		int[] switches = state.MySpirits.Where(candidate => BattleAdvisor.CanEnter(state, candidate) &&
			all.All(threat => Immune(candidate, threat.Status, field))).Select(candidate => candidate.Index).ToArray();
		bool CanHitOld(Threat threat) => !pet.Died && (forcedFirst.HasValue ? !forcedFirst.Value :
			field == 7 ? threat.Skill.Speed <= 8 : threat.Skill.Speed >= 8);
		bool CanHitNew(Threat threat) => pet.Died || (forcedFirst.HasValue ? forcedFirst.Value :
			field == 7 ? threat.Skill.Speed >= 8 : threat.Skill.Speed <= 8);
		int exposedOnEntry = 0;
		foreach (var candidate in state.MySpirits.Where(candidate => BattleAdvisor.CanEnter(state, candidate)))
			if (all.Any(threat => CanHitNew(threat) && !Immune(candidate, threat.Status, field)))
				exposedOnEntry |= 1 << candidate.Index;
		if (risks.Count > 0) notes.Add($"第{string.Join('、', risks)}格可能先被控（含同速）");
		if (guard != 0) notes.Add($"第{guard}格可尝试先开防控");
		else if (tiedGuard != 0) notes.Add($"第{tiedGuard}格防控同先手，顺序未定");
		if (switches.Length != 0) notes.Add($"可检查{string.Join('、', switches)}号免控换入");
		return new AdviceControl(string.Join("；", notes), risks.ToArray(), guard, counter, switches)
		{
			PriorityThreat = priorityThreat,
			RiskBeforeSwitch = threats.Any(CanHitOld),
			ExposedOnEntry = exposedOnEntry,
			TiedGuardSlot = tiedGuard,
			TomeMissRisk = tomeMissRisk
		};
	}

	private static IEnumerable<Threat> Controls(CombatSkill skill)
	{
		if (skill.Id == 2798)
		{
			yield return new Threat(skill, 8, "恐惧");
			yield break;
		}
		if (skill.Id is 2344 or 2591)
		{
			yield return skill.Id == 2344 ? new Threat(skill, 8, "恐惧") : new Threat(skill, 1, "睡眠");
			yield return new Threat(skill, 13, "束缚");
			yield break;
		}
		var info = Codex.SkillDesc(skill.Id);
		string description = skill.Description;
		if (!string.IsNullOrWhiteSpace(info?.Desc) && info.Desc != description) description += "。" + info.Desc;
		if (!string.IsNullOrWhiteSpace(info?.Desc2)) description += "。" + info.Desc2;
		var names = Inflicts.Matches(description).Select(match => match.Groups["effect"].Value).Distinct().ToArray();
		if (names.Length == 0 && SkillTraits.IsHardControl(skill.Id, description)) yield return new Threat(skill, 0, "控制类型未定");
		foreach (string name in names)
		{
			byte status = name switch { "睡眠" or "沉睡" or "催眠" => 1, "麻醉" => 2, "冰冻" => 4, "混乱" => 7, "恐惧" => 8, "迷惑" => 11, "束缚" => 13, _ => 0 };
			yield return new Threat(skill, status, name);
		}
	}

	internal static bool Immune(SpiritState pet, byte status, int field)
	{
		if (field == 12 || (status is 8 or 13 && pet.SkillIds.Contains((ushort)3810))) return true;
		if (status is 1 or 7 && pet.SkillIds.Contains((ushort)2590)) return true;
		if (pet.FieldStatusKnown) return (pet.ImmuneStatus & 0x8000) != 0 || status > 0 && (pet.ImmuneStatus & (1 << (status - 1))) != 0;
		if (status == 1 && pet.SkillIds.Contains((ushort)3744) ||
			status == 13 && pet.SkillIds.Contains((ushort)3452) || pet.Shield > 0 && BloodRules.HasAwakenedTalent(pet, 105)) return true;
		return pet.Guards.Any(guard => guard.Active && (!guard.CountdownUnknown || guard.MinimumTurns > 0) && Covers(guard.Scope, status));
	}

	private static bool Covers(string scope, byte status) => status == 0 ? scope == "AllAbnormal" : scope switch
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

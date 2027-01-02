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
	internal bool NeedsProtection { get; init; }
	internal int ExposedOnEntry { get; init; }
	internal sealed record Threat(CombatSkill Skill, byte Status, string Name, bool Delayed = false);
	private const string StatusPattern = @"(?<effect>冰冻|睡眠|沉睡|催眠|恐惧|麻醉|混乱|迷惑|束缚|石化|眩晕)";
	private const string Target = @"(?:对手|对方|对面|敌方|敌人|目标)";
	private static readonly Regex Inflicts = new(
		@"(?<![免疫解除])" + StatusPattern + Target + "|" + Target + @"(?:(?:极大|一定|较大)?(?:几率|概率))?(?:陷入|进入)" + StatusPattern +
		@"|(?:令|使|让|赋予)" + Target + StatusPattern, RegexOptions.Compiled);

	internal static AdviceControl? Evaluate(BattleState state, CombatCatalog? catalog)
	{
		if (catalog == null || state.MyActive is not { } pet || state.RivalActive is not { Died: false } rival) return null;
		int field = state.Weather.ActiveId;
		if (rival.Eagle?.Continuing(state.Round) == true) return null;
		var all = new List<Threat>();
		var notes = new List<string>();
		for (int slot = 0; slot < 4; slot++)
		{
			if (rival.KnownPpAt(slot) == 0 || catalog.Skill(rival.SkillIds[slot]) is not { } move) continue;
			foreach (var threat in Controls(move))
			{
				all.Add(threat);
				if (threat.Delayed)
				{
					if (threat.Status == 1)
						notes.Add($"{move.Name}{VeilRules.PriorityText(rival,move,field)}速禁锢（{AdviceStrategy.Pp(rival, slot)}），" +
							(VioletRules.TripleImmune(pet, field) ? "三免，仍防清强" : "缺睡冰恐三免，本轮可行动，下两轮不能动"));
					continue;
				}
				string priority = VeilRules.PriorityText(rival,move,field);
				notes.Add($"{move.Name}{priority}速{threat.Name}（{AdviceStrategy.Pp(rival, slot)}" +
					(!pet.Died && Immune(pet, threat.Status, field) ? "，已免疫" : "") + "）");
			}
		}
		if (notes.Count == 0) return null;
		var threats = all.Where(threat => threat.Status != 13 && !Immune(pet, threat.Status, field)).ToArray();
		bool needsProtection = !pet.Died && threats.Any(threat => threat.Status is 0 or 1 or 4 or 8);
		if (needsProtection) notes.Add("未能在控制前可靠击杀或阻断时先保行动权，抢先打伤仍可能吃控");
		int swapSpeed=BindRules.Priority(8,BindRules.Active(pet));
		bool? forcedFirst = state.ForcedMineFirst;
		bool speedEdge = BattlePetSpeeds.HasSpeedEdge(state, catalog);
		int tomeMissRisk = 0;
		if (!pet.Died && all.Any(threat => threat.Skill.Id == 2798))
		{
			int tomePriority=BindRules.Priority(10,BindRules.Active(rival));
			bool CouldFollow(int speed) => forcedFirst.HasValue ? !forcedFirst.Value : field == 7 ? speed >= tomePriority : speed < tomePriority || speed == tomePriority && !speedEdge;
			if (pet.ContractSelfDamage > 0)
				notes.Add("典籍若在契约闪避结束前出手则整招失效；先行动会结束闪避");
			else if (!Immune(pet, 8, field))
			{
				notes.Add("典籍命中会恐惧，快招未击倒且未防控仍会吃后手控");
				if (CouldFollow(swapSpeed) && state.Bar.CanChangeSpirit) notes.Add($"{swapSpeed}速换宠前原宠可能先被恐惧");
			}
			else
			{
				notes.Add("典籍命中且免恐仍群删1PP并封后手非必中；典籍miss才整招失效");
				if (pet.Guards.Any(guard => guard.Turns == 1 && Covers(guard.Scope, 8)))
					notes.Add("先动结算末次防控后若无其他免疫仍可能吃恐惧");
				for (int slot = 0; slot < 4; slot++)
				{
					if (!BattleAdvisor.Available(pet, slot) || catalog.Skill(pet.SkillIds[slot]) is not { } move || !CouldFollow(VeilRules.Priority(pet,move,false,field))) continue;
					if (BattleAccuracy.Rule(move, pet, rival, field, state, catalog) != HitRule.Guaranteed)
						tomeMissRisk |= 1 << (slot + 1);
				}
			}
		}
		if (all.Any(threat => threat.Skill.Id == 2591))
			notes.Add("鸿篇9速命中且睡眠束缚都成功可999；按命中时精力严格更低必中，先出未杀仍会被斩；任一免疫阻断999，另查剩余控制与删回");
		if (threats.Any(threat => threat.Status is 2 or 11)) notes.Add("麻醉/迷惑生效后每回合50%不能行动，下轮可能解除，不按连续硬控算");
		var risks = new List<int>();
		string? priorityThreat = null;
		int guard = 0, tiedGuard = 0, counter = 0, guardScore = int.MinValue;
		if (!pet.Died && state.Bar.CanAttack && threats.Length > 0)
		{
			int Early(Threat threat) => VeilRules.Priority(rival, threat.Skill, true, field);
			var first = threats.OrderByDescending(threat => field == 7 ? -Early(threat) : Early(threat)).First();
			int fastest = Early(first);
			for (int slot = 0; slot < 4; slot++)
			{
				if (!BattleAdvisor.Available(pet, slot) || catalog.Skill(pet.SkillIds[slot]) is not { } move) continue;
				int latest = VeilRules.Priority(pet,move,false,field);
				bool atRisk = forcedFirst.HasValue ? !forcedFirst.Value : field == 7 ? fastest <= latest :
					fastest > latest || fastest == latest && !speedEdge;
				// A delayed lock allows the current attack, but a late guard cannot prevent it.
				if (atRisk && threats.Any(threat => !threat.Delayed && (forcedFirst.HasValue ? !forcedFirst.Value :
					field == 7 ? Early(threat) <= latest :
					Early(threat) > latest || Early(threat) == latest && !speedEdge)))
					risks.Add(slot + 1);
				if (pet.KnownPpAt(slot) is not > 0 || atRisk && (forcedFirst == false || latest != fastest)) continue;
				if (AdviceGuard.For(pet, move, field) is { Conditional: false } protection && threats.All(threat => Covers(protection.Scope, threat.Status)))
				{
					if (atRisk) { tiedGuard = slot + 1; continue; }
					int score = (field == 7 ? -latest : latest) + (protection.Direct ? 12 : 0) +
						(AdviceGuard.CanTriggerCounter(pet, rival, catalog, move, field) ? 6 : 0) +
						(pet.Hp * 2 <= pet.MaxHp && AdviceGuard.HealsOnUse(move) ? 16 : 0);
					if (score > guardScore) { guard = slot + 1; guardScore = score; }
				}
				if (!atRisk && counter == 0 && AdviceMatchup.HitRisk(state, move, catalog) == null && Controls(move).Any(effect => !effect.Delayed && effect.Status is 1 or 4 or 8 && !Immune(rival, effect.Status, field))) counter = slot + 1;
			}
			if (needsProtection || threats.Any(t => t.Status is not (2 or 11)) && (risks.Count > 0 || field != 7 && fastest >= 10))
				priorityThreat = $"{fastest}速{first.Name}";
		}
		int[] switches = state.MySpirits.Where(candidate => BattleAdvisor.CanEnter(state, candidate) &&
			all.All(threat => Immune(candidate, threat.Status, field))).Select(candidate => candidate.Index).ToArray();
		bool CanHitOld(Threat threat) => !pet.Died && (forcedFirst.HasValue ? !forcedFirst.Value :
			field == 7 ? VeilRules.Priority(rival,threat.Skill,true,field) <= swapSpeed : VeilRules.Priority(rival,threat.Skill,true,field) >= swapSpeed);
		bool CanHitNew(Threat threat) => pet.Died || (forcedFirst.HasValue ? forcedFirst.Value :
			field == 7 ? VeilRules.Priority(rival,threat.Skill,false,field) >= swapSpeed : VeilRules.Priority(rival,threat.Skill,false,field) <= swapSpeed);
		if (swapSpeed==4) notes.Add("束缚期间仍可换宠，换宠先手降为4");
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
			NeedsProtection = needsProtection,
			RiskBeforeSwitch = threats.Any(CanHitOld),
			ExposedOnEntry = exposedOnEntry,
			TiedGuardSlot = tiedGuard,
			TomeMissRisk = tomeMissRisk
		};
	}

	internal static IEnumerable<Threat> Controls(CombatSkill skill)
	{
		// The mark on the opponent confuses the caster's side, not the marked pet.
		if (skill.Id == 2398) yield break;
		if (skill.Id is 1761 or 1762)
		{
			yield return skill.Id == 1761 ? new Threat(skill, 13, "束缚") : new Threat(skill, 11, "迷惑");
			yield break;
		}
		if (skill.Id == 2399)
		{
			foreach (byte status in new byte[] { 1, 4, 8 }) yield return new Threat(skill, status, "禁锢", Delayed: true);
			yield break;
		}
		if (skill.Id is 1953 or 2798 or 3464 or 3819 or 3908)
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
        if (pet.Id==3152 && status is 1 or 2 or 4 or 7 or 8 or 11 or 13 ||
            status==8 && pet.SkillIds.Contains((ushort)3694)) return true;
		if (PoisonQueenRules.InnateImmunity(pet.Id, status)) return true;
        if (MedeaMechanics.IsMedea(pet.Id) && status is 5 or 6) return true;
        if (status is 1 or 10 or 13 && pet.SkillIds.Contains((ushort)2646)) return true;
        if (pet.SkillIds.Contains((ushort)3001)) return true;
        if (status==10 && (pet.Id==3307 || pet.SkillIds.Contains((ushort)3669))) return true;
		if (field == 12 || (status is 8 or 13 && pet.SkillIds.Contains((ushort)3810))) return true;
		if (status is 1 or 7 && pet.SkillIds.Contains((ushort)2590)) return true;
		if (status is 7 or 10 && pet.SkillIds.Contains((ushort)3993)) return true;
        if (FixedDamageForecast.Protected(pet,3069) && BuffNames.IsControl(status) ||
            FixedDamageForecast.Protected(pet,3070)) return true;
        if (pet.FieldStatusKnown) return (pet.ImmuneStatus & 0x8000) != 0 || status > 0 && (pet.ImmuneStatus & (1 << (status - 1))) != 0;
		if (status == 1 && pet.SkillIds.Contains((ushort)3744) ||
			status == 13 && pet.SkillIds.Contains((ushort)3452) || pet.Shield > 0 && BloodRules.HasAwakenedTalent(pet, 105)) return true;
		if (status is 7 or 10 && pet.Guards.Any(guard => guard.SkillId == GuardLifecycleMechanics.SoulPassiveSource)) return true;
		return pet.Guards.Any(guard => guard.Active && (!guard.CountdownUnknown || guard.MinimumTurns > 0) && Covers(guard.Scope, status));
	}

	internal static bool Covers(string scope, byte status) => status == 0 ? scope == "AllAbnormal" : scope switch
	{
		"ControlOnly" => BuffNames.IsControl(status),
        "AllAbnormal" or "ControlAndCurse" or "AllExceptBurn" or "AllExceptPoisonParasite" or "AllExceptCurse" => true,
		"ControlExceptBind" or "ControlExceptBindAndDebuff" => status != 13,
		"PureShield" => status is 1 or 4,
		"SleepFreezeFear" => status is 1 or 4 or 8,
		"SleepFreezeFearBindAndDebuff" => status is 1 or 4 or 8 or 13,
		"ConfusionAndCurse" => status == 7,
		"ControlExceptConfusion" => status != 7,
		_ => false
	};
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

internal static class AdviceMatchup
{
	internal static bool HasSketchBoost(SpiritState source, SpiritState target) =>
		source.TalentDisplayMarks.Values.Any(mark => mark.Key == "morpheus_sketch") &&
		target.TalentDisplayMarks.Values.Any(mark => mark.Key == "morpheus_color" && mark.Count != "?");

	internal static void ObserveContract(SpiritState actor, AttackResInfo attack)
	{
		actor.ContractSelfDamage = 0;
		if (attack.SkillId != 3209 || attack.IsMiss || actor.MaxHp == 0) return;
		foreach (var effect in attack.AttackAffects)
		{
			if (effect.Id != attack.OffenseId || effect.Index != actor.Index || effect.HpVar.HpV >= 0) continue;
			if (Math.Abs(effect.HpVar.HpLeft * 5 - actor.MaxHp * 2) >= 5) continue;
			actor.ContractSelfDamage = -effect.HpVar.HpV;
			break;
		}
	}

	private static int Ready(SpiritState pet, ushort skill)
	{
		int slot = Array.IndexOf(pet.SkillIds, skill);
		return slot >= 0 && pet.KnownPpAt(slot) > 0 ? slot + 1 : 0;
	}

	internal static BattleAdvice? FragranceLine(BattleState state, bool danger)
	{
		if (state.MyActive is not { Id: 2908, Died: false } mine || state.RivalActive is not { Id: 3446, Died: false } rival ||
			!state.Bar.CanAttack || state.Weather.ActiveId == 7 || !mine.SkillIds.Contains((ushort)2590) || Ready(rival, 3995) == 0) return null;
		bool guarded = mine.Guards.Any(guard => guard.SkillId == 2590 && (guard.Active || guard.CountdownUnknown));
		int field = state.Weather.ActiveId;
		int guardSlot = Ready(mine, 2590);
		if (guardSlot > 0 && field == 1 && (danger || mine.Hp * 4 <= mine.MaxHp * 3))
			return new(guardSlot, "千古先回血改暴晒，仍防后手浴火重铺");
		if (!guarded && guardSlot > 0 && field == 16 && state.Weather.Remaining >= 2)
			return new(guardSlot, "趁芬芳开千古，挡后手暴晒");
		if (danger || mine.Hp * 2 <= mine.MaxHp) return null;
		int poem = Ready(mine, 2591);
		if (poem > 0 && (field is 0 or 100 || field == 16 && state.Weather.Remaining == 1) &&
			(guarded || guardSlot > 0) && state.LastRivalSkillId != 3994)
			return new(poem, field == 16 ? "尝试鸿篇续芬芳，拆魔攻" : "尝试鸿篇铺芬芳，再开千古");
		return null;
	}

	internal static BattleAdvice? ContractLine(BattleState state, BattleForecast forecast)
	{
		if (state.MyActive is not { Id: 3147, MaxHp: > 0 } mine || state.RivalActive is not { Id: 3004, Died: false } rival ||
			state.Weather.ActiveId == 7 || !BloodRules.HasAwakenedTalent(mine, 66)) return null;
		int dragon = Ready(mine, 1540);
		if (dragon == 0) return null;
		if (mine.ContractSelfDamage > 0 && !forecast.InDanger && rival.Shield == 0)
			return new(dragon, "借契约闪避，苍龙增威收尾");
		int contract = Ready(mine, 3209);
		if (contract == 0 || mine.Hp * 5 <= mine.MaxHp * 2 || forecast.Finisher != null ||
			forecast.Control?.AtRisk.Contains(contract) == true || (forecast.LethalBeforeMove & (1 << contract)) != 0) return null;
		int song = Array.IndexOf(rival.SkillIds, (ushort)2797);
		if (song >= 0 && rival.KnownPpAt(song) != 0 && mine.Hp - mine.MaxHp * 2 / 5 <= 60 + (mine.MaxHp - mine.Hp) * 15 / 100) return null;
		return new(contract, "契约抢先取闪避，接苍龙");
	}

	internal static (int Layers, SpiritState[] Bench, SpiritState? Smallest, SpiritState? Sketch) SupplyTargets(BattleState state, int slot, SpiritState? entering = null)
	{
		var artist = entering ?? state.MyActive!;
		int layers = Math.Max(0, artist.KnownPpAt(slot).GetValueOrDefault() - (artist.ExtraPp ? 1 : 0));
		var bench = state.MySpirits.Where(pet => pet.Index != artist.Index && pet.Hp > 0).ToArray();
		var smallest = bench.Any(pet => pet.MaxHp == 0) ? null : bench.MinBy(pet => (pet.MaxHp, pet.Index));
		var sketches = bench.Where(pet => pet.TalentDisplayMarks.Values.Any(mark => mark.Key == "morpheus_sketch")).ToArray();
		var sketch = entering != null && state.MyActive is { Died: false } leaving
			? BloodRules.HasAwakenedTalent(artist, 114) ? leaving : null
			: sketches.Length == 1 ? sketches[0] : null;
		return (layers, bench, smallest, sketch);
	}

	private static string Supply(BattleState state, int slot, CombatCatalog catalog, SpiritState? entering = null)
	{
		var (layers, bench, smallest, sketch) = SupplyTargets(state, slot, entering);
		string Target(SpiritState? pet) => pet == null ? "未确认" : $"{pet.Index}号";
		var lines = new List<string> { entering == null ? $"雕龙实放{layers}层" : $"{entering.Index}号换入若未再被额耗，雕龙预计{layers}层" };
		if (layers < 3) return lines[0] + "，不回队友PP";
		lines.Add("3档→" + Target(smallest));
		if (layers >= 5) lines.Add("5档→" + Target(sketch));
		foreach (var ally in bench.Where(pet => pet == smallest || layers >= 5 && pet == sketch))
		{
			var changes = new List<string>();
			for (int index = 0; index < 4; index++)
			{
				ushort id = ally.SkillIds[index];
				if (id is 0 or 3748) continue;
				if (ally.KnownPpAt(index) is not byte pp || catalog.Skill(id) is not { PpMax: > 0 } skill)
				{ changes.Add($"[{index + 1}]未知"); continue; }
				int gain = (ally == smallest ? (skill.PpMax + 3) / 4 : 0) +
					(layers >= 5 && ally == sketch ? (skill.PpMax * 15 + 99) / 100 : 0);
				if (pp < skill.PpMax && (entering == null || pp <= 1)) changes.Add($"[{index + 1}]{pp}→{Math.Min(skill.PpMax, pp + gain)}");
			}
			lines.Add($"{ally.Index}号" + (changes.Count == 0 ? entering == null ? "无可补槽" : "无濒空槽" : string.Join(" ", changes)));
		}
		return string.Join("，", lines);
	}

	private static string ChangePp(SpiritState pet, bool restore, CombatCatalog catalog)
	{
		var slots = Enumerable.Range(0, 4).Where(slot => pet.SkillIds[slot] != 0).ToArray();
		if (slots.Length < 4 || slots.Any(slot => pet.KnownPpAt(slot) == null)) return "槽位待确认";
		int index = slots.MinBy(slot => (restore ? 1 : -1) * pet.KnownPpAt(slot)!.Value);
		int pp = pet.KnownPpAt(index)!.Value;
		var skill = catalog.Skill(pet.SkillIds[index]);
		if (skill is not { PpMax: > 0 }) return "槽位待确认";
		int after = skill.Id == 3748 ? pp : restore ? Math.Min(skill.PpMax, pp + 3) : Math.Max(0, pp - 3);
		return $"[{index + 1}]{skill.Name}{pp}→{after}";
	}

	internal static bool TomeFeedsConcert(SpiritState mine, SpiritState rival) =>
		mine.Id == 3004 && rival.Id == 3244 && BloodRules.HasAwakenedTalent(rival, OrpheusMechanics.Talent) &&
		mine.OrpheusStates is 64 or 128 && !mine.OrpheusTalentAssumed && Ready(rival, 3453) > 0 && Ready(mine, 2798) > 0;

	internal static string? HitRisk(BattleState state, CombatSkill move, CombatCatalog? catalog = null, int? field = null)
	{
		if (state.MyActive is not { } mine || state.RivalActive is not { Died: false } rival ||
			BattleAccuracy.Rule(move, mine, rival, field ?? state.Weather.ActiveId, state, catalog) == HitRule.Guaranteed) return null;
		if (rival.ContractSelfDamage > 0) return "契约旧闪避可能持续到对手下次出招";
		if (AdviceCloud.HitRisk(state, move, catalog) is { } cloud) return cloud;
		if (!rival.SkillIds.Contains((ushort)2398)) return null;
		if (state.RivalHistory.Current(state.Round, rival).ColdHit)
			return "上轮寒音命中，若先于对手下次出招仍可能撞闪避";
		if (!VioletRules.Available(rival, 2398)) return null;
		int priority=VeilRules.Priority(mine,move,false,state.Weather.ActiveId);
		int cold=BindRules.Priority(11,BindRules.Active(rival));
		bool earlier = state.ForcedMineFirst is bool first ? !first :
			state.Weather.ActiveId == 7 ? priority > cold : priority < cold;
		return earlier ? "11寒音若先命中则闪避并波及全队" : null;
	}

	internal static int RescueBeforeMountain(BattleState state, SpiritState pet)
	{
		if (state.RivalActive is not { Id: 3300, Died: false } giant || Ready(giant, 1768) == 0 ||
			state.ForcedMineFirst == false || state.Weather.ActiveId == 7 || pet.Hp == 0 || pet.Hp * 2 >= pet.MaxHp ||
			!state.MySpirits.Any(ally => ally.Index != pet.Index && ally.Hp > 0 && ally.Hp < ally.MaxHp)) return 0;
		return Ready(pet, 1401);
	}

	private static string? LastStand(BattleState state, SpiritState pet)
	{
		if (pet.Hp == 0 || pet.Hp * 2 >= pet.MaxHp || Ready(pet, 1401) == 0) return null;
		bool critical = pet.Hp * 4 <= pet.MaxHp;
		int heal = pet.MaxHp * (critical ? 2 : 1) / 5;
		int recovery = state.MySpirits.Where(ally => ally.Hp > 0 && ally.MaxHp > ally.Hp)
			.Sum(ally => Math.Min(heal, ally.MaxHp - ally.Hp));
		return $"{pet.Index}号按当前血线11绝境群删{(critical ? 3 : 2)}、威力+{(critical ? 100 : 50)}，全体每只回约{heal}，按缺口合计约{recovery}（未计增减疗）；核对出手前血线、先控和反序";
	}

	internal static string? Describe(BattleState state, CombatCatalog? catalog)
	{
		if (catalog == null || state.RivalActive is not { Died: false } rival) return null;
		var mine = state.MyActive!;
		var notes = new List<string>();
		if (mine.Id==2542 && !mine.Died && VioletRules.Available(mine,1955))
			notes.Add($"我刀妹暗月按当前负面需敌精力<{LunaRules.Threshold(LunaRules.Negative(mine))}，否则定删最近已用招4PP");
		if (rival.Id==2542 && VioletRules.Available(rival,1955))
			notes.Add($"敌刀妹暗月12速，目前我精力<{LunaRules.Threshold(LunaRules.Negative(rival))}会触发9999固伤");
		if (mine.Id == 3406 && !mine.Died)
			notes.Add(rival.Id == 3406 ? "迪斯内战优先互废，巨口空后仍查呼啸补槽，保留拦截后排的资源" :
				"迪斯拦截消耗，先查贪吃和锁定归属，敌关键技能难续后重新比较换人");
		if (rival.Id == 3406 && !rival.Died)
			notes.Add("防巨口锁定后定删4，单段爆发遇贪吃200限伤，另算固伤与血月回复");
		if (VeilRules.Describe(state, mine, true) is { } myVeil) notes.Add(myVeil);
		if (VeilRules.Describe(state, rival, false) is { } theirVeil) notes.Add(theirVeil);
		if (AdviceCloud.Describe(state) is { } cloud) notes.Add(cloud);
		if (VioletRules.Describe(state) is { } violet) notes.Add(violet);
		if (!mine.Died && state.MySpirits.Count(p => p.Index != mine.Index && p.Hp > 0 && p.Hp * 4 <= p.MaxHp) >= 3)
		{
			foreach (var ally in state.MySpirits.Where(p => BattleAdvisor.CanEnter(state, p)))
				if (LastStand(state, ally) is { } heal)
					notes.Add("后排多人濒危，提前找群疗换点：" + heal + "。先扣换前全队伤害，核对敌方快招、续段和倒疗，不保证能出手");
		}
		if (HarpyEagleRules.Describe(mine, rival, state.Round) is { Length: > 0 } ownEagle) notes.Add("我方食猴鹰" + ownEagle);
		if (!mine.Died && HarpyEagleRules.Describe(rival, mine, state.Round) is { Length: > 0 } enemyEagle) notes.Add("对方食猴鹰" + enemyEagle);
		if (mine.Died)
		{
			foreach (var candidate in state.MySpirits.Where(pet => BattleAdvisor.CanEnter(state, pet)))
				if (LastStand(state, candidate) is { } reply) notes.Add("补位比较：" + reply);
		}
		else if (state.Bar.CanAttack && LastStand(state, mine) is { } activeReply) notes.Add(activeReply);
		if (!mine.Died && mine.Id == 3244 && rival.Id == 3300 && Ready(rival, 1768) > 0)
		{
			int stages = rival.Stages.Sum(stage => Math.Max(0, stage));
			notes.Add($"泰山克制，当前正强化{stages}级，基础计威{Math.Min(420, 120 + 50 * stages)}，另有30%固伤" +
				(Ready(rival, 3651) > 0 ? "；极矩可继续强化" : "") + (Ready(rival, 3650) > 0 ? "；14电荷能先于刻角回血" : "") +
				"；若无稳杀趁能扛到8速先撤，已进击倒线换宠也可能来不及");
		}
		if (!mine.Died && mine.Id == 3004 && rival.Id == 3244 && BloodRules.HasAwakenedTalent(rival, OrpheusMechanics.Talent))
		{
			if (FixedDamageForecast.Concert(rival, mine))
				notes.Add("阿努已被协奏，换下不解除；敌向主动招删回，不能收或断时优先换未协奏队友，防流徵打新宠");
			else if (TomeFeedsConcert(mine, rival))
				notes.Add("典籍撞引商同速会叠满协奏，比较提前转场与断招，不为群删送满");
		}
		if (!mine.Died && HardControl.StopsCommand(state,mine))
			notes.Add("我方硬控期间不能主动出招或换宠，按四次停动推演，阵亡后独立补位");
		if (rival.Id == 3446 && rival.Stages[2] >= 2)
		{
			foreach (var pet in state.MySpirits.Where(p => p.Id == 3446 && !p.Died && Ready(p, 3995) > 0))
			{
				bool active = pet.Index == state.MyActiveIndex;
				if (active ? !state.Bar.CanAttack : !BattleAdvisor.CanEnter(state, pet)) continue;
				string entry = active ? "在场" : mine.Died ? "补位后" : "主动换先算8速前原宠承伤和敌新状态，下轮";
				string order = state.ForcedMineFirst == false || state.Weather.ActiveId == 7
					? "有强制后手或反序，先查能否扛住" : "同11核对速度，能抢先就先清强压威力，敌后手11重新升到+1";
				int soul = Array.IndexOf(rival.SkillIds, (ushort)3993);
				string risk = soul >= 0 && rival.KnownPpAt(soul) == 0
					? "敌13已空，仍查旧减伤和蓄满" : "防敌13先回复、开减伤并打伤，不能按裸血判杀";
				notes.Add($"敌巨魔魔攻+{rival.Stages[2]}，{pet.Index}号巨魔{entry}优先比较11拦截。{order}。{risk}");
			}
		}
		if (!mine.Died && mine.Id == rival.Id)
			notes.Add(MirrorPp.Describe(mine, rival, catalog, state.Weather.ActiveId));
		if (!mine.Died && state.Bar.CanAttack && Ready(mine, 2797) > 0 && rival.MaxHp > 0 && rival.Buffs.Any(buff => buff.Id == 8))
		{
			int damage = FixedDamageForecast.Requiem(rival, state.Weather.ActiveId);
			var bench = state.RivalSpirits.Where(pet => pet.Index != rival.Index && pet.Hp > 1)
				.Select(pet => $"{pet.Index}号{pet.Hp}→{Math.Max(1, pet.Hp - damage)}").ToArray();
			if (bench.Length > 0) notes.Add($"有恐惧记录，核实是否仍受控；续曲单段波及粗估{damage}（未计减免）：" + string.Join("，", bench));
		}
		if (!mine.Died && mine.Id == 2908 && rival.Id == 3446 && mine.SkillIds.Contains((ushort)2591))
		{
			bool guarded = mine.Guards.Any(guard => guard.SkillId == 2590 && (guard.Active || guard.CountdownUnknown));
			if (state.Weather.ActiveId == 16)
				notes.Add($"芬芳余{state.Weather.Remaining}，覆盖时浴火不能开暴晒；" +
					(!guarded && Ready(mine, 2590) > 0 && state.Weather.Remaining >= 2 ? "优先13千古吃召唤失败加成，不连9" :
					state.Weather.Remaining == 1 ? "比较9续场清强和11断浴火；防吞光记录" : "不为铺场重复9，比较11压PP收尾"));
			else if (Ready(mine, 2591) > 0)
				notes.Add(AdviceField.CanSummon(state.Weather.ActiveId,16,catalog)
					? "无天气且可开环境：比较9芬芳减威力，再开千古；仍查能否扛到9并命中"
					: state.Weather.ActiveId == 18
						? "陨石使史妹物理威力伤害减50%，9不能顶成芬芳；比较留场减伤与11定删"
						: "当前天气或锁场阻止9开芬芳；先核对清场机会，不预支环境减伤");
		}
		if (mine.Id == 3338 && !mine.Died && state.Bar.CanAttack && Ready(mine, 3748) is > 0 and var release)
			notes.Add(Supply(state, release - 1, catalog));
		foreach (var artist in state.MySpirits.Where(pet => BattleAdvisor.CanEnter(state, pet) && Ready(pet, 3748) > 0))
			notes.Add(Supply(state, Ready(artist, 3748) - 1, catalog, artist));
		if (rival.Id == 2908 && !mine.Died && rival.Guards.Any(guard => guard.Active && guard.SkillId == 2590))
		{
			var targets = state.MySpirits.Where(pet => BattleAdvisor.CanEnter(state, pet)).ToArray();
			if (targets.Length > 0) notes.Add("千古次回合起若变化PP下降且判换宠，按现槽模拟（结算重排）：敌" + ChangePp(rival, true, catalog) +
				"；换入" + string.Join("，", targets.Select(pet => $"{pet.Index}号" + ChangePp(pet, false, catalog))));
		}
		return notes.Count == 0 ? null : string.Join("；", notes);
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace MxClient.Core.Combat;

internal sealed record AdviceStrategy(string Teams, string OpponentPp, string Guards, string? Trade,
	[property: JsonIgnore] BattleAdvice? Exchange, [property: JsonIgnore] int PreserveMask)
{
	[JsonIgnore] internal bool CanUseSacrifice { get; init; }
	[JsonIgnore] internal int SupportMask { get; init; }
	internal bool ReserveSupport(int index) => (SupportMask & (1 << index)) != 0;
	private static readonly Regex AllyRecovery = new(
		@"(?:回复|恢复|治疗)(?:我方|己方|友方)?(?:场下|存活|全体|所有|其他){0,3}(?:队友|宠物|全体)(?:技能|各技能|少量|部分)?(?:精力|PP)|(?:为|给)(?:我方|己方|友方|场下)?[^，。；]{0,14}队友(?:额外)?(?:回复|恢复)(?:少量|部分|技能|各技能)?(?:精力|PP)");

	internal static bool IsSupport(SpiritState pet, CombatCatalog catalog)
	{
		if (pet.SkillIds.Contains((ushort)3748) || BloodRules.HasAwakenedTalent(pet, 114)) return true;
		int sources = 0;
		bool dedicated = false;
		foreach (var id in pet.SkillIds.Distinct())
		{
			if (catalog.Skill(id) is not { } move || !AllyRecovery.IsMatch(move.Description)) continue;
			sources++;
			dedicated |= move.DamageType == 3;
		}
		if (pet.TalentLevel > 0 && Codex.TalentDesc(pet.TalentId) is { } talent && AllyRecovery.IsMatch(talent.Des)) sources++;
		return sources >= 3 || dedicated && sources >= 2;
	}

	internal bool Preserve(int index) => (PreserveMask & (1 << index)) != 0;

	internal static string Pp(SpiritState pet, int slot) => pet.KnownPpAt(slot) switch
	{
		0 => "PP耗尽", 1 => "最后1PP", byte remaining => $"余{remaining}PP",
		_ => pet.DisplayPpAt(slot) is byte estimate ? $"估{estimate}PP，PP未确认" : "PP未确认"
	};

	internal static AdviceStrategy Evaluate(BattleState state, CombatCatalog? catalog, AdviceControl? control,
		bool danger, bool fasterLethal, bool hasFinisher)
	{
		var mine = state.MyActive!;
		var rival = state.RivalActive!;
		var allies = state.MySpirits.Where(Alive).ToArray();
		var enemies = state.RivalSpirits.Where(Alive).ToArray();
		int field = state.Weather.ActiveId;
		int preserve = 0;
		int supports = 0;
		var roles = new List<string>();
		bool HasLoop(SpiritState pet) => pet.Id == OrpheusMechanics.Species && Enumerable.Range(0, 4).Any(slot =>
			pet.SkillIds[slot] is 3454 or 3456 && pet.DisplayPpAt(slot) > 0);
		if (enemies.Any(enemy => enemy != rival && HasLoop(enemy)))
		{
			foreach (var ally in allies.Where(HasLoop))
			{
				preserve |= 1 << ally.Index;
				roles.Add($"{ally.Index}号俄尔留给敌方俄尔互废，保留删回槽，不为普通消耗提前交");
			}
		}
		if (catalog != null)
		{
			foreach (var ally in allies.Where(ally => ally != mine && IsSupport(ally, catalog)))
			{
				roles.Add($"{ally.Index}号奶妈留后期，优先救关键PP，不为一般掉血换上");
				if (allies.Length > 3 && enemies.Length > 2) supports |= 1 << ally.Index;
			}
			foreach (var target in enemies.Where(enemy => enemy.Index != rival.Index))
			{
				var defender = catalog.Spirit(target.Id);
				if (defender == null) continue;
				var answers = allies.Where(ally => Enumerable.Range(0, 4).Any(slot => ally.KnownPpAt(slot) > 0 &&
					catalog.Skill(ally.SkillIds[slot]) is { PowerValue: > 0 } attack &&
					BattleMatchup.Relation(attack.Property, defender, field, BloodRules.HasAwakenedTalent(ally, 118)) > 0)).Take(2).ToArray();
				if (answers.Length != 1) continue;
				preserve |= 1 << answers[0].Index;
				roles.Add($"{answers[0].Index}号是对敌{target.Index}号唯一已知克制点");
			}
		}
		string teams = $"存活{allies.Length}对{enemies.Length}" + (roles.Count == 0 ? "" : "；" + string.Join("，", roles));
		var balances = new List<string>();
		var guards = new List<string>();
		foreach (var pet in new[] { mine, rival })
		{
			if (pet.Died) continue;
			var options = new List<string>();
			for (int slot = 0; slot < 4; slot++)
			{
				if (catalog?.Skill(pet.SkillIds[slot]) is not { } move) continue;
				string pp = Pp(pet, slot);
				if (pet == rival) balances.Add($"{move.Name}{pp}");
				if (AdviceGuard.For(pet, move, field) is { } guard)
					options.Add($"[{slot + 1}]{move.Name}·{guard.Label}·{pp}");
			}
			guards.Add((pet == mine ? "我方" : "对方") + AdviceGuard.Status(pet) + (options.Count == 0 ? "" : "：" + string.Join("，", options)));
		}
		string? trade = null;
		BattleAdvice? exchange = null;
		bool canUseSacrifice = false;
		int index = Array.IndexOf(mine.SkillIds, (ushort)1429);
		if (index >= 0 && !mine.Died && !rival.Died && state.Bar.CanAttack && catalog?.Skill(1429) is { } sacrifice)
		{
			int bench = enemies.Count(enemy => enemy.Index != rival.Index);
			bool depleted = !Enumerable.Range(0, 4).Any(slot => BattleAdvisor.Available(mine, slot) &&
				catalog.Skill(mine.SkillIds[slot]) is { PowerValue: > 0 });
			bool exposed = danger || mine.Hp * 3 <= mine.MaxHp || depleted;
			bool soleAnswer = (preserve & (1 << mine.Index)) != 0;
			bool reduced = rival.Guards.Any(guard => guard.Active && guard.SkillId is 2397 or 3993 or 3997 or 3915) ||
				FixedDamageForecast.Protected(rival, 3463) && HarpyEagleRules.Positive(rival) > 0;
			bool bloodMoon = field == 13 && catalog.Spirit(mine.Id)?.Features.Contains(16) == true;
			bool healingLimited = mine.HealingRate is not (null or 0 or 100) || mine.TalentDisplayMarks.Values.Any(mark => mark.FlatHealingReduction);
			bool weatherRisk = bloodMoon && Enumerable.Range(0, 4).Any(slot => rival.KnownPpAt(slot) != 0 &&
				rival.SkillIds[slot] is 2796 or 3452 or 3463 or 3650 or 3991);
			bool revival = bloodMoon && !healingLimited && !weatherRisk;
			canUseSacrifice = mine.KnownPpAt(index) > 0 && (allies.Length > 1 || revival && !fasterLethal && control?.AtRisk.Contains(index + 1) != true);
			bool canRecover = mine.Hp * 2 <= mine.MaxHp && Enumerable.Range(0, 4).Any(slot =>
				mine.SkillIds[slot] == 3208 && mine.KnownPpAt(slot) > 0 && control?.AtRisk.Contains(slot + 1) != true);
			int? cap = BattleMatchup.PerHitCap(rival);
			bool possibleLimit = rival.Hp > 180 && rival.Guards.Any(guard => guard.Active && guard.SkillId == 2208);
			int bonus = 70 * Math.Max(0, (int)mine.Stages[0]);
			string? avoid = mine.KnownPpAt(index) is not > 0 ? Pp(mine, index) :
				allies.Length <= 1 ? (bloodMoon ? "最后一宠，须确认能复活且不被补刀" : "我方最后一宠") : hasFinisher ? "优先无损收尾" :
				control?.AtRisk.Contains(index + 1) == true ? "可能先被控" : fasterLethal ? "对方可能先击倒" :
				cap < rival.Hp ? "单段限伤，无法直接击倒" :
				possibleLimit ? "青天若在过半血时开启，原180限伤可能仍在" :
				canRecover && rival.Hp * 2 > rival.MaxHp ? "敌过半，先比较焚血续航" :
				reduced || rival.AbsorbingShield > 0 ? "有减伤或护盾" : !exposed ? "仍可正常作战" :
				soleAnswer && !danger && !depleted ? "保留唯一克制点" :
				bench == 0 && !danger ? "无波及收益" :
				rival.Hp * 2 > rival.MaxHp && (mine.Hp * 3 > mine.MaxHp || mine.Stages[0] < 1) ? "对方精力高，换子不稳" : null;
			string cost = !bloodMoon ? "耗尽自身精力，无血月复活" : weatherRisk ? "对方可先手改掉血月，不能保底回80" :
				healingLimited ? "血月回复受限，不能保底复活" : "血月下行动后可回80复活，核对改天气、减疗和补刀";
			trade = $"天魔解体{sacrifice.Speed}速，{cost}，固伤0.6×裸物攻+[{bonus + 55},{bonus + 80}]，敌{rival.Hp}血、盾{rival.AbsorbingShield}，可波及{bench}只；" +
				(cap is int limit ? $"单段上限{limit}；" : "") +
				(avoid ?? "可尝试换子，同速、减伤或换宠可能落空，非必杀");
			if (avoid == null) exchange = new(index + 1, revival ? "天魔波及，血月可回80" : $"尝试换子，波及{bench}只，非必杀");
		}
		return new(teams, string.Join("，", balances), string.Join("；", guards), trade, exchange, preserve | supports)
			{ CanUseSacrifice = canUseSacrifice, SupportMask = supports };

		static bool Alive(SpiritState pet) => pet.Id > 0 && pet.Index is >= 1 and <= 6 && pet.Hp > 0;
	}
}

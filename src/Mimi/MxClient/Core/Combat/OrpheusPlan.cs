using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed record OrpheusPlan(string Focus, string? Scales = null)
{
	internal BattleAdvice? Suggestion { get; init; }

	internal static OrpheusPlan? Build(BattleState state, CombatCatalog? catalog, RivalIntent? intent,
		AdviceControl? control, bool danger, bool possibleKill, bool twoHits)
	{
		var mine = state.MyActive!;
		var rival = state.RivalActive!;
		if (mine.Id != OrpheusMechanics.Species || intent == null || catalog == null || !state.Bar.CanAttack ||
			!BloodRules.HasAwakenedTalent(mine, OrpheusMechanics.Talent)) return null;
		if (possibleKill) return new("有击倒机会，先验伤害下限、先回及续段，别为协奏放弃收头");
		if (danger || control?.PriorityThreat != null) return new("先验保命、断招和换宠");
		if (FixedDamageForecast.Concert(mine, rival)) return new("已经协奏，比较击杀和对敌删回");
		var own = Enumerable.Range(0, 4).Where(i => mine.KnownPpAt(i) > 0)
			.Select(i => catalog.Skill(mine.SkillIds[i])).OfType<CombatSkill>().ToArray();
		bool echo = mine.OrpheusEchoEndRound > state.Round;
		bool impaired = mine.Stages.Any(s => s < 0) || rival.Stages.Any(s => s < 0);
		var cut = own.FirstOrDefault(m => m.Id == 3455);
		bool pressure = cut != null && (twoHits || rival.Id == 2908 && (impaired || echo));
		if (pressure)
		{
			var plan = new OrpheusPlan("先算刻角连续压血强杀，核对续段、减伤和敌方回复，勿按两次静态估伤判稳杀");
			if (rival.Id == 2908 && impaired && FixedDamageForecast.Protected(mine, 3452) && !echo)
				return plan with { Suggestion = new(Array.IndexOf(mine.SkillIds, (ushort)3455) + 1, "负强化可触发刻角追加和续段，抢攻压血") };
			return plan;
		}
		ushort current = rival.OrpheusStates;
		if (rival.OrpheusTalentAssumed || (current & (current - 1)) != 0 || rival.Index is < 1 or > 6)
			return new("音阶未确定，按各分支比较，勿预支协奏");
		int Next(CombatSkill move, int enemySpeed, bool flow = false) => System.Numerics.BitOperations.Log2(
			OrpheusMechanics.AdvanceScales(current, rival.Index, true, OrpheusMechanics.ScaleBonus(move.Speed, enemySpeed), flow, false));
		var melody = own.FirstOrDefault(move => move.Id == OrpheusMechanics.FlowSkill);
		if (current <= 1) return new($"首次主动按目标{rival.Index}号起{rival.Index}层，不追同速" +
			(melody == null ? "" : $"，流徵必中，未先受伤可到{Next(melody, 0, true)}层"));

		int level = System.Numerics.BitOperations.Log2(current);
		var rivals = Enumerable.Range(0, 4).Where(i => rival.KnownPpAt(i) != 0)
			.Select(i => catalog.Skill(rival.SkillIds[i])).OfType<CombatSkill>()
			.OrderByDescending(m => m.Id == intent.Likely).DistinctBy(m => m.Speed).ToArray();
		var rows = new List<string>();
		foreach (var enemy in rivals)
		{
			var gains = new List<string>();
			foreach (var move in own)
			{
				int next = Next(move, enemy.Speed);
				int withFlow = move == melody ? Next(move, enemy.Speed, true) : next;
				string extra = withFlow > next ? $"({withFlow})" : "";
				if (next > level || extra.Length > 0) gains.Add($"{move.Name}{move.Speed}→{next}{extra}");
			}
			if (gains.Count > 0) rows.Add($"敌{enemy.Speed}速配" + string.Join("、", gains));
		}
		var result = new OrpheusPlan($"当前{level}层，难强杀时比较对速和错猜代价，8转协奏" +
			(echo ? "，先核续段抢杀" : ""), string.Join("。", rows));
		// A local tie-break is deliberately narrower than the model's branch table.
		if (echo || state.Weather.ActiveId == 7 || state.ForcedMineFirst == false ||
			rival.Id == 3244 || rival.Id == 3446 && rival.Stages[2] >= 2 || mine.Hp * 2 <= mine.MaxHp ||
			!mine.Guards.Any(g => g.SkillId == 3452 && g.Turns > 1 && !g.CountdownUnknown)) return result;
		// When there is no primary guess, only use a move covering every remaining disclosed priority.
		var guess = intent.Likely is uint likely ? catalog.Skill(likely) : null;
		if (guess == null && (rivals.Length == 0 || rival.SkillIds.Any(id => id == 0 || catalog.Skill(id) == null))) return result;
		int Worst(CombatSkill move) => rivals.Min(r => Next(move, r.Speed));
		int Expected(CombatSkill move) => guess == null ? Worst(move) : Next(move, guess.Speed);
		var reply = own.Where(m => m.Id is 3455 or 3456 && Expected(m) > level)
			.Where(m => BattleAccuracy.Rule(m, mine, rival, state.Weather.ActiveId, state, catalog) == HitRule.Guaranteed)
			.OrderByDescending(Expected).ThenByDescending(m => m.Speed == guess?.Speed)
			.ThenByDescending(m => rivals.Count(r => Next(m, r.Speed) > level)).ThenByDescending(m => m.Speed).FirstOrDefault();
		if (reply == null) return result;
		int slot = Array.IndexOf(mine.SkillIds, (ushort)reply.Id) + 1;
		if (((control?.TomeMissRisk ?? 0) & (1 << slot)) != 0 || control?.AtRisk.Contains(slot) == true) return result;
		string branch = guess == null ? "覆盖对面剩余招式" : $"若敌{guess.Name}{guess.Speed}速";
		return result with { Suggestion = new(slot, $"{branch}，{reply.Name}兼压血，音阶{level}→{Expected(reply)}") };
	}
}

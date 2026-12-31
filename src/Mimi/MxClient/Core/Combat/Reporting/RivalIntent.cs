using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

// Keep the first plausible command per settled round, even when a report arrives in pieces.
internal readonly record struct RivalHistory(uint Round, int Index, uint Species, ushort Last, ushort Previous, ushort Third, ushort Fourth, int ColdLoss = 0, bool ColdHit = false)
{
	internal RivalHistory Observe(uint round, SpiritState actor, int index, uint skill, int coldLoss = 0, bool missed = false)
	{
		if (index != actor.Index || skill is 0 or > ushort.MaxValue || !actor.SkillIds.Contains((ushort)skill)) return this;
		if (Index == index && Species == actor.Id)
		{
			if (round <= Round) return this;
			if (round == Round + 1) return new(round, index, actor.Id, (ushort)skill, Last, Previous, Third, coldLoss, skill == 2398 && !missed);
		}
		return new(round, index, actor.Id, (ushort)skill, 0, 0, 0, coldLoss, skill == 2398 && !missed);
	}

	internal RivalHistory Current(uint round, SpiritState actor) =>
		Round == round && Index == actor.Index && Species == actor.Id ? this : default;
}

internal sealed record RivalIntent(string Recent, uint? Likely, string Basis, string Alternatives)
{
	internal static RivalIntent? Predict(BattleState state, CombatCatalog? catalog, uint? lethal)
	{
		if (catalog == null || state.RivalActive is not { Died: false } rival || state.MyActive is not { Died: false } mine) return null;
		var history = state.RivalHistory.Current(state.Round, rival);
		string recent = string.Join("→", new[] { history.Fourth, history.Third, history.Previous, history.Last }
			.Where(id => id != 0).Select(id => catalog.Skill(id)?.Name ?? id.ToString()));
		if (rival.Eagle?.Continuing(state.Round) == true)
			return new(recent, 3464, "困兽续段独立判命中，仅固伤，不再恐惧", "若连招中断则重新判断");
		var moves = new List<(CombatSkill Move, byte? Pp)>();
		bool incomplete = false;
		for (int slot = 0; slot < 4; slot++)
		{
			if (catalog.Skill(rival.SkillIds[slot]) is not { } move) { incomplete = true; continue; }
			if (rival.KnownPpAt(slot) != 0) moves.Add((move, rival.KnownPpAt(slot)));
		}
		bool Ready(uint id) => moves.Any(m => m.Move.Id == id && m.Pp > 0);
		RivalIntent Guess(uint? id, string reason)
		{
			var other = moves.Where(m => m.Move.Id != id).Select(m => $"{m.Move.Name}{m.Move.Speed}" + (m.Pp == null ? "(PP?)" : "")).ToList();
			if (incomplete) other.Add("未明配招");
			if (state.RivalSpirits.Any(p => p.Index != rival.Index && p.Hp > 0)) other.Add("换宠");
			var lead = id is uint skill ? catalog.Skill(skill) : null;
			return new(recent, id, lead == null ? reason : $"{lead.Name}{lead.Speed}速，{reason}", string.Join("、", other));
		}
		if (!incomplete && moves.Count == 0) return Guess(null, "已知招全空，查换宠和回补");
		if (!incomplete && moves.Count == 1 && moves[0].Pp > 0) return Guess(moves[0].Move.Id, "仅此招有PP");
		if (Ready(2591) && !AdviceControl.Immune(mine, 1, state.Weather.ActiveId) &&
			!AdviceControl.Immune(mine, 13, state.Weather.ActiveId))
			return Guess(2591, "双控可999，低血必中按命中时比较，防控与抢杀分支并算");
		if (Ready(3744) && rival.Hp < rival.MaxHp && rival.Hp * 3 < rival.MaxHp &&
			!FixedDamageForecast.Protected(rival, 3744)) return Guess(3744, "15速可先回半血并逐段减伤");
		if (lethal is uint attack && Ready(attack)) return Guess(attack, "有抢杀机会，仍验先后手");
		if (history.ColdHit && Ready(2398) && state.MySpirits.Count(pet => pet.Index != mine.Index && pet.Hp > 1) >= 2)
			return Guess(2398, "上轮寒音命中，仍可闪避并波及多只，另防15铠甲");
		if (rival.MaxHp > 0 && rival.Hp * 2 <= rival.MaxHp && rival.HealingRate is null or 0 or 100)
		{
			var heal = moves.Where(m => m.Pp > 0 && (AdviceGuard.HealsOnUse(m.Move) || m.Move.Id is 2796 or 3452 or 3993 or 3650))
				.OrderByDescending(m => state.Weather.ActiveId == 7 ? -m.Move.Speed : m.Move.Speed).FirstOrDefault();
			if (heal.Move != null) return Guess(heal.Move.Id, "半血内可抢回复");
		}
		if (Ready(2590) && history.Last != 2590 && rival.Hp < rival.MaxHp &&
			!rival.Guards.Any(g => g.SkillId == 2590 && (g.Active || g.CountdownUnknown)))
			return Guess(2590, "已掉血且未见千古保护，可能重开减伤");
		if (Ready(2798) && !AdviceControl.Immune(mine, 8, state.Weather.ActiveId) && mine.ContractSelfDamage == 0)
			return Guess(2798, "我方露恐惧窗口");
		if (history.Last == history.Previous && Ready(history.Last)) return Guess(history.Last, "连续两轮同招");
		if (history.Last == history.Third && history.Previous == history.Fourth && Ready(history.Previous))
			return Guess(history.Previous, "连续四轮交替");
		if (history.Last == 2798 && Ready(2798) && FixedDamageForecast.Protected(rival, 2796) && mine.ContractSelfDamage == 0)
			return Guess(2798, "幽冥仍在，典籍可继续群删封后手或恐惧");
		return Guess(null, "依据不足，分支比较");
	}
}

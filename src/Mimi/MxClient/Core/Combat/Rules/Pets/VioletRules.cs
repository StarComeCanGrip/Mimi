using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

internal static class VioletRules
{
	internal const int Mist = 17;

	internal static bool Available(SpiritState pet, ushort id) =>
		Array.IndexOf(pet.SkillIds, id) is >= 0 and var slot && pet.KnownPpAt(slot) != 0;

	internal static int ColdSong(int maximumHp, int unboostedMagic) => (maximumHp + unboostedMagic) / 10;
	internal static int Counter(int lostHp, int spentPp) => Math.Max(0, lostHp) / 5 + 20 * Math.Max(0, spentPp);
	internal static int Delete(int maximum, bool hurtFirst) => (maximum * (hurtFirst ? 2 : 1) + 9) / 10;

	// Use a repeated bench delta as supporting evidence only. A 1 HP floor hides the full hit.
	internal static int CommonLoss(IEnumerable<int> losses) => losses.Where(n => n > 0)
		.GroupBy(n => n).Where(group => group.Count() >= 2).Select(group => group.Key).Take(2).ToArray()
		is [var loss] ? loss : 0;

	internal static int Observe(BattleState state, AttackResInfo attack)
	{
		if (attack.SkillId != 2398 || attack.IsMiss) return 0;
		foreach (var effect in attack.AttackAffects)
		{
			if (effect.Id != state.MyUin || !effect.HasAllHp) continue;
			return CommonLoss(state.MySpirits.Where(p => p.Index != state.MyActiveIndex && p.Index >= 1 &&
				p.Index <= effect.AllSpiritsHp.Count && effect.AllSpiritsHp[p.Index - 1] > 1)
				.Select(p => p.Hp - effect.AllSpiritsHp[p.Index - 1]));
		}
		return 0;
	}

	internal static int? RecoverSlot(SpiritState source)
	{
		int? best = null;
		for (int i = 0; i < 4; i++)
		{
			if (source.SkillIds[i] is 0 or 2399) continue;
			if (source.KnownPpAt(i) is not byte pp) return null;
			if (best == null || pp < source.KnownPpAt(best.Value)) best = i;
		}
		return best;
	}

	internal static bool TripleImmune(SpiritState target, int field) =>
		AdviceControl.Immune(target, 1, field) && AdviceControl.Immune(target, 4, field) &&
		AdviceControl.Immune(target, 8, field);

	internal static string Howl(SpiritState source, SpiritState target, CombatCatalog catalog, int field)
	{
		bool immune = TripleImmune(target, field);
		string effect = immune ? "三免，非强制清正强" : "下回合起禁锢两回合，本轮后手仍可动";
		string deletion = string.Join("/", target.SkillIds.Select(id => catalog.Skill(id)?.PpMax is > 0 and var max
			? $"{Delete(max, false)}→{Delete(max, true)}" : "?"));
		string recovery = RecoverSlot(source) is int slot ? $"第{slot + 1}槽" : "最低其他槽（同PP靠左）";
		return $"无视反弹，{effect}。群删各槽{deletion}，先受伤则威力130、取右值，否则{recovery}回2PP";
	}

	internal static BattleAdvice? Recommend(BattleState state, BattleForecast forecast)
	{
		var mine = state.MyActive!;
		var rival = state.RivalActive!;
		int field = state.Weather.ActiveId;
		if (field == 7 || state.ForcedMineFirst == false) return null;
		int Ready(ushort skill)
		{
			int slot = Array.IndexOf(mine.SkillIds, skill);
			return slot >= 0 && mine.KnownPpAt(slot) > 0 && forecast.Control?.AtRisk.Contains(slot + 1) != true &&
				(forecast.LethalBeforeMove & (1 << (slot + 1))) == 0 ? slot + 1 : 0;
		}
		if (mine.Id != 2792)
		{
			if (rival.Id != 2792 || !Available(rival, 2398) || forecast.InDanger ||
				Available(rival, 2399) && !TripleImmune(mine, field)) return null;
			if (mine.Id == 3300 && mine.Hp * 3 > mine.MaxHp && Ready(3651) is > 0 and var matrix)
				return new(matrix, "行动有保障，极矩必中穿闪压血，防寒音回补其他槽");
			if (mine.Id == 3446 && mine.Hp * 2 > mine.MaxHp && Ready(3994) is > 0 and var shadow)
				return new(shadow, "吞光必中穿闪压血，记招防复读，混乱成功才回补");
			return null;
		}

		if ((forecast.InDanger || mine.Hp * 2 <= mine.MaxHp) && Ready(2397) is > 0 and var armor)
			return new(armor, "铠甲先回半血，接威力反伤，仍核对斩杀");
		int howl = Ready(2399), song = Ready(2398);
		bool exposed = !TripleImmune(rival, field);
		bool pressure = state.RivalSpirits.Count(p => p.Index != rival.Index && p.Hp > 1) >= 2;
		if (song > 0 && (pressure || !exposed || forecast.InDanger))
			return new(song, field == Mist ? "寒音争取闪避波及，迷雾压PP" : "寒音争取闪避波及，挂标记防后手硬控");
		if (howl > 0 && !forecast.InDanger)
			return new(howl, exposed ? "恶灵逼防控，禁锢从下轮开始" : "恶灵清强群删，未先受伤可回最低其他槽");
		return song > 0 ? new(song, "寒音命中后闪避并波及全队") : null;
	}

	internal static string? Describe(BattleState state)
	{
		if (state.RivalActive is not { Died: false } rival) return null;
		if (Available(rival, 2398))
			return "寒音命中才有全队固伤和闪避。必中威力招可穿闪，命中后紫罗其他技能各回1PP。迷雾额耗或非迷雾后手倒疗与标记均必中，被标记者主动出招后会令紫罗方前宠混乱，硬控可能失效。换下被标记者解除标记。保护稳后比较现宠连攻和转巨魔，若逼出11接15，铠甲先行动会结束旧闪避，再算回血与反伤";
		if (Available(rival, 2399) && rival.SkillIds.Contains((ushort)2398))
			return "寒音暂空，恶灵若未先受伤可补最低其他槽，核对是否回到寒音";
		return null;
	}
}

using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal static class MirrorPp
{
	internal static int Balance(int pp, int maximum, bool first, int cost, int recover, int deleted)
	{
		if (!first) pp = Math.Max(0, pp - deleted);
		pp = Math.Min(maximum, Math.Max(0, pp - cost) + recover);
		return first ? Math.Max(0, pp - deleted) : pp;
	}

	internal static string Describe(SpiritState mine, SpiritState rival, CombatCatalog catalog, int field)
	{
		if (mine.Id == 3244) return OrpheusMirror.Describe(mine, rival, catalog, field);
		if (mine.Id == 3446 && mine.SkillIds.Contains((ushort)3993) && rival.SkillIds.Contains((ushort)3993))
		{
			string fire = field == 1 ? "暴晒已在，先动也吃增伤" :
				AdviceField.CanSummon(field, 1, catalog) ? "后手扛住才开暴晒，当次生效" : "场地挡暴晒";
			return $"巨魔内战双方携招魂免混乱诅咒。吞光只计打伤记招，防四回合内复读。互11先动压20威力，{fire}。" +
				$"魔攻我{mine.Stages[2]:+0;-0;0}敌{rival.Stages[2]:+0;-0;0}，先到+2可能被后手浴火清强追伤。核对招魂蓄满和定删2PP";
		}
		const ushort feather = 2209;
		bool Ready(SpiritState pet) => Array.IndexOf(pet.SkillIds, feather) is >= 0 and var slot && pet.KnownPpAt(slot) > 0;
		if (!Ready(mine) || !Ready(rival)) return "内战按实带删回槽比较先后手，保留断循环招；先确认能活到后手";
		string Other(SpiritState pet, SpiritState enemy)
		{
			int deleted = field != 6 || enemy.Shield > 0 ? 1 : 0;
			var slots = Enumerable.Range(0, 4).Where(slot => pet.SkillIds[slot] is not (0 or feather) && pet.KnownPpAt(slot) != null);
			return string.Join("/", slots.Select(slot =>
			{
				int pp = pet.KnownPpAt(slot)!.Value;
				if (catalog.Skill(pet.SkillIds[slot]) is not { PpMax: > 0 } skill) return "?";
				return $"[{slot + 1}]{Balance(pp, skill.PpMax, true, 0, 1, deleted)}或{Balance(pp, skill.PpMax, false, 0, 1, deleted)}";
			}));
		}
		return $"内战若双方吉光均命中、盾场不变，其他槽各自先或后：我{Other(mine, rival)}敌{Other(rival, mine)}；吉光不自回，miss仍回其他槽但不删";
	}
}

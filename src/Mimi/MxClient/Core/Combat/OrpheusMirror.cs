using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

internal static class OrpheusMirror
{
	private const ushort Flow = 3454, Verse = 3456;

	private static int? Pp(SpiritState pet, ushort skill)
	{
		int slot = Array.IndexOf(pet.SkillIds, skill);
		return slot < 0 ? null : pet.KnownPpAt(slot);
	}

	private static bool Concert(SpiritState target) => target.OrpheusStates == OrpheusMechanics.ConcertoState && !target.OrpheusTalentAssumed;
	private static bool Guarded(SpiritState pet) => pet.Guards.Any(guard => guard.SkillId == 3452 && guard.Turns > 1);

	internal static bool CanBreak(SpiritState mine, SpiritState rival)
	{
		if (!Concert(mine) || !Concert(rival) || !Guarded(mine) || !Guarded(rival)) return false;
		bool Last(ushort move, ushort other) => Pp(rival, move) is > 0 and <= 3 &&
			(Pp(rival, other) == 0 || !rival.SkillIds.Contains(other) && !rival.SkillIds.Contains((ushort)0));
		return Last(Verse, Flow) && Pp(mine, Flow) > 2 + (mine.ExtraPp ? 1 : 0);
	}

	internal static string Describe(SpiritState mine, SpiritState rival, CombatCatalog catalog, int field)
	{
		string Balance(SpiritState pet, ushort move) => Pp(pet, move)?.ToString() ??
			(pet.SkillIds.Contains(move) || pet.SkillIds.Contains((ushort)0) ? "?" : "缺");
		string Pair(SpiritState pet) => $"{Balance(pet, Flow)}/{Balance(pet, Verse)}";
		string line = $"内战8/9余PP我{Pair(mine)}敌{Pair(rival)}；留8断循环";
		if (!Concert(mine) || !Concert(rival)) return line + "，未确认双协奏，别预支删回";
		if (!Guarded(mine) || !Guarded(rival)) return line + "，免疫窗口不足，分开算异常与定删";
		if (field == 7) return line + "，反序另算";
		var branches = new List<string>();
		foreach (ushort first in new[] { Verse, Flow })
		{
			ushort second = first == Verse ? Flow : Verse;
			if (Pp(mine, first) is not > 0 || Pp(rival, second) is not > 0) continue;
			var mineAfter = Exchange(mine, first, second, catalog);
			var rivalAfter = Exchange(rival, second, first, catalog);
			branches.Add($"我{(first == Flow ? 8 : 9)}敌{(second == Flow ? 8 : 9)}→我{mineAfter}敌{rivalAfter}");
		}
		return branches.Count == 0 ? line : line + "；若9先8后、均成功行动且双异常失败，按现额耗估8/9（未计引商记录）：" + string.Join("；", branches);
	}

	private static string Exchange(SpiritState pet, ushort move, ushort opposing, CombatCatalog catalog)
	{
		const int targeted = 2;
		string Remaining(ushort skill)
		{
			if (Pp(pet, skill) is not int pp || catalog.Skill(skill) is not { PpMax: > 0 } info)
				return pet.SkillIds.Contains(skill) || pet.SkillIds.Contains((ushort)0) ? "?" : "缺";
			int loss = opposing == Verse ? 2 : 1 + (skill == move ? targeted : 0);
			int cost = skill == move ? (pet.ExtraPp ? 2 : 1) : 0;
			return MirrorPp.Balance(pp, info.PpMax, move == Verse, cost, skill == move ? 0 : 1, loss).ToString();
		}
		return $"{Remaining(Flow)}/{Remaining(Verse)}";
	}
}

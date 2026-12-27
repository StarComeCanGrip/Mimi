using System;
using System.Linq;

namespace MxClient.Core.Combat;

public static class GuardConditionalRules
{
	public static int? ResolveTeamDuration(uint skillId, CombatModel model, CombatCatalog? cat, uint casterUin, int casterIndex)
	{
		if (skillId is not (3121 or 3303) || model == null || cat == null || model.StartedAt == default ||
			casterUin == 0 || casterIndex is < 1 or > 6) return null;
		var team = casterUin == model.MyUin ? model.MySpirits : casterUin == model.RivalUin ? model.RivalSpirits : null;
		if (team == null || team.Count is < 1 or > 6 || casterIndex > team.Count) return null;
		int occupied = 0;
		foreach (var spirit in team)
		{
			if (spirit.Id == 0 || spirit.Index < 1 || spirit.Index > team.Count) return null;
			int slot = 1 << spirit.Index;
			if ((occupied & slot) != 0) return null;
			occupied |= slot;
		}

		int requiredElement = skillId == 3121 ? 4 : 7;
		int matching = 0;
		foreach (var spirit in team)
		{
			if (skillId == 3121 && spirit.Index == casterIndex) continue;
			var elements = cat.Spirit(spirit.Id)?.Features;
			if (elements == null || elements.Length is < 1 or > 2 || elements.Any(element => element is < 1 or > 21)) return null;
			if (elements.Contains(requiredElement)) matching++;
		}
		return (skillId == 3121 ? 4 : 5) + Math.Min(3, matching);
	}
}

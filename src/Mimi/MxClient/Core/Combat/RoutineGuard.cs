using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

public static class RoutineGuard
{
	public const int MinLevel = 20;

	public static TeamPet? Lead(IReadOnlyList<TeamPet>? team) => team?.MinBy(pet => pet.Slot);

	public static RoutineGate CheckTeam(IReadOnlyList<TeamPet>? team)
	{
		var lead = Lead(team);
		if (lead == null) return RoutineGate.Block("还没收到 0xB061A 队伍快照：进一次宠物/背包界面刷新，再点这个按钮");
		if (lead.Level is > 0 and < MinLevel)
			return RoutineGate.Block($"首发 Lv{lead.Level} < {MinLevel}：低等级队会被服务端拒绝、客户端卡在结算（实测 Lv6~10）");
		return RoutineGate.Pass;
	}

	public static RoutineGate CheckPreset(IReadOnlyList<TeamPet>? team, RoutinePreset preset, IEnumerable<WpeStep>? frames)
	{
		var gate = CheckTeam(team);
		if (gate.Blocked) return gate;
		var lead = Lead(team)!;
		if (preset.Species != 0 && lead.Species != (int)preset.Species)
			return RoutineGate.Block($"首发不是「{preset.Name}」要的宠物（0x{preset.Species:X}）：先把它换到 1 号位");
		if (preset.Skills.Length > 0 && lead.Skills.Count > 0 && !preset.Skills.Any(id => lead.Skills.Any(skill => skill.Id == id)))
		{
			string skills = string.Join("/0x", preset.Skills.Select(id => id.ToString("X")));
			return RoutineGate.Block($"首发没有「{preset.Name}」要的技能（0x{skills}）：脚本按别的技能组录的");
		}
		return CheckRequirements(team!, RoutineNeeds.Of(preset.Name, frames));
	}

	private static RoutineGate CheckRequirements(IReadOnlyList<TeamPet> team, RoutineNeeds needs)
	{
		foreach (var swap in needs.Swaps)
		{
			var source = CheckSwapSlot(team, swap.From);
			if (source.Blocked) return source;
			var target = CheckSwapSlot(team, swap.To);
			if (target.Blocked) return target;
		}
		foreach (var (slot, skillId) in needs.Skills)
		{
			var pet = team.FirstOrDefault(member => member.Slot == slot);
			if (pet == null) return RoutineGate.Block($"脚本要在 {slot} 号位出招，队伍里没有这只");
			if (pet.Skills.Count == 0) continue;
			var skill = pet.Skills.FirstOrDefault(candidate => candidate.Id == skillId);
			if (skill.Id == 0) return RoutineGate.Block($"{slot} 号位没有技能 0x{skillId:X}：脚本按别的技能组录的，服务端会拒绝");
			if (skill.Pp <= 0) return RoutineGate.Block($"{slot} 号位技能 0x{skillId:X} 的 PP 已空：先回 PP 再压");
		}
		return RoutineGate.Pass;
	}

	private static RoutineGate CheckSwapSlot(IReadOnlyList<TeamPet> team, int slot)
	{
		var pet = team.FirstOrDefault(member => member.Slot == slot);
		if (pet == null) return RoutineGate.Block($"脚本要换到 {slot} 号位，队伍里没有这只（快照只有 {team.Count} 只）");
		if (pet.Level is > 0 and < MinLevel)
			return RoutineGate.Block($"{slot} 号位 Lv{pet.Level} < {MinLevel}：低等级队会被服务端拒绝、客户端卡在结算");
		return RoutineGate.Pass;
	}

	public static RoutineGate CheckSuppress(IReadOnlyList<TeamPet>? team, CombatCatalog? catalog)
	{
		var gate = CheckTeam(team);
		if (gate.Blocked || catalog == null) return gate;
		var skills = Lead(team)!.Skills;
		if (skills.Count == 0) return RoutineGate.Pass;
		bool known = false;
		foreach (var skill in skills)
		{
			if (catalog.Skill(skill.Id) is not { } data) continue;
			if (data.Speed < 14) return RoutineGate.Pass;
			known = true;
		}
		return RoutineGate.Block(known
			? "首发没有 <14 速的技能（天怒神罚 14 速）：野怪抢不到先手，压不动血"
			: "首发的技能都不在本地技能表：先更新战斗数据，否则发不出动作（服务端不理）");
	}
}

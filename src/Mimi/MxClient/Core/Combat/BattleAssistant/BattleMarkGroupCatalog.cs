using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat.Recovered;

internal static class BattleMarkGroupCatalog
{
	private static readonly (BattleMarkGroup Group, string[] Marks)[] Definitions =
	[
		(new("control", "控制异常", "status_sleep"), ["status_sleep", "status_paralysis", "status_freeze", "status_confusion", "status_fear", "status_charm", "status_bind", "status_burn", "status_nightmare"]),
		(new("damage", "掉血异常", "status_poison"), ["status_poison", "status_toxic", "status_parasite", "status_curse"]),
		(new("healing", "精力回复", "healing_down"), ["healing_block", "healing_down", "healing_rate_down", "healing_rate_up", "pandora_healing_flat", "healing_rate_window", "healing_stop", "healing_invert"]),
		(new("stage_lock", "锁强图标", "suoqiang"), ["suoqiang"]),
		(new("immune", "免疫异常", "status_immune"), ["status_immune"]),
		(new("debuff", "免疫负面", "status_immune_debuff"), ["status_immune_debuff"]),
		(new("expel", "免疫驱逐", "status_immune_expel"), ["status_immune_expel"]),
		(new("shield", "护盾图标", "status_shield"), ["status_shield"]),
		(new("extra_pp", "额外耗PP", "status_extra_pp"), ["status_extra_pp"]),
		(new("counters", "奶龙计数", "demon"), []),
		(new("stages", "强化图标", "stat_atk"), ["stat_atk", "stat_def", "stat_spa", "stat_spd", "stat_spe", "stat_hit", "stat_eva", "stat_crit"]),
	];

	internal static readonly BattleMarkGroup[] Groups = Definitions.Select(entry => entry.Group).ToArray();
	private static readonly Dictionary<string, int> GroupIndices = Groups
		.Select((group, index) => (group.Key, index)).ToDictionary(entry => entry.Key, entry => entry.index, StringComparer.Ordinal);
	private static readonly Dictionary<string, string> GroupByMark = Definitions
		.SelectMany(entry => entry.Marks.Select(mark => (mark, entry.Group.Key)))
		.ToDictionary(entry => entry.mark, entry => entry.Key, StringComparer.Ordinal);

	internal static string GetGroupKey(string? key) =>
		key != null && GroupByMark.TryGetValue(key, out var group) ? group : "counters";

	internal static string GetMarkGroupName(string? key) => Name(GetGroupKey(key));
	internal static string Name(string group) => Groups.First(item => item.Key == group).Name;
	internal static bool IsPortraitGroup(string group) => group is "control" or "damage";

	internal static bool IsGroupVisible(string group, IReadOnlyDictionary<string, bool>? visibility)
	{
		if (visibility == null || group == null || !GroupIndices.ContainsKey(group)) return true;
		if (visibility.TryGetValue(group, out bool enabled)) return enabled;
		return group != "stage_lock" || !visibility.TryGetValue("stages", out enabled) || enabled;
	}

	internal static bool IsMarkGroupVisible(string? key, IReadOnlyDictionary<string, bool>? visibility) =>
		string.IsNullOrEmpty(key) || BattleMarkCatalog.IsBloodlineKey(key) || IsGroupVisible(GetGroupKey(key), visibility);

	internal static Dictionary<string, bool> CopyGroupVisibility(IReadOnlyDictionary<string, bool>? visibility)
	{
		var result = visibility == null ? new(StringComparer.Ordinal) : new Dictionary<string, bool>(visibility, StringComparer.Ordinal);
		foreach (var group in Groups)
			result.TryAdd(group.Key, IsGroupVisible(group.Key, visibility));
		return result;
	}

	internal static Dictionary<string, bool> ShowAllGroups(IReadOnlyDictionary<string, bool>? visibility)
	{
		var result = CopyGroupVisibility(visibility);
		foreach (var group in Groups) result[group.Key] = true;
		return result;
	}

	internal static Dictionary<string, bool> ToggleGroups(IReadOnlyDictionary<string, bool>? visibility, IEnumerable<string> selected)
	{
		var result = CopyGroupVisibility(visibility);
		var groups = selected.Where(group => group != null && GroupIndices.ContainsKey(group)).Distinct(StringComparer.Ordinal).ToArray();
		bool show = groups.Any(group => !result[group]);
		foreach (var group in groups) result[group] = show;
		return result;
	}

	internal static string[] GetGroupMarkKeys(string group) =>
		group != null && GroupIndices.TryGetValue(group, out var index) ? Definitions[index].Marks : Array.Empty<string>();

	internal static IEnumerable<string> GetGroupMarkNames(string group) =>
		GetGroupMarkKeys(group).Select(MarkIcons.NameOf).Where(name => name.Length > 0).Distinct(StringComparer.Ordinal);

	internal static List<string> ResolveGroupOrder(IReadOnlyList<string>? order, IReadOnlyList<string>? legacy = null)
	{
		var result = new List<string>(Groups.Length);
		ResolveGroupPosition(null, order, legacy, result);
		return result;
	}

	internal static BattleMarkDefinition[] GetOrderedCounters(IReadOnlyList<string>? order) =>
		BattleMarkCatalog.GetOrderedCategory(order, false).Where(mark => GetGroupKey(mark.Key) == "counters" &&
			mark.Key is not ("guard_permanent" or "a101_guard" or "entry_immunity")).ToArray();

	internal static int GetGroupPriority(string? key, AppConfig config)
	{
		string group = GetGroupKey(key);
		int position = ResolveGroupPosition(group, config.MarkGroupDisplayOrder, config.MarkDisplayOrder, null);
		int index = group == "counters" ? BattleMarkCatalog.GetSortIndex(key, false, config.MimiCounterDisplayOrder ?? config.MarkDisplayOrder)
			: Array.IndexOf(GetGroupMarkKeys(group), key);
		return position * 512 + Math.Clamp(index, 0, 500);
	}

	private static int ResolveGroupPosition(string? target, IReadOnlyList<string>? order, IReadOnlyList<string>? legacy, List<string>? output)
	{
		var configured = order ?? legacy;
		string GroupAt(int index) => order == null ? GetGroupKey(configured![index]) : order[index];
		bool insertStageLock = true;
		for (int index = 0; index < (configured?.Count ?? 0); index++)
		{
			if (GroupAt(index) != "stage_lock") continue;
			insertStageLock = false;
			break;
		}

		int seen = 0, count = 0, position = -1;
		void AddGroup(string group)
		{
			if (group == null || !GroupIndices.TryGetValue(group, out int index)) return;
			int bit = 1 << index;
			if ((seen & bit) != 0) return;
			seen |= bit;
			if (group == target) position = count;
			output?.Add(group);
			count++;
		}

		// 控制、掉血异常固定在头像上。旧配置未单列锁强时，锁强紧排在免疫前。
		AddGroup("control");
		AddGroup("damage");
		int configuredCount = configured?.Count ?? 0;
		for (int index = 0; index < configuredCount + Groups.Length; index++)
		{
			if (output == null && position >= 0) break;
			string group = index < configuredCount ? GroupAt(index) : Groups[index - configuredCount].Key;
			if (insertStageLock && group == "immune") AddGroup("stage_lock");
			AddGroup(group);
		}
		return position;
	}

	internal static HashSet<string> GetTeamMarkFilter(IEnumerable<TeamPet>? team)
	{
		var pets = (team ?? Array.Empty<TeamPet>()).Where(pet => pet.Slot is >= 1 and <= 6 && pet.Species > 0).ToArray();
		var marks = BattleMarkCatalog.GetTeamTargetMarks(pets);
		foreach (var pet in pets)
		{
			switch (pet.Species)
			{
				case 3407: marks.Add("pandora_shadow"); break;
				case 3338: marks.Add("morpheus_sketch"); break;
				case 3159 or 12942 or 12966 or 12976 or 13027: marks.Add("youhun"); break;
			}
		}
		foreach (var definition in BattleMarkCatalog.GetOrderedCategory(null, false))
			if (GetGroupKey(definition.Key) != "counters" || definition.SourcePet == "多宠物")
				marks.Add(definition.Key);
		return marks;
	}

	internal static List<string> MoveGroups(IReadOnlyList<string> order, IEnumerable<int> selected, int oneBased) =>
		MoveVisibleMarks(order, order, selected.Where(index => index >= 0 && index < order.Count && !IsPortraitGroup(order[index])), Math.Max(3, oneBased));

	internal static List<string> MoveVisibleMarks(IReadOnlyList<string> order, IReadOnlyList<string> visible, IEnumerable<int> selected, int oneBased)
	{
		var moving = selected.Where(index => index >= 0 && index < visible.Count).Distinct().Order()
			.Select(index => visible[index]).Where(order.Contains).Distinct(StringComparer.Ordinal).ToArray();
		if (moving.Length == 0) return order.ToList();
		var moved = moving.ToHashSet(StringComparer.Ordinal);
		var remaining = order.Where(key => !moved.Contains(key)).ToList();
		var remainingVisible = visible.Where(key => !moved.Contains(key)).ToArray();
		int slot = Math.Clamp(oneBased - 1, 0, remainingVisible.Length);
		int insertAt;
		if (slot < remainingVisible.Length) insertAt = remaining.IndexOf(remainingVisible[slot]);
		else if (remainingVisible.Length > 0) insertAt = remaining.IndexOf(remainingVisible[^1]) + 1;
		else insertAt = Math.Min(order.ToList().IndexOf(moving[0]), remaining.Count);
		remaining.InsertRange(Math.Max(0, insertAt), moving);
		return remaining;
	}

	internal static List<string> BuildMarkOrder(IEnumerable<string> groups, IReadOnlyList<string> counters, IEnumerable<string> original) =>
		groups.SelectMany(group => group == "counters"
			? counters.Where(key => GetGroupKey(key) == "counters" && !BattleMarkCatalog.IsBloodlineKey(key))
			: GetGroupMarkKeys(group)).Concat(original).Where(key => !string.IsNullOrWhiteSpace(key)).Distinct(StringComparer.Ordinal).ToList();
}

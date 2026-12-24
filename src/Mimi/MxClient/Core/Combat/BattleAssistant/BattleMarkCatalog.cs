using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;

namespace MxClient.Core.Combat.Recovered;

internal static class BattleMarkCatalog
{
	internal static readonly IReadOnlyList<BattleMarkDefinition> Definitions;

	internal static string GetSourcePetName(string key)
	{
		return key switch
		{
			"a101_guard" => "A101",
			"baiduo" or "douqi" or "seal" or "youhun" => "砾尊狂狮",
			"blood_inheritance" => "魔王",
			"bright_light" or "thunder_angel" => "钧霆奥德诺",
			"bud" or "bud_2" or "bud_3" or "bud_done" => "弥迹辛西娅",
			"caihong" or "dance" or "dance_self" or "jinyu" => "希柯莉",
			"charm" or "salem" or "xuanlv" => "塞勒姆",
			"chongneng" => "噬元械龙",
			"crane_hunt" => "猎手血脉／相关技能",
			"crane_resonance" => "琴澜鸣鹤",
			"crystal_electron" or "crystal_state" => "超强水晶巨人",
			"data_computation" => "艾克斯菲特",
			"demon" or "zhanye" => "乾坤武圣",
			"demon_energy" or "pandora_shadow" or "pandora_shadow_team" => "厄影潘多拉",
			"diana_eclipse" => "戴安娜",
			"dragon_soul" => "圣裁龙魂",
			"earth_hatred" => "辉月土王",
			"entry_immunity" => "砾尊狂狮／爱丽赛亚",
			"equation" => "御械女帝",
			"fairytale_petals" => "萝森米尔",
			"feitian" => "揽月圣女",
			"fire_dance" => "艾瑟丽贝",
			"fire_feathers" or "heaven_fire" => "灵瑞朱雀",
			"firelight_target" => "治愈火娃／圣光火娃",
			"fuying" => "烁戟锡拉／蓝波法芙",
			"gangqi" or "gangqi_b" or "gangqi_b_2" => "巴哈姆特",
			"garbled_code" => "眠境艾拉",
			"garuru_missiles" => "钢铁加鲁鲁兽",
			"gold_spirit" => "独角金颀",
			"guardian_target" => "妙尔尼／冈尼尔／雷瓦汀等",
			"ice_mark" or "twin_sonata" => "超大双筒丁丁",
			"ileana_lock" or "shiyuan" => "圣湮伊莱娜",
			"immortal_seals" => "神龙现首",
			"jade_deer" => "云举瑶鹿",
			"jinyao_sleep" => "锦瑶血脉",
			"layer" => "凌羽圣翼王／光明孔雀女王／暗黑孔雀女王",
			"lies" => "织魇帅帅",
			"linglu" => "泷景",
			"lingneng" or "lingneng_count" or "lingya" => "泷景／灵芽",
			"medea" => "美狄亚",
			"milk_confusion" => "倒牛奶柴可",
			"mirror_phoenix" or "phoenix_link" => "乾镜双凤",
			"moon_flux" => "伊西希斯",
			"morpheus_color" or "morpheus_energy" or "morpheus_sketch" => "墨菲斯",
			"orpheus_concerto" or "orpheus_scale" or "yidiao" or "zhuandiao" => "俄尔普斯",
			"panlong" or "panlong-seal" => "战钺蟠龙",
			"photography" => "姝绒",
			"prison-flame/self" => "神煜修罗王",
			"purple_dust" => "虫王／流萤蝶后／盛夏蝶后／锦绣蝶后",
			"qingfu" or "qingfu_self" => "赑瑞玄龟",
			"qiwu" => "虹霞翼虫",
			"red_jade_energy" => "炎蹄战驹",
			"refraction" => "伊里斯／伊莉斯",
			"reincarnation_circle" => "破启幽王",
			"rewound" or "time_departure" or "time_rewind" or "time_weather" => "艾莉丝贝斯",
			"ruin_qi" => "煌明火王",
			"sand_gold" => "安麦伦",
			"satiety" => "迪斯佩尔",
			"sea_fury" => "海芙约忒",
			"shadow_rewind" => "赛诺拉斯",
			"slaughter_shadow" => "戮影龙皇",
			"sly_layers" => "阿尔贝西、路西法",
			"soul_chain" or "soul_ghost" => "瑟雷纳斯",
			"spirit_lure" => "螣岚",
			"sun_layers" => "骁勇炎阳",
			"thunder_tail" => "青钟翾狐",
			"time_wheel" => "爱丽赛亚",
			"veil_blade" or "veil_fog" => "恶灵总长",
			"war_illusion" => "圣尊武王",
			"xuanwu_reversal" => "逆天玄武",
			"yak_rage" => "赤翼牦牛",
			"yinyang" => "拂影游侠",
			"youling" => "华魇萌少",
			_ => "多宠物"
		};
	}

	internal static bool IsStatusKey(string? key)
	{
		return key switch
		{
			"status_bind" or
			"status_burn" or
			"status_charm" or
			"status_confusion" or
			"status_curse" or
			"status_fear" or
			"status_freeze" or
			"status_nightmare" or
			"status_paralysis" or
			"status_parasite" or
			"status_poison" or
			"status_sleep" or
			"status_toxic" => true,
			_ => false
		};
	}

	internal static int GetSortIndex(string? key, bool actualStatus, IReadOnlyList<string>? customOrder)
	{
		if (customOrder != null && customOrder.Count > 0)
		{
			if (key != null)
			{
				for (int i = 0; i < customOrder.Count; i++)
				{
					if (string.Equals(customOrder[i], key, StringComparison.Ordinal))
					{
						return i;
					}
				}
			}
			string text = key switch
			{
				"pandora_shadow_team" => "pandora_shadow", 
				"dance_self" => "dance", 
				"qingfu_self" => "qingfu", 
				_ => null, 
			};
			if (text != null)
			{
				for (int j = 0; j < customOrder.Count; j++)
				{
					if (string.Equals(customOrder[j], text, StringComparison.Ordinal))
					{
						return j;
					}
				}
			}
			return customOrder.Count + 1 + BattleBadgeOrder.Priority(key, actualStatus);
		}
		return BattleBadgeOrder.Priority(key, actualStatus);
	}

	internal static BattleMarkDefinition[] GetOrderedDefinitions(IReadOnlyList<string>? customOrder)
	{
		return Definitions.OrderBy((BattleMarkDefinition item) => GetSortIndex(item.Key, IsStatusKey(item.Key), customOrder)).ToArray();
	}

	internal static bool IsBloodlineKey(string? key)
	{
		return BattleDisplayOptionCatalog.FindByKey(key)?.Category == BattleDisplayCategory.Bloodline;
	}

	internal static BattleMarkDefinition[] GetOrderedCategory(IReadOnlyList<string>? customOrder, bool bloodline)
	{
		return (from item in GetOrderedDefinitions(customOrder)
			where item.Category == BattleDisplayCategory.Bloodline == bloodline
			select item).ToArray();
	}

	internal static int GetDisplayPriority(string? key, bool hoverOnly, bool actualStatus, AppConfig config)
	{
		key = BattleDisplayOptionCatalog.GetDisplayKey(key, hoverOnly);
		if (!IsBloodlineKey(key)) return BattleMarkGroupCatalog.GetGroupPriority(key, config);
		return 10000 + GetSortIndex(key, actualStatus, config.BloodlineMarkDisplayOrder ?? config.MarkDisplayOrder);
	}

	internal static string? GetIconPath(string key)
	{
		if (key == "qiwu") return "assets/combat/mark-order/pet_3141.png";
		var iconKey = key switch
		{
			"a101_guard" or "entry_immunity" or "guard_permanent" => "status_immune",
			"crystal_state" => "crystal_electron",
			"dance_self" => "dance",
			"fire_feathers" => "heaven_fire",
			"pandora_shadow_team" => "pandora_shadow",
			"qingfu_self" => "qingfu",
			_ => key
		};
		var icon = MarkIcons.PathOf(iconKey);
		if (icon != null) return icon;
		int talentId = key switch
		{
			"blood_inheritance" => 35,
			"crane_resonance" => 98,
			"data_computation" => 128,
			"dragon_soul" => 44,
			"garuru_missiles" => 50,
			"gold_spirit" => 113,
			"jade_deer" => 36,
			"lies" => 68,
			"mirror_phoenix" or "phoenix_link" => 27,
			"moon_flux" => 91,
			"morpheus_energy" => 114,
			"panlong" or "panlong-seal" => 23,
			"photography" => 131,
			"prison-flame/self" => 22,
			"refraction" => 132,
			"ruin_qi" => 33,
			"sand_gold" => 88,
			"satiety" => 75,
			"sea_fury" => 46,
			"shadow_rewind" => 110,
			"sly_layers" => 70,
			"soul_chain" => 117,
			"thunder_angel" => 92,
			"thunder_tail" => 47,
			"time_rewind" => 107,
			"time_wheel" => 109,
			"twin_sonata" => 115,
			"yak_rage" => 94,
			"youling" => 104,
			_ => 0
		};
		return talentId == 0 ? null : $"assets/combat/mark-order/talent_{talentId}.png";
	}

	internal static List<string> MergeSavedKeys(IEnumerable<string> keys, IEnumerable<string>? previous, bool reset)
	{
		if (!reset)
		{
			return (from key in keys.Concat(previous ?? Array.Empty<string>())
				where !string.IsNullOrWhiteSpace(key)
				select key).Distinct<string>(StringComparer.Ordinal).ToList();
		}
		return new List<string>();
	}

	private static string[] GetSpeciesTargetMarks(int species) => species switch
	{
		1022 or 1023 => ["firelight_target"],
		1389 or 1393 or 1404 or 2258 or 2738 or 2749 or 3102 => ["guardian_target"],
		2030 => ["phoenix_link"],
		2366 => ["war_illusion"],
		2427 => ["fire_dance"],
		2559 => ["earth_hatred"],
		2584 => ["xuanwu_reversal"],
		2806 => ["reincarnation_circle"],
		2810 => ["ileana_lock"],
		2824 or 2825 or 2889 => ["layer"],
		2900 => ["ice_mark"],
		3019 => ["slaughter_shadow"],
		3031 => ["heaven_fire"],
		3159 or 12942 or 12966 or 12976 or 13027 => ["seal"],
		3172 => ["gangqi_b", "gangqi_b_2"],
		3193 or 3420 => ["fuying"],
		3220 => ["bright_light"],
		3244 => ["orpheus_scale", "orpheus_concerto"],
		3262 => ["bud", "bud_2", "bud_3", "bud_done"],
		3266 => ["crane_hunt"],
		3277 => ["spirit_lure"],
		3285 => ["dance"],
		3300 => ["crystal_electron"],
		3308 => ["rewound", "time_weather", "time_departure"],
		3316 => ["demon"],
		3338 => ["morpheus_color"],
		3355 => ["soul_ghost"],
		3361 => ["qingfu"],
		3362 => ["charm"],
		3380 => ["linglu"],
		3403 => ["milk_confusion"],
		3410 => ["garbled_code"],
		_ => []
	};

	internal static HashSet<string> GetTeamTargetMarks(IEnumerable<TeamPet>? team)
	{
		var keys = new HashSet<string>(StringComparer.Ordinal);
		foreach (var pet in team ?? Array.Empty<TeamPet>())
		{
			if (pet.Slot is < 1 or > 6 || pet.Species <= 0) continue;
			keys.UnionWith(GetSpeciesTargetMarks(pet.Species));
			if (TalentCatalog.Candidates((uint)pet.Species).Contains((ushort)57)) keys.Add("crane_hunt");
			if (pet.Skills.Any(skill => skill.Id == 2483)) keys.Add("layer");
			if (pet.Skills.Any(skill => skill.Id == 1527)) keys.Add("purple_dust");
			foreach (var skill in pet.Skills)
				if (TimedTargetMechanics.cV4Hdt2DOLP(skill.Id) is { } key) keys.Add(key);
		}
		return keys;
	}

	internal static List<string> ReorderSubset(IEnumerable<string> original, IEnumerable<string> orderedKeys)
	{
		List<string> list = original.ToList();
		HashSet<string> hashSet = list.ToHashSet<string>(StringComparer.Ordinal);
		string[] array = orderedKeys.Where(hashSet.Contains).Distinct<string>(StringComparer.Ordinal).ToArray();
		HashSet<string> hashSet2 = array.ToHashSet<string>(StringComparer.Ordinal);
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (hashSet2.Contains(list[i]))
			{
				list[i] = array[num++];
			}
		}
		return list;
	}

	static BattleMarkCatalog()
	{
		Definitions = BattleDisplayOptionCatalog.Options.SelectMany(CreateMarkDefinitions)
			.OrderBy(mark => BattleBadgeOrder.Priority(mark.Key, IsStatusKey(mark.Key)))
			.ToArray();
	}

	private static IEnumerable<BattleMarkDefinition> CreateMarkDefinitions(BattleDisplayOption option)
	{
		foreach (string key in option.Keys)
		{
			if (key is "milk" or "skill_blind" or "healing_rate_window" or "pandora_healing_flat") continue;
			string name = key switch
			{
				"bud" or "bud_2" or "bud_3" or "bud_done" => "花蕾·" + BattleSummaryCatalog.FormatSummaryText(key, "", null, null),
				"fire_feathers" => "火羽印记",
				_ => MarkIcons.NameOf(key) is { Length: > 0 } iconName ? iconName.Replace("·本局", "", StringComparison.Ordinal) : option.Name
			};
			yield return new BattleMarkDefinition(key, name, option.Category, option.Name + " " + option.Tip);
		}
	}
}

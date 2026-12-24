using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class BattleDisplayOptionCatalog
{
	internal static readonly BattleDisplayCategory[] Categories;

	internal static readonly IReadOnlyList<BattleDisplayOption> Options;

	private static readonly IReadOnlyDictionary<string, BattleDisplayOption> OptionsByKey;

	internal static string GetCategoryName(BattleDisplayCategory category)
	{
		return category switch
		{
			BattleDisplayCategory.Counters => "奶龙计数", 
			BattleDisplayCategory.OriginalIcons => "通用图标", 
			BattleDisplayCategory.Broadcast => "战斗播报", 
			BattleDisplayCategory.Bloodline => "血脉标记", 
			_ => "全部显示", 
		};
	}

	internal static BattleDisplayOption? FindByKey(string? key)
	{
		if (key == null || !OptionsByKey.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	internal static bool IsMarkEnabled(AppConfig config, string key)
	{
		if (!IsPortraitMark(key))
		{
			return FindByKey(key)?.Read(config) ?? config.MarkTalentResources;
		}
		return IsStatusGroupEnabled(config, key);
	}

	private static bool IsPortraitMark(string? key)
	{
		return BattleMarkGroupCatalog.IsPortraitGroup(BattleMarkGroupCatalog.GetGroupKey(key));
	}

	private static bool IsStatusGroupEnabled(AppConfig config, string key)
	{
		string group = BattleMarkGroupCatalog.GetGroupKey(key) == "control" ? "control_status" : "other_status";
		return ReadToggle(config, group, false);
	}

	private static bool AreAllGroupMarksEnabled(AppConfig config, string group) =>
		BattleMarkGroupCatalog.GetGroupMarkKeys(group).All(key => IsStatusGroupEnabled(config, key));

	internal static string? GetDisplayKey(string? key, bool hoverOnly)
	{
		if (!hoverOnly)
		{
			return key;
		}
		return key switch
		{
			"qingfu" => "qingfu_self", 
			"pandora_shadow" => "pandora_shadow_team", 
			"dance" => "dance_self", 
			_ => key, 
		};
	}

	internal static bool IsBadgeEnabled(AppConfig config, string? key, bool hoverOnly)
	{
		if (key == "entry_immunity")
		{
			return ReadToggle(config, key, fallback: true);
		}
		if (key != null && IsPortraitMark(key))
		{
			return IsStatusGroupEnabled(config, key);
		}
		return FindByKey(GetDisplayKey(key, hoverOnly))?.Read(config) ?? true;
	}

	internal static bool ReadToggle(AppConfig config, string key, bool fallback)
	{
		Dictionary<string, bool> battleDisplayMarks = config.BattleDisplayMarks;
		if (battleDisplayMarks == null || !battleDisplayMarks.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	internal static BattleReportSections GetReportSections(AppConfig config)
	{
		BattleReportSections battleReportSections = BattleReportSections.None;
		if (config.MarkHits)
		{
			battleReportSections |= BattleReportSections.Count;
		}
		if (ReadToggle(config, "implicit_broadcast", fallback: true))
		{
			battleReportSections |= BattleReportSections.Implicit;
		}
		if (ReadToggle(config, "defeat_broadcast", fallback: true))
		{
			battleReportSections |= BattleReportSections.Defeat;
		}
		if (ReadToggle(config, "skill_blind_broadcast", fallback: true))
		{
			battleReportSections |= BattleReportSections.SkillBlind;
		}
		if (ReadToggle(config, "status_broadcast", fallback: true))
		{
			battleReportSections |= BattleReportSections.Status;
		}
		if (config.IsStuckMonitor)
		{
			battleReportSections |= BattleReportSections.Delay;
		}
		return battleReportSections;
	}

	internal static bool ShowReportSummary(AppConfig config, bool mine)
	{
		return ReadToggle(config, mine ? "my_report_summary" : "rival_report_summary", fallback: true);
	}

	internal static TalentDisplayMark? GetVisibleTalentMark(AppConfig config, TalentDisplayMark observed, bool hasHealingRate)
	{
		string key = observed.Key;
		if (!(key == "status_extra_pp") && !(key == "healing_rate_window") && !observed.HealingPreviewHidden && !observed.HiddenByHealingRate(hasHealingRate))
		{
			TalentDisplayMark talentDisplayMark = HealingRateDisplay.XrPHqLJv9AE(observed);
			if (!IsMarkEnabled(config, talentDisplayMark.Key))
			{
				return null;
			}
			return talentDisplayMark;
		}
		return null;
	}

	internal static BattleDisplayOption[] FindOptions(BattleDisplayCategory category, string? query)
	{
		var terms = (query ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		return Options.Where(option => (category == BattleDisplayCategory.All || option.Category == category) &&
			terms.All(term => $"{option.Name} {option.Tip} {GetCategoryName(option.Category)}".Contains(term, StringComparison.OrdinalIgnoreCase))).ToArray();
	}

	private static IReadOnlyList<BattleDisplayOption> Build()
	{
		var options = new List<BattleDisplayOption>();
		void AddOption(string id, string name, BattleDisplayCategory category, string tip,
			Func<AppConfig, bool> read, Action<AppConfig, bool> write, params string[] keys) =>
			options.Add(new BattleDisplayOption(id, name, category, tip, read, write, keys));

		void AddToggle(string id, string name, BattleDisplayCategory category, string tip, Func<AppConfig, bool> fallback, params string[] keys) =>
			AddOption(id, name, category, tip, config => ReadToggle(config, id, fallback(config)),
				(config, enabled) => (config.BattleDisplayMarks ??= new Dictionary<string, bool>(StringComparer.Ordinal))[id] = enabled, keys);

		void AddPetMark(string id, string name, BattleDisplayCategory category, string tip, params string[] aliases) =>
			AddToggle(id, name, category, tip, config => config.MarkTalentResources, [id, .. aliases]);

		foreach (BloodlineResourceDefinition item in BloodlineResourceDefinition.Hx9HuDf9LLZ())
		{
			AddPetMark(item.SXJHudiFyaj(), item.Name, item.nsPHuFAjXck() ? BattleDisplayCategory.Bloodline : BattleDisplayCategory.Counters, item.PDHHueyuR23());
		}
		AddPetMark("frost_sword", "霜刺剑气/剑意", BattleDisplayCategory.Counters, "显示双方剑气、剑意层数和战斗技能按钮上方的霜刺联动提示。", "frost_sword_qi", "frost_sword_intent");
		AddPetMark("frost_dragon", "碎镜冰龙王霜契", BattleDisplayCategory.Bloodline, "显示霜契、冰霜以及碎镜冰龙王技能上方的联动提示。", "frost_pact", "frost_armor");
		AddOption("xiaoyu", "帽兜小玉服饰", BattleDisplayCategory.Bloodline, "显示序号3431帽兜小玉四个技能的服饰搭配、删PP与续航联动提示。", (AppConfig c) => c.MarkXiaoyu, (c, v) => c.MarkXiaoyu = v, "xiaoyu");
		AddOption("hit_broadcast", "连段计数", BattleDisplayCategory.Broadcast, "显示带出的连段和主动技能的连段回合数。", (AppConfig c) => c.MarkHits, (c, v) => c.MarkHits = v);
		AddToggle("implicit_broadcast", "隐式结算", BattleDisplayCategory.Broadcast, "显示防控、虚弱、减疗等效果的隐式结算行。", (AppConfig _) => true);
		AddToggle("defeat_broadcast", "阵亡播报", BattleDisplayCategory.Broadcast, "显示我方和对方宠物的战败提示。", (AppConfig _) => true);
		AddToggle("my_report_summary", "我方摘要", BattleDisplayCategory.Broadcast, "显示战斗播报顶部的我方当前宠物摘要。", (AppConfig _) => true);
		AddOption("delay_broadcast", "卡秒检测", BattleDisplayCategory.Broadcast, "逐回合检测卡秒，显示等待结算、卡秒提醒与本局累计。", (AppConfig c) => c.IsStuckMonitor, (c, v) => c.IsStuckMonitor = v);
		AddToggle("skill_blind_broadcast", "抓瞎提示", BattleDisplayCategory.Broadcast, "显示抓瞎剩余次数和解除提示。", (AppConfig _) => true);
		AddToggle("status_broadcast", "异常提醒", BattleDisplayCategory.Broadcast, "显示双方宠物的异常施加、生效、解除和登场携带提示。", (AppConfig _) => true);
		AddToggle("rival_report_summary", "对方摘要", BattleDisplayCategory.Broadcast, "显示战斗播报顶部的对方当前宠物摘要。", (AppConfig _) => true);
		AddOption("stages", BattleMarkGroupCatalog.Name("stages"), BattleDisplayCategory.OriginalIcons, "攻击、防御、魔攻、魔防、速度、命中、闪避、暴击的正负强化等级；锁强单独设置。", (AppConfig c) => c.MarkStages, (c, v) => c.MarkStages = v, "stat_atk", "stat_def", "stat_spa", "stat_spd", "stat_spe", "stat_hit", "stat_eva", "stat_crit");
		AddToggle("suoqiang", BattleMarkGroupCatalog.Name("stage_lock"), BattleDisplayCategory.OriginalIcons, "强化等级被锁定；独立于强化图标，默认排在免疫异常之前。", (AppConfig c) => c.MarkStages, "suoqiang");
		AddToggle("control_status", BattleMarkGroupCatalog.Name("control"), BattleDisplayCategory.OriginalIcons, "睡眠、麻醉、冰冻、混乱、恐惧、迷惑、束缚、烧伤、恶梦；未全选时仍保留已开启的异常，勾选后统一显示本组。", (AppConfig c) => AreAllGroupMarksEnabled(c, "control"), BattleMarkGroupCatalog.GetGroupMarkKeys("control"));
		AddToggle("other_status", BattleMarkGroupCatalog.Name("damage"), BattleDisplayCategory.OriginalIcons, "中毒、剧毒、寄生、诅咒。", (AppConfig c) => AreAllGroupMarksEnabled(c, "damage"), BattleMarkGroupCatalog.GetGroupMarkKeys("damage"));
		AddOption("skill_blind", "抓瞎次数", BattleDisplayCategory.Counters, "技能名上的抓瞎剩余使用次数与技能悬停。", (AppConfig c) => ReadToggle(c, "skill_blind", fallback: true), delegate(AppConfig c, bool v)
		{
			(c.BattleDisplayMarks ?? (c.BattleDisplayMarks = new Dictionary<string, bool>(StringComparer.Ordinal)))["skill_blind"] = v;
		}, "skill_blind");
		AddOption("immune_status", BattleMarkGroupCatalog.Name("immune"), BattleDisplayCategory.OriginalIcons, "服务端确认的异常免疫及其范围。", (AppConfig c) => c.MarkImmuneStatus ?? c.MarkStatus, (c, v) => c.MarkImmuneStatus = v, "status_immune");
		AddOption("immune_debuff", BattleMarkGroupCatalog.Name("debuff"), BattleDisplayCategory.OriginalIcons, "免疫负面强化。", (AppConfig c) => c.MarkImmuneDebuff ?? c.MarkStatus, (c, v) => c.MarkImmuneDebuff = v, "status_immune_debuff");
		AddOption("immune_expel", BattleMarkGroupCatalog.Name("expel"), BattleDisplayCategory.OriginalIcons, "免疫强制换宠。", (AppConfig c) => c.MarkImmuneExpel ?? c.MarkStatus, (c, v) => c.MarkImmuneExpel = v, "status_immune_expel");
		AddOption("extra_pp", BattleMarkGroupCatalog.Name("extra_pp"), BattleDisplayCategory.OriginalIcons, "额外PP消耗及水流镜等来源。", (AppConfig c) => c.MarkExtraPp ?? c.MarkStatus, (c, v) => c.MarkExtraPp = v, "status_extra_pp");
		AddOption("shield", BattleMarkGroupCatalog.Name("shield"), BattleDisplayCategory.OriginalIcons, "服务端护盾值。", (AppConfig c) => c.MarkShield ?? c.MarkStatus, (c, v) => c.MarkShield = v, "status_shield");
		AddOption("guard_readout", "防控读数", BattleDisplayCategory.Counters, "战况与播报顶部的防控时长、免疫范围。", (AppConfig c) => c.MarkGuardReadouts ?? c.MarkGuard, (c, v) => c.MarkGuardReadouts = v);
		AddOption("healing_block", "禁疗", BattleDisplayCategory.OriginalIcons, "增疗减疗：独立禁疗图标与来源期限；不影响百分比或定额减疗。", (AppConfig c) => c.MarkHealingBlock, (c, v) => c.MarkHealingBlock = v, "healing_block");
		AddPetMark("healing_down", "定额减疗", BattleDisplayCategory.OriginalIcons, "增疗减疗：平波鹤唳、刻笔、漂沦、擎琼引雪等定额减疗与预告。", "pandora_healing_flat");
		AddPetMark("healing_rate_down", "百分比减疗", BattleDisplayCategory.OriginalIcons, "增疗减疗：服务端回复系数及日月齐光等技能减疗来源。", "healing_rate_window");
		AddPetMark("healing_rate_up", "增疗", BattleDisplayCategory.OriginalIcons, "增疗减疗：服务端确认的精力回复增幅。");
		AddPetMark("healing_invert", "回血倒置", BattleDisplayCategory.OriginalIcons, "增疗减疗：魂链囚魂敛雾、时光交错等回复倒置；与禁疗分别控制。");
		AddPetMark("guard_permanent", "永久免疫", BattleDisplayCategory.Counters, "永久防控、七控免疫及未确认的永久免疫窗口。");
		AddPetMark("a101_guard", "暴走免疫", BattleDisplayCategory.Counters, "A101暴走形态的免疫计时说明。");
		AddPetMark("entry_immunity", "登场保护", BattleDisplayCategory.Counters, "鏖斗、流光转瞬的剩余主动次数与本回合免控；未单独选择时保留旧物种开关。");
		AddToggle("heaven_fire", "天火印记", BattleDisplayCategory.Counters, "朱雀挂在目标上的天火。", (AppConfig c) => c.MarkHeavenFire, "heaven_fire");
		AddToggle("fire_feathers", "火羽印记", BattleDisplayCategory.Bloodline, "朱雀自身火羽资源。", (AppConfig c) => c.MarkHeavenFire, "fire_feathers");
		AddToggle("dance", "舞伴与进度", BattleDisplayCategory.Counters, "希柯莉的目标舞伴、被标记进度。", (AppConfig c) => c.MarkDance, "dance");
		AddToggle("dance_self", "裁虹与烬羽", BattleDisplayCategory.Bloodline, "希柯莉自身姿态、舞伴记录与进度。", (AppConfig c) => c.MarkDance, "dance_self", "caihong", "jinyu");
		AddToggle("demon", "魔障", BattleDisplayCategory.Counters, "武圣给目标挂上的魔障。", (AppConfig c) => c.MarkDemon, "demon");
		AddToggle("demon_energy", "魔能", BattleDisplayCategory.Bloodline, "潘多拉自身魔能。", (AppConfig c) => c.MarkDemon, "demon_energy");
		AddToggle("pandora_shadow", "厄影印记", BattleDisplayCategory.Counters, "潘多拉挂到队友上的厄影。", (AppConfig c) => c.MarkDemon, "pandora_shadow");
		AddToggle("pandora_shadow_team", "厄影队友", BattleDisplayCategory.Bloodline, "潘多拉自身血脉摘要里的厄影队友记录。", (AppConfig c) => c.MarkDemon, "pandora_shadow_team");
		AddToggle("orpheus", "音阶与协奏", BattleDisplayCategory.Counters, "俄尔普斯目标音阶、协奏。", (AppConfig c) => c.MarkOrpheus, "orpheus_scale", "orpheus_concerto");
		AddToggle("orpheus_self", "移调与转调", BattleDisplayCategory.Bloodline, "俄尔普斯自身血脉形态。", (AppConfig c) => c.MarkOrpheus, "yidiao", "zhuandiao");
		AddOption("layer", "层岚", BattleDisplayCategory.Counters, "层岚风切目标叠层。", (AppConfig c) => c.MarkLayer, (c, v) => c.MarkLayer = v, "layer");
		AddToggle("qingfu", "青蚨", BattleDisplayCategory.Counters, "赑瑞玄龟给目标挂上的青蚨层数。", (AppConfig c) => c.MarkQingFu, "qingfu");
		AddToggle("qingfu_self", "鬻财回收", BattleDisplayCategory.Bloodline, "赑瑞玄龟自身回收记录。", (AppConfig c) => c.MarkQingFu, "qingfu_self");
		AddToggle("salem", "歌曲与旋律", BattleDisplayCategory.Bloodline, "塞勒姆自身歌曲和旋律。", (AppConfig c) => c.MarkSalem, "salem", "xuanlv");
		AddToggle("charm", "魅惑", BattleDisplayCategory.Counters, "塞勒姆的目标魅惑。", (AppConfig c) => c.MarkSalem, "charm");
		AddPetMark("crane_hunt", "狩猎印记", BattleDisplayCategory.Counters, "猎手血脉及相关技能施加在目标上的狩猎。");
		AddPetMark("ice_mark", "冰雪印记", BattleDisplayCategory.Counters, "超大双筒丁丁施加在目标上的冰雪。");
		AddPetMark("rewound", "回溯印记", BattleDisplayCategory.Counters, "艾莉丝贝斯：已被回溯及回溯预告。");
		AddPetMark("time_weather", "天气压缩", BattleDisplayCategory.Counters, "羲轮悬斡：目标召唤天气的回合压缩。");
		AddPetMark("time_departure", "易伤", BattleDisplayCategory.Counters, "光狐（振晷缓时/回溯）与螣岚（暗殒灭）挂在目标上的易伤：亡语易伤为所有伤害，威力易伤只影响威力伤害。");
		AddPetMark("bright_light", "明光印记", BattleDisplayCategory.Counters, "钧霆奥德诺施加在目标上的明光。");
		AddPetMark("spirit_lure", "灵引", BattleDisplayCategory.Counters, "螣岚的灵引目标标记与层数。");
		AddPetMark("purple_dust", "幽鳞紫尘", BattleDisplayCategory.Counters, "虫王、流萤蝶后、盛夏蝶后、锦绣蝶后所用技能的目标层数，受术宠物换下清除。");
		AddPetMark("firelight_target", "火光印记", BattleDisplayCategory.Counters, "火光易伤与火光治愈，以最后挂在目标身上的印记为准。");
		AddPetMark("guardian_target", "守护印记", BattleDisplayCategory.Counters, "守护光环所读的灵蛇一击、雷霆爆捶与不败十字剑目标印记。");
		AddPetMark("milk_confusion", "柴影奶光印记", BattleDisplayCategory.Counters, "柴影奶光挂在对手身上的混乱印记，受术宠物换下时清除。");
		AddPetMark("fire_dance", "火舞", BattleDisplayCategory.Counters, "艾瑟丽贝施加在对手身上的火舞层数，目标换下或阵亡时清除。");
		AddPetMark("fuying", "浮映", BattleDisplayCategory.Counters, "浮光映月或泓澄映宇施加给对手的浮映标记。");
		AddPetMark("reincarnation_circle", "轮回法阵", BattleDisplayCategory.Counters, "破启幽王用凝灵击和永夜临叠加在对手身上的法阵。");
		AddPetMark("war_illusion", "虚幻", BattleDisplayCategory.Counters, "千脉玄虚首段赋予双方场上宠物的三回合标记。");
		AddPetMark("earth_hatred", "仇恨", BattleDisplayCategory.Counters, "星月吟留在原目标身上的仇恨标记。");
		AddPetMark("garbled_code", "乱码", BattleDisplayCategory.Counters, "眠境艾拉每段乱码连袭给实际对手叠加的乱码。");
		AddPetMark("crystal_electron", "电子", BattleDisplayCategory.Counters, "超强水晶巨人赋予对手的电子及其期限。");
		AddPetMark("morpheus_color", "着色", BattleDisplayCategory.Counters, "墨菲斯：着色目标与记录属性。");
		AddPetMark("morpheus_sketch", "写生", BattleDisplayCategory.Counters, "墨菲斯：己方存活队友上的写生。");
		AddPetMark("soul_ghost", "魂链幽魂", BattleDisplayCategory.Counters, "瑟雷纳斯：链接目标上的幽魂。");
		AddPetMark("ileana_lock", "锁定目标", BattleDisplayCategory.Counters, "伊莱娜三生类技能的锁定身份；与强化锁定分别显示。");
		AddPetMark("slaughter_shadow", "戮影", BattleDisplayCategory.Counters, "戮影龙皇节律的目标戮影印记。");
		AddPetMark("phoenix_link", "昏镜链接", BattleDisplayCategory.Counters, "双凤镜影：链接对象、回复降低与伤害转移。");
		AddOption("ruin_qi", "墟之气", BattleDisplayCategory.Bloodline, "煌明火王：墟之气层数。", (AppConfig c) => c.MarkRuinQi, (c, v) => c.MarkRuinQi = v, "ruin_qi");
		AddOption("medea", "遗音与化奶", BattleDisplayCategory.Bloodline, "美狄亚：遗音资源、反噬与化奶信息。", (AppConfig c) => c.MarkMedea, (c, v) => c.MarkMedea = v, "medea");
		AddOption("yinyang", "阴阳", BattleDisplayCategory.Bloodline, "游侠：阳与阴资源。", (AppConfig c) => c.MarkYinYang, (c, v) => c.MarkYinYang = v, "yinyang");
		AddToggle("kuangshi", "斗气与白堕", BattleDisplayCategory.Bloodline, "狂狮/鏖斗自身斗气和白堕。", (AppConfig c) => c.MarkKuangShi, "douqi", "baiduo");
		AddToggle("seal", "禁锢", BattleDisplayCategory.Counters, "鏖斗挂给目标的禁锢。", (AppConfig c) => c.MarkKuangShi, "seal");
		AddToggle("youhun", "游魂", BattleDisplayCategory.Counters, "鏖斗固伤击倒相邻队友后赋予的游魂。", (AppConfig c) => c.MarkKuangShi, "youhun");
		AddToggle("linglu", "灵露", BattleDisplayCategory.Counters, "泷景施加灵芽后，目标主动出招累积的灵露。", (AppConfig c) => c.MarkLingYa, "linglu");
		AddToggle("lingya", "灵能与灵芽", BattleDisplayCategory.Bloodline, "显示泷景灵能、灵芽、强化进度及战斗技能上方的回PP提示。", (AppConfig c) => c.MarkLingYa, "lingneng", "lingneng_count", "lingya");
		AddOption("zhanye", "斩业之力", BattleDisplayCategory.Bloodline, "武圣：斩业、行动、抵抗与受克制进度。", (AppConfig c) => c.MarkZhanYe, (c, v) => c.MarkZhanYe = v, "zhanye");
		AddToggle("gangqi", "自身罡气", BattleDisplayCategory.Bloodline, "巴哈姆特自身罡气及彻甲/寸劲。", (AppConfig c) => c.MarkGangQi, "gangqi");
		AddToggle("gangqi_target", "打入罡气", BattleDisplayCategory.Counters, "被巴哈姆特打入目标的罡气。", (AppConfig c) => c.MarkGangQi, "gangqi_b", "gangqi_b_2");
		AddOption("equation", "属性方程", BattleDisplayCategory.Bloodline, "御械女帝：火力与能源倾泻修正。", (AppConfig c) => c.MarkEquation, (c, v) => c.MarkEquation = v, "equation");
		AddToggle("bud", "滋养层数", BattleDisplayCategory.Counters, "弥迹辛西娅在目标身上留下的滋养层数和已采撷状态。", (AppConfig c) => c.MarkBud, "bud", "bud_2", "bud_3", "bud_done");
		AddOption("shiyuan", "噬元械龙", BattleDisplayCategory.Bloodline, "圣湮伊莱娜：威力加成与技能悬停。", (AppConfig c) => c.MarkShiYuan, (c, v) => c.MarkShiYuan = v, "shiyuan");
		AddOption("chongneng", "充能机甲", BattleDisplayCategory.Bloodline, "噬元械龙：减伤/限伤形态与参数。", (AppConfig c) => c.MarkChongNeng, (c, v) => c.MarkChongNeng = v, "chongneng");
		AddPetMark("prison-flame/self", "原焰", BattleDisplayCategory.Bloodline, "神煜修罗王：原焰标记、镇狱期限反校与增威。");
		AddPetMark("panlong", "蟠龙攻防层", BattleDisplayCategory.Bloodline, "战钺蟠龙：攻击/防御叠层、下次主动威力与减免。");
		AddPetMark("panlong-seal", "蟠龙封印", BattleDisplayCategory.Bloodline, "战钺蟠龙：封印√/×/未确认。");
		AddPetMark("mirror_phoenix", "镜影与复起", BattleDisplayCategory.Bloodline, "双凤：镜影资源、上限与复活次数。");
		AddPetMark("time_wheel", "时轮与增幅", BattleDisplayCategory.Bloodline, "爱丽赛亚：时轮值、进度条、迷境与裁光增幅。");
		AddPetMark("crystal_state", "基态与激发态", BattleDisplayCategory.Bloodline, "超强水晶巨人自身的状态与所持电子。");
		AddPetMark("yak_rage", "怒火与焰影", BattleDisplayCategory.Bloodline, "赤翼牦牛 火牛：怒火值、焰影与本次消费。");
		AddPetMark("photography", "相纸与照片", BattleDisplayCategory.Bloodline, "姝绒：相纸、完美照片、残影、满幅、茄子额外回合。");
		AddPetMark("data_computation", "演算", BattleDisplayCategory.Bloodline, "艾克斯菲特：演算与技能准备。");
		AddPetMark("crane_resonance", "共鸣之势", BattleDisplayCategory.Bloodline, "琴澜鸣鹤：共鸣和浮影增幅。");
		AddPetMark("fairytale_petals", "花瓣", BattleDisplayCategory.Bloodline, "萝森米尔自身收藏的花瓣，重新登场时重置。");
		AddPetMark("red_jade_energy", "红玉能量", BattleDisplayCategory.Bloodline, "炎蹄战驹的伴生红玉能量。");
		AddPetMark("veil_fog", "雾灵", BattleDisplayCategory.Bloodline, "恶灵总长的避匿雾灵标记。");
		AddPetMark("veil_blade", "仗剑", BattleDisplayCategory.Bloodline, "恶灵总长的避匿仗剑标记。");
		AddPetMark("youling", "游灵", BattleDisplayCategory.Bloodline, "华魇萌少：游灵数量、首次技能姿态、下次主动强化和首次保命记录。");
		AddPetMark("garuru_missiles", "导弹与战斧", BattleDisplayCategory.Bloodline, "钢铁加鲁鲁兽：普通导弹、战斧导弹及主动耗弹兑换余数。");
		AddPetMark("diana_eclipse", "月蚀", BattleDisplayCategory.Bloodline, "戴安娜：玉凝期间受伤获得的月蚀及技能阈值，换下清除。");
		AddPetMark("sea_fury", "怒气与战意", BattleDisplayCategory.Bloodline, "海芙约忒：怒气、战意与候选范围。");
		AddPetMark("twin_sonata", "冰晶", BattleDisplayCategory.Bloodline, "超大双筒丁丁：冰晶与双筒奏鸣曲资源。");
		AddPetMark("thunder_tail", "狐尾与雷鸣", BattleDisplayCategory.Bloodline, "青钟翾狐：狐尾、通灵和雷鸣增幅。");
		AddPetMark("jade_deer", "灵珏御光", BattleDisplayCategory.Bloodline, "云举瑶鹿的灵气和增威。");
		AddPetMark("morpheus_energy", "储能", BattleDisplayCategory.Bloodline, "墨菲斯：储能层数与着色目标计数。");
		AddPetMark("dragon_soul", "龙魂", BattleDisplayCategory.Bloodline, "圣裁龙魂：龙魂层数、异常免疫消费。");
		AddPetMark("time_rewind", "时光回溯", BattleDisplayCategory.Bloodline, "艾莉丝贝斯：回溯次数与协律。");
		AddPetMark("shadow_rewind", "暗影回溯", BattleDisplayCategory.Bloodline, "赛诺拉斯：回溯次数、湮影与自身记录。");
		AddPetMark("thunder_angel", "瑜华与天使", BattleDisplayCategory.Bloodline, "钧霆奥德诺：瑜华、力天使与连续技能状态。");
		AddPetMark("refraction", "光彩与折射", BattleDisplayCategory.Bloodline, "伊里斯/伊莉斯：光彩、折射与增威。");
		AddPetMark("moon_flux", "望月", BattleDisplayCategory.Bloodline, "伊西希斯：望月、固伤层、回复与增威。");
		AddPetMark("blood_inheritance", "血传与斩杀", BattleDisplayCategory.Bloodline, "魔王：血之传承与当前目标斩杀线。");
		AddPetMark("lies", "谎言", BattleDisplayCategory.Bloodline, "织魇帅帅：谎言与假面剧幕资源。");
		AddPetMark("sand_gold", "砂金", BattleDisplayCategory.Bloodline, "安麦伦：砂金资源。");
		AddPetMark("soul_chain", "魂链", BattleDisplayCategory.Bloodline, "瑟雷纳斯：魂链、幽魂及自身记录。");
		AddPetMark("satiety", "饱食度", BattleDisplayCategory.Bloodline, "贪吃本性：饱食度、回复与巨口威力。");
		AddPetMark("immortal_seals", "不灭之印", BattleDisplayCategory.Bloodline, "神龙现首：不灭印记、复活及增伤。");
		AddPetMark("feitian", "飞天", BattleDisplayCategory.Bloodline, "圣女：飞天技能资源。");
		AddPetMark("qiwu", "起舞", BattleDisplayCategory.Bloodline, "翼虫：起舞层数与连续技能进度。");
		AddToggle("bud_self", "花蕾", BattleDisplayCategory.Bloodline, "弥迹辛西娅自身摘要中已采撷的花蕾朵数。", (AppConfig c) => c.MarkBud, "bud_self");
		AddOption("naiwei", "奶位高亮", BattleDisplayCategory.Counters, "双鱼、白狐、踏云蹦影、美狄亚、墨菲斯的场下PP回复目标。", (AppConfig c) => c.MarkNaiWei, (c, v) => c.MarkNaiWei = v, "milk");
		return options.OrderBy((BattleDisplayOption item) => item.Id == "xuanwu_reversal").ToArray();
	}

	static BattleDisplayOptionCatalog()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Categories = new BattleDisplayCategory[4]
		{
			BattleDisplayCategory.Broadcast,
			BattleDisplayCategory.OriginalIcons,
			BattleDisplayCategory.Counters,
			BattleDisplayCategory.Bloodline
		};
		Options = Build();
		OptionsByKey = Options.SelectMany(option => option.Keys.Select(key => (key, option)))
			.ToDictionary(entry => entry.key, entry => entry.option, StringComparer.Ordinal);
	}
}

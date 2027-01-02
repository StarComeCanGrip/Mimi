using System.Linq;
using System.Text.RegularExpressions;

namespace MxClient.Core.Combat;

// Normal requires a hit check. Conditional means the description calls for state we cannot confirm.
internal enum HitRule { Normal, GuaranteedEffects, Guaranteed, Conditional }

internal static class BattleAccuracy
{
    internal static bool EmptiesOnUse(SpiritState p,ushort id,int cost=1) =>
        System.Array.IndexOf(p.SkillIds,id) is >=0 and var slot && p.KnownPpAt(slot) is byte pp && pp<=cost;

	// Detailed analyses override the short catalog text, even when the latter omits a hit check.
	// Re-evaluate conditions at impact. A guaranteed hit does not bypass immunity or mitigation.
	internal static HitRule Rule(CombatSkill move, SpiritState source, SpiritState target, int field,
		BattleState? state = null, CombatCatalog? catalog = null, bool continuation = false, bool? first = null,
        bool afterCost = false) => move.Id switch
	{
        _ when move.DamageType==3 && FixedDamageForecast.Protected(source,3069) => HitRule.Guaranteed,
        3309 or 3310 or 3298 or 3694 or 3697 or 3698 or 3194 => HitRule.Guaranteed,
        3890 or 3891 or 3893 or 3913 => HitRule.Guaranteed,
        3135 => HitRule.Conditional, // 乘物游心逐段读取天机洞破 A 标记。
        1948 or 3892 => HitRule.Normal,
        3695 => HitRule.Conditional,
        3696 => When(source.Hp<target.Hp),
        1402 or 1405 or 1406 or 1457 or 1493 or 1714 or 1849 or 2452 or 3653 => HitRule.Guaranteed,
        1321 or 1522 or 1645 or 2454 => HitRule.Normal,
        1786 or 1851 or 2453 => HitRule.GuaranteedEffects,
        3655 => HitRule.Normal,
        3654 => When(catalog!=null && DragonflyRules.EmptyChange(source,catalog) ||
            !afterCost && !continuation && EmptiesOnUse(source,3654,source.Id==3305 && BloodRules.HasAwakenedTalent(source,106)?2:1)),
        1177 or 1954 or 2026 or 2322 or 2483 or 3423 => HitRule.GuaranteedEffects,
        3424 => HitRule.Guaranteed,
        2646 or 2647 => HitRule.Guaranteed,
        2648 => state!=null && MedeaFallenAtLeastAsMany(state,source) ? HitRule.Guaranteed : HitRule.GuaranteedEffects,
        2649 => source.Hp<=target.Hp || source.MedeaMarks>=6 ||
            source.MedeaMarks>0 && state!=null && MedeaMechanics.Backlash(source,
                state.MySpirits.Count(q=>q.Died)+state.RivalSpirits.Count(q=>q.Died))
            ? HitRule.Guaranteed : HitRule.GuaranteedEffects,
        3425 => first==true ? HitRule.Guaranteed : HitRule.GuaranteedEffects,
        2321 or 2481 or 2484 => HitRule.Guaranteed,
        2323 => source.Hp*2<source.MaxHp || field is not (0 or 21 or 100) ? HitRule.Guaranteed : HitRule.Normal,
        2482 => HitRule.Normal,
        1355 or 2022 or 2024 => HitRule.Guaranteed,
        1434 or 1437 => HitRule.Guaranteed,
        1435 => HitRule.Normal,
        1737 or 3001 => HitRule.Guaranteed,
        3002 => first==null?HitRule.Conditional:When(first.Value),
        1764 => HitRule.GuaranteedEffects,
        101 or 1442 or 1459 or 1460 => HitRule.Guaranteed,
        437 or 1207 => HitRule.Normal,
        1436 => When(FixedDamageForecast.Protected(source,1434)),
        2023 => first==true?HitRule.Guaranteed:HitRule.GuaranteedEffects,
        1330 or 1812 or 1814 or 1843 or 2121 or 2123 or 2144 or 2145 or 2250 or 2251 => HitRule.Guaranteed,
        2120 or 2249 when field is not (0 or 21 or 100) => HitRule.Guaranteed,
        2120 or 2122 or 2146 => HitRule.GuaranteedEffects,
        1813 or 2249 => HitRule.Normal,
        1447 or 1547 or 1674 or 2311 or 2314 => HitRule.Normal,
        1343 or 2355 or 2357 => HitRule.Guaranteed,
        591 or 1140 or 1290 => HitRule.Normal,
        1575 or 1588 or 1648 or 1679 or 1681 or 2155 or 2315 or 2317 or 2373 or 2374 or
            2828 or 2829 or 2830 or 2909 or 2910 or 2911 => HitRule.Guaranteed,
        1732 or 1733 or 1734 or 3069 or 3070 or 3071 or 3276 or 3277 or 3279 => HitRule.Guaranteed,
        3463 or 3465 or 3466 => HitRule.Guaranteed,
        456 => HitRule.Guaranteed, // 流星群虽写“攻击命中后”，已确认必中。
        614 or 1218 or 1751 or 3072 or 3278 => HitRule.Normal,
        3669 => HitRule.Guaranteed,
        3670 => HitRule.Normal,
        3671 or 3672 => LuciferRules.Accuracy((int)move.Id,LuciferRules.Fallen(source),source.SkillIds.Contains((ushort)3669)),
        444 or 1562 or 1665 or 1680 or 1994 or 2947 or 2984 or 1033 or 1438 or 1540 or 1768 or 2798 or 3464 or 3652 or 3992 or 3996 => HitRule.Normal,
		195 or 1666 or 2106 or 2448 or 1401 or 1761 or 2209 or 2344 or 2398 or 2799 or 2858 => HitRule.GuaranteedEffects,
		1305 or 1313 or 1400 or 1440 or 1448 or 1991 or 1992 or 1993 or 2447 or 3413 or 1762 or 1763 or 2345 or 2796 or 2797 => HitRule.Guaranteed,
		2591 => When(source.Hp < target.Hp),
		2592 => field == 18 ? HitRule.GuaranteedEffects : HitRule.Guaranteed,
		3456 => When(HasStages(source) || HasStages(target)),
		3747 => When(AdviceField.HasEmpty(source) || AdviceField.HasEmpty(target) ||
            !afterCost && !continuation && EmptiesOnUse(source,3747)),
        3810 or 3811 or 3812 or 3814 or 3909 => HitRule.Guaranteed,
        3615 or 3618 or 3619 => HitRule.Guaranteed,
        3616 => HitRule.Normal,
		3813 => When(!continuation),
		1952 or 1953 or 1955 or 3817 or 3008 or 2399 or 3907 or 1112 => HitRule.Guaranteed,
		3908 => HitRule.Conditional,
		3818 => When((VeilRules.Marks(source) & VeilRules.Blade) != 0),
		3819 => first.HasValue ? When(first.Value) : HitRule.Conditional,
		4001 => IceTeam(source, state, catalog),
		4004 => When(source.FrostSwordIntent > 0),
		2255 or 2898 or 3399 => When(field == 1),
		2139 or 2532 or 2791 or 3178 or 3324 => When(field == 2),
		2012 => When(field == 3),
		3026 => When(field == 4),
		2132 or 2500 => When(field == 7),
		3878 => When(field == 8),
		2356 => When(field == 13),
		3475 => When(field != 16),
		3451 => When(field == 22),
		2297 or 2364 or 2418 or 2530 => When(field is not (0 or 21 or 100)),
		2275 or 2276 => When(source.MaxHp < target.MaxHp),
		3498 or 3602 or 3696 => When(source.Hp <= target.Hp),
		3350 => When(HasStages(source)),
		3362 => When(source.Stages.Any(x => x > 0)),
		3632 => When(source.Stages[4] > 0),
		3737 => When(source.Shield > 0),
		_ => FromForum(move, source.Id)
	};

    private static bool MedeaFallenAtLeastAsMany(BattleState state, SpiritState source)
    {
        bool mine=state.MySpirits.Contains(source);
        return state.SpiritsOf(mine).Count(p=>p.Died)>=state.SpiritsOf(!mine).Count(p=>p.Died);
    }

	private static HitRule FromForum(CombatSkill move, uint species)
	{
		// Only use explicit, standalone verdicts. A referenced move may have different conditions.
		if (!ForumBattleRules.For(species).Moves.TryGetValue(move.Id, out string text)
			|| text.Contains("\n效果参照")) return move.DescriptionHitRule;
        if (text.Contains("\n非必中") || RequiresHit.IsMatch(text))
		{
			if (ConditionalHit.IsMatch(text)) return HitRule.Conditional;
            if (MissKeepsEffects.IsMatch(text)) return HitRule.GuaranteedEffects;
            return HitRule.Normal;
		}
		return text.Contains("\n必中。") ? HitRule.Guaranteed : move.DescriptionHitRule;
	}

	private static bool HasStages(SpiritState pet) => pet.Stages.Any(x => x != 0);
	private static HitRule When(bool condition) => condition ? HitRule.Guaranteed : HitRule.Normal;

	private static HitRule IceTeam(SpiritState source, BattleState? state, CombatCatalog? catalog)
	{
		if (state == null || catalog == null) return HitRule.Conditional;
		var team = source == state.MyActive ? state.MySpirits : state.RivalSpirits;
		return When(team.Count(p => p.Index != source.Index && catalog.Spirit(p.Id)?.Features.Contains(6) == true) >= 3);
	}

	// Classify short descriptions once at catalog load. Stat changes and dodging an opponent's
	// non-guaranteed move are not accuracy requirements for the current move.
	private static readonly Regex RequiresHit = new(
        @"命中(?:后|时|才|则|方可|方能|条件|成功)|(?:若|如|[须需]|仅在|成功|必须)(?:本技能|攻击|技能)?命中|未命中|miss|命中率(?:不高|一般|会下降|(?:为|是|[:：])?\s*\d+\s*[%％])|几乎必中|(?:^|本技能|[。，；\n])非必中",
		RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex MissKeepsEffects = new(
        @"(?:miss|未命中)(?:时|后|也)?仍(?:能|然)?(?:触发|生效|发动|造成|回复|删除|获得)|威力非必中[，,、]效果必中",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);
	private static readonly Regex ConditionalHit = new(
		@"(?:时|则|下|且|方|后|先手|后手|回合|回合内|目标|环境|对手|本次|下次|使其|令其|抵抗属性|连续使用|天气|强化|中|附身|进行|发动|并|令|条件|效果：)(?:使|自身)?(?:本技能|此技能|技能|攻击|额外)?必(?:定命)?中",
		RegexOptions.Compiled);

	internal static HitRule FromDescription(string description)
	{
		if (string.IsNullOrWhiteSpace(description)) return HitRule.Conditional;
		if (ConditionalHit.IsMatch(description)) return HitRule.Conditional;
        if (MissKeepsEffects.IsMatch(description)) return HitRule.GuaranteedEffects;
		return RequiresHit.IsMatch(description) ? HitRule.Normal : HitRule.Guaranteed;
	}

	internal static bool Lands(HitRule rule, bool guaranteedPart, bool dodge, bool miss) =>
		rule == HitRule.Guaranteed || rule == HitRule.GuaranteedEffects && guaranteedPart || !dodge && !miss;
}

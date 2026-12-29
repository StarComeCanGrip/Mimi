using System.Linq;
using System.Text.RegularExpressions;

namespace MxClient.Core.Combat;

// Normal requires a hit check. Conditional means the description calls for state we cannot confirm.
internal enum HitRule { Normal, GuaranteedEffects, Guaranteed, Conditional }

internal static class BattleAccuracy
{
	// Detailed analyses override the short catalog text, even when the latter omits a hit check.
	// Re-evaluate conditions at impact. A guaranteed hit does not bypass immunity or mitigation.
	internal static HitRule Rule(CombatSkill move, SpiritState source, SpiritState target, int field,
		BattleState? state = null, CombatCatalog? catalog = null, bool continuation = false, bool? first = null) => move.Id switch
	{
		1438 or 1540 or 1768 or 2798 or 3464 or 3652 or 3992 or 3996 => HitRule.Normal,
		1401 or 1761 or 2209 or 2344 or 2398 or 2799 => HitRule.GuaranteedEffects,
		1762 or 1763 or 2345 or 2796 or 2797 => HitRule.Guaranteed,
		2591 => When(source.Hp < target.Hp),
		2592 => field == 18 ? HitRule.GuaranteedEffects : HitRule.Guaranteed,
		3456 => When(HasStages(source) || HasStages(target)),
		3747 => When(AdviceField.HasEmpty(source) || AdviceField.HasEmpty(target)),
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
		2120 or 2297 or 2364 or 2418 or 2530 => When(field is not (0 or 21 or 100)),
		2275 or 2276 => When(source.MaxHp < target.MaxHp),
		3498 or 3602 or 3696 => When(source.Hp <= target.Hp),
		3350 => When(HasStages(source)),
		3362 => When(source.Stages.Any(x => x > 0)),
		3632 => When(source.Stages[4] > 0),
		3737 => When(source.Shield > 0),
		_ => FromForum(move, source.Id)
	};

	private static HitRule FromForum(CombatSkill move, uint species)
	{
		// Only use explicit, standalone verdicts. A referenced move may have different conditions.
		if (!ForumBattleRules.For(species).Moves.TryGetValue(move.Id, out string text)
			|| text.Contains("\n效果参照")) return move.DescriptionHitRule;
		if (text.Contains("\n非必中"))
		{
			if (ConditionalHit.IsMatch(text)) return HitRule.Conditional;
			if (text.Contains("\n非必中，miss仍能")) return HitRule.GuaranteedEffects;
			if (text.Contains("\n非必中，miss无效。") || text.Contains("\n非必中。")) return HitRule.Normal;
			return HitRule.Conditional;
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
		@"命中后|命中时|命中才|[须需]命中|未命中|miss|命中率(?:不高|一般|会下降)|几乎必中|(?:^|本技能|[。，；])非必中",
		RegexOptions.IgnoreCase | RegexOptions.Compiled);
	private static readonly Regex ConditionalHit = new(
		@"(?:时|则|下|且|方|后|先手|后手|回合|回合内|目标|环境|对手|本次|下次|使其|令其|抵抗属性|连续使用|天气|强化|中|附身|进行|发动|并|令|条件|效果：)(?:使|自身)?(?:本技能|此技能|技能|攻击|额外)?必(?:定命)?中",
		RegexOptions.Compiled);

	internal static HitRule FromDescription(string description)
	{
		if (string.IsNullOrWhiteSpace(description)) return HitRule.Conditional;
		if (ConditionalHit.IsMatch(description)) return HitRule.Conditional;
		return RequiresHit.IsMatch(description) ? HitRule.Normal : HitRule.Guaranteed;
	}

	internal static bool Lands(HitRule rule, bool guaranteedPart, bool dodge, bool miss) =>
		rule == HitRule.Guaranteed || rule == HitRule.GuaranteedEffects && guaranteedPart || !dodge && !miss;
}

using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal static class BattleMatchup
{
	internal static int ChargeReduction(int reserveAttributes) =>
		reserveAttributes>0 ? Math.Min(60,30+10*reserveAttributes) : 0;

	// 属性表的 +2 是双重克制。只转换伤害倍率，不改变克制判定或抵抗档位。
	internal static double DamageMultiplier(int relation) => relation switch
	{
		>= 2 => 3d, 1 => 2d, 0 => 1d, -1 => .5d, _ => Math.Pow(2, relation)
	};

	internal static int? PerHitCap(SpiritState target) => FixedDamageForecast.Protected(target,3907) ? 200 : target.MaxHp > 0 && target.Guards.Any(guard =>
		guard.Active && guard.SkillId == 3991 && (!guard.CountdownUnknown || guard.MinimumTurns > 0))
		? target.MaxHp * 35 / 100 : null;

	internal static int Relation(int element, int? primary, int? secondary, int field, bool aria)
	{
		if (aria && field == 20 && (AttrChart.IsGod(primary ?? 0) || AttrChart.IsGod(secondary ?? 0)))
			return 1;
		// God skills use their chart once, including against dual types.
		if (AttrChart.IsGod(element))
		{
			int type = primary is > 0 ? primary.Value : secondary ?? 0;
			return AttrChart.Of(element, type);
		}
		int combined = Against(primary) + Against(secondary);
		return field == 24 && element == 11 ? Math.Max(0, combined) : combined;

		int Against(int? defense)
		{
			if (defense is not > 0) return 0;
			int relation = AttrChart.Of(element, defense.Value);
			// 神系保留属性表中的抵抗，星云不能把抵抗反转成普通技能的克制。
			if (AttrChart.IsGod(defense.Value)) return Math.Min(0, relation);
			return field == 20 ? -relation : relation;
		}
	}

	internal static int Relation(int element, CombatSpirit? target, int field, bool aria) =>
		Relation(element, target?.Element, target?.Features.Length > 1 ? target.Features[1] : null, field, aria);

	internal static double StageFactor(SpiritState pet, SpiritState rival, CombatSkill skill)
	{
		int offense = skill.DamageType == 1 ? 0 : 2;
		return Math.Clamp(BattleDamageCalculator.StageMultiplier(pet.Stages[offense]) /
			BattleDamageCalculator.StageMultiplier(rival.Stages[offense + 1]), 0.5, 1.5);
	}

	internal static (int Score, string Reason) Attack(BattleState state, CombatCatalog catalog, SpiritState pet,
		SpiritState rival, CombatSkill skill)
	{
		int field = state.Weather.ActiveId;
		int element = skill.Property;
		int relation = AdviceCloud.NoElements(rival) ? 0 : Relation(element, catalog.Spirit(rival.Id), field, BloodRules.HasAwakenedTalent(pet, 118));
		if (relation > 0 && pet.Charmed && BloodRules.HasAwakenedTalent(rival, 119)) relation = 0;
		int weather = WeatherFactor(field, element);
		double pressure = skill.PowerValue * StageFactor(pet, rival, skill);
		if (relation > 0 && BloodRules.HasAwakenedTalent(rival, 118)) pressure *= 0.75;
		int score = (int)Math.Round(pressure / 4) + skill.Speed + relation * 15 + weather * 10;
		string factor = relation > 0 ? "克制" : relation < 0 ? "被抵抗" : "";
		if (weather != 0) factor += weather > 0 ? "天气增伤" : "天气减伤";
		if (factor.Length == 0) factor = $"威力{skill.PowerValue}";
		return (Math.Clamp(score, 1, 70), $"{factor} · {skill.Speed}速");
	}

	internal static int FieldAccuracy(int field,int element,int percent) =>
		Math.Clamp(percent+((field,element) switch{(1,4)=>-5,(2,4)=>5,_=>0}),0,100);

	internal static double WeatherMultiplier(int field,int element) => (field,element) switch
	{
		(1,2)=>1.4, (1,19)=>1.2, (1,3)=>.6, (1,21)=>.8,
		(2,3)=>1.4, (2,21)=>1.2, (2,2)=>.6, (2,19)=>.8,
		(4,4)=>1.35,
		_=>WeatherFactor(field,element)>0?1.3:1
	};

	internal static int WeatherFactor(int field, int element) => (field, element) switch
	{
		(1, 2 or 19) or (2, 3 or 21) or (3, 6) or (4, 4) or (12, 18) or (13, 16) or (18, 13) => 1,
		(1, 3 or 21) or (2, 2 or 19) => -1,
		_ => 0
	};
}

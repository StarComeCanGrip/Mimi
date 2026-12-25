using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal static class SalemAdvice
{
	internal static (int Score, string Reason) Evaluate(BattleState state, CombatCatalog catalog,
		SpiritState pet, SpiritState rival, CombatSkill skill)
	{
		int field = state.WeatherLeft > 0 ? state.WeatherId : 0;
		bool aria = BloodRules.HasAwakenedTalent(pet, 118);
		bool recitative = BloodRules.HasAwakenedTalent(pet, 119);
		bool environment = BloodRules.IsEnvironment(field, catalog);
		int songs = aria || recitative ? pet.Chorus : -1;
		bool hurt = pet.MaxHp > 0 && pet.Hp * 2 <= pet.MaxHp;
		if (skill.Id == 3810)
		{
			if (hurt) return (180, "低血净化，回血减伤");
			if (aria && field is not (20 or 21) && pet.ImmuneStatus == 0 && pet.Hp * 3 < pet.MaxHp * 2)
				return (76, "回血防控，咏叹调可开星云");
			return (6, "净化回血，开启防控");
		}
		if (skill.Id == 3811)
		{
			if (songs == 0 && rival.Charmed) return (115, "解魅唱首歌，回全技能PP");
			if (hurt) return (110, "回血防控，追加固伤");
			if (songs is 1 or 2 && pet.Melody >= (aria ? 2 : 4)) return (80, "叠旋律，可再吟唱一首");
			return songs > 0 ? (38, "已吟唱，增固伤叠旋律") : (24, "回复精力，追加固伤");
		}
		if (skill.PowerValue <= 0) return (0, "");

		bool passive = pet.SkillIds.Contains((ushort)3810);
		int matchup = BattleMatchup.Relation(skill.Property, catalog.Spirit(rival.Id), field, aria);
		if (matchup > 0 && pet.Charmed && BloodRules.HasAwakenedTalent(rival, 119)) matchup = 0;
		bool ignoreResist = passive && songs >= 3 && matchup < 0;
		if (ignoreResist) matchup = 0;
		bool hail = field == 3 && skill.Property == 6;
		bool environmentBoost = recitative && environment;
		double power = skill.PowerValue * BloodRules.SalemSongMultiplier(songs);
		if (environmentBoost) power *= 1.25;
		if (matchup > 0 && (aria || BloodRules.HasAwakenedTalent(rival, 118))) power *= 0.75;
		int pressure = (int)Math.Round(power / 4 * BattleMatchup.StageFactor(pet, rival, skill));
		int score = pressure + skill.Speed + 1 + matchup * 15;
		if (hail) score += 10;
		if (passive) score += 3 + 2 * pet.Stages.Count(stage => stage < 0);
		string factor = (hail ? "冰雹·" : environmentBoost ? "环境增伤·" : "") +
			(ignoreResist ? "三歌破抵" : matchup < 0 ? "被抵抗" : matchup > 0 ? (field == 20 ? "星云反克" : "克制") :
			 songs >= 2 ? $"{songs}歌增威" : "");
		string Reason(string action) => factor.Length == 0 ? action : factor.TrimEnd('·') + "·" + action;
		switch (skill.Id)
		{
			case 3813:
				if (rival.Stages.Any(stage => stage > 0)) return (score + 55, Reason("首回必中清强"));
				if (rival.Charmed) return (score + 21, Reason("魅惑连发三回合"));
				return (score + 7, Reason(field == 20 ? "必中，有机会闪避" : "首回必中追加固伤"));
			case 3814:
				if (rival.Charmed && rival.MaxHp > 0 && rival.Hp * 2 >= rival.MaxHp)
					return (score + 27, Reason("魅惑群删追伤"));
				return (score + (rival.Charmed ? 12 : 0), Reason(rival.Charmed ? "魅惑群删压回复" : "吸全技能PP"));
			case 3812:
				if (pet.DisplayPpAt(0) is <= 1 && pet.SkillIds[0] != 0)
					return (score + 40, Reason("回首格PP"));
				if (pet.Hp < pet.MaxHp && pet.Stages.Any(stage => stage != 0))
					return (score + 22, Reason("重置自身强化吸血"));
				return (score, Reason(field == 3 ? "先手可续冰雹" : "先手可开冰雹"));
			default:
				return (score, Reason($"{skill.Speed}速威力技"));
		}
	}
}

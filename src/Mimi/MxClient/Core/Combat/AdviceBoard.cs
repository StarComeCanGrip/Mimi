using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace MxClient.Core.Combat;

internal sealed record AdviceMove(ushort Id, byte? Pp, byte? EstimatedPp, string? Name, int? Speed, int? Power, int? Element, int? DamageType, int? MaxPp, [property: JsonIgnore] string? Effect);

internal sealed record AdvicePet(int Index, bool Active, uint Species, string? SpeciesName, int? Element,
	int? SecondaryElement, ushort TalentId, ushort TalentLevel, int Chorus, int Melody, bool Charmed,
	ushort Hp, ushort MaxHp, int Shield, string Stages, string BuffIds, ushort ImmuneStatus, bool ImmuneExpel,
	bool ImmuneDebuff, int SealTurns, bool ExtraPp, int SwordQi, int SwordIntent, uint EntryMove,
	int FrostPact, bool IceFrost, int EntryTier, bool Hat, bool Clothes, bool Shoes, int Energy, int EnergyCount,
	int Dew, bool ExpelUsed, AdviceMove? Slot1, AdviceMove? Slot2, AdviceMove? Slot3, AdviceMove? Slot4)
{
	public string? Growth { get; init; }
	public int StageLockTurns { get; init; }
	public int Level { get; init; }
	public ushort? PanelSpeed { get; init; }
	public int PowerBonus { get; init; }
	public byte? HealingRate { get; init; }
	public string? Guards { get; init; }

	internal IEnumerable<AdviceMove> Moves()
	{
		if (Slot1 != null) yield return Slot1;
		if (Slot2 != null) yield return Slot2;
		if (Slot3 != null) yield return Slot3;
		if (Slot4 != null) yield return Slot4;
	}
}

internal sealed record AdviceBoard([property: JsonIgnore] DateTime BattleStart, uint Round, int Weather, int WeatherLeft, string? FieldEffect,
	uint LastRivalSkill, bool MyBud, bool RivalBud, AdvicePet[] Mine, AdvicePet[] Rival, int[] AllowedSlots, BattleAdvice? Local)
{
	public string? OpeningPlan { get; init; }
	public int[] AllowedSwitches { get; init; } = [];
	public BattleForecast? Forecast { get; init; }
	internal bool HasActions => AllowedSlots.Length + AllowedSwitches.Length > 0;
	internal bool Allows(int action) => action > 0 ? AllowedSlots.Contains(action) : action is >= -6 and < 0 && AllowedSwitches.Contains(-action);

	internal bool SameTurn(AdviceBoard other) => BattleStart == other.BattleStart && Round == other.Round &&
		SameLead(Mine[0], other.Mine[0]) && SameLead(Rival[0], other.Rival[0]);

	private static bool SameLead(AdvicePet before, AdvicePet after) => before.Index == after.Index &&
		before.Species == after.Species && (before.Hp == 0 && before.MaxHp > 0) == (after.Hp == 0 && after.MaxHp > 0);

	internal bool StillLegal(AdviceBoard original, int action)
	{
		if (!Allows(action) || !original.Allows(action) || !SameTurn(original)) return false;
		if (action < 0) return Mine.FirstOrDefault(pet => pet.Index == -action)?.Species ==
			original.Mine.FirstOrDefault(pet => pet.Index == -action)?.Species;
		if (Forecast?.Control?.AtRisk.Contains(action) == true && original.Forecast?.Control?.AtRisk.Contains(action) != true) return false;
		return Skill(Mine[0]) == Skill(original.Mine[0]);

		ushort? Skill(AdvicePet pet) => action switch { 1 => pet.Slot1?.Id, 2 => pet.Slot2?.Id, 3 => pet.Slot3?.Id, _ => pet.Slot4?.Id };
	}

	internal bool SameDecision(AdviceBoard other) => BattleStart == other.BattleStart && Round == other.Round &&
		Weather == other.Weather && WeatherLeft == other.WeatherLeft && FieldEffect == other.FieldEffect && LastRivalSkill == other.LastRivalSkill &&
		MyBud == other.MyBud && RivalBud == other.RivalBud && Local == other.Local && Forecast == other.Forecast &&
		AllowedSwitches.AsSpan().SequenceEqual(other.AllowedSwitches) &&
		AllowedSlots.AsSpan().SequenceEqual(other.AllowedSlots) && Mine.AsSpan().SequenceEqual(other.Mine) &&
		Rival.AsSpan().SequenceEqual(other.Rival);

	internal static AdviceBoard Capture(BattleState state, CombatCatalog? catalog, BattleAdvice? local, BattleForecast? forecast = null)
	{
		var active = state.MyActive!;
		var slots = !active.Died && state.Bar.CanAttack ? Enumerable.Range(1, 4).Where(slot => BattleAdvisor.Available(active, slot - 1)).ToArray() : [];
		var mine = Team(state.MySpirits, active);
		int field = state.WeatherLeft > 0 && state.WeatherId != 100 ? state.WeatherId : 0;
		return new AdviceBoard(state.StartedAt, state.Round, field, field == 0 ? 0 : state.WeatherLeft,
			field == 0 ? null : catalog?.Weather(field)?.Tooltip, state.LastRivalSkillId,
			state.MyLingYa, state.RivalLingYa, mine, Team(state.RivalSpirits, state.RivalActive!), slots, local)
		{
			AllowedSwitches = !active.Died && state.Bar.CanAttack && slots.Length == 0 &&
				(!active.SkillIds.Any(id => id != 0) || Enumerable.Range(0, 4).Any(slot => active.SkillIds[slot] != 0 && active.KnownPpAt(slot) == null))
				? [] : state.MySpirits.Where(pet => BattleAdvisor.CanEnter(state, pet) && mine.Any(entry => entry.Index == pet.Index))
				.Select(pet => pet.Index).Distinct().ToArray(),
			Forecast = forecast ?? BattleForecast.Build(state, catalog)
		};

		AdvicePet[] Team(List<SpiritState> team, SpiritState lead) => team.Where(pet => pet.Id != 0 && pet.Index != lead.Index)
			.Prepend(lead).Take(6).Select(pet => Project(pet, pet.Index == lead.Index, catalog)).ToArray();
	}

	internal static AdvicePet Project(SpiritState pet, bool active, CombatCatalog? catalog)
	{
		var species = catalog?.Spirit(pet.Id);
		return new AdvicePet(pet.Index, active, pet.Id, species?.Name, species?.Element,
			species?.Features.Length > 1 ? species.Features[1] : null, pet.TalentId, pet.TalentLevel,
			pet.Chorus, pet.Melody, pet.Charmed, pet.Hp, pet.MaxHp, pet.Shield,
			string.Join(',', pet.Stages), string.Join(',', pet.Buffs.Select(buff => buff.Id)), pet.ImmuneStatus,
			pet.ImmuneExpel, pet.ImmuneDebuff, pet.SealTurns, pet.ExtraPp, pet.FrostSwordQi, pet.FrostSwordIntent,
			pet.FrostSwordEntrySkillId, pet.FrostPact, pet.FrostDragonIceFrost, pet.FrostDragonEntryTier, pet.XiaoyuHat,
			pet.XiaoyuClothes, pet.XiaoyuShoes, pet.LingNeng, pet.LingNengCount, pet.LingLu, pet.DaiShanExpelUsed,
			Move(0), Move(1), Move(2), Move(3))
		{
			Level = pet.Level, PanelSpeed = pet.OwnPanelSpeed, PowerBonus = pet.PowerBonus,
			HealingRate = pet.HealingRate, StageLockTurns = pet.StageLockTurns, Growth = GrowthMarks(pet),
			Guards = string.Join(',', pet.Guards.Where(guard => guard.Active).Select(guard =>
				$"{guard.SkillId}:{(guard.Permanent ? "永久" : guard.CountdownUnknown ? "未知" : guard.Turns.ToString())}"))
		};

		AdviceMove? Move(int slot)
		{
			ushort id = pet.SkillIds[slot];
			if (id == 0) return null;
			var skill = catalog?.Skill(id);
			string? effect = skill?.Description;
			byte? pp = pet.KnownPpAt(slot);
			return new AdviceMove(id, pp, pp == null ? pet.DisplayPpAt(slot) : null, skill?.Name, skill?.Speed, skill?.PowerValue, skill?.Property, skill?.DamageType, skill?.PpMax, effect);
		}
	}

	internal static string? GrowthMarks(SpiritState pet)
	{
		var marks = new List<string>();
		if (pet.Id == 3447) marks.Add($"霜契{pet.FrostPact} 进场档{pet.FrostDragonEntryTier} 冰霜{(pet.FrostDragonIceFrost ? "有" : "无")}");
		if (pet.FrostSwordQi > 0 || pet.FrostSwordIntent > 0) marks.Add($"剑气{pet.FrostSwordQi} 剑意{pet.FrostSwordIntent}");
		if (pet.LingNeng > 0 || pet.LingLu > 0) marks.Add($"灵能{pet.LingNeng} 灵露{pet.LingLu}");
		if (pet.XiaoyuHat || pet.XiaoyuClothes || pet.XiaoyuShoes)
			marks.Add((pet.XiaoyuHat ? "帽子" : "") + (pet.XiaoyuClothes ? "衣服" : "") + (pet.XiaoyuShoes ? "鞋子" : ""));
		if (pet.QingFu > 0) marks.Add($"青蚨{pet.QingFu}");
		if (pet.RuinQi > 0) marks.Add($"墟气{pet.RuinQi}");
		if (pet.FireFeathers > 0) marks.Add($"火羽{pet.FireFeathers}");
		foreach (var entry in pet.TalentDisplayMarks)
		{
			if (entry.Key is not ("computation/self" or "crane/self" or "crane/hunt" or "yak/self" or "time_rewind/self" or "time_rewind/rewound" or "twin/self" or "twin/ice")) continue;
			if (entry.Value.Summary is { Length: > 0 and <= 48 } summary && !summary.Any(char.IsControl)) marks.Add(summary);
		}
		return marks.Count > 0 ? string.Join("，", marks) : null;
	}
}

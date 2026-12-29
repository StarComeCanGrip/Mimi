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
	public EagleMemory? Eagle { get; init; }
	public string? Growth { get; init; }
	public int StageLockTurns { get; init; }
	public int Level { get; init; }
	public ushort? PanelSpeed { get; init; }
	public BattlePanelStats? Panel { get; init; }
	public int? MaxSpeedEstimate { get; init; }
	public bool? CrystalExcited { get; init; }
	public double? BaseSpeed { get; init; }
	public int PowerBonus { get; init; }
	public byte? HealingRate { get; init; }
	public string? Guards { get; init; }
	public uint? ControlledFaintRound { get; init; }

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

	internal bool StillLegal(AdviceBoard original, int action) => AdviceEligibility.Allows(this, original, action);

	internal bool PanelsChanged(AdviceBoard other) => Mine.Any(p =>
		Array.Find(other.Mine, old => old.Index == p.Index && old.Species == p.Species) is { } before &&
		(p.Panel != before.Panel || p.PanelSpeed != before.PanelSpeed));

	internal bool SameBattleState(AdviceBoard other) => SameTurn(other) && Weather == other.Weather &&
		WeatherLeft == other.WeatherLeft && LastRivalSkill == other.LastRivalSkill && MyBud == other.MyBud &&
		RivalBud == other.RivalBud && Mine[0] == other.Mine[0] && Rival[0] == other.Rival[0];

	internal bool SameDecision(AdviceBoard other) => Local == other.Local && Forecast == other.Forecast && SamePosition(other);

	internal bool SamePosition(AdviceBoard other) => BattleStart == other.BattleStart && Round == other.Round &&
		Weather == other.Weather && WeatherLeft == other.WeatherLeft && FieldEffect == other.FieldEffect && LastRivalSkill == other.LastRivalSkill &&
		MyBud == other.MyBud && RivalBud == other.RivalBud && Forecast?.ControlRisk == other.Forecast?.ControlRisk &&
		Forecast?.Intent == other.Forecast?.Intent && Forecast?.Orpheus == other.Forecast?.Orpheus &&
		AllowedSwitches.AsSpan().SequenceEqual(other.AllowedSwitches) &&
		AllowedSlots.AsSpan().SequenceEqual(other.AllowedSlots) && Mine.AsSpan().SequenceEqual(other.Mine) &&
		Rival.AsSpan().SequenceEqual(other.Rival);

	internal static AdviceBoard Capture(BattleState state, CombatCatalog? catalog, BattleAdvice? local, BattleForecast? forecast = null)
	{
		var active = state.MyActive!;
		var slots = !active.Died && state.Bar.CanAttack ? Enumerable.Range(1, 4).Where(slot => BattleAdvisor.Available(active, slot - 1)).ToArray() : [];
		var mine = Team(state.MySpirits, active);
		var weather = state.Weather;
		int field = weather.DisplayId;
		return new AdviceBoard(state.StartedAt, state.Round, field, field == 0 ? 0 : weather.Remaining,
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
			.Prepend(lead).Take(6).Select(pet => Project(pet, pet.Index == lead.Index, catalog, state.Round)).ToArray();
	}

	internal static AdvicePet Project(SpiritState pet, bool active, CombatCatalog? catalog, uint round)
	{
		var species = catalog?.Spirit(pet.Id);
		return new AdvicePet(pet.Index, active, pet.Id, species?.Name, AdviceCloud.NoElements(pet) ? 0 : species?.Element,
			!AdviceCloud.NoElements(pet) && species?.Features.Length > 1 ? species.Features[1] : null, pet.TalentId, pet.TalentLevel,
			pet.Chorus, pet.Melody, pet.Charmed, pet.Hp, pet.MaxHp, pet.Shield,
			string.Join(',', pet.Stages), string.Join(',', pet.Buffs.Select(buff => buff.Id)), pet.ImmuneStatus,
			pet.ImmuneExpel, pet.ImmuneDebuff, pet.SealTurns, pet.ExtraPp, pet.FrostSwordQi, pet.FrostSwordIntent,
			pet.FrostSwordEntrySkillId, pet.FrostPact, pet.FrostDragonIceFrost, pet.FrostDragonEntryTier, pet.XiaoyuHat,
			pet.XiaoyuClothes, pet.XiaoyuShoes, pet.LingNeng, pet.LingNengCount, pet.LingLu, pet.DaiShanExpelUsed,
			Move(0), Move(1), Move(2), Move(3))
		{
			Eagle = pet.Eagle, Level = pet.Level, PanelSpeed = pet.OwnPanelSpeed, Panel = pet.OwnStats,
			MaxSpeedEstimate = BattlePetSpeeds.Maximum(pet, catalog), CrystalExcited = pet.Id == 3300 ? pet.CrystalExcited : null, PowerBonus = pet.PowerBonus,
			ControlledFaintRound = pet.Died && pet.ControlledFaintRound == round ? round : null,
			BaseSpeed = active && species?.Stats.Spd is > 0 ? species.Stats.Spd : null,
			HealingRate = pet.HealingRate, StageLockTurns = pet.StageLockTurns, Growth = GrowthMarks(pet, round),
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

	private static string? GrowthMarks(SpiritState pet, uint round)
	{
		var marks = new List<string>();
		if (pet.ContractSelfDamage > 0 && pet.Hp > 0)
			marks.Add($"契约自伤{pet.ContractSelfDamage}，下次出招前闪避非必中，血脉增威{pet.ContractPower:0.#}已计入估伤");
		if (pet.OrpheusEchoEndRound > round && pet.Hp > 0)
			marks.Add($"刻角续段预计余{pet.OrpheusEchoEndRound - round}回合，跟随主动招");
		if (OrpheusMechanics.DescribeMode(pet) is { } mode)
			marks.Add(mode.Count == "?" ? "移调/转调待确认" : mode.Key == "yidiao" ? "移调（推算）" : "转调（推算）");
		if (OrpheusMechanics.Describe(pet) is { } music)
			marks.Add((music.Summary ?? (music.Key == "orpheus_concerto" ? "协奏" : "音阶" + music.Count)) + "（推算）");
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
			if (entry.Key is "veil_fog" or "veil_blade")
			{
				marks.Add(entry.Key == "veil_fog" ? "雾灵（推算）" : "仗剑（推算）");
				continue;
			}
			if (entry.Key is not ("timed-target/crystal_electron" or "computation/self" or "crane/self" or "crane/hunt" or "yak/self" or "time_rewind/self" or "time_rewind/rewound" or "twin/self" or "twin/ice" or "morpheus/self" or "satiety/self") &&
				!entry.Key.StartsWith("morpheus/color/", StringComparison.Ordinal) &&
				!entry.Key.StartsWith("morpheus/sketch/", StringComparison.Ordinal)) continue;
			if (entry.Value.Summary is { Length: > 0 and <= 48 } summary && !summary.Any(char.IsControl)) marks.Add(summary);
		}
		return marks.Count > 0 ? string.Join("，", marks) : null;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace MxClient.Core.Combat;

internal sealed record ObservedMineSkill(uint Round, int Index, uint Species, ushort Id, bool Missed);

internal sealed record AdviceMove(ushort Id, byte? Pp, byte? EstimatedPp, string? Name, int? Speed, int? Power, int? Element, int? DamageType, int? MaxPp, [property: JsonIgnore] string? Effect);

// AdvicePet participates in record equality across independent captures of the same turn.
// Keep the replay JSON object shape, but compare marks by value regardless of insertion order.
internal sealed class AdviceArenaMarks : Dictionary<string, string>, IEquatable<AdviceArenaMarks>
{
	public AdviceArenaMarks() : base(StringComparer.Ordinal) { }

	public bool Equals(AdviceArenaMarks? other)
	{
		if (ReferenceEquals(this, other)) return true;
		if (other == null || Count != other.Count) return false;
		foreach (var (key, value) in this)
			if (!other.TryGetValue(key, out var found) || found != value) return false;
		return true;
	}

	public override bool Equals(object? obj) => obj is AdviceArenaMarks other && Equals(other);

	public override int GetHashCode()
	{
		int hash = 0;
		foreach (var (key, value) in this) hash ^= HashCode.Combine(key, value);
		return hash;
	}

	internal static AdviceArenaMarks? Capture(SpiritState pet)
	{
		AdviceArenaMarks? marks = null;
		foreach (var mark in pet.TalentDisplayMarks.Values)
		{
			if (mark.Key is not ("mirror_phoenix" or "jade_deer" or "sea_fury" or "bright_light" or
				"thunder_angel" or "crane_hunt" or "crane_resonance")) continue;
			marks ??= new();
			marks[mark.Key] = mark.Key == "mirror_phoenix" ? mark.Summary ?? "" : mark.Count ?? mark.Summary ?? "";
		}
		return marks;
	}
}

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
	private readonly AdviceArenaMarks? _arenaMarks;
	public AdviceArenaMarks? ArenaMarks
	{
		get => _arenaMarks;
		init => _arenaMarks = value is { Count: > 0 } ? value : null;
	}
    public int? DeerMarker {get;init;}
    public int? RuinQi {get;init;}
    public int? QingFu {get;init;}
    public int? QingFuCollections {get;init;}
    public YoulingState? Youling {get;init;}
    public int? DouQi {get;init;}
    public int Demon {get;init;}
    public bool PandoraShadow {get;init;}
    public bool PandoraShadowUnlocked {get;init;}
    public byte Sex { get; init; }
    public byte Closeness { get; init; }
    public byte Affiliation { get; init; }
    public BattleGear? Gear { get; init; }
    public GuardianPetStats? Guardian { get; init; }
	public BattlePanelStats? Panel { get; init; }
	public int? MaxSpeedEstimate { get; init; }
	public bool? CrystalExcited { get; init; }
	public double? BaseSpeed { get; init; }
	public int PowerBonus { get; init; }
	public byte? HealingRate { get; init; }
	public string? Guards { get; init; }
	public uint? ControlledFaintRound { get; init; }
	public bool StatusImmunityKnown { get; init; }
	public bool ImmuneAllAbnormal { get; init; }
	public string? ImmuneStatusIds { get; init; }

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
    [JsonIgnore] internal LocalBattleInput? Simulation { get; init; }
	public ObservedMineSkill? LastMineSkill { get; init; }
	public int[] AllowedSwitches { get; init; } = [];
	public BattleForecast? Forecast { get; init; }
	internal bool HasActions => AllowedSlots.Length + AllowedSwitches.Length > 0;
	internal bool Allows(int action) => action > 0 ? AllowedSlots.Contains(action) : action is >= -6 and < 0 && AllowedSwitches.Contains(-action);

	internal bool SameTurn(AdviceBoard other) => BattleStart == other.BattleStart && Round == other.Round &&
		SameLead(Mine[0], other.Mine[0]) && SameLead(Rival[0], other.Rival[0]);

	private static bool SameLead(AdvicePet before, AdvicePet after) => before.Index == after.Index &&
		before.Species == after.Species && (before.Hp == 0 && before.MaxHp > 0) == (after.Hp == 0 && after.MaxHp > 0);

	internal bool StillLegal(AdviceBoard original, int action) => AdviceEligibility.Allows(this, original, action);

    // A full simulation compares dangerous legal plays, including sacrifices.
    // Ordinary provider responses and timeout fallbacks retain their forecast checks.
    internal bool SearchLegal(AdviceBoard original, int action) =>
        Simulation!=null && original.Simulation!=null && SamePosition(original) &&
        Simulation.State.SimHistory==original.Simulation.State.SimHistory &&
        Allows(action) && original.Allows(action) &&
        (action<0 || Mine[0].Hp>0);

    internal bool StillLegal(AdviceBoard original,BattleAdvice advice) => advice.Searched
        ? SearchLegal(original,advice.Slot) : StillLegal(original,advice.Slot);

	internal bool PanelsChanged(AdviceBoard other) => Mine.Any(p =>
		Array.Find(other.Mine, old => old.Index == p.Index && old.Species == p.Species) is { } before &&
		(p.Panel != before.Panel || p.PanelSpeed != before.PanelSpeed));

	internal bool SameBattleState(AdviceBoard other) => SameTurn(other) && Weather == other.Weather &&
		WeatherLeft == other.WeatherLeft && LastRivalSkill == other.LastRivalSkill && MyBud == other.MyBud &&
		RivalBud == other.RivalBud && LastMineSkill == other.LastMineSkill && Mine[0] == other.Mine[0] && Rival[0] == other.Rival[0];

	internal bool SameDecision(AdviceBoard other) => Local == other.Local && Forecast == other.Forecast && SamePosition(other);

	internal bool SamePosition(AdviceBoard other) => BattleStart == other.BattleStart && Round == other.Round &&
		Weather == other.Weather && WeatherLeft == other.WeatherLeft && FieldEffect == other.FieldEffect && LastRivalSkill == other.LastRivalSkill &&
		MyBud == other.MyBud && RivalBud == other.RivalBud && LastMineSkill == other.LastMineSkill && Forecast?.ControlRisk == other.Forecast?.ControlRisk &&
		Forecast?.Intent == other.Forecast?.Intent && Forecast?.Orpheus == other.Forecast?.Orpheus &&
		AllowedSwitches.AsSpan().SequenceEqual(other.AllowedSwitches) &&
		AllowedSlots.AsSpan().SequenceEqual(other.AllowedSlots) && Mine.AsSpan().SequenceEqual(other.Mine) &&
		Rival.AsSpan().SequenceEqual(other.Rival);

	internal static AdviceBoard Capture(BattleState state, CombatCatalog? catalog, BattleAdvice? local, BattleForecast? forecast = null)
	{
		var active = state.MyActive!;
		bool stopped = !active.Died && HardControl.StopsCommand(state,active);
		var slots = !active.Died && !stopped && state.Bar.CanAttack ? Enumerable.Range(1, 4).Where(slot => BattleAdvisor.Available(active, slot - 1)).ToArray() : [];
		var mine = Team(state.MySpirits, active, state.MyGuardianStats);
		var weather = state.Weather;
		int field = weather.DisplayId;
		// 阵亡补位没有普通出招栏，也没有可攻击的 Bar。必须在同一帧暴露
		// 所有合法替补，交给补位建议链选择，不能退回原生随机补位。
		bool forcedReplacement = active.Died;
		bool passiveSwitch = !active.Died && !stopped && state.Bar.CanChangeSpirit;
		return new AdviceBoard(state.StartedAt, state.Round, field, field == 0 ? 0 : weather.Remaining,
			field == 0 ? null : catalog?.Weather(field)?.Tooltip, state.LastRivalSkillId,
			state.MyLingYa, state.RivalLingYa, mine, Team(state.RivalSpirits, state.RivalActive!, state.RivalGuardianStats), slots, local)
		{
			LastMineSkill = state.LastMineSkill is { } recent && recent.Index == active.Index &&
				recent.Species == active.Id && recent.Round <= state.Round ? recent : null,
			AllowedSwitches = (forcedReplacement || passiveSwitch)
				? state.MySpirits.Where(pet => BattleAdvisor.CanEnter(state, pet) && mine.Any(entry => entry.Index == pet.Index))
					.Select(pet => pet.Index).Distinct().ToArray()
				: [],
			Forecast = forecast ?? BattleForecast.Build(state, catalog)
		};

		AdvicePet[] Team(List<SpiritState> team, SpiritState lead, GuardianPetStats? guardian) => team.Where(pet => pet.Id != 0 && pet.Index != lead.Index)
			.Prepend(lead).Take(6).Select(pet => Project(pet, pet.Index == lead.Index, catalog, state.Round) with { Guardian = guardian }).ToArray();
	}

	internal static AdvicePet Project(SpiritState pet, bool active, CombatCatalog? catalog, uint round)
	{
		var species = catalog?.Spirit(pet.Id);
		return new AdvicePet(pet.Index, active, pet.Id, species?.Name, AdviceCloud.NoElements(pet) ? 0 : species?.Element,
			!AdviceCloud.NoElements(pet) && species?.Features.Length > 1 ? species.Features[1] : null, pet.TalentId, pet.TalentLevel,
			pet.Chorus, pet.Melody, pet.Charmed, pet.Hp, pet.MaxHp, pet.AbsorbingShield,
			string.Join(',', pet.Stages), string.Join(',', pet.Buffs.Select(buff => buff.Id)), pet.ImmuneStatus,
			pet.ImmuneExpel, pet.ImmuneDebuff, pet.SealTurns, pet.ExtraPp, pet.FrostSwordQi, pet.FrostSwordIntent,
			pet.FrostSwordEntrySkillId, pet.FrostPact, pet.FrostDragonIceFrost, pet.FrostDragonEntryTier, pet.XiaoyuHat,
			pet.XiaoyuClothes, pet.XiaoyuShoes, pet.LingNeng, pet.LingNengCount, pet.LingLu, pet.DaiShanExpelUsed,
			Move(0), Move(1), Move(2), Move(3))
		{
			Eagle = pet.Eagle, Level = pet.Level, PanelSpeed = pet.OwnPanelSpeed, Panel = pet.OwnStats,
            RuinQi = pet.TalentId==33?pet.RuinQi:null,
            DeerMarker=pet.AuraHundreds,
            QingFu=pet.QingFu>0?pet.QingFu:null,
            Youling=pet.Youling,
            QingFuCollections=pet.TalentId==121 && pet.BloodKey=="qingfu" && pet.BloodCount>=0?pet.BloodCount:null,
            DouQi = pet.TalentId==76?pet.DouQi:null,
            Demon=pet.Demon,PandoraShadow=pet.PandoraShadow,PandoraShadowUnlocked=pet.PandoraShadowUnlocked,
			ArenaMarks = AdviceArenaMarks.Capture(pet),
            Affiliation = pet.Affiliation, Sex = pet.Sex, Closeness = pet.Closeness, Gear = BattleGear.From(pet),
			MaxSpeedEstimate = BattlePetSpeeds.Maximum(pet, catalog), CrystalExcited = pet.Id == 3300 ? pet.CrystalExcited : null, PowerBonus = pet.PowerBonus,
			ControlledFaintRound = pet.Died && pet.ControlledFaintRound == round ? round : null,
			StatusImmunityKnown = pet.FieldStatusKnown,
			ImmuneAllAbnormal = pet.FieldStatusKnown && (pet.ImmuneStatus & 0x8000) != 0,
			ImmuneStatusIds = pet.FieldStatusKnown
				? string.Join(',', Enumerable.Range(1, 13).Where(status => (pet.ImmuneStatus & (1 << (status - 1))) != 0))
				: null,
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
        if(LuciferRules.Marks(pet) is int sly) marks.Add($"狡黠{sly}/3"+(LuciferRules.Fallen(pet)?"·堕落":""));
        else if(LuciferRules.Fallen(pet))marks.Add("狡黠·堕落");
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

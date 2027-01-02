using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Combat.State;

namespace MxClient.Core.Combat;

public sealed class SpiritState
{

	public int Index { get; init; }

	public uint Id { get; set; }

	public ushort SkinNumber { get; init; }

	public byte Level { get; set; }

	public byte Sex { get; set; }

	public byte Affiliation { get; set; }

	public byte Closeness { get; set; }

	public OwnBattlePanelEvidence? OwnPanelEvidence { get; set; }

	public ushort? OwnPanelSpeed { get; set; }

	internal BattlePanelStats? OwnStats { get; set; }
	internal YoulingState? Youling { get; set; }

	internal bool? CrystalExcited { get; set; }

	public ushort Hp { get; set; }

	public ushort MaxHp { get; set; }

	public bool IsOpeningEntry { get; set; }

	private readonly SkillPpState _pp = new();

	public byte[] Pps => _pp.Reported;

	public bool PpKnown
	{
		get => _pp.AllConfirmed;
		set => _pp.AllConfirmed = value;
	}

	public GuardState Guard { get; }

	public Dictionary<uint, GuardState> GuardEffects { get; }

	internal SummaryGuardReceipt[] GuardReceipts { get; set; } = Array.Empty<SummaryGuardReceipt>();

	internal uint GuardReceiptRound { get; set; }

	public IEnumerable<GuardState> Guards => GuardEffects.Count > 0
		? GuardEffects.Values
		: Guard.Active || Guard.CountdownUnknown ? new[] { Guard } : Array.Empty<GuardState>();


	public ushort[] SkillIds { get; }

	public Dictionary<uint, int> BlindUsesBySkill { get; }

	public Dictionary<string, TalentDisplayMark> TalentDisplayMarks { get; }

	public List<BuffInfo> Buffs { get; }

	public ushort Proxy { get; set; }

	public List<EquipInfo> Equips { get; }

	public int Yang { get; set; }

	public int Yin { get; set; }
	public int FrostSwordQi { get; set; }
	public int FrostSwordIntent { get; set; }
	public uint FrostSwordEntrySkillId { get; set; }
	internal uint FrostSwordComboStart { get; set; }
	internal int FrostSwordComboLength { get; set; }
	internal uint FrostSwordComboRewardRound { get; set; }
	public int FrostPact { get; set; }
	public bool FrostDragonIceFrost { get; set; }
	public bool FrostDragonFirstEntryGranted { get; set; }
	public int FrostDragonEntryTier { get; set; }
	public uint FrostDragonComboStart { get; set; }
	public int FrostDragonComboLength { get; set; }
	public int FrostDragonRecordedPower { get; set; }
	public bool FrostDragonBonusPending { get; set; }
	public bool XiaoyuHat { get; set; }
	public bool XiaoyuClothes { get; set; }
	public bool XiaoyuShoes { get; set; }
	internal uint XiaoyuHatThroughRound { get; set; }

	public ushort TalentId { get; set; }

	public ushort TalentLevel { get; set; }

	public int[] Stages { get; }

	public int Melody { get; set; }

	public int Chorus { get; set; }

	public bool Charmed { get; set; }

	public string CharmNote { get; set; }

	public int Healed { get; set; }

	public int Demon { get; set; }

	public bool PandoraShadowUnlocked { get; set; }

	public bool PandoraShadow { get; set; }

	public bool WuShengMarked { get; set; }

	public int WuShengSurvivalSourceIndex { get; set; }

	public uint WuShengGlowRound { get; set; }

	public int ZhanYe { get; set; }

	public int ZhanYeStates { get; set; }

	public int ZhanActions { get; set; }

	public int ZhanActionProgressStates { get; set; }

	public int ZhanResistProgressStates { get; set; }

	public int ZhanWeakProgressStates { get; set; }

	public int ZhanPassiveStates { get; set; }

	public int LingLu { get; set; }

	public int LingNeng { get; set; }

	public int LingNengCount { get; set; }

	public bool DaiShanExpelUsed { get; set; }

	public bool LingYaGiven { get; set; }

	public int DouQi { get; set; }

	public int BaiDuo { get; set; }

	[CompilerGenerated]
	private readonly HashSet<(int, uint)> hspg7KOWmHl;

	public HashSet<(int Index, uint Id)> BaiDuoTargets
	{
		[CompilerGenerated]
		get
		{
			return hspg7KOWmHl;
		}
	}

	public int LianYunUses { get; set; }

	public uint LianYunLastRound { get; set; }

	public bool NextPiJiaUnconditional { get; set; }

	public int SealTurns { get; set; }

	public uint SealSourceUin { get; set; }

	public byte SealSourceIndex { get; set; }

	public uint SealSourceSkill { get; set; }

	[CompilerGenerated]
	private bool i1Wg7c16gm1;

	public bool YouHun { get; set; }

	public int KsEntryUses { get; set; }

	public int RabbitEntryUses { get; set; }

	public uint RabbitEntryLastUseRound { get; set; }

	public int StageLockTurns { get; set; }

	public uint StageLockStartRound { get; set; }

	public uint StageLockSourceUin { get; set; }

	public byte StageLockSourceIndex { get; set; }

	public bool StageLockUntilTargetLeaves { get; set; }

	public byte IntensifyLock { get; set; }

	public ushort ImmuneStatus { get; set; }

	public bool ImmuneDebuff { get; set; }

	public bool ExtraPp { get; set; }

	public bool ImmuneExpel { get; set; }

	public bool FieldStatusKnown { get; set; }

	public int Shield { get; set; }

    // The client reports whole hundreds of 灵气 in the shield slot. In simulations
    // and new recordings this counter is separate, so a real shield stays usable.
    internal int? DeerMarker {get;set;}
    internal bool HasDeerIndicator => Id==3018 && TalentId==36 && TalentLevel>0 &&
        DeerMarker==null && Shield is >=1 and <=6;
    internal int AbsorbingShield => HasDeerIndicator?0:Shield;
    internal int? AuraHundreds => DeerMarker ?? (HasDeerIndicator?Shield:null);

	public byte? HealingRate { get; set; }

	public uint SealStartRound { get; set; }

	public uint BlockedSkillId { get; set; }

	public uint RecordedSkillId { get; set; }

	public int QiYunTurns { get; set; }

	public string BloodKey { get; set; }

	public int BloodCount { get; set; }

	// 旧战报可能没有墟之气。明确记录的 0 表示已耗尽，不能按首发 6 层补回。
	internal int? RecordedRuinQi { get; private set; }
	public int RuinQi { get => RecordedRuinQi ?? 0; set => RecordedRuinQi = value; }

	public int FireFeathers { get; set; }

	public int MedeaMarks { get; set; }

	[CompilerGenerated]
	private int kIfg7UTsNxG;

	public int HeavenFire { get; set; }

	public ushort OrpheusStates { get; set; }

	public bool OrpheusTalentAssumed { get; set; }

	public byte OrpheusModeStates { get; set; }
	internal EagleMemory? Eagle { get; set; }
	internal uint OrpheusEchoEndRound { get; set; }
	internal int ContractSelfDamage { get; set; }
	internal uint? ControlledFaintRound { get; set; }
	internal void RecordFaint(uint round, int activeIndex) => ControlledFaintRound =
		Index == activeIndex && Buffs.Exists(buff => buff.Id is 1 or 2 or 4 or 8 or 11) ? round : null;
	internal double ContractPower => BloodRules.HasAwakenedTalent(this, 66) ? Math.Min(100, ContractSelfDamage * 0.3) : 0;

	[CompilerGenerated]
	private int ICvg7hL8JQY;

	[CompilerGenerated]
	private uint HaTg7XC87QG;

	internal bool HasUsedFireFeatherSkill { get; set; }

	internal int LastFireFeatherSkillPp { get; set; }

	public string BloodTip { get; set; }

	public string? BloodSummary { get; set; }

	public int PowerBonus { get; set; }

	public int QingFu { get; set; }

	public string EquationNote { get; set; }

	public int GangA { get; set; }

	public string GangTip { get; set; }

	public int GangB { get; set; }

	public int GangCap { get; set; }

	public int DanceGift { get; set; }

	public bool Died
	{
		get
		{
			if (MaxHp > 0)
			{
				return Hp == 0;
			}
			return false;
		}
	}

	public int HpPercent
	{
		get
		{
			if (MaxHp != 0)
			{
				return (int)((long)Hp * 100L / MaxHp);
			}
			return 0;
		}
	}

	public int DisplayPercent
	{
		get
		{
			if (Hp != 0 && MaxHp != 0)
			{
				return Math.Max(1, HpPercent);
			}
			return 0;
		}
	}

	public byte? KnownPpAt(int slot) => _pp.Confirmed(slot);
	internal byte? DisplayPpAt(int slot) => _pp.Display(slot);
	internal void PreviewSkillUse(int slot) => _pp.Preview(slot);
	internal void ClearPpPreview() => _pp.ClearPreview();
	internal void SetKnownPp(int slot, byte remaining) => _pp.Confirm(slot, remaining);
	internal void IncreasePpEstimate(int slot, int amount, int maximum) => _pp.Refund(slot, amount, maximum);
	internal bool DecreasePpEstimate(int slot, int amount) => _pp.Deduct(slot, amount);
	internal void RetainPpEstimate(int slot, bool includePreview) => _pp.Retain(slot, includePreview);

	internal void ImportPrimaryGuard()
	{
		if (GuardEffects.Count == 0 && (Guard.Active || Guard.CountdownUnknown))
		{
			GuardEffects[Guard.SkillId] = Guard.Clone();
		}
	}

	internal GuardState GetOrCreateGuard(uint skillId)
	{
		ImportPrimaryGuard();
		if (!GuardEffects.TryGetValue(skillId, out var guard))
		{
			guard = new GuardState { SkillId = skillId };
			GuardEffects.Add(skillId, guard);
		}
		return guard;
	}

	internal void RemoveGuard(uint skillId)
	{
		ImportPrimaryGuard();
		GuardEffects.Remove(skillId);
		if (Guard.SkillId == skillId) Guard.Clear();
		ProjectPrimaryGuard();
	}

	internal void ProjectPrimaryGuard()
	{
		foreach (var (skillId, effect) in GuardEffects)
		{
			if (!effect.Active && !effect.CountdownUnknown) GuardEffects.Remove(skillId);
		}
		var primary = GuardEffects.Values
			.OrderByDescending(effect => effect.Scope == "AllAbnormal" && effect.Active)
			.ThenByDescending(effect => effect.Active)
			.ThenByDescending(effect => effect.Permanent)
			.ThenByDescending(effect => effect.CountdownUnknown ? effect.MinimumTurns : effect.Turns)
			.ThenByDescending(effect => effect.MaximumTurns)
			.ThenBy(effect => effect.SkillId)
			.FirstOrDefault();
		if (primary == null) Guard.Clear();
		else Guard.CopyFrom(primary);
	}

	internal int QCogiQBbtDU(uint P_0)
	{
		return AXogiNLiqm9(SkillIds, P_0);
	}

	internal static int AXogiNLiqm9(ushort[] P_0, uint P_1)
	{
		if ((P_1 > 65535 || P_1 == 0) ? true : false)
		{
			return -1;
		}
		int num = Array.IndexOf(P_0, (ushort)P_1);
		if (num < 0 || Array.LastIndexOf(P_0, (ushort)P_1) != num)
		{
			return -1;
		}
		return num;
	}

	[SpecialName]
	[CompilerGenerated]
	internal bool gnkgiAfpKVC()
	{
		return i1Wg7c16gm1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void TcSgi1d3FT3(bool P_0)
	{
		i1Wg7c16gm1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal int snwgizw4o2L()
	{
		return kIfg7UTsNxG;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void Rq8gFbwagFs(int P_0)
	{
		kIfg7UTsNxG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal int M4YgFgohWMw()
	{
		return ICvg7hL8JQY;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void HbvgFHPgCui(int P_0)
	{
		ICvg7hL8JQY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal uint owbgFEvvb43()
	{
		return HaTg7XC87QG;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void R37gFuBfUO3(uint P_0)
	{
		HaTg7XC87QG = P_0;
	}

	public void ClearStages()
	{
		Array.Clear(Stages);
	}

    // Assigned only on simulator-owned copies. No live instance is reused.
    internal int SimulationSlot { get; set; }

    // The roster, equipment, skills and panel are fixed within one search.
    // Reset every field that a simulated action can mutate.
    internal void ResetSearchPet(SpiritState from)
    {
        Hp=from.Hp;
        Shield=from.Shield;
        MedeaMarks=from.MedeaMarks;
        Demon=from.Demon;
        PandoraShadow=from.PandoraShadow;
        PandoraShadowUnlocked=from.PandoraShadowUnlocked;
        DeerMarker=from.DeerMarker;
        ControlledFaintRound=from.ControlledFaintRound;
        StageLockTurns=from.StageLockTurns;
        ImmuneStatus=from.ImmuneStatus;
        ImmuneDebuff=from.ImmuneDebuff;
        ImmuneExpel=from.ImmuneExpel;
        FieldStatusKnown=from.FieldStatusKnown;
        ExtraPp=from.ExtraPp;
        CrystalExcited=from.CrystalExcited;
        Eagle=from.Eagle;
        FrostDragonIceFrost=from.FrostDragonIceFrost;
        FrostPact=from.FrostPact;
        FrostDragonEntryTier=from.FrostDragonEntryTier;
        FrostDragonFirstEntryGranted=from.FrostDragonFirstEntryGranted;
        FrostDragonRecordedPower=from.FrostDragonRecordedPower;
        Melody=from.Melody;
        Chorus=from.Chorus;
        Charmed=from.Charmed;
        BloodKey=from.BloodKey;
        BloodCount=from.BloodCount;
        QingFu=from.QingFu;
        XiaoyuHat=from.XiaoyuHat;
        from._pp.CopyTo(_pp);
        from.Stages.AsSpan().CopyTo(Stages);
        DanceGift = from.DanceGift;
        Buffs.Clear();
        if(from.Buffs.Count!=0) Buffs.AddRange(from.Buffs);
        Guard.CopyFrom(from.Guard);
        GuardEffects.Clear();
        foreach(var pair in from.GuardEffects) GuardEffects.Add(pair.Key,pair.Value.Clone());
        TalentDisplayMarks.Clear();
        foreach(var pair in from.TalentDisplayMarks) TalentDisplayMarks.Add(pair.Key,pair.Value);
    }

	public SpiritState Copy()
	{
		SpiritState spiritState = new SpiritState
		{
			Index = Index,
			Id = Id,
			SkinNumber = SkinNumber,
			Level = Level,
			Sex = Sex,
			Affiliation = Affiliation,
			Closeness = Closeness,
			OwnPanelEvidence = OwnPanelEvidence,
			OwnPanelSpeed = OwnPanelSpeed,
			OwnStats = OwnStats,
			Youling = Youling,
			CrystalExcited = CrystalExcited,
			TalentId = TalentId,
			TalentLevel = TalentLevel,
			Hp = Hp,
			MaxHp = MaxHp,
			IsOpeningEntry = IsOpeningEntry,
			Proxy = Proxy,
			Yang = Yang,
			Yin = Yin,
			FrostSwordQi = FrostSwordQi,
			FrostSwordIntent = FrostSwordIntent,
			FrostSwordEntrySkillId = FrostSwordEntrySkillId,
			FrostSwordComboStart = FrostSwordComboStart,
			FrostSwordComboLength = FrostSwordComboLength,
			FrostSwordComboRewardRound = FrostSwordComboRewardRound,
			FrostPact = FrostPact,
			FrostDragonIceFrost = FrostDragonIceFrost,
			FrostDragonFirstEntryGranted = FrostDragonFirstEntryGranted,
			FrostDragonEntryTier = FrostDragonEntryTier,
			FrostDragonComboStart = FrostDragonComboStart,
			FrostDragonComboLength = FrostDragonComboLength,
			FrostDragonRecordedPower = FrostDragonRecordedPower,
			FrostDragonBonusPending = FrostDragonBonusPending,
			XiaoyuHat = XiaoyuHat,
			XiaoyuClothes = XiaoyuClothes,
			XiaoyuShoes = XiaoyuShoes,
			XiaoyuHatThroughRound = XiaoyuHatThroughRound,
			Melody = Melody,
			Chorus = Chorus,
			Charmed = Charmed,
			CharmNote = CharmNote,
			Healed = Healed,
			Demon = Demon,
			PandoraShadowUnlocked = PandoraShadowUnlocked,
			PandoraShadow = PandoraShadow,
			WuShengMarked = WuShengMarked,
			WuShengSurvivalSourceIndex = WuShengSurvivalSourceIndex,
			WuShengGlowRound = WuShengGlowRound,
			ZhanYe = ZhanYe,
			ZhanYeStates = ZhanYeStates,
			ZhanActions = ZhanActions,
			ZhanActionProgressStates = ZhanActionProgressStates,
			ZhanResistProgressStates = ZhanResistProgressStates,
			ZhanWeakProgressStates = ZhanWeakProgressStates,
			ZhanPassiveStates = ZhanPassiveStates,
			LingLu = LingLu,
			LingNeng = LingNeng,
			LingNengCount = LingNengCount,
			DaiShanExpelUsed = DaiShanExpelUsed,
			LingYaGiven = LingYaGiven,
			DouQi = DouQi,
			BaiDuo = BaiDuo,
			LianYunUses = LianYunUses,
			LianYunLastRound = LianYunLastRound,
			NextPiJiaUnconditional = NextPiJiaUnconditional,
			SealTurns = SealTurns,
			SealStartRound = SealStartRound,
			SealSourceUin = SealSourceUin,
			SealSourceIndex = SealSourceIndex,
			SealSourceSkill = SealSourceSkill
		};
		spiritState.TcSgi1d3FT3(gnkgiAfpKVC());
		spiritState.BlockedSkillId = BlockedSkillId;
		spiritState.RecordedSkillId = RecordedSkillId;
		spiritState.QiYunTurns = QiYunTurns;
		spiritState.BloodKey = BloodKey;
		spiritState.BloodCount = BloodCount;
		spiritState.RecordedRuinQi = RecordedRuinQi;
		spiritState.HbvgFHPgCui(M4YgFgohWMw());
		spiritState.R37gFuBfUO3(owbgFEvvb43());
		spiritState.FireFeathers = FireFeathers;
		spiritState.MedeaMarks = MedeaMarks;
		spiritState.Rq8gFbwagFs(snwgizw4o2L());
		spiritState.HeavenFire = HeavenFire;
		spiritState.OrpheusStates = OrpheusStates;
		spiritState.OrpheusTalentAssumed = OrpheusTalentAssumed;
		spiritState.OrpheusModeStates = OrpheusModeStates;
		spiritState.Eagle = Eagle;
		spiritState.OrpheusEchoEndRound = OrpheusEchoEndRound;
		spiritState.ContractSelfDamage = ContractSelfDamage;
		spiritState.ControlledFaintRound = ControlledFaintRound;
		spiritState.BloodTip = BloodTip;
		spiritState.BloodSummary = BloodSummary;
		spiritState.PowerBonus = PowerBonus;
		spiritState.QingFu = QingFu;
		spiritState.EquationNote = EquationNote;
		spiritState.GangA = GangA;
		spiritState.GangTip = GangTip;
		spiritState.GangB = GangB;
		spiritState.GangCap = GangCap;
		spiritState.DanceGift = DanceGift;
		spiritState.YouHun = YouHun;
		spiritState.KsEntryUses = KsEntryUses;
		spiritState.RabbitEntryUses = RabbitEntryUses;
		spiritState.RabbitEntryLastUseRound = RabbitEntryLastUseRound;
		spiritState.StageLockTurns = StageLockTurns;
		spiritState.IntensifyLock = IntensifyLock;
		spiritState.ImmuneStatus = ImmuneStatus;
		spiritState.ImmuneDebuff = ImmuneDebuff;
		spiritState.ExtraPp = ExtraPp;
		spiritState.ImmuneExpel = ImmuneExpel;
		spiritState.FieldStatusKnown = FieldStatusKnown;
		spiritState.GuardReceipts = GuardReceipts;
		spiritState.GuardReceiptRound = GuardReceiptRound;
		spiritState.Shield = Shield;
        spiritState.DeerMarker = DeerMarker;
		spiritState.HealingRate = HealingRate;
		spiritState.StageLockStartRound = StageLockStartRound;
		spiritState.StageLockSourceUin = StageLockSourceUin;
		spiritState.StageLockSourceIndex = StageLockSourceIndex;
		spiritState.StageLockUntilTargetLeaves = StageLockUntilTargetLeaves;
		SpiritState spiritState2 = spiritState;
		_pp.CopyTo(spiritState2._pp);
		Array.Copy(SkillIds, spiritState2.SkillIds, Math.Min(SkillIds.Length, spiritState2.SkillIds.Length));
		foreach (KeyValuePair<uint, int> item in BlindUsesBySkill)
		{
			spiritState2.BlindUsesBySkill.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<string, TalentDisplayMark> talentDisplayMark in TalentDisplayMarks)
		{
			spiritState2.TalentDisplayMarks.Add(talentDisplayMark.Key, talentDisplayMark.Value);
		}
		Array.Copy(Stages, spiritState2.Stages, Math.Min(Stages.Length, spiritState2.Stages.Length));
		spiritState2.Guard.CopyFrom(Guard);
		foreach (var (key, guardState2) in GuardEffects)
		{
			spiritState2.GuardEffects[key] = guardState2.Clone();
		}
		spiritState2.Buffs.AddRange(Buffs);
		spiritState2.Equips.AddRange(Equips);
		foreach (var baiDuoTarget in BaiDuoTargets)
		{
			spiritState2.BaiDuoTargets.Add(baiDuoTarget);
		}
		return spiritState2;
	}

	public SpiritState()
	{
		this.Guard = new GuardState();
		this.GuardEffects = new Dictionary<uint, GuardState>();
		this.SkillIds = new ushort[4];
		this.BlindUsesBySkill = new Dictionary<uint, int>();
		this.TalentDisplayMarks = new Dictionary<string, TalentDisplayMark>(StringComparer.Ordinal);
		this.Buffs = new List<BuffInfo>();
		this.Equips = new List<EquipInfo>();
		this.Stages = new int[8];
		this.CharmNote = "";
		hspg7KOWmHl = new HashSet<(int, uint)>();
		this.BloodKey = "";
		this.BloodCount = -1;
		this.BloodTip = "";
		this.EquationNote = "";
		this.GangA = -1;
		this.GangTip = "";
		this.GangCap = 2;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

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

	public ushort Hp { get; set; }

	public ushort MaxHp { get; set; }

	public bool IsOpeningEntry { get; set; }

	public byte[] Pps { get; }

	private byte _knownPpMask;

	private byte?[]? _estimatedPp;

	private int _pendingSkillSlot;

	public bool PpKnown
	{
		get => _knownPpMask == 0b1111;
		set
		{
			_knownPpMask = value ? (byte)0b1111 : (byte)0;
			_estimatedPp = null;
			ClearPpPreview();
		}
	}

	public GuardState Guard { get; }

	public Dictionary<uint, GuardState> GuardEffects { get; }

	[CompilerGenerated]
	private SummaryGuardReceipt[] YhAgFalWoDZ;

	[CompilerGenerated]
	private uint fJugF3djDfk;

	public IEnumerable<GuardState> Guards
	{
		get
		{
			if (GuardEffects.Count > 0)
			{
				return GuardEffects.Values;
			}
			object obj = ((!Guard.Active && !Guard.CountdownUnknown) ? ((object)Array.Empty<GuardState>()) : ((object)new GuardState[1] { Guard }));
			return (IEnumerable<GuardState>)obj;
		}
	}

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

	public byte? HealingRate { get; set; }

	public uint SealStartRound { get; set; }

	public uint BlockedSkillId { get; set; }

	public uint RecordedSkillId { get; set; }

	public int QiYunTurns { get; set; }

	public string BloodKey { get; set; }

	public int BloodCount { get; set; }

	public int RuinQi { get; set; }

	public int FireFeathers { get; set; }

	public int MedeaMarks { get; set; }

	[CompilerGenerated]
	private int kIfg7UTsNxG;

	public int HeavenFire { get; set; }

	public ushort OrpheusStates { get; set; }

	public bool OrpheusTalentAssumed { get; set; }

	public byte OrpheusModeStates { get; set; }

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

	public byte? KnownPpAt(int slot)
	{
		if ((uint)slot >= (uint)Pps.Length || (_knownPpMask & (1 << slot)) == 0)
		{
			return null;
		}
		return Pps[slot];
	}

	private byte? KnownOrEstimatedPp(int slot) => KnownPpAt(slot) ?? _estimatedPp?[slot];

	internal byte? DisplayPpAt(int slot)
	{
		if ((uint)slot >= (uint)Pps.Length) return null;
		byte? remaining = KnownOrEstimatedPp(slot);
		if (slot == _pendingSkillSlot && remaining is > 0)
			return (byte)(remaining.Value - 1);
		return remaining;
	}

	internal void PreviewSkillUse(int slot) => _pendingSkillSlot = slot;
	internal void ClearPpPreview() => _pendingSkillSlot = -1;

	internal void SetKnownPp(int slot, byte remaining)
	{
		Pps[slot] = remaining;
		_knownPpMask |= (byte)(1 << slot);
		if (_estimatedPp != null) _estimatedPp[slot] = null;
		if (_pendingSkillSlot == slot) ClearPpPreview();
	}

	internal void IncreasePpEstimate(int slot, int amount, int maximum)
	{
		if (KnownOrEstimatedPp(slot) is not byte remaining || remaining >= maximum) return;
		_knownPpMask &= (byte)~(1 << slot);
		(_estimatedPp ??= new byte?[Pps.Length])[slot] = (byte)Math.Min(maximum, remaining + amount);
	}

	internal bool DecreasePpEstimate(int slot, int amount)
	{
		if (amount <= 0 || (uint)slot >= (uint)Pps.Length) return false;
		byte? remaining = DisplayPpAt(slot);
		if (!remaining.HasValue) return false;
		_knownPpMask &= (byte)~(1 << slot);
		(_estimatedPp ??= new byte?[Pps.Length])[slot] = (byte)Math.Max(0, remaining.Value - amount);
		if (_pendingSkillSlot == slot) ClearPpPreview();
		return true;
	}

	internal void RetainPpEstimate(int slot, bool includePreview)
	{
		byte? remaining = includePreview ? DisplayPpAt(slot) : KnownOrEstimatedPp(slot);
		_knownPpMask &= (byte)~(1 << slot);
		if (remaining.HasValue)
			(_estimatedPp ??= new byte?[Pps.Length])[slot] = remaining;
		if (includePreview && _pendingSkillSlot == slot) ClearPpPreview();
	}

	[SpecialName]
	[CompilerGenerated]
	internal SummaryGuardReceipt[] gNZgi2753Ta()
	{
		return YhAgFalWoDZ;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void qADgi9r8rml(SummaryGuardReceipt[] P_0)
	{
		YhAgFalWoDZ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal uint yPegipCkSp2()
	{
		return fJugF3djDfk;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void KIVgisfoR8g(uint P_0)
	{
		fJugF3djDfk = P_0;
	}

	internal void r8GgiCgmaD6()
	{
		if (GuardEffects.Count == 0 && (Guard.Active || Guard.CountdownUnknown))
		{
			GuardEffects[Guard.SkillId] = Guard.BSlgiDKS3Jh();
		}
	}

	internal GuardState DhhgihspGPI(uint P_0)
	{
		r8GgiCgmaD6();
		if (!GuardEffects.TryGetValue(P_0, out var value))
		{
			Dictionary<uint, GuardState> guardEffects = GuardEffects;
			value = (guardEffects[P_0] = new GuardState
			{
				SkillId = P_0
			});
		}
		return value;
	}

	internal void MIPgiXwUrC4(uint P_0)
	{
		r8GgiCgmaD6();
		GuardEffects.Remove(P_0);
		if (Guard.SkillId == P_0)
		{
			Guard.Clear();
		}
		urqgiRjMxhD();
	}

	internal void urqgiRjMxhD()
	{
		uint[] array = GuardEffects.Where(delegate(KeyValuePair<uint, GuardState> p)
		{
			KeyValuePair<uint, GuardState> keyValuePair = p;
			int result;
			if (!keyValuePair.Value.Active)
			{
				keyValuePair = p;
				result = ((!keyValuePair.Value.CountdownUnknown) ? 1 : 0);
			}
			else
			{
				result = 0;
			}
			return (byte)result != 0;
		}).Select(delegate(KeyValuePair<uint, GuardState> p)
		{
			KeyValuePair<uint, GuardState> keyValuePair = p;
			return keyValuePair.Key;
		}).ToArray();
		uint[] array2 = array;
		foreach (uint key in array2)
		{
			GuardEffects.Remove(key);
		}
		GuardState guardState = (from g in GuardEffects.Values
			orderby g.Scope == "AllAbnormal" && g.Active descending, g.Active descending, g.Permanent descending, (!g.CountdownUnknown) ? g.Turns : g.MinimumTurns descending, g.MaximumTurns descending, g.SkillId
			select g).FirstOrDefault();
		if (guardState != null)
		{
			Guard.W7egiJjuMtH(guardState);
		}
		else
		{
			Guard.Clear();
		}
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
			TalentId = TalentId,
			TalentLevel = TalentLevel,
			Hp = Hp,
			MaxHp = MaxHp,
			IsOpeningEntry = IsOpeningEntry,
			_knownPpMask = _knownPpMask,
			_estimatedPp = _estimatedPp?.ToArray(),
			_pendingSkillSlot = _pendingSkillSlot,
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
		spiritState.RuinQi = RuinQi;
		spiritState.HbvgFHPgCui(M4YgFgohWMw());
		spiritState.R37gFuBfUO3(owbgFEvvb43());
		spiritState.FireFeathers = FireFeathers;
		spiritState.MedeaMarks = MedeaMarks;
		spiritState.Rq8gFbwagFs(snwgizw4o2L());
		spiritState.HeavenFire = HeavenFire;
		spiritState.OrpheusStates = OrpheusStates;
		spiritState.OrpheusTalentAssumed = OrpheusTalentAssumed;
		spiritState.OrpheusModeStates = OrpheusModeStates;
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
		spiritState.qADgi9r8rml(gNZgi2753Ta());
		spiritState.KIVgisfoR8g(yPegipCkSp2());
		spiritState.Shield = Shield;
		spiritState.HealingRate = HealingRate;
		spiritState.StageLockStartRound = StageLockStartRound;
		spiritState.StageLockSourceUin = StageLockSourceUin;
		spiritState.StageLockSourceIndex = StageLockSourceIndex;
		spiritState.StageLockUntilTargetLeaves = StageLockUntilTargetLeaves;
		SpiritState spiritState2 = spiritState;
		Array.Copy(Pps, spiritState2.Pps, Math.Min(Pps.Length, spiritState2.Pps.Length));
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
		spiritState2.Guard.W7egiJjuMtH(Guard);
		foreach (var (key, guardState2) in GuardEffects)
		{
			spiritState2.GuardEffects[key] = guardState2.BSlgiDKS3Jh();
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
		this.Pps = new byte[4];
		_pendingSkillSlot = -1;
		this.Guard = new GuardState();
		this.GuardEffects = new Dictionary<uint, GuardState>();
		YhAgFalWoDZ = Array.Empty<SummaryGuardReceipt>();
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

	static SpiritState()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

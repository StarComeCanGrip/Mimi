using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using MxClient.Core.Combat.State;

namespace MxClient.Core.Combat;

public sealed class BattleState
{

	public uint MyUin { get; set; }

	public uint RivalUin { get; set; }

	public byte CombatType { get; set; }

	public int CanCombat { get; set; }

	public CombatBar Bar { get; set; }

	public ReplaceSpirit? LastSpiritChange { get; set; }

	public uint Round { get; set; }

	internal bool? ForcedMineFirst
	{
		get
		{
			bool mine = MySpirits.Exists(pet => pet.Died && pet.ControlledFaintRound == Round);
			bool rival = RivalSpirits.Exists(pet => pet.Died && pet.ControlledFaintRound == Round);
			return mine == rival ? null : rival;
		}
	}

	public byte Finished { get; set; }

	public int ResultType { get; set; }

	public CombatResultInfo? Result { get; set; }

	public string MyName { get; set; }

	public string RivalName { get; set; }

	public int MyGuardian { get; set; }

	public int RivalGuardian { get; set; }

	public GuardianPetStats? MyGuardianStats { get; set; }

	public GuardianPetStats? RivalGuardianStats { get; set; }

	public DateTime StartedAt { get; set; }

	public bool MyLingYa { get; set; }

	public bool RivalLingYa { get; set; }

	public bool MyLingYaGiven { get; set; }

	public bool RivalLingYaGiven { get; set; }

	public uint FirstActorUin { get; set; }

	public int WeatherId { get; set; }

	public bool MyHolyBlessingLock { get; set; }

	public bool RivalHolyBlessingLock { get; set; }

	public bool HolyBlessingLock
	{
		get
		{
			if (MyHolyBlessingLock)
			{
				return RivalHolyBlessingLock;
			}
			return false;
		}
		set
		{
			bool myHolyBlessingLock = (RivalHolyBlessingLock = value);
			MyHolyBlessingLock = myHolyBlessingLock;
		}
	}

	public int CharmTurns { get; set; }

	public bool CharmTargetMine { get; set; }

	public int CharmTargetIndex { get; set; }

	public uint WeatherEndRound { get; set; }

	internal FieldWeather Weather => FieldWeather.At(WeatherId, WeatherEndRound, Round);

	public int WeatherLeft => Weather.Remaining;

	public uint FirstActorSkillId { get; set; }

	public uint SecondActorUin { get; set; }

	public uint SecondActorSkillId { get; set; }

	public uint LastRivalSkillId { get; set; }

	internal RivalHistory RivalHistory { get; set; }
    internal ClawEffects Claws { get; set; }
    private SimEvent? history;
    internal RivalPanelEvidence? RivalEvidence {get;set;}
    internal SimEvent? SimHistory
    {
        get => history;
        set { history=value; Claws=value?.Claws ?? default; }
    }
	internal ObservedMineSkill? LastMineSkill { get; set; }

	internal void ObserveMineSkill(uint round, int index, uint id, bool missed)
	{
		if (MyActive is not { } pet || pet.Index != index || id is 0 or > ushort.MaxValue ||
			!pet.SkillIds.Contains((ushort)id) || LastMineSkill?.Round >= round) return;
		LastMineSkill = new(round, index, pet.Id, (ushort)id, missed);
	}

	public RivalTurnAction RivalTurnAction { get; set; }

	public DancePartners MyDancePartners { get; set; }

	public DancePartners RivalDancePartners { get; set; }

	public int MyPartnerIndex => MyDancePartners.Latest;

	public int RivalPartnerIndex => RivalDancePartners.Latest;

	public bool MyPartnerOwnSide => MyDancePartners.LatestIsAlly;

	public bool RivalPartnerOwnSide => RivalDancePartners.LatestIsAlly;

	public Dictionary<int, int> MyDanceHits { get; set; }

	public Dictionary<int, int> RivalDanceHits { get; set; }

	public uint HighlightUin { get; set; }

	public int HighlightIndex { get; set; }

	public int MyCrits { get; set; }

	public int RivalCrits { get; set; }

	public List<SpiritState> MySpirits { get; }

	public List<SpiritState> RivalSpirits { get; }

	public int MyActiveIndex { get; set; }

	public int RivalActiveIndex { get; set; }

	public SpiritState? MyActive => Find(MySpirits, MyActiveIndex);

	public SpiritState? RivalActive => Find(RivalSpirits, RivalActiveIndex);

	public IEnumerable<SpiritState> AliveMine => MySpirits.Where((SpiritState s) => !s.Died);

	public bool HasAlive => MySpirits.Any((SpiritState s) => !s.Died);

	public bool HolyLocked(uint uid)
	{
		if (uid != 0)
		{
			if (uid != MyUin)
			{
				if (uid == RivalUin)
				{
					return RivalHolyBlessingLock;
				}
				return false;
			}
			return MyHolyBlessingLock;
		}
		return false;
	}

	public DancePartners PartnersOf(bool mine)
	{
		if (!mine)
		{
			return RivalDancePartners;
		}
		return MyDancePartners;
	}

	public static SpiritState? Find(List<SpiritState> list, int oneBased)
	{
		foreach (SpiritState item in list)
		{
			if (item.Index == oneBased)
			{
				return item;
			}
		}
		return null;
	}

	public List<SpiritState>? SideOf(uint uin)
	{
		if (uin == MyUin)
		{
			return MySpirits;
		}
		if (uin == RivalUin)
		{
			return RivalSpirits;
		}
		return null;
	}

	public bool IsMine(uint uin)
	{
		return uin == MyUin;
	}

	public SpiritState? ActiveOf(bool mine)
	{
		if (!mine)
		{
			return RivalActive;
		}
		return MyActive;
	}

	public int ActiveIndexOf(bool mine)
	{
		if (!mine)
		{
			return RivalActiveIndex;
		}
		return MyActiveIndex;
	}

	public List<SpiritState> SpiritsOf(bool mine)
	{
		if (!mine)
		{
			return RivalSpirits;
		}
		return MySpirits;
	}

	public BattleState Copy()
	{
		BattleState battleState = new BattleState
		{
			MyUin = MyUin,
			RivalUin = RivalUin,
			CombatType = CombatType,
			CanCombat = CanCombat,
			Bar = Bar,
			LastSpiritChange = LastSpiritChange,
			Round = Round,
			Finished = Finished,
			ResultType = ResultType,
			Result = Result,
			MyName = MyName,
			RivalName = RivalName,
			MyGuardian = MyGuardian,
			RivalGuardian = RivalGuardian,
			MyGuardianStats = MyGuardianStats,
			RivalGuardianStats = RivalGuardianStats,
			StartedAt = StartedAt,
			MyLingYa = MyLingYa,
			RivalLingYa = RivalLingYa,
			MyLingYaGiven = MyLingYaGiven,
			RivalLingYaGiven = RivalLingYaGiven,
			FirstActorUin = FirstActorUin,
			WeatherId = WeatherId,
			MyHolyBlessingLock = MyHolyBlessingLock,
			RivalHolyBlessingLock = RivalHolyBlessingLock,
			CharmTurns = CharmTurns,
			CharmTargetMine = CharmTargetMine,
			CharmTargetIndex = CharmTargetIndex,
			WeatherEndRound = WeatherEndRound,
			FirstActorSkillId = FirstActorSkillId,
			SecondActorUin = SecondActorUin,
			SecondActorSkillId = SecondActorSkillId,
			LastRivalSkillId = LastRivalSkillId,
			RivalHistory = RivalHistory,
            SimHistory = SimHistory,
            RivalEvidence = RivalEvidence,
            Claws = Claws,
			LastMineSkill = LastMineSkill,
			RivalTurnAction = RivalTurnAction,
			MyDancePartners = MyDancePartners,
			RivalDancePartners = RivalDancePartners,
			MyDanceHits = new Dictionary<int, int>(MyDanceHits),
			RivalDanceHits = new Dictionary<int, int>(RivalDanceHits),
			HighlightUin = HighlightUin,
			HighlightIndex = HighlightIndex,
			MyCrits = MyCrits,
			RivalCrits = RivalCrits,
			MyActiveIndex = MyActiveIndex,
			RivalActiveIndex = RivalActiveIndex
		};
		foreach (SpiritState mySpirit in MySpirits)
		{
			battleState.MySpirits.Add(mySpirit.Copy());
		}
		foreach (SpiritState rivalSpirit in RivalSpirits)
		{
			battleState.RivalSpirits.Add(rivalSpirit.Copy());
		}
		return battleState;
	}

	public BattleState()
	{
		this.MyName = "";
		this.RivalName = "";
		this.MyDanceHits = new Dictionary<int, int>();
		this.RivalDanceHits = new Dictionary<int, int>();
		this.MySpirits = new List<SpiritState>();
		this.RivalSpirits = new List<SpiritState>();
	}
}

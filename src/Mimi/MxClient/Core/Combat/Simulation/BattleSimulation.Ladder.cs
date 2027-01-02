using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // Value state is copied with the simulation slot, including when a worker
    // reuses a search frame. Visit is cleared on switch, persistent marks are not.
    private struct LadderState
    {
        internal PhotoAlbum Photos;
        internal int Bud,Flowers,Chorus,Coins,Collections,Souls,Immune,Lies,Used,Harmony,Shorter;
        internal int Puppet,Visited,Thorns,FireCost,Ash,Splash,Aura,Distinct,Clears,IceCover;
        internal bool Distributed,Seen,Revived,Rewound,Curse,Flame,Spirit,FlowerLock;
        internal bool FlowerLockPending;
        internal int Royal,MirrorPool,Rebirth,Link;
        internal bool Linked,Scorch;
        internal bool DawnAwakened;
        internal uint BlessThrough,CoverThrough,CoverSourceThrough;
        internal int Awakening,Scorpion,Orchid;
        internal bool Locked,Torn;
        internal int Rage,Momentum,DragonPower,StarGrid,TurnMark,Chain,Qi,Embedded,QiHits,LastQiPp;
        internal bool Dance,Pierced,QiReturn,SeaReturn;
        internal byte StoredStatus;
        internal bool StoredDeepSleep;
        internal int Fighting,White,Glow,Refractions,Energy,Bless,Thunder;
        internal int Moon;
        // Two bits per skill slot. Unlike Visit.Blocked, these survive either side switching.
        internal int BladeSeals;
        internal bool Ghost,Shadow,Awake,GodKill,Opened,AngelSeen;
        internal VisitState Visit;
    }
    private readonly record struct MachineChain(int Move,uint Round,uint Species,int? Bench)
    {
        internal uint DeferredUntil { get; init; }
        internal uint Due => DeferredUntil == 0 ? Round : DeferredUntil;
        // 2027-01-01 14:28 R5-6 单例推断，待复核：融毁光首段未中未写入目标编号，
        // 尾段按编号不同强化。沿用原编号时非暴击仅 264–330，实战 392。
        internal static MachineChain Start(int move,uint round,uint target,bool missed,int? bench=null) =>
            new(move,round,missed && move==2640?0u:target,move==2639 && !missed?bench:null);
    }

    private struct VisitState
    {
        internal bool FragranceHealed;
        internal bool PhotoEntry,PhotoGuard,PhotoCost,PhotoCut,PhotoHealing;
        internal bool DreamGuard,HunterEntryPending;
        internal int DreamCost;
        internal uint DreamCostAfter;
        internal int MilkSource,MilkGuard,MilkFixedHits,MilkLock;
        internal int MoonBoost,MoonSolid,MoonCut,MoonFixedGuard,MoonHealCut,MoonHeavyCut,MoonBonus;
        internal bool MoonFast,MoonPierce,MoonBlocked,MoonConverted,MoonCast;
        internal int RuinPowerTurns,RuinNeutralTurns,RuinPp;
        internal bool RuinEffective,RuinHealPending;
        internal bool LionPhysical,LionSlow,LionHealCut;
        internal uint LionSealThrough;
        internal int VerdictPower;
        internal WheelVisit Wheel;
        internal int DawnMistTurns;
        internal bool DawnWeatherFailed,DawnCurseSucceeded;
        internal int RockPower;
        internal bool RockAim,RockStrike,RockStrikeNow;
        internal bool MilkBonus,MilkChange,MilkBlocked,MilkLocked,Raised;
        internal int TorrentLeft,TorrentDamage,TorrentSource;
        internal int SandLeft;
        internal int Forest;
        internal bool Hide,OrchidGuard;
        internal int Hunt,Dragon,DragonBonus,DragonTargets,Overflow,NoDrop,Cut,Mode,Count,Hits,Boost,Mask;
        internal int SpringFixed,GrassLimit,QiBase;
        internal uint GrassLimitThrough;
        internal uint GrassLockThrough;
        internal uint PriorSpecies;
        internal int Blocked,Uses,Wall,Counter,Reduction,Limit,Rest,IceTier,Wave,Streak,Quarter;
        internal MachineChains Machines;
        internal uint MachineIronThrough,MachineIronReaction;
        internal bool MachineGuard;
        internal bool NoChargeObserved;
        internal int BlindChanges,Suppress,SuppressLeft,SuppressBy,Penetrate,Cap,Ceiling,NoCrit;
        internal bool HuntTrap,Screen,ScreenNow,SecondStrike,ShieldSpent,YoulingSaved;
        internal int CompelLeft,Compelled,DragonCost,RockSource,WingCap,WingBoost,Saved;
        internal uint RockThrough;
        internal uint DoomRound;
        internal int MistCut,ShareHeal,ScreenPower,ScreenRelation;
        internal bool Doubled,DoubleNext,Echo,Scale,ResetPair,QiLow,Rescued;
        internal int Petal,CatBoost,QiCut,QiHeal,ChainBlock,ShadowCut,DragonSoul,DragonBuff,HalfRecovery;
        internal int PandoraFullBeforeTorrent;
        internal int DragonIncoming;
        internal bool DragonPowerStarted,DragonHalfPower,DragonReflectSpent;
        internal uint DragonArmorRound,DragonDrainRound,FrostRecordRound;
        internal bool CatchStatus,WinningCast,BonusDrain;
        internal int ScreenCasts,Lucky,Turtle,ExpelGuard,ShellType,ShellCut,SeaPp,HuntHeal;
        internal bool BlizzardHit;
        internal uint DeerCutThrough;
        internal bool Extend,Kicked,DeathSlow,WallUsed,Rock,Odd,Tide,Fast,LateImmune,Refund,Half,Reflect,Milk;
        internal int Light,Jade,Harden,Controls,HalfDrop,Armor,Edge,Bonus,Pending,Raw,Protect,LastPp,GuardCut;
        internal bool Safe,Burst,IgnoreAll,PowerHurt,FixedHurt,StageChange,Mirror,Shelter,Charged,Extra,Storm;
        internal int FireCut,OldField,Evade,EvadeLeft,Blind,BlindLeft,FollowHeal,FireTurns,FirePower,Hunter;
        internal int Age,Opponent,Hp,Field,Time;
        internal bool FirstGuard,FirstPower,Full,FullBeforeHunt,Resisted,NextEffective,Pierce,Ignore,Weaken,HarvestCost;
        internal bool ClearOnExit,Capped,Changed,Empower,PowerCast,ChangeCast,Record,Follow,WingHealUsed;
    }
    private bool ladder;
    // Serialized feature IDs. Append new mechanisms without renumbering old columns.
    internal enum MarkKind
    {
        None=0,Aura=1,Ash=2,Dragon=3,Inheritance=4,Rage=5,Album=6,Mirror=7,Harvest=8,
        Resonance=9,Light=10,Momentum=11,Energy=12,Collection=13,Soul=14,Wheel=15,Dawn=16,
        Song=17,Frost=18,Jade=19,Judgment=20,Fallen=21,Veil=22,Lion=23,Moon=24,Eclipse=25
    }
    internal readonly record struct MarkReading(MarkKind Kind,float First,float Second);

    internal (float Marked,float Coins,float Ghost) PersistentTarget(SpiritState target)
    {
        ref var fx=ref Fx(target);
        return (fx.Wu.Marked?1f:0f,fx.Ladder.Coins/4f,fx.Ladder.Ghost?1f:0f);
    }

    internal (float Shadow,float IceFrost,float Survived) TeamResources(SpiritState target)
    {
        ref var fx=ref Fx(target);
        return (fx.Ladder.Shadow?1f:0f,target.FrostDragonIceFrost?1f:0f,fx.Wu.Survived?1f:0f);
    }

    internal (float Eligible,float Nourishment,float Harvested) FlowerTarget(SpiritState target)
    {
        int bud=Fx(target).Ladder.Bud;
        return bud<0?(0,0,1):bud>0?(1,(bud-1)/3f,0):default;
    }

    internal int LastActiveSlot(SpiritState p)
    {
        int id=YakBlood(p)?Fx(p).Yak.LastMove:Fx(p).LastSkill;
        return id>0?Array.IndexOf(p.SkillIds,(ushort)id):-1;
    }

    // Keep the two legacy inputs unchanged for existing networks.
    internal (float,float) LadderMarks(SpiritState p,SpiritState t)
    {
        var reading=LadderReading(p,t);
        return (reading.First,reading.Second);
    }

    internal MarkReading ReadMarks(SpiritState p,SpiritState t)
    {
        if(Talent(p,76))return new(MarkKind.Lion,Fx(p).Ladder.Fighting/100f,Fx(p).Ladder.White/5f);
        if(MoonTalent(p))return new(MarkKind.Moon,Fx(p).Ladder.Moon/5f,Fx(p).Ladder.Revived?1f:0f);
        if(p.Id==2665 && Carries(p,2379))return new(MarkKind.Eclipse,Fx(p).Marks/10f,Has(p,2379)?1f:0f);
        if(SalemBlood(p))return new(MarkKind.Song,Math.Clamp(p.Chorus,0,3)/3f,Math.Clamp(p.Melody,0,6)/6f);
        if(Talent(p,137))return new(MarkKind.Frost,p.FrostPact/15f,Fx(p).Ladder.Visit.IceTier/12f);
        if(p.Id==JadeQueen && (Carries(p,JadeGuard) || Carries(p,JadeChain)))
        {
            var (damage,chain)=JadeFeatures(p);
            return new(MarkKind.Jade,damage,chain);
        }
        if(p.Id==3316 && Carries(p,3694))
        {
            var (layers,mark)=WuFeatures(p,t);
            return new(MarkKind.Judgment,layers,mark);
        }
        if(Fx(p).Lucifer.Star || Fx(p).Lucifer.Sly)
        {
            var f=LuciferOf(p);
            return new(MarkKind.Fallen,f.Marks/3f,f.Fallen?1:0);
        }
        if(Talent(p,120))return new(MarkKind.Veil,VeilRules.Marks(p)/3f,Fx(p).Duel.Exits/(float)VeilRules.MaxExits);
        return LadderReading(p,t);
    }

    internal MarkReading ReadReserveMarks(SpiritState pet,SpiritState opponent)
    {
        var reading=ReadMarks(pet,opponent);
        // These second channels describe the current matchup, not the reserve itself.
        return reading.Kind is MarkKind.Harvest or MarkKind.Inheritance or MarkKind.Resonance or
            MarkKind.Light or MarkKind.Collection or MarkKind.Judgment ? reading with { Second=0 } : reading;
    }

    private MarkReading LadderReading(SpiritState p,SpiritState t)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        if(Talent(p,36))return new(MarkKind.Aura,a.Aura/650f,a.Spirit?1:0);
        if(Talent(p,33))return new(MarkKind.Ash,a.Ash/10f,a.Visit.RuinNeutralTurns/4f);
        if(Talent(p,44))return new(MarkKind.Dragon,a.Visit.DragonSoul/5f,a.DragonPower/40f);
        if(p.Id==NightKing)return new(MarkKind.Inheritance,BloodInheritance(p)/5f,
            ((NightNewTarget(p,t,2712)?1:0)+(NightNewTarget(p,t,2713)?2:0))/3f);
        if(YakBlood(p))return new(MarkKind.Rage,Fx(p).Yak.Rage/(float)Math.Max(1,(int)p.MaxHp),Fx(p).Yak.Shadows/4f);
        if(Talent(p,131))return new(MarkKind.Album,a.Photos.Count/4f,a.Photos.Ghosts/6f);
        if(Talent(p,27))return new(MarkKind.Mirror,a.MirrorPool/(float)Math.Max(1,(int)p.MaxHp),a.Rebirth/3f);
        if(FlowerUser(p))return new(MarkKind.Harvest,a.Flowers/6f,b.Bud<0?-1:Math.Max(0,b.Bud-1)/3f);
        if(Talent(p,98) || Carries(p,3497))return new(MarkKind.Resonance,a.Chorus/4f,b.Visit.Hunt/8f);
        if(Talent(p,92))return new(MarkKind.Light,a.Visit.Jade/3f,b.Visit.Light/3f);
        if(Sea(p))return new(MarkKind.Momentum,a.Rage/300f,a.Momentum/5f);
        if(Carries(p,3910))return new(MarkKind.Energy,a.Energy/4f,a.Shadow?1:0);
        if(Talent(p,121))return new(MarkKind.Collection,a.Collections/6f,b.Coins/4f);
        if(Carries(p,3642))return new(MarkKind.Soul,a.Souls/3f,a.Visit.Mode/2f);
        if(Carries(p,3699))return new(MarkKind.Wheel,Math.Min(1f,a.Visit.Wheel.Recorded/(float)Math.Max(1,(int)p.MaxHp)),a.Visit.Wheel.EntryActive?1:0);
        if(Carries(p,2104))return new(MarkKind.Dawn,a.DawnAwakened?1:0,a.Visit.DawnMistTurns/5f);
        return default;
    }
    private void ApplyHunterEntry(SpiritState p)
    {
        Clear(p,true,true);
        p.Stages[Stat(p,0)>=Stat(p,2)?0:2]=p.Stages[4]=1;
        Fx(p).Ladder.Visit.HunterEntryPending=false;
    }

    private void EnterLadder(SpiritState p,SpiritState t,bool opener,bool observed=false,uint? entryRound=null,bool replacement=false)
    {
        ref var a=ref Fx(p).Ladder;
        WheelEnter(p,opener,observed);
        if(Talent(p,131))
        {
            a.Photos.Paper=10;
            if(a.Photos.Full && !observed)p.ImmuneDebuff=true;
        }
        if(Carries(p,3968))a.Visit.PhotoEntry=!opener;
        if(!observed && a.DawnAwakened)DawnGuard(p);
        if(FlowerUser(p) && !a.Seen)
            foreach(var q in Team(p.SimulationSlot>=State.MySpirits.Count))
                if(Fx(q).Ladder.Bud==0)Fx(q).Ladder.Bud=1;
        if(Carries(p,3642))a.Souls=!a.Seen?3:Math.Max(1,a.Souls);
        if(Talent(p,33))
        {
            if(opener)a.Ash=6;
            if(!observed)Shield(p,Math.Min(200,(p.MaxHp-p.Hp)*a.Ash/10));
        }
        if(Talent(p,57))
        {
            a.Visit.Hunter=3;
            int stages=Positive(p)+Negative(p);
            // 12:53 R16 补位回执仍保留原强化，下一次行动结算前才出现猎手的重置与强化。
            if(replacement)a.Visit.HunterEntryPending=true;
            else if(!observed)ApplyHunterEntry(p);
            if(!opener)
            {
                int count=Team(p.SimulationSlot<State.MySpirits.Count).Count(q=>!q.Died && Talent(q,57));
                ref var hunt=ref Fx(t).Ladder.Visit.Hunt;
                hunt=Math.Min(8,hunt+Math.Min(count,1+stages));
            }
        }
        if(!observed)
        {
            MilkEntry(p);
            if(Carries(p,3910) && a.Energy>0)p.ImmuneDebuff=true;
            if(a.Thunder>0){GrantImmunity(p,3383,a.Thunder);a.Thunder=0;}
            if(a.Awakening>0){GrantImmunity(p,1604,a.Awakening);p.ImmuneDebuff=true;a.Awakening=0;}
            if(a.Scorpion>0){GrantImmunity(p,1434,a.Scorpion);p.ImmuneDebuff=true;a.Scorpion=0;}
            if(a.Refractions>0)PrismStages(p,a.Refractions);
            foreach(var q in Team(p.SimulationSlot<State.MySpirits.Count))if(Talent(q,127) && !q.Died && Math.Abs(q.Index-p.Index)==1 && Negative(p)>0)
            {CleanNegative(p);Mana(q);}
        }
        a.Visit.Odd=opener || (entryRound??State.Round+1)%2==1;
        if(Talent(p,31))
        {
            int change=MachineChanges(p);
            if(change==0 && (!observed || p==Mine || p==Rival))
            {
                p.FieldStatusKnown=true;
                p.ImmuneStatus=32768;
            }
            if(change>0 && !observed)Up(p,a.Visit.Odd?4:5,change);
        }
        if(Talent(p,137))
        {
            bool settled=observed || opener && p.FrostDragonFirstEntryGranted;
            if(!settled && opener)Ice(p,6);
            a.Visit.IceTier=settled?p.FrostDragonEntryTier:Math.Min(12,p.FrostPact);
            if(!settled)
            {
                p.FrostPact-=a.Visit.IceTier;
                if(p.FrostDragonIceFrost)Ice(p,a.Visit.IceTier/2);
                p.FrostDragonIceFrost=false;
                p.FrostDragonEntryTier=a.Visit.IceTier;
                p.FrostDragonRecordedPower=0;
                if(a.Visit.IceTier>0)Shield(p,15*a.Visit.IceTier);
            }
            p.FrostDragonFirstEntryGranted=true;
            if(a.Visit.IceTier>=6 && (!observed || p==Mine || p==Rival))p.ImmuneExpel=true;
        }
        if(QiUser(p) && !a.Seen)a.Qi=6;
        if(a.QiReturn && !observed)Shield(p,(p.MaxHp-p.Hp)*3/10);
        a.QiReturn=false;
        if(a.SeaReturn){a.Visit.IgnoreAll=true;a.SeaReturn=false;}
        a.Seen=true;
        if(!opener && Rewinds(p)>0)a.Visit.Record=true;
        if(a.Thorns>0 && !observed)
        {
            Seed(p);
            foreach(var q in Team(p.SimulationSlot<State.MySpirits.Count))Fx(q).Ladder.Thorns=0;
        }
    }

    private void LeaveLadder(SpiritState p,SpiritState t,bool observed=false,uint? exitRound=null)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder.Visit;
        if(observed && p.Died && Carries(p,3228) && exitRound is uint left && b.LionSealThrough>left)
            b.LionSealThrough=left+1;
        ExtendShatteredRockOnExit(p,t,exitRound??(p.Died?State.Round:State.Round+1));
        ExtendTeamCover(p,exitRound??(p.Died?State.Round:State.Round+1));
        if(!observed)
            foreach(var q in State.MySpirits.Concat(State.RivalSpirits))
            {
                ref var until=ref Fx(q).Ladder.Visit.GrassLockThrough;
                if(until==0)continue;
                if(q.StageLockTurns>0 && q.StageLockTurns<=3 && until>=State.Round+q.StageLockTurns)
                    q.StageLockTurns=0;
                until=0;
            }
        if(Carries(p,3497))b.Hunt=Math.Min(8,b.Hunt+a.Chorus);
        if(a.Visit.ClearOnExit && !observed)Clear(p,true);
        if(a.FlowerLock || Fx(t).Ladder.FlowerLock || a.FlowerLockPending || Fx(t).Ladder.FlowerLockPending)
            foreach(var effectPet in State.MySpirits.Concat(State.RivalSpirits))
            {
                ref var flower=ref Fx(effectPet).Ladder;
                if(flower.FlowerLock && !flower.Locked && !observed && effectPet.StageLockTurns==255)
                    effectPet.StageLockTurns=0;
                flower.FlowerLock=flower.FlowerLockPending=false;
            }
        if(!observed && Has(p,1604))a.Awakening=p.Guards.First(g=>g.SkillId==1604).Turns;
        if(!observed && Has(p,1434))a.Scorpion=p.Guards.First(g=>g.SkillId==1434).Turns;
        if(!observed && a.BlessThrough>State.Round && Carries(p,1750))
            ExtendBlessing(p,State.Round+1);
        if(a.IceCover>0 && Carries(p,1604) && !observed)
            foreach(var ally in Team(p.SimulationSlot<State.MySpirits.Count))Fx(ally).Ladder.IceCover=-1;
        if(Talent(p,78) && Fx(t).Ladder.Embedded>=2)a.QiReturn=true;
        b.ChainBlock=b.DragonCost=0;
        // R44 萌少换下后姝绒的额耗消失。只清本对位附加的费用，不清其他来源。
        if(b.PhotoCost || b.DreamCost>0)
        {
            b.PhotoCost=false;
            b.DreamCost=0;
            if(!observed)t.ExtraPp=Fx(t).Extra>0 || Fx(t).ExtraFloor>0 || Fx(t).Electron>0 || Fx(t).JanNormal.ExtraCost;
        }
        b.Evade=b.EvadeLeft=0;
        if(a.Momentum>0)a.SeaReturn=true;
        a.Momentum=Math.Max(0,a.Momentum-2);
        a.Fighting/=2;b.Light=0;
        if(!observed && Has(p,3383))a.Thunder=p.Guards.First(g=>g.SkillId==3383).Turns;
        ReleaseMilkLock(p);
        if(!observed && p.Id==MoonSpecies)a.Moon=Field==MoonHail?2:0;
        b.RuinNeutralTurns=0;
        a.FireCost=Fx(t).Ladder.FireCost=0;
        if(b.MilkLock==p.Index)b.MilkLock=-p.Index;
        if(b.TorrentSource==p.Index)b.ShadowCut=b.TorrentSource=0;
        if(!observed && (a.Visit.IceTier>=6 || Has(p,3694) || Has(p,1743)))ReleasePersonalExpulsionGuard(p);
        a.Distinct=0;a.Visit=default;a.FlowerLock=false;a.Ash=a.Splash=a.Royal=0;
        b.DoomRound=0; // 被标记者换下，死亡绝境不能转移给替补。
        // 20:39 R27 萌少换下，R28 武圣涤尘回复321。日月齐光的降疗不转给接替者。
        b.DeerCutThrough=0;
        b.Weaken=false;b.FollowHeal=0;
    }

    private bool LadderImmuneWithoutCost(SpiritState p,byte status) =>
        MoonImmune(p,status) ||
        Fx(p).Ladder.Visit.Scale || Fx(p).Ladder.Visit.DragonSoul>0 || LadderImmune(p,status);
    private bool LadderImmune(SpiritState p,byte status)
    {
        if(JanStoneImmune(p,status) || Carries(p,1406) || MoonImmune(p,status))return true;
        ref var a=ref Fx(p).Ladder;
        if(a.Visit.Scale)
        {
            var foe=p==Mine?Rival:Mine;
            foreach(var id in foe.SkillIds)if(Field!=10 || !Attack(id))Slot(foe,id,-1);
            OtherPp(p,0,1);return true;
        }
        if(a.Visit.DragonSoul>0)
        {
            a.Visit.DragonSoul--;
            Heal(p,a.Visit.DragonSoul);
            return true;
        }
        if(Carries(p,3001))return true;
        if(Carries(p,3489) && status is 1 or 8)return true;
        if(p.Id==3432 && status==13)return true;
        if(Carries(p,3642) && status is 7 or 11 or 13)return true;
        if(p.Id==3172 && status is 8 or 13)return true;
        if(a.Visit.LateImmune || Talent(p,31) && MachineChanges(p)==0 || Talent(p,34) && (Mind(p)==0 || status==10) ||
            p.Id==2483 && status is 1 or 2 or 4 or 8 or 11 or 13 ||
            p.Id is 2030 or 2629 && status is 3 or 5 or 6 or 9 or 10 || p.Id==2030 && status is 7 or 13)return true;
        if(p.Id==3159 && status is 10 or 13 || Carries(p,1748) && status is 8 or 10 ||
            a.Visit.IgnoreAll || Talent(p,76) && a.Visit.Count<2 ||
            (a.Visit.Controls>0 || Has(p,3387)) && BuffNames.IsControl(status) || a.Visit.Harden>0 && !BuffNames.IsControl(status) ||
            Carries(p,3910) && Team(p.SimulationSlot<State.MySpirits.Count).Exists(q=>!q.Died && Math.Abs(p.Index-q.Index)==1))return true;
        if((a.Immune & (1<<status))!=0 || a.Spirit || a.Ash>0 || Talent(p,104) && Field==17 ||
            Rewinds(p)>0 && BuffNames.IsControl(status))return true;
        if(p.Id switch
        {
            3266=>status is 1 or 2 or 10,3361=>status==4,
            3306=>status is 1 or 4 or 7 or 8 or 9,_=>false
        })return true;
        if(p.Id==3092 && status is 1 or 2 or 10)return true;
        if(Talent(p,71))
        {
            int kinds=p.SkillIds.Where(x=>x!=0).Select(x=>catalog.Skill(x)?.Property).Distinct().Count();
            return kinds>=(status switch{8=>1,4=>2,1=>3,11=>4,_=>5});
        }
        return false;
    }
    // 224629 R33：对手后手恐惧被挡，抗性已更新，但游灵数仍是先手行动时的提示回血。
    // 只用首次在场的局部抗性收紧上界。再次登场可能补灵，全免、临时防控也不推算。
    private void ReconcileSoulImmunities(SpiritState p,YoulingState observed)
    {
        const int innate=(1<<6)|(1<<10)|(1<<12); // 协议位从0开始，混乱、迷惑、束缚
        if(p.Id!=3297 || p!=Mine && p!=Rival || !p.FieldStatusKnown || Field==17 ||
            observed.Souls is null || (p.ImmuneStatus&0x8000)!=0 ||
            (p.ImmuneStatus&innate)!=innate || p.Guards.Any(g=>g.Active))return;
        int gained=p.ImmuneStatus&0x1fff&~innate;
        int count=System.Numerics.BitOperations.PopCount((uint)gained);
        if(count is <1 or >3)return;
        for(var e=State.SimHistory;e!=null;e=e.Previous)
            if(e.Move<0 && e.Mine==(p==Mine) && e.Actor==p.Index)return;
        ref var a=ref Fx(p).Ladder;
        a.Souls=Math.Min(a.Souls,3-count);
        a.Immune|=gained<<1;
    }

    private bool SoulImmunity(SpiritState p,byte status)
    {
        ref var a=ref Fx(p).Ladder;
        if(a.Souls<=0 || status is <1 or >13 || (a.Immune & (1<<status))!=0)return false;
        a.Souls--;a.Immune|=1<<status;
        return true;
    }

    private HitRule LadderAccuracy(SpiritState p,SpiritState t,int id,bool first,HitRule rule,bool follow=false)
    {
        ref var a=ref Fx(p).Ladder;
        if(a.Visit.RockAim && Has(p,2810))return HitRule.Guaranteed;
        if(!follow && Attack(id) && Talent(p,45) && t.Hp*2<=t.MaxHp)return HitRule.Guaranteed;
        if(a.Visit.Mode==(Attack(id)?1:2))return HitRule.Guaranteed;
        return id switch
        {
            2365 or YakChase or YakWing=>HitRule.Guaranteed,
            1094 or 1665=>HitRule.Normal,
            YakHorn=>HitRule.Normal,
            1379 or 1524=>HitRule.Guaranteed,
            1464 or 1516 or 1834=>HitRule.GuaranteedEffects,
            958 or 2811=>HitRule.Normal,
            3901 or 3902=>HitRule.Guaranteed,
            3378 or 3379 or 3382 or 3808 or 2810 or 2690=>HitRule.Guaranteed,
            3380=>MoonAbnormal(p)?HitRule.Guaranteed:HitRule.Normal,
            1102=>HitRule.Normal,
            2104 or 2105 or 3699 or 3700=>HitRule.Guaranteed,
            2103 or 2106 or 1354=>HitRule.Normal,
            3701=>WheelAimed(p)?HitRule.Guaranteed:HitRule.Normal,
            3903=>BloodRules.IsEnvironment(Field,catalog)?HitRule.Guaranteed:HitRule.Normal,
            1426=>HitRule.Normal,
            3263 or 1584 or 1877=>HitRule.Guaranteed,
            1445 or 1878 or 1879 or 1880=>HitRule.Normal,
            3268=>follow?HitRule.Normal:HitRule.Guaranteed,
            3270=>Fx(t).Ladder.Embedded>0 || a.Qi<=1?HitRule.Guaranteed:HitRule.Normal,
            3602=>p.Hp<=t.Hp?HitRule.Guaranteed:HitRule.Normal,
            2941 or 3002=>first?HitRule.Guaranteed:HitRule.Normal,
            1737 or 3001=>HitRule.Guaranteed,
            1252 or 1213 or 1326 or 1657 or 1698 or 1731 or 1853 or 2006 or 2279 or 2882 or 3204=>HitRule.Normal,
            1452 or 1854 or 2278 or 2865 or 2873 or 2940 or 2942 or 3197 or 3243 or 3269 or 3598 or 3600 or 3601 or 3674 or 3911=>HitRule.Guaranteed,
            399=>a.Visit.SecondStrike?HitRule.Guaranteed:HitRule.Normal,
            2965=>follow?HitRule.Normal:HitRule.Guaranteed,
            3047=>a.Momentum>0?HitRule.Guaranteed:HitRule.Normal,
            3631=>Fx(p).Hurt?HitRule.Guaranteed:HitRule.Normal,
            3046 or 3633 or 2971 or 2571 or 1758 or 1842=>HitRule.Guaranteed,
            1715 or 1181 or 1410 or 1342 or 1755 or 1757 or 2572 or 2970 or 3016 or 405 or 2542 or 3242 or 2332 or 2333 or 3639 or 2683 or 2565=>HitRule.Normal,
            3244=>Has(p,3241)?HitRule.Guaranteed:HitRule.Normal,
            1840=>a.Visit.Rock?HitRule.Guaranteed:HitRule.Normal,
            1915 or 2639 or 2640=>Field is 0 or 21 or 100?HitRule.Guaranteed:HitRule.Normal,
            2195 or 2566=>first?HitRule.Normal:HitRule.Guaranteed,
            2685=>Stat(p,0)>Stat(p,2)?HitRule.Guaranteed:HitRule.Normal,
            4001=>Team(p.SimulationSlot<State.MySpirits.Count).Count(q=>q!=p && !q.Died && Element(q,6))>=3?HitRule.Guaranteed:HitRule.Normal,
            1841 or 1914 or 1916 or 2638 or 3999 or 4000 or 2330 or 2567 or 2684=>HitRule.Guaranteed,
            3385=>Angel(p)?HitRule.Guaranteed:HitRule.Normal,
            1978=>!first && DarkTeam(p)?HitRule.Guaranteed:HitRule.Normal,
            3230=>Team(p==Mine).Exists(q=>q.Died && Math.Abs(q.Index-p.Index)==1)?HitRule.Guaranteed:HitRule.Normal,
            3228 or HickoryLotus or 2415=>HitRule.Normal,
            3913=>HitRule.Guaranteed,
            3941=>a.Refractions==3?HitRule.Guaranteed:HitRule.Normal,
            3384 or 3387 or 3229 or 3225 or 3912 or 3914 or 2413 or 2414 or 3938 or 3939 or 3940=>HitRule.Guaranteed,
            3492=>a.Flowers>0?HitRule.Guaranteed:HitRule.Normal,
            3498=>p.Hp<=t.Hp?HitRule.Guaranteed:HitRule.Normal,
            3805=>follow && first?HitRule.Guaranteed:HitRule.Normal,
            3806=>Fx(t).Ladder.Coins>=2?HitRule.Guaranteed:HitRule.Normal,
            3676=>Rewinds(p)==0 || follow && Fx(p).RepeatLeft==0?HitRule.Guaranteed:HitRule.Normal,
            3677=>Rewinds(p)>0?HitRule.Guaranteed:HitRule.Normal,
            3968 or 3970 or 3971=>HitRule.Guaranteed,
            3969=>HitRule.Normal,
            3667=>follow?HitRule.Normal:HitRule.Guaranteed,
            3668=>a.Lies>=8?HitRule.Guaranteed:HitRule.Normal,
            2675=>a.Ash<=6?HitRule.Guaranteed:HitRule.Normal,
            2858=>HitRule.GuaranteedEffects,
            3264 or 3641 or 3640 or 1451 or 1608=>HitRule.Normal,
            3490 or 3491 or 3493 or 3494 or 3495 or 3496 or 3809 or 3265 or 3642 or 3675 or 3665 or 3666
                or 2673 or 2674 or 1606 or 2856 or 2857=>HitRule.Guaranteed,
            _=>rule
        };
    }

    private void BeginLadder(SpiritState p,SpiritState t,CombatSkill m,bool first,int slot)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        ref var v=ref a.Visit;
        bool power=m.DamageType is 1 or 2;
        if(power && b.Visit.FrostRecordRound==State.Round+1)t.FrostDragonRecordedPower=m.PowerValue;
        if(Carries(p,2855))v.DeerCutThrough=first?State.Round+2:0;
        v.PowerCast=power;v.ChangeCast=!power;
        v.FragranceHealed=false;
        v.LionSlow=false;
        if(!power && Talent(p,76))LionChange(p,t,m);
        v.RuinEffective=false;
        v.DragonPowerStarted=v.DragonHalfPower=false;
        if(Carries(p,3968))v.PhotoGuard=(m.Id==3968 || Has(p,3968)) && a.Photos.Matches(t);
        v.MoonCast=MoonTalent(p);
        if(power)
        {
            v.MoonFast=false;
            if(v.MoonCast)v.MoonBonus=Math.Min(80,30*MoonBad(p));
        }
        if(!power)v.MilkChange=true;
        b.Visit.GuardCut=0;
        v.Resisted=false;v.Overflow=0;v.Ignore=power && v.Pierce;
        if(power)v.Pierce=false;
        if(Talent(p,104) && v.Mode==0)
        {
            v.Mode=power?1:2;
            // 13:06 R18 首次后手使用变化招，先手潘多拉已强化，游灵在华光固伤前生效。
            if(!power && !first && b.Visit.Raised)SoulStageRise(p);
        }
        if(Talent(p,36))
        {
            if(a.Aura<300)a.Aura=Math.Min(Math.Min(650,(int)p.MaxHp),a.Aura+30);
            p.DeerMarker=a.Aura/100;
            a.Distinct|=1<<slot;
            if(System.Numerics.BitOperations.PopCount((uint)a.Distinct)>=(a.Spirit?4:3) && TotalPp(p)>0)
            {Slot(p,2858,1);a.Distinct=0;}
        }
        if(power && Has(p,3489) && p.Hp*100<=p.MaxHp*Math.Min(70,60+5*a.Flowers))
        {CallField(p,16,5);Slot(p,3490,1);}
        if(power && Has(p,3490) && Field!=16 && p.StageLockTurns==0)
            p.Stages[2]=Math.Max(p.Stages[2],a.Flowers>=4?2:1);
        v.HuntHeal=Carries(p,3497)?b.Visit.Hunt:0;
        v.FullBeforeHunt=a.Chorus==4;
        if(power && v.HuntHeal>0)
        {
            v.Overflow=Math.Clamp(a.Chorus+b.Visit.Hunt-4,0,4);
            a.Chorus=Math.Min(4,a.Chorus+b.Visit.Hunt);b.Visit.Hunt=0;
        }
        v.Full=power && Talent(p,98) && first && a.Chorus==4;
        v.FirstPower=power && Talent(p,98) && v.Count==0;
        if(power && Rewinds(p)>0 && v.Age==5 && v.Opponent==t.Index)
        {
            a.Used++;SetField(v.Field,v.Time);
            if(t.Hp>v.Hp || !HealingBlocked(t))t.Hp=(ushort)v.Hp;
            if(!b.Rewound)Clear(t,true);
            else {Up(t,0,2);Up(t,2,2);if(t.StageLockTurns==0)Invert(t);}
            b.Rewound=true;a.Harmony=3;OtherPp(t,0,-1);OtherPp(p,3673,1);
        }
        if(Talent(p,34) && m.Id!=2682 && Array.IndexOf(p.SkillIds,(ushort)2682) is >=0 and var mind)Change(p,mind,-1);
        v.Streak=m.Id==2682?v.Streak+1:0;
        if(v.Refund){OtherPp(p,2565,1);v.Refund=false;}
        if(v.Milk && !power && first)Fx(t).Reverse=true;
        v.Milk=false;
        if(Talent(p,31))
        {
            if(!Carries(p,1571) && first)v.MachineGuard=p.ImmuneDebuff=true;
            if(m.DamageType==3)
                foreach(ushort move in p.SkillIds)
                    if(catalog.Skill(move) is {DamageType:1 or 2} attack)Heal(p,attack.Speed);
        }
        if(power && v.Fast)v.Fast=false;
        if(power && Carries(p,3997))
        {
            if(Field is 0 or 21 or 100 || BloodRules.IsEnvironment(Field,catalog))Ice(p,2);
            if(m.Id is not (3999 or 4000 or 4001))Heal(p,10*p.FrostPact);
        }
        BeginArena(p,t,m,power);
        BeginChain(p,t,m,power);
        v.WinningCast=a.Momentum>0;
        v.BonusDrain=power && Talent(p,46) && a.Momentum>=4;
        v.ScreenCasts=m.Id==3016?v.ScreenCasts+1:0;
        if(power && a.Momentum>0)
        {
            v.Bonus+=Math.Min(100,25*a.Momentum);
            if(v.BonusDrain)OtherPp(t,0,-1);
        }
        if(Has(p,3634) && m.Id!=3634 && power && first)Up(p,4,2);
        if(m.Id==1604)foreach(var q in Team(p.SimulationSlot<State.MySpirits.Count))Fx(q).Ladder.IceCover=6;
        if(m.Id is 1584 or 1877)StartTeamCover(p,p==Mine,(int)m.Id,State.Round+1);
    }

    private void LadderCastEnd(SpiritState p,SpiritState t,CombatSkill m,bool first,int enemy)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        ref var v=ref a.Visit;
        if(first && a.Coins>0)p.QingFu=a.Coins=Math.Min(4,a.Coins+1);
        if(Talent(p,33) && v.PowerCast && !v.RuinEffective && !p.Died)
        {
            int slot=Array.IndexOf(p.SkillIds,(ushort)2690);
            if(slot>=0 && p.KnownPpAt(slot) is byte pp && pp<catalog.Skill(2690)!.PpMax)
                p.SetKnownPp(slot,(byte)(pp+1));
        }
        if(a.Orchid>0 && v.PowerCast)
        {
            int marks=a.Orchid;
            a.Orchid=0;
            Slot(p,(int)m.Id,-4);
            Damage(p,15*marks);
        }
        if(p.Died)return;
        // 浪涌虹流先读取现有护盾，迷宫自伤结算后才补腾雾游空的护盾。
        if(Has(p,3634) && m.Id!=3634)MistShield(p);
        // 死亡标记由施放者的【死亡绝境】防控带出。塔龙阵亡或离场后没有这次行动，
        // 不能在自然回合结束时由被标记者自行触发（2027-01-01 14:28 R3）。
        if(v.DoomRound==State.Round+1 && !t.Died && State.CombatType!=2 && Has(p,1714))
        {
            v.DoomRound=0;
            Damage(t,t.MaxHp);
        }
        if(Talent(p,121) && v.PowerCast && b.Coins==4)
        {
            t.QingFu=b.Coins=1;
            p.BloodKey="qingfu";p.BloodCount=a.Collections=Math.Min(6,a.Collections+1);
            Shield(p,p.MaxHp/5,ShieldMode.Stack,300);
            for(int i=0;i<4;i++)if(p.SkillIds[i]==3807)Change(p,i,2,recycle:true);else Slot(p,p.SkillIds[i],2);
            p.Stages[4]=-a.Collections;
        }
        if(Carries(p,3807))Heal(p,20*b.Coins);
        if(Has(p,3490))foreach(var ally in Team(p==Mine))
            if(ally!=p && !ally.Died)Heal(ally,Math.Min(100,60+10*a.Flowers));
        if(FlowerUser(p))FlowerCast(p,t,(int)m.Id,false);
        if(v.Full)a.Chorus=CraneRemainingChorus(p);
        // 平波自身的共鸣在满层血脉消耗后入账，不提前触发本次满层效果。
        if(m.Id==3496)a.Chorus=Math.Min(4,a.Chorus+1);
        v.Full=v.FirstPower=false;
        if(Talent(p,98) && v.Count==0)
        {
            OtherPp(p,0,1);TransferStatus(p,t);v.FirstGuard=first;
        }
        if(Carries(p,3665) && m.Property==17)Bind(p);
        if(Carries(p,3665) && m.Property==16)a.Lies=Math.Min(10,a.Lies+2);
        if(Talent(p,68) && p.Buffs.Any(x=>!BuffNames.IsControl(x.Id)))Heal(p,(p.MaxHp-p.Hp)/10);
        if(a.Puppet>0 && Team(p.SimulationSlot<State.MySpirits.Count).Find(q=>q.Index==Fx(p).Ladder.Puppet) is {} doll)Heal(doll,60);
        if(Has(p,3673) && v.ChangeCast)
            foreach(var q in Team(p.SimulationSlot<State.MySpirits.Count))if(q!=p)Heal(q,p.Hp*15/100);
        if(v.Age==4 && v.Opponent==t.Index && !b.Rewound && Talent(p,107))p.Stages[6]=-Math.Max(1,Rewinds(p));
        if(b.Seen && Talent(t,107) && a.Rewound)p.Stages[6]=-1;
        if(!HealingBlocked(p) && !p.Died)p.Hp=(ushort)Math.Min(p.MaxHp,p.Hp+a.Harmony+a.Souls+
            (v.ChangeCast && Carries(p,3497)?b.Visit.Hunt:v.HuntHeal));
        if(Has(p,2672)){v.FireCut=Math.Min(50,20+10*p.Stages.Count(x=>x<0));CleanNegative(p);}
        if(Talent(p,27))MirrorGain(p,30);
        if(Has(p,2564))Damage(t,25+5*Positive(p));
        if(m.Property==6 && v.PowerCast && Element(p,6))
            foreach(var q in Team(p.SimulationSlot<State.MySpirits.Count))if(q!=p && !q.Died && Talent(q,137))Ice(q,2);
        if(Carries(p,3997) && p.SkillIds[0]==m.Id)OtherPp(p,(int)m.Id,1);
        EndArena(p,t,m);
        if(v.MoonCast && v.PowerCast && a.Moon==0)v.MoonBoost=Math.Min(3,v.MoonBoost+1);
        v.MoonCast=false;
        if(v.RockStrikeNow)
        {
            v.RockStrikeNow=false;
            if(!t.Died)RockAfterHit(p,t);
        }
        MilkAfterCast(p,t,v.PowerCast);
        EndChain(p,t,m);
        if(Sea(p))
        {
            if(Has(p,3044) && v.PowerCast)
                Damage(t,Math.Clamp(Talent(p,48)?(p.MaxHp-p.Hp)/4:t.Hp*15/100,40,120),element:21);
            SeaEnd(p,t);
        }
        if(Talent(p,131) || v.PhotoEntry)FinishPhoto(p,m,enemy);
        v.Count++;
        if(v.TorrentLeft>0 && m.Id!=3911 && !t.Died && !p.Died)
        {
            v.TorrentLeft--;
            v.Follow=true;
            PotionMove(p,t,catalog.Skill(3911)!,enemy,first,false,true);
            v.Follow=false;
        }
        if(Fx(p).RepeatLeft>0 && (LadderMove(Fx(p).RepeatId) || JanStoneRepeat(Fx(p).RepeatId)) && m.Id!=Fx(p).RepeatId && !t.Died && !p.Died)
            LadderFollow(p,t,first,enemy);
        // 北海祭祀的沙石暴与灵草汇聚可以分别重施，不能互相覆盖。
        if(v.SandLeft>0 && m.Id!=195 && !t.Died && !p.Died)
        {
            v.SandLeft--;
            LadderFollow(p,t,first,enemy,195);
        }
        FinishMachineChains(p,t,first,enemy);
        // R11 上轮先手的械龙在电浆雨结算期间仍能挡萌少反降魔防。
        // R13、16 萌少击倒目标时，织梦的结束段顺延至下一次有效出招。
        if(v.MachineGuard && !first)
        {
            v.MachineGuard=false;
            p.ImmuneDebuff=false;
        }
        if(v.DreamGuard && m.Id!=3640 && !t.Died)
        {
            v.DreamGuard=false;
            if(v.NoDrop==0 && !Has(p,2855) && !Has(p,1604))p.ImmuneDebuff=false;
        }
        // R43 抓拍减疗，R44 茄子触发萌少保命时仍只回 195/326，结算后减疗消失。
        if(m.Id!=3970)v.PhotoCut=false;
        ref var opposingVisit=ref Fx(t).Ladder.Visit;
        uint round=State.Round+1;
        if(!t.Died && opposingVisit.MachineIronThrough>=round && opposingVisit.MachineIronReaction!=round)
        {
            opposingVisit.MachineIronReaction=round;
            if(t.Shield==0)Up(t,0,2);
            else Slot(p,(int)m.Id,-5);
        }
        if(v.Empower && v.PowerCast){CleanNegative(p);Up(p,2);}
        if(Talent(p,98) || Carries(p,3497))p.Chorus=a.Chorus;
        v.Empower=false;
    }

    private void LadderFollow(SpiritState p,SpiritState t,bool first,int enemy,int next=0)
    {
        ref var b=ref Fx(t).Ladder;
        ref var v=ref Fx(p).Ladder.Visit;
        if(next==0)
        {
            next=Fx(p).RepeatId;
            Fx(p).RepeatLeft--;
        }
        var rule=LadderAccuracy(p,t,next,first,HitRule.Normal,true);
        if(JanStoneGuaranteed(p,t,next))rule=HitRule.Guaranteed;
        bool priorCrit=Fx(p).Critical;
        bool crit=false,forcedMiss=false;
        if(line.FollowRolls!=null)
            foreach(var roll in line.FollowRolls)
                if(roll.Turn==turn && roll.Mine==(p==Mine) && roll.Skill==next)
                {crit=roll.Critical;forcedMiss=roll.Miss;break;}
        bool blade=ConsumeBlade(p,next);
        bool miss=!BattleAccuracy.Lands(rule,false,blade || JanStoneDodge(t) || Fx(t).WindDodge || Fx(t).Dodge,forcedMiss);
        if(next==1786 && Element(t,14))miss=true;
        Fx(p).Critical=(next==1516 || crit && !WuSuppressChanceCritical()) && !Carries(p,3910) && b.Visit.NoCrit==0;
        v.Follow=true;
        if(JanStoneRepeat(next))JanStoneMove(p,t,catalog.Skill((uint)next)!,enemy,first,miss);
        else ApplyLadderMove(p,t,catalog.Skill((uint)next)!,enemy,first,miss,true);
        v.YoulingSaved=b.Visit.YoulingSaved=false;
        EndWuDamageSequence(p,t);
        v.Follow=false;
        Fx(p).Critical=priorCrit;
    }

    private void TransferStatus(SpiritState p,SpiritState t)
    {
        if(p.Buffs.Count==0)return;
        foreach(var buff in p.Buffs)
        {
            if(buff.Id==13)Bind(t);
            else if(!RejectStatus(t,buff.Id,Fx(p).DeepSleep))
            {
                if(HardControl.IsHard(buff.Id))Stop(t,buff.Id,Fx(p).DeepSleep);
                else t.Buffs.Add(buff);
            }
        }
        ClearAbnormal(p);
    }

    private void FragranceHeal(SpiritState p)
    {
        if(Field!=16 || p.Died || !(Element(p,5)||Element(p,20)))return;
        ref var visit=ref Fx(p).Ladder.Visit;
        if(visit.Follow || ladder && visit.FragranceHealed)return;
        visit.FragranceHealed=true;
        Heal(p,p.MaxHp*(Element(p,20)?10:15)/100);
    }

    private void ActionField(SpiritState p,SpiritState t)
    {
        if(p.Died)return;
        // 224629 R2、R4、R5：主动招结算时回复，先于对方后手和自己的续段。
        FragranceHeal(p);
        if(Field==14 && !Element(p,12))
        {
            // 迷宫不走对手技能的减伤链，但魔能初现对每次固伤都有效。
            int amount=Has(p,3910)?Math.Max(1,80-PandoraFixedReduction(p)):80;
            int mistCut=Fx(p).Ladder.Visit.MistCut;
            if(mistCut>0)amount=Math.Max(1,amount-mistCut);
            Damage(p,amount,self:true,fieldTick:true);
        }
        if(Field!=19)return;
        if(Element(p,21))Heal(p,50);
        else Damage(p,Has(t,3044) || Has(p,3044)?75:50,self:true);
    }

    private void LadderRound(SpiritState p,bool mine)
    {
        ref var a=ref Fx(p).Ladder;
        ref var v=ref a.Visit;
        var t=Lead(!mine);
        if(p==Lead(mine) && !p.Died)
        {
            uint round=State.Round+1;
            if(v.MachineIronThrough>round)Shield(p,MachineIronShield(p),ShieldMode.Replace);
            else if(v.MachineIronThrough==round && p.Shield<=MachineIronShield(p))p.Shield=0;
            if(v.SeaPp>0 && v.SeaPp-(TotalPp(p)-PpOf(p,3044))>=6)OtherPp(p,0,1);
            if(Field==19 && !p.Buffs.Exists(x=>BuffNames.IsControl(x.Id)) && !RejectStatus(p,1))
                p.Buffs.Add(new BuffInfo(1,1,0));
            if(v.Record)
            {
                v.Record=false;v.Opponent=t.Index;v.Hp=t.Hp;v.Field=Field;v.Time=FieldTime;v.Age=1;
            }
            else if(v.Age>0)v.Age++;
            if(Fx(p).Skipped)
            {
                if(Talent(p,104))v.Empower=true;
                if(v.Mask>0)
                {
                    ClearAbnormal(p);int n=MaxPower(p);Damage(t,n);Heal(p,n);OtherPp(t,0,-1);OtherPp(p,3665,1);
                }
            }
            if(v.NoDrop>0 && !(t.Died && Carries(p,3494) && v.NoDrop<=4) &&
               --v.NoDrop==0 && !Has(p,2855) && !Has(p,1604))p.ImmuneDebuff=false;
        }
        else if(!p.Died && Talent(p,33))a.Ash=Math.Min(10,a.Ash+1);
        if(v.ExpelGuard>0 && --v.ExpelGuard==0)ReleaseLadderExpulsionGuard(mine);
        if(v.Turtle>0)v.Turtle--;
        if(v.Forest>0)v.Forest--;
        v.Hide=v.OrchidGuard=false;
        if(v.Petal>0)v.Petal--;
        if(v.ShadowCut>0)v.ShadowCut--;
        if(v.ChainBlock>0)v.ChainBlock--;
        if(v.CatBoost>0)v.CatBoost--;
        if(v.DragonBuff>0)v.DragonBuff--;
        if(v.HalfRecovery>0)v.HalfRecovery--;
        v.QiCut=0;v.ResetPair=v.Scale=false;
        if(v.DragonCost>0)v.DragonCost--;
        if(v.CompelLeft>0)v.CompelLeft--;
        if(v.ShareHeal>0)v.ShareHeal--;
        v.CatchStatus=v.HuntTrap=v.ScreenNow=false;v.MistCut=0;
        if(v.Counter>0)v.Counter--;
        // 磐岩坚壁在施放后再结算两次。20:39 R44 击倒跳过计时，R46 才清盾。
        if(v.Wall>0 && (!Carries(p,1838) || !t.Died && Fx(p).LastActiveRound==State.Round+1) && --v.Wall==0)
        {
            p.Shield=0;
            if(Carries(p,1743))ReleasePersonalExpulsionGuard(p);
        }
        if(v.Rest>0)v.Rest--;
        if(v.Quarter>0)v.Quarter--;
        if(v.SuppressLeft>0)v.SuppressLeft--;
        if(v.NoCrit>0)v.NoCrit--;
        if(v.Cap>0)v.Cap--;
        if(v.Penetrate>0)v.Penetrate--;
        v.LateImmune=v.Half=v.Reflect=v.DeathSlow=false;
        EndArenaRound(p,mine);
        if(a.FireCost>0)a.FireCost--;
        if(a.IceCover>0)a.IceCover--;
        if(a.Thorns>0)a.Thorns--;
        if(v.Dragon>0)v.Dragon--;
        if(v.Hunter>0)v.Hunter--;
        if(v.EvadeLeft>0)v.EvadeLeft--;
        if(v.BlindLeft>0)v.BlindLeft--;
        if(v.FireTurns>0)v.FireTurns--;
        if(v.FollowHeal>0)v.FollowHeal--;
        if(v.Mask>0)v.Mask--;
        if(Fx(p).RepeatId==3667 && Fx(p).RepeatLeft>0 && Fx(p).LastActiveRound==State.Round+1 &&
            Fx(p).LastActive==3667)v.OldField=FieldTime;
        if(v.Cut>0)v.Cut--;
        if(v.Boost>0)v.Boost--;
        v.Hits=v.FireCut=0;
        v.WingHealUsed=false;
        v.FirstGuard=v.Capped=v.Changed=v.PowerCast=v.ChangeCast=v.Ignore=false;
    }
}

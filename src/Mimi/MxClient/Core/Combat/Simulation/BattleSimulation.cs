using System;
using System.Collections.Generic;
using System.Linq;
namespace MxClient.Core.Combat;

// One independent branch. A positive command is a skill ID, negative a team index, 0 asks our local advisor.
internal sealed partial class BattleSimulation
{
    internal sealed record Snapshot(int Active, int[] Hp, int Shield, int[] Pp, int[] Stages,
        int Lock, int ControlLeft, bool Dodge, int[] Guards, int[] Skills, int ExtraCost, bool Marked, bool Confused)
    {
        public override string ToString() => $"#{Active} 血[{string.Join("/",Hp)}] 盾{Shield} PP[{string.Join("/",Pp)}]" +
            (ControlLeft > 0 ? $" 硬控{ControlLeft}" : "") + (Lock > 0 ? $" 禁锢{Lock}" : "") + (Dodge ? " 闪避" : "");
    }

    internal sealed record Turn(uint Round, string[] Actions, int Field, int FieldLeft, Snapshot Mine,
        Snapshot Rival, int MineLoss, int RivalLoss, bool Finished)
    {
        public override string ToString() => $"R{Round} {string.Join(" → ",Actions)}\n  我{Mine}  敌{Rival}  场{Field}余{FieldLeft}  全队净损{MineLoss}/{RivalLoss}";
    }

    private struct Status
    {
        internal int Locked, Extra, Electron, Record, RecordedSkill, Confused, ExtraFloor, PriorityPenalty;
        internal LuciferState Lucifer;
        internal NightKingState NightKing;
        internal YakState Yak;
        internal JadeState Jade;
        internal WuState Wu;
        internal JanNormalState JanNormal;
        internal JanMachineState JanMachine;
        internal OathState Oath;
        internal SalemState Salem;
        internal DispelState Dispel;
        internal HickoryState Hickory;
        internal JanStoneState JanStone;
        internal ArsenalState Arsenal;
        internal int MatrixLeft, CrystalHits, LastCommittedBeforeSkip;
        internal bool PersistentElectron;
        internal uint ElectronStart;
        internal LadderState Ladder;
        internal DragonflyStorage Storage;
        internal MedeaState Medea;
        internal ChaiKeState ChaiKe;
        internal uint? StarFollowRound;
        internal int StarLock;
        internal bool TrickPierce;
        internal int RevealReverse;
        internal bool PlannerRecoil;
        internal int WeakTurns, WeakDamagePercent = 100, BoundTurns, ReverseIncoming;
        internal bool SelfWeak;
        internal bool HadShield, Dodge, ColdSongDodge, Reverse, Mark, FullSoul, Hurt, Paralyzed, Ink, NeutralAttack;
        internal bool PendingCrystalShield;
        internal DuelPet Duel;
        internal uint LastVeilExit;
        internal int LastActive, LastMartialPriority, PreviousMartialPriority, SelectedMartialPriority;
        internal int LockAtStart, Toxic, AlternateMark;
        internal int TigerArmor, Frenzy, TeaseTurns, HeavyPunch;
        internal int DarkHealTurns, SoulBlade, EyeTurns, EyeItems, Layers;
        internal bool EyeFailed, EyeBlocked;
        internal int TigerCounts, WhiteFlame, TigerClaw, DemonShield, MagicMark, Flight, Nature, BurnCombo;
        internal int IceSlow, IceType, HiddenStages, BorrowedSlot, BorrowLeft;
        internal bool TigerEntry, Critical, FlyingFirst, Enraged, FrozenCast, ArmorTriggered;
        internal int Battlefield,War,RepeatMove,LastPower,SoulReduction,SoulShield,SavedNegatives;
        internal bool PhysicalCover,Thorns,DryField,Transfer;
        internal bool ArmorHit, BurnTicked;
        internal uint LastActiveRound;
        internal double TurnRate=1;
        internal bool UncertainReverse, NextReverse, EnemyHit;
        internal BattlePanelEstimate Panel;
        internal int Hunt, Charge, CloudShield, BoostPriority, SongTurns, SongHits, OwnChange, RivalChange, RivalSlot;
        internal bool MistHeal, FailedWeather, BlockHealing, DrainChange, HatInvert;
        internal bool FallenTreatment;
        internal bool PowerBlock, HuntDodge, TargetExpelled, ChargeExtra;
        internal bool BreathRedirect;
        internal int ControlLeft, FaintedAt;
        internal bool DeepSleep;
        internal bool Skipped;
        internal int Pierced, PierceTurns, MoonCharge;
        internal int LastSkill, Previous, Marks, LastHit, Peak, Total, Storm, Target, RepeatId, RepeatLeft;
        internal int PreviousLoss,TailBonus;
        internal int CharmReplacement;
        internal int SnowHitsLeft;
        internal bool FellToIceCounter;
        internal bool HalfHeal, Reflect, Entered, Empowered, WindDodge;
        internal bool Painted,Sketch,SeaDrain,SeaDefense;
        internal int SeaTargets,Supplied,SuppliedAt;
        public Status() { }
    }

    private readonly CombatCatalog catalog;
    private readonly SimLine line;
    private readonly Status[] effects;
    private List<string>? log;
    private readonly int[] initialHp;
    internal BattleState State { get; }
    private int turn;
    internal int SimulatedTurns => turn;
    private double openingDenial;
    private bool rivalMissed;
    private SpiritState Mine => State.MyActive!;
    private SpiritState Rival => State.RivalActive!;
    private List<SpiritState> Team(bool mine) => mine ? State.MySpirits : State.RivalSpirits;
    private SpiritState Lead(bool mine) => mine ? Mine : Rival;
    private ref Status Fx(SpiritState p) => ref effects[p.SimulationSlot];
    internal BattlePanelEstimate PanelOf(SpiritState p) => Fx(p).Panel;
    internal float RemainingBind(SpiritState p)=>Fx(p).BoundTurns/(float)BindRules.Duration;
    internal float LieLayers(SpiritState p)=>Fx(p).Ladder.Lies/10f;
    private int Health(bool mine) => Team(mine).Sum(p => (int)p.Hp);
    private int Field => State.Weather.ActiveId;

    internal BattleSimulation(CombatCatalog catalog, BattleState initial, SimLine line, bool priorColdHit = false, int? rivalExtraActions = null)
    {
        this.catalog = catalog;
        this.line = line;
        if (line.Roll is < 0 or > 1) throw new ArgumentException("Roll 范围为 0 到 1");
        State = initial.Copy();
        effects=new Status[State.MySpirits.Count+State.RivalSpirits.Count];
        int slot=0;
        initialHp = [Health(true), Health(false)];
        foreach (var p in State.MySpirits.Concat(State.RivalSpirits))
        {
            var mark = p.TalentDisplayMarks.Values.FirstOrDefault(m => m.Key == "crystal_electron");
            var left = System.Text.RegularExpressions.Regex.Match(mark?.Summary ?? "", @"剩([1-9])回合");
            int duration = left.Success ? int.Parse(left.Groups[1].Value) : mark == null ? 0 : 1;
            p.SimulationSlot=slot;
            effects[slot++] = new Status { FaintedAt=p.Died?-1:0, Panel=BattlePanelEstimate.From(p,catalog.Spirit(p.Id),
                State.MySpirits.Contains(p)?State.MyGuardianStats:State.RivalGuardianStats), BoundTurns=BindRules.Active(p)?BindRules.Duration:0,
                ControlLeft=HardControl.Active(p)?HardControl.Window(p.Buffs.Find(b=>HardControl.IsHard(b.Id))!.Id):0,
                Painted=p.TalentDisplayMarks.Values.Any(m=>m.Key=="morpheus_color" && m.Count!="?"),
                Sketch=p.TalentDisplayMarks.Values.Any(m=>m.Key=="morpheus_sketch"),
                Entered=p==Mine || p==Rival, Extra = p.ExtraPp && mark == null ? 1 : 0, Electron = duration,
                PersistentElectron=mark?.Summary?.Contains("换下失效")==true,
                Duel = new DuelPet { Sat = Carries(p,3907) ?
                    DispelSatiety(p.TalentDisplayMarks.GetValueOrDefault("satiety/self")?.Summary) ?? 0 : 0 } };
        }
        plans = CompileMoves();
        RestoreEvents(State.SimHistory);
        RestoreCrystalWindow(Mine,true);
        RestoreCrystalWindow(Rival,false);
        InitializeLucifer();
        InitializeNightKing();
        InitializeLadder();
        InitializeSalem();
        if (State.Round == 0)
        {
            HickoryEnter(Mine);
            HickoryEnter(Rival);
        }
        foreach(var lead in new[]{Mine,Rival})
            if(!Fx(lead).DeepSleep && HardControl.PendingSleep(State,lead))Fx(lead).ControlLeft=0;
        if(Mine.Eagle?.CryThrough>State.Round) Fx(Rival).Extra=0;
        if(Rival.Eagle?.CryThrough>State.Round) Fx(Mine).Extra=0;
        foreach(var pet in State.MySpirits.Concat(State.RivalSpirits))
        {
            ref var f=ref Fx(pet);
            RestoreDiana(pet);
            if(Carries(pet,1406) && pet.Guards.Any(g=>g.SkillId==1406 && g.Permanent))
                RestorePlannerGuard(pet);
            if(pet.Guards.Any(g=>g.SkillId==2373 && g.Permanent)) f.Enraged=true;
            if(f.RepeatId==1330 && pet.Guards.FirstOrDefault(g=>g.SkillId==1330 && !g.CountdownUnknown) is {} shield)
                f.RepeatLeft=Math.Clamp(shield.Turns-1,0,1);
        }
        CalibrateVeil();
        if(State.RivalEvidence is {} evidence)
            foreach(var pet in State.RivalSpirits)
                Fx(pet).Panel=evidence.Apply(pet,Fx(pet).Panel);
        ReadEvidence(State.SimHistory);
        InitializeWu();
        JanEnter(Mine,true); JanEnter(Rival,true);
        Fx(Rival).ExtraFloor = rivalExtraActions ?? 0;
        Fx(Mine).Dodge |= Fx(Mine).JanNormal.Parry == 1;
        Fx(Rival).ColdSongDodge = priorColdHit || State.RivalHistory.Current(State.Round, Rival).ColdHit;
        Fx(Rival).Dodge |= Fx(Rival).JanNormal.Parry == 1 || Fx(Rival).ColdSongDodge;
    }

    private BattleSimulation(BattleSimulation source,SimLine? scenario=null)
    {
        catalog = source.catalog;
        plans = source.plans;
        Unresolved = source.Unresolved;
        ProbeMaximum=source.ProbeMaximum;
        outlook = source.outlook;
        observations=source.observations;
        observedMine=source.observedMine;
        observedRival=source.observedRival;
        line = scenario ?? source.line;
        State = source.State.Copy();
        effects=(Status[])source.effects.Clone();
        int slot=0;
        foreach(var p in State.MySpirits) p.SimulationSlot=slot++;
        foreach(var p in State.RivalSpirits) p.SimulationSlot=slot++;
        initialHp = source.initialHp;
        CopyTurn(source);
    }

    private void CopyTurn(BattleSimulation source)
    {
        AuditFourStops=source.AuditFourStops;
        ladder=source.ladder;
        AppliedPartial=source.AppliedPartial;
        plainRaceWins=source.plainRaceWins;plainRaceLosses=source.plainRaceLosses;
        observedGuardRace=source.observedGuardRace;
        turn = source.turn;
        ExpelRoll = source.ExpelRoll;
        SkillRoll = source.SkillRoll;
        PowerDraw = source.PowerDraw;
        openingDenial=source.openingDenial;
        rivalMissed = source.rivalMissed;
        hickoryLastFinisher = source.hickoryLastFinisher;
    }

    // Scratch frames only ever belong to one root and one search worker.
    internal void ResetSearchFrame(BattleSimulation source)
    {
        effectsReady=false;
        CopyTurn(source);
        outlook=source.outlook;
        Unresolved=source.Unresolved;
        ProbeMaximum=source.ProbeMaximum;
        measuredHit=0;
        source.effects.AsSpan().CopyTo(effects);
        var src=source.State;
        State.Round=src.Round;
        State.WeatherId=src.WeatherId;
        State.WeatherEndRound=src.WeatherEndRound;
        State.Claws=src.Claws;
        State.RivalHistory=src.RivalHistory;
        State.MyActiveIndex=src.MyActiveIndex;
        State.RivalActiveIndex=src.RivalActiveIndex;
        CopyHickoryBoard(src);
        for(int i=0;i<src.MySpirits.Count;i++) State.MySpirits[i].ResetSearchPet(src.MySpirits[i]);
        for(int i=0;i<src.RivalSpirits.Count;i++) State.RivalSpirits[i].ResetSearchPet(src.RivalSpirits[i]);
    }

    internal BattleSimulation Fork() => new(this);

    internal void FillUnknownPp()
    {
        foreach(var p in State.MySpirits.Concat(State.RivalSpirits).Where(p=>!p.Died))
        for(int i=0;i<4;i++)
            if(p.SkillIds[i]!=0 && p.KnownPpAt(i)==null)
                p.SetKnownPp(i,p.DisplayPpAt(i)??(byte)Math.Clamp(catalog.Skill(p.SkillIds[i])?.PpMax??1,1,255));
    }

    private int? ForcedAction(bool mine,SpiritState active)
    {
        if(turn==0 && line.RecordedAccuracy && (mine?line.MineFollowOnly:line.RivalFollowOnly))return 0;
        if (Lead(!mine).Died || LockedTurns(active)>0 || Fx(active).ControlLeft>0) return 0;
        if(Fx(active).Ladder.Visit.SecondStrike)return 399;
        if(Fx(active).Ladder.Visit is {CompelLeft:>0,Compelled:var compelled} && Ready(active,(ushort)compelled))return compelled;
        if (active.Eagle?.Continuing(State.Round)==true) return 3464;
        if (Fx(active).Duel.Repeat) return 1112;
        if(Fx(active).RepeatMove is >0 and var forced && Ready(active,(ushort)forced))return forced;
        return null;
    }

    // A chance event can exhaust PP, trigger a revival or KO a reserve.
    // Never share a child across different sets of available choices.
    internal int SearchAvailability(bool mine)
    {
        var active=Lead(mine);
        if(!active.Died && ForcedAction(mine,active) is int forced)return ~forced;
        int mask=active.Index<<10;
        if(!active.Died)
            for(int j=0;j<4;j++)
                if(active.SkillIds[j]!=0 && active.KnownPpAt(j)>0)mask|=1<<j;
        foreach(var p in Team(mine))
            if(!p.Died && p!=active)mask|=1<<(3+p.Index);
        return mask;
    }

    internal int[] LegalActions(bool mine)
    {
        var active = Lead(mine);
        if (active.Died)
            return Team(mine).Where(p => !p.Died).Select(p => -p.Index).ToArray();
        if(ForcedAction(mine,active) is int forced)return [forced];
        Span<int> choices=stackalloc int[4+Team(mine).Count];
        int count=0;
        for(int i=0;i<4;i++)
            if(active.SkillIds[i]!=0 && active.KnownPpAt(i)>0) choices[count++]=active.SkillIds[i];
        foreach(var member in Team(mine))
            if(member!=active && !member.Died) choices[count++]=-member.Index;
        return count==0 ? [0] : choices[..count].ToArray();
    }

    private Snapshot Capture(bool mine)
    {
        var p = Lead(mine);
        return new(p.Index, Team(mine).OrderBy(a => a.Index).Select(a => (int)a.Hp).ToArray(), p.Shield,
            Enumerable.Range(0,4).Select(i => (int?)p.KnownPpAt(i) ?? -1).ToArray(), p.Stages.ToArray(),
            LockedTurns(p), Fx(p).ControlLeft, Fx(p).Dodge, p.Guards.Where(g => g.Active).Select(g => g.Turns).ToArray(),
            p.SkillIds.Select(id => (int)id).ToArray(), Math.Max(Fx(p).Ladder.Visit.DreamCost,Math.Max(Fx(p).ExtraFloor,Math.Max(Fx(p).Extra,Fx(p).Electron))), Fx(p).Mark, Fx(p).Confused > 0);
    }

    private int Choose(bool mine, int id)
    {
        if(measuring!=null && id==0)return 0;
        var p = Lead(mine);
        if(turn==1 && id==0 && line.RecordedAccuracy && (mine?line.MineFollowOnly:line.RivalFollowOnly))return 0;
        if (p.Died) throw new InvalidOperationException("前台已阵亡，请先补位");
        if (LockedTurns(p)>0 || Fx(p).ControlLeft>0) return 0;
        if(Fx(p).Ladder.Visit.SecondStrike)return 399;
        if(Fx(p).Ladder.Visit is {CompelLeft:>0,Compelled:var compelled} && Ready(p,(ushort)compelled))return compelled;
        if (p.Eagle?.Continuing(State.Round)==true) return 3464;
        if (Fx(p).Duel.Repeat) return 1112;
        if(Fx(p).RepeatMove is >0 and var forced)
        {
            Fx(p).RepeatMove=0;
            if(Ready(p,(ushort)forced))return forced;
        }
        if (id==0 && LegalActions(mine) is [0]) return 0;
        if (id == 0 && mine)
        {
            var advice = BattleAdvisor.Recommend(State,catalog) ?? throw new InvalidOperationException("本地无建议");
            id = advice.Slot < 0 ? advice.Slot : p.SkillIds[advice.Slot - 1];
        }
        if (id < 0)
        {
            if (BattleState.Find(Team(mine),-id) is not {Died:false} next || next==p)
                throw new ArgumentException($"无效换宠 {id}");
            return id;
        }
        int slot = id is > 0 and <= ushort.MaxValue ? Array.IndexOf(p.SkillIds,(ushort)id) : -1;
        if (slot < 0 || p.KnownPpAt(slot) is not > 0) throw new ArgumentException($"技能 {id} 未携带、无PP或PP未知");
        return id;
    }

    internal bool Tied {get;private set;}
    internal string? FirstSide {get;private set;}
    internal bool? WinTie {get;set;}
    private bool First(int a, int b)
    {
        int? minePriority=a>0 && (Talent(Mine,44) || Carries(Mine,2965))?Initiative(true,a):null;
        int? rivalPriority=b>0 && (Talent(Rival,44) || Carries(Rival,2965))?Initiative(false,b):null;
        if(minePriority.HasValue)Fx(Mine).SelectedMartialPriority=minePriority.Value;
        if(rivalPriority.HasValue)Fx(Rival).SelectedMartialPriority=rivalPriority.Value;
        if(line.ReplayFirst is bool replay)return replay;
        int EffectiveSpeed(SpiritState pet)
        {
            int panel = Speed(pet);
            if(panel<=0) throw new InvalidOperationException("同先手时没有速度数据");
            return BattlePetSpeeds.Effective(pet,panel).Low;
        }
        if(ladder && a>0 && b>0)
        {
            // 翠芽续段只比面板值，比梦境和其他必先优先。重选翠芽取消旧连段。
            int delta=catalog.Skill((uint)a)!.Speed-catalog.Skill((uint)b)!.Speed;
            if(delta==-1 && a!=3491 && Fx(Mine).RepeatId==3491 && Fx(Mine).RepeatLeft>0)return true;
            if(delta==1 && b!=3491 && Fx(Rival).RepeatId==3491 && Fx(Rival).RepeatLeft>0)return false;
        }
        if(State.ForcedMineFirst is bool forced)
        {
            // 224629 R35/R41 双方各有一次控死补位，补位方15速防控都先于普通招。
            // 仅放开单方15速变化招对低先手的情况，同速和其他补位暂保留旧规则。
            int guard=forced?b:a,other=forced?a:b;
            if(guard<=0 || other<=0 || catalog.Skill((uint)guard) is not {Speed:15,DamageType:3} ||
                catalog.Skill((uint)other)!.Speed>=15)return forced;
        }
        int diff = (minePriority??Initiative(true,a)) - (rivalPriority??Initiative(false,b));
        if(diff==0 && a!=0 && b!=0 && JanStoneTieFirst(Mine)!=JanStoneTieFirst(Rival))
        {
            bool lead=JanStoneTieFirst(Mine);
            JanStoneConsumeTie(lead?Mine:Rival);
            return lead;
        }
        if (diff==0 && Field==6) diff=Element(Mine,10).CompareTo(Element(Rival,10));
        if(diff==0 && Talent(Mine,19)!=Talent(Rival,19))return Talent(Rival,19);
        bool race=diff==0;
        if (race) diff = EffectiveSpeed(Mine) - EffectiveSpeed(Rival);
        CheckOrder(a,b,ref diff,race);
        Tied=diff==0;
        return diff == 0 ? (WinTie??line.MineWinsTie) : Field == 7 ? diff < 0 : diff > 0;
    }

    internal Turn Play(int mine, int rival)
    {
        log??=[];
        bool played=Advance(mine,rival);
        return new(State.Round+(played?0u:1u),log.ToArray(),Field,State.WeatherLeft,
            Capture(true),Capture(false),initialHp[0]-Health(true),initialHp[1]-Health(false),
            BattleResultRules.Resolve(State,out _,out _));
    }

    internal bool Advance(int mine,int rival)
    {
        effectsReady=false;
        if(Unresolved) throw new InvalidOperationException("该路线已停在效果未定的招式，无法继续推断后续状态");
        log?.Clear();
        rivalMissed = false;
        RefundMask=0;
        LeagueChance=0;ArenaChance=0;arenaDraws=0;
        PowerSides=0;
        DragonflyStageRolls=0;
        ChaiKeRolls=0;
        RevealRolls=0;
        FirstSide=null;
        Tied=false;
        // 补位只处理选择动作时已阵亡的一方。入场效果造成的新阵亡由下一次补位处理。
        bool replaceMine=Mine.Died,replaceRival=Rival.Died;
        if (replaceMine || replaceRival)
        {
            if (!replaceMine && mine!=0 || !replaceRival && rival!=0)
                throw new ArgumentException("补位是独立步骤，存活方请填 0");
            if (replaceMine && (mine>=0 || !Team(true).Any(p=>p.Index==-mine && !p.Died)) ||
                replaceRival && (rival>=0 || !Team(false).Any(p=>p.Index==-rival && !p.Died)))
                throw new ArgumentException("阵亡后请给出负阵位补位，另一侧填 0");
            if (replaceMine) { Switch(true,-mine,voluntary:true); log?.Add($"我补位{-mine}"); }
            if (replaceRival) { Switch(false,-rival,voluntary:true); log?.Add($"敌补位{-rival}"); }
            return false;
        }
        turn++;
        Fx(Mine).Storage.DeletedSlots=Fx(Rival).Storage.DeletedSlots=0;
        // A remaining count of one includes the completed round. Do not
        // repeat its weather damage or weather-only PP deletion next round.
        bool mirage=Field==19;
        if(State.WeatherLeft==1) { State.WeatherId=0;State.WeatherEndRound=0; }
        var originalRival = Rival;
        for(int side=0;side<2;side++)
        {
            var p=Lead(side==0);
            ref var fx=ref Fx(p);
            if(fx.Ladder.Visit.HunterEntryPending)ApplyHunterEntry(p);
            fx.LockAtStart=p.StageLockTurns;
            if(fx.JanStone.RitualHeal==State.Round+1)Heal(p,p.MaxHp/2);
            // 高音免疫按自然回合结束，不能挡住下一回合出手前的控制。
            if(p.Id==3233 && Has(p,3424))
            {
                p.RemoveGuard(3424);
                if(!p.Guards.Any(g=>g.Active)) { p.FieldStatusKnown=false; p.ImmuneStatus=0; }
            }
            if(fx.PendingCrystalShield)
            {
                Shield(p,300);
                fx.PendingCrystalShield=false;
            }
            if(Has(p,3463)) HarpyEagleRules.BeginRound(p);
            if(Has(p,1437))Shield(p,300,ShieldMode.Replace);
            if(!p.SkillIds.Contains((ushort)2590) || !Has(p,2590)) fx.SongTurns=0;
            else
            {
                fx.SongTurns++;
                fx.OwnChange=ChangePp(p);
                var other=p==Mine?Rival:Mine;
                fx.RivalChange=ChangePp(other);fx.RivalSlot=other.Index;
            }
            fx.PreviousLoss=fx.Total;
            if(p.Id==3300 && Field is 4 or 15)p.CrystalExcited=true;
            if(ladder && Carries(p,3699))WheelRoundStart(p);
            fx.Previous=fx.LastActiveRound==State.Round?fx.LastActive:0; fx.Peak=fx.Total=fx.LastHit=0;
            fx.PreviousMartialPriority=fx.Previous>0?fx.LastMartialPriority:0;
            fx.Ladder.Visit.DragonIncoming=0;
        }
        // A round-opening effect (e.g. inverted healing) can KO a lead after
        // both decisions. Resolve the round without spending either command.
        bool openingKo=Mine.Died || Rival.Died;
        var a = openingKo?0:Choose(true,mine);
        var b = openingKo?0:Choose(false,rival);
        // A newly issued ID can arrive ahead of the installed catalog. Even its
        // priority is unknown. Keep its matrix cell but do not assume a pass.
        if(a>0 && catalog.Skill((uint)a)==null || b>0 && catalog.Skill((uint)b)==null)
        {
            Unresolved=true;
            log?.Add($"资料未到，无法判定先手 {a}/{b}");
            return true;
        }
        for(int side=0;side<2;side++)
        {
            var pet=Lead(side==0);
            ref var fx=ref Fx(pet);
            fx.Hurt=fx.EnemyHit=false;
            fx.NightKing.Hurt=false;
            fx.BurnTicked=false;
            fx.Lucifer.ActedFirst=false;
            fx.HadShield=pet.Shield>0;
            fx.Ladder.Visit.SeaPp=Has(pet,3044)?TotalPp(pet)-PpOf(pet,3044):0;
        }
        // Both slots are paid before either move resolves, even on a knockout.
        // Existing song and electron costs belong to the committed slot.
        // A mark acquired during the turn applies to the next selection.
        bool paidMine=CommitPp(Mine,a);
        bool paidRival=CommitPp(Rival,b);
        PrepareVeil(a,b);
        // 鬻财 covers the natural round, including a faster opponent's power hit.
        if(ladder)
        {
            if(Talent(Mine,121))Fx(Mine).Ladder.Visit.ChangeCast=a>0 && !Attack(a) && !Fx(Mine).Duel.Repeat;
            if(Talent(Rival,121))Fx(Rival).Ladder.Visit.ChangeCast=b>0 && !Attack(b) && !Fx(Rival).Duel.Repeat;
            if(Has(Mine,3901))Fx(Mine).Ladder.Visit.MilkChange=a>0 && !Attack(a) && !Fx(Mine).Duel.Repeat;
            if(Has(Rival,3901))Fx(Rival).Ladder.Visit.MilkChange=b>0 && !Attack(b) && !Fx(Rival).Duel.Repeat;
        }
        bool first = openingKo || First(a,b);
        if(line.RecordedAccuracy && log!=null && !openingKo)
            log.Add($"先手{Initiative(true,a)}/{Initiative(false,b)} 速度{Speed(Mine)}/{Speed(Rival)}");
        var waiting=Lead(!first);
        int queued=first?b:a;
        FirstSide=first?"Mine":"Rival";
        Fx(Mine).PriorityPenalty = Fx(Rival).PriorityPenalty = 0;
        if(Fx(Mine).BoostPriority>0) Fx(Mine).BoostPriority--;
        if(Fx(Rival).BoostPriority>0) Fx(Rival).BoostPriority--;
        if(!openingKo)Act(first, first ? a : b, first ? b : a, true, first?paidMine:paidRival);
        // 迷之旅途驱逐成功会打断已经提交的后手招。避匿仍在双方出招后结算。
        bool displaced=(first?a:b) is 1457 or HickorySpin && Fx(waiting).TargetExpelled && queued>0;
        if(queued!=0 && !displaced && waiting==Lead(!first))TryThaw(waiting,true);
        // 海市蜃楼只触发待结算的睡眠，不能把堇晶等技能已生效的沉睡改成一回合。
        if(mirage && (first?a:b)>0 && !Fx(Lead(first)).Skipped && Fx(Lead(!first)).ControlLeft==0 &&
           Lead(!first).Buffs.Exists(x=>x.Id==1) && !Lead(!first).Died)
            Fx(Lead(!first)).ControlLeft=1;
        measuredHit=0;
        // A live command stopped before execution is worth one denied action.
        // Do not count an already controlled enemy, a trade, or a free replacement.
        if(turn==1 && !Unresolved && !Lead(first).Died && Lead(!first).Died && (first?b:a)>0)
            openingDenial=first?100:-100;
        // A queued Veil exit is resolved after both actions, including the slower cast.
        var openingActor=Lead(first);
        Span<int> belchStages=stackalloc int[8];
        bool watchBelch=WatchDispelReply(openingActor,belchStages);
        if (!Unresolved && !Mine.Died && !Rival.Died && !displaced)
        {
            Act(!first,first?b:a,first?a:b,false,first?paidRival:paidMine);
            if(watchBelch)FinishDispelReply(openingActor,belchStages);
        }
        ScheduleDispelFollow(Mine,Rival);
        if(ladder && Lead(first).Died && !waiting.Died && waiting==Lead(!first))
        {
            Fx(waiting).LastCommittedBeforeSkip=queued;
            DeferMachineTails(ref Fx(waiting).Ladder.Visit.Machines,State.Round);
        }
        ScheduleDispelFollow(Rival,Mine);
        FinishFallenTreatment(Lead(first),waiting);
        // Only the slower action is covered. Resolve transferred status before residual damage.
        if(ladder && Fx(Lead(first)).Ladder.Visit.FirstGuard)
        {
            Fx(Lead(first)).Ladder.Visit.FirstGuard=false;
            if(!Lead(first).Died)TransferStatus(Lead(first),Lead(!first));
        }
        if(Unresolved) return true;
        bool rivalActed=b>0 && !(displaced && first) && originalRival==Rival && !Fx(Rival).Skipped && !Rival.Died;
        for(int side=0;side<2;side++)
        {
            var p=Lead(side==0);
            ref var fx=ref Fx(p);
            if(p.Died && (fx.ControlLeft>0 || fx.Confused>0 || fx.Paralyzed || p.Buffs.Any(b=>b.Id is 1 or 2 or 4 or 8 or 11)))
                p.ControlledFaintRound=State.Round+1;
            if(!fx.Skipped) continue;
            if(!ladder)fx.Skipped=false;
            if(fx.ControlLeft>0 && (AuditFourStops || !p.Buffs.Exists(b=>b.Id==4)) && --fx.ControlLeft==0)
            {
                p.Buffs.RemoveAll(b=>HardControl.IsHard(b.Id));
                fx.DeepSleep=false;
            }
        }
        if(Fx(Mine).Transfer)FinishTransfer(Mine,Rival);
        if(Fx(Rival).Transfer)FinishTransfer(Rival,Mine);
        TickAilments(Mine); TickAilments(Rival);
        SalemRound(Mine,Rival); SalemRound(Rival,Mine);
        ProcessSong(Mine,Rival);ProcessSong(Rival,Mine);
        EndEagleRound(Mine,Rival);
        EndEagleRound(Rival,Mine);
        if(Mine.Id==3443) EndChaiKeRound(Mine,Rival);
        if(Rival.Id==3443) EndChaiKeRound(Rival,Mine);
        if(ladder)
        {
            WheelRoundEnd(Mine);
            WheelRoundEnd(Rival);
        }
        if(ladder)
            for(int i=0;i<2;i++)foreach(var member in Team(i==0))
            {
                LadderRound(member,i==0);Fx(member).Skipped=false;
            }
        JanEnd(Mine,Rival); JanEnd(Rival,Mine);
        WuEndRound(Mine,Rival,b);
        WuEndRound(Rival,Mine,a);
        JadeEndRound(Mine,Rival);
        JadeEndRound(Rival,Mine);
        JadeFaint(true);
        JadeFaint(false);
        FinishDuel();
        for(int side=0;side<2;side++)
        foreach (var pet in Team(side==0))
        {
            ref var fx=ref Fx(pet);
            if(pet.Died && fx.FaintedAt==0)
            {
                fx.FaintedAt=turn;
                HickoryFaint(pet);
            }
            if(pet.Died && pet.Buffs.Count>0)pet.Buffs.RemoveAll(b=>b.Id==10);
            if(fx.WeakTurns>0 && !fx.SelfWeak && (pet==Mine && Rival.Died || pet==Rival && Mine.Died))
                fx.WeakTurns=-1;
            fx.BreathRedirect=false;
            fx.BlockHealing=fx.HalfHeal=fx.Reflect=fx.WindDodge=fx.PowerBlock=fx.HuntDodge=false;
            if(fx.TigerArmor>0 && --fx.TigerArmor==0) pet.Shield=0;
            if(fx.Frenzy>0) fx.Frenzy--;
            EndLeagueRound(pet);
            FinishElectron(pet);
            if(fx.Lucifer.HealCut>0) fx.Lucifer.HealCut--;
            if(fx.NightKing.HealCut>0)fx.NightKing.HealCut--;
            fx.NightKing.ReplyHeal=false;
            // 束缚只在场上计时。场下等待与阵亡补位不会消耗剩余回合。
            if (pet==Lead(side==0) && fx.BoundTurns>0 && --fx.BoundTurns==0)
                pet.Buffs.RemoveAll(b=>b.Id==BindRules.Status);
            if(fx.StarLock!=0) TickStarLock(pet);
            else if(fx.Wu.LockRound!=uint.MaxValue && fx.LockAtStart>0 && pet.StageLockTurns==fx.LockAtStart) pet.StageLockTurns--;
            fx.LockAtStart=0;
            // Poison healing lasts one natural round, including end-of-turn
            // healing. A skipped action also spends the window.
            // Clear even on reserves, before next round's pre-action healing.
            fx.Reverse=false;
            fx.Duel.Reverse=fx.NextReverse?1:0;
            fx.NextReverse=fx.UncertainReverse=false;
            fx.SeaDefense=false;
            fx.TurnRate=1;
            fx.Hickory.ReverseDrops=false;
            fx.ReverseIncoming=0;
            if(fx.RevealReverse>0)fx.RevealReverse--;
        }
        PrepareControl(Mine);
        PrepareControl(Rival);
        State.Round++;
        State.RivalHistory = rivalActed && originalRival == Rival && !Rival.Died
            ? State.RivalHistory.Observe(State.Round,Rival,Rival.Index,(uint)b,missed:rivalMissed) : default;
        return true;
    }

    // Count denied actions, including a command already selected but not yet executed.
    // Repeated hits cannot restart an uninterrupted control window.
    private void Stop(SpiritState target,byte status,bool deepSleep=false)
    {
        ref var fx=ref Fx(target);
        if(fx.ControlLeft>0 || target.Died || JadeImmune(target,status) || WuStatusImmune(target,status) || JanImmune(target,status) || InterceptStatus(target,status)) return;
        if(status==4 && Element(target,6) || TryTransferFallenAilment(target,status,deepSleep))return;
        fx.ControlLeft=AuditFourStops?HardControl.Duration:HardControl.Window(status);
        fx.DeepSleep=status==1 && deepSleep;
        target.Buffs.Add(new BuffInfo(status,1,0));
    }

    private void ProtectTeamFromExpulsion(bool mine)
    {
        foreach(var ally in Team(mine)) ally.ImmuneExpel=true;
    }

    private bool CommitPp(SpiritState p,int id)
    {
        if(id<=0)return false;
        ref var fx=ref Fx(p);
        if(fx.Duel.Repeat || fx.Ladder.Visit.SecondStrike ||
           id==3464 && p.Eagle?.Continuing(State.Round)==true ||
           fx.Ladder.Visit.CompelLeft>0 && fx.Ladder.Visit.Compelled==id)return false;
        int slot=Array.IndexOf(p.SkillIds,(ushort)id);
        if(id==2690)fx.Ladder.Visit.RuinPp=p.KnownPpAt(slot)??0;
        int extra=JanNormalCost(p)+(fx.Electron>0?1:0);
        // 雕龙按提交前的储能判档，常规出招不减层，存在额耗时只降一层。
        if(id==3748)
        {
            fx.Charge=p.KnownPpAt(slot)??0;
            fx.ChargeExtra=extra>0;
        }
        Change(p,slot,-1-extra,ownUse:true);
        return true;
    }

    private void MistAction(SpiritState pet,string side)
    {
        if(Field!=VioletRules.Mist || Fx(pet).Confused>0 || pet.Buffs.Exists(b=>b.Id==7) ||
            !ArenaRoll(pet,80,RollKind.Mist) || RejectStatus(pet,7))return;
        Fx(pet).Confused=1;
        pet.Buffs.Add(new BuffInfo(7,1,0));
        log?.Add(side+"迷雾混乱");
    }

    private void Act(bool mine,int id,int opponent,bool first,bool paid)
    {
        var actor=Lead(mine);
        ResolveAction(mine,id,opponent,first,paid);
        // 223359 R34、36、38–41：云涛晓雾在凯瑞尔行动后结算，先补盾、吸取，再轮到对手。
        // 已换下或被驱逐时不把带出效果转给新上场宠物。
        if(ladder && !Unresolved && actor==Lead(mine) && Fx(actor).Ladder.Visit.DawnMistTurns>0)
            DawnMist(actor,Lead(!mine));
    }

    private void ResolveAction(bool mine,int id,int opponent,bool first,bool paid)
    {
        string side = mine ? "我" : "敌";
        var p = Lead(mine);
        var target = Lead(!mine);
        ref var fx=ref Fx(p);
        // 第二个完整回合后的到期轮，龙王行动前仍可反弹先手和随招的威力段。
        if(fx.Ladder.Visit.DragonArmorRound is >0 and var armorRound && State.Round>armorRound)
            fx.Ladder.Visit.DragonReflectSpent=true;
        if (fx.ControlLeft>0 || id==0)
        {
            fx.Skipped=true;
            fx.Duel.Repeat=false;
            if(fx.Locked>0) fx.Locked--;
            log?.Add(side+(fx.ControlLeft>0?$"硬控停动（含本轮余{fx.ControlLeft}）":"停动"));
            SnowFollow(p,target);
            SalemFollow(p,target);
            DispelFollow(p,target,0);
            JadeFollow(p,target,id,opponent,first);
            if(ladder && fx.RepeatId==3667 && fx.RepeatLeft>0 && !target.Died)
                LadderFollow(p,target,first,opponent);
            return;
        }
        if (id < 0)
        {
            RememberCharmSwitch(target,p,-id,State.Round+1);
            Switch(mine,-id,voluntary:true);
            var incoming=Lead(mine);
            if(first && Talent(incoming,31) && !Carries(incoming,1571))
                Fx(incoming).Ladder.Visit.MachineGuard=incoming.ImmuneDebuff=true;
            // 20:39 R27 主动换入武圣时已出现混乱，补位和驱逐不走此分支。
            MistAction(Lead(mine),side);
            if(ladder && Talent(Lead(mine),27))MirrorGain(Lead(mine),30);
            log?.Add(side+"换"+(-id));
            if(Field is 14 or 16 or 19)ActionField(Lead(mine),target);
            return;
        }
        if (fx.Paralyzed && line.Paralyzed?.Contains(turn) == true)
        { fx.Skipped=true; log?.Add(side+"麻醉停动"); fx.Paralyzed = false; return; }
        fx.Paralyzed = false;
        bool delayedHeal=fx.MistHeal;
        fx.MistHeal=false;
        ref var weak=ref Fx(target);
        int priorWeak=weak.WeakTurns;
        int priorRate=weak.WeakDamagePercent;
        var move = catalog.Skill((uint)id)!;
        int slot = Array.IndexOf(p.SkillIds,(ushort)id);
        bool eagleFollow=id==3464 && p.Eagle?.Continuing(State.Round)==true;
        bool activeCast=!fx.Duel.Repeat && !eagleFollow && !fx.Ladder.Visit.SecondStrike;
        // 只能自动带出的回合也积蓄游灵；诱导仍执行主动招，不产生蓄力。
        if(!activeCast && Talent(p,104))fx.Ladder.Visit.Empower=true;
        int salemFieldBefore=Field;
        int oathAttack=p.Stages[0],oathMagic=p.Stages[2];
        bool oathGift=first && (fx.Oath.GiftRound==JanNormalRound || weak.Oath.GiftRound==JanNormalRound);
        // Roll for each acting pet using the field at its action, before a move replaces it.
        // 丹成的盾到自身行动时才移除。后手时仍能挡先手连段。
        if(activeCast && fx.CloudShield>0 && --fx.CloudShield==0)p.Shield=0;
        if(activeCast)MistAction(p,side);
        bool cry=activeCast && target.Eagle?.CryThrough>State.Round;
        bool dreamCost=activeCast && fx.Ladder.Visit.DreamCost>0 && fx.Ladder.Visit.DreamCostAfter<=State.Round;
        int cost = cry || fx.Extra > 0 || fx.Ladder.Visit.PhotoCost || dreamCost ||
            fx.ExtraFloor > 0 && fx.Electron == 0 ? 1 : 0;
        if (fx.ExtraFloor > 0) fx.ExtraFloor--;
        if(!Shared(id) && VeilRules.MechanicalPower(move) && Has(p,3817)) cost++;
        if(activeCast && Field==4 && !Element(p,4) && !AdviceControl.Immune(p,2,Field) &&
            !LadderImmuneWithoutCost(p,2))OtherPp(p,0,-1);
        if(ladder && activeCast)
        {
            if(id==3016 && fx.Previous==3016)cost+=fx.Ladder.Visit.ScreenCasts;
            if(fx.Ladder.Visit.DragonCost>0 && move.Property!=15)cost++;
            if(fx.Ladder.Visit.RockThrough>State.Round && move.Property!=13)cost++;
            if(fx.Ladder.Visit.HarvestCost)cost++;
            if(fx.Ladder.Visit.Mask>0)cost++;
            if((fx.Ladder.Royal==Field || Fx(target).Ladder.Royal==Field) &&
               (Field==23 && move.Property!=19 || Field==1 && move.Property is not (2 or 19)))cost++;
            if(fx.Ladder.FireCost>0 && move.Property!=2)cost++;
            cost+=WheelCost(p,target);
            WheelBeforeCast(p,target,id,opponent);
        }
        if(id==2690 && !paid)fx.Ladder.Visit.RuinPp=p.KnownPpAt(slot)??0;
        if(id==3748)fx.Charge=Math.Max(0,(paid?fx.Charge:p.KnownPpAt(slot)??0)-
            (cost>0 || paid && fx.ChargeExtra?1:0));
        if(activeCast && paid && cost>0)Change(p,slot,-cost,ownUse:true);
        if (fx.Extra > 0) fx.Extra--;
        if (dreamCost) fx.Ladder.Visit.DreamCost--;
        p.ExtraPp = fx.Extra > 0 || fx.Electron > 0 || fx.ExtraFloor > 0 || fx.JanNormal.ExtraCost ||
            fx.Ladder.Visit.PhotoCost || fx.Ladder.Visit.DreamCost>0 || ladder && WheelCost(p,target)>0;
        fx.Dodge = fx.ColdSongDodge = false;
        if(id!=2637) fx.TailBonus=0;
        fx.LastSkill = id;
        if(activeCast)
        {
            // Convert on the next action. Recasting the guard cleanses instead.
            if(id!=3259 && Has(p,3259) && Negative(p)>0)
            {
                int bad=Negative(p);
                for(int i=0;i<p.Stages.Length;i++)if(p.Stages[i]<0)p.Stages[i]=0;
                Up(p,0,bad);
            }
            if(id==1762) fx.CharmReplacement=0;
            CancelRecast(ref fx,id);
            fx.Lucifer.ActedFirst=first;
            if(fx.Lucifer.DelayRound!=State.Round)fx.Lucifer.Delay=false;
            fx.LastActive=id;
            if(fx.LastActiveRound==State.Round)fx.LastCommittedBeforeSkip=0;
            if(Talent(p,44) || Carries(p,2965))fx.LastMartialPriority=fx.SelectedMartialPriority;
            fx.LastActiveRound=State.Round+1;
            if(ladder)BeginLadder(p,target,move,first,slot);
            BeginLeagueCast(p,move,slot);
            BeginDragonflyStorage(p,move,slot);
            SalemBeginPower(p,move);
            HickoryBegin(p,move);
            if(move.DamageType is 1 or 2 && !Carries(p,3910) && (mine?line.CriticalMine:line.CriticalRival)?.Contains(turn)==true && !JanStoneCriticalBlocked(p) && !WuSuppressChanceCritical())
                fx.Critical=true;
        }
        var rule = BattleAccuracy.Rule(move,p,target,Field,State,catalog,first:first,afterCost:true);
        if(activeCast && fx.JanNormal.Parry==1 && Attack(id))fx.Critical=true;
        // 底力看本回合出手前是否受伤。对手先开防控时，后手仍可必中、必暴。
        if(id==1266)
        {
            rule=fx.Hurt ? HitRule.Normal : HitRule.Guaranteed;
            fx.Critical |= !fx.Hurt;
        }
        bool windField=id==3747 && rule==HitRule.Guaranteed;
        if(id==2831) rule=fx.Flight>=3?HitRule.Guaranteed:HitRule.Normal;
        if (id==3908 && Fx(target).Duel.Marked) rule=HitRule.Guaranteed;
        if(id is 2636 or 2637 or 3412) rule=HitRule.Normal;
        if(id is 3671 or 3672) rule=LuciferRules.Accuracy(id,fx.Lucifer.Fallen,fx.Lucifer.Star);
        if(id==2636 && fx.Marks>0 || move.DamageType==3 && Has(p,3069))
            rule=HitRule.Guaranteed;
        if(ladder)rule=LadderAccuracy(p,target,id,first,rule);
        rule=WuAccuracy(p,target,move,opponent,activeCast,rule);
        rule=JanNormalAccuracy(p,target,move,opponent,first,rule);
        rule=JanMachineAccuracy(p,id,rule);
        rule=NightAccuracy(p,target,id,rule);
        if(JanStoneGuaranteed(p,target,id) || ArsenalGuaranteed(p,id))rule=HitRule.Guaranteed;
        bool dodge = (JanStoneDodge(target) || WillWuDodge(target) || Fx(target).Dodge || Fx(target).WindDodge || Fx(target).HuntDodge) && id is not (2397 or 3650 or 3670);
        if(ladder)dodge|=weak.Ladder.Visit.EvadeLeft>0 && weak.Ladder.Visit.Evade==id ||
            fx.Ladder.Visit.BlindLeft is >0 and <4 && fx.Ladder.Visit.Blind==id;
        if(ladder && fx.Ladder.Visit.Uses>0 && fx.Ladder.Visit.Blocked==id){dodge=true;fx.Ladder.Visit.Uses--;}
        if(ladder && fx.Ladder.BladeSeals!=0 && ConsumeBlade(ref fx.Ladder,slot))dodge=true;
        if(ladder && fx.Ladder.Visit.BlindChanges>0 && move.DamageType==3){dodge=true;fx.Ladder.Visit.BlindChanges--;}
        if(ladder && weak.Ladder.Visit.NoCrit>0)fx.Critical=false;
        if(ladder && weak.Ladder.Visit.Shelter && BattleMatchup.Relation(move.Property,catalog.Spirit(target.Id),Field,false)>0)dodge=true;
        if(ladder && activeCast && fx.Ladder.Visit.Mode==1)fx.Critical=id==2365;
        bool forcedMiss = (mine ? line.MissMine : line.MissRival)?.Contains(turn) == true;
        // 化境 eliminates ordinary accuracy rolls, but an explicit forced dodge still wins.
        bool perfect=Field==11 && Element(p,7);
        bool miss = activeCast && NightBlind(p,id) || JanNormalForceMiss(p,id,rule) || !BattleAccuracy.Lands(rule,false,dodge && !(rule == HitRule.Conditional && line.ThroughDodge?.Contains(id) == true),forcedMiss && !perfect);
        if(id==1786 && Element(target,14))miss=true;
        if(id is 1426 or 3228 && State.CombatType==2)miss=true;
        if(!miss && !perfect && rule!=HitRule.Guaranteed)
        {
            int accuracy=BattleMatchup.FieldAccuracy(Field,move.Property,id==591?80:100);
            if(!line.RecordedAccuracy && accuracy<100)
                miss=id==591?!RollActive(p,accuracy/5):!ArenaRoll(p,accuracy,RollKind.Accuracy);
        }
        if (dodge && !miss) log?.Add(rule == HitRule.Guaranteed ? "必中穿闪" : "按指定穿闪假设");
        if(!miss && activeCast && weak.Ladder.Visit.HuntTrap){OtherPp(p,0,-1);OtherPp(target,2970,1);}
        if (!mine) rivalMissed = miss;
        log?.Add(side + move.Name + (miss ? "未中" : ""));
        // Save the existing objects before a cast can replace or remove them.
        static bool Ticks(GuardState g,int move) => g.Active && !g.Permanent &&
            (g.SkillId!=move || move==2858) && g.SkillId is not (3647 or 1952 or 1955 or 3463 or 3817 or 3907 or DispelBelch or 3309);
        GuardState? single=null;
        List<GuardState>? extra=null;
        // 砚海只有首次命中新目标才刷新防控，同一目标继续倒数。
        int refreshing=id==3746 && (miss || (fx.SeaTargets & (1<<target.Index))!=0) ? -1 : id;
        if(p.GuardEffects.Count==0)
        {
            if(Ticks(p.Guard,refreshing)) single=p.Guard;
        }
        else foreach(var g in p.GuardEffects.Values)
        {
            if(!Ticks(g,refreshing)) continue;
            if(single==null) single=g;
            else (extra??=[]).Add(g);
        }
        if (miss && BattleAccuracy.Lands(rule,true,dodge,forcedMiss)) log?.Add("必中附效仍结算");
        if (fx.Ink && move.DamageType is 1 or 2)
        {
            fx.Ink = false;
            fx.NeutralAttack = true;
            if (target.ImmuneDebuff)
            {
                p.Stages[2] = 1;
                if (Array.IndexOf(p.SkillIds,(ushort)2592) is >= 0 and var brush) Change(p,brush,1);
            }
            else target.Stages[3] = -2;
        }
        if(id==3747 && windField && !miss) Summon(18,3);
        Fx(target).ArmorHit=false;
        if(activeCast && !miss && move.DamageType==3 && Talent(p,52) && fx.JanStone.HuntUnlocked)
            target.Shield=0;
        BeginWuCast(p,target,move,activeCast,miss);
        int swordReward=0;
        if(activeCast && p.Id==3333 && Talent(p,111) && move.DamageType is 1 or 2)
        {
            swordReward=fx.JanNormal.SwordReward;
            fx.JanNormal.SwordReward=0;
            fx.JanNormal.SwordEffective=(swordReward&1)!=0;
        }
        if(p.Id==3400 && activeCast && first && !miss && Attack(id) && Has(p,3890))
            p.Stages[0]=Math.Max(1,p.Stages[0]);
        BeginChaiKeExpression(p,move,mine,activeCast,miss);
        bool starFollow=activeCast && fx.StarFollowRound==State.Round;
        if(activeCast)fx.StarFollowRound=null;
        // Select once, before 星瀚 or 存储 can refill the empty change slot.
        bool trick=activeCast && move.DamageType is 1 or 2 && (id==3653 || Has(p,3653));
        bool emptyChange=trick && DragonflyRules.EmptyChange(p,catalog);
        fx.TrickPierce=emptyChange && target.Stages[3]>=0;
        if(emptyChange && !fx.TrickPierce)
            for(int i=0;i<p.SkillIds.Length;i++)
                if(catalog.Skill(p.SkillIds[i])?.DamageType is 1 or 2) Change(p,i,1);
        fx.NightKing.ActivePower=p.Id==NightKing && activeCast && !miss && move.DamageType is 1 or 2;
        BeginSalemMelody(p,activeCast,first,miss);
        int yakOpeningRage=fx.Yak.Rage;
        if(activeCast && YakBlood(p) && move.DamageType is 1 or 2 &&
            (miss || id is not (YakChase or YakHorn)))BeginYak(p);
        // 混乱龙息只改变本回合后手主动技能的作用目标。消耗、血脉和自动续段仍按原对位。
        bool redirected=fx.BreathRedirect && !first && activeCast && id!=1878 &&
            (move.DamageType is 1 or 2 || move.AttackType==2 || id is 405 or 429 or 437 or 1181 or 1442);
        var recipient=redirected?p:target;
        if(redirected)log?.Add("混乱龙息反弹后手技能");
        if (id is 1952 or 1953 or 1954 or 1955 or 1429) LunaMove(p,recipient,mine,move,miss);
        else if (id is >=3694 and <=3698 or 3194) ResolveWuMove(p,recipient,move,opponent,first,miss);
        else if (JadeMove(p,recipient,move,opponent,first,activeCast,miss)) { }
        else if (Shared(id)) SharedMove(mine,p,recipient,move,opponent,first,miss);
        else
        {
            fx.FellToIceCounter=false;
            Resolve(mine,p,recipient,move,opponent,first,miss);
            if(Unresolved) return;
            if (Field==13 && Element(p,16)) Heal(p,80,beforeFaint:fx.FellToIceCounter);
            fx.FellToIceCounter=false;
        }
        FinishSalemMelody(p,slot);
        if(activeCast)FinishDispelCast(p,id);
        fx.NightKing.ActivePower=false;
        // 2027-01-01 14:09 R1: recoil took Xiaobei to zero, then the talent healed 60 before the reply.
        if(activeCast && Talent(p,11)) Heal(p,60,beforeFaint:fx.PlannerRecoil);
        fx.PlannerRecoil=false;
        if(activeCast && id!=1952 && !p.Died && FixedDamageForecast.Protected(p,1952))
            Shield(p,150,ShieldMode.Replace);
        if(activeCast)FinishDragonflyStorage(p);
        if(Fx(p).ChaiKe.Expression!=ChaiKeExpression.None) FinishChaiKeExpression(p,target,id);
        fx.TrickPierce=false;
        if(trick && !emptyChange && !miss && !p.Died && !target.Died)
            Damage(target,DragonflyRules.TrickHit(target.MaxHp-target.Hp));
        // 光风的追伤属于当次光系技能，游灵保命保护到这段结束。
        if(activeCast && Talent(p,132) && fx.Ladder.Visit.Extra && move.Property==18 && !miss)
            Damage(target,15*Attributes(p));
        fx.Ladder.Visit.YoulingSaved=weak.Ladder.Visit.YoulingSaved=false;
        FinishWuCast(p,target);
        // Multi-hit casts react once, after shared duel resolution writes back both pets' PP.
        if(activeCast && Fx(target).ArmorHit && !target.Died && !p.Died)
            TigerRetaliation(target,p);
        if (activeCast && Array.IndexOf(p.SkillIds,(ushort)1952) is >=0 and var lunar)
        {
            if (id==1952 || p.KnownPpAt(lunar)>0) fx.MoonCharge=0;
            else if (++fx.MoonCharge>=3) { Change(p,lunar,1); fx.MoonCharge=0; log?.Add("三动回圆月"); }
        }
        fx.JanNormal.SwordEffective=false;
        if((swordReward&2)!=0)Slot(target,weak.LastActive,-2);
        if(activeCast && BloodRules.HasAwakenedTalent(p,114))
            FinishPainting(mine,p,target,move);
        if(activeCast && BloodRules.HasAwakenedTalent(p,120) && !p.Died)
            FinishVeil(mine,p,move,slot);
        if (fx.PierceTurns>0)
        {
            if (fx.Pierced==id && move.DamageType is not (1 or 2)) Change(p,slot,-1);
            fx.PierceTurns--;
        }
        if (priorWeak>0 && priorWeak==weak.WeakTurns && priorRate==weak.WeakDamagePercent &&
            !(id==2675 && fx.Ladder.Ash>0) &&
            !((id is 1426 or 1437 or 1438 or 1762 or 1455 or 1252 || id==1674 && Field==13) && !miss) && --weak.WeakTurns==0) weak.WeakDamagePercent=100;
        if(fx.DrainChange && move.DamageType==3) {Slot(p,id,-1);fx.DrainChange=false;}
        if(delayedHeal && id!=2345) Heal(p,p.MaxHp*35/100);
        if(!p.Died && !target.Died && fx.SoulBlade>0 && id!=2322) SoulBlade(mine,p,target);
        if(!p.Died && !target.Died && fx.EyeTurns>0 && id!=2482) DarkEye(mine,p,target,opponent,true);
        if(activeCast && !p.Died && BloodRules.HasAwakenedTalent(p,26) && Negative(p)==0)
            Up(p,0,-1);
        JanMachineFinish(p,target,activeCast);
        if(activeCast)
        {
            FinishYak(p,target,move,yakOpeningRage);
            JanNormalAfterCast(p,target,move,opponent,first,miss);
            JanStoneFinishMove(p,target,move,miss);
            if(id is >=2343 and <=2346)fx.JanStone.EntranceGuard=false;
            ArsenalAfter(p,target);
            if(p.Id==3300)CrystalCastEnd(p,target,move,opponent);
            if(p.Id==3400 || target.Id==3400)
                OathAfterCast(p,target,move,opponent,oathGift,oathAttack,oathMagic);
        }
        if(activeCast)ActionField(p,target);
        if(activeCast)SalemFinishCast(p,move,salemFieldBefore);
        if(activeCast)HickoryFinish(p,target,move);
        bool defeatedBeforeFollow=target.Died;
        if(ladder && activeCast)LadderCastEnd(p,target,move,first,opponent);
        if(ladder && activeCast)WheelAfterCast(p,target,move);
        EndAction(mine,p,target,move,first,miss);
        JadeAfterCast(p,target,id,activeCast);
        JanNormalFollow(p,target,opponent,first);
        JadeFollow(p,target,id,opponent,first);
        if(activeCast)SalemFollow(p,target);
        if(activeCast)DispelFollow(p,target,id);
        if(starFollow && !p.Died)
        {
            // An active KO leaves no recipient. The next lead can take the pending hit.
            if(target.Died)fx.StarFollowRound=State.Round+1;
            else StarFollow(mine,p,target);
        }
        if(fx.Ladder.Visit.MilkLock>0)ReleaseMilkLock(p);
        // 诅咒按对手完成主动招结算。后续独立追伤可能击倒被瘴雾保到 1 血的目标。
        if(activeCast && target==Lead(!mine))AfterEnemyCast(target);
        if(target.Died && target.Buffs.Count>0)target.Buffs.RemoveAll(b=>b.Id==10);
        if(activeCast && fx.Lucifer.LureLeft>0 && id!=3670 && !p.Died && !target.Died)
            ContinueLure(mine,p,target,opponent);
        EndWuDamageSequence(p,target);
        if(activeCast && !p.Died)WuAction(p);
        EndLeagueCast(p,target,move,first);
        // 曙光按行动结束时的天气结算。招内强化参与本次伤害，不能留给下次行动。
        if(activeCast && Field==22 && !p.Died && !Element(p,18) && Clear(p,force:true,both:true))
            log?.Add(side+"曙光重置正负面强化");
        if(cry && move.DamageType is 1 or 2 && !p.Died) Damage(p,60);
        if(activeCast && !p.Died && p.Id==2544 && BloodRules.HasAwakenedTalent(p,14))
            Shield(p,p.MaxHp/4,ShieldMode.Stack,p.MaxHp/2);
        fx.NeutralAttack = false;
        // 只有寒音的闪避被威力招穿过时回补其他技能。天机洞破等也会设置 Dodge。
        if (!miss && move.DamageType is 1 or 2 && Fx(target).ColdSongDodge && !target.Died)
            OtherPp(target,2398,1);
        if (activeCast && fx.Mark && !target.Died && !RejectStatus(target,7))
        { Fx(target).Confused = 1; log?.Add("标记使对方混乱"); }
        for(int k=0;k<2;k++)
        {
            var pet=k==0?p:target;
            const string key = "timed-target/crystal_electron";
            if (Fx(pet).Electron == 0) pet.TalentDisplayMarks.Remove(key);
            else pet.TalentDisplayMarks[key] = new TalentDisplayMark("crystal_electron","电子","1",false,
                Fx(pet).PersistentElectron?"电子1层·换下失效":$"电子1层·剩{Fx(pet).Electron}回合");
        }
        bool expired=false;
        if(single!=null)
        for(int k=0;k<1+(extra?.Count??0);k++)
        {
            var guard=k==0?single:extra![k-1];
            if(guard.SkillId==2635 && guard.Turns==1 && target.TalentLevel>0 && target.TalentId>0)
                Shield(p,300);
            // R40/58/60/61：抓拍或茄子续段击倒对手，没有结算既有摄影防控的计时段。
            // 20:39 R33、44、49 武圣与石王击倒目标时，原有防控也未倒数。
            // 204024 R4、7、16：主动击倒时后续防控不倒数。平波续段击倒时，
            // 飞龙激濑已先结算，排在平波之后的浮影撷秀没有结算。
            bool craneInterrupted=target.Died && (guard.SkillId==3497 ||
                guard.SkillId==3495 && defeatedBeforeFollow);
            // 18:18 R9 电戟击倒后两道防控都没有触发计时段，R10 回执仍保留。
            if(target.Died && guard.SkillId is 3383 or 3387)continue;
            if (guard.Turns > 0 && !craneInterrupted && !(p.Died && guard.SkillId==3997) &&
                !(target.Died && guard.SkillId is 3650 or 3744 or 3746 or 2343 or 3132 or 3133 or 1524 or 3112 or 1861 or 3276 or SalemGuard) &&
                !(target.Died && guard.SkillId is 1838 or 3694 or 2829 or 1648 or 2910 or 3968 or 3969 or 3970)) guard.Turns--;
            expired|=guard.SkillId==2345 && !guard.Active;
            if(guard.SkillId==1568 && !guard.Active)p.Stages[4]=0;
            if(guard.SkillId==3694 && !guard.Active)ReleasePersonalExpulsionGuard(p);
            if(guard.SkillId==1437 && !guard.Active)p.Shield=0;
            if(guard.SkillId==2855 && !guard.Active)
                p.ImmuneDebuff=JanNormalKeepsDebuffImmunity(p) || Fx(p).Ladder.Visit.NoDrop>0;
            if(guard.SkillId==1434 && !guard.Active && Has(p,1437))p.ImmuneDebuff=false;
            if(guard.SkillId==3133 && !guard.Active && !JanNormalKeepsDebuffImmunity(p))
            {
                p.ImmuneDebuff=false;
                if(Has(p,3132))p.ImmuneStatus=SuoRules.Controls;
            }
        }
        if(expired && (p.ImmuneStatus & 32768)==0)
            p.ImmuneStatus=(ushort)(p.ImmuneStatus & ~137);
        if (single!=null && !p.Guards.Any(g => g.Active && g.SkillId!=3387))
        {
            bool deerSpirit=Talent(p,36) && Fx(p).Ladder.Spirit;
            p.FieldStatusKnown=deerSpirit;
            p.ImmuneStatus=deerSpirit?(ushort)32768:(ushort)0;
            // 防控到期不能清掉魔能初现的被动免负或扬灵独立的免负回合。
            p.ImmuneDebuff=JanNormalKeepsDebuffImmunity(p) || Fx(p).Ladder.Visit.NoDrop>0 ||
                Carries(p,3910) && Fx(p).Ladder.Energy>0;
        }
    }

    private void Change(SpiritState p, int slot, int delta,bool recycle=false,bool ownUse=false)
    {
        if(!ownUse && !recycle && (JanNormalPpProtected(p,p.SkillIds[slot]) || delta<0 && p.SkillIds[slot]==2647))return;
        if(p.SkillIds[slot] is 3642 or 1434 or 1568 or 2690 or 2104 && !ownUse)return;
        if(delta>0 && p.SkillIds[slot]==3807 && !recycle)return;
        if(delta>0 && p.SkillIds[slot]==2647 && !recycle)return;
        if(p.SkillIds[slot]==HickoryGuard && !ownUse)return;
        if (p.SkillIds[slot] == 0 || delta>0 && p.SkillIds[slot]==2123) return;
        int pp = p.KnownPpAt(slot) ?? throw new InvalidOperationException("无法推算未知 PP");
        int maximum = catalog.Skill(p.SkillIds[slot])?.PpMax ?? pp;
        int next=Math.Clamp(pp+delta,0,maximum);
        if(measuring!=null && !ownUse && (p==Mine || p==Rival))
        {
            var measure=ReadingFor(p);
            if(next<pp)measure.Deleted[slot]+=pp-next;
            if(next>pp)measure.Recovered[slot]+=next-pp;
        }
        if(next<pp && !ownUse) TrackDragonflyPpDeletion(p,slot);
        if(next==0) Fx(p).Supplied&=~(1<<slot);
        p.SetKnownPp(slot,(byte)next);
    }

    private static bool Refundable(int id)=>id is not (1434 or 3240 or 1604 or 1760 or 1838 or 1839 or 2104 or 2331 or 2352 or 2647 or 2682 or 2690 or 3383 or 3387 or HickoryGuard or 3642 or 3748 or 3807);

    private void OtherPp(SpiritState p, int except, int amount)
    {
        for (int i=0;i<4;i++) if (p.SkillIds[i] != except && (amount<0 ? !PpImmunity.Contains(p.SkillIds[i]) : Refundable(p.SkillIds[i]))) Change(p,i,amount);
    }
}

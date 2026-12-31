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
        internal JadeState Jade;
        internal WuState Wu;
        internal JanNormalState JanNormal;
        internal JanMachineState JanMachine;
        internal JanStoneState JanStone;
        internal ArsenalState Arsenal;
        internal int MatrixLeft, CrystalHits;
        internal bool PersistentElectron;
        internal LadderState Ladder;
        internal DragonflyStorage Storage;
        internal ChaiKeState ChaiKe;
        internal uint? StarFollowRound;
        internal int StarLock;
        internal bool TrickPierce;
        internal int RevealReverse;
        internal int WeakTurns, WeakDamagePercent = 100, BoundTurns, ReverseIncoming;
        internal bool SelfWeak;
        internal bool HadShield, Dodge, Reverse, Mark, MatrixUsed, FullSoul, Hurt, Paralyzed, Ink, NeutralAttack;
        internal DuelPet Duel;
        internal uint LastVeilExit;
        internal int LastActive, LockAtStart, Toxic, AlternateMark;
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
        internal bool PowerBlock, HuntDodge, TargetExpelled;
        internal int ControlLeft, FaintedAt;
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
                ControlLeft=HardControl.Active(p)?HardControl.Duration:0,
                Painted=p.TalentDisplayMarks.Values.Any(m=>m.Key=="morpheus_color" && m.Count!="?"),
                Sketch=p.TalentDisplayMarks.Values.Any(m=>m.Key=="morpheus_sketch"),
                Entered=p==Mine || p==Rival, Extra = p.ExtraPp && mark == null ? 1 : 0, Electron = duration,
                MatrixUsed = p.Id == 3300 && p.Stages[1] > 0 && p.Stages[3] > 0 };
        }
        plans = CompileMoves();
        RestoreEvents(State.SimHistory);
        InitializeLucifer();
        InitializeLadder();
        foreach(var lead in new[]{Mine,Rival})
            if(HardControl.PendingSleep(State,lead))Fx(lead).ControlLeft=0;
        if(Mine.Eagle?.CryThrough>State.Round) Fx(Rival).Extra=0;
        if(Rival.Eagle?.CryThrough>State.Round) Fx(Mine).Extra=0;
        foreach(var pet in State.MySpirits.Concat(State.RivalSpirits))
        {
            ref var f=ref Fx(pet);
            if(pet.Guards.Any(g=>g.SkillId==2373 && g.Permanent)) f.Enraged=true;
            if(f.RepeatId==1330 && pet.Guards.FirstOrDefault(g=>g.SkillId==1330 && !g.CountdownUnknown) is {} shield)
                f.RepeatLeft=Math.Clamp(shield.Turns-1,0,1);
        }
        CalibrateVeil();
        ReadEvidence(State.SimHistory);
        InitializeWu();
        JanEnter(Mine,true); JanEnter(Rival,true);
        Fx(Rival).ExtraFloor = rivalExtraActions ?? 0;
        Fx(Rival).Dodge = priorColdHit || State.RivalHistory.Current(State.Round, Rival).ColdHit;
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
        ladder=source.ladder;
        AppliedPartial=source.AppliedPartial;
        plainRaceWins=source.plainRaceWins;plainRaceLosses=source.plainRaceLosses;
        turn = source.turn;
        ExpelRoll = source.ExpelRoll;
        SkillRoll = source.SkillRoll;
        PowerDraw = source.PowerDraw;
        openingDenial=source.openingDenial;
        rivalMissed = source.rivalMissed;
    }

    // Scratch frames only ever belong to one root and one search worker.
    internal void ResetSearchFrame(BattleSimulation source)
    {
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
        for(int i=0;i<src.MySpirits.Count;i++) State.MySpirits[i].ResetSearchPet(src.MySpirits[i]);
        for(int i=0;i<src.RivalSpirits.Count;i++) State.RivalSpirits[i].ResetSearchPet(src.RivalSpirits[i]);
    }

    internal BattleSimulation Fork() => new(this);

    private int? ForcedAction(bool mine,SpiritState active)
    {
        if(turn==0 && line.RecordedAccuracy && (mine?line.MineFollowOnly:line.RivalFollowOnly))return 0;
        if (Lead(!mine).Died || Fx(active).Locked>0 || Fx(active).ControlLeft>0) return 0;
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
            Fx(p).Locked, Fx(p).ControlLeft, Fx(p).Dodge, p.Guards.Where(g => g.Active).Select(g => g.Turns).ToArray(),
            p.SkillIds.Select(id => (int)id).ToArray(), Math.Max(Fx(p).ExtraFloor,Math.Max(Fx(p).Extra,Fx(p).Electron)), Fx(p).Mark, Fx(p).Confused > 0);
    }

    private int Choose(bool mine, int id)
    {
        var p = Lead(mine);
        if(turn==1 && id==0 && line.RecordedAccuracy && (mine?line.MineFollowOnly:line.RivalFollowOnly))return 0;
        if (p.Died) throw new InvalidOperationException("前台已阵亡，请先补位");
        if (Fx(p).Locked > 0 || Fx(p).ControlLeft>0) return 0;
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
        if ((line.ReplayFirst??State.ForcedMineFirst) is bool forced) return forced;
        int EffectiveSpeed(SpiritState pet)
        {
            int panel = Speed(pet);
            if(panel<=0) throw new InvalidOperationException("同先手时没有速度数据");
            return BattlePetSpeeds.Effective(pet,panel).Low;
        }
        if(ladder && a>0 && b>0)
        {
            int delta=catalog.Skill((uint)a)!.Speed-catalog.Skill((uint)b)!.Speed;
            if(delta==-1 && a!=3491 && Fx(Mine).RepeatId==3491 && Fx(Mine).RepeatLeft>0)return true;
            if(delta==1 && b!=3491 && Fx(Rival).RepeatId==3491 && Fx(Rival).RepeatLeft>0)return false;
        }
        int diff = Initiative(true,a) - Initiative(false,b);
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
            Health(true)==0 || Health(false)==0);
    }

    internal bool Advance(int mine,int rival)
    {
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
            if (replaceMine) { Switch(true,-mine); log?.Add($"我补位{-mine}"); }
            if (replaceRival) { Switch(false,-rival); log?.Add($"敌补位{-rival}"); }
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
            fx.LockAtStart=p.StageLockTurns;
            if(Has(p,3463)) HarpyEagleRules.BeginRound(p);
            if(Has(p,1437))Shield(p,300,ShieldMode.Replace);
            if(fx.CloudShield>0 && --fx.CloudShield==0) p.Shield=0;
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
        }
        var a = Choose(true,mine);
        var b = Choose(false,rival);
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
            fx.Hurt=fx.EnemyHit=fx.Reverse=false;
            fx.BurnTicked=false;
            fx.Lucifer.ActedFirst=false;
            fx.HadShield=pet.Shield>0;
            fx.Ladder.Visit.SeaPp=Has(pet,3044)?TotalPp(pet)-PpOf(pet,3044):0;
        }
        // Both slots are paid before either move resolves, even on a knockout.
        // Only the extra costs depend on actually getting to act.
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
        bool first = First(a,b);
        var waiting=Lead(!first);
        int queued=first?b:a;
        FirstSide=first?"Mine":"Rival";
        Fx(Mine).PriorityPenalty = Fx(Rival).PriorityPenalty = 0;
        if(Fx(Mine).BoostPriority>0) Fx(Mine).BoostPriority--;
        if(Fx(Rival).BoostPriority>0) Fx(Rival).BoostPriority--;
        Act(first, first ? a : b, first ? b : a, true, first?paidMine:paidRival);
        // 迷之旅途驱逐成功会打断已经提交的后手招。避匿仍在双方出招后结算。
        bool displaced=(first?a:b)==1457 && Fx(waiting).TargetExpelled && queued>0;
        if(mirage && (first?a:b)>0 && !Fx(Lead(first)).Skipped &&
           Lead(!first).Buffs.Exists(x=>x.Id==1) && !Lead(!first).Died)
            Fx(Lead(!first)).ControlLeft=1;
        measuredHit=0;
        // A live command stopped before execution is worth one denied action.
        // Do not count an already controlled enemy, a trade, or a free replacement.
        if(turn==1 && !Unresolved && !Lead(first).Died && Lead(!first).Died && (first?b:a)>0)
            openingDenial=first?100:-100;
        // A queued Veil exit is resolved after both actions, including the slower cast.
        if (!Unresolved && !Mine.Died && !Rival.Died && !displaced)
            Act(!first,first?b:a,first?a:b,false,first?paidRival:paidMine);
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
            if(fx.ControlLeft>0 && --fx.ControlLeft==0) p.Buffs.RemoveAll(b=>HardControl.IsHard(b.Id));
        }
        if(Fx(Mine).Transfer)FinishTransfer(Mine,Rival);
        if(Fx(Rival).Transfer)FinishTransfer(Rival,Mine);
        TickAilments(Mine); TickAilments(Rival);
        ProcessSong(Mine,Rival);ProcessSong(Rival,Mine);
        EndEagleRound(Mine,Rival);
        EndEagleRound(Rival,Mine);
        if(Mine.Id==3443) EndChaiKeRound(Mine,Rival);
        if(Rival.Id==3443) EndChaiKeRound(Rival,Mine);
        if(ladder)
        {
            if(!Mine.Died && Fx(Mine).Ladder.Visit.DawnMistTurns>0)DawnMist(Mine,Rival);
            if(!Rival.Died && Fx(Rival).Ladder.Visit.DawnMistTurns>0)DawnMist(Rival,Mine);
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
            if(pet.Died && fx.FaintedAt==0) fx.FaintedAt=turn;
            if(pet.Died && pet.Buffs.Count>0)pet.Buffs.RemoveAll(b=>b.Id==10);
            if(fx.WeakTurns>0 && !fx.SelfWeak && (pet==Mine && Rival.Died || pet==Rival && Mine.Died))
                fx.WeakTurns=-1;
            fx.BlockHealing=fx.HalfHeal=fx.Reflect=fx.WindDodge=fx.PowerBlock=fx.HuntDodge=false;
            if(fx.TigerArmor>0 && --fx.TigerArmor==0) pet.Shield=0;
            if(fx.Frenzy>0) fx.Frenzy--;
            EndLeagueRound(pet);
            if(fx.Lucifer.HealCut>0) fx.Lucifer.HealCut--;
            // 束缚只在场上计时。场下等待与阵亡补位不会消耗剩余回合。
            if (pet==Lead(side==0) && fx.BoundTurns>0 && --fx.BoundTurns==0)
                pet.Buffs.RemoveAll(b=>b.Id==BindRules.Status);
            if(fx.StarLock!=0) TickStarLock(pet);
            else if(fx.LockAtStart>0 && pet.StageLockTurns==fx.LockAtStart) pet.StageLockTurns--;
            fx.LockAtStart=0;
            // Poison healing lasts one natural round, including end-of-turn
            // healing. A skipped action also spends the window.
            fx.Duel.Reverse=fx.NextReverse?1:0;
            fx.NextReverse=fx.UncertainReverse=false;
            fx.SeaDefense=false;
            fx.TurnRate=1;
            fx.ReverseIncoming=0;
            if(fx.RevealReverse>0)fx.RevealReverse--;
        }
        State.Round++;
        State.RivalHistory = rivalActed && originalRival == Rival && !Rival.Died
            ? State.RivalHistory.Observe(State.Round,Rival,Rival.Index,(uint)b,missed:rivalMissed) : default;
        return true;
    }

    // Count denied actions, including a command already selected but not yet executed.
    // Repeated hits cannot restart an uninterrupted control window.
    private void Stop(SpiritState target,byte status)
    {
        ref var fx=ref Fx(target);
        if(fx.ControlLeft>0 || target.Died || JadeImmune(target,status) || WuStatusImmune(target,status) || JanImmune(target,status) || InterceptStatus(target,status)) return;
        if(TryTransferFallenAilment(target,status))return;
        fx.ControlLeft=HardControl.Duration;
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
        if(id==3748)fx.Charge=p.KnownPpAt(slot)??0;
        Change(p,slot,-1,ownUse:true);
        return true;
    }

    private void Act(bool mine,int id,int opponent,bool first,bool paid)
    {
        string side = mine ? "我" : "敌";
        var p = Lead(mine);
        var target = Lead(!mine);
        ref var fx=ref Fx(p);
        if (fx.ControlLeft>0 || id==0)
        {
            fx.Skipped=true;
            fx.Duel.Repeat=false;
            if(fx.Locked>0) fx.Locked--;
            log?.Add(side+(fx.ControlLeft>0?$"硬控停动（含本轮余{fx.ControlLeft}）":"停动"));
            SnowFollow(p,target);
            JadeFollow(p,target,id,opponent,first);
            if(ladder && fx.RepeatId==3667 && fx.RepeatLeft>0 && !target.Died)
                LadderFollow(p,target,first,opponent);
            return;
        }
        if (id < 0)
        {
            RememberCharmSwitch(target,p,-id,State.Round+1);
            Switch(mine,-id,voluntary:true);
            if(ladder && Talent(Lead(mine),27))MirrorGain(Lead(mine),30);
            log?.Add(side+"换"+(-id));
            if(Field is 14 or 19)ActionField(Lead(mine),target);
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
        // Roll for each acting pet using the field at its action, before a move replaces it.
        if(activeCast && Field==VioletRules.Mist && fx.Confused==0 && ArenaRoll(p,80) && !RejectStatus(p,7))
        {
            fx.Confused=1;
            log?.Add(side+"迷雾混乱");
        }
        bool cry=activeCast && target.Eagle?.CryThrough>State.Round;
        int cost = (cry || fx.Extra > 0 || fx.ExtraFloor > 0 && fx.Electron == 0 ? 1 : 0) + (fx.Electron > 0 ? 1 : 0);
        if (fx.ExtraFloor > 0) fx.ExtraFloor--;
        if(id==3748)fx.Charge=Math.Max(0,(paid?fx.Charge:p.KnownPpAt(slot)??0)-(cost>0?1:0));
        if(!Shared(id) && VeilRules.MechanicalPower(move) && Has(p,3817)) cost++;
        if(activeCast && Field==4 && !Element(p,4) && !AdviceControl.Immune(p,2,Field) &&
            !LadderImmuneWithoutCost(p,2))OtherPp(p,0,-1);
        if(ladder && activeCast)
        {
            if(id==3016 && fx.Previous==3016)cost+=fx.Ladder.Visit.ScreenCasts;
            if(fx.Ladder.Visit.DragonCost>0 && move.Property!=15)cost++;
            if(fx.Ladder.Visit.RockCost>0 && move.Property!=13)cost++;
            if(fx.Ladder.Visit.HarvestCost)cost++;
            if(fx.Ladder.Visit.Mask>0)cost++;
            if((fx.Ladder.Royal==Field || Fx(target).Ladder.Royal==Field) &&
               (Field==23 && move.Property!=19 || Field==1 && move.Property is not (2 or 19)))cost++;
            if(fx.Ladder.FireCost>0 && move.Property!=2)cost++;
            cost+=WheelCost(p,target);
            WheelBeforeCast(p,target,id,opponent);
        }
        if(id==2690 && !paid)fx.Ladder.Visit.RuinPp=p.KnownPpAt(slot)??0;
        cost+=JanNormalCost(p);
        if(activeCast && paid && cost>0)Change(p,slot,-cost,ownUse:true);
        if (fx.Extra > 0) fx.Extra--;
        if (fx.Electron > 0 && !fx.PersistentElectron) fx.Electron--;
        p.ExtraPp = fx.Extra > 0 || fx.Electron > 0 || fx.ExtraFloor > 0 || fx.JanNormal.ExtraCost;
        fx.Dodge = false;
        if(id!=2637) fx.TailBonus=0;
        fx.LastSkill = id;
        if(activeCast)
        {
            if(id==1762) fx.CharmReplacement=0;
            CancelRecast(ref fx,id);
            fx.Lucifer.ActedFirst=first;
            if(fx.Lucifer.DelayRound!=State.Round)fx.Lucifer.Delay=false;
            fx.LastActive=id;
            fx.LastActiveRound=State.Round+1;
            if(ladder)BeginLadder(p,target,move,first,slot);
            BeginLeagueCast(p,move,slot);
            BeginDragonflyStorage(p,move,slot);
            if(move.DamageType is 1 or 2 && !Carries(p,3910) && (mine?line.CriticalMine:line.CriticalRival)?.Contains(turn)==true && !JanStoneCriticalBlocked(p) && !WuSuppressChanceCritical())
                fx.Critical=true;
        }
        var rule = BattleAccuracy.Rule(move,p,target,Field,State,catalog,first:first,afterCost:true);
        bool windField=id==3747 && rule==HitRule.Guaranteed;
        if(id==2831) rule=fx.Flight>=3?HitRule.Guaranteed:HitRule.Normal;
        if (id==3908 && Fx(target).Duel.Marked) rule=HitRule.Guaranteed;
        if(id is 2636 or 2637 or 3412) rule=HitRule.Normal;
        if(id is 3671 or 3672) rule=LuciferRules.Accuracy(id,fx.Lucifer.Fallen,fx.Lucifer.Star);
        if(id==2636 && fx.Marks>0 || move.DamageType==3 && Has(p,3069))
            rule=HitRule.Guaranteed;
        if(ladder)rule=LadderAccuracy(p,target,id,first,rule);
        rule=WuAccuracy(p,target,move,opponent,activeCast,rule);
        fx.JanStone.MistDodge=false;
        rule=JanNormalAccuracy(p,target,move,opponent,first,rule);
        rule=JanMachineAccuracy(p,id,rule);
        if(JanStoneGuaranteed(p,target,id) || ArsenalGuaranteed(p,id))rule=HitRule.Guaranteed;
        bool dodge = (JanStoneDodge(target) || WillWuDodge(target) || Fx(target).Dodge || Fx(target).WindDodge || Fx(target).HuntDodge) && id is not (2397 or 3650 or 3670);
        if(ladder)dodge|=weak.Ladder.Visit.EvadeLeft>0 && weak.Ladder.Visit.Evade==id ||
            fx.Ladder.Visit.BlindLeft is >0 and <4 && fx.Ladder.Visit.Blind==id;
        if(ladder && fx.Ladder.Visit.Uses>0 && fx.Ladder.Visit.Blocked==id){dodge=true;fx.Ladder.Visit.Uses--;}
        if(ladder && fx.Ladder.Visit.BlindChanges>0 && move.DamageType==3){dodge=true;fx.Ladder.Visit.BlindChanges--;}
        if(ladder && weak.Ladder.Visit.NoCrit>0)fx.Critical=false;
        if(ladder && weak.Ladder.Visit.Shelter && BattleMatchup.Relation(move.Property,catalog.Spirit(target.Id),Field,false)>0)dodge=true;
        if(ladder && activeCast && fx.Ladder.Visit.Mode==1)fx.Critical=id==2365;
        bool forcedMiss = (mine ? line.MissMine : line.MissRival)?.Contains(turn) == true;
        // 化境 eliminates ordinary accuracy rolls, but an explicit forced dodge still wins.
        bool perfect=Field==11 && Element(p,7);
        bool miss = JanNormalForceMiss(p,id) || !BattleAccuracy.Lands(rule,false,dodge && !(rule == HitRule.Conditional && line.ThroughDodge?.Contains(id) == true),forcedMiss && !perfect);
        if(id==1426 && State.CombatType==2)miss=true;
        if(!miss && !perfect && rule!=HitRule.Guaranteed)
        {
            int accuracy=BattleMatchup.FieldAccuracy(Field,move.Property,id==591?80:100);
            if(!line.RecordedAccuracy && accuracy<100)
                miss=id==591?!RollActive(p,accuracy/5):!ArenaRoll(p,accuracy);
        }
        if (dodge && !miss) log?.Add(rule == HitRule.Guaranteed ? "必中穿闪" : "按指定穿闪假设");
        if(!miss && activeCast && weak.Ladder.Visit.HuntTrap){OtherPp(p,0,-1);OtherPp(target,2970,1);}
        if (!mine) rivalMissed = miss;
        log?.Add(side + move.Name + (miss ? "未中" : ""));
        // Save the existing objects before a cast can replace or remove them.
        static bool Ticks(GuardState g,int move) => g.Active && !g.Permanent &&
            g.SkillId!=move && g.SkillId is not (3647 or 1952 or 1955 or 3463 or 3817 or 3907 or 3309 or 3694);
        GuardState? single=null;
        List<GuardState>? extra=null;
        if(p.GuardEffects.Count==0)
        {
            if(Ticks(p.Guard,id)) single=p.Guard;
        }
        else foreach(var g in p.GuardEffects.Values)
        {
            if(!Ticks(g,id)) continue;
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
        BeginWuCast(p,target,move,opponent,activeCast,miss);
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
        if (id is 1952 or 1953 or 1954 or 1955 or 1429) LunaMove(p,target,mine,move,miss);
        else if (id is >=3694 and <=3698 or 3194) ResolveWuMove(p,target,move,opponent,first,miss);
        else if (JadeMove(p,target,move,opponent,first,activeCast,miss)) { }
        else if (Shared(id)) SharedMove(mine,p,target,move,opponent,first,miss);
        else
        {
            fx.FellToIceCounter=false;
            Resolve(mine,p,target,move,opponent,first,miss);
            if(Unresolved) return;
            if (Field==13 && Element(p,16)) Heal(p,80,pendingMoon:fx.FellToIceCounter);
            fx.FellToIceCounter=false;
        }
        if(activeCast && id!=1952 && !p.Died && FixedDamageForecast.Protected(p,1952))
            Shield(p,150,ShieldMode.Replace);
        if(activeCast)FinishDragonflyStorage(p);
        if(Fx(p).ChaiKe.Expression!=ChaiKeExpression.None) FinishChaiKeExpression(p,target,id);
        fx.TrickPierce=false;
        if(trick && !emptyChange && !miss && !p.Died && !target.Died)
            Damage(target,DragonflyRules.TrickHit(target.MaxHp-target.Hp));
        fx.Ladder.Visit.YoulingSaved=weak.Ladder.Visit.YoulingSaved=false;
        // Multi-hit casts react once, after shared duel resolution writes back both pets' PP.
        if(activeCast && Fx(target).ArmorHit && !target.Died && !p.Died)
            TigerRetaliation(target,p);
        if (activeCast && Array.IndexOf(p.SkillIds,(ushort)1952) is >=0 and var lunar)
        {
            if (id==1952 || p.KnownPpAt(lunar)>0) fx.MoonCharge=0;
            else if (++fx.MoonCharge>=3) { Change(p,lunar,1); fx.MoonCharge=0; log?.Add("三动回圆月"); }
        }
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
            !((id is 1426 or 1437 or 1438 or 1762 or 1455 or 1252 || id==1674 && Field==13) && !miss) && --weak.WeakTurns==0) weak.WeakDamagePercent=100;
        if(fx.DrainChange && move.DamageType==3) {Slot(p,id,-1);fx.DrainChange=false;}
        if(delayedHeal) Heal(p,p.MaxHp*35/100);
        if(!p.Died && !target.Died && fx.SoulBlade>0 && id!=2322) SoulBlade(mine,p,target);
        if(!p.Died && !target.Died && fx.EyeTurns>0 && id!=2482) DarkEye(mine,p,target,opponent,true);
        if(activeCast && !p.Died && BloodRules.HasAwakenedTalent(p,26) && Negative(p)==0)
            Up(p,0,-1);
        if(ladder && activeCast && id!=1750 && Carries(p,1750) && fx.Ladder.BlessLeft>0)
            foreach(var q in Team(mine))if(--Fx(q).Ladder.BlessLeft==0)Fx(q).Ladder.Bless=0;
        JanMachineFinish(p,target,activeCast);
        if(activeCast)
        {
            JanNormalAfterCast(p,target,move,opponent,first,miss);
            JanStoneFinishMove(p,target,move,miss);
            ArsenalAfter(p,target);
            if(p.Id==3300)CrystalCastEnd(p,target,move,opponent);
        }
        if(activeCast)ActionField(p,target);
        if(ladder && activeCast)LadderCastEnd(p,target,move,first,opponent);
        if(ladder && activeCast)WheelAfterCast(p,target,move);
        EndAction(mine,p,target,move,first,miss);
        JadeAfterCast(p,target,id,activeCast);
        JanNormalFollow(p,target,opponent,first);
        JadeFollow(p,target,id,opponent,first);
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
        FinishWuCast(p,target,move,opponent,activeCast,miss);
        if(activeCast && !p.Died)WuAction(p);
        EndLeagueCast(p,target,move,first);
        // 曙光按行动结束时的天气结算。招内强化参与本次伤害，不能留给下次行动。
        if(activeCast && Field==22 && !p.Died && !Element(p,18) && Clear(p,force:true,both:true))
            log?.Add(side+"曙光重置正负面强化");
        if(cry && move.DamageType is 1 or 2 && !p.Died) Damage(p,60);
        if(activeCast && !p.Died && p.Id==2544 && BloodRules.HasAwakenedTalent(p,14))
            Shield(p,p.MaxHp/4,ShieldMode.Stack,p.MaxHp/2);
        fx.NeutralAttack = false;
        if (!miss && move.DamageType is 1 or 2 && Fx(target).Dodge && !target.Died)
            OtherPp(target,2398,1);
        if (activeCast && fx.Mark && !target.Died && !RejectStatus(target,7))
        { Fx(target).Confused = 1; log?.Add("标记使对方混乱"); }
        for(int k=0;k<2;k++)
        {
            var pet=k==0?p:target;
            const string key = "timed-target/crystal_electron";
            if (Fx(pet).Electron == 0) pet.TalentDisplayMarks.Remove(key);
            else pet.TalentDisplayMarks[key] = new TalentDisplayMark("crystal_electron","电子","1",false,$"电子1层·剩{Fx(pet).Electron}回合");
        }
        bool expired=false;
        if(single!=null)
        for(int k=0;k<1+(extra?.Count??0);k++)
        {
            var guard=k==0?single:extra![k-1];
            if(guard.SkillId==2635 && guard.Turns==1 && target.TalentLevel>0 && target.TalentId>0)
                Shield(p,300);
            if (guard.Turns > 0 && !(target.Died && guard.SkillId is 2829 or 1648 or 2910)) guard.Turns--;
            expired|=guard.SkillId==2345 && !guard.Active;
            if(guard.SkillId==1437 && !guard.Active)p.Shield=0;
            if(guard.SkillId==1434 && !guard.Active && Has(p,1437))p.ImmuneDebuff=false;
        }
        if(expired && (p.ImmuneStatus & 32768)==0)
            p.ImmuneStatus=(ushort)(p.ImmuneStatus & ~137);
        if (single!=null && !p.Guards.Any(g => g.Active))
        { p.FieldStatusKnown = false; p.ImmuneStatus = 0; p.ImmuneDebuff = false; }
    }

    private void Change(SpiritState p, int slot, int delta,bool recycle=false,bool ownUse=false)
    {
        if(!ownUse && !recycle && JanNormalPpProtected(p,p.SkillIds[slot]))return;
        if(p.SkillIds[slot] is 3642 or 1434 or 2690 or 2104 && !ownUse)return;
        if(delta>0 && p.SkillIds[slot]==3807 && !recycle)return;
        if (p.SkillIds[slot] == 0 || delta>0 && p.SkillIds[slot]==2123) return;
        int pp = p.KnownPpAt(slot) ?? throw new InvalidOperationException("无法推算未知 PP");
        int maximum = catalog.Skill(p.SkillIds[slot])?.PpMax ?? pp;
        int next=Math.Clamp(pp+delta,0,maximum);
        if(next<pp && !ownUse) TrackDragonflyPpDeletion(p,slot);
        if(next==0) Fx(p).Supplied&=~(1<<slot);
        p.SetKnownPp(slot,(byte)next);
    }

    private static bool Refundable(int id)=>id is not (1434 or 3240 or 1604 or 1760 or 1838 or 1839 or 2104 or 2331 or 2352 or 2682 or 2690 or 3383 or 3387 or 3642 or 3748 or 3807);

    private void OtherPp(SpiritState p, int except, int amount)
    {
        for (int i=0;i<4;i++) if (p.SkillIds[i] != except && (amount<0 ? !PpImmunity.Contains(p.SkillIds[i]) : Refundable(p.SkillIds[i]))) Change(p,i,amount);
    }
}

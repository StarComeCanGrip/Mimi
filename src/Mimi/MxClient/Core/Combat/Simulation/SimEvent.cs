using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

// Append-only per match. Snapshot copies can share the tail without copying every earlier board.
internal sealed class SimEvent(SimEvent? previous,bool mine,int actor,int target,int move,bool missed,bool follow=false,
    ClawTrigger claw=ClawTrigger.None,bool boss=false)
{
    internal ClawEffects Claws { get; } = move<0 ? (previous?.Claws??default).Exit(mine) :
        (previous?.Claws??default).Trigger(mine,claw,boss);
    internal SimEvent? Previous { get; } = previous;
    internal bool Mine { get; } = mine;
    internal int Actor { get; } = actor;
    internal int Target { get; } = target;
    // 花蕾滋养取出招时的存活名单。0 表示旧记录未提供，位0为已记录标志。
    internal int FlowerTargets {get;init;}
    internal int CoverAllies {get;init;}
    internal HpVar? QiRecovery {get;init;}
    internal int Move { get; } = move;
    internal bool Missed { get; } = missed;
    internal bool Follow { get; } = follow;
    // Follow 也用于存放被动伤害。只有实际出招才消耗铦钢刃的次数。
    internal bool PassiveEffect {get;init;}

    // 204024 R5/R10 平波鹤唳后手但未受伤，仍能提速并延长一回合。
    // 同回合的带出招也计入，不能仅用主动招先后或回合末血量判断。
    internal bool DamagedBeforeCast()
    {
        for (var e=Previous; e!=null && e.Round==Round; e=e.Previous)
        {
            if (e.Mine==Mine && e.Move<0 && -e.Move==Actor) break;
            if (e.Mine!=Mine && e.Target==Actor && (e.TargetLoss>0 || e.DirectHit>0 || e.TargetDamageHits>0))
                return true;
            if (e.Mine==Mine && e.Actor==Actor && e.ActorDamageHits>0) return true;
        }
        return false;
    }

    internal SimEvent? EarlierOpponentCast()
    {
        for(var e=Previous;e!=null && e.Round==Round;e=e.Previous)
            if(e.Mine!=Mine && !e.Follow && e.Move>0)
                return e.Actor==Target && e.Target==Actor?e:null;
        return null;
    }

    internal SimEvent? OpponentCast(SimEvent? history)
    {
        if (EarlierOpponentCast() is {} earlier) return earlier;
        for (var e=history; e!=null && e!=this; e=e.Previous)
            if (e.Round==Round && e.Mine!=Mine && !e.Follow && e.Move>0 && e.Actor==Target && e.Target==Actor)
                return e;
        return null;
    }

    // End-of-round observations, separate from skill and switch events. Only
    // a continuing status consumes another turn. Duplicate frames do not.
    internal byte Control {get;init;}
    internal uint Round {get;init;}
    internal DuelReading? Reading {get;init;}
    internal int DirectHit {get;init;}
    // 仅供结算后反推面板。只拆顺序明确、完整且没有击倒或复活的多段回执。
    internal int PanelHit {get;init;}
    internal static int PowerSegment(uint id,HpVar[]? hits)
    {
        if(hits is not {Length:>=2} || hits.Any(h=>h.HpV>=0 || h.HpLeft<=1 || h.HitTimes!=1))return 0;
        // 多段扣血完全相同常见于逐段限伤，不能据此确定攻击面板。
        if(id!=3633 && hits.All(h=>h.HpV==hits[0].HpV))return 0;
        return id switch
        {
            3812 or 3813 or 3913 or 3633 when hits.Length==2 => -hits[0].HpV,
            3642 when hits.Length<=3 => -hits[0].HpV,
            3814 when hits.Length<=3 => -hits[^1].HpV,
            3914 when hits.Length==2 => -hits[^1].HpV,
            _=>0
        };
    }
    internal int? NightPowerHpLeft {get;init;}
    // Multi-hit and critical damage matters to turn effects, but must not
    // enter the single-hit sample used to estimate offensive stats.
    internal int TargetLoss {get;init;}
    internal int? TargetDamageHits {get;init;}
    internal HpVar[]? MachineTargetChanges {get;init;}
    internal int? ActorDamageHits {get;init;}
    internal readonly record struct DragonSoulReceipt(int Attempts,int? Remaining);
    internal DragonSoulReceipt? TargetDragonSoul {get;init;}
    internal DragonSoulReceipt? ActorDragonSoul {get;init;}

    internal static DragonSoulReceipt? DragonSoulFromHp(uint skill,HpVar[]? changes,bool actor)
    {
        if(actor?skill!=1540:skill is not (3493 or 3496))return null;
        int? remaining=DragonSoulHeal(changes);
        if(remaining.HasValue)return new(0,remaining);
        return actor?null:new(skill==3493?2:1,null);
    }

    private static int? DragonSoulHeal(IEnumerable<HpVar>? changes) =>
        changes?.Where(h=>h.HpV is >=1 and <=4).Select(h=>(int?)h.HpV).Min();

    internal static DragonSoulReceipt? ReadDragonSoul(AttackResInfo attack,uint owner,int slot,
        SpiritState? dragon,bool actor,bool follow)
    {
        if(dragon is not {TalentId:44,TalentLevel:>0} || attack.IsMiss)return null;
        var changes=ExperienceAction.HpChanges(attack,owner,slot);
        var known=follow || actor?null:DragonSoulFromHp(attack.SkillId,changes,false);
        var affected=attack.AttackAffects.Where(h=>!h.IsPp && h.Id==owner && h.Index==slot).ToArray();
        var immune=affected.SelectMany(h=>h.ImmunityVars).Where(i=>i.TypeId is >=1 and <=13)
            .ToLookup(i=>(int)i.TypeId);
        var applied=affected.SelectMany(h=>h.BuffVars).Where(b=>b.BuffType==1 && b.Id is >=1 and <=13)
            .ToLookup(b=>(int)b.Id);
        int attempts=immune.Select(i=>i.Key).Union(applied.Select(b=>b.Key))
            .Sum(status=>Math.Max(immune[status].Count(),applied[status].Count()));
        return attempts>0?new(attempts,DragonSoulHeal(changes)??known?.Remaining):known;
    }
    internal bool WuThunderExecuted {get;init;}
    internal bool WuSurvivalObserved {get;init;}
    internal int? OpponentBenchHp {get;init;}
    internal int? ArrowPp {get;init;}
    internal int? PlasmaHeal {get;init;}
    internal int SkippedChoice {get;init;}
    internal uint? EntryRound {get;init;}
    internal int? AxePpBefore {get;init;}
    internal bool RaisedOffense {get;init;}
    internal bool HitReserve {get;init;}
    internal int HuntShieldLoss {get;init;}
    internal int OpeningFieldLeft {get;init;}
    internal int? RuinAtCast {get;init;}
    internal bool? BlessLocked {get;init;}
    internal bool? SalemTargetCharmed {get;init;}
    internal bool? SalemActorCharmed {get;init;}
    internal int? HickorySwitchPp {get;init;}
    internal int? HickoryEntryPp {get;init;}
    internal bool HickorySpinReset {get;init;}
    internal int HickoryPurifiedBench {get;init;}
    internal int MedeaDrainGain {get;init;}
    internal int YakRageGain {get;init;}
    internal string? YakBefore {get;init;}
    internal int? MedeaFarewellPp {get;init;} // 主动使用扣费后的余量
    internal int? MedeaFarewellHeal {get;init;}
    internal sealed record CastReceipt(int? TorrentHeal=null,bool MilkMark=false,bool MilkBonus=false,bool MilkLock=false,
        int RuinPp=0,bool BurnFailed=false,bool FullGuard=false,int LotusStages=0,bool WaveExtended=false,
        int? FlowerHpLeft=null,bool? MedeaPhysical=null);
    internal CastReceipt? Receipt {get;init;}
    internal static int? RuinPpAt(SpiritState? actor)
    {
        if(actor==null)return null;
        int slot=Array.IndexOf(actor.SkillIds,(ushort)2690);
        return slot<0?null:actor.KnownPpAt(slot);
    }
    internal static CastReceipt? ReadReceipt(AttackResInfo attack,uint owner,int slot,IEnumerable<AttackResInfo>? earlier=null,
        int openingPp=0,int afterPp=-1,int maxHp=0)
    {
        if(attack.SkillId==2646)
        {
            foreach(var hit in attack.AttackAffects)
                if(!hit.IsPp && hit.Id==attack.OffenseId && hit.Index==attack.OffenseIndex &&
                    hit.HpVar is {HpV:1 or -1} indication)return new(MedeaPhysical:indication.HpV==1);
            return null;
        }
        if(attack.SkillId==3492)
        {
            int? left=null;
            foreach(var hit in attack.AttackAffects)
                if(!hit.IsPp && hit.Id==owner && hit.Index==slot && hit.HpVar is {} hp &&
                    (hp.HpV!=0 || hp.HitTimes>0))left=hp.HpLeft;
            return left.HasValue?new(FlowerHpLeft:left):null;
        }
        if(!attack.IsMiss && attack.SkillId is 3617 or 3496)
        {
            foreach(var hit in attack.AttackAffects)
            {
                if(hit.IsPp || hit.Id!=attack.OffenseId || hit.Index!=attack.OffenseIndex)continue;
                if(attack.SkillId==3617 && hit.ProVars.Ma<0)return new(LotusStages:Math.Min(6,-hit.ProVars.Ma));
                if(attack.SkillId==3496 && hit.ProVars.Ve<=-2)return new(WaveExtended:true);
            }
            return null;
        }
        if(attack.SkillId==2690 && !attack.IsMiss && openingPp>0)
            return new(RuinPp:openingPp,BurnFailed:afterPp==0);
        if(attack.SkillId==2810 && maxHp>0 && !attack.IsMiss)
            foreach(var hit in attack.AttackAffects)
                if(!hit.IsPp && hit.Id==attack.OffenseId && hit.Index==attack.OffenseIndex && hit.HpVar.HpV>=maxHp)
                    return new(FullGuard:true);
        if(attack.IsMiss || attack.SkillId is not (3902 or 3903 or 3911))return null;
        if(attack.SkillId==3903)
        {
            // Include a faster move and the punch's own boost, never later actions.
            bool Raised(AttackResInfo action)
            {
                foreach(var hit in action.AttackAffects)
                {
                    if(hit.IsPp || !(hit.Id==owner && hit.Index==slot ||
                        hit.Id==attack.OffenseId && hit.Index==attack.OffenseIndex))continue;
                    var d=hit.ProVars;
                    if(d.Pa>0 || d.Pd>0 || d.Ma>0 || d.Md>0 || d.Ve>0 || d.Sp>0 || d.Dp>0 || d.Crit>0)return true;
                }
                return false;
            }
            if(Raised(attack))return new(MilkLock:true);
            if(earlier!=null)foreach(var prior in earlier)if(Raised(prior))return new(MilkLock:true);
            return null;
        }
        int given=0;
        bool mark=false,bonus=false;
        foreach(var h in attack.AttackAffects)
        {
            if(h.Id==owner && h.Index==slot)
            {
                if(h.IsPp)bonus=true;
                else if(h.HpVar is {HpV:>0} hp)given+=hp.HpV;
            }
            else if(!h.IsPp && h.Id==attack.OffenseId && h.Index==attack.OffenseIndex)
                mark|=h.HpVar is {HpV:>0};
            else if(!h.IsPp && h.HpVar is {} change)
                bonus|=h.Id==owner ? change.HpV<0 : change.HpV>0;
        }
        return attack.SkillId==3911?new(given):new(null,mark,bonus);
    }
    // HitTimes can combine several hits into one HP entry. Never multiply
    // the HP loss itself or include recovery, PP, or a different team slot.
    internal static int DamageHits(AttackResInfo attack,uint owner,int slot)
    {
        if(slot is <1 or >6)return 0;
        int count=0;
        foreach(var hit in attack.AttackAffects)
            if(!hit.IsPp && hit.Id==owner && hit.Index==slot && hit.HpVar is {} hp &&
               (hp.HpV<0 || hp.HpV==0 && hp.HitTimes>0 && attack.IsHurt && owner==attack.DefenseId))
                count+=Math.Max(1,(int)hp.HitTimes);
        return count;
    }
    internal static int TargetHpLoss(AttackResInfo attack,uint owner,int slot)
    {
        if(owner==attack.OffenseId || slot is <1 or >6)return 0;
        int loss=0;
        foreach(var hit in attack.AttackAffects)
            if(!hit.IsPp && hit.Id==owner && hit.Index==slot && hit.HpVar is {HpV:<0} hp)
                loss-=hp.HpV;
        return loss;
    }
    internal bool Critical {get;init;}
    internal bool BloodMoon {get;init;}
    internal int FieldBefore {get;init;}
    internal int RefreshedField {get;init;}
    internal int? AfterDeerMarker {get;init;}
    // 1月1日20:15 R9-20：满血时也广播实际层数，另有独立的血月+80。
    // 只认唯一的小额回血，不能把多段回血或血月计入白堕。
    internal int ObservedWhite {get;init;}
    internal int LionFallenMask {get;init;}
    internal static int WhiteFromHeal(AttackResInfo attack,SpiritState? actor)
    {
        if(actor is not {Id:3159,TalentId:76,MaxHp:>0} || attack.SkillType!=1)return 0;
        int stacks=0;
        foreach(var h in attack.AttackAffects)
        {
            if(h.IsPp || h.Id!=attack.OffenseId || h.Index!=actor.Index ||
                h.HpVar is not {HpV:>=1 and <=5} hp)continue;
            if(stacks!=0)return 0;
            stacks=(int)hp.HpV;
        }
        return stacks;
    }
    internal bool DeerRestored {get;init;}
    // Inspect the HP events on this cast, not the final lead after weather,
    // delayed damage or a forced switch has resolved.
    [Flags]
    internal enum HitFacts : byte
    {
        Observed=1, Knockout=2, BelowHalf=4, Rebirth=8, SoulRepeat=16,
        PandoraOpening=32, PandoraThird=64, FallenShadow=128
    }
    // The bloodline spends up to 40 HP per neighbour before the skill checks for HP > 1.
    internal static HitFacts PandoraFacts(int actor,bool blood,IEnumerable<(int Index,int Hp,bool Shadow)> party)
    {
        bool third=true,fallen=false;
        foreach(var q in party)
        {
            if(q.Index==actor)continue;
            if(Math.Abs(q.Index-actor)==1 && q.Hp>(blood?41:1))third=false;
            if(q.Hp==0 && q.Shadow)fallen=true;
        }
        return HitFacts.PandoraOpening | (third?HitFacts.PandoraThird:0) | (fallen?HitFacts.FallenShadow:0);
    }
    internal HitFacts Facts {get;init;}
    internal static HitFacts Inspect(AttackResInfo attack,SpiritState? target,uint owner)
    {
        if(target==null || target.MaxHp==0 || attack.OffenseId==owner)return 0;
        var facts=HitFacts.Observed;
        bool spared=false;
        foreach(var h in attack.AttackAffects)
        {
            if(h.IsPp || h.Id!=owner || h.Index!=target.Index || h.HpVar is not {} hp)continue;
            if(hp.HpV<0 && hp.HpLeft==0)facts|=HitFacts.Knockout;
            if(target.Id==3219 && target.TalentId==91 && target.TalentLevel>0 &&
                facts.HasFlag(HitFacts.Knockout) && hp.HpV>0 && hp.HpLeft>0)
                facts=(facts&~HitFacts.Knockout)|HitFacts.Rebirth;
            if(attack.SkillId==3641 && hp.HpV<=-200)facts|=HitFacts.SoulRepeat;
            if(target.TalentId==92 && hp.HpV<0 && 2*hp.HpLeft<target.MaxHp)facts|=HitFacts.BelowHalf;
            if(target.TalentId is 104 or 27)
            {
                if(hp.HpV<0 && hp.HpLeft==1)spared=true;
                if(spared && hp.HpV>0 && hp.HpLeft>1)facts|=HitFacts.Rebirth;
            }
            // 乐园 can amplify the displayed revival heal beyond the HP cap.
            if(hp.HpLeft==target.MaxHp && (target.TalentId==34 && hp.HpV==target.MaxHp ||
                target.TalentId==127 && hp.HpV>=target.MaxHp && System.Array.IndexOf(target.SkillIds,(ushort)3910)>=0))
                facts|=HitFacts.Rebirth;
        }
        return facts;
    }
    internal static bool DeerRecovery(AttackResInfo attack,SpiritState? target,uint owner,SpiritState? source=null)
    {
        if(target is not {Id:3018,MaxHp:>0} || attack.OffenseId==owner || attack.IsMiss)return false;
        int threshold=target.MaxHp*7/10;
        int? preventedAt=null;
        foreach(var h in attack.AttackAffects)
        {
            if(h.IsPp || h.Index!=target.Index || h.Id!=owner || h.HpVar is not {} hp)continue;
            if(hp.HpV>0)
            {
                if(hp.HpLeft==threshold)return true;
                // 223359 R26 宣叙凝华先出现0伤害，随后392→441。
                // 70%线458，缺66，减疗25%后只回49。须同段有保命记录。
                if(attack.SkillId==3814 && preventedAt is int prior && prior<threshold &&
                    hp.HpV==(threshold-prior)*3/4 && hp.HpLeft==prior+hp.HpV)return true;
                // A harvested target recovers 50 less. Require the prevented hit
                // and the matching heal in the same cast before spending its one revival.
                if(source is {TalentId:99 or 100,TalentLevel:>0} && hp.HpLeft==threshold-50 &&
                    preventedAt==hp.HpLeft-hp.HpV)return true;
            }
            preventedAt=hp.HpV==0 && hp.HpLeft>0?hp.HpLeft:null;
        }
        return false;
    }
    internal bool TargetBelowHalf {get;init;}
    internal bool DefeatedTarget {get;init;}
    internal bool EyeFailed {get;init;}
    internal bool EyeBlocked {get;init;}
    internal bool? GroupDrain {get;init;}
    internal bool ForcedExit {get;init;}
    internal bool VeilRefill {get;init;}
    internal bool CounterAfterDamage {get;init;}
    internal bool CounterUncertain {get;init;}
    internal GuardImpact? GuardImpact {get;init;}
    internal int Left {get;init;}

    internal static int CurrentUses(SimEvent? tail,bool mine,int slot,int skill)
    {
        int count=0;
        for(var e=tail;e!=null;e=e.Previous)
        {
            if(e.Mine!=mine) continue;
            if(e.Move<0) break;
            if(e.Actor==slot && e.Move==skill && !e.Follow && !e.Missed) count++;
        }
        return count;
    }

    // 预报从后向前读回放，匹配与 RememberCharmSwitch 相同的“幻魅到期清虚弱”顺序。
    private static bool AfterCharmSwitch(SimEvent cast)
    {
        if(cast.Round<=1) return false;
        int outgoing=0;
        for(var e=cast.Previous;e!=null && e.Round>=cast.Round-1;e=e.Previous)
        {
            if(e.Follow || e.Move==0)continue;
            if(e.Mine==cast.Mine)
                return outgoing!=0 && e.Actor==cast.Actor && e.Move==1762 && !e.Missed &&
                    e.Round==cast.Round-1 && e.Target==outgoing;
            if(e.Move<0)
            {
                if(outgoing!=0 || e.Round!=cast.Round-1 || e.ForcedExit || -e.Move!=cast.Target)return false;
                outgoing=e.Actor;
            }
        }
        return false;
    }

    // The latest successful application replaces the previous one. Count
    // the caster's later actions only up to its first exit. A target exit
    // always removes weakness, even if that same pet has already returned.
    internal static int PowerPercent(BattleState state,bool mine,SpiritState source)
    {
        int elapsed=0,opposingActions=0;
        for(var e=state.SimHistory;e!=null;e=e.Previous)
        {
            if(e.Move==0 || e.Follow) continue;
            if(e.Mine==mine)
            {
                if(e.Move<0) break;
                if(e.Move==1426 && !e.Missed && e.Actor==source.Index)return opposingActions<3?25:100;
                continue;
            }
            if(e.Move<0) { elapsed=0; continue; }
            if(!e.Missed && e.Target==source.Index)
            {
                if(e.Move==1438)
                {
                    if(AfterCharmSwitch(e) && PoisonQueenRules.AppliesTo(
                        (mine?state.RivalSpirits:state.MySpirits).Find(p=>p.Index==e.Actor)?.Id))return 100;
                    return elapsed<3?60:100;
                }
                if(e.Move==1426) return elapsed<3?25:100;
                if(e.Move==1437) return elapsed<2?75:100;
                if(e.Move==1252) return elapsed<2?50:100;
                if(e.Move==1674 && e.BloodMoon) return elapsed<4?70:100;
                if(e.Move==1455) return elapsed<3?75:100;
                if(e.Move==1762 && PoisonQueenRules.AppliesTo((mine?state.RivalSpirits:state.MySpirits).Find(p=>p.Index==e.Actor)?.Id))
                    return elapsed<1?34:100;
            }
            elapsed++;
            opposingActions++;
        }
        return 100;
    }

    internal static SimEvent? ObserveControl(SimEvent? tail,bool own,int slot,byte status,uint round,bool acted)
    {
        bool bound=status==BindRules.Status;
        if(!bound && !HardControl.IsHard(status)) return tail;
        // Binding counts rounds, even when the pet acted. Unlike a hard stop
        // the application round is the first of four, including a late hit.
        int left=bound?BindRules.Duration-1:status==4?1:HardControl.Duration-(acted?0:1);
        uint? departure=null;
        for(var e=tail;e!=null;e=e.Previous)
        {
            if(e.Mine!=own) continue;
            if(bound)
            {
                // 只在本轮换回时跨过场下间隔，其他阵位的束缚不参与倒计时。
                if(e.Move==-slot && e.Round==round)
                {
                    for(var prior=e.Previous;prior!=null;prior=prior.Previous)
                        if(prior.Mine==own && prior.Actor==slot && prior.Move<0)
                        {departure=prior.Round;break;}
                }
                if(e.Actor!=slot || e.Control!=status)continue;
                if(e.Round==round)return tail;
                if(e.Round+1==(departure??round))left=Math.Max(1,e.Left-1);
                break;
            }
            if(e.Move<0) break;
            if(e.Control==0 || e.Control==BindRules.Status) continue;
            if(e.Actor==slot && e.Control==status)
            {
                if(e.Round==round) return tail;
                if(e.Round+1==round && !acted) left=Math.Max(1,e.Left-1);
            }
            break;
        }
        return new SimEvent(tail,own,slot,0,0,false){Control=status,Round=round,Left=left};
    }

    internal static void Append(BattleState state,bool own,int slot,int move,bool miss=false,int target=0,bool follow=false,uint round=0,bool forced=false,bool counter=false,
        DuelReading? reading=null,int directHit=0,bool critical=false,ClawTrigger claw=ClawTrigger.None,bool? groupDrain=null,bool veilRefill=false,GuardImpact? guardImpact=null,bool deerRestored=false,int observedWhite=0,HitFacts facts=0,int refreshedField=0,int targetLoss=0,CastReceipt? receipt=null,int huntShieldLoss=0,
        int? targetDamageHits=null,int? actorDamageHits=null,int? axePpBefore=null,
        bool raisedOffense=false,bool hitReserve=false,bool? salemTargetCharmed=null,int? nightPowerHpLeft=null,
        int lionFallenMask=0,int? medeaFarewellHeal=null,int? medeaFarewellPp=null,
        DragonSoulReceipt? targetDragonSoul=null,DragonSoulReceipt? actorDragonSoul=null,
        int? arrowPp=null,int? plasmaHeal=null,int? bladeBench=null,int skippedChoice=0,bool passiveEffect=false,
        HpVar[]? machineTargetChanges=null,bool? salemActorCharmed=null,int panelHit=0,HpVar? qiRecovery=null)
    {
        if(target is <1 or >6) target=own?state.RivalActiveIndex:state.MyActiveIndex;
        if(slot is <1 or >6 || target is <1 or >6) return;
        int? bench=null;
        if(move==2639 && !follow && !miss)
        {
            bench=0;
            foreach(var q in own?state.RivalSpirits:state.MySpirits)
                if(q.Index!=target)bench+=q.Hp;
        }
        state.SimHistory=new(state.SimHistory,own,slot,target,move,miss,follow,claw,state.CombatType==2){Round=round,ForcedExit=forced,CounterAfterDamage=counter,Reading=reading,DirectHit=directHit,Critical=critical,GroupDrain=groupDrain,VeilRefill=veilRefill,GuardImpact=guardImpact,
            OpponentBenchHp=bladeBench??bench,ArrowPp=arrowPp,PlasmaHeal=plasmaHeal,SkippedChoice=skippedChoice,
            RuinAtCast=move==2675?BattleState.Find(own?state.MySpirits:state.RivalSpirits,slot)?.RuinQi:null,
            RaisedOffense=raisedOffense,HitReserve=hitReserve,NightPowerHpLeft=nightPowerHpLeft,
            LionFallenMask=lionFallenMask,
            PassiveEffect=passiveEffect,
            QiRecovery=qiRecovery,
            CoverAllies=move==1877 ? (own?state.MySpirits:state.RivalSpirits)
                .Aggregate(1,(mask,q)=>q.Died?mask:mask|(1<<q.Index)):0,
            FlowerTargets=!follow && BattleState.Find(own?state.MySpirits:state.RivalSpirits,slot) is
                {TalentId:99 or 100,TalentLevel:>0}
                ? (own?state.RivalSpirits:state.MySpirits).Aggregate(1,(mask,q)=>q.Died?mask:mask|(1<<q.Index)):0,
            MedeaFarewellHeal=medeaFarewellHeal,MedeaFarewellPp=medeaFarewellPp,
            SalemTargetCharmed=salemTargetCharmed,
            SalemActorCharmed=salemActorCharmed,
            PanelHit=panelHit,
            AxePpBefore=axePpBefore,
            EntryRound=move<0 && BattleState.Find(own?state.MySpirits:state.RivalSpirits,slot)?.Died==true
                ? state.Round : null,
            FieldBefore=reading?.Field??state.Weather.ActiveId,OpeningFieldLeft=reading?.FieldLeft??0,
            Facts=facts,RefreshedField=refreshedField,TargetLoss=targetLoss,Receipt=receipt,HuntShieldLoss=huntShieldLoss,
            TargetDamageHits=targetDamageHits,ActorDamageHits=actorDamageHits,
            MachineTargetChanges=machineTargetChanges,
            TargetDragonSoul=targetDragonSoul,ActorDragonSoul=actorDragonSoul,
            ObservedWhite=observedWhite,DeerRestored=deerRestored,TargetBelowHalf=BattleState.Find(own?state.RivalSpirits:state.MySpirits,target) is {} other && other.Hp*2<other.MaxHp,
            AfterDeerMarker=BattleState.Find(own?state.RivalSpirits:state.MySpirits,target)?.AuraHundreds,
            DefeatedTarget= BattleState.Find(own?state.RivalSpirits:state.MySpirits,target)?.Died==true,
            BloodMoon=move==1674 && state.Weather.ActiveId==13,
            EyeFailed=move==2482 && state.Weather.ActiveId!=13,
            EyeBlocked=move==2482 && BattleState.Find(own?state.RivalSpirits:state.MySpirits,target) is {} defender &&
                AdviceControl.Immune(defender,8,state.Weather.ActiveId)};
    }
}

internal sealed partial class BattleSimulation
{
    private void RestoreEvents(SimEvent? history)
    {
        RestoreMedeaHistory(history);
        foreach(ref var effect in effects.AsSpan())
        {
            effect.Arsenal=default;
            effect.Salem=default;
            effect.Dispel=default;
            effect.Duel.Marked=false;
        }
        // Live switch frames can clear the outgoing flag before the new lead's
        // immunity arrives. Count actions, not the number of snapshots.
        Span<int> guardLeft=stackalloc int[2];
        Span<int> caster=stackalloc int[2];
        Span<uint> earlHit=stackalloc uint[2];
        earlHit.Clear();
        guardLeft.Clear();
        caster.Clear();
        var stack=new Stack<SimEvent>();
        bool hasWuSheng = State.MySpirits.Any(p => p.Id == 3316) || State.RivalSpirits.Any(p => p.Id == 3316);
        for(var e=history;e!=null;e=e.Previous) stack.Push(e);
        RestoreHickoryHistory(stack);
        while(stack.TryPop(out var ev))
        {
            // Count one guard mark per round with observed damage. A miss or a
            // continuation does not restart the consecutive tail power bonus.
            int defend=ev.Mine?1:0;
            int loss=ev.TargetLoss>0?ev.TargetLoss:ev.DirectHit;
            if(loss>0 && ev.Round==State.Round && BattleState.Find(Team(!ev.Mine),ev.Target) is {} victimOfHit)
                Fx(victimOfHit).Total+=loss;
            if(loss>0 && guardLeft[defend]>0 && ev.Target==caster[defend] &&
                earlHit[defend]!=ev.Round && BattleState.Find(Team(!ev.Mine),ev.Target) is {} earl)
            {
                Fx(earl).Marks++;
                earlHit[defend]=ev.Round;
            }
            if(ev.VeilRefill && !ev.Follow) CountVeilExit(ev);
            if(ev.ForcedExit) RestoreVeilExit(ev);
            if(ev.Control==0)
            {
                if(!ev.Follow)
                {
                    int side=ev.Mine?0:1;
                    if(ev.Move==2635 && !ev.Missed)
                    {
                        caster[side]=ev.Actor;
                        guardLeft[side]=6;
                    }
                    else if(ev.Move<0)
                    {
                        if(guardLeft[side]>0 && ev.Actor==caster[side])
                            ProtectTeamFromExpulsion(ev.Mine);
                        guardLeft[side]=0;
                    }
                    else if(ev.Move>0 && guardLeft[side]>0)
                        guardLeft[side]=ev.Actor==caster[side]?guardLeft[side]-1:0;
                }
                Observe(ev);
                RestoreLeagueEvent(ev);
                RestoreJanNormalEvent(ev,history);
                RestoreOath(ev,history);
                RestoreSalem(ev,history);
                RestoreDispelEvent(ev,history);
                if(ev.Move==3647 && !ev.Follow && !ev.Missed)RestoreHunt(ev,history);
                if(ev.Move is 3309 or 3310 || ev.Move<0 || ev.DirectHit>0 || ev.TargetLoss>0)RestoreJade(ev);
                if (hasWuSheng) RestoreWu(ev,history);
                if(!ev.Follow && Team(ev.Mine).Find(p=>p.Index==ev.Actor) is {} actor)
                {
                    ref var star=ref Fx(actor);
                    bool sameStar=ev.Move==3655 && !ev.Missed && ev.Target>0 && star.Target==ev.Target;
                    bool postponed=ev.Move>0 && ev.Move!=3655 && star.StarFollowRound+1==ev.Round &&
                        (ev.Facts==0?ev.DefeatedTarget:(ev.Facts&SimEvent.HitFacts.Knockout)!=0);
                    star.StarFollowRound=sameStar || postponed ? ev.Round : null;
                    if(ev.Move==3655 && !ev.Missed)star.Target=ev.Target;
                    RestoreDragonflyStorage(actor,ev.Move);
                    ref var f=ref Fx(actor);
                    // 圆月佑空槽时每三次主动出招回补。只恢复进度，当前 PP 以快照为准。
                    if(ev.Move>0 && Array.IndexOf(actor.SkillIds,(ushort)1952) is >=0 and var lunar &&
                        actor.KnownPpAt(lunar)==0)
                        f.MoonCharge=ev.Move==1952 ? 0 : (f.MoonCharge+1)%3;
                    if(ev.Move!=2637) f.TailBonus=0;
                    else if(ev.Missed)f.Marks+=2;
                    else if(ev.DirectHit!=999 && BattleState.Find(Team(!ev.Mine),ev.Target) is {} victim)
                    {
                        int scale=Element(victim,7)||Element(victim,16)||Element(victim,17)?8:5;
                        f.TailBonus=f.LastActive==2637 && f.LastActiveRound+1==ev.Round
                            ?f.TailBonus+Math.Min(70,30+scale*f.Marks):0;
                        f.Marks++;
                    }
                    Fx(actor).LastActive=ev.Move>0 ? ev.Move : 0;
                    Fx(actor).LastActiveRound=ev.Round==0 ? State.Round : ev.Round;
                    // 只从主动施放恢复，续段和同轮补位不会重新计时。盾量沿用快照。
                    if(!ev.Missed && ev.Move is 1448 or 1734)
                    {
                        int age=(int)Math.Max(0L,(long)State.Round-Fx(actor).LastActiveRound);
                        if(ev.Move==1448) Fx(actor).Frenzy=Math.Max(0,2-age);
                        else Fx(actor).TigerArmor=Math.Max(0,1-age);
                    }
                }
                if(ev.CounterAfterDamage && ev.Round==State.Round && Lead(!ev.Mine).Index==ev.Target)
                {
                    ref var target=ref Fx(Lead(!ev.Mine));
                    target.UncertainReverse=ev.CounterUncertain;
                    target.Duel.Reverse=ev.CounterUncertain && ev.Mine ? 0 : 1;
                }
            }
            else if(ev.Control==BindRules.Status && BattleState.Find(Team(ev.Mine),ev.Actor) is {} boundPet &&
                BindRules.Active(boundPet) && (ev.Round==State.Round || boundPet!=Lead(ev.Mine)))
                Fx(boundPet).BoundTurns=ev.Left;
            else if(ev.Control!=BindRules.Status && ev.Round==State.Round && Lead(ev.Mine) is {} pet && pet.Index==ev.Actor &&
                pet.Buffs.Exists(b=>b.Id==ev.Control))
            {
                Fx(pet).ControlLeft=ev.Left;
                if(ev.Control==1)Fx(pet).DeepSleep=SleepSource(ev);
            }
        }
        FinishRestoreJanNormal();
    }

    // 录像里催眠与沉睡共用图标 1。沿连续受控记录找到首次施加的技能，
    // 不能把后来攻击睡眠目标的招式认成新来源。
    private bool SleepSource(SimEvent control)
    {
        uint start=control.Round;
        for(var e=control.Previous;e!=null && e.Round+1>=start;e=e.Previous)
        {
            if(e.Mine!=control.Mine || e.Actor!=control.Actor)continue;
            if(e.Control==1)start=e.Round;
            else if(e.Move<0)break;
        }
        for(var e=control.Previous;e!=null && e.Round>=start;e=e.Previous)
        {
            if(e.Round!=start || e.Mine==control.Mine || e.Target!=control.Actor || e.Move<=0)continue;
            if(!e.Missed && HardControl.DeepSleepMove(catalog.Skill((uint)e.Move)))return true;
            if(BattleState.Find(Team(e.Mine),e.Actor)?.Id==3233)return true;
        }
        return false;
    }

    // A living passive replacement after a Veil cast is evidence even when
    // the caster was immune to expulsion. Two swaps can describe one trigger.
    private void CountVeilExit(SimEvent cast)
    {
        var caster=Team(cast.Mine).Find(p=>p.Index==cast.Actor);
        if(caster==null || !BloodRules.HasAwakenedTalent(caster,120)) return;
        ref var fx=ref Fx(caster);
        if(fx.LastVeilExit==cast.Round) return;
        fx.LastVeilExit=cast.Round;
        fx.Duel.Exits=Math.Min(VeilRules.MaxExits,fx.Duel.Exits+1);
    }

    private void RestoreVeilExit(SimEvent exit)
    {
        SimEvent? candidate=null;
        for(var e=exit.Previous;e!=null && e.Round==exit.Round;e=e.Previous)
        {
            if(e.Move<=0 || e.Follow) continue;
            if(e.VeilRefill) return; // already counted from the PP transaction
            var caster=Team(e.Mine).Find(p=>p.Index==e.Actor);
            if(caster!=null && BloodRules.HasAwakenedTalent(caster,120))
                candidate??=e;
            else if(catalog.Skill((uint)e.Move)?.Description?.Contains("驱逐")==true || e.Move==1457)
                return;
        }
        // The slower move can be an ordinary attack between the trigger
        // and the end-of-turn exchange. It must not hide the earlier cast.
        if(candidate!=null) CountVeilExit(candidate);
    }

    private void Observe(SimEvent ev)
    {
        bool mine=ev.Mine,miss=ev.Missed,follow=ev.Follow;
        int slot=ev.Actor,target=ev.Target,id=ev.Move;
        var pet=Team(mine).Find(x=>x.Index==slot);
        var foe=Team(!mine).Find(x=>x.Index==target);
        if(pet==null || foe==null) return;
        ref var fx=ref Fx(pet);
        fx.Entered=true;
        if(id<=0)
        {
            if(id<0 && !ev.ForcedExit && !follow) RememberCharmSwitch(foe,pet,-id,ev.Round);
            fx.CharmReplacement=0;
            Weaken(pet,0,100);
            fx.Mark=false;
            if(Fx(foe).WeakTurns>0 && !Fx(foe).SelfWeak) Fx(foe).WeakTurns=-1;
            fx.Duel.Reverse=0;
            fx.UncertainReverse=false;
            fx.MistHeal=false;
            fx.SeaTargets=0;
            fx.SeaDrain=false;
            fx.Hunt=fx.Marks=fx.Storm=fx.LastSkill=fx.Duel.Uses=0;
            fx.SnowHitsLeft=0;
            fx.Frenzy=fx.TigerArmor=0;
            return;
        }
        if(id==3411 && !miss) fx.Marks=Math.Min(20,fx.Marks+1);
        if(follow) return;
        fx.MistHeal=id==2345;
        fx.LastSkill=id;
        if(id==1762) fx.CharmReplacement=0;
        if(Fx(foe).WeakTurns>0 && --Fx(foe).WeakTurns==0) Weaken(foe,0,100);
        // 折锐只有威力段受未命中影响。换下时由上面的通用虚弱逻辑结算。
        if(id==2675 && ev.RuinAtCast is >0 and var ash)
            Weaken(foe,1,100-Math.Min(40,ash*5));
        if(fx.Storm>0)
        {
            fx.Storm--;
            if(id!=3413 && fx.Marks>=2) fx.Marks=Math.Min(20,fx.Marks+1);
        }
        if(miss) return;
        switch(id)
        {
            case 1762 when PoisonQueenRules.AppliesTo(pet.Id): Weaken(foe,1,34);break;
            case 1438: ApplyWeakness(foe,fx.LastActive==1762 && fx.LastActiveRound+1==ev.Round &&
                fx.CharmReplacement==target);break;
            case 1426: Weaken(foe,3,25);Weaken(pet,3,25,self:true);break;
            case 1455: Weaken(foe,3,75);break;
            case 1437: Weaken(foe,2,75);break;
            case 1992: Fx(foe).Hunt=(Fx(foe).Hunt+1)%3;break;
            case 3413: fx.Storm=2;break;
            case 3412: if(fx.Marks>=3) fx.Marks-=3;break;
            case 3746: fx.SeaTargets|=1<<target;break;
            case 3817: fx.Duel.Uses++;break;
        }
    }
}

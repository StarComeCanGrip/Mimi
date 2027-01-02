using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private static int RecordedHuntShield(ExperienceStep step,bool own,int actor,int target)
    {
        var p=(own?step.Before.Mine:step.Before.Rival).FirstOrDefault(q=>q.Index==actor);
        bool incoming=p is {TalentId:52,TalentLevel:>0};
        int slot=incoming?actor:target;
        int Shield(ExperienceBoard board)=>
            (incoming==own?board.Mine:board.Rival).FirstOrDefault(q=>q.Index==slot)?.Shield??0;
        return Math.Max(0,Shield(step.Before)-Shield(step.After));
    }

    // The end-of-turn active slot can already be the replacement. Recover the
    // one-HP rescue from the actual target's ordered changes, even under heal cuts.
    private static SimEvent.HitFacts RecordedRescue(ExperienceAction action,AdvicePet? pet)
    {
        if(pet is not {TalentId:104,TalentLevel:>0} || action.TargetHpChanges is not {} changes)return 0;
        bool spared=false;
        foreach(var change in changes)
        {
            if(spared && change.HpV>0 && change.HpLeft>1)return SimEvent.HitFacts.Rebirth;
            if(change.HpV!=0)spared=change.HpV<0 && change.HpLeft==1;
        }
        return 0;
    }

    private static int? RecordedHickoryPp(AdvicePet? pet) => pet is {Species: Hickory}
        ? pet.Moves().FirstOrDefault(move=>move.Id==HickoryGuard)?.Pp : null;

    private static bool RecordedHickoryReset(ExperienceStep step, bool mine, int index)
    {
        var old = (mine ? step.Before.Rival : step.Before.Mine).FirstOrDefault(p=>p.Index==index);
        var next = (mine ? step.After.Rival : step.After.Mine).FirstOrDefault(p=>p.Index==index);
        return old != null && next != null && old.Stages.Split(',').Any(s=>int.TryParse(s,out int stage) && stage>0) &&
            !next.Stages.Split(',').Any(s=>int.TryParse(s,out int stage) && stage>0);
    }

    private static int RecordedHickoryPurification(ExperienceStep step, bool mine)
    {
        int result = 0;
        var after = mine ? step.After.Mine : step.After.Rival;
        foreach (var ally in mine ? step.Before.Mine : step.Before.Rival)
        {
            if (ally.Active || ally.Hp == 0 || after.FirstOrDefault(p=>p.Index==ally.Index) is not {} next) continue;
            if (ally.BuffIds.Length > 0 && next.BuffIds.Length == 0 || ally.Stages.Contains('-') && !next.Stages.Contains('-'))
                result |= 1 << ally.Index;
        }
        return result;
    }

    // 复活可受降疗，且同回合还有续段。以存活厄影阵亡与潘多拉回血共同确认。
    private static SimEvent.HitFacts RecordedRevival(ExperienceStep s,bool own,int slot)
    {
        var before=own?s.Before.Rival:s.Before.Mine;
        var after=own?s.After.Rival:s.After.Mine;
        var pet=before.FirstOrDefault(q=>q.Index==slot);
        if(pet is not {Species:3407,Hp:>0} || !pet.Moves().Any(m=>m.Id==3910) ||
            !after.Any(q=>q.Index==slot && q.Hp==q.MaxHp) &&
            !s.Actions.Any(a=>a.Side==(own?"Mine":"Rival") &&
                a.TargetHpChanges?.Any(h=>h.HpV>0 && h.HpLeft>0)==true))return 0;
        return before.Any(q=>q.Index!=slot && q.PandoraShadow && q.Hp>0 &&
            after.Any(x=>x.Index==q.Index && x.Hp==0))?SimEvent.HitFacts.Rebirth:0;
    }

    // 停动时没有主技能广播，首条续段可能被旧微端标成 Skill。只用回合开始前已知的空槽判别。
    internal static bool EmptySlotFollow(ExperienceStep step,ExperienceAction action) =>
        action.Kind=="Skill" && action.Skill is 614 or 3667 &&
        (action.Side=="Mine"?step.Before.Mine:step.Before.Rival)
            .FirstOrDefault(x=>x.Index==action.Index)?.Moves().Any(m=>m.Id==action.Skill && m.Pp==0)==true;

    internal static SimEvent? RecordedEvents(IEnumerable<ExperienceStep> prior)
    {
        SimEvent? tail=null;
        foreach(var s in prior)
        {
            int a=s.Before.Mine.Single(x=>x.Active).Index,b=s.Before.Rival.Single(x=>x.Active).Index;
            var reading=DuelReading.Capture(s);
            bool mineUsed=false,rivalUsed=false;
            foreach(var action in s.Actions)
            {
                bool own=action.Side=="Mine";
                if(action.Kind=="Switch" && action.SwitchTo is >=1 and <=6 and int next && next!=(own?a:b))
                {
                    int old=own?a:b;
                    bool forced=action.Type==2 && action.Index==old &&
                        (own?s.After.Mine:s.After.Rival).Any(p=>p.Index==old && p.Hp>0);
                    tail=new(tail,own,old,own?b:a,-next,false){Round=s.Round,ForcedExit=forced,
                            HickorySwitchPp=RecordedHickoryPp((own?s.Before.Mine:s.Before.Rival).FirstOrDefault(q=>q.Index==old)),
                            HickoryEntryPp=RecordedHickoryPp((own?s.After.Mine:s.After.Rival).FirstOrDefault(q=>q.Index==next)),
                            EntryRound=s.Round>0 && (own?s.Before.Mine:s.Before.Rival).Any(q=>q.Index==old && q.Hp==0)
                                ? s.Round-1 : null,
                        FieldBefore=(own?rivalUsed:mineUsed)?s.After.Weather:s.Before.WeatherLeft>1?s.Before.Weather:0};
                    if(own) a=next; else b=next;
                }
                else if(action.Skill is uint id && (action.Kind=="Skill" ||
                    action.TargetLoss>0 || action.DeerRestored || action.Facts>SimEvent.HitFacts.Observed ||
                    action.TargetDragonSoul.HasValue || action.ActorDragonSoul.HasValue ||
                    action.Kind=="Continuation"))
                {
                    bool follow=action.Kind!="Skill" || (own?mineUsed:rivalUsed) || EmptySlotFollow(s,action);
                    if(follow && action.Kind!="Continuation" && action.TargetLoss==0 && !action.DeerRestored && action.Facts<=SimEvent.HitFacts.Observed &&
                        !action.TargetDragonSoul.HasValue && !action.ActorDragonSoul.HasValue &&
                        id is not (614 or 1665 or 3667 or 3411 or 2314 or 1547 or 2829 or 2830 or 1330 or 3496 or 3648 or 2638 or 2639 or 2640)) continue;
                    // The live settlement knows whether damage landed, even for critical
                    // or multi-hit skills. Old saves may only contain the cast order.
                    bool counter=false,uncertain=false;
                    if(id==3008 && !action.Miss && !follow && tail is {Move:>0,Missed:false,Follow:false} priorCast &&
                        priorCast.Round==s.Round && priorCast.Mine!=own && priorCast.Target==action.Index)
                    {
                        if(action.TookPriorDamage is bool confirmed) counter=confirmed;
                        else if(priorCast.DirectHit>0) counter=true;
                        else if(priorCast.Move is 3008 or 3819 or 3818 &&
                            (own?s.Before.Mine:s.Before.Rival).Any(p=>p.Index==action.Index && p.Shield==0))
                        {
                            counter=true;
                            // A mechanical refund may erase the +1 defense. Do not
                            // use the absence of a net stage change to rule out a hit.
                            // A legacy record cannot prove renewal of an existing window.
                            uncertain=priorCast.Previous is {CounterAfterDamage:true} prev &&
                                prev.Round+1==s.Round && prev.Mine==own && prev.Actor==action.Index ||
                                !GainedDefense(s,own,action.Index) && priorCast.Move!=3008;
                        }
                    }
                    var eyeTarget=id==2482?(own?s.After.Rival:s.After.Mine).FirstOrDefault(q=>q.Index==(own?b:a)):null;
                    bool raised=false,splash=false;
                    var defending=own?s.Before.Rival:s.Before.Mine;
                    if(defending.Any(q=>q.Species==3400 && q.Index==(own?b:a)))
                    {
                        var before=(own?s.Before.Mine:s.Before.Rival).FirstOrDefault(q=>q.Index==action.Index);
                        var after=(own?s.After.Mine:s.After.Rival).FirstOrDefault(q=>q.Index==action.Index);
                        if(!follow && before!=null && after!=null)
                        {
                            var oldStages=before.Stages.Split(',');
                            var newStages=after.Stages.Split(',');
                            bool Rose(int k)=>oldStages.Length>k && newStages.Length>k &&
                                int.TryParse(oldStages[k],out int old) && int.TryParse(newStages[k],out int now) && now>old;
                            raised=Rose(0) || Rose(2);
                        }
                        var end=own?s.After.Rival:s.After.Mine;
                        splash=defending.Any(q=>!q.Active && q.Hp>1 && end.Any(z=>!z.Active && z.Index==q.Index && z.Hp<q.Hp));
                    }
                    var targetPet=defending.FirstOrDefault(q=>q.Index==(own?b:a));
                    tail=new(tail,own,action.Index,own?b:a,(int)id,action.Miss,follow,
                        id==3279 && !action.Miss ? ClawEffects.Recorded(s,own,action.Index,own?b:a) : ClawTrigger.None)
                        {Round=s.Round,PassiveEffect=action.Kind is not ("Skill" or "Continuation"),CounterAfterDamage=counter,CounterUncertain=uncertain,Reading=reading,
                            FieldBefore=s.Before.WeatherLeft>1?s.Before.Weather:0,
                            PanelHit=follow?0:SimEvent.PowerSegment((uint)id,action.TargetHpChanges),
                            OpeningFieldLeft=s.Before.WeatherLeft,
                            CoverAllies=id==1877 ? (own?s.Before.Mine:s.Before.Rival)
                                .Aggregate(1,(mask,q)=>q.Hp==0?mask:mask|(1<<q.Index)):0,
                            QiRecovery=id==3268 && !follow ? action.ActorHpChanges?.FirstOrDefault(h=>h.HpV>0):null,
                            FlowerTargets=!follow && (own?s.Before.Mine:s.Before.Rival).Any(q=>
                                q.Index==action.Index && q.TalentId is 99 or 100 && q.TalentLevel>0)
                                ? defending.Aggregate(1,(mask,q)=>q.Hp==0?mask:mask|(1<<q.Index)):0,
                            RuinAtCast=id==2675?(own?s.Before.Mine:s.Before.Rival)
                                .FirstOrDefault(q=>q.Index==action.Index)?.RuinQi:null,
                            SalemTargetCharmed=!follow && id is 3813 or 3814
                                ? defending.FirstOrDefault(q=>q.Index==(own?b:a))?.Charmed : null,
                            SalemActorCharmed=targetPet?.Species==Salem
                                ? (own?s.Before.Mine:s.Before.Rival).FirstOrDefault(q=>q.Index==action.Index)?.Charmed : null,
                            HickorySpinReset=!follow && id==HickorySpin && RecordedHickoryReset(s,own,own?b:a),
                            HickoryPurifiedBench=!follow && id==HickoryRainbow ? RecordedHickoryPurification(s,own) : 0,
                            BlessLocked=id==1750?s.After.Mine.Concat(s.After.Rival).All(q=>q.StageLockTurns>0):null,
                            YakRageGain=!follow?RecordedYakGain(s,action,own,!(own?rivalUsed:mineUsed)):0,
                            YakBefore=!follow && id is >=YakGather and <=YakHorn
                                ? (own?s.Before.Mine:s.Before.Rival).FirstOrDefault(q=>q.Index==action.Index)?.Growth:null,
                            MedeaDrainGain=id==2648 && !follow ? action.ActorHpChanges?
                                .FirstOrDefault(h=>h.HpV is >=1 and <=3)?.HpV??0 : 0,
                            MedeaFarewellPp=id==2647 && !follow ? (own?s.After.Mine:s.After.Rival)
                                .FirstOrDefault(q=>q.Index==action.Index)?.Moves().FirstOrDefault(m=>m.Id==2647)?.Pp : null,
                            MedeaFarewellHeal=id==2647 && !follow ? action.ActorHpChanges?
                                .FirstOrDefault(h=>h.HpV>=100)?.HpV : null,
                            RaisedOffense=raised,HitReserve=splash,
                            NightPowerHpLeft=id is 2712 or 2713 || (own?s.Before.Mine:s.Before.Rival)
                                .Any(q=>q.Index==action.Index && q.Species==2980)
                                ? NightKingMechanics.ThresholdHp(id,action.TargetHpChanges) : null,
                            AxePpBefore=id==3114?(own?s.Before.Mine:s.Before.Rival)
                                .FirstOrDefault(q=>q.Index==action.Index)?.Moves().FirstOrDefault(m=>m.Id==3113)?.Pp:null,
                            OpponentBenchHp=id==2639 && !follow && !action.Miss
                                ? RecordedBladeBench(s,own,own?b:a,action) : null,
                            ArrowPp=id==3648 ? RecordedArrowPp(s,own,action) : null,
                            PlasmaHeal=id==2638 && !follow && action.ActorHpChanges is [{HpV:>0} heal] ?
                                heal.HpV:null,
                            SkippedChoice=id==1369 && !follow ? SkippedMachineChoice(s,own,own?b:a) : 0,
                            RefreshedField=s.After.Weather is 1 or 23 && (s.After.Weather!=s.Before.Weather ||
                                s.After.WeatherLeft>=s.Before.WeatherLeft) ? s.After.Weather:0,
                            DeerRestored=action.DeerRestored,ObservedWhite=action.ObservedWhite,
                            LionFallenMask=action.Miss?0:RecordedLionLoss(s,own,id,action.Index,own?b:a),
                            Facts=action.Facts | (follow?0:RecordedRevival(s,own,own?b:a)) |
                                RecordedRescue(action,targetPet),TargetLoss=action.TargetLoss,
                            WuSurvivalObserved=!action.Miss && targetPet is {Species:3316,TalentId:108,TalentLevel:>0} &&
                                action.TargetHpChanges?.Any(h=>h is {HpV:<0,HpLeft:1})==true,
                            WuThunderExecuted=id==3698 && !action.Miss &&
                                action.TargetHpChanges is [_, .., {HpV:<=-1000,HpLeft:0}],
                            TargetDamageHits=action.TargetDamageHits??RecordedMachineSwordHits(s,action,own,own?b:a),
                            MachineTargetChanges=targetPet?.TalentId==31?action.TargetHpChanges:null,
                            ActorDamageHits=action.ActorDamageHits??RecordedMachineReflection(s,action,own,own?b:a),
                            TargetDragonSoul=action.TargetDragonSoul??(targetPet is {TalentId:44,TalentLevel:>0} &&
                                !action.Miss && !(follow && id==3496)
                                ?SimEvent.DragonSoulFromHp(id,action.TargetHpChanges,false):null),
                            ActorDragonSoul=action.ActorDragonSoul??(targetPet?.Species==DianaMoonEclipseMechanics.Species
                                ?SimEvent.DragonSoulFromHp(id,action.ActorHpChanges,true):null),
                            HuntShieldLoss=id==3647 && !follow?RecordedHuntShield(s,own,action.Index,own?b:a):0,
                            Receipt=action.Receipt??(id==3492 && action.TargetHpChanges is [..,var flowerEnd]
                                ?new SimEvent.CastReceipt(FlowerHpLeft:flowerEnd.HpLeft)
                                :id==2646 && action.ActorHpChanges?.FirstOrDefault(h=>h.HpV is 1 or -1) is {} sign
                                    ?new SimEvent.CastReceipt(MedeaPhysical:sign.HpV==1):null),
                            TargetBelowHalf=(own?s.After.Rival:s.After.Mine).Any(q=>q.Index==(own?b:a) && q.Hp*2<q.MaxHp),
                            AfterDeerMarker=(own?s.After.Rival:s.After.Mine).FirstOrDefault(q=>q.Index==(own?b:a)) is {Species:3018} deer
                                ?deer.DeerMarker??(deer.Shield is >=1 and <=6?deer.Shield:null):null,
                            DefeatedTarget= (own?s.After.Rival:s.After.Mine).Any(q=>q.Index==(own?b:a) && q.Hp==0),
                            EyeFailed=id==2482 && s.After.Weather!=13,
                            EyeBlocked=eyeTarget!=null && (eyeTarget.ImmuneStatus & 0x8080)!=0,
                            BloodMoon=id==1674 && ((own?rivalUsed:mineUsed) ? s.After.Weather==13 :
                                s.Before.Weather==13 && s.Before.WeatherLeft>1),
                            GuardImpact=id==3819 && !follow ? GuardImpact.Recorded(s,own,action) : null,DirectHit=action.DirectHit,Critical=action.Critical,
                            VeilRefill=!follow && VeilEvidence.Refilled(s,own,action.Index,id),
                            GroupDrain=id==3818 && !action.Miss ? VeilEvidence.Drain(s,own,own?b:a) : null};
                    if(own) mineUsed=true; else rivalUsed=true;
                }
            }
            foreach(bool own in new[]{true,false})
            {
                var pet=(own?s.After.Mine:s.After.Rival).FirstOrDefault(p=>p.Active);
                if(pet==null) continue;
                if(pet.Index!=(own?a:b))
                {
                    tail=new(tail,own,own?a:b,own?b:a,-pet.Index,false){Round=s.Round};
                    if(own) a=pet.Index; else b=pet.Index;
                }
                if(pet.Hp==0 || string.IsNullOrEmpty(pet.BuffIds)) continue;
                var statuses=pet.BuffIds.Split(',');
                if(statuses.Contains(BindRules.Status.ToString()))
                    tail=SimEvent.ObserveControl(tail,own,pet.Index,BindRules.Status,s.Round,false);
                foreach(string item in statuses)
                    if(byte.TryParse(item,out byte status) && HardControl.IsHard(status))
                    {
                        bool acted=own?mineUsed || s.Before.Mine.Any(p=>p.Active && p.Index!=pet.Index):
                            rivalUsed || s.Before.Rival.Any(p=>p.Active && p.Index!=pet.Index);
                        tail=SimEvent.ObserveControl(tail,own,pet.Index,status,s.Round,acted);
                        break;
                    }
            }
        }
        return tail;
    }

    // 铦钢刃在威力段之前记录。丹青的克制受击治疗发生在记录之后，不能直接抄回合末总和。
    private static int RecordedBladeBench(ExperienceStep step,bool own,int target,ExperienceAction action)
    {
        var after=own?step.After.Rival:step.After.Mine;
        var before=own?step.Before.Rival:step.Before.Mine;
        if(after.Any(p=>p.Index==target && p.Species==3338 && p.Guards?.Contains("3744:")==true) &&
           action.TargetHpChanges?.Any(h=>h.HpV>0)==true &&
           before.Any(p=>p.Index!=target && p.Hp>0 && p.Hp<p.MaxHp))
        {
            // 本次受击必有场下实际回复，按未溢出的队友反推受击前的总和。
            int amount=Math.Min(100,action.TargetLoss*15/100);
            return after.Where(p=>p.Index!=target).Sum(p=>
                p.Hp==0?0:Math.Max(before.FirstOrDefault(q=>q.Index==p.Index)?.Hp??0,p.Hp-amount));
        }
        return after.Where(p=>p.Index!=target).Sum(p=>(int)p.Hp);
    }

    private static int SkippedMachineChoice(ExperienceStep step,bool own,int target)
    {
        var prior=(own?step.Before.Rival:step.Before.Mine).FirstOrDefault(p=>p.Index==target);
        var next=(own?step.After.Rival:step.After.Mine).FirstOrDefault(p=>p.Index==target);
        if(prior?.Species!=2862 || next==null)return 0;
        var spent=prior.Moves().Where(m=>next.Moves().Any(q=>q.Id==m.Id && q.Pp<m.Pp)).ToArray();
        return spent.Length==1?spent[0].Id:0;
    }

    private static int? RecordedArrowPp(ExperienceStep step,bool own,ExperienceAction arrow)
    {
        var first=step.Actions.FirstOrDefault(a=>a.Kind=="Skill");
        var board=first?.Side==arrow.Side?step.Before:step.After;
        var pet=(own?board.Mine:board.Rival).FirstOrDefault(p=>p.Index==arrow.Index);
        if(pet==null || pet.Moves().Any(m=>m.Pp==null))return null;
        return pet.Moves().Sum(m=>(int)m.Pp!.Value)-(board==step.Before?1:0);
    }

    private static int? RecordedMachineSwordHits(ExperienceStep step,ExperienceAction action,bool own,int target)
    {
        // The old schema has only summed HP loss. Only the leading charged
        // cast gives enough opening facts to distinguish its extra segments.
        if(action is not {Skill:3133,Kind:"Skill",Miss:false,Critical:false,DirectHit:0,TargetLoss:>0} ||
            !ReferenceEquals(step.Actions.FirstOrDefault(),action))return null;
        var source=(own?step.Before.Mine:step.Before.Rival).FirstOrDefault(p=>p.Index==action.Index);
        var machine=(own?step.Before.Rival:step.Before.Mine).FirstOrDefault(p=>p.Index==target);
        if(machine is not {TalentId:31,TalentLevel:>0} || source is not {ExtraPp:false} ||
            source.Moves().FirstOrDefault(m=>m.Id==3133)?.Pp!=2 ||
            (own?step.After.Rival:step.After.Mine).FirstOrDefault(p=>p.Index==target) is not {Hp:>0})return null;
        return source.Hp<machine.Hp?3:2;
    }

    private static int? RecordedMachineReflection(ExperienceStep step,ExperienceAction action,bool own,int target)
    {
        // Legacy self damage is identifiable only in a simple exchange where
        // the selected mechanical move never harms or heals its caster.
        if(action is not {Skill:2639 or 2640,Kind:"Skill",Miss:false,DirectHit:>0} ||
            step.Before.WeatherLeft>0 || step.Actions.Length!=2 || !ReferenceEquals(step.Actions[1],action) ||
            step.Actions[0] is not {Skill:3134,Kind:"Skill",TargetLoss:>0} sword)return null;
        var before=(own?step.Before.Mine:step.Before.Rival).FirstOrDefault(p=>p.Index==action.Index);
        var after=(own?step.After.Mine:step.After.Rival).FirstOrDefault(p=>p.Index==action.Index);
        var opponent=(own?step.Before.Rival:step.Before.Mine).FirstOrDefault(p=>p.Index==target);
        return before is {TalentId:31,TalentLevel:>0} && after is {Hp:>0} &&
            opponent is {TalentId:54,TalentLevel:>0} && before.Hp-after.Hp>sword.TargetLoss?1:null;
    }

    private static bool GainedDefense(ExperienceStep s,bool own,int actor)
    {
        static int? Defense(AdvicePet[] team,int slot) =>
            int.TryParse(team.FirstOrDefault(p=>p.Index==slot)?.Stages.Split(',').ElementAtOrDefault(1),out int stage)?stage:null;
        return Defense(own?s.Before.Mine:s.Before.Rival,actor) is int before &&
            Defense(own?s.After.Mine:s.After.Rival,actor)==before+1;
    }

    internal void History(IEnumerable<ExperienceStep> prior,ExperienceBoard before)
    {
        State.SimHistory = RecordedEvents(prior);
        foreach (var pet in State.MySpirits.Concat(State.RivalSpirits)) Fx(pet).Storage=default;
        RestoreEvents(State.SimHistory);
        InitializeLadder();
        InitializeSalem();
        ReadEvidence(State.SimHistory);
        foreach(bool mine in new[]{true,false})
        foreach(var input in mine?before.Mine:before.Rival)
        {
            var p=Team(mine).Single(x=>x.Index==input.Index);
            if(Carries(p,3907) && DispelSatiety(input.Growth) is int satiety)
            {
                Fx(p).Duel.Sat=satiety;
                WriteDispelSatiety(p,satiety);
            }
            RestoreYakMarks(p,input.Growth);
            if(input.Growth?.Contains("电子")==true)
            {
                ref var fx=ref Fx(p);
                fx.PersistentElectron=input.Growth.Contains("换下失效");
                fx.Electron=input.Growth.Contains("剩3回合")?3:input.Growth.Contains("剩2回合")?2:1;
                fx.Extra=0;
            }
            if(input.Growth?.Contains("写生")==true)Fx(p).Sketch=true;
            if(input.Growth?.Contains("着色")==true)Fx(p).Painted=true;
            if(input.Growth?.Contains("雾灵")==true) p.TalentDisplayMarks["veil_fog"]=new("veil_fog","雾灵",null,true,"雾灵");
            if(input.Growth?.Contains("仗剑")==true) p.TalentDisplayMarks["veil_blade"]=new("veil_blade","仗剑",null,true,"仗剑");
        }
        RestoreCrystalWindow(Mine,true);
        RestoreCrystalWindow(Rival,false);
        CalibrateVeil();
        InitializeLucifer();
        InitializeNightKing();
    }
}

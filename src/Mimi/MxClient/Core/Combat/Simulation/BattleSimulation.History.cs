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

    // Older summaries can lack the amplified heal receipt. A living shadow
    // disappearing from the bench while Pandora returns to full is corroboration.
    private static SimEvent.HitFacts RecordedRevival(ExperienceStep s,bool own,int slot)
    {
        var before=own?s.Before.Rival:s.Before.Mine;
        var after=own?s.After.Rival:s.After.Mine;
        var pet=before.FirstOrDefault(q=>q.Index==slot);
        if(pet is not {Species:3407,Hp:>0} || !pet.Moves().Any(m=>m.Id==3910) ||
            !after.Any(q=>q.Index==slot && q.Hp==q.MaxHp))return 0;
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
                        FieldBefore=(own?rivalUsed:mineUsed)?s.After.Weather:s.Before.WeatherLeft>1?s.Before.Weather:0};
                    if(own) a=next; else b=next;
                }
                else if(action.Skill is uint id && (action.Kind=="Skill" ||
                    action.TargetLoss>0 || action.DeerRestored || action.Facts>SimEvent.HitFacts.Observed ||
                    action.Kind=="Continuation" && (id is 614 or 3667 or 2314 or 1547 or 2829 or 2830 or 1330 or 3496)))
                {
                    bool follow=action.Kind!="Skill" || (own?mineUsed:rivalUsed) || EmptySlotFollow(s,action);
                    if(follow && action.TargetLoss==0 && !action.DeerRestored && action.Facts<=SimEvent.HitFacts.Observed && id is not (614 or 3667 or 3411 or 2314 or 1547 or 2829 or 2830 or 1330 or 3496)) continue;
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
                    tail=new(tail,own,action.Index,own?b:a,(int)id,action.Miss,follow,
                        id==3279 && !action.Miss ? ClawEffects.Recorded(s,own,action.Index,own?b:a) : ClawTrigger.None)
                        {Round=s.Round,CounterAfterDamage=counter,CounterUncertain=uncertain,Reading=reading,
                            FieldBefore=s.Before.WeatherLeft>1?s.Before.Weather:0,
                            OpeningFieldLeft=s.Before.WeatherLeft,
                            RefreshedField=s.After.Weather is 1 or 23 && (s.After.Weather!=s.Before.Weather ||
                                s.After.WeatherLeft>=s.Before.WeatherLeft) ? s.After.Weather:0,
                            DeerRestored=action.DeerRestored,ObservedWhite=action.ObservedWhite,
                            Facts=action.Facts | (follow?0:RecordedRevival(s,own,own?b:a)),TargetLoss=action.TargetLoss,
                            HuntShieldLoss=id==3647 && !follow?RecordedHuntShield(s,own,action.Index,own?b:a):0,
                            Receipt=action.Receipt,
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
        ReadEvidence(State.SimHistory);
        foreach(bool mine in new[]{true,false})
        foreach(var input in mine?before.Mine:before.Rival)
        {
            var p=Team(mine).Single(x=>x.Index==input.Index);
            if(input.Growth?.Contains("雾灵")==true) p.TalentDisplayMarks["veil_fog"]=new("veil_fog","雾灵",null,true,"雾灵");
            if(input.Growth?.Contains("仗剑")==true) p.TalentDisplayMarks["veil_blade"]=new("veil_blade","仗剑",null,true,"仗剑");
        }
        CalibrateVeil();
        InitializeLucifer();
    }
}

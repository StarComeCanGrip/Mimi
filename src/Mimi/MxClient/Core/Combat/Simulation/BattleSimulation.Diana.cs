using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void DianaReceived(SpiritState source,SpiritState target,int damage,bool power,bool self)
    {
        if(damage<=0 || !Has(target,DianaMoonEclipseMechanics.Jade))return;
        ref var marks=ref Fx(target).Marks;
        marks=Math.Min(10,marks+1);
        if(!power || self || source.Died)return;

        int chance=50+10*Team(target==Mine).Count(p=>p!=target && p.Died);
        if(ArenaRoll(target,chance,RollKind.Control) && DianaFreeze(source))return;

        // The first three marks include this hit. The PP transfer also settles on a lethal hit.
        int pp=marks<=3?2:1;
        OtherPp(source,0,-pp);
        OtherPp(target,(int)DianaMoonEclipseMechanics.Jade,pp);
    }

    private bool DianaFreeze(SpiritState target)
    {
        if(target.Died || RejectStatus(target,4))return false;
        if(TryTransferFallenAilment(target,4))return true;
        if(HardControl.Active(target))return false;
        Stop(target,4);
        return target.Buffs.Exists(b=>b.Id==4);
    }

    private void DianaClear(SpiritState source,SpiritState target,MoveEffects cast)
    {
        Summon(3,5);
        int stages=Positive(target)+Negative(target);
        Clear(target,true,true);
        int removed=stages-Positive(target)-Negative(target);
        cast.Fixed(Math.Min(200,50+30*removed));
        int marks=Fx(source).Marks;
        if(target.Buffs.Count>0)
        {
            cast.Hit(8*marks);
            cast.HealTeam(50+20*marks);
            return;
        }
        if(!target.Died && !DianaFreeze(target) && State.CombatType!=2)
        {
            // Estimate from replay 224629: base speed 130 produced 91 HP healed and splashed.
            int recovery=(int)(7*(catalog.Spirit(target.Id)?.Stats.Spd??0)/10);
            Heal(source,recovery);
            Bench(target==Mine,recovery);
        }
        cast.Hit();
    }

    private void IceShatter(SpiritState target,MoveEffects cast,bool missed)
    {
        if(missed)return;
        if(!target.Buffs.Exists(b=>b.Id==4))
        {
            cast.Fixed(30);
            return;
        }
        ReleaseControl(target,4,"寒冰裂地解除冰冻");
        // The catalog gives no amount for the frozen-target branch.
        AppliedPartial=true;
        log?.Add("寒冰裂地解冻伤害额度未定");
        cast.Fixed(ProbeMaximum?target.Hp+target.Shield:1);
    }

    private void RestoreDiana(SpiritState pet)
    {
        if(pet.Id!=DianaMoonEclipseMechanics.Species || pet!=Mine && pet!=Rival)return;
        if(pet.TalentDisplayMarks.TryGetValue(DianaMoonEclipseMechanics.DictionaryKey,out var readout) &&
            int.TryParse(readout.Count,out int observed))
        {
            Fx(pet).Marks=Math.Clamp(observed,0,10);
            return;
        }

        bool mine=pet==Mine;
        var history=new Stack<SimEvent>();
        for(var e=State.SimHistory;e!=null;e=e.Previous)
        {
            if(e.Mine==mine && e.Move<0 && (e.Actor==pet.Index || -e.Move==pet.Index))break;
            history.Push(e);
        }
        int guard=0,marks=0;
        foreach(var e in history)
        {
            if(e.Mine==mine && e.Actor==pet.Index)
            {
                if(guard>0)marks+=e.ActorDamageHits??0;
                if(e.Move==(int)DianaMoonEclipseMechanics.Jade && !e.Missed && !e.Follow)guard=5;
                else if(e.Move>0 && !e.Follow && guard>0)guard--;
            }
            else if(e.Mine!=mine && e.Target==pet.Index && guard>0)
                marks+=e.TargetDamageHits??(e.DirectHit>0 || e.TargetLoss>0?1:0);
        }
        Fx(pet).Marks=Math.Min(10,marks);
    }
}

using System;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void RockMove(SpiritState p,SpiritState t,CombatSkill move,bool first)
    {
        ref var v=ref Fx(p).Ladder.Visit;
        if(move.Id==2810)
        {
            int bad=MoonBad(p);
            Cleanse(p);
            bool summoned=CallField(p,18,5);
            v.RockAim=bad==0 || !summoned;
            Heal(p,v.RockAim?p.MaxHp:p.MaxHp*6/10);
            Guard(p,2810,5,true);
            return;
        }
        Shield(p,Math.Min(150,(p.MaxHp-p.Hp)/5),ShieldMode.Stack,300);
        Slot(t,Fx(t).LastActive,-2);
        int coins=Fx(t).Ladder.Coins;
        var c=new MoveEffects(this,p,t,move,false);
        int hit=80+15*coins;
        c.Fixed(hit);
        if(coins>=4)
        {
            c.Fixed(hit);
            foreach(ushort id in p.SkillIds)if(Attack(id))Slot(p,id,1);
            c.HealTeam(80);
        }
        if(first)
        {
            if(t.StageLockTurns==0)GiveStage(p,t,4);
        }
        else if(BloodRules.IsEnvironment(Field,catalog))
        {
            int cut=Math.Min(3,FieldTime);
            v.RockPower=20*cut;
            SetField(Field,FieldTime-cut);
        }
        else if(Field is not (0 or 21 or 100))
        {
            CallField(p,18,3);
            v.RockStrike=true;
        }
    }
    private void RockAfterHit(SpiritState p,SpiritState t)
    {
        int rel=BattleMatchup.Relation(13,catalog.Spirit(t.Id),Field,false);
        var roll=BattleDamageCalculator.Power(p.Level,70,p.MaxHp,Stat(t,1),
            p.Stages[0],t.Stages[1],BattleMatchup.DamageMultiplier(rel));
        if(roll is {} r)Damage(t,BattleDamageCalculator.ResolvePower(r,DamageRoll(p),false,100),element:13);
    }

    private void RestoreRockAndRuin(SpiritState p,SimEvent e,bool first,bool power)
    {
        ref var v=ref Fx(p).Ladder.Visit;
        if(power){v.RockPower=0;v.RockStrike=false;}
        if(e.Missed)return;
        if(e.Move==3808 && !first)
        {
            if(BloodRules.IsEnvironment(e.FieldBefore,catalog))
                v.RockPower=20*Math.Clamp(e.OpeningFieldLeft-1,0,3);
            else if(e.FieldBefore is not (0 or 21 or 100))v.RockStrike=true;
        }
        if(e.Move==2810)v.RockAim=e.Receipt?.FullGuard==true;
        if(e.Move==2690 && e.Receipt is {RuinPp:>0} receipt)
        {
            int ticks=1+(int)(State.Round-e.Round);
            v.RuinNeutralTurns=Math.Max(0,(receipt.RuinPp*7+9)/10-ticks);
            if(receipt.BurnFailed)v.RuinPowerTurns=Math.Max(0,4-ticks);
        }
    }
}

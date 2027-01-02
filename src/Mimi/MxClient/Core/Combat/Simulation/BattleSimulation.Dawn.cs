using System;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private int DawnPriority(SpiritState p,int id) => id==2106 && Fx(p).Ladder.DawnAwakened?3:0;

    private void DawnGuard(SpiritState p)
    {
        Guard(p,2104,0,true);
        var guard=p.GetOrCreateGuard(2104);
        guard.Permanent=true;
        guard.Scope="AllAbnormal";
    }

    private void DawnMove(SpiritState p,SpiritState t,CombatSkill m,bool miss)
    {
        ref var a=ref Fx(p).Ladder;
        ref var v=ref a.Visit;
        var cast=new MoveEffects(this,p,t,m,miss);
        switch(m.Id)
        {
            case 2103:
                a.DawnAwakened=false;
                p.RemoveGuard(2104);
                Cleanse(p);
                Heal(p,p.Shield>0?p.MaxHp/4:p.MaxHp*2/5);
                v.DawnWeatherFailed=!CallField(p,22,6);
                Guard(p,2103,5,false);
                v.DawnMistTurns=5;
                Fx(p).WindDodge=true;
                Shield(p,120,ShieldMode.Replace);
                break;
            case 2104:
                if(miss)return;
                if(Field is not (0 or 21 or 100))SetField(0,0);
                Cleanse(p);
                Array.Clear(p.Stages,0,7);
                Heal(p,p.MaxHp);
                for(int i=0;i<p.SkillIds.Length;i++)
                    if(p.SkillIds[i] is not (0 or 2104) && catalog.Skill(p.SkillIds[i]) is {} skill)
                        p.SetKnownPp(i,(byte)skill.PpMax);
                Fx(p).PowerBlock=true;
                a.DawnAwakened=true;
                DawnGuard(p);
                break;
            case 2105:
                if(miss)return;
                if(a.DawnAwakened)
                {
                    bool cleared=Field is not (0 or 21 or 100);
                    if(cleared)SetField(0,0);
                    Array.Clear(p.Stages,0,7);
                    Invert(t);
                    int negative=Negative(t)+Math.Min(0,t.Stages[1]);
                    Fx(p).Critical=true;
                    cast.Hit(55+30*Empty(p)+70*negative);
                    cast.Delete(cleared || Negative(t)>0?2:1);
                }
                else
                {
                    InvertBad(p);
                    if(p.StageLockTurns==0 && p.Stages[0]<2)
                    {
                        Up(p,0);
                        p.Stages[0]=Math.Min(p.Stages[0],2);
                    }
                    cast.Hit();
                    cast.Fixed(DawnFixed(t,Items(t)==0?12:8));
                    Clear(t,both:true);
                }
                break;
            case 2106:
                cast.Repeat(2);
                v.DawnCurseSucceeded=false;
                if(a.DawnAwakened)
                {
                    if(!cast.Control())Slot(p,2105,1);
                    DawnFlareDrain(p,t,m.Property);
                }
                else
                {
                    v.DawnCurseSucceeded=Curse(t);
                    cast.Delete(2);
                    if(!v.DawnCurseSucceeded)cast.Refund();
                }
                break;
        }
    }

    private int DawnFixed(SpiritState t,int percent) => State.CombatType==2?100:t.MaxHp*percent/100;

    private void DawnMist(SpiritState p,SpiritState t)
    {
        ref var a=ref Fx(p).Ladder;
        if(p.Died || a.Visit.DawnMistTurns<=0)return;
        // The cast already grants the first shield. Fixed damage starts one round later.
        bool initial=a.Visit.DawnMistTurns--==5;
        if(!initial)Shield(p,120,ShieldMode.Replace);
        if(a.DawnAwakened)
        {
            // 223359 R44–45，630 上限实回 157，觉醒期间仍刷新盾。
            Heal(p,p.MaxHp/4);
            OtherPp(p,0,1);
        }
        else if(!initial)
        {
            if(t.Died)return;
            int amount=DawnFixed(t,a.Visit.DawnWeatherFailed?15:10);
            Damage(t,amount,element:18);
            Heal(p,amount);
        }
    }

    private void DawnFlare(SpiritState p,SpiritState t)
    {
        ref var a=ref Fx(p).Ladder;
        if(a.DawnAwakened)DawnFlareDrain(p,t,18);
        else OtherPp(t,0,a.Visit.DawnCurseSucceeded?-2:-1);
    }

    private void DawnFlareDrain(SpiritState p,SpiritState t,int element)
    {
        t.Stages[1]=Math.Max(t.Stages[1],1);
        int amount=15*(1+Items(t));
        Damage(t,amount,element:element);
        Heal(p,amount);
    }
}

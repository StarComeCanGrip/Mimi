using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    internal static int DarkSourcePercent(SpiritState p)
    {
        int attack=Math.Max(0,-p.Stages[0]);
        return Math.Clamp(100-30*attack-25*(Negative(p)-attack)+5*Positive(p),0,100);
    }

    // 伊冥按每个场下目标自己的最大精力结算。吸取只返还实际损失。
    private int DarkBench(bool mine,int percent,int demonPercent)
    {
        int loss=0;
        foreach(var q in Team(mine))
        {
            if(q==Lead(mine) || q.Hp<=1)continue;
            int rate=Element(q,16)?demonPercent:percent;
            int delta=Math.Min(q.Hp-1,q.MaxHp*rate/100);
            q.Hp-=(ushort)delta;
            loss+=delta;
        }
        if(loss>0)log?.Add($"场下合计-{loss}");
        return loss;
    }

    internal static int BladeDamage(System.Collections.Generic.IEnumerable<SpiritState> team)
    {
        int damage=60;
        foreach(var q in team)
            if(!q.Died)damage+=15*Bad(q)+10*Negative(q);
        return Math.Min(120,damage);
    }

    private void SoulBlade(bool mine,SpiritState p,SpiritState t)
    {
        Fx(p).SoulBlade--;
        int damage=BladeDamage(Team(!mine));
        Damage(t,damage,element:16);
        Bench(!mine,damage);
    }

    private void DarkEye(bool mine,SpiritState p,SpiritState t,int enemy,bool follow)
    {
        ref var f=ref Fx(p);
        f.EyeTurns--;
        int bonus=follow && f.EyeBlocked ? f.LastHit*3/5 : 0;
        int raw=Math.Min(200,t.MaxHp/7+5*Positive(p)+bonus);
        int items=Items(p);
        int previous=Fx(t).Previous;
        Damage(t,raw,element:16);
        // A repeated command pays both deductions. A switch has no current skill.
        Slot(t,enemy,-1);
        Slot(t,previous,-1);
        if(follow && f.EyeFailed)Heal(p,raw*3/5);
        if(follow && f.EyeItems-items>=3)
            foreach(var ally in Team(mine))
                if(!ally.Died && ally.Id==2824)OtherPp(ally,0,1);
        f.EyeItems=items;
    }

    private void LayerRefund(bool mine,SpiritState p,bool full)
    {
        foreach(var ally in Team(mine))
        {
            if(ally==p || ally.Died || !ally.SkillIds.Contains((ushort)2483))continue;
            Slot(ally,2483,1);
            if(!full)continue;
            int best=Enumerable.Range(0,4).MaxBy(i=>catalog.Skill(ally.SkillIds[i])?.Speed??-1);
            Slot(ally,ally.SkillIds[best],1);
        }
    }
}

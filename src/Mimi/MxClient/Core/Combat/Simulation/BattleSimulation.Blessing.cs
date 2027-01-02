using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // 真龙水晶与自然之友共用一档。双鱼独立乘算，只在最后取整一次。
    internal int TeamPowerRetained(SpiritState member)
    {
        ref var a=ref Fx(member).Ladder;
        bool cover=a.CoverThrough>State.Round || Has(member,1584);
        bool ice=a.IceCover!=0 || Has(member,1604);
        return (cover?75:100)*(ice?85:100);
    }

    private int AfterTeamCover(SpiritState member,int damage) =>
        (int)((long)damage*TeamPowerRetained(member)/10000);

    // 论坛 152843 第 9 页 42 楼，按实战四格补齐自然之友的其余配招。
    private void GrassSupport(SpiritState p,SpiritState t,CombatSkill m,bool first,bool miss,bool follow)
    {
        bool mine=p==Mine;
        var cast=new MoveEffects(this,p,t,m,miss);
        var team=Team(mine);
        int count=team.Count(q=>q!=p && !q.Died && Element(q,5));
        switch(m.Id)
        {
            case 1878:
                if(!follow)
                {
                    Fx(p).PowerBlock=true;
                    Clear(t,true);
                    if(Clear(p,true))
                        foreach(var q in Team(!mine))
                        {
                            if(q.StageLockTurns>=3)continue;
                            q.StageLockTurns=3;
                            Fx(q).Ladder.Visit.GrassLockThrough=State.Round+3;
                        }
                    cast.Repeat(2);
                }
                else if(count>0 && p.StageLockTurns==0)
                {
                    int roll=Sample(mine,6,1878);
                    Up(p,2*(roll/2));
                    if(count>=2)Up(p,2*((roll/2+1+roll%2)%3));
                }
                break;
            case 1879:
                if(cast.Control(13))
                {
                    Slot(t,Fx(t).LastActive,-255);
                    OtherPp(p,0,2);
                }
                else Up(p,2);
                var stages=t.Stages.ToArray();
                if(Clear(t))
                {
                    if(p.StageLockTurns==0)
                        for(int j=0;j<7;j++)if(stages[j]>0)Up(p,j,stages[j]);
                }
                else cast.Fixed(100+Positive(t)*(50+20*team.Count(q=>q!=p && Element(q,5))));
                break;
            case 1880:
                if(miss)return;
                cast.Delete(2);
                if(first && catalog.Spirit(t.Id)!.Features.Any(x=>AttrChart.Of(5,x)<0))Fx(p).WindDodge=true;
                if(!cast.Control())
                {
                    foreach(int id in p.SkillIds)
                        if(id!=0 && id!=1880 && (id!=1877 || team.Count(q=>q.Died)<4))Slot(p,id,1);
                    if(p.Stages[2]<3)Up(p,2);
                }
                cast.Hit(25*count+20*p.Stages.Take(7).Count(x=>x>0)+15*Math.Max(0,p.Stages.Take(7).Max()));
                if(p.StageLockTurns==0)
                    for(int i=0;i<7;i++)if(i!=2 && p.Stages[i]>0)p.Stages[i]=0;
                break;
        }
    }

    // 真龙水晶、自然之友的全队减伤只跟踪五个自然回合，和施法者自身防控分开。
    private void StartTeamCover(SpiritState caster,bool mine,int move,uint round,int alive=0)
    {
        // 队友后续阵亡或复活不会改变自然之友施放时的判定。
        if(move==1877)
        {
            int living=0,fallen=0;
            foreach(var q in Team(mine))
            {
                if(q==caster || !Element(q,5))continue;
                if(alive==0?!q.Died:(alive&(1<<q.Index))!=0)living++;
                else fallen++;
            }
            if(fallen>0)
            {
                Fx(caster).Ladder.Visit.GrassLimit=caster.MaxHp/(1+fallen);
                Fx(caster).Ladder.Visit.GrassLimitThrough=round+1;
            }
            if(living<3)return;
        }
        Fx(caster).Ladder.CoverSourceThrough=round+4;
        foreach(var q in Team(mine))
            Fx(q).Ladder.CoverThrough=Math.Max(Fx(q).Ladder.CoverThrough,round+4);
    }

    private void ExtendTeamCover(SpiritState caster,uint round)
    {
        ref var source=ref Fx(caster).Ladder.CoverSourceThrough;
        if(source==0 || source<round)return;
        foreach(var q in Team(caster.SimulationSlot<State.MySpirits.Count))
            Fx(q).Ladder.CoverThrough=uint.MaxValue;
        source=0;
    }

    // 论坛 152843，圣光祝福。施放当回合计入五个自然回合，停动也计时，补位不计时。
    // 2027-01-01 实战确认：低血锁强触发即永久。只有全队增伤需要提前换下才永久。
    private void StartBlessing(SpiritState caster,bool mine,uint round,bool locked)
    {
        foreach(var q in Team(mine))
        {
            ref var a=ref Fx(q).Ladder;
            a.Bless=caster.Closeness;
            a.BlessThrough=Math.Max(a.BlessThrough,round+4);
        }
        if(locked)foreach(var q in State.MySpirits.Concat(State.RivalSpirits))
        {
            Fx(q).Ladder.Locked=true;
            q.StageLockTurns=255;
        }
    }

    private void ExtendBlessing(SpiritState caster,uint round)
    {
        if(round==0 || Fx(caster).Ladder.BlessThrough<round)return;
        foreach(var q in Team(caster.SimulationSlot<State.MySpirits.Count))
            Fx(q).Ladder.BlessThrough=uint.MaxValue;
    }

    internal (float Cover,float Ice,float Farewell) TeamProtection(SpiritState member)
    {
        ref var a=ref Fx(member).Ladder;
        float cover=a.CoverThrough==uint.MaxValue?1f:a.CoverThrough>State.Round?(a.CoverThrough-State.Round)/6f:0f;
        return (cover,a.IceCover<0?1f:a.IceCover/7f,Math.Sign(Fx(member).Medea.TeamPower));
    }

    internal (float Strength,float Turns,float Locked) TeamBlessing(SpiritState member)
    {
        ref var a=ref Fx(member).Ladder;
        if(a.BlessThrough<=State.Round)return (0,0,a.Locked?1f:0f);
        return (a.Bless/100f,a.BlessThrough==uint.MaxValue?1f:(a.BlessThrough-State.Round)/5f,
            a.Locked?1f:0f);
    }
}

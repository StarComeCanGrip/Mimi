using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private int LockedTurns(SpiritState p)
    {
        ref var f=ref Fx(p);
        return Math.Max(f.Locked,(int)Math.Max(0L,(long)f.Ladder.Visit.LionSealThrough-State.Round));
    }

    private double LionPowerRate(SpiritState p) =>
        1+.003*Fx(p).Ladder.Fighting+.1*Team(p==Mine).Count(q=>Math.Abs(q.Index-p.Index)==1);

    // 旧技能表的黑洞、互相伤害、催眠均写 AttackType=1，按实际作用对象补充。
    private static bool LionTargetsEnemy(CombatSkill m)=>m.AttackType==2 || m.Id is 437 or 1442 or 405;

    private void LionChange(SpiritState p,SpiritState t,CombatSkill m)
    {
        ref var a=ref Fx(p).Ladder;
        bool opponent=LionTargetsEnemy(m);
        if(opponent)LionTarget(p,t);
        if(!CallField(p,13,6))Fx(t).Ladder.Visit.LionHealCut=true;
        Heal(p,(p.MaxHp-p.Hp)*15/100);
        bool spend=a.White>=2,refilled=false;
        for(int i=0;i<p.SkillIds.Length;i++)
        {
            int move=p.SkillIds[i];
            if(!Attack(move) || p.KnownPpAt(i)!=0 || !Refundable(move))continue;
            Slot(p,move,spend?2:1);
            refilled|=p.KnownPpAt(i)>0;
        }
        if(spend && refilled)a.White--;
        if(opponent)Fx(t).Ladder.Visit.LionSlow=true;
        else a.Visit.LionPhysical=true;
        if(a.White<=1)a.White++;
    }

    private static bool Induces(int move)=>move is 3228 or 1321 or 1853 or 2146;

    private void LionAssault(SpiritState p,SpiritState t,MoveEffects cast)
    {
        ref var lion=ref Fx(p).Ladder;
        if(lion.Fighting>=100)CallField(p,9,4);
        InvertBad(p);
        cast.Hit(Math.Min(90,20*Positive(p)));
        if(lion.White>0 && !t.Died)cast.Fixed(30*lion.White);
        Span<int> removed=stackalloc int[7];
        int count=0;
        if(p.StageLockTurns==0)
        {
            for(int i=0;i<removed.Length;i++)
            {
                removed[i]=Math.Max(0,p.Stages[i]);
                count+=removed[i];
            }
            if(count>0)
            {
                Clear(p,true);
                Slot(t,Fx(t).LastActive,-Math.Min(5,count));
                Bench(p!=Mine,Math.Min(200,20*count));
            }
        }
        if(!t.Died)return;
        if(count>0)
            for(int i=0;i<removed.Length;i++)
                if(removed[i]>0)Up(p,i,removed[i]);
        foreach(var ally in Team(p==Mine))if(!ally.Died)Heal(ally,200);
        White(p);
        lion.Fighting=Math.Min(100,lion.Fighting+20);
    }

    private void LionCoercion(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first)
    {
        ref var a=ref Fx(p).Ladder;
        ref var target=ref Fx(t);
        var c=new MoveEffects(this,p,t,m,false);
        Slot(t,target.LastActive,-3);
        int bonus=0;
        bool acted=!first && enemy>0 && target.LastActiveRound==State.Round+1 &&
            target.LastActive==enemy && !target.Skipped;
        int pp=acted?PpOf(t,enemy):0;
        bool induced=acted && pp>0 && !Induces(enemy);
        if(acted)
        {
            int amount=Math.Min(50,10*pp);
            if(Attack(enemy))bonus=amount;
            else foreach(var q in Team(p==Mine))
                if(!q.Died && Math.Abs(q.Index-p.Index)<=1)Heal(q,amount);
        }
        if(!induced)
        {
            c.Fixed(Math.Min(200,a.Fighting+100*Empty(t)));
            int best=-1;
            for(int i=0;i<p.SkillIds.Length;i++)
                if(p.SkillIds[i] is not (0 or 3228) && p.KnownPpAt(i)!=null &&
                    (best<0 || p.KnownPpAt(i)<p.KnownPpAt(best)))best=i;
            if(best>=0)Slot(p,p.SkillIds[best],2);
        }
        // 满层时先判诱导是否成功，再以禁锢覆盖表现。重放时不能再触发一次诱导。
        target.Ladder.Visit.LionSealThrough=0;
        if(a.White==5)
        {
            a.White-=2;
            target.Ladder.Visit.LionSealThrough=State.Round+3;
            target.RepeatMove=0;
        }
        else if(induced)target.RepeatMove=enemy;
        c.Hit(bonus);
        if(PpOf(p,3228)!=0)return;
        Damage(p,9999,self:true);
        foreach(var q in Team(p==Mine))
        {
            if(!Fx(q).Ladder.Ghost)continue;
            Fx(q).Ladder.Ghost=false;
            if(!q.Died || a.White==0)continue;
            q.Hp=(ushort)Math.Min(q.MaxHp,50*a.White);
            Fx(q).FaintedAt=0;
        }
    }

    // 旧战报仅有回合前后整队快照。只恢复紧邻、当时能被一次50点消耗击倒的队友。
    private static int RecordedLionLoss(ExperienceStep step,bool own,uint move,int actor,int target)
    {
        bool mine=move==3229?own:!own;
        int slot=move==3229?actor:target;
        var start=mine?step.Before.Mine:step.Before.Rival;
        if(!start.Any(q=>q.Index==slot && q.TalentId==76 && q.TalentLevel>0))return 0;
        var end=mine?step.After.Mine:step.After.Rival;
        int mask=0;
        foreach(var q in start)
            if(Math.Abs(q.Index-slot)==1 && q.Hp is >0 and <=50 && end.Any(z=>z.Index==q.Index && z.Hp==0))
                mask|=1<<q.Index;
        return mask;
    }

    internal static int LionLossMask(BattleState? before,BattleState after,bool own,uint move,int actor,int target)
    {
        if(before==null)return 0;
        bool mine=move==3229?own:!own;
        int slot=move==3229?actor:target;
        var start=mine?before.MySpirits:before.RivalSpirits;
        if(BattleState.Find(start,slot) is not {TalentId:76,TalentLevel:>0})return 0;
        var end=mine?after.MySpirits:after.RivalSpirits;
        int mask=0;
        foreach(var q in start)
            if(Math.Abs(q.Index-slot)==1 && q.Hp is >0 and <=50 && BattleState.Find(end,q.Index) is {Died:true})
                mask|=1<<q.Index;
        return mask;
    }

    private void RestoreLionNeighbours(SimEvent e,SpiritState p,SpiritState t,bool power)
    {
        if(power && !e.Missed && e.LionFallenMask!=0 && (e.Move==3229 || e.Follow || !e.DefeatedTarget))
        {
            var lion=e.Move==3229?p:t;
            foreach(var q in Team(lion==p?e.Mine:!e.Mine))
                if((e.LionFallenMask & (1<<q.Index))!=0 && !Fx(q).Ladder.Ghost)
                {
                    Fx(q).Ladder.Ghost=true;
                    White(lion);
                }
        }
    }

    private void RestoreLion(SimEvent e,SpiritState p,SpiritState t,bool power)
    {
        RestoreLionNeighbours(e,p,t,power);
        ref var a=ref Fx(p).Ladder;
        if(e.Move==3225)a.White-=a.White/2;
        if(e.Move==3230 && !e.Missed && e.DefeatedTarget)
        {
            White(p);
            a.Fighting=Math.Min(100,a.Fighting+20);
        }
        if(e.Move==3228 && !e.Missed)
        {
            ref var target=ref Fx(t);
            target.Ladder.Visit.LionSealThrough=0;
            if(a.White>=5)
            {
                a.White-=2;
                // 20:15 R11 两名相邻队友阵亡后满层，R12/13 均停动。
                target.Ladder.Visit.LionSealThrough=e.Round+2;
                target.RepeatMove=0;
            }
            else if(e.Round==State.Round && e.EarlierOpponentCast() is {} prior &&
                !Induces(prior.Move) && PpOf(t,prior.Move)>0)target.RepeatMove=prior.Move;
        }
        if(!Talent(p,76))return;
        if(power)LionTarget(p,t);
        if(catalog.Skill((uint)e.Move) is {} skill)
        {
            if(skill.DamageType==1)a.Visit.LionPhysical=false;
            if(skill.DamageType==3)
            {
                if(LionTargetsEnemy(skill)){LionTarget(p,t);Fx(t).Ladder.Visit.LionSlow=true;}
                else a.Visit.LionPhysical=true;
                if(!AdviceField.CanSummon(e.FieldBefore,13,catalog))Fx(t).Ladder.Visit.LionHealCut=true;
                if(a.White<=1)a.White++;
            }
        }
        if(e.ObservedWhite is >=1 and <=5)a.White=e.ObservedWhite;
        if(e.DefeatedTarget && e.ObservedWhite==0)White(p);
    }
}

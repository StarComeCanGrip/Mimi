using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void MilkEntry(SpiritState p)
    {
        if(p.Id!=3403 || !Talent(p,126) || p.Died)return;
        Shield(p,Math.Min(200,100+(p.MaxHp-p.Hp)/2));
        if(p.Hp*2<p.MaxHp)GrantImmunity(p,0x80010000u+126,1);
    }

    private void MilkTransfer(SpiritState donor,SpiritState next,bool observed)
    {
        Fx(next).Ladder.Visit.MilkSource=donor.Index;
        if(!observed)Shield(next,Math.Min(200,50+(donor.MaxHp-donor.Hp)/2));
    }

    private void MilkAfterCast(SpiritState p,SpiritState t,bool power)
    {
        if(!power || p.Died)return;
        ref var v=ref Fx(p).Ladder.Visit;
        if(v.MilkSource!=0 && BattleState.Find(Team(p==Mine),v.MilkSource) is {Hp:>1} donor)
        {
            Heal(p,SpendTeammate(p,donor,60));
        }
        if(v.MilkBonus)
        {
            v.MilkBonus=false;
            if(!t.Died)Damage(t,Math.Min(120,Math.Max(Stat(t,1),Stat(t,3))/4));
        }
    }

    private void MilkMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool miss)
    {
        if(miss)return;
        bool mine=p==Mine;
        var c=new MoveEffects(this,p,t,m,false);
        ref var v=ref Fx(p).Ladder.Visit;
        switch(m.Id)
        {
            case 3901:
                Cleanse(p);
                Heal(p,p.MaxHp/2);
                Guard(p,m.Id,6,false);
                CallField(p,24,6);
                break;
            case 3902:
                if(p.AbsorbingShield>0 || t.AbsorbingShield>0)Fx(p).WindDodge=true;
                if(p.AbsorbingShield>0)p.Shield=0;
                if(t.AbsorbingShield>0)t.Shield=0;
                c.Fixed(Math.Min(200,DerivedFixed(p,t,100,0,0)));
                if(p.Hp<t.Hp)
                {
                    Heal(p,100);
                    Fx(t).Mark=true;
                    if(CallField(p,7,4) && !p.ImmuneDebuff && p.StageLockTurns==0)Up(p,4,-2);
                }
                if(p.Hp>=t.Hp || Field!=7)
                {
                    c.Delete();
                    foreach(var q in Team(!mine))
                        if(q!=t && q.Hp>1)q.Hp-=(ushort)Math.Min(80,q.Hp-1);
                    c.HealTeam(80);
                    v.MilkBonus=true;
                }
                break;
            case 1426:
                Weaken(t,3,25);
                Weaken(p,3,25,self:true);
                break;
            case 3903:
                c.Control(11);
                Slot(t,enemy,-2-Math.Min(2,v.MilkFixedHits));
                foreach(ushort id in p.SkillIds)
                    if(id!=0 && catalog.Skill(id)?.DamageType==3)Slot(p,id,1);
                if(p.Stages[0]<3 && p.StageLockTurns==0)Up(p,0);
                int bonus=Math.Min(80,p.Hp/10+7*Team(mine).Count(q=>q!=p && !q.Died && Element(q,11)));
                if(p.Hp*2<p.MaxHp)
                {
                    int heal=Math.Min(150,50+(p.MaxHp-p.Hp)/5);
                    Heal(p,heal);
                    c.Fixed(heal);
                }
                if(v.Raised || Fx(t).Ladder.Visit.Raised)
                {
                    Fx(t).Ladder.Visit.MilkLock=p.Index;
                    ApplyMilkLock(t);
                }
                c.Hit(bonus);
                if(BloodRules.IsEnvironment(Field,catalog) && !p.ImmuneDebuff && p.StageLockTurns==0)Up(p,4,-1);
                break;
        }
    }

    private void ApplyMilkLock(SpiritState target,bool observed=false)
    {
        ref var visit=ref Fx(target).Ladder.Visit;
        if(visit.MilkLock==0)return;
        bool mine=target==Mine;
        uint sourceUin=mine?State.RivalUin:State.MyUin;
        int sourceIndex=Math.Abs(visit.MilkLock);
        bool locked=false;
        foreach(var q in Team(mine))
        {
            ref var a=ref Fx(q).Ladder;
            if(q.Died || a.Locked || a.FlowerLock)continue;
            bool sameSource=q.StageLockSourceUin==sourceUin && q.StageLockSourceIndex==sourceIndex;
            if(q.StageLockTurns!=0 && !(observed && q.StageLockTurns==1 &&
                (q.StageLockSourceUin==0 || sameSource)))continue;
            q.StageLockTurns=1;
            a.Visit.MilkLocked=locked=true;
        }
        if(observed && !locked)visit.MilkLock=0;
    }

    private void ReleaseMilkLock(SpiritState target)
    {
        ref var v=ref Fx(target).Ladder.Visit;
        if(v.MilkLock==0)return;
        foreach(var q in Team(target.SimulationSlot<State.MySpirits.Count))
        {
            ref var locked=ref Fx(q).Ladder.Visit.MilkLocked;
            if(locked && q.StageLockTurns==1)q.StageLockTurns=0;
            locked=false;
        }
        v.MilkLock=0;
    }
}

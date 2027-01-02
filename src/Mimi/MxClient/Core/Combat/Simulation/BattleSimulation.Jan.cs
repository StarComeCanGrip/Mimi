using System;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private static bool JanRule(int id) => JanNormalRule(id) || JanStoneRule(id) ||
        JanMachineRule(id) || id is 1647 or >=3108 and <=3116 or >=3890 and <=3893;

    private void JanMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss)
    {
        int id=(int)m.Id;
        if(id is >=3890 and <=3893)OathMove(p,t,m,enemy,first,miss);
        else if(JanNormalRule(id))JanNormalMove(p,t,m,enemy,first,miss);
        else if(JanStoneRule(id))JanStoneMove(p,t,m,enemy,first,miss);
        else if(JanMachineRule(id))JanMachineMove(p,t,m,enemy,first,miss);
        else if(!miss)ArsenalMove(p,t,m);
    }

    private bool JanImmune(SpiritState p,byte status) =>
        Carries(p,1406) || JanNormalStatusImmune(p,status) || JanStoneImmune(p,status) ||
        p.Id==3300 && Talent(p,105) && p.Shield>0 ||
        p.Id==3400 && (Fx(p).Oath.Berserk || Carries(p,3890) && status is 1 or 10 or 11 or 13);

    private void JanEnter(SpiritState p,bool initial,bool replacingFainted=false)
    {
        JanStoneEnter(p,initial);
        CrystalEnter(p,initial,replacingFainted);
        ref var a=ref Fx(p).Arsenal;
        if(!a.Loaded && Talent(p,50))LoadArsenal(ref a);
    }

    private void JanEnd(SpiritState p,SpiritState t)
    {
        JanNormalTick(p,t);
        JanStoneRoundEnd(p,t);
        JanMachineEnd(p,t);
        ref var a=ref Fx(p).Arsenal;
        if(a.Breath>0)a.Breath--;
        if(a.CapTurns>0)a.CapTurns--;
        if(a.ColdTurns>0)a.ColdTurns--;
        foreach(var q in Team(p==Mine))
            if(q!=p && !q.Died && Fx(q).Arsenal.Loaded)
                Fx(q).Arsenal.Missiles=Math.Min(30,Fx(q).Arsenal.Missiles+3);
    }

    // 友情 (forum-152843, #3116). Ammunition and the launch counter survive switches.
    private struct ArsenalState
    {
        internal bool Loaded;
        internal uint LeftRound,GuardThrough;
        internal int Missiles,Axes,Launched,Cycle,Flame,Breath,CapTurns,Cap,ColdTurns,Cold;
    }

    private static void LoadArsenal(ref ArsenalState a)
    {
        a.Loaded=true;
        a.Missiles=30;
        a.Axes=1;
    }

    // 重建已消耗的弹药，不重复扣除实际 PP 或结算伤害。
    private void RestoreArsenal(SimEvent e,SpiritState p,SpiritState t)
    {
        if(e.Follow)return;
        ref var a=ref Fx(p).Arsenal;
        ref var b=ref Fx(t).Arsenal;
        if(e.Move<0)
        {
            ArsenalExit(p,t);
            if(a.Loaded)a.LeftRound=e.Round;
            if(BattleState.Find(Team(e.Mine),-e.Move) is {} next && Talent(next,50))
            {
                ref var arriving=ref Fx(next).Arsenal;
                if(!arriving.Loaded)LoadArsenal(ref arriving);
                else if(arriving.LeftRound>0 && e.Round>arriving.LeftRound)
                    arriving.Missiles=Math.Min(30,arriving.Missiles+3*(int)(e.Round-arriving.LeftRound));
            }
            return;
        }
        if(!Talent(p,50) || e.Missed)return;
        if(!a.Loaded)LoadArsenal(ref a);
        int elapsed=Math.Max(0,(int)State.Round-(int)e.Round+1);
        switch(e.Move)
        {
            case 3112:
                a.GuardThrough=e.Round+5;
                break;
            case 3113:
                if(a.Axes>0)a.Axes--;
                if(a.Missiles>=2)
                {
                    Launch(ref a,2);
                    b.Cap=250-5*a.Missiles;
                    b.CapTurns=Math.Max(0,5-elapsed);
                }
                break;
            case 3114 when e.TargetLoss>0:
                bool full=e.AxePpBefore is int pp && pp>=catalog.Skill(3113)!.PpMax;
                b.Cold=full?90:50;
                b.ColdTurns=Math.Max(0,(full?6:5)-elapsed);
                break;
            case 3115:
                LaunchColdStore(ref a,out _);
                break;
        }
        if(e.Round>0 && e.Round<=a.GuardThrough && (e.Facts==0?e.DefeatedTarget:(e.Facts&SimEvent.HitFacts.Knockout)!=0))
            ResupplyArsenal(ref a);
    }

    private void ArsenalExit(SpiritState old,SpiritState opponent)
    {
        ref var a=ref Fx(old).Arsenal;
        ref var b=ref Fx(opponent).Arsenal;
        a.Flame=a.Breath=a.ColdTurns=a.CapTurns=0;
        a.GuardThrough=0;
        b.Breath=b.ColdTurns=b.CapTurns=0;
    }

    private bool ArsenalGuaranteed(SpiritState p,int id) =>
        id is 1647 or 3108 or 3109 or 3110 or 3112 or 3114 or 3115 or 3116 || id==3113 && Fx(p).Arsenal.Axes>0;

    private bool InterceptStatus(SpiritState p,byte status)
    {
        ref var a=ref Fx(p).Arsenal;
        if(a.Missiles<5 || AdviceControl.Immune(p,status,Field))return false;
        a.Missiles-=5; // Passive launches do not fill the axe counter.
        return true;
    }

    private int ArsenalDamage(SpiritState p,int amount,bool power)
    {
        ref var a=ref Fx(p).Arsenal;
        if(a.ColdTurns>0 && (!power || a.Cold==90))amount=Math.Max(1,amount-a.Cold);
        return power && a.CapTurns>0?Math.Min(a.Cap,amount):amount;
    }

    private void ArsenalAfter(SpiritState p,SpiritState t)
    {
        ref var a=ref Fx(p).Arsenal;
        if(a.Loaded && !p.Died)
        {
            if(t.Died && Has(p,3112))ResupplyArsenal(ref a);
            Heal(p,a.Missiles);
            Heal(p,a.Axes);
        }
        if(a.Breath>0 && !p.Died)Damage(p,80);
    }

    private static void ResupplyArsenal(ref ArsenalState a)
    {
        a.Missiles=Math.Min(30,a.Missiles+6);
        a.Axes=Math.Min(3,a.Axes+1);
    }

    private static int LaunchColdStore(ref ArsenalState a,out bool extra)
    {
        // 与实战 GaruruMissileMechanics 一致。12:27 R25/29/31 实耗 4、6、8。
        extra=false;
        if(a.Missiles==0)return 0;
        int fired=Launch(ref a,2*(1+a.Cycle));
        a.Cycle=(a.Cycle+1)%3;
        extra=a.Missiles>0;
        return extra?fired+Launch(ref a,2):fired;
    }

    private static int Launch(ref ArsenalState a,int count)
    {
        int fired=Math.Min(count,a.Missiles);
        a.Missiles-=fired;
        a.Launched+=fired;
        a.Axes=Math.Min(3,a.Axes+a.Launched/7);
        a.Launched%=7;
        return fired;
    }

    private void ArsenalMove(SpiritState p,SpiritState t,CombatSkill m)
    {
        ref var a=ref Fx(p).Arsenal;
        ref var b=ref Fx(t).Arsenal;
        var c=new MoveEffects(this,p,t,m,false);
        switch(m.Id)
        {
            case 3108:
                Up(p,6,2);
                Fx(p).Critical=true;
                c.Hit();
                break;
            case 1647: // 钢铁战嚎和狼嚎共用公式
            case 3109:
                if(!Clear(t))Bench(t==Mine,60*Positive(t));
                c.Hit(60*(Math.Max(0,p.Stages[1])+Math.Max(0,p.Stages[3])));
                break;
            case 3110:
                if(p.Stages[1]<3)Up(p,1);
                if(p.Stages[3]<3)Up(p,3);
                // 01-02 10:06 R11/R13 双防强化后分别为1、2级正强，实测波及60、90。
                int fixedHit=Math.Min(200,30+30*Positive(p));
                c.Fixed(fixedHit);
                Bench(t==Mine,fixedHit);
                c.Hit(Field is 0 or 21 or 100?0:Math.Min(50,25*Positive(p)));
                break;
            case 3111:
                switch(++b.Flame)
                {
                    case 1:
                        bool burned=Burn(t);
                        int hit=c.Hit();
                        if(!burned)c.Fixed(hit*3/10);
                        break;
                    case 2:
                        if(t.StageLockTurns==0)Invert(t);
                        Fx(p).Critical=true;
                        Slot(t,Fx(t).Previous,-2);
                        c.Hit();
                        break;
                    default:
                        b.Flame=0;
                        c.Hit();
                        QueueExpel(t);
                        Heal(p,200);
                        break;
                }
                break;
            case 3112:
                c.Protect(6);
                Heal(p,p.MaxHp*3/5);
                CallField(p,15,6);
                break;
            case 3113:
                bool axe=a.Axes>0;
                if(axe){a.Axes--; Slot(t,Fx(t).LastActive,-4);}
                if(a.Missiles>=2)
                {
                    Launch(ref a,2);
                    Heal(p,120);
                    b.CapTurns=5;
                    b.Cap=250-5*a.Missiles;
                }
                c.Hit(120*(t.MaxHp-t.Hp)/t.MaxHp,rate:axe?2:1);
                break;
            case 3114:
                CallField(p,3,6);
                bool frozen=c.Control(4);
                int pp=PpOf(p,3113);
                Slot(p,3113,1);
                if(!frozen)
                {
                    // 2027-01-01 15:08 R37 目标上限653，实扣及回复均为163。旧资料为20%。
                    int drain=Math.Min(200,t.MaxHp/4);
                    c.Fixed(drain);
                    Heal(p,drain);
                    bool full=pp==PpOf(p,3113);
                    b.Cold=full?90:50;
                    b.ColdTurns=full?6:5;
                }
                break;
            case 3115:
                int fired=LaunchColdStore(ref a,out bool extra);
                // R31 械龙限伤90，实扣90后再扣99。固伤按威力前662精力的15%算。
                int additional=extra?Math.Min(120,t.Hp*15/100):0;
                if(extra)c.Delete(2);
                c.Hit(30*fired);
                if(additional>0 && !t.Died)c.Fixed(additional);
                break;
            case 3116:
                b.Breath=4;
                int before=PpOf(p,3115);
                c.Refund();
                bool force=PpOf(p,3115)==before;
                Clear(t,force);
                if(t.StageLockTurns==0 && (force || !t.ImmuneDebuff))Up(t,1,-1);
                c.Hit();
                break;
        }
    }
}

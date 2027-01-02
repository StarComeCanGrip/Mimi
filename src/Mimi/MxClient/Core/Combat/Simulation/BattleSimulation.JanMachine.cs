using System;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private struct JanMachineState
    {
        internal int Shell, RepairCasts, BladeCasts, MissileHp, FollowLeft;
        internal int HealCutTurns, HealCutPercent, OrderTurns, Order, Provocation;
        internal uint FollowRound, LastOrderHit;
        internal bool RepairActive, RepairHeal, CurseNext, Follow;
        internal ushort PulseHp;
        internal int[]? PulseStages;
        internal int Changes, InvasionMove, InvasionTurns, InvasionCut;
    }

    private static bool JanMachineRule(int id) => id is 1305 or 1493 or 1522 or 1525 or 1538 or 1539 or 1645 or >=2352 and <=2354 or >=3286 and <=3288 or >=2983 and <=2985;

    private void JanMachineMove(SpiritState p, SpiritState t, CombatSkill m, int enemy, bool first, bool miss)
    {
        ref var a = ref Fx(p).JanMachine;
        ref var b = ref Fx(t).JanMachine;
        var c = new MoveEffects(this, p, t, m, miss);
        switch (m.Id)
        {
            case 2983:
                if(a.PulseStages==null)
                {
                    Heal(p,p.MaxHp/2);
                    a.PulseHp=p.Hp;
                    a.PulseStages=(int[])p.Stages.Clone();
                }
                c.Protect(5,true,15);
                p.Hp=a.PulseHp;
                a.PulseStages.CopyTo(p.Stages,0);
                break;
            case 2984:
                if(miss)break;
                bool failed=!c.Control(2) && !Clear(t,Items(p)==0,true);
                c.Fixed(80+(t.MaxHp-t.Hp)/10);
                c.Delete(failed?2:1);
                if(enemy>0 && Attack(enemy)){a.InvasionMove=enemy;a.InvasionTurns=2;}
                else if(enemy>0)b.InvasionCut=2;
                break;
            case 2985:
                c.Refund();
                int levels=StageTotal(p);
                if(levels==0)
                {
                    if(p.StageLockTurns==0)Up(p,0,Math.Min(3,1+Positive(t)));
                    Slot(t,Fx(t).LastActive,-3);
                }
                else if(Clear(p,true,true))Shield(p,Math.Min(300,50+75*levels),ShieldMode.Replace);
                int shot=c.Hit()*3/10;
                if(Field==15)Bench(t==Mine,shot);
                else c.Fixed(shot);
                break;
            case 1305:
                CallField(p, 4, 3);
                c.Repeat(2);
                Pulse(p, t, 1305);
                break;
            case 1493:
                c.Protect(4);
                Heal(p,p.MaxHp/2);
                Up(p,1);
                Up(p,3);
                break;
            case 1522:
                if(miss)break;
                if(!c.Control())Up(p,0,2);
                c.Hit();
                break;
            case 1525:
                if(t.Hp<200)c.Fixed(999);
                else c.Hit();
                break;
            case 1538:
                c.Protect(4,true);
                Heal(p,p.MaxHp*45/100);
                Up(p,1);
                Up(p,3);
                break;
            case 1539:
                if(miss)break;
                Up(p,2);
                c.Delete();
                c.Refund();
                c.Hit();
                break;
            case 1645:
                if (miss) break;
                c.Refund();
                if (!c.Control(11)) Slot(t, Fx(t).LastActive, -3);
                b.CurseNext = true;
                break;
            case 2352:
                a.RepairActive = true;
                a.RepairCasts++;
                Guard(p, m.Id, 5, false);
                a.Shell = 5;
                Heal(p, p.MaxHp * 40 / 100);
                if (a.RepairCasts % 2 == 0) a.RepairHeal = true;
                break;
            case 2353:
                if (miss && !a.Follow) break;
                if (!a.Follow)
                {
                    a.FollowLeft = 2;
                    a.FollowRound = State.Round + 2;
                    if (c.Control(7)) c.Fixed(999);
                }
                else if (t.Hp * 10 <= a.MissileHp * 7)
                {
                    c.Delete(2);
                    c.Fixed((t.MaxHp - t.Hp) * 8 / 100);
                }
                else Slot(p, 2354, 1);
                a.MissileHp = t.Hp;
                c.Hit();
                break;
            case 2354:
                if (miss) break;
                CallField(p, 15, 5);
                Fx(p).Critical |= ++a.BladeCasts % 3 == 0;
                int repairPp = Math.Min(3, PpOf(p, 2352));
                for (int i = 0; i < repairPp && !t.Died; i++) c.Fixed(100 - 12 * repairPp);
                int bladeHit = c.Hit();
                if (a.RepairHeal)
                {
                    Cleanse(p);
                    Heal(p, bladeHit * 30 / 100);
                    c.Delete();
                    a.RepairHeal = false;
                }
                break;
            case 3286:
                c.Protect(6, true);
                CallField(p, 15, 6);
                Heal(p, p.MaxHp / 2);
                a.OrderTurns = 6;
                break;
            case 3287:
                if (miss) break;
                if (!c.Control(2))
                {
                    b.HealCutTurns = 3;
                    b.HealCutPercent = first ? 30 : 20;
                }
                if (first) Fx(p).WindDodge = true;
                c.Fixed(20 + 15 * a.Provocation);
                JanMachineOrder(p, t, c, enemy, false);
                break;
            case 3288:
                if (miss) break;
                Heal(p, 50 + 30 * a.Provocation);
                if (a.Provocation >= 5) c.Refund();
                a.Provocation = 0;
                JanMachineOrder(p, t, c, enemy, true);
                c.Hit();
                break;
        }
    }

    private void JanMachineOrder(SpiritState p, SpiritState t, MoveEffects cast, int enemy, bool damage)
    {
        ref var f = ref Fx(p).JanMachine;
        int order = f.Order;
        f.Order = 0;
        Slot(t, enemy, -order);
        int fixedHit = Math.Min(200, (t.MaxHp - t.Hp) / 5);
        for (int i = 0; i < order && !t.Died; i++) cast.Fixed(fixedHit);
        if (order >= 3) OtherPp(p, 0, 1);
        else if (order == 2)
            foreach (ushort id in p.SkillIds)
                if (id != 0 && Attack(id) != damage) Slot(p, id, 1);
    }

    private HitRule JanMachineAccuracy(SpiritState p, int id, HitRule rule) =>
        id is 1305 or 2983 or 2985 || (id is 3287 or 3288) && Fx(p).JanMachine.Provocation > 0 ? HitRule.Guaranteed :
        id==2984?HitRule.Normal:rule;

    private void JanMachineFinish(SpiritState p, SpiritState t, bool activeCast)
    {
        if(activeCast && Carries(p,2983))
        {
            ref var f=ref Fx(p).JanMachine;
            if(Attack(Fx(p).LastActive))
            {
                if(Has(p,2983) && f.Changes>0 && !p.Died)Damage(t,Math.Min(200,t.MaxHp*f.Changes/10));
                f.Changes=0;
            }
            else f.Changes++;
        }
        if (activeCast && Talent(p, 73) && catalog.Skill((uint)Fx(p).LastActive) is { DamageType: 3 } change)
            Damage(t, Math.Min(90, 3 * change.PpMax), element:change.Property);
    }

    private void JanMachinePower(SpiritState p, CombatSkill m, ref int bonus, ref double rate)
    {
        if (Talent(p, 72) && m.Property == 17) rate *= 1.25;
        if (Talent(p, 73) && m.PowerValue <= 100) bonus += Math.Min(90, 3 * m.PpMax);
        if (Fx(p).JanMachine.RepairActive && (State.Round + 1) % 4 == 0) rate *= 1.5;
    }

    private int JanMachineDamage(SpiritState target, SpiritState source, int amount, bool power)
    {
        ref var f = ref Fx(target).JanMachine;
        if(Has(target,2983))amount=amount*Math.Max(0,100-10*(System.Linq.Enumerable.Count(target.SkillIds,id=>id>0 && Attack(id))))/100;
        if (power)
        {
            if (f.Shell > 0 && !Fx(source).Lucifer.ActedFirst) amount = amount * 70 / 100;
            if (f.RepairActive && (State.Round + 1) % 3 == 0) amount /= 2;
        }
        if (f.OrderTurns > 0)
        {
            f.Provocation = Math.Min(5, f.Provocation + 1);
            uint round = State.Round + 1;
            if (f.LastOrderHit != round)
            {
                f.LastOrderHit = round;
                amount /= 2;
                Bind(source);
            }
        }
        return Math.Max(1, amount);
    }

    private double JanMachineHealing(SpiritState p)
    {
        ref var f = ref Fx(p).JanMachine;
        return (f.HealCutTurns > 0 ? (100 - f.HealCutPercent) / 100d : 1)*(f.InvasionCut>0?.8:1);
    }

    private void JanMachineEnd(SpiritState p, SpiritState t)
    {
        ref var f = ref Fx(p).JanMachine;
        uint round = State.Round + 1;
        if (f.FollowLeft > 0 && round >= f.FollowRound && !p.Died && !t.Died && catalog.Skill(2353) is {} repeat)
        {
            f.Follow = true;
            f.FollowLeft--;
            f.FollowRound = round + 1;
            JanMachineMove(p, t, repeat, Fx(t).LastSkill, false, false);
            f.Follow = false;
        }
        if (!p.Died && f.OrderTurns > 0 && Fx(p).LastActiveRound == round && Fx(t).LastActiveRound == round &&
            catalog.Skill((uint)Fx(p).LastActive) is {} own && catalog.Skill((uint)Fx(t).LastActive) is {} rival)
        {
            f.Order = Math.Min(3, f.Order + ((own.DamageType == 3) == (rival.DamageType == 3) ? 1 : 0)
                + (own.Speed == rival.Speed ? 1 : 0) + (own.Property == rival.Property ? 1 : 0));
        }
        if (f.HealCutTurns > 0) f.HealCutTurns--;
        if(f.InvasionCut>0)f.InvasionCut--;
        if(f.InvasionTurns>0)f.InvasionTurns--;
        if (f.Shell > 0) f.Shell--;
        if (f.OrderTurns > 0) f.OrderTurns--;
    }

    private void JanMachineExit(SpiritState p)
    {
        ref var f = ref Fx(p).JanMachine;
        f.Shell = f.FollowLeft = f.OrderTurns = f.HealCutTurns = f.Order = f.Provocation = 0;
        f.RepairActive = false;
        f.Changes=f.InvasionCut=f.InvasionTurns=0;
    }

    private void JanMachineEnter(SpiritState old, SpiritState next)
    {
        if (!Fx(old).JanMachine.CurseNext) return;
        Fx(old).JanMachine.CurseNext = false;
        Curse(next);
    }
}

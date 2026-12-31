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
    }

    private static bool JanMachineRule(int id) => id is 1305 or 1645 or >=2352 and <=2354 or >=3286 and <=3288;

    private void JanMachineMove(SpiritState p, SpiritState t, CombatSkill m, int enemy, bool first, bool miss)
    {
        ref var a = ref Fx(p).JanMachine;
        ref var b = ref Fx(t).JanMachine;
        var c = new MoveEffects(this, p, t, m, miss);
        switch (m.Id)
        {
            case 1305:
                CallField(p, 4, 3);
                c.Repeat(2);
                Pulse(p, t, 1305);
                break;
            case 1645:
                if (miss) break;
                c.Refund();
                if (!c.Control(7)) Slot(t, Fx(t).LastSkill, -3);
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
        id == 1305 || (id is 3287 or 3288) && Fx(p).JanMachine.Provocation > 0 ? HitRule.Guaranteed : rule;

    private void JanMachineFinish(SpiritState p, SpiritState t, bool activeCast)
    {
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
        return f.HealCutTurns > 0 ? (100 - f.HealCutPercent) / 100d : 1;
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
        if (f.Shell > 0) f.Shell--;
        if (f.OrderTurns > 0) f.OrderTurns--;
    }

    private void JanMachineExit(SpiritState p)
    {
        ref var f = ref Fx(p).JanMachine;
        f.Shell = f.FollowLeft = f.OrderTurns = f.HealCutTurns = f.Order = f.Provocation = 0;
        f.RepairActive = false;
    }

    private void JanMachineEnter(SpiritState old, SpiritState next)
    {
        if (!Fx(old).JanMachine.CurseNext) return;
        Fx(old).JanMachine.CurseNext = false;
        if (!RejectStatus(next, 10)) next.Buffs.Add(new BuffInfo(10, 1, 0));
    }
}

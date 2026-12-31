using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private const int WheelMaze = 14;
    private const uint WheelEntryGuard = 0x80010000u + 109;

    private struct WheelVisit
    {
        internal int Recorded, DamageSegments, OpposingMove;
        internal uint PpAtRoundEnd, GuardRound, DeletePpRound, RepeatRound;
        internal bool EntryActive, HasPpSnapshot, Echoing;
    }

    private static bool WheelTalent(SpiritState p) => p.Id == 3317 && Talent(p, 109);

    private bool WheelAimed(SpiritState p) => Fx(p).Ladder.Visit.Wheel.Recorded * 100L > p.MaxHp * 65L;

    private void WheelEnter(SpiritState p, bool opening, bool observed)
    {
        if (opening || !WheelTalent(p)) return;
        Fx(p).Ladder.Visit.Wheel.EntryActive = true;
        if (!observed) GrantImmunity(p, WheelEntryGuard, 1);
    }

    private void WheelLeave(SpiritState p, SpiritState? next, bool observed)
    {
        if (!observed && WheelTalent(p))
            for (int stat = 0; stat < p.Stages.Length; stat++)
            {
                if (p.Stages[stat] <= 0) continue;
                p.Stages[stat] = 0;
                if (next != null) Up(next, stat);
            }
        ref var f = ref Fx(p);
        f.Ladder.Visit.Wheel = default;
        if (f.RepeatId == 3700) f.RepeatLeft = 0;
    }

    private int WheelCost(SpiritState p, SpiritState t) =>
        Fx(p).Ladder.Visit.Wheel.EntryActive || Fx(t).Ladder.Visit.Wheel.EntryActive && !t.Died ? 1 : 0;

    private void WheelBeforeCast(SpiritState p, SpiritState t, int id, int enemy)
    {
        Fx(p).Ladder.Visit.Wheel.OpposingMove = enemy;
        if (Attack(id) || WheelCost(p, t) == 0) return;
        var positives = Enumerable.Range(0, p.Stages.Length).Where(stat => p.Stages[stat] > 0).ToArray();
        if (positives.Length != 0)
            p.Stages[positives[Sample(p == Mine, positives.Length, 109)]] = 0;
    }

    private void WheelAfterCast(SpiritState p, SpiritState t, CombatSkill m)
    {
        if (Fx(t).Ladder.Visit.Wheel.DeletePpRound != State.Round + 1) return;
        int slot = Array.IndexOf(p.SkillIds, (ushort)m.Id);
        if (slot >= 0) Change(p, slot, -1, ownUse: true);
    }

    private void WheelPowerHit(SpiritState p, SpiritState t, CombatSkill m, int relation, int hit)
    {
        ref var f = ref Fx(p);
        ref var v = ref f.Ladder.Visit;
        if (f.LastActive != m.Id || f.RepeatId != 3700 || f.RepeatLeft == 0 || v.Follow ||
            f.Duel.Repeat || v.SecondStrike || v.Wheel.RepeatRound == State.Round + 1 || p.Died) return;
        if (relation < 0) OtherPp(p, 3700, 1);
        if (hit < 120)
        {
            if (v.Wheel.Recorded * 2L > p.MaxHp) Up(p, 2);
        }
        else
            Slot(t, v.Wheel.OpposingMove, -Math.Max(1, t.Stages.Count(stage => stage > 0)));
    }

    private void WheelRecordDamage(SpiritState p, int amount)
    {
        if (amount <= 0 || !Carries(p, 3699) || p != Mine && p != Rival) return;
        ref var w = ref Fx(p).Ladder.Visit.Wheel;
        w.Recorded += amount;
        w.DamageSegments++;
    }

    private void WheelEchoHeal(SpiritState p, int amount)
    {
        if (amount <= 0 || State.CombatType == 2 || p != Mine && p != Rival ||
            Fx(p).Ladder.Visit.Wheel.Echoing) return;
        var other = p == Mine ? Rival : Mine;
        ref var w = ref Fx(other).Ladder.Visit.Wheel;
        if (!WheelTalent(other) || !Has(other, 3699) || w.GuardRound == State.Round + 1) return;
        w.Echoing = true;
        Heal(other, Math.Min(90, amount));
        w.Echoing = false;
    }

    private void WheelFieldChanged(int previous, int next)
    {
        if (previous != WheelMaze || next == WheelMaze) return;
        if (Has(Mine, 3699)) Up(Mine, 3);
        if (Has(Rival, 3699)) Up(Rival, 3);
    }

    private void WheelRoundStart(SpiritState p)
    {
        ref var w = ref Fx(p).Ladder.Visit.Wheel;
        int segments = w.DamageSegments;
        w.DamageSegments = 0;
        if (p.Died || !Has(p, 3699) || w.GuardRound == State.Round + 1 || segments < 2) return;
        int amount = 50 * segments;
        Bench(p != Mine, amount);
        foreach (var ally in Team(p == Mine))
            if (ally != p) Heal(ally, amount);
    }

    private void WheelRoundEnd(SpiritState p)
    {
        if (p.Died || !WheelTalent(p) || !Carries(p, 3699)) return;
        ref var w = ref Fx(p).Ladder.Visit.Wheel;
        uint snapshot = 0;
        bool fell = false;
        for (int slot = 0; slot < Math.Min(4, p.SkillIds.Length); slot++)
        {
            int shift = slot * 8;
            int pp = p.KnownPpAt(slot) ?? byte.MaxValue;
            int previous = (int)((w.PpAtRoundEnd >> shift) & 255);
            fell |= pp != 255 && previous != 255 && previous - pp >= 3;
            snapshot |= (uint)pp << shift;
        }
        if (Has(p, 3699) && w.GuardRound != State.Round + 1 && w.HasPpSnapshot && fell)
            w.DeletePpRound = State.Round + 2;
        w.PpAtRoundEnd = snapshot;
        w.HasPpSnapshot = true;
    }

    private void WheelMove(SpiritState p, SpiritState t, CombatSkill m, int enemy, bool miss)
    {
        var cast = new MoveEffects(this, p, t, m, miss);
        if (m.Id == 1354)
        {
            Fx(p).WindDodge = true;
            cast.Hit();
            return;
        }
        if (miss) return;
        ref var f = ref Fx(p);
        ref var wheel = ref f.Ladder.Visit.Wheel;
        switch (m.Id)
        {
            case 3699:
                Cleanse(p);
                Heal(p, p.MaxHp / 2);
                Guard(p, m.Id, 6, true);
                wheel.GuardRound = State.Round + 1;
                CallField(p, WheelMaze, 6);
                break;
            case 3700:
                if (!f.Ladder.Visit.Follow)
                {
                    wheel.RepeatRound = State.Round + 1;
                    cast.Repeat(2);
                    int count = p.SkillIds.Count(id => id > 0 && Attack(id)) + t.SkillIds.Count(id => id > 0 && Attack(id));
                    cast.Fixed(25 * count);
                }
                cast.Hit(wheel.Recorded * 15 / 100);
                break;
            case 3701:
                bool aimed = WheelAimed(p);
                if (!cast.Control(11)) cast.Delete();
                Up(p, 6);
                Bench(p != Mine, Math.Min(90, 30 * p.Stages.Count(stage => stage > 0)));
                if (Field != WheelMaze)
                {
                    if (BloodRules.IsEnvironment(Field, catalog)) CallField(p, WheelMaze, FieldTime + 2);
                    else if (Field != 0) Slot(t, enemy, -2);
                }
                if (cast.Hit(aimed ? 30 : 0) > 0 && t.Died) QueueExpel(p);
                break;
        }
    }
}

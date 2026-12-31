using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private struct WuState
    {
        internal bool Marked, Survived, SavedThisCast, CastingPower, MarkedPower, Expelled;
        internal bool ActionProgress, WeakProgress, ResistProgress, StartGlow, Dodge;
        internal int Layers, Uses, RecordedElement, GlowLeft, EnemySegments, BonusPower, CastBonus;
        internal uint ProtectThrough, ImmuneRound, HealThrough, CriticalRound, RecordRound, LockRound;
    }

    private uint WuRound => State.Round + 1;

    internal (float, float) WuFeatures(SpiritState p, SpiritState t) =>
        (Fx(p).Wu.Layers / 4f, Fx(t).Wu.Marked ? 1f : 0f);

    private void InitializeWu()
    {
        for (int side = 0; side < 2; side++)
        {
            var team = Team(side == 0);
            var opponents = Team(side != 0);
            foreach (var pet in team)
            {
                ref var wu = ref Fx(pet).Wu;
                wu.Marked = pet.WuShengMarked;
                if (pet.Id != 3316) continue;
                wu.Survived = opponents.Any(q => q.WuShengSurvivalSourceIndex == pet.Index);
                wu.Layers = Math.Clamp(pet.ZhanYe, 0, 4);
                wu.ActionProgress = pet.ZhanActionProgressStates == 2;
                wu.WeakProgress = pet.ZhanWeakProgressStates == 2;
                wu.ResistProgress = pet.ZhanResistProgressStates == 2;
                var guard = pet.Guards.FirstOrDefault(g => g.SkillId == 3694 && g.Active && !g.CountdownUnknown);
                if (guard != null && guard.Turns > 0) wu.ProtectThrough = State.Round + (uint)guard.Turns;
            }
        }
    }

    private bool WuExpulsionImmune(SpiritState pet) => Fx(pet).Wu.ProtectThrough >= WuRound;

    private bool WuSuppressChanceCritical() =>
        !Mine.Died && WuExpulsionImmune(Mine) || !Rival.Died && WuExpulsionImmune(Rival);

    private bool WuStatusImmune(SpiritState pet, byte status) =>
        pet.Id == 3316 && status == 8 || Fx(pet).Wu.ImmuneRound == WuRound || WuExpulsionImmune(pet);

    private bool WillWuDodge(SpiritState pet) => Fx(pet).Wu.Dodge;

    private int WuInitiative(SpiritState pet, SpiritState target, int skill, int priority) =>
        Talent(pet,108) && skill > 0 && !Fx(pet).Duel.Repeat && Fx(target).Wu.Marked
            ? Math.Min(15, priority + (skill == 3695 ? 3 : 2)) : priority;

    private void WuSwitch(SpiritState old, SpiritState next, SpiritState foe, bool voluntary)
    {
        if (Talent(foe,108) && !foe.Died && !old.Died) Fx(old).Wu.Marked = true;
        if (old.Id == 3316 && Fx(foe).Wu.LockRound == WuRound) Fx(foe).Wu.LockRound = uint.MaxValue;
        ref var wu = ref Fx(old).Wu;
        if (wu.LockRound != 0 && old.StageLockTurns == byte.MaxValue) old.StageLockTurns = 0;
        wu = new WuState { Marked = wu.Marked, Survived = wu.Survived };
        if (Fx(next).Wu.Marked) WuLowerDefense(next);
        if (voluntary) WuAction(next);
    }

    private bool WuLowerDefense(SpiritState target)
    {
        if (target.ImmuneDebuff || target.StageLockTurns > 0) return false;
        int before = target.Stages[1];
        Up(target, 1, -1);
        return target.Stages[1] < before;
    }

    private void WuProgress(SpiritState pet, ref bool progress)
    {
        if (pet.Id!=3316 || !Carries(pet, 3694)) return;
        progress = !progress;
        if (!progress) Fx(pet).Wu.Layers = Math.Min(4, Fx(pet).Wu.Layers + 1);
    }

    private void WuAction(SpiritState pet) => WuProgress(pet, ref Fx(pet).Wu.ActionProgress);

    private double WuHealing(SpiritState pet) => 1 + Fx(pet).Wu.Layers * .05;

    private int WuMitigate(SpiritState target, SpiritState source, int amount, bool power)
    {
        int layers = Fx(target).Wu.Layers;
        if (power && layers > 0) return Math.Max(1, amount * (100 - Math.Min(40, 25 + 5 * layers)) / 100);
        if (!power && WuExpulsionImmune(target))
            return Math.Max(1, amount - 50 - 10 * Team(source == Mine).Count(p => Fx(p).Wu.Marked));
        return amount;
    }

    private bool WuDamageBlocked(SpiritState target) => Fx(target).Wu.SavedThisCast;

    private bool WuSave(SpiritState target, SpiritState source)
    {
        ref var wu = ref Fx(target).Wu;
        if (!Talent(target,108) || wu.Survived) return false;
        wu.Survived = wu.SavedThisCast = true;
        Fx(source).Wu.Marked = true;
        return true;
    }

    private void WuReceived(SpiritState target, SpiritState source, bool power, int relation, int amount, bool self)
    {
        if (self || amount <= 0) return;
        ref var wu = ref Fx(target).Wu;
        if (wu.StartGlow) wu.EnemySegments++;
        if (!power) return;
        if (relation > 0) WuProgress(target, ref wu.WeakProgress);
        if (relation < 0) WuProgress(source, ref Fx(source).Wu.ResistProgress);
    }

    private static bool WuPowerSkill(CombatSkill? move) => move?.DamageType is 1 or 2;

    private CombatSkill? WuOpponentSkill(int enemy) => enemy > 0 ? catalog.Skill((uint)enemy) : null;

    private HitRule WuAccuracy(SpiritState p, SpiritState t, CombatSkill move, int enemy, bool active, HitRule rule)
    {
        if (active && Talent(p,108) && Fx(t).Wu.Marked && WuPowerSkill(move)) return HitRule.Guaranteed;
        return move.Id switch
        {
            3194 or 3694 or 3697 or 3698 => HitRule.Guaranteed,
            3695 => WuPowerSkill(WuOpponentSkill(enemy)) ? HitRule.Guaranteed : HitRule.Normal,
            3696 => p.Hp < t.Hp ? HitRule.Guaranteed : HitRule.Normal,
            _ => rule
        };
    }

    private void BeginWuCast(SpiritState p, SpiritState t, CombatSkill move, int enemy, bool active, bool miss)
    {
        ref var wu = ref Fx(p).Wu;
        if (!active || p.Id!=3316) return;
        wu.CastingPower = WuPowerSkill(move);
        bool marked = Talent(p,108) && Fx(t).Wu.Marked;
        if (marked) wu.ImmuneRound = WuRound;
        wu.MarkedPower = wu.CastingPower && marked && !miss;
        if (wu.MarkedPower || wu.CastingPower && wu.CriticalRound == WuRound) Fx(p).Critical = true;
        wu.CastBonus = wu.BonusPower;
        wu.BonusPower = 0;
        if (move.Id == 3695) wu.GlowLeft = 0;
    }

    private void FinishWuCast(SpiritState p, SpiritState t, CombatSkill move, int enemy, bool active, bool miss)
    {
        ref var wu = ref Fx(p).Wu;
        if (wu.MarkedPower)
        {
            OtherPp(t, 0, -2);
            OtherPp(p, (int)move.Id, 1);
            Fx(t).Wu.Marked = false;
        }
        wu.MarkedPower = wu.CastingPower = false;
        wu.CastBonus = 0;
        wu.SavedThisCast = Fx(t).Wu.SavedThisCast = false;
    }

    private void WuPower(SpiritState p, SpiritState t, CombatSkill move, ref int bonus, ref int offense, ref double rate)
    {
        ref var wu = ref Fx(p).Wu;
        if (!wu.CastingPower || Fx(p).LastSkill != move.Id) return;
        bonus += 15 * wu.Layers + wu.CastBonus;
        if (WuExpulsionImmune(p) && t.Shield > 0) offense = 1;
        if (wu.MarkedPower) rate *= 1.2;
    }

    private int WuRelation(SpiritState p, CombatSkill move, int relation) =>
        move.Id == 3696 && Fx(p).Wu.Layers >= 2 ? Math.Max(0, relation) : relation;

    private void WuAttackHeal(SpiritState p, int hit)
    {
        if (Fx(p).Wu.HealThrough >= WuRound) Heal(p, Math.Min(120, 40 + hit * 30 / 100));
    }

    private void ResolveWuMove(SpiritState p, SpiritState t, CombatSkill move, int enemy, bool first, bool miss)
    {
        if (miss) return;
        ref var wu = ref Fx(p).Wu;
        var cast = new MoveEffects(this, p, t, move, false);
        var opponents = Team(p != Mine);
        switch (move.Id)
        {
            case 3694:
                Cleanse(p);
                Heal(p, p.MaxHp / 2);
                Guard(p, 3694, 6, false);
                Summon(11, 6);
                wu.ProtectThrough = WuRound + 5;
                break;
            case 3697:
                int fixedHit = Math.Min(150, (Stat(p, 0) * 15 + t.Shield * 30) / 100);
                cast.Fixed(fixedHit);
                Heal(p, fixedHit);
                wu.HealThrough = WuRound + 2;
                int layers = wu.Layers;
                if (t.Stages.Any(stage => stage > 0 && stage >= layers))
                {
                    Clear(t,force:true);
                    if (t.StageLockTurns <= 1)
                    {
                        t.StageLockTurns = byte.MaxValue;
                        Fx(t).Wu.LockRound = WuRound;
                    }
                }
                else Cleanse(p);
                wu.RecordRound = WuRound;
                if (!first && Fx(t).LastActiveRound == WuRound)
                {
                    WuRecordElement(p, t, move, Fx(t).LastActive);
                    if (WuPowerSkill(WuOpponentSkill(enemy))) wu.CriticalRound = WuRound + 1;
                    else if (WuOpponentSkill(enemy)?.DamageType == 3 && wu.Layers > 0)
                    {
                        wu.Layers--;
                        int slot = Enumerable.Range(0, t.SkillIds.Length)
                            .Where(i => t.SkillIds[i] != 0 && t.KnownPpAt(i) > 0 && !PpImmunity.Contains(t.SkillIds[i]))
                            .DefaultIfEmpty(-1).MinBy(i => i < 0 ? 0 : t.KnownPpAt(i));
                        if (slot >= 0) Change(t, slot, -2);
                        if (!wu.Expelled && QueueExpel(t)) wu.Expelled = true;
                    }
                }
                break;
            case 3696:
                bool lowered = WuLowerDefense(t);
                Slot(t, Fx(t).Previous, lowered ? -2 : -4);
                if (!lowered) Summon(11, 3);
                if (wu.Layers >= 2 && Empty(t) > 0)
                    foreach (var id in p.SkillIds)
                        if (id != move.Id && WuPowerSkill(catalog.Skill(id))) Slot(p, id, 1);
                int hit = cast.Hit(Math.Min(110, 15 * ++wu.Uses));
                if (p.Hp <= t.Hp) wu.BonusPower = 80;
                else cast.Fixed(Math.Min(120, (t.MaxHp - t.Hp) / 4));
                WuAttackHeal(p, hit);
                break;
            case 3698:
                int result = cast.Hit(Math.Min(130, 30 * opponents.Count(q => q != t && Fx(q).Wu.Marked)));
                cast.Delete(Empty(p) > 0 || Empty(t) > 0 ? 2 : 1);
                cast.Control(8);
                cast.Refund();
                int relation = BattleMatchup.Relation(wu.RecordedElement, catalog.Spirit(t.Id), Field, false);
                if (BattleDamageCalculator.Power(p.Level, 120, Stat(p, 0), Stat(t, 1),
                    p.Stages[0], t.Stages[1], Math.Pow(2, relation)) is {} range)
                    cast.Fixed(Math.Min(200, BattleDamageCalculator.ResolvePower(range, DamageRoll(p), false, 100)));
                if (wu.Layers == 4)
                {
                    if (Empty(t) < 2) Shield(t, 30, ShieldMode.Stack);
                    else if (State.CombatType != 2)
                    {
                        wu.Layers -= 2;
                        cast.Fixed(9999);
                        Heal(p, p.MaxHp / 4);
                        Slot(p, (int)move.Id, 1);
                    }
                }
                WuAttackHeal(p, result);
                break;
            case 3695:
                bool same = WuPowerSkill(WuOpponentSkill(enemy));
                if (same && wu.Layers == 4)
                {
                    wu.Layers = 0;
                    Heal(p, 80);
                    Fx(t).Wu.Marked = true;
                }
                if (!same) Slot(t, enemy, -2);
                WuAttackHeal(p, cast.Hit());
                wu.StartGlow = true;
                wu.EnemySegments = 0;
                break;
            case 3194:
                int dealt = cast.Hit();
                if (p.Index is 2 or 3)
                {
                    int amount = p.Index == 2 ? dealt / 2 : dealt * 30 / 100;
                    foreach (var q in opponents)
                    {
                        if (p.Index == 2 && q.Index > 3) continue;
                        if (q == t) cast.Fixed(amount);
                        else if (!q.Died) SplashOne(q, amount, t);
                    }
                }
                if (p.Index == Team(p == Mine).Max(q => q.Index)) cast.Delete();
                break;
        }
    }

    private void WuRecordElement(SpiritState p, SpiritState t, CombatSkill move, int enemy)
    {
        ref var wu = ref Fx(p).Wu;
        wu.RecordRound = 0;
        if (WuOpponentSkill(enemy)?.Property is not (10 or 11 or 19 or 20 or 21) ||
            WuOpponentSkill(enemy) is not {} observed) return;
        int element = observed.Property;
        wu.RecordedElement = element;
        int matching = t.SkillIds.Count(id => catalog.Skill(id)?.Property == element);
        new MoveEffects(this, p, t, move, false).Fixed(50 * matching);
    }

    private void WuEndRound(SpiritState p, SpiritState t, int enemy)
    {
        Fx(p).Wu.SavedThisCast=false;
        Fx(p).Wu.Dodge=false;
        ref var wu = ref Fx(p).Wu;
        if (wu.LockRound == WuRound && p.StageLockTurns == byte.MaxValue)
        {
            p.StageLockTurns = 0;
            wu.LockRound = 0;
        }
        if (wu.RecordRound == WuRound && Fx(t).LastActiveRound == WuRound && catalog.Skill(3697) is {} record)
            WuRecordElement(p, t, record, Fx(t).LastActive);
        if (wu.StartGlow)
        {
            wu.GlowLeft = Math.Min(4, 1 + (wu.EnemySegments + 1) / 2);
            wu.StartGlow = false;
            return;
        }
        if (wu.GlowLeft <= 0 || p.Died || t.Died || catalog.Skill(3695) is not {} move) return;
        wu.GlowLeft--;
        int active = Fx(p).LastActiveRound == WuRound ? Fx(p).LastActive : 0;
        bool power = WuPowerSkill(WuOpponentSkill(active));
        bool same = active>0 && enemy>0 && power==WuPowerSkill(WuOpponentSkill(enemy));
        if (!same && (WillWuDodge(t) || Fx(t).Dodge || Fx(t).WindDodge || Fx(t).HuntDodge)) return;
        if (!same) Slot(t, enemy, -2);
        if (WuOpponentSkill(active)?.DamageType == 3) wu.Dodge = true;
        bool previousCritical = Fx(p).Critical;
        Fx(p).Critical = false;
        WuAttackHeal(p, Power(p, t, move, power ? Math.Min(70, (p.MaxHp - p.Hp) * 15 / 100) : 0));
        Fx(p).Critical = previousCritical;
        Fx(t).Wu.SavedThisCast = false;
    }
}

using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private struct WuState
    {
        internal bool Marked, Survived, SavedThisCast, CastingPower, MarkedPower, Expelled;
        internal bool ActionProgress, WeakProgress, ResistProgress, DelayedResist, StartGlow, Dodge;
        internal int Layers, Uses, RecordedElement, GlowLeft, EnemySegments, BonusPower, CastBonus;
        internal bool NextPowerCritical, RenewedMark;
        internal uint ProtectThrough, ImmuneRound, HealThrough, RecordRound, LockRound;
    }

    private uint WuRound => State.Round + 1;

    private static WuState AfterWuExit(WuState previous) => new()
    {
        Marked = previous.Marked, Survived = previous.Survived,
        RecordedElement = previous.RecordedElement
    };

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
                wu.Marked |= pet.WuShengMarked;
                if (pet.Id != 3316) continue;
                wu.Survived |= opponents.Any(q => q.WuShengSurvivalSourceIndex == pet.Index);
                if (Carries(pet,3694) && (pet.ZhanYeStates != 0 || pet.ZhanYe != 0))
                {
                    wu.Layers = Math.Clamp(pet.ZhanYe, 0, 4);
                    wu.ActionProgress = pet.ZhanActionProgressStates == 2;
                    wu.WeakProgress = pet.ZhanWeakProgressStates == 2;
                    wu.ResistProgress = pet.ZhanResistProgressStates == 2;
                }
                var guard = pet.Guards.FirstOrDefault(g => g.SkillId == 3694 && g.Active && !g.CountdownUnknown);
                if (guard != null && guard.Turns > 0) wu.ProtectThrough = State.Round + (uint)guard.Turns;
            }
        }
    }

    // Rebuild counters from already settled events so an old replay does not
    // start each turn at zero layers. HP and PP still come from the snapshot.
    private void RestoreWu(SimEvent e, SimEvent? history)
    {
        var actor = BattleState.Find(Team(e.Mine), e.Actor);
        var target = BattleState.Find(Team(!e.Mine), e.Target);
        if (actor == null || target == null) return;
        ref var wu = ref Fx(actor).Wu;
        ref var defender = ref Fx(target).Wu;
        if (e.Move < 0)
        {
            if (Talent(target, 108) && e.EntryRound == null) wu.Marked = true;
            if (actor.Id == 3316) wu = AfterWuExit(wu);
            if (target.Id == 3316 && e.ForcedExit && e.EarlierOpponentCast()?.Move == 3697)
                defender.Expelled = true;
            // 选宠补位也是一次主动登场。EntryRound 只用于区分发生在哪个回合。
            if (!e.ForcedExit && BattleState.Find(Team(e.Mine), -e.Move) is {} next)
                WuAction(next);
            return;
        }
        if (actor.Id != 3316 && target.Id != 3316 || e.Move == 0) return;
        var skill = WuOpponentSkill(e.Move);
        if (!e.Missed && actor.Id == 3316 && !e.Follow)
        {
            if (WuPowerSkill(skill))
            {
                wu.NextPowerCritical = false;
                // 本次消耗的是出手前的魔障，威光赫奕在本次新赋予的魔障要保留。
                if (Talent(actor,108)) defender.Marked = false;
            }
            switch (e.Move)
            {
                case 3694:
                    wu.ProtectThrough = e.Round + 5;
                    break;
                case 3697:
                    wu.HealThrough = e.Round + 2;
                    if (e.OpponentCast(history) is {} recordedCast &&
                        WuRecordableElement(WuOpponentSkill(recordedCast.Move)) is > 0 and var element)
                        wu.RecordedElement = element;
                    if (e.EarlierOpponentCast() is {} opening)
                    {
                        if (WuPowerSkill(WuOpponentSkill(opening.Move))) wu.NextPowerCritical = true;
                        else if (WuOpponentSkill(opening.Move)?.DamageType == 3 && wu.Layers > 0) wu.Layers--;
                    }
                    break;
                case 3696:
                    wu.Uses++;
                    break;
                case 3695 when wu.Layers == 4 && e.OpponentCast(history) is {} reply &&
                    WuPowerSkill(WuOpponentSkill(reply.Move)):
                    wu.Layers = 0;
                    defender.Marked = true;
                    break;
                case 3698 when e.WuThunderExecuted:
                    wu.Layers = 2;
                    break;
            }
        }
        if (!e.Follow && !e.Missed && WuPowerSkill(skill) && (e.DirectHit > 0 || e.TargetLoss > 0 || e.TargetDamageHits > 0))
        {
            int relation = BattleMatchup.Relation(skill!.Property, catalog.Spirit(target.Id), e.FieldBefore, false);
            if (e.Move == 3696 && wu.Layers >= 2) relation = Math.Max(0, relation);
            // The old aggregate counts include fixed hits. One observed power
            // cast is evidence for one hit unless its segments are classified.
            if (relation > 0) WuProgress(target, ref defender.WeakProgress);
            if (relation < 0) WuProgress(actor, ref wu.ResistProgress);
        }
        if (e.WuSurvivalObserved && Talent(target, 108) && !defender.Survived)
        {
            defender.Survived = true;
            wu.Marked = true;
        }
        if (!e.Follow) WuAction(actor);
    }

    private bool WuExpulsionImmune(SpiritState pet) => Fx(pet).Wu.ProtectThrough >= WuRound || Has(pet,3694);

    private bool WuSuppressChanceCritical() =>
        !Mine.Died && WuExpulsionImmune(Mine) || !Rival.Died && WuExpulsionImmune(Rival);

    private bool WuAbnormalImmune(SpiritState pet) =>
        Fx(pet).Wu.ImmuneRound == WuRound || WuExpulsionImmune(pet);

    private bool WuStatusImmune(SpiritState pet, byte status) =>
        status == 8 && Carries(pet,3694) || WuAbnormalImmune(pet);

    private bool WillWuDodge(SpiritState pet) => Fx(pet).Wu.Dodge;

    private int WuInitiative(SpiritState pet, SpiritState target, int skill, int priority)
    {
        if (skill <= 0 || Fx(pet).Duel.Repeat || !Fx(target).Wu.Marked) return priority;
        // 威光赫奕自带的 +1 与诸武空相的 +2 分开计算。
        int bonus = (Talent(pet,108) ? 2 : 0) + (skill == 3695 ? 1 : 0);
        return bonus == 0 ? priority : Math.Min(15, priority + bonus);
    }

    private void WuSwitch(SpiritState old, SpiritState next, SpiritState foe, bool voluntary)
    {
        if (Talent(foe,108) && !foe.Died && !old.Died) Fx(old).Wu.Marked = true;
        if (old.Id == 3316 && Fx(foe).Wu.LockRound == WuRound) Fx(foe).Wu.LockRound = uint.MaxValue;
        ref var wu = ref Fx(old).Wu;
        if (wu.LockRound != 0 && old.StageLockTurns == byte.MaxValue) old.StageLockTurns = 0;
        wu = AfterWuExit(wu);
        if (Fx(next).Wu.Marked && next.StageLockTurns == 0)
            next.Stages[1] = Math.Max(-6, next.Stages[1] - 1);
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
        if (power && Carries(target,3694))
        {
            // 待复核，203905-battle-0b0979：瑶鹿后手极横四海，魔攻+1、未暴击。
            // R28 迷雾余1，涤尘回血321且化境未覆盖，推算斩业1层，固伤33吻合，
            // 威力实扣319，模拟389～486。R30 化境余6，推算受击前2层，实扣272在271～338内。
            // 下次同对位对照场地、受击前层数、魔防和各伤害段，暂不据单场追加减伤。
            int percent = Math.Min(40, 25 + 5 * layers);
            int reduced = Math.Max(1, amount * (100 - percent) / 100);
            log?.Add($"斩业{layers}层，威力减伤{percent}%（{amount}→{reduced}）");
            return reduced;
        }
        if (!power && WuExpulsionImmune(target))
            return Math.Max(1, amount - 60 - 10 * Team(source == Mine).Count(p => Fx(p).Wu.Marked));
        return amount;
    }

    private bool WuDamageBlocked(SpiritState target) => Fx(target).Wu.SavedThisCast;

    // 诸武空相只挡同一技能剩余的伤害段。独立带出的技能重新开始判定。
    private void EndWuDamageSequence(SpiritState p, SpiritState t)
    {
        Fx(p).Wu.SavedThisCast = Fx(t).Wu.SavedThisCast = false;
    }

    private bool WuSave(SpiritState target, SpiritState source)
    {
        ref var wu = ref Fx(target).Wu;
        if (!Talent(target,108) || wu.Survived) return false;
        wu.Survived = wu.SavedThisCast = true;
        Fx(source).Wu.Marked = true;
        return true;
    }

    private void WuReceived(SpiritState target, SpiritState source, int powerSkill, int relation, int amount, bool self)
    {
        if (self || amount <= 0) return;
        ref var wu = ref Fx(target).Wu;
        if (wu.StartGlow) wu.EnemySegments++;
        ref var cast = ref Fx(source);
        if (powerSkill == 0 || cast.LastActiveRound != WuRound || cast.LastActive != powerSkill ||
            cast.Ladder.Visit.Follow || cast.Duel.Repeat) return;
        if (relation > 0) WuProgress(target, ref wu.WeakProgress);
        if (relation < 0)
        {
            ref var attacker = ref Fx(source).Wu;
            // 先按出招前的斩业判定威光／一默，再累加这次威力被抵抗的进度。
            if (attacker.CastingPower && Fx(source).LastSkill is 3695 or 3698)
                attacker.DelayedResist = true;
            else WuProgress(source, ref attacker.ResistProgress);
        }
    }

    private static bool WuPowerSkill(CombatSkill? move) => move?.DamageType is 1 or 2;

    private CombatSkill? WuOpponentSkill(int enemy) => enemy > 0 ? catalog.Skill((uint)enemy) : null;

    private HitRule WuAccuracy(SpiritState p, SpiritState t, CombatSkill move, int enemy, bool active, HitRule rule)
    {
        if (active && WuPowerSkill(move) && (Fx(p).Wu.NextPowerCritical ||
            Talent(p,108) && Fx(t).Wu.Marked)) return HitRule.Guaranteed;
        return move.Id switch
        {
            3194 or 3694 or 3697 or 3698 => HitRule.Guaranteed,
            3695 => WuPowerSkill(WuOpponentSkill(enemy)) ? HitRule.Guaranteed : HitRule.Normal,
            3696 => p.Hp < t.Hp ? HitRule.Guaranteed : HitRule.Normal,
            _ => rule
        };
    }

    private void BeginWuCast(SpiritState p, SpiritState t, CombatSkill move, bool active, bool miss)
    {
        ref var wu = ref Fx(p).Wu;
        if (!active || p.Id!=3316) return;
        wu.CastingPower = WuPowerSkill(move);
        bool marked = Talent(p,108) && Fx(t).Wu.Marked;
        if (marked) wu.ImmuneRound = WuRound;
        wu.MarkedPower = wu.CastingPower && marked && !miss;
        if (wu.CastingPower)
        {
            if (wu.MarkedPower || wu.NextPowerCritical) Fx(p).Critical = true;
            wu.NextPowerCritical = false;
        }
        wu.CastBonus = wu.BonusPower;
        wu.BonusPower = 0;
        if (move.Id == 3695) wu.GlowLeft = 0;
    }

    private void FinishWuCast(SpiritState p, SpiritState t)
    {
        ref var wu = ref Fx(p).Wu;
        if (wu.MarkedPower)
        {
            OtherPp(t, 0, -2);
            OtherPp(p, 0, 1);
            Fx(t).Wu.Marked = wu.RenewedMark;
        }
        wu.RenewedMark = wu.MarkedPower = wu.CastingPower = false;
        wu.CastBonus = 0;
        EndWuDamageSequence(p, t);
        if (wu.DelayedResist)
        {
            wu.DelayedResist = false;
            WuProgress(p, ref wu.ResistProgress);
        }
    }

    // 203905 R29 般若固伤45、回血74，R31/33 一默如雷188/81。
    // 暂按武圣读取鹿的灵气标记作盾值，普通护盾仍独立结算，不推广到其他宠物的破盾判定。
    private static int WuTargetShield(SpiritState t) => t.AbsorbingShield + (t.AuraHundreds ?? 0);

    private void WuPower(SpiritState p, SpiritState t, CombatSkill move, ref int bonus, ref int offense, ref double rate)
    {
        ref var wu = ref Fx(p).Wu;
        if (!wu.CastingPower || Fx(p).LastSkill != move.Id) return;
        bonus += 15 * wu.Layers + wu.CastBonus;
        if (move.DamageType == 1 && WuExpulsionImmune(p) && WuTargetShield(t) > 0) offense = 1;
        if (wu.MarkedPower) rate *= (120 + 5 * wu.Layers) / 100d;
    }

    private int WuRelation(SpiritState p, CombatSkill move, int relation) =>
        move.Id == 3696 && Fx(p).Wu.Layers >= 2 ? Math.Max(0, relation) : relation;

    private void WuAttackHeal(SpiritState p, int hit)
    {
        if (Fx(p).Wu.CastingPower && Fx(p).Wu.HealThrough >= WuRound)
            Heal(p, Math.Min(120, 40 + hit / 4));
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
                p.ImmuneExpel=true;
                Summon(11, 6);
                wu.ProtectThrough = WuRound + 5;
                break;
            case 3697:
                int fixedHit = Math.Min(150, (Fx(p).Panel[0] * 15 + WuTargetShield(t) * 30) / 100);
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
                    var reply = WuOpponentSkill(Fx(t).LastActive);
                    if (WuPowerSkill(reply)) wu.NextPowerCritical = true;
                    else if (reply?.DamageType == 3 && wu.Layers > 0)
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
                cast.Delete(Empty(p) > 0 ? 2 : 1);
                cast.Control(8);
                cast.Refund();
                if (wu.RecordedElement != 0)
                {
                    int relation = BattleMatchup.Relation(wu.RecordedElement, catalog.Spirit(t.Id), Field, false);
                    if (BattleDamageCalculator.Power(p.Level, 120, Stat(p, 0), Stat(t, 1),
                        p.Stages[0], t.Stages[1], BattleMatchup.DamageMultiplier(relation)) is {} range)
                        cast.Fixed(Math.Min(200, BattleDamageCalculator.ResolvePower(range, DamageRoll(p), false, 100)));
                }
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
                    wu.RenewedMark = true;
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

    private static int WuRecordableElement(CombatSkill? skill) =>
        skill?.Property is 10 or 11 or 19 or 20 or 21 ? skill.Property : 0;

    private void WuRecordElement(SpiritState p, SpiritState t, CombatSkill move, int enemy)
    {
        ref var wu = ref Fx(p).Wu;
        wu.RecordRound = 0;
        int element = WuRecordableElement(WuOpponentSkill(enemy));
        if (element == 0) return;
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
        Power(p, t, move, power ? Math.Min(70, (p.MaxHp - p.Hp) * 15 / 100) : 0);
        Fx(p).Critical = previousCritical;
        Fx(t).Wu.SavedThisCast = false;
    }
}

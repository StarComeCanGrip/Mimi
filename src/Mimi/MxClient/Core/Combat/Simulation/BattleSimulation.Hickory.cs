using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private const int Hickory = 3285, HickoryGuard = 3615, HickorySpin = 3616,
        HickoryLotus = 3617, HickoryRainbow = 3618, HickoryEmber = 3619;
    private const int Gale = 6;

    private struct HickoryState
    {
        internal int GuardStreak, LotusStages;
        internal bool EntryGuard, StoleStages, Expelled, ExtraDelete, ReverseDrops;
    }

    private int hickoryLastFinisher;

    private void CopyHickoryBoard(BattleState source)
    {
        State.MyDancePartners = source.MyDancePartners;
        State.RivalDancePartners = source.RivalDancePartners;
        State.MyDanceHits.Clear();
        foreach (var pair in source.MyDanceHits) State.MyDanceHits.Add(pair.Key, pair.Value);
        State.RivalDanceHits.Clear();
        foreach (var pair in source.RivalDanceHits) State.RivalDanceHits.Add(pair.Key, pair.Value);
    }

    private void RestoreHickoryHistory(IEnumerable<SimEvent> events)
    {
        if (!State.MySpirits.Any(HickoryDances) && !State.RivalSpirits.Any(HickoryDances)) return;
        var mineLinks = State.MyDancePartners;
        var rivalLinks = State.RivalDancePartners;
        var mineHits = State.MyDanceHits;
        var rivalHits = State.RivalDanceHits;
        var observedGifts = State.MySpirits.Concat(State.RivalSpirits).Where(p=>p.DanceGift>0).ToArray();
        var giftValues = observedGifts.Select(p=>p.DanceGift).ToArray();
        State.MyDancePartners = State.RivalDancePartners = default;
        State.MyDanceHits = [];
        State.RivalDanceHits = [];
        Span<int> pendingShield = stackalloc int[2];
        pendingShield.Clear();
        foreach (var e in events)
        {
            var actor = BattleState.Find(Team(e.Mine), e.Actor);
            if (actor == null || e.Move == 0) continue;
            ref var dance = ref Fx(actor).Hickory;
            var target = BattleState.Find(Team(!e.Mine), e.Target);
            int side = e.Mine ? 0 : 1;
            if (e.Move < 0)
            {
                pendingShield[side] = 0;
                (e.Mine ? State.RivalDanceHits : State.MyDanceHits).Remove(actor.Index);
                if (e.ForcedExit && e.Previous is {Move: HickorySpin, Missed: false} spin &&
                    spin.Round == e.Round && spin.Mine != e.Mine && spin.Target == actor.Index && target != null)
                    Fx(target).Hickory.Expelled = true;
                if (HickoryDances(actor))
                {
                    dance = default;
                    (e.Mine ? State.MyDanceHits : State.RivalDanceHits).Clear();
                    if (e.EntryRound == null)
                    {
                        HickoryBind(e.Mine, -e.Move, true);
                        if (HickoryBlood(actor) && e.HickorySwitchPp == 1 && e.Round + 1 >= State.Round)
                            pendingShield[side] = -e.Move;
                        if (HickoryBlood(actor) && e.HickorySwitchPp == 2 &&
                            BattleState.Find(Team(e.Mine), -e.Move) is {} partner)
                            partner.DanceGift = 2;
                    }
                }
                if (e.HickoryEntryPp == 0 && BattleState.Find(Team(e.Mine), -e.Move) is {} incoming)
                    Fx(incoming).Hickory.EntryGuard = true;
                continue;
            }
            var move = catalog.Skill((uint)e.Move);
            if (move == null) continue;
            if (!e.Follow && e.Actor == pendingShield[side]) pendingShield[side] = 0;
            if ((e.DirectHit > 0 || e.TargetLoss > 0) && e.Target == pendingShield[1 - side])
                pendingShield[1 - side] = 0;
            if (move.PowerValue > 0 && !e.Missed) actor.DanceGift = 0;
            if (!e.Follow)
            {
                if (e.Move is HickoryRainbow or HickoryEmber) hickoryLastFinisher = e.Move;
                if (HickoryDances(actor))
                {
                    if (e.Move == HickoryGuard && !e.Missed)
                    {
                        dance.GuardStreak++;
                        dance.EntryGuard = false;
                    }
                    else if (e.Move != HickoryGuard) dance.GuardStreak = 0;
                    if (HickoryAttack(move) && e.Target > 0 && !e.DefeatedTarget)
                        HickoryTrackAttack(e.Mine, e.Target);
                    int ally = State.PartnersOf(e.Mine).Ally;
                    if (ally > 0 && !e.Missed && e.Move == HickorySpin && e.HickorySpinReset)
                        dance.StoleStages = true;
                    if (ally > 0 && !e.Missed && e.Move == HickoryRainbow && (e.HickoryPurifiedBench & (1 << ally)) != 0)
                        dance.ExtraDelete = true;
                }
            }
            if (target is {Died: true} && e.DefeatedTarget) HickoryFaint(target);
        }
        if (mineLinks != default) State.MyDancePartners = mineLinks;
        if (rivalLinks != default) State.RivalDancePartners = rivalLinks;
        if (mineHits.Count != 0) State.MyDanceHits = mineHits;
        if (rivalHits.Count != 0) State.RivalDanceHits = rivalHits;
        for (int i = 0; i < observedGifts.Length; i++) observedGifts[i].DanceGift = giftValues[i];
        // R8 records the replacement before its shield receipt. By R9 the
        // shield is visible. Restore the unspent grant when that receipt lags.
        for (int side = 0; side < 2; side++)
        {
            var lead = Lead(side == 0);
            if (lead is {Died: false, Shield: 0} && lead.Index == pendingShield[side]) Shield(lead, 100);
        }
        foreach (var pet in State.MySpirits.Concat(State.RivalSpirits))
            if (pet.Died) HickoryFaint(pet);
    }

    private static bool HickoryDances(SpiritState pet) =>
        pet.Id == Hickory && Carries(pet, HickoryGuard);

    private static bool HickoryBlood(SpiritState pet) => HickoryDances(pet) && Talent(pet, 102);

    private bool HickoryGuarded(SpiritState pet) =>
        HickoryDances(pet) && Has(pet, HickoryGuard) && !Fx(pet).Hickory.EntryGuard;

    private static int? HickoryPp(SpiritState pet)
    {
        int slot = Array.IndexOf(pet.SkillIds, (ushort)HickoryGuard);
        return slot < 0 ? null : pet.KnownPpAt(slot);
    }

    private void HickorySetPp(SpiritState pet, int pp)
    {
        int slot = Array.IndexOf(pet.SkillIds, (ushort)HickoryGuard);
        if (slot >= 0 && pet.KnownPpAt(slot) is byte old)
            Change(pet, slot, pp - old, ownUse: true);
    }

    private bool OnMySide(SpiritState pet) => pet.SimulationSlot < State.MySpirits.Count;

    private SpiritState? HickoryPartner(SpiritState pet, bool ally)
    {
        if (!HickoryDances(pet) || pet.Died) return null;
        bool mine = OnMySide(pet);
        var partners = State.PartnersOf(mine);
        var partner = BattleState.Find(Team(ally ? mine : !mine), ally ? partners.Ally : partners.Enemy);
        return partner is {Died: false} && partner != pet ? partner : null;
    }

    private void HickoryBind(bool mine, int slot, bool ally)
    {
        if (mine) State.MyDancePartners = State.MyDancePartners.Bind(slot, ally);
        else State.RivalDancePartners = State.RivalDancePartners.Bind(slot, ally);
    }

    private int HickoryPartners(SpiritState pet) =>
        (HickoryPartner(pet, true) != null ? 1 : 0) + (HickoryPartner(pet, false) != null ? 1 : 0);

    // 以主动使用时的目标判定，不要求命中。旧表中部分对敌变化招和莲步的 AttackType 也是 1。
    private static bool HickoryAttack(CombatSkill move) =>
        move.Id != HickoryGuard && (move.AttackType==2 || move.DamageType is 1 or 2 ||
            move.Id is HickorySpin or 405 or 429 or 437 or 1442);

    private void HickoryBegin(SpiritState pet, CombatSkill move)
    {
        if (move.Id is HickoryRainbow or HickoryEmber) hickoryLastFinisher = (int)move.Id;
        if (!HickoryDances(pet)) return;
        ref var dance = ref Fx(pet).Hickory;
        if (move.Id != HickoryGuard) dance.GuardStreak = 0;
        if (HickoryGuarded(pet) && HickoryPp(pet) == 1 && HickoryAttack(move)) Summon(Gale, 3);
    }

    private bool HickoryTrackAttack(bool mine, int enemy)
    {
        if (State.PartnersOf(mine).Enemy == enemy) return false;
        var hits = mine ? State.MyDanceHits : State.RivalDanceHits;
        int count = hits.GetValueOrDefault(enemy) + 1;
        if (count < 3)
        {
            hits[enemy] = count;
            return false;
        }
        hits.Remove(enemy);
        HickoryBind(mine, enemy, false);
        return true;
    }

    private void HickoryFinish(SpiritState pet, SpiritState target, CombatSkill move)
    {
        if (pet.Died) return;
        if (HickoryDances(pet))
        {
            if (HickoryAttack(move) && !target.Died && HickoryTrackAttack(OnMySide(pet), target.Index) &&
                target.StageLockTurns==0)
                Up(target, 5);
            if (HickoryBlood(pet) && move.Id != HickoryGuard && HickoryPp(pet) is int pp)
            {
                if (pp > 0) Heal(pet, 50);
                else HickorySetPp(pet, pet.SkillIds[0] == HickoryGuard ? 1 : 2);
            }
        }
        if (move.DamageType is not (1 or 2) || State.PartnersOf(OnMySide(pet)).Ally != pet.Index) return;
        foreach (var dancer in Team(OnMySide(pet)))
        {
            if (dancer.Died || !HickoryBlood(dancer) || HickoryPartner(dancer, true) != pet || HickoryPp(dancer) is not int pp) continue;
            if (pp > 0)
            {
                if (!target.Died) Damage(target, 60 + 10 * pp);
                HickorySetPp(dancer, pp - 1);
            }
            else
            {
                HickorySetPp(dancer, 2);
                OtherPp(dancer, HickoryGuard, 1);
                // The reserve reaches +4 and +5 on the fourth and fifth
                // observed empty-PP support actions of the January replay.
                Up(dancer, 2);
            }
        }
    }

    private void HickoryLeave(bool mine, SpiritState old, SpiritState next)
    {
        (mine ? State.RivalDanceHits : State.MyDanceHits).Remove(old.Index);
        if (!HickoryDances(old)) return;
        Fx(old).Hickory = default;
        (mine ? State.MyDanceHits : State.RivalDanceHits).Clear();
        if (old.Died) return;
        HickoryBind(mine, next.Index, true);
        if (!HickoryBlood(old)) return;
        if (HickoryPp(old) == 1) Shield(next, 100, ShieldMode.Stack);
        if (HickoryPp(old) == 2) next.DanceGift = 2;
    }

    private void HickoryFaint(SpiritState pet)
    {
        bool mine = OnMySide(pet);
        State.MyDancePartners = State.MyDancePartners.OnDeath(pet.Index, mine);
        State.RivalDancePartners = State.RivalDancePartners.OnDeath(pet.Index, !mine);
        (mine ? State.RivalDanceHits : State.MyDanceHits).Remove(pet.Index);
        pet.DanceGift = 0;
        if (!HickoryDances(pet)) return;
        if (mine) State.MyDancePartners = default;
        else State.RivalDancePartners = default;
        (mine ? State.MyDanceHits : State.RivalDanceHits).Clear();
    }

    private void HickoryEnter(SpiritState pet)
    {
        if (!HickoryDances(pet) || HickoryPp(pet) != 0 || Has(pet, HickoryGuard)) return;
        HickoryImmunity(pet, HickoryGuard, 2);
        Fx(pet).Hickory.EntryGuard = true;
    }

    private static void HickoryImmunity(SpiritState pet, uint skill, int turns)
    {
        pet.GetOrCreateGuard(skill).SetDuration(turns);
        pet.FieldStatusKnown = true;
        pet.ImmuneStatus = 32768;
    }

    private int HickoryDamage(SpiritState target, int amount, bool power, int relation)
    {
        if (!HickoryGuarded(target)) return amount;
        bool cap = power && relation > 0 && amount * 2 > target.MaxHp;
        int reduced = Math.Max(1, amount - 70 - 20 * HickoryPartners(target));
        return cap ? Math.Min(reduced, Math.Max(1, target.MaxHp * 3 / 10)) : reduced;
    }

    private int HickoryBorrowedDamage(SpiritState borrower, SpiritState target, int power)
    {
        int attack = Boosted(borrower, 2) >= Boosted(borrower, 0) ? 2 : 0;
        int element = catalog.Spirit(borrower.Id)?.Element ?? 0;
        int rel = element == 0 ? 0 : BattleMatchup.Relation(element, catalog.Spirit(target.Id), Field, false);
        var range = BattleDamageCalculator.Power(borrower.Level, power, Stat(borrower, attack), Stat(target, attack + 1),
            borrower.Stages[attack], target.Stages[attack + 1], BattleMatchup.DamageMultiplier(rel));
        return range is {} roll ? Math.Min(180, BattleDamageCalculator.ResolvePower(roll, DamageRoll(target == Mine ? Rival : Mine), false, 100)) : 0;
    }

    private void Lotus(SpiritState pet,SpiritState target,MoveEffects cast,int opponent,bool follow)
    {
        ref var fx=ref Fx(pet);
        ref int stages=ref fx.Hickory.LotusStages;
        if(!follow)
        {
            if(pet.StageLockTurns==0)
            {
                int gain=0;
                for(int i=0;i<7;i++)
                    if(i!=2 && pet.Stages[i]>0){gain+=pet.Stages[i];pet.Stages[i]=0;}
                if(gain>0)Up(pet,2,gain);
            }
            cast.Hit();
            stages=pet.StageLockTurns==0?Math.Max(0,pet.Stages[2]):0;
            if(stages>0)
            {
                pet.Stages[2]=0;
                cast.Repeat(Math.Min(4,stages));
            }
            else
            {
                Slot(target,Fx(target).Previous,-3);
                if(pet.StageLockTurns==0)Up(pet,2);
            }
            return;
        }
        var enemy=opponent>0?catalog.Skill((uint)opponent):null;
        if(stages>=3)
        {
            if(opponent>0)Slot(target,opponent,-2);
            Heal(pet,20*stages);
        }
        else
        {
            Slot(target,Fx(target).LastActive,-3);
            if(pet.StageLockTurns==0)Up(pet,2);
        }
        cast.Hit(fx.LastActive==HickoryEmber?Math.Min(60,(enemy?.PowerValue??0)*4/10):0);
        if(fx.LastActive==HickoryRainbow && enemy is {Speed:>0})cast.Fixed(8*enemy.Speed);
        if(fx.RepeatLeft==0 && pet.StageLockTurns==0)Up(pet,2,stages);
    }

    private bool HickoryMove(SpiritState pet, SpiritState target, CombatSkill move, int opponent, bool first, bool miss,bool follow)
    {
        if (move.Id is not (HickoryGuard or HickorySpin or HickoryLotus or HickoryRainbow or HickoryEmber)) return false;
        if (miss) return true;
        var cast = new MoveEffects(this, pet, target, move, false);
        ref var dance = ref Fx(pet).Hickory;
        var ally = HickoryPartner(pet, true);
        var enemyPartner = HickoryPartner(pet, false);
        switch (move.Id)
        {
            case HickoryGuard:
                Cleanse(pet);
                Heal(pet, pet.MaxHp / 2);
                Guard(pet, HickoryGuard, 6, false);
                dance.EntryGuard = false;
                Summon(Gale, 6);
                if (HickoryDances(pet))
                {
                    // 204024 R8～10：没有用过姿态招时，常规消耗后回复 1 PP，
                    // 从 2 PP 起连续使用三次的结果为 2、2、0。
                    HickorySetPp(pet, ++dance.GuardStreak >= 3 ? 0 : hickoryLastFinisher switch
                    {
                        HickoryRainbow => 1,
                        HickoryEmber => 2,
                        _ => Math.Min(2,(HickoryPp(pet)??0)+1)
                    });
                }
                break;
            case HickorySpin:
                HickoryImmunity(pet, HickorySpin, 2);
                int heal = pet.MaxHp / 5;
                Heal(pet, heal);
                if (ally != null && ally != Lead(OnMySide(pet))) Heal(ally, heal);
                cast.Fixed(HickoryBorrowedDamage(target, target, 120));
                dance.ReverseDrops = first;
                var rivalMove = opponent > 0 ? catalog.Skill((uint)opponent) : null;
                if (rivalMove != null)
                {
                    if (Math.Abs(rivalMove.Speed - move.Speed) <= 1) Up(pet, 2);
                    else Slot(target, opponent, -(rivalMove.PpMax + 3) / 4);
                }
                if (ally != null && !dance.StoleStages)
                {
                    var stages = (int[])target.Stages.Clone();
                    if (Clear(target, force: true))
                    {
                        dance.StoleStages = true;
                        for (int i = 0; i < 7; i++)
                        {
                            if (stages[i] < 2) continue;
                            Up(pet, i, stages[i] / 2);
                            Up(ally, i, stages[i] / 2);
                        }
                    }
                }
                if (!dance.Expelled && enemyPartner == target && Bad(target) > 0)
                {
                    dance.Expelled = QueueExpel(target);
                    // An expulsion can hide the opposing selection in a replay.
                    // Use its last observed priority when there is no selected skill.
                    if (dance.Expelled && opponent == 0 && line.RecordedAccuracy && Fx(target).LastActive is >0 and var last &&
                        catalog.Skill((uint)last) is {} observed && Math.Abs(observed.Speed - move.Speed) <= 1) Up(pet, 2);
                }
                break;
            case HickoryLotus:
                Lotus(pet,target,cast,opponent,follow);
                break;
            case HickoryRainbow:
                cast.Control();
                if (target.StageLockTurns == 0)
                {
                    target.Stages[0] = Math.Min(-1, target.Stages[0]);
                    target.Stages[2] = Math.Min(-1, target.Stages[2]);
                }
                if (ally != null)
                {
                    cast.Fixed(HickoryBorrowedDamage(ally, target, 100));
                    bool purified = ally.Buffs.Count > 0 || Fx(ally).BoundTurns > 0;
                    bool inverted = ally.StageLockTurns == 0 && Negative(ally) > 0;
                    ClearAbnormal(ally);
                    InvertBad(ally);
                    dance.ExtraDelete |= purified || inverted;
                }
                cast.Delete(dance.ExtraDelete ? 2 : 1);
                cast.Hit(HickoryDances(pet) && HickoryPp(pet) == 1 && ally != null ? Math.Min(80, 20 + 20 * Good(ally)) : 0);
                break;
            case HickoryEmber:
                Slot(target, Fx(target).LastActive, -3);
                if (pet.StageLockTurns == 0 && Negative(pet) > 0)
                {
                    InvertBad(pet);
                    if (!target.ImmuneDebuff && target.StageLockTurns == 0) Up(target, 3, -1);
                }
                bool ember = HickoryDances(pet) && HickoryPp(pet) == 2;
                if (ember && pet.Stages[2] < 3) Up(pet, 2);
                if (enemyPartner != null && enemyPartner != target)
                {
                    int fixedHit = HickoryBorrowedDamage(enemyPartner, target, 100);
                    cast.Fixed(ember && Good(enemyPartner) > 0 ? fixedHit * 13 / 10 : fixedHit);
                }
                cast.Hit(40 * HickoryPartners(pet));
                break;
        }
        return true;
    }
}

using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private struct JanNormalState
    {
        internal int Sprites, Feathers, Tone, Priority, Blinded,
            FieldLength, Chain, Shifts, SwordType, SwordUses, SwordReward, HealCut, Parry,
            ResonanceReduction, SwordCastCount, RiverReward;
        internal uint Protect, Defense, BlindThrough, TideThrough, PriorityThrough, ImmuneRound,
            ChainFrom, ChainThrough, GuardStart, RewardRound, HealCutThrough, FeatherRound, RiverRound;
        internal bool FieldCleared, NextHit, PerfectParry, CriticalBoost, ExtraCost, HighToneTarget,
            FeatherDisabled, ResonanceSong;
    }

    private uint JanNormalRound => State.Round + 1;
    private bool JanNormalField => Field is not (0 or 21 or 100);
    private static bool JanNormalRule(int id) => id is 1394 or 1736 or 1850 or 3375
        or >=1638 and <=1640 or >=1861 and <=1864
        or >=2416 and <=2418 or >=2919 and <=2921 or >=3132 and <=3135 or >=3423 and <=3425
        or >=3730 and <=3732;

    private bool JanNormalStatusImmune(SpiritState p, byte status)
    {
        ref var a = ref Fx(p).JanNormal;
        return a.ImmuneRound == JanNormalRound ||
            BuffNames.IsControl(status) && (p.Id is 2374 or 2762 || p.Id == 3114 && a.Protect >= JanNormalRound);
    }

    private HitRule JanNormalAccuracy(SpiritState p, SpiritState t, CombatSkill m, int enemy, bool first, HitRule rule)
    {
        ref var a = ref Fx(p).JanNormal;
        if (a.PerfectParry && (Attack((int)m.Id) || m.Id == 3135)) return HitRule.Guaranteed;
        return m.Id switch
        {
            1639 when JanNormalForm(p, 1638) == 1 => HitRule.Guaranteed,
            1640 when JanNormalForm(p, 1638) == 2 => HitRule.Guaranteed,
            1394 or 1442 or 1862 or 1864 or 2920 or 3133 or 3424 or 3732 => HitRule.Guaranteed,
            1850 when t.Hp < 200 => HitRule.Guaranteed,
            2418 or 3731 when JanNormalField => HitRule.Guaranteed,
            2921 when a.NextHit => HitRule.Guaranteed,
            3425 when first => HitRule.Guaranteed,
            _ => rule
        };
    }

    private bool JanNormalForceMiss(SpiritState p, int id) =>
        Fx(p).JanNormal.BlindThrough >= JanNormalRound && Fx(p).JanNormal.Blinded == id ||
        !line.RecordedAccuracy && (id == 1639 && JanNormalForm(p, 1638) == 2 || id == 1640 && JanNormalForm(p, 1638) == 1) &&
        !ArenaRoll(p, 80);

    private static bool JanNormalPpProtected(SpiritState p, int id) => id == 2920;
    private int JanNormalCost(SpiritState p) => Fx(p).JanNormal.ExtraCost ? 1 : 0;
    private int JanNormalHealingReduction(SpiritState p) => Fx(p).JanNormal.HealCutThrough >= JanNormalRound
        ? Fx(p).JanNormal.HealCut : 0;
    private static int JanNormalForm(SpiritState p, ushort id) =>
        Carries(p, id) && PpOf(p, id) % 2 == 0 ? 1 : 2;
    private static int JanNormalEquipment(SpiritState p, int id) => p.Equips.Sum(e =>
        (e.BaseAttr == id ? e.BaseValue : 0) + (e.SpecialAttr == id ? e.SpecialValue : 0));


    private int JanNormalInitiative(SpiritState p, SpiritState t, int id, int priority)
    {
        ref var a = ref Fx(p).JanNormal;
        if (id <= 0) return priority;
        if (id == 3731 && JanNormalField) priority++;
        if (a.PriorityThrough >= JanNormalRound && p.Id == 3233) priority += a.Priority;
        return priority;
    }

    private int JanNormalMitigate(SpiritState t, SpiritState p, int amount, bool power, int relation, int element)
    {
        ref var a = ref Fx(t).JanNormal;
        if (t.Id == 2474 && a.Protect >= JanNormalRound && power && element == 7) amount /= 4;
        if (t.Id == 2762 && a.Protect >= JanNormalRound && power && element == 7) amount = amount * 7 / 10;
        if (t.Id == 3044)
        {
            ref var attacker = ref Fx(p).JanNormal;
            if (a.Protect >= JanNormalRound)
            {
                if (a.FeatherRound != JanNormalRound)
                    amount -= Math.Min(30, 10 * (Math.Max(0, p.Stages[0]) + Math.Max(0, p.Stages[2])));
                a.FeatherRound = JanNormalRound;
                attacker.Feathers = Math.Min(6, attacker.Feathers + 1);
                attacker.FeatherDisabled |= attacker.Feathers == 6;
                Heal(t, attacker.Feathers);
            }
            if (a.Defense >= JanNormalRound && a.Sprites == 1)
                amount -= Math.Max(0, JanNormalEquipCombat(t, 10) - JanNormalEquipCombat(p, 9));
        }
        if (t.Id == 3233 && a.ImmuneRound == JanNormalRound && a.Tone == 1) amount -= a.ResonanceReduction;
        if (a.HighToneTarget) amount = amount * 6 / 5;
        if (t.Id == 3333 && a.Protect >= JanNormalRound && a.FieldCleared && power && JanNormalRound > a.GuardStart)
            amount = amount * (100 - Math.Min(30, 5 + 7 * a.FieldLength)) / 100;
        if (t.Id == 2474 && a.Defense >= JanNormalRound) amount -= 90;
        if (t.Id == 3114 && power && a.Parry is >= 1 and <= 3)
        {
            int reflected = amount * (a.Parry == 3 ? 30 : 40) / 100;
            amount -= reflected;
            Damage(p, reflected);
        }
        if (t.Id == 3333 && a.SwordType != 0 && power && relation != 0)
        {
            a.SwordReward = Math.Sign(relation);
            a.RiverRound = JanNormalRound;
            a.RiverReward = Math.Sign(relation);
            if (relation > 0)
                foreach (var ally in Team(t == Mine)) if (ally != t) Heal(ally, Math.Min(200, amount));
        }
        return Math.Max(1, amount);
    }

    private int JanNormalDefendingType(SpiritState p) => Fx(p).JanNormal.SwordType;
    private int JanNormalEquipCombat(SpiritState p, int id) => Fx(p).JanNormal.FeatherDisabled ? 0 : JanNormalEquipment(p, id);
    private int JanNormalPowerStat(SpiritState p, int stat) =>
        p.Id == 3233 && stat == 0 && Fx(p).JanNormal.TideThrough >= JanNormalRound ? 2 : stat;

    private void JanNormalPower(SpiritState p, SpiritState t, CombatSkill m, ref int atk, ref int def,
        ref int guard, ref int bonus, ref double rate)
    {
        ref var a = ref Fx(p).JanNormal;
        if (p.Id == 3233 && a.Protect >= JanNormalRound && JanNormalPowerStat(p, m.DamageType == 1 ? 0 : 2) == 2)
            guard = Math.Min(0, guard);
        if (p.Id == 3044)
        {
            if (Talent(p, 42) && Carries(p, 2920)) bonus += 25 * (2 - PpOf(p, 2920));
            if (a.Defense >= JanNormalRound && a.Sprites == 2)
                bonus += Math.Max(0, JanNormalEquipCombat(p, 10) - JanNormalEquipCombat(t, 9));
        }
        if (t.Id == 2474 && Fx(t).JanNormal.Defense >= JanNormalRound) def = def * 13 / 10;
        if (a.CriticalBoost && Fx(p).Critical) rate *= 5.0 / 3;
    }

    private int JanNormalPowerRelation(SpiritState p, SpiritState t, CombatSkill move, int relation, int property, int field) =>
        Fx(p).JanNormal.RewardRound == JanNormalRound ? Math.Max(relation, 1) :
        t.Id == 2762 && Fx(t).JanNormal.Protect >= JanNormalRound ? 0 : relation;

    private static int JanNormalFirstType(CombatCatalog catalog, SpiritState p) =>
        catalog.Spirit(p.Id)?.Features.FirstOrDefault() ?? 0;

    private void JanNormalSwitch(SpiritState old, SpiritState next, SpiritState foe)
    {
        ref var state = ref Fx(old).JanNormal;
        state = new JanNormalState { FeatherDisabled = state.FeatherDisabled, Shifts = state.Shifts,
            CriticalBoost = state.CriticalBoost, Sprites = state.Sprites, SwordCastCount = state.SwordCastCount };
        if (Fx(foe).JanNormal.ExtraCost)
        {
            ref var f = ref Fx(foe);
            f.JanNormal.ExtraCost = false;
            foe.ExtraPp = f.Extra > 0 || f.Electron > 0 || f.ExtraFloor > 0;
        }
        if (next.Id != 3333 || !Talent(next, 111)) return;
        ref var incoming = ref Fx(next).JanNormal;
        int type = JanNormalFirstType(catalog, foe);
        incoming.SwordType = AttrChart.IsGod(type) ? 0 : type;
        incoming.Shifts++;
    }

    private int JanNormalDrain(SpiritState t, int amount = 1)
    {
        int drained = 0;
        foreach (int id in t.SkillIds)
        {
            if (id == 0) continue;
            int before = PpOf(t, id);
            Slot(t, id, -amount);
            drained += before - PpOf(t, id);
        }
        return drained;
    }

    private void JanNormalRefundChanges(SpiritState p, int amount)
    {
        foreach (int id in p.SkillIds)
            if (id > 0 && !Attack(id) && PpOf(p, id) == 0) Slot(p, id, amount);
    }

    private static void JanNormalResetStage(SpiritState p, int i, bool force = false)
    {
        if (p.StageLockTurns == 0 && (force || !p.ImmuneDebuff)) p.Stages[i] = Math.Min(0, p.Stages[i]);
    }

    private void JanNormalChain(SpiritState p, int id, int followTurns)
    {
        ref var a = ref Fx(p).JanNormal;
        a.Chain = id;
        a.ChainFrom = JanNormalRound;
        a.ChainThrough = JanNormalRound + (uint)followTurns;
    }

    private void JanNormalAfterCast(SpiritState p, SpiritState t, CombatSkill m, int enemy, bool first, bool miss)
    {
        if (p.Died) return;
        ref var a = ref Fx(p).JanNormal;
        bool power = Attack((int)m.Id);
        if (p.Id == 3114 && Talent(p, 54) && enemy > 0 && catalog.Skill((uint)enemy) is { } other)
        {
            int gap = Math.Abs(m.Speed - other.Speed);
            a.Parry = gap + 1;
            if (gap <= 2)
            {
                if (m.Id != 3133 && gap < 2) Slot(p, 3133, 2 - gap);
                Heal(p, 3 - gap);
                if (gap == 0)
                {
                    a.PerfectParry = true;
                    Fx(p).Dodge = true;
                }
                if (first) a.Defense = JanNormalRound;
            }
        }
        if (p.Id == 3233)
        {
            if (a.Protect >= JanNormalRound && power && !miss) Damage(t, Math.Min(150, Fx(t).LastPower / 2));
            if (a.TideThrough >= JanNormalRound) JanNormalResonance(p, t, m, enemy, first, miss);
        }
        if (p.Id == 3333)
        {
            if (a.Protect >= JanNormalRound && a.FieldCleared && power) Slot(p, Fx(p).Previous, 1);
            if (a.Protect >= JanNormalRound && JanNormalRound > a.GuardStart && a.SwordType != JanNormalFirstType(catalog, t))
            {
                if (p.StageLockTurns == 0) Up(p, 0);
                foreach (var ally in Team(p == Mine)) if (ally != p) Heal(ally, 80);
            }
            if (power && a.SwordType != 0 && a.SwordType == JanNormalFirstType(catalog, t))
                foreach (var ally in Team(p == Mine)) if (ally != p) Heal(ally, 70);
        }
        if (p.Id == 3044 && JanNormalField && a.Protect >= JanNormalRound && !t.Died)
        {
            SpiritState lead = first ? p : t;
            Heal(lead, Math.Min(50, (lead.MaxHp - lead.Hp) / 20));
        }
    }

    private void JanNormalResonance(SpiritState p, SpiritState t, CombatSkill m, int enemy, bool first, bool miss)
    {
        ref var a = ref Fx(p).JanNormal;
        var other = enemy > 0 ? catalog.Skill((uint)enemy) : null;
        if (other != null && m.Speed == other.Speed)
        {
            a.ResonanceSong = true;
            JanNormalDrain(t);
            OtherPp(p, 0, 1);
            Heal(p, 20);
        }
        else if (first)
        {
            a.Tone = 1;
            a.ImmuneRound = JanNormalRound;
            a.ResonanceReduction = Math.Min(80, 45 * Math.Abs(m.Speed - (other?.Speed ?? 0)));
            Heal(p, 10);
        }
        else
        {
            a.Tone = 2;
            new MoveEffects(this, p, t, m, false).Control(1);
            if (p.StageLockTurns == 0) Up(p, 2);
            Heal(p, 30);
        }
    }

    private void JanNormalTick(SpiritState p, SpiritState t)
    {
        if (p.Died) return;
        ref var a = ref Fx(p).JanNormal;
        if (p.Id == 3114 && a.Protect >= JanNormalRound && Items(p) == 0 && JanNormalField && Field != 20)
        {
            SetField(0, 0);
            if (p.StageLockTurns == 0) Up(p, 6);
        }
        if (p.Id == 3233 && a.Protect >= JanNormalRound)
        {
            Heal(p, Math.Min(100, 15 * a.FieldLength));
            if (a.Protect == JanNormalRound && !t.Died)
            {
                if (!RejectStatus(t, 1)) Stop(t, 1);
                a.PriorityThrough = JanNormalRound + 3;
                a.Priority = Fx(p).Lucifer.ActedFirst ? -1 : 1;
            }
        }
        if (p.Id == 3233 && a.TideThrough == JanNormalRound && a.Protect <= JanNormalRound) p.ImmuneDebuff = false;
    }

    private void JanNormalFollow(SpiritState p, SpiritState t, int enemy, bool first)
    {
        ref var a = ref Fx(p).JanNormal;
        if (a.ChainFrom >= JanNormalRound || a.ChainThrough < JanNormalRound || p.Died || t.Died) return;
        var m = catalog.Skill((uint)a.Chain)!;
        var c = new MoveEffects(this, p, t, m, false);
        switch (a.Chain)
        {
            case 2417: c.Fixed(50 * (1 + p.Buffs.Select(b => b.Id).Distinct().Count() + Positive(p))); break;
            case 3135: JanNormalHealingSword(p, t, c); break;
            case 3425: c.Hit(); break;
            case 3732:
                if (first)
                {
                    a.ImmuneRound = JanNormalRound;
                    t.Stages[1] = Math.Max(-6, t.Stages[1] - 1);
                }
                JanNormalCourtesySword(p, t, c, false);
                break;
        }
    }

    private void JanNormalHealingSword(SpiritState p, SpiritState t, MoveEffects c)
    {
        ref var a = ref Fx(p).JanNormal;
        int baseDamage = Math.Min(200, (int)(Boosted(p, 0) / 10));
        int hit = c.Fixed(baseDamage * (a.Parry == 1 ? 4 : a.Parry == 2 ? 3 : 2) / 2);
        if (a.Parry is >= 1 and <= 3) Heal(p, hit * 3 / 4);
        if (t.Died) a.CriticalBoost = true;
    }

    private void JanNormalCourtesySword(SpiritState p, SpiritState t, MoveEffects c, bool later)
    {
        ref var a = ref Fx(p).JanNormal;
        c.Hit(later && Talent(p, 111) ? Math.Min(110, 20 * a.Shifts + 30 * a.SwordCastCount) : 0);
        if (!later) return;
        Heal(p, Math.Min(150, 50 + p.Hp / 5));
        Bench(p != Mine, 80);
        int levels = Math.Max(0, t.Stages[0]) + Math.Max(0, t.Stages[2]);
        JanNormalResetStage(t, 0, JanNormalField);
        JanNormalResetStage(t, 2, JanNormalField);
        if (levels > 0 && t.Stages[0] <= 0 && t.Stages[2] <= 0)
        {
            Fx(t).JanNormal.HealCut = Math.Min(90, 30 * levels);
            Fx(t).JanNormal.HealCutThrough = JanNormalRound + (uint)levels;
        }
    }

    private void JanNormalMove(SpiritState p, SpiritState t, CombatSkill m, int enemy, bool first, bool miss)
    {
        int id = (int)m.Id, max = p.MaxHp, lost = max - p.Hp, prior = Fx(t).Previous;
        ref var a = ref Fx(p).JanNormal;
        ref var b = ref Fx(t).JanNormal;
        var c = new MoveEffects(this, p, t, m, miss);
        int n, hit;
        bool field = JanNormalField;
        if (a.PerfectParry && (Attack(id) || id == 3135))
        {
            a.PerfectParry = false;
            Fx(p).Critical = true;
            a.Defense = JanNormalRound;
        }
        if (a.SwordReward != 0 && Attack(id))
        {
            if (a.SwordReward < 0) Slot(t, prior, -2);
            else
            {
                a.RewardRound = JanNormalRound;
                c.HealTeam(50);
            }
            a.SwordReward = 0;
        }
        switch (id)
        {
            case 1394:
                if (!miss)
                {
                    n = SkillRoll is int swing ? (p == Mine ? swing : swing / 31) % 21 : (int)Math.Round(20 * line.Roll);
                    c.Fixed(Math.Min(525, 60 * Positive(t) + 40 + n));
                    if (!Clear(t)) Heal(p, max * Good(t) / 4);
                }
                break;
            case 1638:
                ClearAbnormal(p);
                Heal(p, max * 2 / 5);
                break;
            case 1639:
                if (miss) break;
                n = Stat(p, 2) * 3 / 10;
                if (JanNormalForm(p, 1638) == 2)
                {
                    c.Delete(2);
                    if (!c.Control()) Bench(p != Mine, n);
                }
                else
                {
                    if (p.StageLockTurns == 0) Up(p, 2, 2);
                    Heal(p, n);
                    c.HealTeam(n);
                }
                break;
            case 1640:
                if (miss) break;
                hit = c.Hit();
                if (JanNormalForm(p, 1638) == 2) c.Fixed(hit * 3 / 2);
                else
                {
                    c.Refund(2);
                    Weaken(t, 1, 50);
                }
                break;
            case 1736:
                if (miss) break;
                c.Control(7);
                Clear(t);
                int birdHit = PowerRoll(p, t, m);
                for (int i = 0; i < 3 && !t.Died && !p.Died; i++) ApplyPower(p, t, m, birdHit);
                break;
            case 1850:
                if (miss) break;
                if (t.Hp < 200) c.Fixed(999);
                else c.Hit(30 * Items(p));
                break;
            case 1861:
                n = Positive(p) + Negative(p);
                c.Protect(5, true);
                for (int i = 0; i < p.Stages.Length; i++) p.Stages[i] = 0;
                Heal(p, max * (50 + 5 * n) / 100);
                a.Protect = JanNormalRound + 4;
                break;
            case 1862:
                Heal(p, max * 3 / 10);
                a.Defense = JanNormalRound + 2;
                foreach (var ally in Team(p == Mine)) Cleanse(ally);
                if (!miss)
                {
                    Clear(t);
                    foreach (var foe in Team(p != Mine)) foe.StageLockTurns = Math.Max(foe.StageLockTurns, (byte)3);
                }
                if (!Fx(p).EnemyHit) c.HealTeam(max / 5);
                break;
            case 1863:
                if (miss) break;
                c.Fixed(100 + lost * 55 / 100 + 50 * Best(t));
                c.Delete(1 + (Best(t) + 2) / 3);
                c.Refund();
                c.Control(RollActive(p, 10) ? (byte)4 : (byte)8);
                break;
            case 1864:
                if (miss) break;
                if (Element(t, 13) || Element(t, 17)) Fx(p).Critical = true;
                n = RollActive(p, 10) ? 3 : 4;
                int raw = PowerRoll(p, t, m, rate: Math.Max(JanNormalEquipment(p, 7), JanNormalEquipment(p, 8)) >= 285 ? 2 : 1);
                for (int i = 0; i < n && !t.Died && !p.Died; i++) ApplyPower(p, t, m, raw);
                if (prior > 0 && !Attack(prior)) Slot(t, prior, -3);
                break;
            case 2416:
                c.Protect(5, true);
                Heal(p, max * (field ? 80 : 50) / 100);
                if (!field) Shield(p, Math.Max(max, t.MaxHp) * 35 / 100, ShieldMode.Replace);
                a.Protect = JanNormalRound + 4;
                break;
            case 2417:
                if (p.Buffs.Count > 0) c.Refund();
                else if (p.StageLockTurns == 0)
                {
                    if (RollActive(p, 10)) Up(p, 0);
                    else Up(p, 1, 2);
                }
                if (JanNormalForm(p, 2416) == 2)
                {
                    if (t.Buffs.Exists(buff => buff.Id == 11) || !c.Control()) c.Delete(Math.Max(1, Positive(t)));
                }
                else if (!c.Control(11))
                {
                    Heal(p, 120);
                    Slot(p, p.SkillIds.Where(skill => skill != 0 && Refundable(skill)).MinBy(skill => PpOf(p, skill)), 2);
                }
                JanNormalChain(p, id, 2);
                break;
            case 2418:
                if (miss) break;
                bool low = p.Hp * 5 <= max;
                bool fallen = JanNormalForm(p, 2416) == 2;
                n = t.Hp - p.Hp;
                if (!fallen && low) Fx(p).Critical = true;
                hit = c.Hit();
                if (fallen)
                {
                    c.Fixed(Math.Min(120, (max + Stat(p, 0)) / 10));
                    Bench(p != Mine, hit / 2);
                }
                else if (low) Heal(p, n);
                else if (first) Fx(p).Dodge = true;
                break;
            case 2919:
                c.Protect(5, true, 6);
                Heal(p, max / 2);
                a.Protect = JanNormalRound + 4;
                break;
            case 2920:
                n = a.Sprites;
                a.Sprites = 2 - PpOf(p, id);
                if (!miss && !c.Control(13)) c.Delete(n == 0 ? 2 : 1);
                Heal(p, max * 3 / 10);
                GrantImmunity(p, m.Id, 3);
                a.Defense = JanNormalRound + 2;
                if (Talent(p, 43) && Array.IndexOf(p.SkillIds, (ushort)id) is >= 0 and var spriteSlot)
                {
                    bool usableOther = p.SkillIds.Any(skill => skill != id && PpOf(p, skill) > 0);
                    Change(p, spriteSlot, usableOther ? 2 : -2, recycle: true);
                }
                break;
            case 2921:
                a.NextHit = miss;
                if (!miss && !c.Control(2) && p.StageLockTurns == 0 && Carries(p, 2920)) p.Stages[2] = 2 - PpOf(p, 2920);
                hit = c.Hit();
                c.Refund();
                n = Math.Min(m.PowerValue + (Talent(p, 42) && Carries(p, 2920) ? 25 * (2 - PpOf(p, 2920)) : 0), hit * 3 / 10);
                if (Fx(p).EnemyHit) Heal(p, n);
                else Bench(p != Mine, n);
                break;
            case 3132:
                int negativeItems = p.Stages.Count(stage => stage < 0);
                int abnormalItems = p.Buffs.Select(buff => buff.Id).Distinct().Count();
                Cleanse(p);
                Heal(p, max * (40 + 15 * abnormalItems) / 100);
                Summon(20, 6);
                a.Protect = JanNormalRound + 3;
                if (p.StageLockTurns == 0) Up(p, 6, 2 * (1 + negativeItems));
                break;
            case 3133:
                bool advantage = p.Hp > t.Hp;
                bool charged = PpOf(p, id) > 0;
                int recoil = 0, absorbed = 0;
                if (!miss)
                {
                    if (advantage)
                    {
                        recoil = Math.Min(200, p.Hp / 5);
                        Damage(p, recoil, self: true);
                    }
                    else if (p.Hp < t.Hp)
                    {
                        absorbed = c.Fixed(Math.Min(200, t.Hp / 5));
                        Heal(p, absorbed);
                    }
                    hit = c.Hit(Math.Min(220, (120 + recoil) * (charged ? 75 : 100) / 100) - m.PowerValue);
                    if (charged)
                    {
                        c.Fixed(hit);
                        Bench(p != Mine, Math.Min(120, hit));
                        c.HealTeam(Math.Min(150, hit));
                    }
                    else
                    {
                        if (advantage) Bench(p != Mine, recoil);
                        else c.HealTeam(absorbed);
                    }
                }
                if (!p.Died)
                {
                    for (int i = 0; i < 7; i++) if (p.Stages[i] < 0) p.Stages[i] = -p.Stages[i];
                    c.Protect(4, true);
                }
                break;
            case 3134:
                if (miss) break;
                n = JanNormalDrain(t);
                if (n < 4) JanNormalDrain(t);
                JanNormalRefundChanges(p, n < 4 ? 2 : 1);
                if ((Positive(t) > 0 || t.Shield > 0) && !t.ImmuneDebuff && t.StageLockTurns == 0) Up(t, 1, -1);
                c.Hit();
                break;
            case 3135:
                JanNormalChain(p, id, 2);
                if (miss) break;
                if (!c.Control()) Shield(p, 150, ShieldMode.Replace);
                JanNormalHealingSword(p, t, c);
                break;
            case 3375:
                if (miss) break;
                c.Control();
                if (Positive(t) > 0) Slot(t, enemy, -Math.Min(3, 1 + Good(t)));
                if (field && BloodRules.IsEnvironment(Field, catalog))
                {
                    Shield(p, 60 * FieldTime, ShieldMode.Stack, 300);
                    Bench(p != Mine, Math.Min(100, 10 * (FieldTime + p.Buffs.Select(buff => buff.Id).Distinct().Count())));
                }
                else if (field)
                    for (int i = 0; i < Math.Min(3, FieldTime) && !t.Died; i++) c.Fixed(30);
                c.Hit(Math.Min(80, 10 * (Positive(p) + Negative(p))));
                break;
            case 3423:
                a.FieldLength = FieldTime;
                if (field) SetField(0, 0);
                c.Protect(3);
                Heal(p, max / 2);
                a.Protect = JanNormalRound + 2;
                a.Priority = first ? -1 : 1;
                if (!miss && enemy > 0)
                {
                    b.Blinded = enemy;
                    b.BlindThrough = JanNormalRound + 2;
                }
                break;
            case 3424:
                Heal(p, max / 4);
                if (field && FieldTime <= 8)
                {
                    SetField(Field, FieldTime + 3);
                    Slot(t, prior, -3);
                }
                else Heal(p, 100);
                p.ImmuneDebuff = true;
                a.TideThrough = JanNormalRound + 4;
                c.Hit();
                break;
            case 3425:
                if (miss) break;
                c.Control(13);
                if (Fx(p).EnemyHit && JanNormalDrain(t) > 0) c.Refund();
                if (a.Tone == 1) b.HighToneTarget = true;
                c.Hit();
                if (a.Tone == 2)
                {
                    Shield(p, 100, ShieldMode.Stack);
                    JanNormalChain(p, id, 1);
                }
                if (a.ResonanceSong && !t.Died)
                {
                    int average = (p.Hp + t.Hp) / 2;
                    if (p.Hp > average) Damage(p, p.Hp - average, self: true);
                    else Heal(p, average - p.Hp);
                    if (t.Hp > average) c.Fixed(t.Hp - average);
                    else Heal(t, average - t.Hp);
                    b.ExtraCost = true;
                    t.ExtraPp = true;
                }
                break;
            case 3730:
                a.FieldLength = FieldTime;
                c.Protect(6, true);
                Heal(p, Math.Min(700, 300 + 60 * a.FieldLength));
                a.Protect = JanNormalRound + 5;
                a.GuardStart = JanNormalRound;
                a.FieldCleared = field;
                if (field) SetField(0, 0);
                break;
            case 3731:
                if (miss) break;
                if (a.RiverRound != 0 && a.RiverRound <= JanNormalRound)
                {
                    if (a.RiverReward < 0) Slot(t, prior, -1);
                    else c.HealTeam(100);
                    a.RiverRound = 0;
                }
                JanNormalDrain(t);
                c.Refund();
                hit = c.Hit();
                n = Math.Min(150, hit * 3 / 5);
                c.Fixed(n);
                Shield(p, n, ShieldMode.Stack, 300);
                if (a.SwordType != JanNormalFirstType(catalog, t))
                {
                    b.ExtraCost = true;
                    t.ExtraPp = true;
                }
                break;
            case 3732:
                if (!miss) JanNormalCourtesySword(p, t, c, a.SwordUses > 0);
                if (a.SwordUses++ == 0 && Talent(p, 111)) JanNormalChain(p, id, 3);
                a.SwordCastCount++;
                break;
        }
    }
}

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
            ChainFrom, ChainThrough, GuardStart, HealCutThrough, FeatherRound, RiverRound;
        internal bool FieldCleared, NextHit, CriticalBoost, ExtraCost, HighToneTarget,
            FeatherDisabled, ResonanceSong, SwordEffective;
    }

    private uint JanNormalRound => State.Round + 1;

    // Rebuild timers and pending follow-ups from completed turns. The snapshot
    // already includes all PP, HP, shields, statuses and stage changes.
    private void RestoreJanNormalEvent(SimEvent e, SimEvent? history)
    {
        if (e.Move == 0 ||
            BattleState.Find(Team(e.Mine),e.Actor) is not {} p) return;
        ref var s = ref Fx(p).JanNormal;
        if (e.Move>0 && !e.Missed && (e.TargetDamageHits>0 || e.TargetLoss>0 || e.DirectHit>0) &&
            BattleState.Find(Team(!e.Mine),e.Target) is {Id:3333} defender && Talent(defender,111) &&
            catalog.Skill((uint)e.Move) is {DamageType:1 or 2} attack)
        {
            var species=catalog.Spirit(defender.Id);
            int primary=JanNormalDefendingType(defender);
            int relation=BattleMatchup.Relation(attack.Property,primary!=0?primary:species?.Element,
                species?.Features.Length>1?species.Features[1]:null,e.FieldBefore,false);
            if(relation!=0)RecordSwordReward(ref Fx(defender).JanNormal,relation,e.Round);
        }
        // 只认这一段固伤的击杀，不能把同回合其他招的击杀归给乘物游心。
        if(e.Move==3135 && !e.Missed && (e.Facts&SimEvent.HitFacts.Knockout)!=0)
            s.CriticalBoost=true;
        if(e.Follow)return;
        if (e.Move < 0)
        {
            if (BattleState.Find(Team(e.Mine), -e.Move) is {Id:3333} incoming && Talent(incoming,111) &&
                BattleState.Find(Team(!e.Mine),e.Target) is {} target)
            {
                ref var sword=ref Fx(incoming).JanNormal;
                int type=JanNormalFirstType(catalog,target);
                sword.SwordType=AttrChart.IsGod(type)?0:type;
                sword.Shifts++;
            }
            if(p.Id==3333)s=new(){Shifts=s.Shifts,SwordCastCount=s.SwordCastCount};
            s.BlindThrough=0;
            if (p.Id is 2474 or 3114 or 3233) s = new(){CriticalBoost=s.CriticalBoost};
            else
            {
                s.HighToneTarget = false;
                s.ExtraCost = false;
            }
            if (BattleState.Find(Team(!e.Mine), e.Target) is {} foe)
            {
                Fx(foe).JanNormal.ExtraCost = false;
                Fx(foe).JanNormal.BlindThrough=0;
            }
            return;
        }
        if (e.Round == 0) return;
        if(p.Id==3333)
        {
            if(Attack(e.Move))s.SwordReward=0;
            if(e.Move==3731 && !e.Missed)s.RiverRound=0;
            if(e.Move==3730)
            {
                s.GuardStart=e.Round;
                s.Protect=e.Round+5;
                s.FieldCleared=e.FieldBefore is not (0 or 100 or 21);
                s.FieldLength=Math.Max(0,e.OpeningFieldLeft-1);
            }
            if(e.Move==3732)
            {
                if(s.SwordUses++==0 && Talent(p,111))
                {
                    s.Chain=3732;
                    s.ChainFrom=e.Round;
                    s.ChainThrough=e.Round+3;
                }
                s.SwordCastCount++;
            }
            if(e.Move==3731 && !e.Missed && BattleState.Find(Team(!e.Mine),e.Target) is {} victim &&
                victim.ExtraPp && s.SwordType!=JanNormalFirstType(catalog,victim))
            {
                Fx(victim).JanNormal.ExtraCost=true;
                Fx(victim).Extra=0;
            }
            return;
        }
        if (p.Id == 2474)
        {
            if (e.Move == 1861) s.Protect=e.Round+4;
            if (e.Move == 1862)
            {
                s.Defense=e.Round+3;
                if(s.Defense>State.Round) LockTeamStages(!e.Mine,(int)(s.Defense-State.Round));
            }
            return;
        }
        if (p.Id is not (3114 or 3233)) return;
        if (catalog.Skill((uint)e.Move) is not {} move) return;
        // A substitution is not an opposing cast. Never infer equal priority
        // from the lack of a recorded reply.
        CombatSkill? reply = null;
        bool first = true;
        bool observedReply = false;
        for (var action=history; action!=null && action.Round>=e.Round; action=action.Previous)
        {
            if (action == e) first = false;
            if (action.Round!=e.Round || action.Mine==e.Mine || action.Follow || action.Control!=0) continue;
            observedReply = true;
            if (action.Move < 0) break;
            if (action.Move == 0) continue;
            reply = catalog.Skill((uint)action.Move);
            break;
        }
        if (p.Id==3114)
        {
            // 击倒回合记录里的防控余量可能没有刷新，按最近一次施放恢复免负面窗口。
            if(e.Move==3133)s.Protect=e.Round+3;
            // 乘物游心的首段未中也会排入余下两段。
            if (e.Move==3135)
            {
                s.Chain=3135;
                s.ChainFrom=e.Round;
                s.ChainThrough=e.Round+2;
            }
            if (Talent(p,54))
            {
                s.Parry=reply==null ? 0 : 1+Math.Abs(move.Speed-reply.Speed);
            }
            return;
        }
        if (e.Move==3423)
        {
            s.Protect=e.Round+2;
            if(e.OpeningFieldLeft>1)s.FieldLength=e.OpeningFieldLeft-1;
            if (reply!=null && BattleState.Find(Team(!e.Mine),e.Target) is {} blinded)
            {
                Fx(blinded).JanNormal.Blinded=(int)reply.Id;
                Fx(blinded).JanNormal.BlindThrough=e.Round+2;
            }
        }
        if (e.Move==3424) s.TideThrough=e.Round+TideTurns;
        // 3425 reads the tone from BEFORE this action. A repeated active cast
        // replaces the older continuation and never counts as two attacks.
        if (e.Move==3425)
        {
            s.Chain=0;
            s.ChainThrough=0;
            if (BattleState.Find(Team(!e.Mine), e.Target) is {} target)
            {
                ref var other = ref Fx(target).JanNormal;
                if (s.Tone==1) other.HighToneTarget=true;
                if (s.ResonanceSong) other.ExtraCost=true;
            }
            if (s.Tone==2)
            {
                s.Chain=3425;
                s.ChainFrom=e.Round;
                s.ChainThrough=e.Round+1;
            }
        }
        if (!observedReply) return;
        if (s.Protect==e.Round)
        {
            s.PriorityThrough=e.Round+3;
            s.Priority=first ? -1 : 1;
        }
        if (s.TideThrough<e.Round) return;
        s.Tone=first ? 1 : 2;
        if (reply!=null && move.Speed==reply.Speed) s.ResonanceSong=true;
    }

    private void FinishRestoreJanNormal()
    {
        foreach (var p in State.MySpirits.Concat(State.RivalSpirits))
        {
            ref var f = ref Fx(p);
            // The snapshot's generic ExtraPp flag also represents the song.
            if (p.ExtraPp && f.JanNormal.ExtraCost && f.Extra == 1) f.Extra = 0;
        }
    }

    private bool JanNormalField => Field is not (0 or 21 or 100);
    // 1 月 1 日第 28 回合刷新，至第 33 回合仍触发低音和魔攻提升。
    // 当前按施放即时效果及随后五回合处理，后续有分段记录再核对。
    private const uint TideTurns=5;
    private static bool JanNormalRule(int id) => id is 1266 or 1321 or 1394 or 1402 or 1736 or 1849 or 1850 or 1851 or 3375
        or >=1638 and <=1640 or >=1861 and <=1864
        or >=2416 and <=2418 or >=2919 and <=2921 or >=3132 and <=3135 or >=3423 and <=3425
        or >=3730 and <=3732;

    private bool JanNormalStatusImmune(SpiritState p, byte status)
    {
        ref var a = ref Fx(p).JanNormal;
        return a.ImmuneRound == JanNormalRound || p.Id==3114 && a.Protect>=JanNormalRound ||
            (BuffNames.IsControl(status) || status==11) && (p.Id is 2374 or 2762 || p.Id == 3114 && Has(p,3132));
    }

    private bool JanNormalKeepsDebuffImmunity(SpiritState p) =>
        p.Id == 3233 && Fx(p).JanNormal.TideThrough > JanNormalRound ||
        p.Id == 3114 && Fx(p).JanNormal.Protect >= JanNormalRound;

    private HitRule JanNormalAccuracy(SpiritState p, SpiritState t, CombatSkill m, int enemy, bool first, HitRule rule)
    {
        ref var a = ref Fx(p).JanNormal;
        if (m.Id==3135) return a.Parry==1 ? HitRule.Guaranteed : HitRule.Normal;
        if (a.Parry==1 && Attack((int)m.Id)) return HitRule.Guaranteed;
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

    private bool JanNormalForceMiss(SpiritState p, int id, HitRule rule) =>
        rule != HitRule.Guaranteed && Fx(p).JanNormal.BlindThrough >= JanNormalRound && Fx(p).JanNormal.Blinded == id ||
        !line.RecordedAccuracy && (id == 1639 && JanNormalForm(p, 1638) == 2 || id == 1640 && JanNormalForm(p, 1638) == 1) &&
        !ArenaRoll(p, 80,RollKind.Form);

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
        if (t.Id == 2474 && (a.Protect >= JanNormalRound || Has(t,1861)) && power && element == 7) amount /= 4;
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
            Damage(p, reflected, shieldParry:t.AbsorbingShield>=amount);
        }
        if (t.Id == 3333 && Talent(t,111) && power && amount>0 && relation != 0)
        {
            RecordSwordReward(ref a,relation,JanNormalRound);
            // 01-02 09:35 R26 火云265、墨菲斯267，只有火云回复200。
            if (relation > 0)
            {
                SpiritState? lowest=null;
                foreach(var ally in Team(t==Mine))
                    if(ally!=t && !ally.Died && (lowest==null || ally.Hp<lowest.Hp))lowest=ally;
                if(lowest!=null)Heal(lowest,Math.Min(200,amount));
            }
        }
        return Math.Max(1, amount);
    }

    private static void RecordSwordReward(ref JanNormalState sword,int relation,uint round)
    {
        // 抵抗与克制各自保留至下一次主动威力招，断江另外记录最近一次关系。
        sword.SwordReward|=relation>0?1:2;
        sword.RiverRound=round;
        sword.RiverReward=Math.Sign(relation);
    }

    private int JanNormalDefendingType(SpiritState p) => Fx(p).JanNormal.SwordType;
    private int JanNormalEquipCombat(SpiritState p, int id) => Fx(p).JanNormal.FeatherDisabled ? 0 : JanNormalEquipment(p, id);
    private int JanNormalPowerStat(SpiritState p, int stat) =>
        p.Id == 3233 && stat == 0 && Fx(p).JanNormal.TideThrough >= JanNormalRound ? 2 : stat;

    private bool JanNormalCrystalGuard(SpiritState p) =>
        Fx(p).JanNormal.Protect >= JanNormalRound || Has(p, 3423);

    private void JanNormalPower(SpiritState p, SpiritState t, CombatSkill m, ref int atk, ref int def,
        ref int guard, ref int bonus, ref double rate)
    {
        ref var a = ref Fx(p).JanNormal;
        // 天机洞破在主动技能结算后覆盖原标记。B 只放大本次威力段。
        if (p.Id==3114 && a.Parry==2 && Fx(p).LastActive==m.Id && Fx(p).LastActiveRound==JanNormalRound)
            rate*=1.35;
        if (p.Id == 3233 && Fx(p).LastActive==m.Id && Fx(p).LastActiveRound==JanNormalRound &&
            JanNormalCrystalGuard(p) && JanNormalPowerStat(p, m.DamageType == 1 ? 0 : 2) == 2)
            guard = Math.Min(0, guard);
        if (p.Id == 3044)
        {
            if (Talent(p, 42) && Carries(p, 2920)) bonus += 25 * (2 - PpOf(p, 2920));
            if (a.Defense >= JanNormalRound && a.Sprites == 2)
                bonus += Math.Max(0, JanNormalEquipCombat(p, 10) - JanNormalEquipCombat(t, 9));
        }
        if (t.Id == 2474 && Fx(t).JanNormal.Defense >= JanNormalRound) def = def * 13 / 10;
    }

    private int JanNormalPowerRelation(SpiritState p, SpiritState t, CombatSkill move, int relation, int property, int field) =>
        Fx(p).JanNormal.SwordEffective ? Math.Max(relation, 1) :
        t.Id == 2762 && Fx(t).JanNormal.Protect >= JanNormalRound ? 0 : relation;

    private static int JanNormalFirstType(CombatCatalog catalog, SpiritState p) =>
        catalog.Spirit(p.Id)?.Features.FirstOrDefault() ?? 0;

    private void JanNormalSwitch(SpiritState old, SpiritState next, SpiritState foe)
    {
        ref var state = ref Fx(old).JanNormal;
        state = new JanNormalState { FeatherDisabled = state.FeatherDisabled, Shifts = state.Shifts,
            CriticalBoost = state.CriticalBoost, Sprites = state.Sprites, SwordCastCount = state.SwordCastCount };
        Fx(foe).JanNormal.BlindThrough=0;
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
        if (p.Id == 3114) a.Parry=0;
        if (p.Id == 3114 && Talent(p, 54) && enemy > 0 && catalog.Skill((uint)enemy) is { } other)
        {
            int gap = Math.Abs(m.Speed - other.Speed);
            a.Parry = gap + 1;
            if (gap <= 2)
            {
                if (m.Id != 3133 && gap < 2) Slot(p, 3133, 2 - gap);
                Heal(p, 3 - gap);
                if (gap == 0) Fx(p).Dodge = true;
                if (first) a.Defense = JanNormalRound;
            }
        }
        if (p.Id == 3233)
        {
            if (JanNormalCrystalGuard(p) && power && !miss) Damage(t, Math.Min(150, Fx(t).LastPower / 2));
            // 15:08 R30–32 的30点回血在堇晶出招内结算，满血溢出不能补回对方后手伤害。
            if(a.Protect>=JanNormalRound) Heal(p,Math.Min(100,15*a.FieldLength));
            if (a.TideThrough >= JanNormalRound) JanNormalResonance(p, t, m, enemy, first);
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

    private void JanNormalResonance(SpiritState p, SpiritState t, CombatSkill m, int enemy, bool first)
    {
        ref var a = ref Fx(p).JanNormal;
        var other = enemy > 0 ? catalog.Skill((uint)enemy) : null;
        // 实际行动顺序决定高低音。共鸣曲只比较面板先手值，
        // 不计入改速、速度能力值或同速抽签，且不替代高低音。
        if (first)
        {
            a.Tone = 1;
            a.ImmuneRound = JanNormalRound;
            // 只在音域共鸣本次触发高音时显示这一回合的免疫。后续音色
            // 由 ImmuneRound 单独管理，不净化已有异常，也不续期砚断曲终。
            if (m.Id==3424) p.GetOrCreateGuard(3424).SetDuration(1);
            a.ResonanceReduction = Math.Min(80, 45 + 5 * Math.Abs(m.Speed - (other?.Speed ?? 0)));
            Heal(p, 10);
        }
        else
        {
            a.Tone = 2;
            new MoveEffects(this, p, t, m, false).Control(1,deepSleep:true);
            if (p.StageLockTurns == 0) Up(p, 2);
            Heal(p, 30);
        }
        if (other != null && m.Speed == other.Speed)
        {
            a.ResonanceSong = true;
            JanNormalDrain(t);
            OtherPp(p, 0, 1);
            Heal(p, 20);
        }
    }

    private void JanNormalTick(SpiritState p, SpiritState t)
    {
        if (p.Died) return;
        ref var a = ref Fx(p).JanNormal;
        if(p.Id==3114 && a.Protect>0 && a.Protect<JanNormalRound && !Has(p,3133))
        {
            p.ImmuneDebuff=false;
            p.ImmuneStatus=Has(p,3132)?SuoRules.Controls:(ushort)0;
            a.Protect=0;
        }
        if (p.Id == 3114 && Has(p,3132) && Items(p) == 0 && JanNormalField && Field != 20)
        {
            SetField(0, 0);
            if (p.StageLockTurns == 0) Up(p, 6);
        }
        if (p.Id == 3233 && a.Protect >= JanNormalRound)
        {
            if (a.Protect == JanNormalRound && !t.Died)
            {
                if (!RejectStatus(t, 1,true)) Stop(t, 1,true);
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
        bool blade=ConsumeBlade(p,a.Chain);
        var c = new MoveEffects(this, p, t, m, false);
        switch (a.Chain)
        {
            case 2417: c.Fixed(50 * (1 + p.Buffs.Select(b => b.Id).Distinct().Count() + Positive(p))); break;
            case 3135:
                // 带出段以本次的标记与闪避独立判定，不沿用主动招的命中结果。
                bool missed=false;
                if(line.FollowRolls!=null)
                    foreach(var roll in line.FollowRolls)
                        if(roll.Turn==turn && roll.Mine==(p==Mine) && roll.Skill==3135)
                        {missed=roll.Miss;break;}
                var rule=JanNormalAccuracy(p,t,m,enemy,first,HitRule.Normal);
                bool dodge=JanStoneDodge(t) || WillWuDodge(t) || Fx(t).Dodge || Fx(t).WindDodge || Fx(t).HuntDodge;
                if(JanNormalForceMiss(p,3135,rule) || !BattleAccuracy.Lands(rule,false,blade || dodge,missed))
                {
                    log?.Add("乘物游心续段未中");
                    break;
                }
                JanNormalHealingSword(p,t,c);
                break;
            case 3425:
                if(blade && !first)break;
                bool saved=Fx(p).Critical, critical=false;
                if (line.FollowRolls!=null)
                    foreach (var roll in line.FollowRolls)
                        if (roll.Turn==turn && roll.Mine==(p==Mine) && roll.Skill==3425)
                        {
                            if (roll.Miss)
                            {
                                log?.Add("溢彩晶鸣续段未中");
                                return;
                            }
                            critical=roll.Critical && !WuSuppressChanceCritical();
                            break;
                        }
                log?.Add("溢彩晶鸣续段");
                Fx(p).Critical=critical;
                c.Hit();
                Fx(p).Critical=saved;
                break;
            case 3732:
                if (first)
                {
                    a.ImmuneRound = JanNormalRound;
                    p.GetOrCreateGuard(3732).SetDuration(1);
                    p.FieldStatusKnown=true;
                    p.ImmuneStatus=32768;
                    t.Stages[1] = Math.Max(-6, t.Stages[1] - 1);
                }
                JanNormalCourtesySword(p, t, c, false);
                break;
        }
    }

    private void JanNormalHealingSword(SpiritState p, SpiritState t, MoveEffects c)
    {
        ref var a = ref Fx(p).JanNormal;
        // 标记 A/B/C 分别为 2.5/2/1.5 倍。先乘倍率再取整与封顶。
        int factor=a.Parry switch {1=>5,2=>4,3=>3,_=>2};
        int raw=(int)(Boosted(p,0)*factor/20);
        c.Fixed(Math.Min(200,raw));
        // 15:30 R19 墨菲斯减免70后受48，星河回复88，取减免前的118。
        if (a.Parry is >= 1 and <= 3) Heal(p, Math.Min(200,raw * 3 / 4));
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
        switch (id)
        {
            case 1266:
                hit = c.Hit();
                if (hit > 0 && Fx(p).Critical && p.StageLockTurns == 0 &&
                    !(ladder && (HarvestFixed(p) || HarvestFixed(t))))
                    Up(p, 7, 2);
                break;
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
            case 1321:
                if(!first && enemy>0 && (!miss || Fx(p).Previous==id))
                {
                    if(!miss)Slot(t,enemy,-2);
                    if(PpOf(t,enemy)>0)Fx(t).RepeatMove=enemy;
                    else if(!miss){c.Hit();c.Fixed(200);break;}
                }
                c.Hit();
                break;
            case 1402:
                int ailments=p.Buffs.Select(x=>x.Id).Distinct().Count();
                int negatives=p.Stages.Count(x=>x<0);
                Heal(p,max*(1+ailments)/4);
                Up(p,6,2*(1+negatives));
                Cleanse(p);
                break;
            case 1849:
                c.Protect(3,true);
                Heal(p,max/2);
                break;
            case 1851:
                // 论坛详解按扣费后的 PP 判定，等价于正常消耗 1 PP 时简述中的出招前奇偶。
                if(PpOf(p,id)%2==0)
                {
                    if(!c.Control())Up(p,2,2);
                }
                else
                {
                    for(int i=0;i<7;i++)if(t.Stages[i]>0)
                    {
                        if(p.StageLockTurns==0)Up(p,i,t.Stages[i]);
                        t.Stages[i]=0;
                    }
                    Fx(p).Critical=true;
                    if(!miss)Slot(p,id,2);
                }
                c.Hit();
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
                // 2027-01-01 14:52 R4 后手开启，R5–7 三次先手电浆雨均只扣 1。
                a.Defense = JanNormalRound + 3;
                // 图鉴描述全队驱散异常，论坛另称可净化全队负面。R4、R7 场下蜥蜴侠
                // 速度均保留 -2，暂按仅自身清负面，待场下队友重新上场的样本复核。
                Cleanse(p);
                foreach (var ally in Team(p == Mine)) if(ally!=p && !ally.Died) ClearAbnormal(ally);
                if (!miss)
                {
                    Clear(t);
                    LockTeamStages(p != Mine);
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
                p.GetOrCreateGuard(3132).SetDuration(4);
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
                        absorbed = Math.Min(200, t.Hp / 5);
                        c.Fixed(absorbed);
                        Heal(p, absorbed);
                    }
                    // 动合无形的追加与波及以同一次威力掷值为基数。目标减伤逐段结算，
                    // 不把械龙减过的数再减一次或传给未受机甲保护的后排。
                    hit = PowerRoll(p,t,m,Math.Min(220, (120 + recoil) * (charged ? 75 : 100) / 100) - m.PowerValue);
                    ApplyPower(p,t,m,hit);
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
                // 13:00 R4 击倒后快照保留旧余量，R6–7 仍免负面。独立维护实际免疫期。
                if (!p.Died)
                {
                    a.Protect=JanNormalRound+3;
                    if(t.Died){p.ImmuneDebuff=true;p.ImmuneStatus=32768;break;}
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
                // 15:08 R28 清掉剩两回合的雷暴。R29、31 无场再开仍各回复30。
                if(field)a.FieldLength = FieldTime;
                if (field) SetField(0, 0);
                c.Protect(3);
                if (a.TideThrough >= JanNormalRound) p.ImmuneDebuff = true;
                Heal(p, max / 2);
                a.Protect = JanNormalRound + 2;
                a.Priority = first ? -1 : 1;
                // 砚断曲终可显示未命中，但所有附效仍然生效。
                if (enemy > 0)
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
                    Slot(t, Fx(t).LastActiveRound == JanNormalRound ? Fx(t).LastActive : prior, -3);
                }
                else Heal(p, 100);
                p.ImmuneDebuff = true;
                a.TideThrough = JanNormalRound + TideTurns;
                c.Hit();
                break;
            case 3425:
                // 仅威力段看命中。先读取出招前的音色，音域共鸣在本次结算后才换标记。
                c.Control(13);
                if (Fx(p).Hurt)
                {
                    JanNormalDrain(t);
                    c.Refund();
                }
                if (a.Tone == 1)
                {
                    b.HighToneTarget = true;
                    c.Fixed(p.Hp / 5);
                }
                else if (a.Tone == 2)
                {
                    Shield(p, 100, ShieldMode.Stack);
                    JanNormalChain(p, id, 1);
                }
                if (a.ResonanceSong && !t.Died && !p.Died)
                {
                    int average = (p.Hp + t.Hp) / 2;
                    if (p.Hp > average) Damage(p, p.Hp - average, self: true);
                    else Heal(p, average - p.Hp);
                    if (t.Hp > average) c.Fixed(t.Hp - average);
                    else Heal(t, average - t.Hp);
                    b.ExtraCost = true;
                    t.ExtraPp = true;
                }
                c.Hit();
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

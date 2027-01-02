using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private const int JadeQueen = 3152, JadeKing = 3153, JadeGuard = 3309, JadeChain = 3310;

    internal struct JadeState
    {
        internal int RecordedDamage, Expulsions, NextShield;
        internal uint ChainThrough, CounterRound, RecordThrough;
        internal bool FaintTriggered, KingRefund;
    }

    internal (float, float) JadeFeatures(SpiritState p)
    {
        if (p.Id != JadeQueen) return default;
        ref var jade = ref Fx(p).Jade;
        return (Math.Min(1f, jade.RecordedDamage / (float)Math.Max(1, (int)p.MaxHp)),
            (jade.ChainThrough > State.Round ? jade.ChainThrough - State.Round : 0) / 2f);
    }

    internal float JadeRemaining(SpiritState p) =>
        Talent(p,81) ? Math.Max(0,3-Fx(p).Jade.Expulsions)/3f : 0;

    // Rebuild only observations. Entry shields and HP are already in the snapshot.
    private void RestoreJade(SimEvent e)
    {
        var actor=BattleState.Find(Team(e.Mine),e.Actor);
        var target=BattleState.Find(Team(!e.Mine),e.Target);
        if(actor==null || target==null)return;
        if(target.Id==JadeQueen && e.Move>0 && Fx(target).Jade.RecordThrough>=e.Round)
            Fx(target).Jade.RecordedDamage+=Math.Max(e.DirectHit,e.TargetLoss);
        if(e.Follow)return;
        ref var f=ref Fx(actor);
        if(e.Move<0)
        {
            if(actor.Id==JadeQueen)
            {
                // 实战换宠回执常常不携带接替宠物的100点护盾。
                // 从皇后离场事件恢复血脉赠盾，避免下一回合把护盾当成0。
                if(!e.ForcedExit && Talent(actor,81) &&
                    Team(e.Mine).Sum(q=>Fx(q).Jade.Expulsions)<3)
                {
                    f.Jade.Expulsions=Math.Min(3,f.Jade.Expulsions+1);
                    if(BattleState.Find(Team(e.Mine),-e.Move) is {Died:false} next)
                        Shield(next,Math.Min(200,100+50*JadeAllies(e.Mine,actor)));
                }
                f.Jade.RecordedDamage=0;
                f.Jade.ChainThrough=f.Jade.RecordThrough=0;
            }
            return;
        }
        if(e.Missed)return;
        if(actor.Id==JadeQueen && e.Move==JadeGuard)
        {
            f.Jade.RecordedDamage=0;
            f.Jade.RecordThrough=e.Round+5;
        }
        if(actor.Id==JadeQueen && e.Move==JadeChain)f.Jade.ChainThrough=e.Round+1;
    }

    private static bool JadeImmune(SpiritState p, int status) =>
        p.Id == JadeQueen && status is 1 or 2 or 4 or 7 or 8 or 11 or 13;

    private int JadeAllies(bool mine, SpiritState p) => Team(mine).Count(q =>
        q != p && q.Id is 3137 or 3143 or 3149 or 3151 or JadeQueen or JadeKing);

    private void TriggerJadeExit(bool mine, SpiritState p)
    {
        if (p.Id != JadeQueen || !Talent(p, 81) ||
            Team(mine).Sum(q => Fx(q).Jade.Expulsions) >= 3) return;
        ref var jade = ref Fx(p).Jade;
        jade.Expulsions++;
        jade.NextShield = Math.Min(200, 100 + 50 * JadeAllies(mine, p));
        QueueExpel(Lead(!mine));
    }

    private void JadeFaint(bool mine)
    {
        var p = Lead(mine);
        if (p.Id != JadeQueen || !p.Died || Fx(p).Jade.FaintTriggered) return;
        Fx(p).Jade.FaintTriggered = true;
        TriggerJadeExit(mine, p);
    }

    private void JadeLeave(bool mine, SpiritState old, SpiritState next, bool forced)
    {
        if (old.Id == JadeQueen)
        {
            ref var jade = ref Fx(old).Jade;
            if (!forced && !old.Died) TriggerJadeExit(mine, old);
            if (jade.NextShield > 0)
            {
                Shield(next, jade.NextShield);
                Fx(next).Jade.KingRefund |= next.Id == JadeKing;
            }
            jade.NextShield = jade.RecordedDamage = 0;
            jade.ChainThrough = jade.CounterRound = 0;
        }
        Fx(next).Jade.FaintTriggered = false;
    }

    private int JadePriority(SpiritState p, int id) =>
        p.Id == JadeQueen && Has(p, JadeGuard) && catalog.Skill((uint)id)?.DamageType == 3 ? 1 : 0;

    private double JadePowerRate(SpiritState p)
    {
        if (p.Id != JadeQueen || !Has(p, JadeGuard)) return 1;
        foreach (var q in Team(p == Mine))
            if (q.Id == JadeKing && Math.Abs(p.Index - q.Index) == 1)
                return 1 + .07 * q.Index;
        return 1;
    }

    private bool JadeMove(SpiritState p, SpiritState target, CombatSkill move, int opponent,
        bool first, bool activeCast, bool miss)
    {
        if (p.Id != JadeQueen || move.Id is not (JadeGuard or JadeChain or 3298)) return false;
        var cast = new MoveEffects(this, p, target, move, miss);
        ref var jade = ref Fx(p).Jade;
        switch (move.Id)
        {
            case JadeGuard:
                Cleanse(p);
                if (activeCast) jade.RecordedDamage = 0;
                Heal(p, p.MaxHp * 60 / 100);
                Up(p, 1);
                Up(p, 3);
                p.GetOrCreateGuard(JadeGuard).SetDuration(6);
                p.FieldStatusKnown = true;
                p.ImmuneDebuff = true;
                Summon(9, 6);
                break;
            case JadeChain:
                if (!activeCast)
                {
                    JadeFollow(p, target, 0, opponent, first);
                    break;
                }
                jade.ChainThrough = State.Round + 2;
                cast.Control(7);
                int hits = Math.Min(4, 1 + JadeAllies(p == Mine, p));
                for (int i = 0; i < hits && !p.Died && !target.Died; i++) cast.Fixed(40);
                if (Field == 9 && !p.Died)
                {
                    State.WeatherEndRound += (uint)hits;
                    Shield(p, 50 * hits, ShieldMode.Replace);
                }
                break;
            case 3298:
                int cleared = Bad(p) +
                    (Fx(p).Confused > 0 && !p.Buffs.Any(b => b.Id == 7) ? 1 : 0) +
                    (Fx(p).Paralyzed && !p.Buffs.Any(b => b.Id == 2) ? 1 : 0);
                Cleanse(p);
                cast.Refund();
                cast.Hit();
                if (cleared > 0)
                {
                    foreach (var ally in Team(p == Mine)) Heal(ally, Math.Min(240, cleared * 80));
                }
                else
                {
                    cast.Fixed(100);
                    cast.HealTeam(100);
                }
                break;
        }
        return true;
    }

    private void JadeAfterCast(SpiritState p, SpiritState target, int id, bool activeCast)
    {
        if (!activeCast || p.Died) return;
        if (Fx(p).Jade.KingRefund)
        {
            Fx(p).Jade.KingRefund = false;
            OtherPp(p, 0, 1);
        }
        if (JadePriority(p, id) == 0 || target.Died) return;
        foreach (ushort move in target.SkillIds)
            if (catalog.Skill(move)?.DamageType == 3) Slot(target, move, -2);
    }

    private void JadeFollow(SpiritState p, SpiritState target, int id, int opponent, bool first)
    {
        if (p.Id != JadeQueen || id == JadeChain || p.Died || target.Died) return;
        ref var jade = ref Fx(p).Jade;
        if (jade.ChainThrough == 0 || State.Round > jade.ChainThrough ||
            State.Round + 2 == jade.ChainThrough) return;
        ConsumeBlade(p,JadeChain);
        int loss = Math.Max(p.MaxHp - p.Hp, target.MaxHp - target.Hp);
        Damage(target, Math.Min(120, loss / 5), element: 5);
        if (first) jade.CounterRound = State.Round + 1;
        else
        {
            if (!target.Died) Slot(target, opponent, -1);
            foreach (var ally in Team(p == Mine))
                if (ally != p) Heal(ally, 80);
        }
    }

    private void JadeReceived(SpiritState source, SpiritState target, int lost, bool power, bool self)
    {
        if (target.Id != JadeQueen || lost <= 0) return;
        ref var jade = ref Fx(target).Jade;
        if (Has(target, JadeGuard)) jade.RecordedDamage += lost;
        if (power && !self && jade.CounterRound == State.Round + 1 && !target.Died)
            Damage(source, Math.Min(300, lost / 2), element: 5);
    }

    private void JadeEndRound(SpiritState p, SpiritState target)
    {
        if (p.Id != JadeQueen || p.Died) return;
        ref var jade = ref Fx(p).Jade;
        if (jade.ChainThrough == State.Round) jade.ChainThrough = 0;
        if (!p.Guards.Any(g => g.SkillId == JadeGuard && g.Turns == 1)) return;
        // 论坛详细条目记为末轮35%固伤，旧技能短文记为队友回血，待实战核对。
        Damage(target, jade.RecordedDamage * 35 / 100);
        jade.RecordedDamage = 0;
    }
}

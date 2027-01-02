using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private const int Salem = 3362, SalemGuard = 3810, SalemMelody = 3811, SalemCloud = 3812,
        SalemAria = 3813, SalemRecitative = 3814;

    internal struct SalemState
    {
        internal int CharmRounds, CharmTarget, LastCloudField, RecordedMove, RecordedGuard;
        internal uint FollowFrom, FollowThrough, HealCutThrough, CharmResetRound;
        internal bool Priority, CloudFollow, Nebula, CloudFieldRecorded, Following, GuardedCast, First, HitCharmed;
    }

    private static bool SalemBlood(SpiritState p) =>
        p.Id == Salem && (Talent(p, 118) || Talent(p, 119));

    private static bool SalemGuarded(SpiritState p) =>
        p.Id == Salem && FixedDamageForecast.Protected(p, SalemGuard);

    private static bool SalemImmune(SpiritState p, int status) =>
        p.Id == Salem && status is 1 or 2 or 8 or 10 or 13;

    private double SalemHealingRate(SpiritState p,bool resistCut=false)
    {
        double rate = !resistCut && Fx(p).Salem.HealCutThrough > State.Round && !Has(p,3907) ? .75 : 1;
        // 223359 R54：场下塞勒姆有1段旋律，与牦牛同样净回170，未额外增疗5%。
        return p.Id == Salem && (p == Mine || p == Rival) && Carries(p, SalemGuard) ?
            rate * (1 + .05 * Math.Clamp(p.Melody, 0, 6)) : rate;
    }

    private void InitializeSalem()
    {
        // 旧快照三歌后旋律计数可能停在6。无场地增疗时以已观测的5%档位校正。
        foreach(var pet in new[] { Mine, Rival })
            if(SalemBlood(pet) && pet.Chorus==3 && pet.Melody>=5 && Talent(pet,119) && Carries(pet,SalemGuard))
                pet.Melody=Field is not (8 or 24) && pet.HealingRate is byte rate && rate is >=105 and <=120 && rate%5==0
                    ? (rate-100)/5 : pet.Melody%5;
        foreach (var pet in new[] { Mine, Rival })
            if (pet.Id == Salem && !pet.Died && Fx(pet).Salem.RecordedGuard > 0 && !Has(pet,SalemMelody))
                GrantImmunity(pet,SalemMelody,Fx(pet).Salem.RecordedGuard);
        if (State.CharmTurns <= 0) return;
        var p = Lead(!State.CharmTargetMine);
        var t = Lead(State.CharmTargetMine);
        if (!SalemBlood(p) || State.CharmTargetIndex != t.Index) return;
        Fx(p).Salem.CharmTarget = t.Index;
        Fx(p).Salem.CharmRounds = Math.Clamp(State.CharmTurns, 0, 3);
    }

    private void RestoreSalem(SimEvent e, SimEvent? history)
    {
        if (e.Follow)
        {
            // 续段也能触发瑶阶惊鸿，但不能消耗留给下一次主动威力技能的效果。
            if (!e.Missed && e.Move>0 && BattleState.Find(Team(e.Mine),e.Actor) is {} source &&
                BattleState.Find(Team(!e.Mine),e.Target) is {} target &&
                catalog.Skill((uint)e.Move) is {PowerValue:>0} power)
                RestoreSalemHit(e,source,target,power,e.FieldBefore);
            return;
        }
        var p = BattleState.Find(Team(e.Mine),e.Actor);
        if (p == null) return;
        ref var s = ref Fx(p).Salem;
        if (e.Move < 0)
        {
            s = default;
            return;
        }
        if (e.Move > 0 && e.Move != SalemMelody && s.RecordedGuard > 0) s.RecordedGuard--;
        var t = BattleState.Find(Team(!e.Mine),e.Target);
        var move = e.Move > 0 ? catalog.Skill((uint)e.Move) : null;
        int hitField = e.FieldBefore;
        if (move?.PowerValue > 0)
        {
            // 瑶阶惊鸿在威力结算前召星云，克制关系已经反转。按开招场地会重复挂星云。
            if (s.Nebula && AdviceField.CanSummon(hitField,20,catalog)) hitField = 20;
            s.Priority = false;
            s.CloudFollow = false;
            s.Nebula = false;
        }
        if (t == null || e.Missed || move == null || e.Round == 0) return;
        bool charmed = e.SalemTargetCharmed ?? t.Charmed;
        if (e.Move == SalemMelody)
        {
            s.RecordedMove = e.OpponentCast(history)?.Move ?? 0;
            s.RecordedGuard = 5;
        }
        if (e.Move == SalemAria)
        {
            s.Priority = true;
            if (charmed && e.Round + 2 > State.Round)
            {
                s.FollowFrom = e.Round;
                s.FollowThrough = e.Round + 2;
            }
        }
        if (e.Move == SalemRecitative && charmed && e.Round + 3 > State.Round)
            Fx(t).Salem.HealCutThrough = e.Round + 3;
        if (e.Move == SalemCloud)
        {
            s.CloudFieldRecorded = e.EarlierOpponentCast() != null;
            s.LastCloudField = e.FieldBefore;
        }
        RestoreSalemHit(e,p,t,move,hitField);
    }

    private void RestoreSalemHit(SimEvent e,SpiritState p,SpiritState t,CombatSkill move,int hitField)
    {
        if (p.Id != Salem && t.Id != Salem || move.PowerValue <= 0 ||
            e.TargetLoss <= 0 && e.DirectHit <= 0) return;
        int relation = PowerRelation(p, t, move, move.Property, hitField,actorCharmed:e.SalemActorCharmed);
        if (relation < 0 && p.Id == Salem)
        {
            if (!e.Follow && e.Move == SalemCloud) Fx(p).Salem.CloudFollow = true;
            if (SalemGuarded(p)) Fx(p).Salem.Nebula = true;
        }
        if (relation > 0 && SalemGuarded(t)) Fx(t).Salem.Nebula = true;
    }

    private void SalemFieldChanged(int previous, int next)
    {
        if (previous == next || previous is 0 or 21 or 100 || !SalemBlood(Mine) && !SalemBlood(Rival)) return;
        bool environment = BloodRules.IsEnvironment(previous, catalog);
        foreach (bool mine in new[] { true, false })
        {
            var p = Lead(mine);
            if (p.Died || !SalemBlood(p)) continue;
            if (next == 0 && environment == Talent(p, 119))
                p.Chorus = Math.Min(3, p.Chorus + 1);
            else if (!environment && next != 0 && Talent(p, 118))
                p.Melody = Math.Min(6, Math.Max(0, p.Melody) + 1);
        }
    }

    private void SalemRound(SpiritState p, SpiritState t)
    {
        if (!SalemBlood(p) || p.Died || t.Died || t.Charmed) return;
        ref var fx = ref Fx(p).Salem;
        if (fx.CharmResetRound == State.Round + 1) return;
        if (fx.CharmTarget != t.Index)
        {
            fx.CharmTarget = t.Index;
            fx.CharmRounds = 0;
        }
        if (++fx.CharmRounds >= 3) t.Charmed = true;
    }

    private void SalemSwitch(SpiritState outgoing, SpiritState opposing)
    {
        Fx(opposing).Salem.CharmRounds = 0;
        Fx(outgoing).Salem = default;
    }

    private void SalemBeginPower(SpiritState p, CombatSkill move)
    {
        if (p.Id != Salem || move.PowerValue <= 0) return;
        ref var s = ref Fx(p).Salem;
        s.Priority = false;
        if (!s.Nebula) return;
        s.Nebula = false;
        Summon(20, 4);
    }

    private void SalemAfterPower(SpiritState p, SpiritState t, CombatSkill move, int relation, int hit)
    {
        if (hit <= 0) return;
        if (relation > 0 && SalemGuarded(t)) Fx(t).Salem.Nebula = true;
        if (p.Id != Salem) return;
        ref var s = ref Fx(p).Salem;
        if (relation < 0 && SalemGuarded(p)) s.Nebula = true;
        if (SalemFollowPower(p, move)) return;
        if (s.CloudFollow)
        {
            s.CloudFollow = false;
            Damage(t, Math.Min(120, hit * 30 / 100), element:move.Property);
        }
        if (move.Id == SalemCloud && relation < 0) s.CloudFollow = true;
    }

    private void SalemFinishCast(SpiritState p, CombatSkill move, int fieldBefore)
    {
        if (!SalemBlood(p) || p.Died) return;
        bool change = move.DamageType == 3;
        if (Talent(p, 118) && change) Summon(20, 6);
        if (Talent(p, 119) && (Field is 0 or 100 || BloodRules.IsEnvironment(Field, catalog)))
        {
            int gain = change && (fieldBefore is 0 or 100) ? 2 : 1;
            p.Melody = Math.Min(6, Math.Max(0, p.Melody) + gain);
        }
        int cost = Talent(p, 119) ? 5 : 3;
        if (p.Melody >= cost)
        {
            p.Melody -= cost;
            p.Chorus=Math.Min(3,p.Chorus+1);
            p.Stages[4] = 1;
        }
        if (p.Chorus > 0 && !HealingBlocked(p)) ApplyHealing(p, p.Chorus, false);
    }

    private int SalemPriority(SpiritState opponent, int move, int priority) =>
        Has(opponent, SalemMelody) && Fx(opponent).Salem.RecordedMove == move ? (int)Math.Ceiling(priority / 2.0) : priority;

    private void BeginSalemMelody(SpiritState p, bool active, bool first, bool miss)
    {
        if (p.Id != Salem) return;
        ref var s = ref Fx(p).Salem;
        s.GuardedCast = active && !miss && Has(p, SalemMelody);
        s.First = first;
        s.HitCharmed = false;
    }

    private int SalemMelodyDamage(SpiritState p, SpiritState t, int amount, bool power)
    {
        if (p.Id != Salem || !t.Charmed || !Fx(p).Salem.GuardedCast) return amount;
        ref var s = ref Fx(p).Salem;
        s.HitCharmed = true;
        return !power && s.First ? amount * 5 / 4 : amount;
    }

    private void FinishSalemMelody(SpiritState p, int slot)
    {
        if (p.Id != Salem) return;
        ref var s = ref Fx(p).Salem;
        if (s.GuardedCast && !s.First && s.HitCharmed && !p.Died) Change(p, slot, 1);
        s.GuardedCast = false;
    }

    private int SalemHealLimit(SpiritState pet)
    {
        if (!pet.Charmed || pet != Mine && pet != Rival) return pet.MaxHp;
        var opponent = pet == Mine ? Rival : Mine;
        return !opponent.Died && opponent.Id == Salem && Talent(opponent,118)
            ? Math.Max(pet.Hp, pet.MaxHp * 85 / 100) : pet.MaxHp;
    }

    private int SalemRelation(SpiritState p, SpiritState t, int relation, bool? actorCharmed=null)
    {
        if (relation > 0 && t.Id == Salem && Talent(t, 119) && (actorCharmed??p.Charmed)) return 0;
        if (relation < 0 && p.Id == Salem && p.Chorus >= 3 && Carries(p, SalemGuard)) return 0;
        return relation;
    }

    private double SalemPowerRate(SpiritState p, SpiritState t, int relation)
    {
        double rate = relation > 0 && (Talent(p, 118) || Talent(t, 118)) ? .75 : 1;
        if (p.Id != Salem) return rate;
        if (SalemBlood(p))
        {
            if (Talent(p, 119) && BloodRules.IsEnvironment(Field, catalog)) rate *= 1.25;
        }
        return Carries(p, SalemGuard) ? rate * 1.35 : rate;
    }

    private bool SalemFollowPower(SpiritState p, CombatSkill move) =>
        Fx(p).Salem.Following || Fx(p).Ladder.Visit.Follow || Fx(p).Duel.Repeat ||
        Fx(p).LastSkill != move.Id;

    private int SalemDamage(SpiritState p, int amount, bool power)
    {
        if (SalemGuarded(p)) amount = Math.Max(1, amount - 80);
        if (power && p.Id == Salem && Carries(p, SalemGuard))
            amount = Math.Max(1, amount * (80 - Math.Min(30, 10 * p.Stages.Count(stage => stage < 0))) / 100);
        return amount;
    }

    private void SalemMove(SpiritState p, SpiritState t, CombatSkill move,
        int opponent, bool first, bool active, bool miss)
    {
        if (miss || !active) return;
        var cast = new MoveEffects(this, p, t, move, false);
        ref var s = ref Fx(p).Salem;
        var rivalMove = opponent > 0 ? catalog.Skill((uint)opponent) : null;
        bool charmed = t.Charmed;
        switch (move.Id)
        {
            case SalemGuard:
                Cleanse(p);
                Heal(p, p.MaxHp * 60 / 100);
                Guard(p, SalemGuard, 6, false);
                break;
            case SalemMelody:
                Heal(p, p.MaxHp * 30 / 100);
                if (SalemBlood(p) && p.Chorus == 0 && charmed)
                {
                    t.Charmed = false;
                    s.CharmRounds = 0;
                    s.CharmResetRound = State.Round + 1;
                    p.Chorus = 1;
                    OtherPp(p, 0, 2);
                }
                cast.Fixed(80 + 40 * Math.Max(0, p.Chorus));
                if (p.Chorus > 0) p.Melody = Math.Min(6, Math.Max(0, p.Melody) + 1);
                if (rivalMove?.DamageType == 3) Heal(p, 120);
                else if (rivalMove?.PowerValue > 0) cast.Fixed(Math.Min(200, rivalMove.PowerValue * 6 / 5));
                s.RecordedMove = rivalMove == null ? 0 : opponent;
                GrantImmunity(p, SalemMelody, 5);
                break;
            case SalemCloud:
                bool reset = Clear(p, force:true, both:true);
                int openingField = Field;
                bool lower = s.CloudFieldRecorded && s.LastCloudField == openingField;
                s.CloudFieldRecorded = !first;
                s.LastCloudField = openingField;
                // 先回首格，再判空槽。R45首格0→1，后手平波再删回0。
                Change(p, 0, 1);
                if (first)
                {
                    for (int i = 0; i < p.SkillIds.Length; i++)
                        if (p.SkillIds[i] != 0 && p.KnownPpAt(i) == 0) Change(p, i, 1);
                    if (AdviceField.CanSummon(Field, 3, catalog)) Summon(3, 4);
                    else if (BloodRules.IsEnvironment(Field, catalog)) SetField(Field, FieldTime - 3);
                }
                else Slot(t, Fx(t).LastActive, -3);
                int rolled=PowerRoll(p,t,move);
                int hit=ApplyPower(p,t,move,rolled);
                if (reset && hit > 0)
                {
                    // R9/R12 追加1回1，R40 追加27回27。两段分开减伤。
                    int drain=cast.Fixed(Math.Min(150,rolled*35/100));
                    Heal(p,drain);
                }
                if (lower) Up(t, 3, -1);
                break;
            case SalemAria:
                if (first && Field == 20) Fx(p).Dodge = true;
                if (rivalMove != null) Slot(t, opponent, -3);
                Clear(t, force:p.Chorus > 0);
                cast.Hit();
                // R3 and R6 report the power hit first. The machine shell
                // advances between hits, so it reduces the fixed hit at its next tier.
                cast.Fixed(Math.Min(120, Stat(t, 3) / 5));
                s.Priority = true;
                if (charmed)
                {
                    Slot(p, SalemGuard, 1);
                    s.FollowFrom = State.Round + 1;
                    s.FollowThrough = State.Round + 3;
                }
                break;
            case SalemRecitative:
                int hp = t.Hp;
                cast.Control(4);
                cast.Delete(charmed ? 2 : 1);
                if (charmed) Fx(t).Salem.HealCutThrough = State.Round + 4;
                if (first && rivalMove?.DamageType == 3 && !Fx(t).Duel.Repeat && !Fx(t).Ladder.Visit.Follow)
                    cast.Fixed(Math.Min(200, rivalMove.Speed * 15));
                if (charmed && hp * 2 >= t.MaxHp)
                    cast.Fixed(Math.Min(120, hp * 15 / 100));
                cast.Hit();
                Heal(p, 60 + 40 * Math.Max(0, p.Chorus));
                cast.Refund();
                break;
        }
    }

    private void SalemFollow(SpiritState p, SpiritState t)
    {
        if (p.Id != Salem || p.Died || t.Died) return;
        ref var s = ref Fx(p).Salem;
        uint round = State.Round + 1;
        if (s.FollowFrom >= round || s.FollowThrough < round) return;
        var move = catalog.Skill(SalemAria)!;
        var roll = line.FollowRolls?.FirstOrDefault(r => r.Turn == turn && r.Mine == (p == Mine) && r.Skill == SalemAria);
        bool dodge = JanStoneDodge(t) || WillWuDodge(t) || Fx(t).Dodge || Fx(t).WindDodge || Fx(t).HuntDodge;
        dodge |= ConsumeBlade(p,SalemAria);
        if (!BattleAccuracy.Lands(HitRule.Normal, false, dodge, roll?.Miss == true)) return;
        if (roll?.Skill != SalemAria && !line.RecordedAccuracy &&
            !ArenaRoll(p, BattleMatchup.FieldAccuracy(Field, move.Property, 100), RollKind.Accuracy)) return;
        bool critical = Fx(p).Critical;
        s.Following = true;
        Fx(p).Critical = roll?.Critical == true && !WuSuppressChanceCritical() && !Carries(p, 3910) && Fx(t).Ladder.Visit.NoCrit == 0;
        Power(p, t, move, bonus:40);
        Fx(p).Critical = critical;
        s.Following = false;
    }
}

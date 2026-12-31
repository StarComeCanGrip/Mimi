using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal enum ChaiKeExpression : byte
{
    None, Smile, Neutral, Angry
}

internal sealed partial class BattleSimulation
{
    private struct ChaiKeState
    {
        internal ChaiKeExpression Expression;
        internal int PowerDamage;
        internal byte Bias;
        internal bool UpdateBias, TookSplash, TookCritical;
    }

    internal int ChaiKeRolls { get; private set; }

    private void BeginChaiKeExpression(SpiritState pet, CombatSkill move, bool mine, bool active, bool miss)
    {
        if (pet.Id != 3443 || !active || miss || move.Id == 3991 ||
            move.DamageType is not (1 or 2) || !Has(pet, 3991)) return;

        ref var state = ref Fx(pet).ChaiKe;
        var expression = ChaiKeExpression.None;
        if (line.ChaiKeRolls != null)
            foreach (var recorded in line.ChaiKeRolls)
                if (recorded.Turn == turn && recorded.Mine == mine)
                {
                    expression = recorded.Expression;
                    break;
                }

        if (expression == ChaiKeExpression.None)
        {
            // The source only specifies how the weights change. Use one extra
            // ticket per applicable condition until exact probabilities are known.
            int smile = 1 + (state.Bias & 1);
            int neutral = 1 + ((state.Bias >> 1) & 1);
            int angry = 1 + ((state.Bias >> 2) & 1);
            int count = smile + neutral + angry;
            int draw = SkillRoll is int seed ? (mine ? seed : seed / 60) % 60 * count / 60 :
                Sample(mine, count, 3991);
            expression = draw < smile ? ChaiKeExpression.Smile :
                draw < smile + neutral ? ChaiKeExpression.Neutral : ChaiKeExpression.Angry;
        }

        state.Expression = expression;
        ChaiKeRolls |= (int)expression << (mine ? 0 : 2);
        switch (expression)
        {
            case ChaiKeExpression.Smile when pet.Stages[5] < 1:
                Up(pet, 5);
                break;
            case ChaiKeExpression.Neutral when pet.Stages[6] < 1:
                Up(pet, 6);
                break;
            case ChaiKeExpression.Angry:
                // The 3992 cast itself raises speed. The replay shows one
                // speed stage on an angry 3992, including below the stage cap.
                if (move.Id != 3992) Up(pet, 4);
                Fx(pet).Critical = true;
                break;
        }
    }

    private void ResolveChaiKeAttack(SpiritState pet, SpiritState target, MoveEffects cast, bool miss)
    {
        if (miss) return;
        Up(pet, 4);
        int PowerSlots(SpiritState member) =>
            member.SkillIds.Count(id => catalog.Skill(id)?.DamageType is 1 or 2);
        if (PowerSlots(pet) >= PowerSlots(target)) cast.Fixed(100);
        if (!cast.Control(11)) Slot(target, Fx(target).LastSkill, -2);
        int bonus = Fx(pet).ChaiKe.Expression switch
        {
            ChaiKeExpression.Smile => 20,
            ChaiKeExpression.Neutral => 50,
            ChaiKeExpression.Angry => 80,
            _ => 0
        };
        cast.Hit(bonus);
        Fx(pet).ChaiKe.UpdateBias = pet.Id == 3443;
    }

    private void FinishChaiKeExpression(SpiritState pet, SpiritState target, int skill)
    {
        ref var state = ref Fx(pet).ChaiKe;
        if (!pet.Died)
            switch (state.Expression)
            {
                case ChaiKeExpression.Smile:
                    Heal(pet, Math.Min(180, state.PowerDamage));
                    OtherPp(pet, skill, 1);
                    break;
                case ChaiKeExpression.Neutral:
                    if (BattleDamageCalculator.Power(pet.Level, 100, Stat(pet, 2), Stat(target, 3),
                        pet.Stages[2], target.Stages[3]) is {} range)
                    {
                        int fixedDamage = BattleDamageCalculator.ResolvePower(range, DamageRoll(pet), false, 100);
                        Damage(target, Math.Min(120, fixedDamage));
                    }
                    Bench(pet != Mine, 100);
                    break;
                case ChaiKeExpression.Angry:
                    OtherPp(target, 0, -2);
                    break;
            }
        state.PowerDamage = 0;
        state.Expression = ChaiKeExpression.None;
    }

    private void EndChaiKeRound(SpiritState pet, SpiritState target)
    {
        ref var state = ref Fx(pet).ChaiKe;
        state.Bias = state.UpdateBias ? (byte)((TotalPp(pet) < TotalPp(target) ? 1 : 0) |
            (state.TookSplash ? 2 : 0) | (state.TookCritical ? 4 : 0)) : (byte)0;
        state.UpdateBias = state.TookSplash = state.TookCritical = false;
    }
}

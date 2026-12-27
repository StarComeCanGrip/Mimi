using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Behavior;

public static class HealPolicy
{
    public const int ChangYuBieYin = 2647;
    public const int DiaoLongRuHuaHun = 3748;

    public static HealPlan Plan(string? description) => HealDescription.Parse(description);
    public static HealScope Scope(string? description) => Plan(description).Scope;
    public static bool HealsTeam(string? description) => Plan(description).HealsMates;
    public static bool IsLowestHp(string? description) => Plan(description).Pick == HealPick.LowestHp;

    public static HealPlan PlanFor(int skillId, string? description, int ppNow, int ppMax = 3)
    {
        if (ppNow == 0) return HealPlan.None;
        if (skillId != ChangYuBieYin) return Plan(description);
        int available = ppNow < 0 ? ppMax : ppNow;
        if (available <= 0) return HealPlan.None;
        return BenchAlly(available >= 3 ? HealPick.LowestMaxHp : HealPick.LowestHpValue);
    }

    public static HealPlan PpPlanFor(int skillId, int ppNow, bool extraPpCost = false, int sketchTarget = -1)
    {
        if (ppNow == 0) return HealPlan.None;
        int available = ppNow - (extraPpCost ? 1 : 0);
        return skillId switch
        {
            1605 => BenchAlly(HealPick.LowestHpValue, 30),
            1827 => BenchAlly(HealPick.LowestHpValue, 20),
            1871 => BenchAlly(HealPick.LowestHpValue),
            ChangYuBieYin => PlanFor(skillId, null, ppNow) with { AssumeHealerActive = true },
            DiaoLongRuHuaHun when available >= 3 => BenchAlly(HealPick.LowestMaxHp) with
            {
                AssumeHealerActive = true,
                ExtraTarget = available >= 5 && sketchTarget >= 0 ? sketchTarget : null
            },
            _ => HealPlan.None
        };
    }

    private static HealPlan BenchAlly(HealPick pick, int preHealPercent = 0) =>
        new(HealScope.Ally, pick, BenchOnly: true, preHealPercent);

    public static int PickOneTarget(IReadOnlyList<HealCandidate> allies,
        IEnumerable<(int Index, HealPlan Plan)> healers, int activeIndex = -1) =>
        PickPpTargets(allies, healers, activeIndex).Primary;

    public static (int Primary, int Extra) PickPpTargets(IReadOnlyList<HealCandidate> allies,
        IEnumerable<(int Index, HealPlan Plan)> healers, int activeIndex = -1)
    {
        bool Alive(int index) => allies.Any(ally => ally.Index == index && ally.Alive);
        foreach (var (healer, plan) in healers)
        {
            if (!Alive(healer)) continue;
            int active = plan.AssumeHealerActive ? healer : activeIndex;
            int primary = PickTarget(allies, plan, healer, active);
            if (primary < 0) continue;
            if (plan.ExtraTarget is int extra && extra != primary && extra != healer && extra != active && Alive(extra))
                return (primary, extra);
            return (primary, -1);
        }
        return (-1, -1);
    }

    public static int PickTarget(IReadOnlyList<HealCandidate> allies, string? description, int healerIndex) =>
        PickTarget(allies, Plan(description), healerIndex);

    public static int PickTarget(IReadOnlyList<HealCandidate> allies, HealPlan plan, int healerIndex, int activeIndex = -1)
    {
        if (plan.Scope != HealScope.Ally) return -1;
        int recovery = plan.PreHealPercent > 0
            ? (int)((long)allies.FirstOrDefault(ally => ally.Index == healerIndex).MaxHp * plan.PreHealPercent / 100)
            : 0;
        int HpAfterRecovery(HealCandidate ally) => recovery <= 0 ? ally.Hp : Math.Min(ally.MaxHp, ally.Hp + recovery);

        var targets = allies.Where(ally => ally.Alive && ally.Index != healerIndex && (!plan.BenchOnly || ally.Index != activeIndex));
        var ordered = plan.Pick switch
        {
            HealPick.First => targets.OrderBy(ally => ally.Index),
            HealPick.LowestHp => targets.OrderBy(ally => ally.HpPercent).ThenByDescending(ally => ally.MaxHp),
            HealPick.HighestHp => targets.OrderByDescending(ally => ally.Hp),
            HealPick.LowestMaxHp => targets.OrderBy(ally => ally.MaxHp),
            HealPick.LowestHpValue => targets.OrderBy(HpAfterRecovery),
            _ => targets.OrderByDescending(ally => ally.MaxHp)
        };
        return ordered.ThenBy(ally => ally.Index).Select(ally => ally.Index).FirstOrDefault(-1);
    }
}

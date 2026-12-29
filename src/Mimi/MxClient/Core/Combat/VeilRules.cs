using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal static class VeilRules
{
    internal const int Fog = 1, Blade = 2;
    internal static int Marks(SpiritState pet) =>
        (pet.TalentDisplayMarks.ContainsKey("veil_fog") ? Fog : 0) |
        (pet.TalentDisplayMarks.ContainsKey("veil_blade") ? Blade : 0);

    internal static int GuardHeal(int uses) => Math.Min(550, 200 + 50 * uses);
    internal static int Reduction(int uses) => Math.Min(20, 5 + 5 * uses);
    internal static int PierceBonus(int negativeLevels, int positiveLevels) =>
        Math.Min(110, 15 * negativeLevels + 25 * positiveLevels);
    internal static int PierceHeal(int statuses, int negativeLevels) =>
        Math.Min(300, 50 * (statuses + negativeLevels));
    internal static int Splash(int damage, bool moon) => Math.Min(200, damage * (moon ? 60 : 40) / 100);
    internal static int ChainHeal(int negativeStats) => 120 + 30 * negativeStats;
    internal static int ChainFixed(int lost) => Math.Min(150, 50 + 40 * lost / 100);
    internal static int BranchSplash(int own, int enemy) => Math.Max(15, 15 * (enemy - own));
    internal static int BranchAttack(int stage) => stage < 3 ? stage + 1 : stage;
    internal static int BranchFixed(int gap) => Math.Clamp(gap, 0, 120);

    internal static bool RandomPriority(SpiritState pet, CombatSkill skill) =>
        skill.Property == 16 && BloodRules.HasAwakenedTalent(pet, 120);
    internal static int Priority(SpiritState pet, CombatSkill skill, bool early, int field)
    {
        if (RandomPriority(pet, skill)) return skill.Speed + (early != (field == 7) ? 1 : -1);
        return skill.Speed - (skill.Id == 3818 && (Marks(pet) & Blade) != 0 ? 1 : 0);
    }

    internal static string? Describe(BattleState state, SpiritState pet, bool own)
    {
        if (pet.Id != 3366 || pet.Died) return null;
        var enemies = own ? state.RivalSpirits : state.MySpirits;
        var target = own ? state.RivalActive : state.MyActive;
        var bench = enemies.Where(p => p.Hp > 0 && p.Index != target?.Index).OrderBy(p => p.Index).ToArray();
        bool veil = BloodRules.HasAwakenedTalent(pet, 120);
        string text = (own ? "我方" : "对方") + "恶灵总长";
        if (veil)
        {
            int empty = Enumerable.Range(0, 4).Count(i => pet.SkillIds[i] != 0 && pet.KnownPpAt(i) == 0);
            text += $"确认空槽{empty}，结算后两空查剩余驱逐次数";
            if (bench.Length > 0) text += $"，按现血可能拉敌{bench.MinBy(p => p.Hp)!.Index}号";
        }
        if (Array.IndexOf(pet.SkillIds, (ushort)3819) is >= 0 and var slot && pet.KnownPpAt(slot) != 0)
        {
            text += veil ? "，骸灵9或11速" : "，骸灵基础10速";
            if (bench.Length > 0) text += $"，命中波及敌{bench.MaxBy(p => p.Hp)!.Index}号";
        }
        return text;
    }
}

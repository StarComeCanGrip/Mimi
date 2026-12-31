using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal static class SuoRules
{
    internal const ushort Controls = 1 | 2 | 8 | 64 | 128 | 1024 | 4096;
    internal static int MistPercent(SpiritState attacker,SpiritState pet) =>
        100-Math.Min(80,10+15*attacker.Stages.Sum(s=>Math.Max(0,s))+
            20*pet.Buffs.Where(b=>BuffNames.Status(b.Id).Length>0).Select(b=>b.Id).Distinct().Count());
    internal static int BranchReduction(SpiritState pet,CombatCatalog catalog) =>
        Math.Min(80,10+20*pet.Stages.Sum(s=>Math.Max(0,-s))+
            30*pet.SkillIds.Count(id=>id!=0 && catalog.Skill(id) is {Property:not 5}));
    internal static int VineStage(SpiritState enemy) => Math.Clamp(enemy.Stages.Max(),0,3);
    internal static int VineBonus(SpiritState pet) => Math.Max(0,pet.MaxHp-pet.Hp)/5;
}

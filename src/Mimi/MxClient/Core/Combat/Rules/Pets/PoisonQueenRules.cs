namespace MxClient.Core.Combat;

internal static class PoisonQueenRules
{
    // 紫薇莨儿、堇楹仙子、蔓羽毒后共用技能机制。面板仍按各自的种族编号读取。
    internal static bool AppliesTo(uint? species) => species is 2376 or 2377 or 2378;

    // 常驻六免独立于临时防控，不包含束缚和诅咒。
    internal static bool InnateImmunity(uint species, byte status) =>
        AppliesTo(species) && status is 1 or 2 or 4 or 7 or 8 or 11;
}

using System.Linq;

namespace MxClient.Core.Combat.Recovered;

internal static class SkillHitCountPolicy
{
    public static bool IsDance(int species, ushort skill) => species == 3285 && skill == 3615;

    public static int Maximum(int species, ushort skill, int pp)
    {
        if (pp == 0) return 1;
        if (IsDance(species, skill)) return 3;
        return pp < 0 ? 10 : pp;
    }

    public static int? LastReportedPp(FightResult? result, uint owner, int slot, int skillIndex)
    {
        if (result == null || skillIndex < 0) return null;
        var last = result.Blocks.Select(block => block.Value).OfType<AttackResInfo>()
            .SelectMany(attack => attack.AttackAffects)
            .LastOrDefault(affect => affect.IsPp && affect.Id == owner && affect.Index == slot && skillIndex < affect.PpVar.Length);
        return last?.PpVar[skillIndex];
    }
}

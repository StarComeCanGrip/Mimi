using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

public sealed record OwnBattlePanelEvidence(ushort Attack, uint CatchTime, long ObservedAtMs)
{
    public static void Capture(CombatModel model, uint account, IReadOnlyList<TeamPet> team, long observedAtMs, long nowMs)
    {
        bool currentTeam = account != 0 && account == model.MyUin && observedAtMs > 0
            && nowMs >= observedAtMs && nowMs - observedAtMs <= 300_000;

        foreach (SpiritState pet in model.MySpirits)
        {
            pet.OwnPanelEvidence = null;
            pet.OwnPanelSpeed = null;
            if (!currentTeam || MatchTeamPet(pet, team) is not TeamPet entry)
                continue;

            pet.OwnPanelSpeed = entry.PanelSpeed is > 0 ? entry.PanelSpeed : null;

            // Attack evidence is used in combat deductions and requires an unambiguous full moveset.
            if (entry.PanelAttack is > 0 && entry.Skills.Count == 4
                && model.MySpirits.Count(other => other.Id == pet.Id) == 1
                && team.Count(other => other.Species == pet.Id) == 1)
            {
                pet.OwnPanelEvidence = new(entry.PanelAttack.Value, entry.CatchTime, observedAtMs);
            }
        }
    }

    internal static void UpdateSpeeds(CombatModel model, IReadOnlyList<TeamPet> team)
    {
        foreach (SpiritState pet in model.MySpirits)
        {
            ushort? speed = MatchTeamPet(pet, team)?.PanelSpeed;
            pet.OwnPanelSpeed = speed is > 0 ? speed : null;
        }
    }

    private static TeamPet? MatchTeamPet(SpiritState pet, IReadOnlyList<TeamPet> team)
    {
        if (pet.Index is < 1 or > 6 || pet.Level == 0)
            return null;

        TeamPet? match = null;
        foreach (TeamPet entry in team)
        {
            if (entry.Slot != pet.Index || entry.Species != pet.Id || entry.Level != pet.Level)
                continue;
            if (match != null)
                return null;
            match = entry;
        }
        return match is { CatchTime: > 0 } && match.Skills.Select(skill => skill.Id)
            .SequenceEqual(pet.SkillIds.Where(id => id != 0)) ? match : null;
    }
}

using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

// Only these battle values reach the advisor. Instance and account identifiers stay local.
internal sealed record BattlePanelStats(ushort? Attack, ushort? Defense, ushort? MagicAttack, ushort? MagicDefense);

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
            pet.OwnStats = null;
            if (!currentTeam || MatchTeamPet(pet, team) is not TeamPet entry)
                continue;

            ApplyPanel(pet, entry);

            // Attack evidence is used in combat deductions and requires an unambiguous full moveset.
            if (entry.PanelAttack is > 0 && entry.Skills.Count == 4
                && model.MySpirits.Count(other => other.Id == pet.Id) == 1
                && team.Count(other => other.Species == pet.Id) == 1)
            {
                pet.OwnPanelEvidence = new(entry.PanelAttack.Value, entry.CatchTime, observedAtMs);
            }
        }
    }

    internal static bool Complete(TeamPet pet) => pet is { CatchTime: > 0, PanelSpeed: > 0, PanelAttack: > 0,
        PanelDefense: > 0, PanelMagic: > 0, PanelMagicDefense: > 0 };

    private static void ApplyPanel(SpiritState pet, TeamPet? entry)
    {
        static ushort? Positive(ushort? value) => value is > 0 ? value : null;
        pet.OwnPanelSpeed = Positive(entry?.PanelSpeed);
        var stats = new BattlePanelStats(Positive(entry?.PanelAttack), Positive(entry?.PanelDefense),
            Positive(entry?.PanelMagic), Positive(entry?.PanelMagicDefense));
        pet.OwnStats = stats is (null, null, null, null) ? null : stats;
    }

    internal static bool UpdatePanels(CombatModel model, IReadOnlyList<TeamPet> team)
    {
        bool changed = false;
        foreach (SpiritState pet in model.MySpirits)
        {
            var before = (pet.OwnPanelSpeed, pet.OwnStats);
            var entry = MatchTeamPet(pet, team);
            ApplyPanel(pet, entry);
            if (pet.OwnPanelEvidence is { } old && (old.CatchTime != entry?.CatchTime || old.Attack != entry?.PanelAttack))
                pet.OwnPanelEvidence = null;
            changed |= before != (pet.OwnPanelSpeed, pet.OwnStats);
        }
        return changed;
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

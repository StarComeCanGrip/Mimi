using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Combat;

namespace MxClient.Core.Pet;

internal static class TeamPlanSnapshot
{
    internal static bool Matches(uint expectedAccount, uint currentAccount, IReadOnlyList<TeamPlanPet> saved, IReadOnlyList<TeamPet>? current)
    {
        if (expectedAccount == 0 || expectedAccount != currentAccount || current == null || saved.Count == 0 || current.Count != saved.Count)
            return false;
        var (pets, missing) = TeamCarryRunner.FromBag(current);
        return missing == 0 && pets.Select(pet => (pet.Id, pet.CatchTime))
            .SequenceEqual(saved.Select(pet => (pet.Id, pet.CatchTime)));
    }

    internal static List<TeamPlanPet> WithEquipment(IReadOnlyList<TeamPlanPet> pets,
        IReadOnlyDictionary<(int Species, uint Catch), List<PlanEquip>> equipment)
    {
        return pets.Select(pet => pet with
        {
            Equips = equipment.TryGetValue((pet.Id, pet.CatchTime), out var items) ? items.ToArray() : []
        }).ToList();
    }
}

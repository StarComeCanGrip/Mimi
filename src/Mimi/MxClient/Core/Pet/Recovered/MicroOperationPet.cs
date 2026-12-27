using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Pet.Recovered;

internal sealed record MicroOperationPet(int Slot, string Name, IReadOnlyList<MicroOperationSkill> Skills,
    int Species = 0, uint CatchTime = 0)
{
    public override string ToString() => $"{Slot}. {Name}";

    internal static MicroOperationPet? FindUnique(IEnumerable<MicroOperationPet> pets, int species, uint catchTime)
    {
        if (species <= 0 || catchTime == 0) return null;
        var matches = pets.Where(pet => pet.Species == species && pet.CatchTime == catchTime).Take(2).ToArray();
        return matches.Length == 1 ? matches[0] : null;
    }
}

using System.Collections.Generic;

namespace MxClient.Core.Pet;

public record struct TeamPlanPet(int Id, uint CatchTime, IReadOnlyList<PlanEquip>? Equips = null)
{
    public int Id { get; init; } = Id;
    public uint CatchTime { get; init; } = CatchTime;
    public IReadOnlyList<PlanEquip>? Equips { get; set; } = Equips;
}

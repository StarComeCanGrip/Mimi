using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Pet;

internal sealed class EquipmentSelection
{
    private readonly EquipWish wish;
    private readonly HashSet<(int Species, uint Catch)> bag;
    private readonly (int Species, uint Catch) leader;
    private readonly (int Species, uint Catch) target;

    public EquipmentSelection(EquipWish wish, IReadOnlyList<(int Species, uint Catch)> bag, int species, uint catchTime)
    {
        this.wish = wish;
        this.bag = bag.ToHashSet();
        leader = bag.Count > 0 ? bag[0] : default;
        target = (species, catchTime);
    }

    private bool Available(EquipItem item)
    {
        if (!item.Worn || item.WornBy(target.Species, target.Catch) || wish.FromAll) return true;
        var owner = (item.WearerSpecies, item.WearerCatch);
        return bag.Contains(owner) ? wish.FromBagBack && owner != leader : wish.FromStorage;
    }

    public EquipItem? Best(IEnumerable<EquipItem> items, int type, int baseAttr) => items
        .Where(item => item.Type == type && (baseAttr == 0 || item.BaseAttr == baseAttr) && Available(item))
        .OrderByDescending(item => wish.SpecialAttr != 0 && item.SpecialAttr == wish.SpecialAttr ? item.SpecialValue : -1)
        .ThenByDescending(item => item.BaseValue)
        .ThenByDescending(item => item.SpecialValue)
        .FirstOrDefault();
}

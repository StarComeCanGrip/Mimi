using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Pet;

public sealed partial class EquipRunner
{
    public async Task<Dictionary<(int Species, uint Catch), List<PlanEquip>>?> WornByAsync(CancellationToken ct)
    {
        if (CheckAccess() != null) return null;
        var items = await ListAsync(ct);
        return items?.Where(item => item.Worn)
            .GroupBy(item => (item.WearerSpecies, item.WearerCatch))
            .ToDictionary(group => group.Key, group => group.Select(item => new PlanEquip(item.ServerId, item.Uid)).ToList());
    }

    private static EquipItem? FindItem(List<EquipItem> items, PlanEquip wanted) =>
        items.FirstOrDefault(item => item.ServerId == wanted.ServerId && item.Uid == wanted.Uid);

    public async Task<string> ApplyPlanAsync(
        IReadOnlyList<(int Species, uint Catch, int BagIndex, IReadOnlyList<PlanEquip> Equips)> plan, CancellationToken ct)
    {
        if (CheckAccess() is string blocked) return blocked;
        var items = await ListAsync(ct);
        if (items == null) return "装备列表没回包或看不懂，没穿装备。";
        int changed = 0, kept = 0, missing = 0, notInBag = 0;
        foreach (var (species, catchTime, bagIndex, equips) in plan)
        {
            if (bagIndex < 0)
            {
                notInBag += equips.Count;
                continue;
            }
            foreach (var wanted in equips)
            {
                if (CheckAccess() is string error) return error;
                var item = FindItem(items, wanted);
                if (item == null) { missing++; continue; }
                if (item.WornBy(species, catchTime)) { kept++; continue; }
                if (await ReplaceAsync(items, item, bagIndex, species, catchTime, ct) is string failure) return failure;
                log?.Invoke($"equip plan-wear {item.Name} sid=0x{item.ServerId:X} uid={item.Uid} to={species}#{bagIndex + 1}");
                changed++;
            }
        }
        var actual = await ListAsync(ct);
        int unresolved = actual == null ? -1 : plan.Where(pet => pet.BagIndex >= 0).Sum(pet =>
            pet.Equips.Count(wanted => FindItem(actual, wanted)?.WornBy(pet.Species, pet.Catch) == false));
        string summary = $"装备已按方案穿好（换了 {changed} 件，原本就穿着 {kept} 件）";
        if (missing > 0) summary += $"；有 {missing} 件记录的装备已经不在了";
        if (notInBag > 0) summary += $"；有宠物没带上，它的 {notInBag} 件装备没穿";
        if (unresolved > 0) summary += $"；还有 {unresolved} 件没穿上（可以再点一次「确认带宠」或用装备管理）";
        if (unresolved < 0) summary += "（复查列表没回包）";
        return summary;
    }
}

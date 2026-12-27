using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MxClient.Core.Combat;

namespace MxClient.Core.Pet;

public sealed partial class EquipRunner
{
    private const string NoList = "装备列表没回包或看不懂，已停止。";
    private readonly ITeamLink link;
    private readonly Action<string>? log;

    public int ReplyMs { get; init; } = 1500;
    public int GapMs { get; init; } = 150;
    internal Func<bool>? IsCurrentBag { get; init; }

    public EquipRunner(ITeamLink link, Action<string>? log = null)
    {
        this.link = link;
        this.log = log;
    }

    private string? CheckAccess() => link.InBattle ? TeamCarryRunner.InBattleText :
        !link.CanSend ? "还没进场景，暂时不能操作装备。" :
        IsCurrentBag?.Invoke() == false ? "背包或账号已变化，请重新打开装备管理。" : null;

    public async Task<List<EquipItem>?> ListAsync(CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var reply = link.WaitAsync([EquipWire.CmdList], 4000, ct);
        if (!link.Send(EquipWire.CmdList, Array.Empty<byte>(), TeamWire.SerialMxpb)) return null;
        return EquipWire.ParseList(await reply);
    }

    private async Task SendAndWaitAsync(uint command, byte[] body, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var reply = link.WaitAsync([command], ReplyMs, ct);
        if (!link.Send(command, body, TeamWire.SerialMxpb))
            throw new InvalidOperationException("发送失败（连接不可用）。");
        await reply;
        await Task.Delay(GapMs, ct);
    }

    public async Task<string> TakeOffAllAsync(IReadOnlyCollection<(int Species, uint Catch)> bag, bool fromBag, CancellationToken ct)
    {
        if (CheckAccess() is string blocked) return blocked;
        var items = await ListAsync(ct);
        if (items == null) return NoList;
        var owners = bag.ToHashSet();
        bool Matches(EquipItem item) => item.Worn && owners.Contains((item.WearerSpecies, item.WearerCatch)) == fromBag;
        var selected = items.Where(Matches).ToList();
        string location = fromBag ? "背包" : "仓库";
        if (selected.Count == 0) return $"{location}宠物身上没有装备。";
        foreach (var item in selected)
        {
            if (CheckAccess() is string error) return error;
            await SendAndWaitAsync(EquipWire.CmdTakeOff, EquipWire.TakeOffBody(item), ct);
            log?.Invoke($"equip takeoff {item.Name} sid=0x{item.ServerId:X} uid={item.Uid} from={item.WearerSpecies}");
        }
        int? left = (await ListAsync(ct))?.Count(Matches);
        return left switch
        {
            null => $"{location}卸装执行完毕（{selected.Count} 件，复查列表没回包）",
            0 => $"已为您卸下{location}各宠物的装备（{selected.Count} 件）~",
            _ => $"{location}卸装执行完毕，还有 {left} 件没卸下（可再点一次）"
        };
    }

    private async Task<string?> ReplaceAsync(List<EquipItem> items, EquipItem selected, int bagIndex,
        int species, uint catchTime, CancellationToken ct)
    {
        var previous = items.Where(item => item.Type == selected.Type && item.WornBy(species, catchTime)).ToList();
        if (selected.Worn) previous.Add(selected);
        foreach (var item in previous)
        {
            if (CheckAccess() is string blocked) return blocked;
            await SendAndWaitAsync(EquipWire.CmdTakeOff, EquipWire.TakeOffBody(item), ct);
            if (item != selected) Mark(items, item, 0, 0);
        }
        if (CheckAccess() is string error) return error;
        await SendAndWaitAsync(EquipWire.CmdWear, EquipWire.WearBody(selected, bagIndex, species, catchTime), ct);
        Mark(items, selected, species, catchTime);
        return null;
    }

    private static void Mark(List<EquipItem> items, EquipItem item, int species, uint catchTime)
    {
        int index = items.IndexOf(item);
        if (index < 0) return;
        var updated = item.Clone();
        updated.WearerSpecies = species;
        updated.WearerCatch = catchTime;
        items[index] = updated;
    }

    public async Task<string> WearBestAsync(int bagIndex, int species, uint catchTime, EquipWish wish,
        IReadOnlyList<(int Species, uint Catch)> bag, CancellationToken ct)
    {
        if (CheckAccess() is string blocked) return blocked;
        var items = await ListAsync(ct);
        if (items == null) return NoList;
        var selection = new EquipmentSelection(wish, bag, species, catchTime);
        var slots = new[] { (0, wish.WeaponBase, "武器"), (1, wish.ArmorBase, "防具"), (2, 0, "饰品") };
        var notes = new List<string>();
        int changed = 0;
        foreach (var (type, baseAttr, label) in slots)
        {
            if (CheckAccess() is string error) return error;
            var best = selection.Best(items, type, baseAttr);
            if (best == null)
            {
                notes.Add(label + "：装备不够，可以换个条件或放宽「允许脱卸」");
                continue;
            }
            if (best.WornBy(species, catchTime))
            {
                notes.Add($"{label}：已穿 {best.Name}");
                continue;
            }
            if (await ReplaceAsync(items, best, bagIndex, species, catchTime, ct) is string failure) return failure;
            changed++;
            string basis = $"{EquipText.AttrName(best.BaseAttr)}{best.BaseValue}";
            string special = $"{EquipText.AttrName(best.SpecialAttr)}{best.SpecialValue}";
            log?.Invoke($"equip wear {best.Name} sid=0x{best.ServerId:X} uid={best.Uid} to={species}#{bagIndex + 1} base={basis} sp={special}");
            notes.Add($"{label}：{best.Name}（{basis}{(best.SpecialValue > 0 ? "，" + special : "")}）");
        }
        int? count = (await ListAsync(ct))?.Count(item => item.WornBy(species, catchTime));
        return $"立即穿戴完成（换了 {changed} 件，现在身上 {count?.ToString() ?? "?"} 件）：" + string.Join("；", notes);
    }
}

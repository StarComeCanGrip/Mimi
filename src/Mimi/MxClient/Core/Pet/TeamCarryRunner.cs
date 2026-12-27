using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MxClient.Core.Combat;

namespace MxClient.Core.Pet;

public sealed class TeamCarryRunner
{
    public const string InBattleText = "检测到当前处于对局中，不可操作。";
    private const string SendFailed = "发送失败（连接不可用）。";
    private const int BagCapacity = 6;
    private readonly ITeamLink link;
    private readonly Action<string>? log;

    public int TimeoutMs { get; init; } = 4000;
    public int GapMs { get; init; } = 250;
    public Action<int>? Stored { get; init; }
    public Action<TeamPlanPet>? Carried { get; init; }

    public TeamCarryRunner(ITeamLink link, Action<string>? log = null)
    {
        this.link = link;
        this.log = log;
    }

    private string? CheckBagAccess() => link.InBattle ? InBattleText :
        link.CanSend ? null : "还没进场景，暂时不能操作背包。";

    public async Task<string?> ReorderAsync(IReadOnlyList<TeamPet> displayed, IReadOnlyList<int> order, CancellationToken ct)
    {
        if (CheckBagAccess() is string blocked) return blocked;
        string? error = TeamOrderPlan.Create(displayed, order, out var plan);
        if (plan == null || !plan.HasChanges) return error;

        byte[]? snapshot = await ExchangeAsync(TeamWire.CmdBag, TeamWire.BagBody(), ct);
        if (snapshot == null || !plan.Matches(TeamSnapshotCodec.Parse(snapshot)))
            return CheckBagAccess() ?? "背包状态有变化或未能确认，请刷新后重试。";

        while (plan.TryAdvance(out int from, out int to))
        {
            if (CheckBagAccess() is string reason) return reason;
            byte[] swap = CombatCodec.EncodeSwapSpirits((byte)from, (byte)to);
            snapshot = await ExchangeAsync(720908u, swap, ct);
            if (snapshot == null || !plan.Matches(TeamSnapshotCodec.Parse(snapshot)))
                return CheckBagAccess() ?? "出战顺序未能确认，已停止调整。";
        }
        return null;
    }

    private async Task<byte[]?> ExchangeAsync(uint command, byte[] body, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        using var pending = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var reply = link.WaitAsync([command], TimeoutMs, pending.Token);
        try
        {
            if (CheckBagAccess() != null || !link.Send(command, body, 0)) return null;
            return await reply;
        }
        finally { pending.Cancel(); }
    }

    public async Task<int> BagCountAsync(CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var reply = link.WaitAsync([TeamWire.CmdBag], TimeoutMs, ct);
        if (!link.Send(TeamWire.CmdBag, TeamWire.BagBody(), TeamWire.SerialMxpb)) return -1;
        return TeamWire.BagCount(await reply);
    }

    public async Task<string?> StoreAllAsync(CancellationToken ct)
    {
        if (CheckBagAccess() is string blocked) return blocked;
        int left = await BagCountAsync(ct);
        if (left < 0) return "背包数据没回包，请稍后重试。";
        for (int attempt = 1; attempt <= BagCapacity && left > 0; attempt++)
        {
            ct.ThrowIfCancellationRequested();
            if (CheckBagAccess() is string error) return error;
            var reply = link.WaitAsync([TeamWire.CmdStore], TimeoutMs, ct);
            if (!link.Send(TeamWire.CmdStore, TeamWire.StoreBody(1), TeamWire.SerialMxfz)) return SendFailed;
            int count = TeamWire.BagCount(await reply);
            log?.Invoke($"team store#{attempt} left={count}");
            if (count < 0) return "入库没回包，已停止。";
            if (count >= left) return "仓库可能已满，入库没有生效。";
            for (int removed = count; removed < left; removed++) Stored?.Invoke(count);
            left = count;
            await Task.Delay(GapMs, ct);
        }
        return left == 0 ? null : "背包没有清空。";
    }

    private async Task<(string? Error, int? AckLength, int Count)> TryCarryAsync(int species, uint catchTime, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        if (CheckBagAccess() is string blocked) return (blocked, null, -1);
        var reply = link.WaitAsync([TeamWire.CmdCarryAck, TeamWire.CmdCarry], TimeoutMs, ct);
        if (!link.Send(TeamWire.CmdCarry, TeamWire.CarryBody(species, catchTime), TeamWire.SerialMxpb))
            return (SendFailed, null, -1);
        var ack = await reply;
        if (CheckBagAccess() is string error) return (error, null, -1);
        return (null, ack?.Length, await BagCountAsync(ct));
    }

    public async Task<(int Carried, string? Error)> CarryAsync(IReadOnlyList<TeamPlanPet> plan, CancellationToken ct)
    {
        if (plan == null || plan.Count == 0) return (0, "方案里没有宠物。");
        if (await StoreAllAsync(ct) is string error) return (0, error);
        int carried = 0, expected = 0;
        var missing = new List<int>();
        foreach (var pet in plan.Take(BagCapacity))
        {
            var attempt = await TryCarryAsync(pet.Id, pet.CatchTime, ct);
            if (attempt.Error != null) return (carried, attempt.Error);
            log?.Invoke($"team carry id={pet.Id} ct={pet.CatchTime} ack={attempt.AckLength?.ToString() ?? "none"} bag={attempt.Count}");
            if (attempt.Count <= expected) missing.Add(pet.Id);
            else
            {
                expected = attempt.Count;
                carried++;
                Carried?.Invoke(pet);
            }
            await Task.Delay(GapMs, ct);
        }
        return FinishCarry(carried, missing, "可能已放生/交易，或不在仓库", ct);
    }

    public async Task<(int Carried, string? Error)> CarrySpeciesAsync(IReadOnlyList<int> species, CancellationToken ct)
    {
        if (species == null || species.Count == 0) return (0, "没有要带的宠物。");
        if (await StoreAllAsync(ct) is string error) return (0, error);
        ct.ThrowIfCancellationRequested();
        if (CheckBagAccess() is string blocked) return (0, blocked);
        var reply = link.WaitAsync([TeamWire.CmdWarehouse], TimeoutMs, ct);
        if (!link.Send(TeamWire.CmdWarehouse, new byte[4], 0)) return (0, SendFailed);
        var warehouse = WarehouseList.Parse(await reply);
        if (warehouse == null) return (0, "仓库列表没回包或看不懂，已停止（宠物都在仓库里，可手动带）。");
        log?.Invoke($"team warehouse count={warehouse.Count}");

        int carried = 0, expected = 0;
        var used = new HashSet<(int Species, uint Time)>();
        var missing = new List<int>();
        foreach (int id in species.Take(BagCapacity))
        {
            if (CheckBagAccess() is string reason) return (carried, reason);
            var pet = warehouse.Where(item => item.Species == id && !used.Contains((id, item.Time1)))
                .OrderByDescending(item => item.Level).FirstOrDefault();
            if (pet == null)
            {
                missing.Add(id);
                log?.Invoke($"team carry-species {id}: 仓库里没有");
                continue;
            }
            used.Add((id, pet.Time1));
            uint[] times = pet.Time1 == pet.Time2 ? [pet.Time1] : [pet.Time1, pet.Time2];
            bool confirmed = false;
            foreach (uint time in times)
            {
                var attempt = await TryCarryAsync(id, time, ct);
                if (attempt.Error != null) return (carried, attempt.Error);
                log?.Invoke($"team carry-species id={id} lv={pet.Level} t=0x{time:X8} bag={attempt.Count}");
                if (attempt.Count > expected)
                {
                    expected = attempt.Count;
                    confirmed = true;
                    carried++;
                    Carried?.Invoke(new TeamPlanPet(id, time));
                    break;
                }
                await Task.Delay(GapMs, ct);
            }
            if (!confirmed) missing.Add(id);
            await Task.Delay(GapMs, ct);
        }
        return FinishCarry(carried, missing, "仓库里没有这种宠物，或带出失败", ct);
    }

    private (int Carried, string? Error) FinishCarry(int carried, List<int> missing, string reason, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        if (CheckBagAccess() is string blocked) return (carried, blocked);
        link.Send(TeamWire.CmdCarryDone, Array.Empty<byte>(), TeamWire.SerialMxpb);
        return (carried, missing.Count == 0 ? null : $"有 {missing.Count} 只没带上（{reason}）：" + string.Join(",", missing));
    }

    public static (List<TeamPlanPet> Pets, int MissingCatch) FromBag(IEnumerable<TeamPet> bag)
    {
        var pets = new List<TeamPlanPet>();
        int missing = 0;
        foreach (var pet in bag.OrderBy(item => item.Slot))
        {
            if (pet.CatchTime == 0) missing++;
            else pets.Add(new TeamPlanPet(pet.Species, pet.CatchTime));
        }
        return (pets, missing);
    }
}

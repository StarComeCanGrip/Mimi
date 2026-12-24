using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Pet;

public static class SpiritTrainRunner
{
    public const int DefaultAddType = 41;
    public const int AttrCap = 252;
    public const int IntimacyCap = 100;

    public static async Task<SpiritTrainRunResult> RunAsync(SpiritTrainClient client, int petId,
        IReadOnlyList<SpiritTrainPlanSlot> slots, SpiritTrainOptions options, Action<string>? log = null,
        CancellationToken ct = default, Action<string>? report = null, Action? beforePetMutation = null,
        Func<Task<SpiritTrainClient?>>? renewLogin = null)
    {
        var before = await ReadStateAsync(client, petId, options.ExpectedCatchTime, log, ct).ConfigureAwait(renewLogin != null);
        if (renewLogin != null && LoginExpired(before))
        {
            ct.ThrowIfCancellationRequested();
            var replacement = await renewLogin();
            ct.ThrowIfCancellationRequested();
            if (replacement != null && client.HasSameAccount(replacement))
            {
                client = replacement;
                before = await ReadStateAsync(client, petId, options.ExpectedCatchTime, log, ct).ConfigureAwait(false);
            }
            if (LoginExpired(before))
                return SpiritTrainRunResult.Fail($"培养已停止，查询宠物失败：{before.Message}。请在本窗口刷新重登后再试。", before);
        }

        long catchTime = options.ExpectedCatchTime > 0 ? options.ExpectedCatchTime : before.CatchTime;
        bool repeat = options.AutoForget && options.TargetType > 0;
        int? maxRounds = repeat ? options.MaxRounds : 1;
        var current = before;
        SpiritTrainResult? commit = null;
        int rounds = 0, used = 0, skipped = 0, failed = 0;
        var target = SpiritRelation.NameOf(options.TargetType);
        SpiritTrainRunResult Finish(string summary, bool ok = false, bool matched = false) =>
            new(ok, summary, used, skipped, failed, before, current, commit, rounds, matched, options.TargetType);

        while (true)
        {
            ct.ThrowIfCancellationRequested();
            if (ValidatePet(current, petId, catchTime) is string error)
                return Finish(error);
            if (options.TargetType > 0 && current.Type == options.TargetType)
                return Finish(rounds == 0 ? $"当前已是「{target}」关系。重分加点请先点「遗忘」再培养" : $"已达成「{target}」关系", true, true);
            if (QuotaError(current, maxRounds) is string quota)
                return Finish(quota);
            if (maxRounds.HasValue && rounds >= Math.Max(1, maxRounds.Value))
                return Finish(current.Type == SpiritRelation.Friendly ? "培养失败，当前亲密度为友好" :
                    $"培养未达成「{target}」，当前亲密度为{SpiritRelation.NameOf(current.Type)}");

            if (repeat && current.Type != SpiritRelation.None)
            {
                report?.Invoke($"当前亲密度为{SpiritRelation.NameOf(current.Type)}，正在遗忘并继续培养");
                beforePetMutation?.Invoke();
                var reset = await client.ResetAsync(petId, catchTime, ct).ConfigureAwait(false);
                log?.Invoke($"遗忘：{reset.Message}");
                if (!reset.Ok)
                    return Finish("培养已停止，自动遗忘失败：" + reset.Message);
                var state = await ReadStateAsync(client, petId, catchTime, log, ct).ConfigureAwait(false);
                if (ValidatePet(state, petId, catchTime) is string invalid)
                    return Finish(invalid);
                if (state.Type == current.Type)
                    state = await ReadSettledStateAsync(client, petId, catchTime, SpiritRelation.None, log, ct).ConfigureAwait(false);
                if (ValidatePet(state, petId, catchTime) is string retryError)
                    return Finish(retryError);
                if (state.Type != SpiritRelation.None)
                    return Finish("培养已停止，游戏尚未确认遗忘结果");
                current = state;
                if (QuotaError(current, maxRounds) is string remaining)
                    return Finish(remaining);
            }

            rounds++;
            log?.Invoke($"===== 第 {rounds} 轮 =====");
            report?.Invoke("正在培养，目标为" + target);
            var start = current;
            var round = await RunRoundAsync(client, petId, slots, options, start, log, ct, beforePetMutation).ConfigureAwait(false);
            used += round.Used;
            skipped += round.Skipped;
            failed += round.Failed;
            commit = round.Commit;
            if (round.RelationMatched)
                return new(true, round.Summary, used, skipped, failed, before, round.After, commit, rounds, true, options.TargetType);
            current = round.After ?? current;
            if (!round.Ok || options.TargetType <= 0)
                return Finish(round.Summary, round.Ok);
            if (!repeat && commit == null && current.Intimacy < IntimacyCap)
                return Finish(round.Summary);
            if (repeat && round.Used > 0 && current.Type != options.TargetType && current.Times <= start.Times)
                return Finish("培养已停止，游戏未更新今日培养次数");
            if (repeat && current.Type == SpiritRelation.None && RemainingUses(current) > 0 &&
                current.Intimacy <= start.Intimacy && !current.Attrs.Zip(start.Attrs).Any(pair => pair.First > pair.Second))
                return Finish("培养已停止，游戏未确认培养有进展");
        }
    }

    private static bool LoginExpired(SpiritTrainState state) =>
        !state.Ok && state.Message.Contains("签名校验失败") && state.Message.Contains("时间戳超时");

    private static string? ValidatePet(SpiritTrainState state, int petId, long catchTime)
    {
        if (!state.Ok) return "培养已停止，查询宠物失败：" + state.Message;
        if (catchTime <= 0 || state.PetId != petId || state.CatchTime != catchTime)
            return "培养已停止，无法确认是所选宠物，请重新获取背包";
        return state.Type is < 0 or > 5 ? "培养已停止，游戏返回了未知的亲密关系" : null;
    }

    private static int RemainingUses(SpiritTrainState state) =>
        state.Limit <= 0 ? int.MaxValue : Math.Max(0, state.Limit - state.Times);

    private static string? QuotaError(SpiritTrainState state, int? maxRounds)
    {
        if (!maxRounds.HasValue && state.Limit <= 0) return "培养已停止，游戏未返回今日培养次数上限";
        return RemainingUses(state) == 0 ? "培养已停止，今日培养次数已用完" : null;
    }

    private static async Task<SpiritTrainState> ReadStateAsync(SpiritTrainClient client, int petId, long catchTime,
        Action<string>? log, CancellationToken ct)
    {
        var state = await client.QueryAsync(petId, 0, ct, catchTime).ConfigureAwait(false);
        log?.Invoke("查询宠物：" + state.Describe());
        return state;
    }

    private static async Task<SpiritTrainState> ReadSettledStateAsync(SpiritTrainClient client, int petId,
        long catchTime, int expectedRelation, Action<string>? log, CancellationToken ct)
    {
        long deadline = Environment.TickCount64 + 900;
        await Task.Delay(180, ct).ConfigureAwait(false);
        var state = await ReadStateAsync(client, petId, catchTime, log, ct).ConfigureAwait(false);
        if (state.Ok && (state.Type == expectedRelation || ValidatePet(state, petId, catchTime) != null))
            return state;
        await Task.Delay((int)Math.Clamp(deadline - Environment.TickCount64, 0, 900), ct).ConfigureAwait(false);
        return await ReadStateAsync(client, petId, catchTime, log, ct).ConfigureAwait(false);
    }

    private static async Task<SpiritTrainRunResult> RunRoundAsync(SpiritTrainClient client, int petId,
        IReadOnlyList<SpiritTrainPlanSlot> slots, SpiritTrainOptions options, SpiritTrainState before,
        Action<string>? log, CancellationToken ct, Action? beforePetMutation)
    {
        int usedSlots = 0, skipped = 0, uses = 0;
        int allowance = RemainingUses(before);
        int intimacy = before.Intimacy;
        long catchTime = before.CatchTime;
        SpiritTrainRunResult Fail(string message, SpiritTrainState? after = null, SpiritTrainResult? commit = null) =>
            new(false, message, usedSlots, skipped, 1, before, after, commit);
        Task<SpiritTrainUseResult> Feed(SpiritTrainPlanSlot slot, int count) =>
            client.UseItemExAsync(petId, catchTime, slot.Type, slot.Index, slot.ItemId, count, ct);

        foreach (var slot in slots)
        {
            ct.ThrowIfCancellationRequested();
            if (uses >= allowance || intimacy >= IntimacyCap)
                break;
            bool free = string.IsNullOrEmpty(slot.ItemName);
            if (slot.Count <= 0 || (!free && slot.ItemId <= 0) ||
                (slot.Type >= 0 && slot.Type < before.Attrs.Count && before.Attrs[slot.Type] >= AttrCap))
            {
                skipped++;
                continue;
            }
            bool batch = !free;
            int applied = 0;
            while (applied < slot.Count && uses < allowance)
            {
                ct.ThrowIfCancellationRequested();
                int remaining = Math.Min(slot.Count - applied, allowance - uses);
                int requested = batch ? remaining : 1;
                beforePetMutation?.Invoke();
                var result = await Feed(slot, requested).ConfigureAwait(false);
                if (!result.Ok && !free && result.Message.Trim() == "道具数量不足")
                {
                    if (!options.AutoBuy && requested == 1) { skipped++; break; }
                    int? stock = await client.QueryInventoryCountAsync(slot.ItemId, slot.Type + slot.Index, ct).ConfigureAwait(false);
                    if (!stock.HasValue)
                    {
                        bool? ownsItem = await client.HasItemAsync(slot.ItemId, 0, ct).ConfigureAwait(false);
                        if (ownsItem == null) return Fail("培养已停止，无法确认道具库存");
                        if (ownsItem.Value) { requested = 1; batch = false; }
                        else stock = 0;
                    }
                    if (!options.AutoBuy && stock.HasValue) requested = Math.Min(requested, stock.Value);
                    if (requested == 0) { skipped++; break; }
                    int missing = options.AutoBuy && stock.HasValue ? Math.Max(0, remaining - stock.Value) : 0;
                    if (missing > 0)
                    {
                        ct.ThrowIfCancellationRequested();
                        var purchase = await client.BuyItemsAsync(slot.ItemId, missing, ct).ConfigureAwait(false);
                        if (!purchase.Ok) return Fail("培养已停止，自动购买失败：" + purchase.Message);
                    }
                    ct.ThrowIfCancellationRequested();
                    result = await Feed(slot, requested).ConfigureAwait(false);
                }
                log?.Invoke($"{slot.Slot}：使用 {slot.ItemName} ×{requested}，返回 {result.Message}，数量 {result.Num}，亲密度 {result.Intimacy}");
                if (!result.Ok && result.Message.Trim() == "该属性已达上限") { skipped++; break; }
                if (!result.Ok) return Fail("培养已停止，道具使用失败：" + result.Message);
                if (result.Num > requested || (requested > 1 && result.Num <= 0))
                    return Fail("培养已停止，游戏未确认本次实际培养数量");
                int actual = requested == 1 ? 1 : result.Num;
                if (actual < requested) batch = false;
                if (applied == 0) usedSlots++;
                applied += actual;
                uses += actual;
                if (result.Intimacy >= 0) intimacy = result.Intimacy;
                if (intimacy >= IntimacyCap || (slot.Type is >= 0 and < 3 && slot.Type < result.Attrs.Count &&
                    result.Attrs[slot.Type] >= AttrCap)) break;
            }
        }

        if (usedSlots == 0 && (before.Type != SpiritRelation.None || before.Intimacy < IntimacyCap))
            return Fail("培养已停止，本方案没有可用的培养道具");
        if (intimacy < IntimacyCap)
        {
            var state = await ReadStateAsync(client, petId, catchTime, log, ct).ConfigureAwait(false);
            if (ValidatePet(state, petId, catchTime) is string error) return Fail(error, state);
            if (state.Intimacy < IntimacyCap)
                return new(true, $"当前亲密度 {state.Intimacy}/{IntimacyCap}，尚未达到分配条件", usedSlots, skipped, 0, before, state, null);
        }

        ct.ThrowIfCancellationRequested();
        beforePetMutation?.Invoke();
        var commit = await client.CommitAsync(petId, catchTime, options.AddType, ct).ConfigureAwait(false);
        if (!commit.Ok) return Fail("培养已停止，亲密属性分配失败：" + commit.Message, commit: commit);
        var confirm = await client.ConfirmAsync(petId, catchTime, ct).ConfigureAwait(false);
        if (!confirm.Ok) return Fail("培养已停止，关系确认失败：" + confirm.Message, commit: commit);
        if (options.TargetType > 0 && confirm.RelationType == options.TargetType)
            return new(true, $"已达成「{SpiritRelation.NameOf(options.TargetType)}」关系", usedSlots, skipped, 0, before, null,
                commit, 1, true, options.TargetType);

        var after = await ReadStateAsync(client, petId, catchTime, log, ct).ConfigureAwait(false);
        if (ValidatePet(after, petId, catchTime) is string invalid) return Fail(invalid, after);
        if (confirm.RelationType is int relation && after.Type != relation)
        {
            after = await ReadSettledStateAsync(client, petId, catchTime, relation, log, ct).ConfigureAwait(false);
            if (ValidatePet(after, petId, catchTime) is string retryError) return Fail(retryError, after);
            if (after.Type != relation) return Fail("培养已停止，游戏尚未同步确认的亲密关系", after);
        }
        if (after.Times <= before.Times) log?.Invoke($"复查：今日培养次数未增加（{before.Times}→{after.Times}）");
        string summary = $"{usedSlots}档/{uses}次 跳{skipped} 亲密度{after.Intimacy}/{IntimacyCap} 培养值{string.Join(",", after.Attrs)} type={after.Type}";
        log?.Invoke(summary);
        return new(true, summary, usedSlots, skipped, 0, before, after, commit);
    }
}

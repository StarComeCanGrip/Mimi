using System;

namespace MxClient.Core.Pet;

internal static class SpiritTrainRules
{
    internal static string? ValidatePet(SpiritTrainState state, int petId, long catchTime)
    {
        if (!state.Ok) return "培养已停止，查询宠物失败：" + state.Message;
        if (catchTime <= 0 || state.PetId != petId || state.CatchTime != catchTime)
            return "培养已停止，无法确认是所选宠物，请重新获取背包";
        return state.Type is < 0 or > 5 ? "培养已停止，游戏返回了未知的亲密关系" : null;
    }

    internal static int RemainingUses(SpiritTrainState state) =>
        state.Limit <= 0 ? int.MaxValue : Math.Max(0, state.Limit - state.Times);

    internal static string? QuotaError(SpiritTrainState state, int? maxRounds)
    {
        if (!maxRounds.HasValue && state.Limit <= 0) return "培养已停止，游戏未返回今日培养次数上限";
        return RemainingUses(state) == 0 ? "培养已停止，今日培养次数已用完" : null;
    }

    internal static bool CanUseSlot(SpiritTrainPlanSlot slot, SpiritTrainState state) =>
        slot.Count > 0 && (string.IsNullOrEmpty(slot.ItemName) || slot.ItemId > 0) &&
        (slot.Type < 0 || slot.Type >= state.Attrs.Count || state.Attrs[slot.Type] < SpiritTrainRunner.AttrCap);

    internal static int ConfirmedUses(int requested, int reported)
    {
        if (requested <= 0 || reported > requested) return 0;
        return requested == 1 ? 1 : Math.Max(0, reported);
    }
}

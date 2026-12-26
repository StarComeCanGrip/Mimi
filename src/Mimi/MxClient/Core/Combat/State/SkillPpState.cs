using System;

namespace MxClient.Core.Combat.State;

internal sealed class SkillPpState
{
    private const int SlotCount = 4;
    private const byte AllSlots = (1 << SlotCount) - 1;
    private byte _confirmedSlots;
    private byte?[]? _estimates;
    private int _previewSlot = -1;

    internal byte[] Reported { get; } = new byte[SlotCount];

    internal bool AllConfirmed
    {
        get => _confirmedSlots == AllSlots;
        set
        {
            _confirmedSlots = value ? AllSlots : (byte)0;
            _estimates = null;
            ClearPreview();
        }
    }

    internal byte? Confirmed(int slot) => (uint)slot < SlotCount && (_confirmedSlots & (1 << slot)) != 0
        ? Reported[slot] : null;

    private byte? Balance(int slot) => Confirmed(slot) ?? _estimates?[slot];

    internal byte? Display(int slot)
    {
        if ((uint)slot >= SlotCount) return null;
        byte? balance = Balance(slot);
        return slot == _previewSlot && balance is > 0 ? (byte)(balance.Value - 1) : balance;
    }

    internal void Preview(int slot) => _previewSlot = slot;
    internal void ClearPreview() => _previewSlot = -1;

    internal void Confirm(int slot, byte remaining)
    {
        Reported[slot] = remaining;
        _confirmedSlots |= (byte)(1 << slot);
        if (_estimates != null) _estimates[slot] = null;
        if (_previewSlot == slot) ClearPreview();
    }

    private void Estimate(int slot, byte? remaining, bool consumePreview)
    {
        _confirmedSlots &= (byte)~(1 << slot);
        if (remaining.HasValue) (_estimates ??= new byte?[SlotCount])[slot] = remaining;
        if (consumePreview && _previewSlot == slot) ClearPreview();
    }

    internal void Refund(int slot, int amount, int maximum)
    {
        if (Balance(slot) is not byte balance || balance >= maximum) return;
        Estimate(slot, (byte)Math.Min(maximum, balance + amount), consumePreview: false);
    }

    internal bool Deduct(int slot, int amount)
    {
        if (amount <= 0 || Display(slot) is not byte displayed) return false;
        Estimate(slot, (byte)Math.Max(0, displayed - amount), consumePreview: true);
        return true;
    }

    internal void Retain(int slot, bool includePreview) =>
        Estimate(slot, includePreview ? Display(slot) : Balance(slot), includePreview);

    internal void CopyTo(SkillPpState target)
    {
        Reported.CopyTo(target.Reported, 0);
        target._confirmedSlots = _confirmedSlots;
        target._previewSlot = _previewSlot;
        target._estimates = (byte?[]?)_estimates?.Clone();
    }
}

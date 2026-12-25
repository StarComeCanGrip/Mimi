using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;



namespace MxClient.Core.Pet;

public sealed record SpiritTrainPlanSlot(
    string Slot,
    string? ItemName,
    int Type,
    int Index,
    long ItemId,
    int Count)
{
}


using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Pet;

public sealed record SpiritTrainPlanSlot(
    string Slot,
    string? ItemName,
    int Type,
    int Index,
    long ItemId,
    int Count)
{

	static SpiritTrainPlanSlot()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed record EquipSlotRef(
    int Slot,
    ushort ItemId,
    int Kind = 0)
{

	static EquipSlotRef()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


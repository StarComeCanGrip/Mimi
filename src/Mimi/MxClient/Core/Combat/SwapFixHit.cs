using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;


public readonly record struct SwapFixHit(
    int Type,
    int FlashIdx,
    int RealIdx,
    uint OldValue,
    uint NewValue)
{

	static SwapFixHit()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


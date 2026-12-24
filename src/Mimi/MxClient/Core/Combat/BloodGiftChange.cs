using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;


public readonly record struct BloodGiftChange(
    uint Uin,
    int Slot,
    uint Index)
{

	static BloodGiftChange()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


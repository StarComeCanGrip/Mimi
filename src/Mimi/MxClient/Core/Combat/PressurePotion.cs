using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;


public readonly record struct PressurePotion(
    uint ItemId,
    int Hp,
    string Name,
    bool FullHp = false)
{

	static PressurePotion()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


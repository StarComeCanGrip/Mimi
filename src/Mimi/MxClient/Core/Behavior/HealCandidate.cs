using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;


public readonly record struct HealCandidate(
    int Index,
    int HpPercent,
    int MaxHp,
    bool Alive,
    int Hp = 0)
{

	static HealCandidate()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


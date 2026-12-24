using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed record SnowPressureRoute(
    ushort Skill,
    int InitialBagHp,
    int DrainPerCast,
    int Casts,
    string Name)
{

	static SnowPressureRoute()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


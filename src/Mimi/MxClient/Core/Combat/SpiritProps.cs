using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed record SpiritProps(
    short Pa,
    short Pd,
    short Ma,
    short Md,
    short Ve,
    short Sp,
    short Dp,
    short Crit)
{

	static SpiritProps()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


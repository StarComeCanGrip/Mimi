using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed record SpiritProps8(
    sbyte Pa,
    sbyte Pd,
    sbyte Ma,
    sbyte Md,
    sbyte Ve,
    sbyte Sp,
    sbyte Dp,
    sbyte Crit)
{

	static SpiritProps8()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


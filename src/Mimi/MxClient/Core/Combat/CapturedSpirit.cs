using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed record CapturedSpirit(
    uint Id,
    byte Level,
    byte Disposition,
    ushort[] PropertyList,
    ushort[] FlairList)
{

	static CapturedSpirit()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


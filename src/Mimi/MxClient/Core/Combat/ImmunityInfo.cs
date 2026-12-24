using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record ImmunityInfo(
    byte ImmunityType,
    byte DefiniteId,
    ushort TypeId)
{

	static ImmunityInfo()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


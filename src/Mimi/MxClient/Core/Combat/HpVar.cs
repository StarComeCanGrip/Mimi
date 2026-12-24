using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record HpVar(
    byte HitTimes,
    short HpV,
    ushort HpLeft)
{

	static HpVar()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record HolyLockReadout(
    byte ResetSides,
    byte LockedSides)
{

	static HolyLockReadout()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


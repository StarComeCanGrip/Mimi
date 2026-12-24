using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;


public readonly record struct OpponentRankKey(
    uint Account,
    uint Opponent,
    byte Mode,
    int Generation,
    DateTime StartedAt)
{

	static OpponentRankKey()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record GuardianPetStats(
    ushort Energy,
    ushort Attack,
    ushort Defend,
    ushort MagicAttack,
    ushort MagicDefend)
{

	static GuardianPetStats()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


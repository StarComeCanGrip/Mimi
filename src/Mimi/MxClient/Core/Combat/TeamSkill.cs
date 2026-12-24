using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;


public readonly record struct TeamSkill(
    ushort Id,
    int Pp)
{

	static TeamSkill()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


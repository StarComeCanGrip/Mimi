using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Pet;


public readonly record struct PlanEquip(
    uint ServerId,
    uint Uid)
{

	static PlanEquip()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Pet;

public sealed record SpiritTrainItem(
    string Name,
    long Id,
    int Type,
    int Index)
{

	static SpiritTrainItem()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Pet;

public sealed record WarehousePet(
    int Species,
    uint Time1,
    uint Time2,
    int Level)
{

	static WarehousePet()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


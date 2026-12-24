using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record RoutinePreset(
    string Name,
    string File,
    bool Pp,
    uint Species,
    ushort[] Skills,
    string Note = "")
{

	static RoutinePreset()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


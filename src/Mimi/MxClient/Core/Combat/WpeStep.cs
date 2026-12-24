using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed record WpeStep(
    WpeStepKind Kind,
    uint Cmd = 0u,
    byte[]? Body = null,
    int IntervalMs = 0,
    int Count = 0,
    ushort Scene = 0,
    byte[]? Raw = null)
{

	static WpeStep()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


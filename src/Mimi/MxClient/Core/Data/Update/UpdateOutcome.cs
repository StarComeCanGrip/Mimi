using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Data.Update;

public sealed record UpdateOutcome(
    UpdatePhase Phase,
    string Text)
{

	static UpdateOutcome()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


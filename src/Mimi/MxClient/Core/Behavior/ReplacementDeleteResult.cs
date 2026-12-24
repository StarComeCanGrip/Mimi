using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior;


public readonly record struct ReplacementDeleteResult(
    ReplacementDeleteState State,
    string Error = "")
{

	static ReplacementDeleteResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


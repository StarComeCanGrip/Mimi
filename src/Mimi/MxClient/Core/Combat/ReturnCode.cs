using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record ReturnCode(
    int Code,
    string Message)
{

	static ReturnCode()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


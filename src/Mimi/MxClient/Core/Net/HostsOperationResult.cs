using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net;


public readonly record struct HostsOperationResult(
    bool Success,
    string Message)
{

	static HostsOperationResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


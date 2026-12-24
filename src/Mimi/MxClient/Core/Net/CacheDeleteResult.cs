using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net;


public readonly record struct CacheDeleteResult(
    bool Success,
    bool Removed,
    string Error)
{

	static CacheDeleteResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


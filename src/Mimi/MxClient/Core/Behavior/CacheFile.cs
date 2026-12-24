using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior;


public readonly record struct CacheFile(
    string Path,
    long Bytes)
{

	static CacheFile()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


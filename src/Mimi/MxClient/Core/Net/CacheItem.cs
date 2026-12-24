using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net;


public readonly record struct CacheItem(
    string Url,
    long Size,
    string LocalFile,
    long ExpireFileTime,
    long LastAccessFileTime)
{

	static CacheItem()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Data.Update;

public sealed record RemoteValidators(
    string? ETag,
    string? LastModified,
    long? ContentLength)
{

	static RemoteValidators()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


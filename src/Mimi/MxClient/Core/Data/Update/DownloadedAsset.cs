using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Data.Update;

public sealed record DownloadedAsset(
    byte[] Bytes,
    string? ETag,
    string? LastModified,
    long? DeclaredLength)
{

	static DownloadedAsset()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


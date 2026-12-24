using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Net;


public readonly record struct RelaySessionInfo(
    long Id,
    RelayStreamKind Kind,
    IPEndPoint Target,
    long UpFrames,
    long DownFrames,
    long UpBytes,
    long DownBytes,
    string? Error)
{

	static RelaySessionInfo()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


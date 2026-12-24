using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net;


public readonly record struct AdfRelayStats(
    long Accepted,
    long Active,
    long Completed,
    long Failed,
    long AdfSessions,
    long TlsSessions,
    long RawSessions,
    long UpFrames,
    long DownFrames,
    long UpDropped,
    long DownDropped,
    long Emitted,
    long RuleErrors,
    long Desyncs,
    long UpBytes,
    long DownBytes,
    long Prefaces)
{

	static AdfRelayStats()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


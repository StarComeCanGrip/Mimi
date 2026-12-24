using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior;


public readonly record struct CleanReport(
    int Scanned,
    int Deleted,
    long Bytes,
    int Failed,
    int Protected,
    long ProtectedBytes)
{

	static CleanReport()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


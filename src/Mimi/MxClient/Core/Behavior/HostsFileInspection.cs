using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public sealed record HostsFileInspection(
    int OwnedLineCount,
    string[] OtherMappings)
{

	static HostsFileInspection()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


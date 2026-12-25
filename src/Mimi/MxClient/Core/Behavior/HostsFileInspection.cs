using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MxClient.Core.Behavior;

public sealed record HostsFileInspection(
    int OwnedLineCount,
    string[] OtherMappings)
{
}


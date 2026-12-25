using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


namespace MxClient.Core.Behavior;


public readonly record struct CleanReport(
    int Scanned,
    int Deleted,
    long Bytes,
    int Failed,
    int Protected,
    long ProtectedBytes)
{
}


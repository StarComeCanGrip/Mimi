using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


namespace MxClient.Core.Behavior;


public readonly record struct MemoryPlan(
    bool Trim,
    long WorkingSet,
    long Target,
    long Threshold,
    long IdleMs,
    string Reason)
{
}


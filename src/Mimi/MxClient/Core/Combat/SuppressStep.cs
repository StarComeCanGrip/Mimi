using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MxClient.Core.Combat;

public readonly record struct SuppressStep(
    string Name,
    uint Cmd,
    bool Sent,
    bool ExpectAck,
    long AckDelta,
    int Code,
    bool Accepted)
{

	public string Text => Name + (Accepted ? "=ok" : (Sent ? "=noack" : "=sendfail"));
}


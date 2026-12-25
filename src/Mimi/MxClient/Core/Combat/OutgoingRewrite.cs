using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MxClient.Core.Combat;


public readonly record struct OutgoingRewrite(
    bool Changed,
    byte[] Bytes,
    int Replaced,
    int FollowUps,
    string? Notice)
{
}


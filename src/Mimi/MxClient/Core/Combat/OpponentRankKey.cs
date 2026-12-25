using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


namespace MxClient.Core.Combat;


public readonly record struct OpponentRankKey(
    uint Account,
    uint Opponent,
    byte Mode,
    int Generation,
    DateTime StartedAt)
{
}


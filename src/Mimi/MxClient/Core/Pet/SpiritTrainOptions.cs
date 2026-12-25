using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;



namespace MxClient.Core.Pet;

public sealed record SpiritTrainOptions(
    bool AutoBuy = true,
    bool AutoForget = false,
    int AddType = 41,
    int TargetType = 0,
    int? MaxRounds = 1,
    long ExpectedCatchTime = 0L)
{
}


using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MxClient.Core.Combat;

public sealed record SpiritProps(
    short Pa,
    short Pd,
    short Ma,
    short Md,
    short Ve,
    short Sp,
    short Dp,
    short Crit)
{
}


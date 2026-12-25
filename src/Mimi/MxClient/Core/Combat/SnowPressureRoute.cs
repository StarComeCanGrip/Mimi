using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MxClient.Core.Combat;

public sealed record SnowPressureRoute(
    ushort Skill,
    int InitialBagHp,
    int DrainPerCast,
    int Casts,
    string Name)
{
}


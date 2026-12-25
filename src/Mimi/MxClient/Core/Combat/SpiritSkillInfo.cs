using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MxClient.Core.Combat;

public sealed record SpiritSkillInfo(
    ushort Id,
    byte PpLeft,
    byte IsHeredity)
{
}


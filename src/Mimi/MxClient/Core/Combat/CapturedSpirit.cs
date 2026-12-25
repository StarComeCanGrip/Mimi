using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MxClient.Core.Combat;

public sealed record CapturedSpirit(
    uint Id,
    byte Level,
    byte Disposition,
    ushort[] PropertyList,
    ushort[] FlairList)
{
}


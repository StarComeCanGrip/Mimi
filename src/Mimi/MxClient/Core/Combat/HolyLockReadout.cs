using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;



namespace MxClient.Core.Combat;

public sealed record HolyLockReadout(
    byte ResetSides,
    byte LockedSides)
{
}


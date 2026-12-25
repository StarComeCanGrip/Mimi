using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MxClient.Core.Combat;


public readonly record struct BloodGiftChange(
    uint Uin,
    int Slot,
    uint Index)
{
}


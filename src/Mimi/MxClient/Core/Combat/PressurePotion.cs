using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


namespace MxClient.Core.Combat;


public readonly record struct PressurePotion(
    uint ItemId,
    int Hp,
    string Name,
    bool FullHp = false)
{
}


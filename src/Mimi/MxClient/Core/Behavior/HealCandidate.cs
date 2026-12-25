using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MxClient.Core.Behavior;


public readonly record struct HealCandidate(
    int Index,
    int HpPercent,
    int MaxHp,
    bool Alive,
    int Hp = 0)
{
}


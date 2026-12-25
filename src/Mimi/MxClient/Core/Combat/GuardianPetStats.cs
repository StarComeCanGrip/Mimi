using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;



namespace MxClient.Core.Combat;

public sealed record GuardianPetStats(
    ushort Energy,
    ushort Attack,
    ushort Defend,
    ushort MagicAttack,
    ushort MagicDefend)
{
}


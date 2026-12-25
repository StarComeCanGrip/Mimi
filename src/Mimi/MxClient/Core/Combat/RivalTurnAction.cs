using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


namespace MxClient.Core.Combat;


public readonly record struct RivalTurnAction(
    uint Round,
    RivalActionKind Kind,
    uint SkillId = 0u,
    int SpiritIndex = 0,
    bool PrimarySeen = false)
{
}


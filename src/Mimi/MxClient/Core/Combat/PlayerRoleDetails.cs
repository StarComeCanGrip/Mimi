using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;



namespace MxClient.Core.Combat;

public sealed record PlayerRoleDetails(
    uint BirthTime,
    uint Stamina,
    uint Wisdom,
    uint Charm,
    byte TitleId,
    byte TitleLevel)
{
}


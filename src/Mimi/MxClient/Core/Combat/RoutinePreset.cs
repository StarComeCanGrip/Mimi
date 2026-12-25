using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;



namespace MxClient.Core.Combat;

public sealed record RoutinePreset(
    string Name,
    string File,
    bool Pp,
    uint Species,
    ushort[] Skills,
    string Note = "")
{
}


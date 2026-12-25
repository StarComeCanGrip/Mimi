using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;



namespace MxClient.Core.Pet;

public sealed record SpiritTrainItem(
    string Name,
    long Id,
    int Type,
    int Index)
{
}


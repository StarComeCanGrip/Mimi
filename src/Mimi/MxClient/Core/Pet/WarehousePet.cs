using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;



namespace MxClient.Core.Pet;

public sealed record WarehousePet(
    int Species,
    uint Time1,
    uint Time2,
    int Level)
{
}


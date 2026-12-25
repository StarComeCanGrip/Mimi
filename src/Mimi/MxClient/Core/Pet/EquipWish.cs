using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MxClient.Core.Pet;

public sealed record EquipWish(
    int WeaponBase,
    int ArmorBase,
    int SpecialAttr,
    bool FromStorage,
    bool FromBagBack,
    bool FromAll)
{
}


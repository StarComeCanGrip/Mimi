using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Pet;

public sealed record EquipWish(
    int WeaponBase,
    int ArmorBase,
    int SpecialAttr,
    bool FromStorage,
    bool FromBagBack,
    bool FromAll)
{

	static EquipWish()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed record EquipInfo(
    uint ServerId,
    byte BaseAttr,
    byte BaseValue,
    byte SpecialAttr,
    byte SpecialValue)
{

	static EquipInfo()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


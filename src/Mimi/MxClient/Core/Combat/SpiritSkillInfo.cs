using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed record SpiritSkillInfo(
    ushort Id,
    byte PpLeft,
    byte IsHeredity)
{

	static SpiritSkillInfo()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


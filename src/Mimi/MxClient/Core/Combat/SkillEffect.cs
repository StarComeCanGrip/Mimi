using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed record SkillEffect(
    SkillEffectKind Kind,
    int Turns = 0,
    int Value = 0,
    EffectTarget Target = EffectTarget.Self)
{

	static SkillEffect()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


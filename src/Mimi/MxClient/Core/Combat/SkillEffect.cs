using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MxClient.Core.Combat;

public sealed record SkillEffect(
    SkillEffectKind Kind,
    int Turns = 0,
    int Value = 0,
    EffectTarget Target = EffectTarget.Self)
{
}


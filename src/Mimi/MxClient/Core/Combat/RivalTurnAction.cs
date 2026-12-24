using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;


public readonly record struct RivalTurnAction(
    uint Round,
    RivalActionKind Kind,
    uint SkillId = 0u,
    int SpiritIndex = 0,
    bool PrimarySeen = false)
{

	static RivalTurnAction()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


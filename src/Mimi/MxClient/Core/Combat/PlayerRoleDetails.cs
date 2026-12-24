using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record PlayerRoleDetails(
    uint BirthTime,
    uint Stamina,
    uint Wisdom,
    uint Charm,
    byte TitleId,
    byte TitleLevel)
{

	static PlayerRoleDetails()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


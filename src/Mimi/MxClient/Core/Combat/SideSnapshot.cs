using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;


public readonly record struct SideSnapshot(
    int Total,
    int Alive,
    int Hp,
    int MaxHp,
    int PpLeft,
    int PpEmpty,
    int Buffs,
    int Up,
    int Down)
{

	public int HpPercent
	{
		get
		{
			if (MaxHp > 0)
			{
				return (int)Math.Round((double)Hp * 100.0 / (double)MaxHp, MidpointRounding.AwayFromZero);
			}
			return 0;
		}
	}

	public string AliveText => Alive + "/" + Total;

	static SideSnapshot()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


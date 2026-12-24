using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Data;


public readonly record struct CombatStats(
    double Hp,
    double Atk,
    double Def,
    double Ma,
    double Md,
    double Spd)
{

	public static readonly CombatStats Zero;

	static CombatStats()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Zero = new CombatStats(0.0, 0.0, 0.0, 0.0, 0.0, 0.0);
	}
}


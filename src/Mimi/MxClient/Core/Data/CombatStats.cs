using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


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
		Zero = new CombatStats(0.0, 0.0, 0.0, 0.0, 0.0, 0.0);
	}
}


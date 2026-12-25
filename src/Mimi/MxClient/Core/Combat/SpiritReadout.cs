using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


namespace MxClient.Core.Combat;


public readonly record struct SpiritReadout(
    BudState Bud,
    int Layer,
    string GangQi)
{

	public static readonly SpiritReadout Empty;

	static SpiritReadout()
	{
		Empty = new SpiritReadout(default(BudState), 0, "");
	}
}


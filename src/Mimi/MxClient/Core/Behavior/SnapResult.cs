using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior;


public readonly record struct SnapResult(
    Point Location,
    SnapEdges Edges)
{

	public bool Snapped => Edges != SnapEdges.None;

	static SnapResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


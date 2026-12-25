using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;


namespace MxClient.Core.Behavior;


public readonly record struct SnapResult(
    Point Location,
    SnapEdges Edges)
{

	public bool Snapped => Edges != SnapEdges.None;
}


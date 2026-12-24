using System;

namespace MxClient.Core.Behavior;

[Flags]
public enum SnapEdges
{
	None = 0,
	Left = 1,
	Right = 2,
	Top = 4,
	Bottom = 8
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record ObtainItem(
    uint Id,
    ushort Count)
{

	static ObtainItem()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


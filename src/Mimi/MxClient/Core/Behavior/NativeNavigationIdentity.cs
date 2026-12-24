using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior;


public readonly record struct NativeNavigationIdentity(
    int LoadRequest,
    uint Account,
    long SceneRevision,
    long BattleStartedAt)
{

	static NativeNavigationIdentity()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


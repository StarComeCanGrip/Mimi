using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;


public readonly record struct OutgoingRewrite(
    bool Changed,
    byte[] Bytes,
    int Replaced,
    int FollowUps,
    string? Notice)
{

	static OutgoingRewrite()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


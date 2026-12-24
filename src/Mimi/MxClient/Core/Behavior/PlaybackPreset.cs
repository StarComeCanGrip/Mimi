using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior;


public readonly record struct PlaybackPreset(
    string Name,
    int Quality,
    int TimerMs,
    int RepaintMs,
    bool BoostPriority)
{

	static PlaybackPreset()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}


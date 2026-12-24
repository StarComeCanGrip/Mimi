using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior;

public sealed class ErrorDigest
{
	private readonly Queue<(string, long)> oORHWS5jtvl;

	private readonly Dictionary<string, int> G4MHWxMOw5K;

	public int WindowMs { get; init; }

	public int RepeatEvery { get; init; }

	public int Total { get; private set; }

	public int Record(string tag, long nowMs)
	{
		Total++;
		G4MHWxMOw5K[tag] = ((!G4MHWxMOw5K.TryGetValue(tag, out var value)) ? 1 : (value + 1));
		oORHWS5jtvl.Enqueue((tag, nowMs));
		while (oORHWS5jtvl.Count > 0 && nowMs - oORHWS5jtvl.Peek().Item2 > WindowMs)
		{
			oORHWS5jtvl.Dequeue();
		}
		int num2 = 0;
		foreach (var item in oORHWS5jtvl)
		{
			if (item.Item1 == tag)
			{
				num2++;
			}
		}
		if (num2 != 0)
		{
			return num2;
		}
		return 1;
	}

	public int CountOf(string tag)
	{
		if (!G4MHWxMOw5K.TryGetValue(tag, out var value))
		{
			return 0;
		}
		return value;
	}

	public bool ShouldSurface(int inWindow)
	{
		if (inWindow <= 1)
		{
			return true;
		}
		if (RepeatEvery > 0)
		{
			return inWindow % RepeatEvery == 0;
		}
		return false;
	}

	public ErrorDigest()
	{
		oORHWS5jtvl = new Queue<(string, long)>();
		G4MHWxMOw5K = new Dictionary<string, int>(StringComparer.Ordinal);
		this.WindowMs = 60000;
		this.RepeatEvery = 10;
	}

	static ErrorDigest()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

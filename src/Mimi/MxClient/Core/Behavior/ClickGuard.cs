using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior;

public sealed class ClickGuard
{
	private readonly Dictionary<string, long> Tr7HIZJSqiS;

	private string DGdHIUuIPk6;

	private long pGdHImo6uUa;

	public int WindowMs { get; set; }

	public string LastKey => DGdHIUuIPk6;

	public long LastMs => pGdHImo6uUa;

	public bool Block(string key, long nowMs)
	{
		if (Tr7HIZJSqiS.TryGetValue(key, out var value) && nowMs - value < WindowMs)
		{
			if (nowMs >= value)
			{
				return true;
			}
		}
		Tr7HIZJSqiS[key] = nowMs;
		DGdHIUuIPk6 = key;
		pGdHImo6uUa = nowMs;
		return false;
	}

	public void Reset()
	{
		Tr7HIZJSqiS.Clear();
		DGdHIUuIPk6 = "";
		pGdHImo6uUa = long.MinValue;
	}

	public ClickGuard()
	{
		Tr7HIZJSqiS = new Dictionary<string, long>(StringComparer.Ordinal);
		DGdHIUuIPk6 = "";
		pGdHImo6uUa = long.MinValue;
		this.WindowMs = 250;
	}

	static ClickGuard()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

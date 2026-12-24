using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public readonly record struct RoutineGate(
    bool Ok,
    string Reason)
{

	public static readonly RoutineGate Pass;

	public bool Blocked => !Ok;

	public static RoutineGate Block(string reason)
	{
		return new RoutineGate(Ok: false, reason);
	}

	public override string ToString()
	{
		if (!Ok)
		{
			return "block:" + Reason;
		}
		return "pass";
	}

	static RoutineGate()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Pass = new RoutineGate(Ok: true, "");
	}
}


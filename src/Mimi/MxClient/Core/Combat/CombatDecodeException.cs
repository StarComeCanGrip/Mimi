using System;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class CombatDecodeException : Exception
{

	public CombatDecodeException(string message) : base(message)
	{
		
	}

	static CombatDecodeException()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

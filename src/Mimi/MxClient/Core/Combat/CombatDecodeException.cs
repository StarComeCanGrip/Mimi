using System;


namespace MxClient.Core.Combat;

public sealed class CombatDecodeException : Exception
{

	public CombatDecodeException(string message) : base(message)
	{
		
	}
}

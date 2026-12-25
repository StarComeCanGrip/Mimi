using System;
using System.Runtime.CompilerServices;


namespace MxClient.Core.Server;

public sealed class MimiUpdateException : Exception
{

	public string Reason { get; }

	public MimiUpdateException(string reason, string message) : base(message)
	{
		
		this.Reason = reason;
	}
}

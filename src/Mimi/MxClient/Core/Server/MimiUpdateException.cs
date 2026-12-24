using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Server;

public sealed class MimiUpdateException : Exception
{

	public string Reason { get; }

	public MimiUpdateException(string reason, string message) : base(message)
	{
		
		this.Reason = reason;
	}

	static MimiUpdateException()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Update;

public sealed class AutoUpdateException : Exception
{

	public string Reason { get; }

	public string? DownloadUrl { get; }

	public AutoUpdateException(string reason, string message, string? downloadUrl = null) : base(message)
	{
		
		this.Reason = reason;
		this.DownloadUrl = downloadUrl;
	}

	static AutoUpdateException()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

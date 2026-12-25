using System;
using System.Runtime.CompilerServices;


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
}

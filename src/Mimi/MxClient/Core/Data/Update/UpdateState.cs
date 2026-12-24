using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Mimi.Deobfuscation;


namespace MxClient.Core.Data.Update;

public sealed class UpdateState
{

	public DateTimeOffset? LastCheckUtc { get; set; }

	public DateTimeOffset? LastSuccessUtc { get; set; }

	public string? LastResult { get; set; }

	public string? LastError { get; set; }

	public string? ETag { get; set; }

	public string? LastModified { get; set; }

	public long? ContentLength { get; set; }

	public string? SourceVersion { get; set; }

	public string? SourceSha256 { get; set; }

	public int Failures { get; set; }

	public DateTimeOffset? NextAttemptUtc { get; set; }

	[JsonIgnore]
	public RemoteValidators Validators => new RemoteValidators(ETag, LastModified, ContentLength);

	public UpdateState()
	{
	}

	static UpdateState()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

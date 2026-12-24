using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveUploadReceipt
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveUploadReceipt).TypeHandle);
		}
	}

	public bool Ok { get; init; }

	public string? Id { get; init; }

	public bool? Stored { get; init; }

	public string? Reason { get; init; }

	public DateTimeOffset? CloudExpiresAt { get; init; }

	public ArchiveUploadReceipt(bool Ok = true, string? Id = null, bool? Stored = null, string? Reason = null, DateTimeOffset? CloudExpiresAt = null)
	{
		this.Ok = Ok;
		this.Id = Id;
		this.Stored = Stored;
		this.Reason = Reason;
		this.CloudExpiresAt = CloudExpiresAt;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchiveUploadReceipt");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Ok = ");
		builder.Append(Ok.ToString());
		builder.Append(", Id = ");
		builder.Append((object?)Id);
		builder.Append(", Stored = ");
		builder.Append(Stored.ToString());
		builder.Append(", Reason = ");
		builder.Append((object?)Reason);
		builder.Append(", CloudExpiresAt = ");
		builder.Append(CloudExpiresAt.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveUploadReceipt(ArchiveUploadReceipt original)
	{
		Ok = original.Ok;
		Id = original.Id;
		Stored = original.Stored;
		Reason = original.Reason;
		CloudExpiresAt = original.CloudExpiresAt;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Ok, out string? Id, out bool? Stored, out string? Reason, out DateTimeOffset? CloudExpiresAt)
	{
		Ok = this.Ok;
		Id = this.Id;
		Stored = this.Stored;
		Reason = this.Reason;
		CloudExpiresAt = this.CloudExpiresAt;
	}

	static ArchiveUploadReceipt()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

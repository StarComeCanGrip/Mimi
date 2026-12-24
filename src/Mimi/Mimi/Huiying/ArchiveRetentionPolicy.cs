using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveRetentionPolicy
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveRetentionPolicy).TypeHandle);
		}
	}

	public int RetentionDays { get; init; }

	public DateTimeOffset ServerTime { get; init; }

	public bool SupportsRestore { get; init; }

	public ArchiveRetentionPolicy(int RetentionDays, DateTimeOffset ServerTime, bool SupportsRestore = true)
	{
		this.RetentionDays = RetentionDays;
		this.ServerTime = ServerTime;
		this.SupportsRestore = SupportsRestore;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchiveRetentionPolicy");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		else
		{
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("RetentionDays = ");
		builder.Append(RetentionDays.ToString());
		builder.Append(", ServerTime = ");
		builder.Append(ServerTime.ToString());
		builder.Append(", SupportsRestore = ");
		builder.Append(SupportsRestore.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveRetentionPolicy(ArchiveRetentionPolicy original)
	{
		RetentionDays = original.RetentionDays;
		ServerTime = original.ServerTime;
		SupportsRestore = original.SupportsRestore;
	}

	[CompilerGenerated]
	public void Deconstruct(out int RetentionDays, out DateTimeOffset ServerTime, out bool SupportsRestore)
	{
		RetentionDays = this.RetentionDays;
		ServerTime = this.ServerTime;
		SupportsRestore = this.SupportsRestore;
	}

	static ArchiveRetentionPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

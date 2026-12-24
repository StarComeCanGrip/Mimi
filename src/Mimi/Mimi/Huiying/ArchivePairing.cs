using System;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchivePairing
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchivePairing).TypeHandle);
		}
	}

	public string Code { get; init; }

	public DateTimeOffset ExpiresAt { get; init; }

	public ArchivePairing(string Code, DateTimeOffset ExpiresAt)
	{
		this.Code = Code;
		this.ExpiresAt = ExpiresAt;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchivePairing");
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
		builder.Append("Code = ");
		builder.Append((object?)Code);
		builder.Append(", ExpiresAt = ");
		builder.Append(ExpiresAt.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchivePairing(ArchivePairing original)
	{
		Code = original.Code;
		ExpiresAt = original.ExpiresAt;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Code, out DateTimeOffset ExpiresAt)
	{
		Code = this.Code;
		ExpiresAt = this.ExpiresAt;
	}

	static ArchivePairing()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

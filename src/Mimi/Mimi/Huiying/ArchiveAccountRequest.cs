using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveAccountRequest
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveAccountRequest).TypeHandle);
		}
	}

	public uint Account { get; init; }

	public ArchiveAccountRequest(uint Account)
	{
		this.Account = Account;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchiveAccountRequest");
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
		builder.Append("Account = ");
		builder.Append(Account.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveAccountRequest(ArchiveAccountRequest original)
	{
		Account = original.Account;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Account)
	{
		Account = this.Account;
	}

	static ArchiveAccountRequest()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

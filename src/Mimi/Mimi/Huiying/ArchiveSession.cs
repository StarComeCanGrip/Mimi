using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveSession
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveSession).TypeHandle);
		}
	}

	public string Token { get; init; }

	public uint Account { get; init; }

	public DateTimeOffset ExpiresAt { get; init; }

	public ArchiveSession(string Token, uint Account, DateTimeOffset ExpiresAt)
	{
		this.Token = Token;
		this.Account = Account;
		this.ExpiresAt = ExpiresAt;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Token = ");
		builder.Append((object?)Token);
		builder.Append(", Account = ");
		builder.Append(Account.ToString());
		builder.Append(", ExpiresAt = ");
		builder.Append(ExpiresAt.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveSession(ArchiveSession original)
	{
		Token = original.Token;
		Account = original.Account;
		ExpiresAt = original.ExpiresAt;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Token, out uint Account, out DateTimeOffset ExpiresAt)
	{
		Token = this.Token;
		Account = this.Account;
		ExpiresAt = this.ExpiresAt;
	}

	static ArchiveSession()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

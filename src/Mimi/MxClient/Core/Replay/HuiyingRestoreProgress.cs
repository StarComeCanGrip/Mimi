using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Replay;

internal sealed record HuiyingRestoreProgress
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(HuiyingRestoreProgress);
		}
	}

	public uint Account { get; init; }

	public bool Active { get; init; }

	public DateTimeOffset StartedAt { get; init; }

	public HashSet<string> Completed { get; init; }

	public HuiyingRestoreProgress(uint Account, bool Active, DateTimeOffset StartedAt, HashSet<string> Completed)
	{
		this.Account = Account;
		this.Active = Active;
		this.StartedAt = StartedAt;
		this.Completed = Completed;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HuiyingRestoreProgress");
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
		builder.Append(", Active = ");
		builder.Append(Active.ToString());
		builder.Append(", StartedAt = ");
		builder.Append(StartedAt.ToString());
		builder.Append(", Completed = ");
		builder.Append(Completed);
		return true;
	}

	[CompilerGenerated]
	private HuiyingRestoreProgress(HuiyingRestoreProgress original)
	{
		Account = original.Account;
		Active = original.Active;
		StartedAt = original.StartedAt;
		Completed = original.Completed;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Account, out bool Active, out DateTimeOffset StartedAt, out HashSet<string> Completed)
	{
		Account = this.Account;
		Active = this.Active;
		StartedAt = this.StartedAt;
		Completed = this.Completed;
	}

	static HuiyingRestoreProgress()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

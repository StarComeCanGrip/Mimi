using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace Mimi.Huiying;

public sealed record ArchiveBattleTotals
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ArchiveBattleTotals);
		}
	}

	public int Count { get; init; }

	public int Wins { get; init; }

	public int Losses { get; init; }

	public int Escapes { get; init; }

	public ArchiveBattleTotals(int Count, int Wins, int Losses, int Escapes)
	{
		this.Count = Count;
		this.Wins = Wins;
		this.Losses = Losses;
		this.Escapes = Escapes;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchiveBattleTotals");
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
		builder.Append("Count = ");
		builder.Append(Count.ToString());
		builder.Append(", Wins = ");
		builder.Append(Wins.ToString());
		builder.Append(", Losses = ");
		builder.Append(Losses.ToString());
		builder.Append(", Escapes = ");
		builder.Append(Escapes.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveBattleTotals(ArchiveBattleTotals original)
	{
		Count = original.Count;
		Wins = original.Wins;
		Losses = original.Losses;
		Escapes = original.Escapes;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Count, out int Wins, out int Losses, out int Escapes)
	{
		Count = this.Count;
		Wins = this.Wins;
		Losses = this.Losses;
		Escapes = this.Escapes;
	}

	static ArchiveBattleTotals()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

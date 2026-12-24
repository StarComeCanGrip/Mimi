using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace Mimi.Huiying;

public sealed record ArchiveMove
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ArchiveMove);
		}
	}

	public uint Round { get; init; }

	public string Side { get; init; }

	public int Slot { get; init; }

	public string Action { get; init; }

	public int? StateSequence { get; init; }

	public ArchiveMove(uint Round, string Side, int Slot, string Action, int? StateSequence = null)
	{
		this.Round = Round;
		this.Side = Side;
		this.Slot = Slot;
		this.Action = Action;
		this.StateSequence = StateSequence;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchiveMove");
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
		builder.Append("Round = ");
		builder.Append(Round.ToString());
		builder.Append(", Side = ");
		builder.Append((object?)Side);
		builder.Append(", Slot = ");
		builder.Append(Slot.ToString());
		builder.Append(", Action = ");
		builder.Append((object?)Action);
		builder.Append(", StateSequence = ");
		builder.Append(StateSequence.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveMove(ArchiveMove original)
	{
		Round = original.Round;
		Side = original.Side;
		Slot = original.Slot;
		Action = original.Action;
		StateSequence = original.StateSequence;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Round, out string Side, out int Slot, out string Action, out int? StateSequence)
	{
		Round = this.Round;
		Side = this.Side;
		Slot = this.Slot;
		Action = this.Action;
		StateSequence = this.StateSequence;
	}

	static ArchiveMove()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

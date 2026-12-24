using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed record SpiritSwitchedEvent : BattleEvent
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(SpiritSwitchedEvent);
		}
	}

	public uint Round { get; init; }

	public ReplaceSpirit Spirit { get; init; }

	public SpiritSwitchedEvent(uint Round, ReplaceSpirit Spirit)
	{
		this.Round = Round;
		this.Spirit = Spirit;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SpiritSwitchedEvent");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder)
	{
		if (base.PrintMembers(builder))
		{
			builder.Append(", ");
		}
		builder.Append("Round = ");
		builder.Append(Round.ToString());
		builder.Append(", Spirit = ");
		builder.Append(Spirit);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Round, out ReplaceSpirit Spirit)
	{
		Round = this.Round;
		Spirit = this.Spirit;
	}

	static SpiritSwitchedEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

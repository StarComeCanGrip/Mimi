using System;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record RoundStartedEvent : BattleEvent
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.RoundStartedEvent).TypeHandle);
		}
	}

	public uint Round { get; init; }

	public RoundStartedEvent(uint Round)
	{
		this.Round = Round;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RoundStartedEvent");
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
		return true;
	}

	[CompilerGenerated]
	private RoundStartedEvent(RoundStartedEvent original) : base(original)
	{
		
		this.Round = original.Round;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Round)
	{
		Round = this.Round;
	}

	static RoundStartedEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

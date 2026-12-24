using System;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record RoundEndedEvent : BattleEvent
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.RoundEndedEvent).TypeHandle);
		}
	}

	public uint Round { get; init; }

	public CombatResultInfo? Result { get; init; }

	public RoundEndedEvent(uint Round, CombatResultInfo? Result)
	{
		this.Round = Round;
		this.Result = Result;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RoundEndedEvent");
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
		builder.Append(", Result = ");
		builder.Append(Result);
		return true;
	}

	[CompilerGenerated]
	private RoundEndedEvent(RoundEndedEvent original) : base(original)
	{
		
		this.Round = original.Round;
		this.Result = original.Result;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Round, out CombatResultInfo? Result)
	{
		Round = this.Round;
		Result = this.Result;
	}

	static RoundEndedEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

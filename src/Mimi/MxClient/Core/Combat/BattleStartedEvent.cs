using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record BattleStartedEvent : BattleEvent
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.BattleStartedEvent).TypeHandle);
		}
	}

	public StartResponse Start { get; init; }

	public BattleStartedEvent(StartResponse Start)
	{
		this.Start = Start;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleStartedEvent");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private BattleStartedEvent(BattleStartedEvent original) : base(original)
	{
		
		this.Start = original.Start;
	}

	[CompilerGenerated]
	public void Deconstruct(out StartResponse Start)
	{
		Start = this.Start;
	}

	static BattleStartedEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

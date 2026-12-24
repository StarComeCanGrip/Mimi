using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record PpChangedEvent : BattleEvent
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.PpChangedEvent).TypeHandle);
		}
	}

	public uint Round { get; init; }

	public uint OwnerUin { get; init; }

	public byte Index { get; init; }

	public byte[] PpLeft { get; init; }

	public PpChangedEvent(uint Round, uint OwnerUin, byte Index, byte[] PpLeft)
	{
		this.Round = Round;
		this.OwnerUin = OwnerUin;
		this.Index = Index;
		this.PpLeft = PpLeft;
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
		builder.Append(", OwnerUin = ");
		builder.Append(OwnerUin.ToString());
		builder.Append(", Index = ");
		builder.Append(Index.ToString());
		builder.Append(", PpLeft = ");
		builder.Append(PpLeft);
		return true;
	}

	[CompilerGenerated]
	private PpChangedEvent(PpChangedEvent original) : base(original)
	{
		
		this.Round = original.Round;
		this.OwnerUin = original.OwnerUin;
		this.Index = original.Index;
		this.PpLeft = original.PpLeft;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Round, out uint OwnerUin, out byte Index, out byte[] PpLeft)
	{
		Round = this.Round;
		OwnerUin = this.OwnerUin;
		Index = this.Index;
		PpLeft = this.PpLeft;
	}

	static PpChangedEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

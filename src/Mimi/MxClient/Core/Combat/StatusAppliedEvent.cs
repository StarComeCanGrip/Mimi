using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record StatusAppliedEvent : BattleEvent
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.StatusAppliedEvent).TypeHandle);
		}
	}

	public uint Round { get; init; }

	public uint OwnerUin { get; init; }

	public byte Index { get; init; }

	public byte BuffId { get; init; }

	public byte BuffType { get; init; }

	public byte Cause { get; init; }

	public bool Removed { get; init; }

	public bool FromRoundBlock { get; init; }

	public StatusAppliedEvent(uint Round, uint OwnerUin, byte Index, byte BuffId, byte BuffType, byte Cause, bool Removed, bool FromRoundBlock)
	{
		this.Round = Round;
		this.OwnerUin = OwnerUin;
		this.Index = Index;
		this.BuffId = BuffId;
		this.BuffType = BuffType;
		this.Cause = Cause;
		this.Removed = Removed;
		this.FromRoundBlock = FromRoundBlock;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("StatusAppliedEvent");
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
		builder.Append(", OwnerUin = ");
		builder.Append(OwnerUin.ToString());
		builder.Append(", Index = ");
		builder.Append(Index.ToString());
		builder.Append(", BuffId = ");
		builder.Append(BuffId.ToString());
		builder.Append(", BuffType = ");
		builder.Append(BuffType.ToString());
		builder.Append(", Cause = ");
		builder.Append(Cause.ToString());
		builder.Append(", Removed = ");
		builder.Append(Removed.ToString());
		builder.Append(", FromRoundBlock = ");
		builder.Append(FromRoundBlock.ToString());
		return true;
	}

	[CompilerGenerated]
	private StatusAppliedEvent(StatusAppliedEvent original) : base(original)
	{
		
		this.Round = original.Round;
		this.OwnerUin = original.OwnerUin;
		this.Index = original.Index;
		this.BuffId = original.BuffId;
		this.BuffType = original.BuffType;
		this.Cause = original.Cause;
		this.Removed = original.Removed;
		this.FromRoundBlock = original.FromRoundBlock;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Round, out uint OwnerUin, out byte Index, out byte BuffId, out byte BuffType, out byte Cause, out bool Removed, out bool FromRoundBlock)
	{
		Round = this.Round;
		OwnerUin = this.OwnerUin;
		Index = this.Index;
		BuffId = this.BuffId;
		BuffType = this.BuffType;
		Cause = this.Cause;
		Removed = this.Removed;
		FromRoundBlock = this.FromRoundBlock;
	}

	static StatusAppliedEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed record SkillBlindChangedEvent : BattleEvent
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.SkillBlindChangedEvent).TypeHandle);
		}
	}

	public uint Round { get; init; }

	public int Order { get; init; }

	public uint OwnerUin { get; init; }

	public byte Index { get; init; }

	public uint SkillId { get; init; }

	public int Remaining { get; init; }

	public SkillBlindKind Kind { get; init; }

	public SkillBlindChangedEvent(uint Round, int Order, uint OwnerUin, byte Index, uint SkillId, int Remaining, SkillBlindKind Kind = SkillBlindKind.Uses)
	{
		this.Round = Round;
		this.Order = Order;
		this.OwnerUin = OwnerUin;
		this.Index = Index;
		this.SkillId = SkillId;
		this.Remaining = Remaining;
		this.Kind = Kind;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SkillBlindChangedEvent");
		stringBuilder.Append(" { ");
		if (!PrintMembers(stringBuilder))
		{
		}
		else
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
		builder.Append(", Order = ");
		builder.Append(Order.ToString());
		builder.Append(", OwnerUin = ");
		builder.Append(OwnerUin.ToString());
		builder.Append(", Index = ");
		builder.Append(Index.ToString());
		builder.Append(", SkillId = ");
		builder.Append(SkillId.ToString());
		builder.Append(", Remaining = ");
		builder.Append(Remaining.ToString());
		builder.Append(", Kind = ");
		builder.Append(Kind.ToString());
		return true;
	}

	[CompilerGenerated]
	private SkillBlindChangedEvent(SkillBlindChangedEvent original) : base(original)
	{
		
		this.Round = original.Round;
		this.Order = original.Order;
		this.OwnerUin = original.OwnerUin;
		this.Index = original.Index;
		this.SkillId = original.SkillId;
		this.Remaining = original.Remaining;
		this.Kind = original.Kind;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Round, out int Order, out uint OwnerUin, out byte Index, out uint SkillId, out int Remaining, out SkillBlindKind Kind)
	{
		Round = this.Round;
		Order = this.Order;
		OwnerUin = this.OwnerUin;
		Index = this.Index;
		SkillId = this.SkillId;
		Remaining = this.Remaining;
		Kind = this.Kind;
	}

	static SkillBlindChangedEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

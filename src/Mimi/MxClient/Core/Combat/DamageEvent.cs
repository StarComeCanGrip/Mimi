using System;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed record DamageEvent : BattleEvent
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(DamageEvent);
		}
	}

	public uint Round { get; init; }

	public uint OwnerUin { get; init; }

	public byte Index { get; init; }

	public ushort HpLeft { get; init; }

	public short HpDelta { get; init; }

	public byte HitTimes { get; init; }

	public bool HasAllHp { get; init; }

	public ushort[] AllSpiritsHp { get; init; }

	public DamageEvent(uint Round, uint OwnerUin, byte Index, ushort HpLeft, short HpDelta, byte HitTimes, bool HasAllHp, ushort[] AllSpiritsHp)
	{
		this.Round = Round;
		this.OwnerUin = OwnerUin;
		this.Index = Index;
		this.HpLeft = HpLeft;
		this.HpDelta = HpDelta;
		this.HitTimes = HitTimes;
		this.HasAllHp = HasAllHp;
		this.AllSpiritsHp = AllSpiritsHp;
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
		builder.Append(", HpLeft = ");
		builder.Append(HpLeft.ToString());
		builder.Append(", HpDelta = ");
		builder.Append(HpDelta.ToString());
		builder.Append(", HitTimes = ");
		builder.Append(HitTimes.ToString());
		builder.Append(", HasAllHp = ");
		builder.Append(HasAllHp.ToString());
		builder.Append(", AllSpiritsHp = ");
		builder.Append(AllSpiritsHp);
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Round, out uint OwnerUin, out byte Index, out ushort HpLeft, out short HpDelta, out byte HitTimes, out bool HasAllHp, out ushort[] AllSpiritsHp)
	{
		Round = this.Round;
		OwnerUin = this.OwnerUin;
		Index = this.Index;
		HpLeft = this.HpLeft;
		HpDelta = this.HpDelta;
		HitTimes = this.HitTimes;
		HasAllHp = this.HasAllHp;
		AllSpiritsHp = this.AllSpiritsHp;
	}

	static DamageEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

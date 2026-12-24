using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace Mimi.Huiying;

public sealed record ArchivePetState
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ArchivePetState);
		}
	}

	public int Slot { get; init; }

	public int? Hp { get; init; }

	public int? MaxHp { get; init; }

	public int HpObservedSequence { get; init; }

	public ArchivePp[] Skills { get; init; }

	public ArchivePetState(int Slot, int? Hp, int? MaxHp, int HpObservedSequence, ArchivePp[] Skills)
	{
		this.Slot = Slot;
		this.Hp = Hp;
		this.MaxHp = MaxHp;
		this.HpObservedSequence = HpObservedSequence;
		this.Skills = Skills;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Slot = ");
		builder.Append(Slot.ToString());
		builder.Append(", Hp = ");
		builder.Append(Hp.ToString());
		builder.Append(", MaxHp = ");
		builder.Append(MaxHp.ToString());
		builder.Append(", HpObservedSequence = ");
		builder.Append(HpObservedSequence.ToString());
		builder.Append(", Skills = ");
		builder.Append(Skills);
		return true;
	}

	[CompilerGenerated]
	private ArchivePetState(ArchivePetState original)
	{
		Slot = original.Slot;
		Hp = original.Hp;
		MaxHp = original.MaxHp;
		HpObservedSequence = original.HpObservedSequence;
		Skills = original.Skills;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Slot, out int? Hp, out int? MaxHp, out int HpObservedSequence, out ArchivePp[] Skills)
	{
		Slot = this.Slot;
		Hp = this.Hp;
		MaxHp = this.MaxHp;
		HpObservedSequence = this.HpObservedSequence;
		Skills = this.Skills;
	}

	static ArchivePetState()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

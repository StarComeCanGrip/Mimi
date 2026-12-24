using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveStatePoint
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveStatePoint).TypeHandle);
		}
	}

	public int Sequence { get; init; }

	public uint Round { get; init; }

	public string Phase { get; init; }

	public int MyActiveSlot { get; init; }

	public int RivalActiveSlot { get; init; }

	public ArchivePetState[] Mine { get; init; }

	public ArchivePetState[] Rival { get; init; }

	public ArchiveStatePoint(int Sequence, uint Round, string Phase, int MyActiveSlot, int RivalActiveSlot, ArchivePetState[] Mine, ArchivePetState[] Rival)
	{
		this.Sequence = Sequence;
		this.Round = Round;
		this.Phase = Phase;
		this.MyActiveSlot = MyActiveSlot;
		this.RivalActiveSlot = RivalActiveSlot;
		this.Mine = Mine;
		this.Rival = Rival;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchiveStatePoint");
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
		builder.Append("Sequence = ");
		builder.Append(Sequence.ToString());
		builder.Append(", Round = ");
		builder.Append(Round.ToString());
		builder.Append(", Phase = ");
		builder.Append((object?)Phase);
		builder.Append(", MyActiveSlot = ");
		builder.Append(MyActiveSlot.ToString());
		builder.Append(", RivalActiveSlot = ");
		builder.Append(RivalActiveSlot.ToString());
		builder.Append(", Mine = ");
		builder.Append(Mine);
		builder.Append(", Rival = ");
		builder.Append(Rival);
		return true;
	}

	[CompilerGenerated]
	private ArchiveStatePoint(ArchiveStatePoint original)
	{
		Sequence = original.Sequence;
		Round = original.Round;
		Phase = original.Phase;
		MyActiveSlot = original.MyActiveSlot;
		RivalActiveSlot = original.RivalActiveSlot;
		Mine = original.Mine;
		Rival = original.Rival;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Sequence, out uint Round, out string Phase, out int MyActiveSlot, out int RivalActiveSlot, out ArchivePetState[] Mine, out ArchivePetState[] Rival)
	{
		Sequence = this.Sequence;
		Round = this.Round;
		Phase = this.Phase;
		MyActiveSlot = this.MyActiveSlot;
		RivalActiveSlot = this.RivalActiveSlot;
		Mine = this.Mine;
		Rival = this.Rival;
	}

	static ArchiveStatePoint()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

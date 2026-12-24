using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchivePp
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchivePp).TypeHandle);
		}
	}

	public uint Id { get; init; }

	public int? Pp { get; init; }

	public int ObservedSequence { get; init; }

	public ArchivePp(uint Id, int? Pp, int ObservedSequence)
	{
		this.Id = Id;
		this.Pp = Pp;
		this.ObservedSequence = ObservedSequence;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchivePp");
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
		builder.Append("Id = ");
		builder.Append(Id.ToString());
		builder.Append(", Pp = ");
		builder.Append(Pp.ToString());
		builder.Append(", ObservedSequence = ");
		builder.Append(ObservedSequence.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchivePp(ArchivePp original)
	{
		Id = original.Id;
		Pp = original.Pp;
		ObservedSequence = original.ObservedSequence;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Id, out int? Pp, out int ObservedSequence)
	{
		Id = this.Id;
		Pp = this.Pp;
		ObservedSequence = this.ObservedSequence;
	}

	static ArchivePp()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

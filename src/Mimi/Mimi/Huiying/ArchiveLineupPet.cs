using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveLineupPet
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveLineupPet).TypeHandle);
		}
	}

	public uint Species { get; init; }

	public string Name { get; init; }

	public int Slot { get; init; }

	public ArchiveLineupPet(uint Species, string Name, int Slot)
	{
		this.Species = Species;
		this.Name = Name;
		this.Slot = Slot;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchiveLineupPet");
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
		builder.Append("Species = ");
		builder.Append(Species.ToString());
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Slot = ");
		builder.Append(Slot.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveLineupPet(ArchiveLineupPet original)
	{
		Species = original.Species;
		Name = original.Name;
		Slot = original.Slot;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Species, out string Name, out int Slot)
	{
		Species = this.Species;
		Name = this.Name;
		Slot = this.Slot;
	}

	static ArchiveLineupPet()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

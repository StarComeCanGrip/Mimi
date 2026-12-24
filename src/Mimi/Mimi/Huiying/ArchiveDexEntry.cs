using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace Mimi.Huiying;

public sealed record ArchiveDexEntry
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ArchiveDexEntry);
		}
	}

	public uint Species { get; init; }

	public string Name { get; init; }

	public int State { get; init; }

	public ArchiveDexEntry(uint Species, string Name, int State)
	{
		this.Species = Species;
		this.Name = Name;
		this.State = State;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Species = ");
		builder.Append(Species.ToString());
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", State = ");
		builder.Append(State.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveDexEntry(ArchiveDexEntry original)
	{
		Species = original.Species;
		Name = original.Name;
		State = original.State;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Species, out string Name, out int State)
	{
		Species = this.Species;
		Name = this.Name;
		State = this.State;
	}

	static ArchiveDexEntry()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

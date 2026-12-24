using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace Mimi.Huiying;

public sealed record ArchivePet
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ArchivePet);
		}
	}

	public uint Species { get; init; }

	public string Name { get; init; }

	public int Level { get; init; }

	public int Slot { get; init; }

	public uint? Instance { get; init; }

	public int? Hp { get; init; }

	public int? MaxHp { get; init; }

	public ArchiveSkill[]? Skills { get; init; }

	public ArchivePet(uint Species, string Name, int Level, int Slot = 0, uint? Instance = null, int? Hp = null, int? MaxHp = null, ArchiveSkill[]? Skills = null)
	{
		this.Species = Species;
		this.Name = Name;
		this.Level = Level;
		this.Slot = Slot;
		this.Instance = Instance;
		this.Hp = Hp;
		this.MaxHp = MaxHp;
		this.Skills = Skills;
	}

	[CompilerGenerated]
	private ArchivePet(ArchivePet original)
	{
		Species = original.Species;
		Name = original.Name;
		Level = original.Level;
		Slot = original.Slot;
		Instance = original.Instance;
		Hp = original.Hp;
		MaxHp = original.MaxHp;
		Skills = original.Skills;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Species, out string Name, out int Level, out int Slot, out uint? Instance, out int? Hp, out int? MaxHp, out ArchiveSkill[]? Skills)
	{
		Species = this.Species;
		Name = this.Name;
		Level = this.Level;
		Slot = this.Slot;
		Instance = this.Instance;
		Hp = this.Hp;
		MaxHp = this.MaxHp;
		Skills = this.Skills;
	}

	static ArchivePet()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

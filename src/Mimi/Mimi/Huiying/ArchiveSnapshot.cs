using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace Mimi.Huiying;

public sealed record ArchiveSnapshot
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ArchiveSnapshot);
		}
	}

	public uint Account { get; init; }

	public string Kind { get; init; }

	public DateTimeOffset ObservedAt { get; init; }

	public bool Complete { get; init; }

	public string Source { get; init; }

	public ArchivePet[] Pets { get; init; }

	public uint[] Species { get; init; }

	public ArchiveBattle? Battle { get; init; }

	public int SchemaVersion { get; init; }

	public ArchiveDexEntry[]? Pokedex { get; init; }

	public ArchiveProfile? Profile { get; init; }

	public DateTimeOffset? CloudExpiresAt { get; init; }

	public ArchiveSnapshot(uint Account, string Kind, DateTimeOffset ObservedAt, bool Complete, string Source, ArchivePet[] Pets, uint[] Species, ArchiveBattle? Battle = null, int SchemaVersion = 1, ArchiveDexEntry[]? Pokedex = null, ArchiveProfile? Profile = null, DateTimeOffset? CloudExpiresAt = null)
	{
		this.Account = Account;
		this.Kind = Kind;
		this.ObservedAt = ObservedAt;
		this.Complete = Complete;
		this.Source = Source;
		this.Pets = Pets;
		this.Species = Species;
		this.Battle = Battle;
		this.SchemaVersion = SchemaVersion;
		this.Pokedex = Pokedex;
		this.Profile = Profile;
		this.CloudExpiresAt = CloudExpiresAt;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Account = ");
		builder.Append(Account.ToString());
		builder.Append(", Kind = ");
		builder.Append((object?)Kind);
		builder.Append(", ObservedAt = ");
		builder.Append(ObservedAt.ToString());
		builder.Append(", Complete = ");
		builder.Append(Complete.ToString());
		builder.Append(", Source = ");
		builder.Append((object?)Source);
		builder.Append(", Pets = ");
		builder.Append(Pets);
		builder.Append(", Species = ");
		builder.Append(Species);
		builder.Append(", Battle = ");
		builder.Append(Battle);
		builder.Append(", SchemaVersion = ");
		builder.Append(SchemaVersion.ToString());
		builder.Append(", Pokedex = ");
		builder.Append(Pokedex);
		builder.Append(", Profile = ");
		builder.Append(Profile);
		builder.Append(", CloudExpiresAt = ");
		builder.Append(CloudExpiresAt.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveSnapshot(ArchiveSnapshot original)
	{
		Account = original.Account;
		Kind = original.Kind;
		ObservedAt = original.ObservedAt;
		Complete = original.Complete;
		Source = original.Source;
		Pets = original.Pets;
		Species = original.Species;
		Battle = original.Battle;
		SchemaVersion = original.SchemaVersion;
		Pokedex = original.Pokedex;
		Profile = original.Profile;
		CloudExpiresAt = original.CloudExpiresAt;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Account, out string Kind, out DateTimeOffset ObservedAt, out bool Complete, out string Source, out ArchivePet[] Pets, out uint[] Species, out ArchiveBattle? Battle, out int SchemaVersion, out ArchiveDexEntry[]? Pokedex, out ArchiveProfile? Profile, out DateTimeOffset? CloudExpiresAt)
	{
		Account = this.Account;
		Kind = this.Kind;
		ObservedAt = this.ObservedAt;
		Complete = this.Complete;
		Source = this.Source;
		Pets = this.Pets;
		Species = this.Species;
		Battle = this.Battle;
		SchemaVersion = this.SchemaVersion;
		Pokedex = this.Pokedex;
		Profile = this.Profile;
		CloudExpiresAt = this.CloudExpiresAt;
	}

	static ArchiveSnapshot()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

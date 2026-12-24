using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveMe
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveMe).TypeHandle);
		}
	}

	public uint Account { get; init; }

	public DateTimeOffset ExpiresAt { get; init; }

	public ArchiveProfile? Profile { get; init; }

	public ArchiveCollectionInfo? Bag { get; init; }

	public ArchiveCollectionInfo? Warehouse { get; init; }

	public ArchiveCollectionInfo? Pokedex { get; init; }

	public ArchiveBattleTotals Battles { get; init; }

	public int? CloudRetentionDays { get; init; }

	public ArchiveMe(uint Account, DateTimeOffset ExpiresAt, ArchiveProfile? Profile, ArchiveCollectionInfo? Bag, ArchiveCollectionInfo? Warehouse, ArchiveCollectionInfo? Pokedex, ArchiveBattleTotals Battles, int? CloudRetentionDays = null)
	{
		this.Account = Account;
		this.ExpiresAt = ExpiresAt;
		this.Profile = Profile;
		this.Bag = Bag;
		this.Warehouse = Warehouse;
		this.Pokedex = Pokedex;
		this.Battles = Battles;
		this.CloudRetentionDays = CloudRetentionDays;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Account = ");
		builder.Append(Account.ToString());
		builder.Append(", ExpiresAt = ");
		builder.Append(ExpiresAt.ToString());
		builder.Append(", Profile = ");
		builder.Append(Profile);
		builder.Append(", Bag = ");
		builder.Append(Bag);
		builder.Append(", Warehouse = ");
		builder.Append(Warehouse);
		builder.Append(", Pokedex = ");
		builder.Append(Pokedex);
		builder.Append(", Battles = ");
		builder.Append(Battles);
		builder.Append(", CloudRetentionDays = ");
		builder.Append(CloudRetentionDays.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveMe(ArchiveMe original)
	{
		Account = original.Account;
		ExpiresAt = original.ExpiresAt;
		Profile = original.Profile;
		Bag = original.Bag;
		Warehouse = original.Warehouse;
		Pokedex = original.Pokedex;
		Battles = original.Battles;
		CloudRetentionDays = original.CloudRetentionDays;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Account, out DateTimeOffset ExpiresAt, out ArchiveProfile? Profile, out ArchiveCollectionInfo? Bag, out ArchiveCollectionInfo? Warehouse, out ArchiveCollectionInfo? Pokedex, out ArchiveBattleTotals Battles, out int? CloudRetentionDays)
	{
		Account = this.Account;
		ExpiresAt = this.ExpiresAt;
		Profile = this.Profile;
		Bag = this.Bag;
		Warehouse = this.Warehouse;
		Pokedex = this.Pokedex;
		Battles = this.Battles;
		CloudRetentionDays = this.CloudRetentionDays;
	}

	static ArchiveMe()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

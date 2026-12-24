using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace Mimi.Huiying;

public sealed record ArchiveCollectionInfo
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ArchiveCollectionInfo);
		}
	}

	public int Count { get; init; }

	public bool Complete { get; init; }

	public DateTimeOffset ObservedAt { get; init; }

	public int? Caught { get; init; }

	public int? Seen { get; init; }

	public int? Released { get; init; }

	public int? Unknown { get; init; }

	public ArchiveCollectionInfo(int Count, bool Complete, DateTimeOffset ObservedAt, int? Caught = null, int? Seen = null, int? Released = null, int? Unknown = null)
	{
		this.Count = Count;
		this.Complete = Complete;
		this.ObservedAt = ObservedAt;
		this.Caught = Caught;
		this.Seen = Seen;
		this.Released = Released;
		this.Unknown = Unknown;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Count = ");
		builder.Append(Count.ToString());
		builder.Append(", Complete = ");
		builder.Append(Complete.ToString());
		builder.Append(", ObservedAt = ");
		builder.Append(ObservedAt.ToString());
		builder.Append(", Caught = ");
		builder.Append(Caught.ToString());
		builder.Append(", Seen = ");
		builder.Append(Seen.ToString());
		builder.Append(", Released = ");
		builder.Append(Released.ToString());
		builder.Append(", Unknown = ");
		builder.Append(Unknown.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveCollectionInfo(ArchiveCollectionInfo original)
	{
		Count = original.Count;
		Complete = original.Complete;
		ObservedAt = original.ObservedAt;
		Caught = original.Caught;
		Seen = original.Seen;
		Released = original.Released;
		Unknown = original.Unknown;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Count, out bool Complete, out DateTimeOffset ObservedAt, out int? Caught, out int? Seen, out int? Released, out int? Unknown)
	{
		Count = this.Count;
		Complete = this.Complete;
		ObservedAt = this.ObservedAt;
		Caught = this.Caught;
		Seen = this.Seen;
		Released = this.Released;
		Unknown = this.Unknown;
	}

	static ArchiveCollectionInfo()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

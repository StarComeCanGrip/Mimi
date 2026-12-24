using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveLadder
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveLadder).TypeHandle);
		}
	}

	public int RankLevel { get; init; }

	public DateTimeOffset ObservedAt { get; init; }

	public string Source { get; init; }

	public int? Wins { get; init; }

	public DateTimeOffset? WinsObservedAt { get; init; }

	public ArchiveLadder(int RankLevel, DateTimeOffset ObservedAt, string Source, int? Wins = null, DateTimeOffset? WinsObservedAt = null)
	{
		this.RankLevel = RankLevel;
		this.ObservedAt = ObservedAt;
		this.Source = Source;
		this.Wins = Wins;
		this.WinsObservedAt = WinsObservedAt;
	}

	public static ArchiveLadder? Merge(ArchiveLadder? before, ArchiveLadder? incoming)
	{
		if ((object)before == null)
		{
			return incoming;
		}
		if ((object)incoming == null)
		{
			return before;
		}
		ArchiveLadder? obj = ((incoming.ObservedAt >= before.ObservedAt) ? incoming : before);
		ArchiveLadder archiveLadder = ((incoming.Wins.HasValue && (!before.Wins.HasValue || (incoming.WinsObservedAt ?? incoming.ObservedAt) >= (before.WinsObservedAt ?? before.ObservedAt))) ? incoming : before);
		return obj with
		{
			Wins = archiveLadder.Wins,
			WinsObservedAt = ((!archiveLadder.Wins.HasValue) ? ((DateTimeOffset?)null) : new DateTimeOffset?(archiveLadder.WinsObservedAt ?? archiveLadder.ObservedAt))
		};
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("RankLevel = ");
		builder.Append(RankLevel.ToString());
		builder.Append(", ObservedAt = ");
		builder.Append(ObservedAt.ToString());
		builder.Append(", Source = ");
		builder.Append((object?)Source);
		builder.Append(", Wins = ");
		builder.Append(Wins.ToString());
		builder.Append(", WinsObservedAt = ");
		builder.Append(WinsObservedAt.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveLadder(ArchiveLadder original)
	{
		RankLevel = original.RankLevel;
		ObservedAt = original.ObservedAt;
		Source = original.Source;
		Wins = original.Wins;
		WinsObservedAt = original.WinsObservedAt;
	}

	[CompilerGenerated]
	public void Deconstruct(out int RankLevel, out DateTimeOffset ObservedAt, out string Source, out int? Wins, out DateTimeOffset? WinsObservedAt)
	{
		RankLevel = this.RankLevel;
		ObservedAt = this.ObservedAt;
		Source = this.Source;
		Wins = this.Wins;
		WinsObservedAt = this.WinsObservedAt;
	}

	static ArchiveLadder()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

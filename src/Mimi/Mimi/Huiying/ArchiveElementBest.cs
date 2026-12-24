using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveElementBest
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveElementBest).TypeHandle);
		}
	}

	public int Rank { get; init; }

	public int SmallRank { get; init; }

	public int Star { get; init; }

	public DateTimeOffset ObservedAt { get; init; }

	public string Source { get; init; }

	public int? Wins { get; init; }

	public int? Fights { get; init; }

	public bool HasRank { get; init; }

	public DateTimeOffset? StatisticsObservedAt { get; init; }

	public ArchiveElementBest(int Rank, int SmallRank, int Star, DateTimeOffset ObservedAt, string Source, int? Wins = null, int? Fights = null, bool HasRank = true, DateTimeOffset? StatisticsObservedAt = null)
	{
		this.Rank = Rank;
		this.SmallRank = SmallRank;
		this.Star = Star;
		this.ObservedAt = ObservedAt;
		this.Source = Source;
		this.Wins = Wins;
		this.Fights = Fights;
		this.HasRank = HasRank;
		this.StatisticsObservedAt = StatisticsObservedAt;
	}

	public static ArchiveElementBest? Merge(ArchiveElementBest? before, ArchiveElementBest? incoming)
	{
		if ((object)before == null)
		{
			return incoming;
		}
		if ((object)incoming == null)
		{
			return before;
		}
		ArchiveElementBest? obj = ((incoming.ObservedAt >= before.ObservedAt) ? incoming : before);
		ArchiveElementBest archiveElementBest = ((incoming.Wins.HasValue && incoming.Fights.HasValue && (!before.Wins.HasValue || !before.Fights.HasValue || (incoming.StatisticsObservedAt ?? incoming.ObservedAt) >= (before.StatisticsObservedAt ?? before.ObservedAt))) ? incoming : before);
		return obj with
		{
			Wins = archiveElementBest.Wins,
			Fights = archiveElementBest.Fights,
			StatisticsObservedAt = ((!archiveElementBest.Wins.HasValue || !archiveElementBest.Fights.HasValue) ? ((DateTimeOffset?)null) : new DateTimeOffset?(archiveElementBest.StatisticsObservedAt ?? archiveElementBest.ObservedAt))
		};
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchiveElementBest");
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
		builder.Append("Rank = ");
		builder.Append(Rank.ToString());
		builder.Append(", SmallRank = ");
		builder.Append(SmallRank.ToString());
		builder.Append(", Star = ");
		builder.Append(Star.ToString());
		builder.Append(", ObservedAt = ");
		builder.Append(ObservedAt.ToString());
		builder.Append(", Source = ");
		builder.Append((object?)Source);
		builder.Append(", Wins = ");
		builder.Append(Wins.ToString());
		builder.Append(", Fights = ");
		builder.Append(Fights.ToString());
		builder.Append(", HasRank = ");
		builder.Append(HasRank.ToString());
		builder.Append(", StatisticsObservedAt = ");
		builder.Append(StatisticsObservedAt.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveElementBest(ArchiveElementBest original)
	{
		Rank = original.Rank;
		SmallRank = original.SmallRank;
		Star = original.Star;
		ObservedAt = original.ObservedAt;
		Source = original.Source;
		Wins = original.Wins;
		Fights = original.Fights;
		HasRank = original.HasRank;
		StatisticsObservedAt = original.StatisticsObservedAt;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Rank, out int SmallRank, out int Star, out DateTimeOffset ObservedAt, out string Source, out int? Wins, out int? Fights, out bool HasRank, out DateTimeOffset? StatisticsObservedAt)
	{
		Rank = this.Rank;
		SmallRank = this.SmallRank;
		Star = this.Star;
		ObservedAt = this.ObservedAt;
		Source = this.Source;
		Wins = this.Wins;
		Fights = this.Fights;
		HasRank = this.HasRank;
		StatisticsObservedAt = this.StatisticsObservedAt;
	}

	static ArchiveElementBest()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

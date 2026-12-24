using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveSummary
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveSummary).TypeHandle);
		}
	}

	public string Id { get; init; }

	public string Kind { get; init; }

	public DateTimeOffset ObservedAt { get; init; }

	public bool Complete { get; init; }

	public string Source { get; init; }

	public int Count { get; init; }

	public string? OpponentName { get; init; }

	public uint? Opponent { get; init; }

	public int? Result { get; init; }

	public DateTimeOffset? OpenedAt { get; init; }

	public int? Mode { get; init; }

	public ArchiveLineupPet[]? Mine { get; init; }

	public ArchiveLineupPet[]? Rival { get; init; }

	public uint? RecordedRound { get; init; }

	public int? TimelineVersion { get; init; }

	public DateTimeOffset? CloudExpiresAt { get; init; }

	public ArchiveSummary(string Id, string Kind, DateTimeOffset ObservedAt, bool Complete, string Source, int Count, string? OpponentName, uint? Opponent, int? Result, DateTimeOffset? OpenedAt, int? Mode = null, ArchiveLineupPet[]? Mine = null, ArchiveLineupPet[]? Rival = null, uint? RecordedRound = null, int? TimelineVersion = null, DateTimeOffset? CloudExpiresAt = null)
	{
		this.Id = Id;
		this.Kind = Kind;
		this.ObservedAt = ObservedAt;
		this.Complete = Complete;
		this.Source = Source;
		this.Count = Count;
		this.OpponentName = OpponentName;
		this.Opponent = Opponent;
		this.Result = Result;
		this.OpenedAt = OpenedAt;
		this.Mode = Mode;
		this.Mine = Mine;
		this.Rival = Rival;
		this.RecordedRound = RecordedRound;
		this.TimelineVersion = TimelineVersion;
		this.CloudExpiresAt = CloudExpiresAt;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchiveSummary");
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
		builder.Append((object?)Id);
		builder.Append(", Kind = ");
		builder.Append((object?)Kind);
		builder.Append(", ObservedAt = ");
		builder.Append(ObservedAt.ToString());
		builder.Append(", Complete = ");
		builder.Append(Complete.ToString());
		builder.Append(", Source = ");
		builder.Append((object?)Source);
		builder.Append(", Count = ");
		builder.Append(Count.ToString());
		builder.Append(", OpponentName = ");
		builder.Append((object?)OpponentName);
		builder.Append(", Opponent = ");
		builder.Append(Opponent.ToString());
		builder.Append(", Result = ");
		builder.Append(Result.ToString());
		builder.Append(", OpenedAt = ");
		builder.Append(OpenedAt.ToString());
		builder.Append(", Mode = ");
		builder.Append(Mode.ToString());
		builder.Append(", Mine = ");
		builder.Append(Mine);
		builder.Append(", Rival = ");
		builder.Append(Rival);
		builder.Append(", RecordedRound = ");
		builder.Append(RecordedRound.ToString());
		builder.Append(", TimelineVersion = ");
		builder.Append(TimelineVersion.ToString());
		builder.Append(", CloudExpiresAt = ");
		builder.Append(CloudExpiresAt.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveSummary(ArchiveSummary original)
	{
		Id = original.Id;
		Kind = original.Kind;
		ObservedAt = original.ObservedAt;
		Complete = original.Complete;
		Source = original.Source;
		Count = original.Count;
		OpponentName = original.OpponentName;
		Opponent = original.Opponent;
		Result = original.Result;
		OpenedAt = original.OpenedAt;
		Mode = original.Mode;
		Mine = original.Mine;
		Rival = original.Rival;
		RecordedRound = original.RecordedRound;
		TimelineVersion = original.TimelineVersion;
		CloudExpiresAt = original.CloudExpiresAt;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Id, out string Kind, out DateTimeOffset ObservedAt, out bool Complete, out string Source, out int Count, out string? OpponentName, out uint? Opponent, out int? Result, out DateTimeOffset? OpenedAt, out int? Mode, out ArchiveLineupPet[]? Mine, out ArchiveLineupPet[]? Rival, out uint? RecordedRound, out int? TimelineVersion, out DateTimeOffset? CloudExpiresAt)
	{
		Id = this.Id;
		Kind = this.Kind;
		ObservedAt = this.ObservedAt;
		Complete = this.Complete;
		Source = this.Source;
		Count = this.Count;
		OpponentName = this.OpponentName;
		Opponent = this.Opponent;
		Result = this.Result;
		OpenedAt = this.OpenedAt;
		Mode = this.Mode;
		Mine = this.Mine;
		Rival = this.Rival;
		RecordedRound = this.RecordedRound;
		TimelineVersion = this.TimelineVersion;
		CloudExpiresAt = this.CloudExpiresAt;
	}

	static ArchiveSummary()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

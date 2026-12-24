using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace Mimi.Huiying;

public sealed record ArchiveBattle
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ArchiveBattle);
		}
	}

	public string Id { get; init; }

	public DateTimeOffset? OpenedAt { get; init; }

	public int Mode { get; init; }

	public int? Result { get; init; }

	public string MyName { get; init; }

	public uint Opponent { get; init; }

	public string OpponentName { get; init; }

	public ArchivePet[] Mine { get; init; }

	public ArchivePet[] Rival { get; init; }

	public ArchiveMove[] Moves { get; init; }

	public ArchiveStatePoint[]? StatePoints { get; init; }

	public int TimelineVersion { get; init; }

	public bool TimelineComplete { get; init; }

	public ArchiveFlashReplay? FlashReplay { get; init; }

	public ArchiveBattle(string Id, DateTimeOffset? OpenedAt, int Mode, int? Result, string MyName, uint Opponent, string OpponentName, ArchivePet[] Mine, ArchivePet[] Rival, ArchiveMove[] Moves, ArchiveStatePoint[]? StatePoints = null, int TimelineVersion = 0, bool TimelineComplete = true, ArchiveFlashReplay? FlashReplay = null)
	{
		this.Id = Id;
		this.OpenedAt = OpenedAt;
		this.Mode = Mode;
		this.Result = Result;
		this.MyName = MyName;
		this.Opponent = Opponent;
		this.OpponentName = OpponentName;
		this.Mine = Mine;
		this.Rival = Rival;
		this.Moves = Moves;
		this.StatePoints = StatePoints;
		this.TimelineVersion = TimelineVersion;
		this.TimelineComplete = TimelineComplete;
		this.FlashReplay = FlashReplay;
	}

	[CompilerGenerated]
	private ArchiveBattle(ArchiveBattle original)
	{
		Id = original.Id;
		OpenedAt = original.OpenedAt;
		Mode = original.Mode;
		Result = original.Result;
		MyName = original.MyName;
		Opponent = original.Opponent;
		OpponentName = original.OpponentName;
		Mine = original.Mine;
		Rival = original.Rival;
		Moves = original.Moves;
		StatePoints = original.StatePoints;
		TimelineVersion = original.TimelineVersion;
		TimelineComplete = original.TimelineComplete;
		FlashReplay = original.FlashReplay;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Id, out DateTimeOffset? OpenedAt, out int Mode, out int? Result, out string MyName, out uint Opponent, out string OpponentName, out ArchivePet[] Mine, out ArchivePet[] Rival, out ArchiveMove[] Moves, out ArchiveStatePoint[]? StatePoints, out int TimelineVersion, out bool TimelineComplete, out ArchiveFlashReplay? FlashReplay)
	{
		Id = this.Id;
		OpenedAt = this.OpenedAt;
		Mode = this.Mode;
		Result = this.Result;
		MyName = this.MyName;
		Opponent = this.Opponent;
		OpponentName = this.OpponentName;
		Mine = this.Mine;
		Rival = this.Rival;
		Moves = this.Moves;
		StatePoints = this.StatePoints;
		TimelineVersion = this.TimelineVersion;
		TimelineComplete = this.TimelineComplete;
		FlashReplay = this.FlashReplay;
	}

	static ArchiveBattle()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

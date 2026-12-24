using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Diag;

internal sealed record PerformanceHeader
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PerformanceHeader);
		}
	}

	public int Format { get; init; }

	public DateTimeOffset StartedUtc { get; init; }

	public string? Version { get; init; }

	public int RetentionMinutes { get; set; }

	public long DroppedPending { get; set; }

	public long SamplingFailures { get; set; }

	public long CheckpointFailures { get; set; }

	public PerformanceBattleContext? Battle { get; init; }

	public PerformanceHeader(int Format, DateTimeOffset StartedUtc, string? Version, int RetentionMinutes, long DroppedPending, long SamplingFailures, long CheckpointFailures, PerformanceBattleContext? Battle = null)
	{
		this.Format = Format;
		this.StartedUtc = StartedUtc;
		this.Version = Version;
		this.RetentionMinutes = RetentionMinutes;
		this.DroppedPending = DroppedPending;
		this.SamplingFailures = SamplingFailures;
		this.CheckpointFailures = CheckpointFailures;
		this.Battle = Battle;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Format = ");
		builder.Append(Format.ToString());
		builder.Append(", StartedUtc = ");
		builder.Append(StartedUtc.ToString());
		builder.Append(", Version = ");
		builder.Append((object?)Version);
		builder.Append(", RetentionMinutes = ");
		builder.Append(RetentionMinutes.ToString());
		builder.Append(", DroppedPending = ");
		builder.Append(DroppedPending.ToString());
		builder.Append(", SamplingFailures = ");
		builder.Append(SamplingFailures.ToString());
		builder.Append(", CheckpointFailures = ");
		builder.Append(CheckpointFailures.ToString());
		builder.Append(", Battle = ");
		builder.Append(Battle);
		return true;
	}

	[CompilerGenerated]
	private PerformanceHeader(PerformanceHeader original)
	{
		Format = original.Format;
		StartedUtc = original.StartedUtc;
		Version = original.Version;
		RetentionMinutes = original.RetentionMinutes;
		DroppedPending = original.DroppedPending;
		SamplingFailures = original.SamplingFailures;
		CheckpointFailures = original.CheckpointFailures;
		Battle = original.Battle;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Format, out DateTimeOffset StartedUtc, out string? Version, out int RetentionMinutes, out long DroppedPending, out long SamplingFailures, out long CheckpointFailures, out PerformanceBattleContext? Battle)
	{
		Format = this.Format;
		StartedUtc = this.StartedUtc;
		Version = this.Version;
		RetentionMinutes = this.RetentionMinutes;
		DroppedPending = this.DroppedPending;
		SamplingFailures = this.SamplingFailures;
		CheckpointFailures = this.CheckpointFailures;
		Battle = this.Battle;
	}

	static PerformanceHeader()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

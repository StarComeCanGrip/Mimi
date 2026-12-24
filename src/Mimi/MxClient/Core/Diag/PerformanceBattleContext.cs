using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Diag;

internal sealed record PerformanceBattleContext
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Diag.PerformanceBattleContext).TypeHandle);
		}
	}

	public int Match { get; init; }

	public int CombatType { get; init; }

	public long StartedElapsedMs { get; init; }

	public long EndedElapsedMs { get; init; }

	public uint Round { get; init; }

	public bool Interrupted { get; init; }

	public PerformanceBattleContext(int Match, int CombatType, long StartedElapsedMs, long EndedElapsedMs, uint Round, bool Interrupted)
	{
		this.Match = Match;
		this.CombatType = CombatType;
		this.StartedElapsedMs = StartedElapsedMs;
		this.EndedElapsedMs = EndedElapsedMs;
		this.Round = Round;
		this.Interrupted = Interrupted;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PerformanceBattleContext");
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
		builder.Append("Match = ");
		builder.Append(Match.ToString());
		builder.Append(", CombatType = ");
		builder.Append(CombatType.ToString());
		builder.Append(", StartedElapsedMs = ");
		builder.Append(StartedElapsedMs.ToString());
		builder.Append(", EndedElapsedMs = ");
		builder.Append(EndedElapsedMs.ToString());
		builder.Append(", Round = ");
		builder.Append(Round.ToString());
		builder.Append(", Interrupted = ");
		builder.Append(Interrupted.ToString());
		return true;
	}

	[CompilerGenerated]
	private PerformanceBattleContext(PerformanceBattleContext original)
	{
		Match = original.Match;
		CombatType = original.CombatType;
		StartedElapsedMs = original.StartedElapsedMs;
		EndedElapsedMs = original.EndedElapsedMs;
		Round = original.Round;
		Interrupted = original.Interrupted;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Match, out int CombatType, out long StartedElapsedMs, out long EndedElapsedMs, out uint Round, out bool Interrupted)
	{
		Match = this.Match;
		CombatType = this.CombatType;
		StartedElapsedMs = this.StartedElapsedMs;
		EndedElapsedMs = this.EndedElapsedMs;
		Round = this.Round;
		Interrupted = this.Interrupted;
	}

	static PerformanceBattleContext()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

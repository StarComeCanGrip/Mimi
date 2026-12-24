using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Server;

internal sealed record BattleRankAnswer
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(BattleRankAnswer);
		}
	}

	public uint Uin { get; init; }

	public int? RankLevel { get; init; }

	public QueryStar? MaxStar { get; init; }

	public DateTimeOffset ObservedAt { get; init; }

	public DateTimeOffset? LadderObservedAt { get; init; }

	public DateTimeOffset? ElementObservedAt { get; init; }

	public BattleRankAnswer(uint Uin, int? RankLevel, QueryStar? MaxStar, DateTimeOffset ObservedAt, DateTimeOffset? LadderObservedAt = null, DateTimeOffset? ElementObservedAt = null)
	{
		this.Uin = Uin;
		this.RankLevel = RankLevel;
		this.MaxStar = MaxStar;
		this.ObservedAt = ObservedAt;
		this.LadderObservedAt = LadderObservedAt;
		this.ElementObservedAt = ElementObservedAt;
	}

	public bool IsRecent(DateTimeOffset now)
	{
		if (ObservedAt >= now.AddHours(-1.0))
		{
			return ObservedAt <= now.AddMinutes(2.0);
		}
		return false;
	}

	[CompilerGenerated]
	private BattleRankAnswer(BattleRankAnswer original)
	{
		Uin = original.Uin;
		RankLevel = original.RankLevel;
		MaxStar = original.MaxStar;
		ObservedAt = original.ObservedAt;
		LadderObservedAt = original.LadderObservedAt;
		ElementObservedAt = original.ElementObservedAt;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Uin, out int? RankLevel, out QueryStar? MaxStar, out DateTimeOffset ObservedAt, out DateTimeOffset? LadderObservedAt, out DateTimeOffset? ElementObservedAt)
	{
		Uin = this.Uin;
		RankLevel = this.RankLevel;
		MaxStar = this.MaxStar;
		ObservedAt = this.ObservedAt;
		LadderObservedAt = this.LadderObservedAt;
		ElementObservedAt = this.ElementObservedAt;
	}

	static BattleRankAnswer()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

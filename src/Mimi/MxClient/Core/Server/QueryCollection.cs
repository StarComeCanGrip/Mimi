using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Server;

internal sealed record QueryCollection
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(QueryCollection);
		}
	}

	public QueryPlayer[] Players { get; init; }

	public QueryLadder[] Ladder { get; init; }

	public QueryRank[] Ranks { get; init; }

	public QueryBattle? Battle { get; init; }

	public DateTimeOffset ObservedAt { get; init; }

	public QueryCollection(QueryPlayer[] Players, QueryLadder[] Ladder, QueryRank[] Ranks, QueryBattle? Battle, DateTimeOffset ObservedAt)
	{
		this.Players = Players;
		this.Ladder = Ladder;
		this.Ranks = Ranks;
		this.Battle = Battle;
		this.ObservedAt = ObservedAt;
	}

	[CompilerGenerated]
	private QueryCollection(QueryCollection original)
	{
		Players = original.Players;
		Ladder = original.Ladder;
		Ranks = original.Ranks;
		Battle = original.Battle;
		ObservedAt = original.ObservedAt;
	}

	[CompilerGenerated]
	public void Deconstruct(out QueryPlayer[] Players, out QueryLadder[] Ladder, out QueryRank[] Ranks, out QueryBattle? Battle, out DateTimeOffset ObservedAt)
	{
		Players = this.Players;
		Ladder = this.Ladder;
		Ranks = this.Ranks;
		Battle = this.Battle;
		ObservedAt = this.ObservedAt;
	}

	static QueryCollection()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

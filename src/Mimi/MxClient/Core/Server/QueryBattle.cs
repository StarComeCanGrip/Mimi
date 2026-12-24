using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Server;

internal sealed record QueryBattle
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return System.Type.GetTypeFromHandle(typeof(global::MxClient.Core.Server.QueryBattle).TypeHandle);
		}
	}

	public string Id { get; init; }

	public uint Uin { get; init; }

	public byte Type { get; init; }

	public byte Result { get; init; }

	public uint Rounds { get; init; }

	public int Swaps { get; init; }

	public int? Delays { get; init; }

	public ushort[] Team { get; init; }

	public DateTimeOffset ObservedAt { get; init; }

	public QueryBattle(string Id, uint Uin, byte Type, byte Result, uint Rounds, int Swaps, int? Delays, ushort[] Team, DateTimeOffset ObservedAt)
	{
		this.Id = Id;
		this.Uin = Uin;
		this.Type = Type;
		this.Result = Result;
		this.Rounds = Rounds;
		this.Swaps = Swaps;
		this.Delays = Delays;
		this.Team = Team;
		this.ObservedAt = ObservedAt;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Id = ");
		builder.Append((object?)Id);
		builder.Append(", Uin = ");
		builder.Append(Uin.ToString());
		builder.Append(", Type = ");
		builder.Append(Type.ToString());
		builder.Append(", Result = ");
		builder.Append(Result.ToString());
		builder.Append(", Rounds = ");
		builder.Append(Rounds.ToString());
		builder.Append(", Swaps = ");
		builder.Append(Swaps.ToString());
		builder.Append(", Delays = ");
		builder.Append(Delays.ToString());
		builder.Append(", Team = ");
		builder.Append(Team);
		builder.Append(", ObservedAt = ");
		builder.Append(ObservedAt.ToString());
		return true;
	}

	[CompilerGenerated]
	private QueryBattle(QueryBattle original)
	{
		Id = original.Id;
		Uin = original.Uin;
		Type = original.Type;
		Result = original.Result;
		Rounds = original.Rounds;
		Swaps = original.Swaps;
		Delays = original.Delays;
		Team = original.Team;
		ObservedAt = original.ObservedAt;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Id, out uint Uin, out byte Type, out byte Result, out uint Rounds, out int Swaps, out int? Delays, out ushort[] Team, out DateTimeOffset ObservedAt)
	{
		Id = this.Id;
		Uin = this.Uin;
		Type = this.Type;
		Result = this.Result;
		Rounds = this.Rounds;
		Swaps = this.Swaps;
		Delays = this.Delays;
		Team = this.Team;
		ObservedAt = this.ObservedAt;
	}

	static QueryBattle()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

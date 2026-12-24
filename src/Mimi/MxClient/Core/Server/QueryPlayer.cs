using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Server;

internal sealed record QueryPlayer
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Server.QueryPlayer).TypeHandle);
		}
	}

	public uint Uin { get; init; }

	public string Nickname { get; init; }

	public byte? TrainerLevel { get; init; }

	public QueryPlayer(uint Uin, string Nickname, byte? TrainerLevel)
	{
		this.Uin = Uin;
		this.Nickname = Nickname;
		this.TrainerLevel = TrainerLevel;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Uin = ");
		builder.Append(Uin.ToString());
		builder.Append(", Nickname = ");
		builder.Append((object?)Nickname);
		builder.Append(", TrainerLevel = ");
		builder.Append(TrainerLevel.ToString());
		return true;
	}

	[CompilerGenerated]
	private QueryPlayer(QueryPlayer original)
	{
		Uin = original.Uin;
		Nickname = original.Nickname;
		TrainerLevel = original.TrainerLevel;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Uin, out string Nickname, out byte? TrainerLevel)
	{
		Uin = this.Uin;
		Nickname = this.Nickname;
		TrainerLevel = this.TrainerLevel;
	}

	static QueryPlayer()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

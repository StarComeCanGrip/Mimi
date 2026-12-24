using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Server;

internal sealed record ChatWireLine
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Server.ChatWireLine).TypeHandle);
		}
	}

	public long Id { get; init; }

	public bool Mine { get; init; }

	public string Body { get; init; }

	public long At { get; init; }

	public ChatWireLine(long Id, bool Mine, string Body, long At)
	{
		this.Id = Id;
		this.Mine = Mine;
		this.Body = Body;
		this.At = At;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Id = ");
		builder.Append(Id.ToString());
		builder.Append(", Mine = ");
		builder.Append(Mine.ToString());
		builder.Append(", Body = ");
		builder.Append((object?)Body);
		builder.Append(", At = ");
		builder.Append(At.ToString());
		return true;
	}

	[CompilerGenerated]
	private ChatWireLine(ChatWireLine original)
	{
		Id = original.Id;
		Mine = original.Mine;
		Body = original.Body;
		At = original.At;
	}

	[CompilerGenerated]
	public void Deconstruct(out long Id, out bool Mine, out string Body, out long At)
	{
		Id = this.Id;
		Mine = this.Mine;
		Body = this.Body;
		At = this.At;
	}

	static ChatWireLine()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Server;

internal sealed record ChatPollReply
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Server.ChatPollReply).TypeHandle);
		}
	}

	public ChatWireLine[] Messages { get; init; }

	public bool Closed { get; init; }

	public ChatPollReply(ChatWireLine[] Messages, bool Closed)
	{
		this.Messages = Messages;
		this.Closed = Closed;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatPollReply");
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
		builder.Append("Messages = ");
		builder.Append(Messages);
		builder.Append(", Closed = ");
		builder.Append(Closed.ToString());
		return true;
	}

	[CompilerGenerated]
	private ChatPollReply(ChatPollReply original)
	{
		Messages = original.Messages;
		Closed = original.Closed;
	}

	[CompilerGenerated]
	public void Deconstruct(out ChatWireLine[] Messages, out bool Closed)
	{
		Messages = this.Messages;
		Closed = this.Closed;
	}

	static ChatPollReply()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

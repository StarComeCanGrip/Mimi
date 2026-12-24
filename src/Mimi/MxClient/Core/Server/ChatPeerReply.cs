using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Server;

internal sealed record ChatPeerReply
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Server.ChatPeerReply).TypeHandle);
		}
	}

	public bool Found { get; init; }

	public bool Online { get; init; }

	public string? Nickname { get; init; }

	public string MaskedQq { get; init; }

	public ChatPeerReply(bool Found, bool Online, string? Nickname, string MaskedQq)
	{
		this.Found = Found;
		this.Online = Online;
		this.Nickname = Nickname;
		this.MaskedQq = MaskedQq;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatPeerReply");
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
		builder.Append("Found = ");
		builder.Append(Found.ToString());
		builder.Append(", Online = ");
		builder.Append(Online.ToString());
		builder.Append(", Nickname = ");
		builder.Append((object?)Nickname);
		builder.Append(", MaskedQq = ");
		builder.Append((object?)MaskedQq);
		return true;
	}

	[CompilerGenerated]
	private ChatPeerReply(ChatPeerReply original)
	{
		Found = original.Found;
		Online = original.Online;
		Nickname = original.Nickname;
		MaskedQq = original.MaskedQq;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Found, out bool Online, out string? Nickname, out string MaskedQq)
	{
		Found = this.Found;
		Online = this.Online;
		Nickname = this.Nickname;
		MaskedQq = this.MaskedQq;
	}

	static ChatPeerReply()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

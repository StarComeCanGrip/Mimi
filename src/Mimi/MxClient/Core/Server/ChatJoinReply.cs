using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Server;

internal sealed record ChatJoinReply
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Server.ChatJoinReply).TypeHandle);
		}
	}

	public long RoomId { get; init; }

	public string? PeerNickname { get; init; }

	public bool PeerOnline { get; init; }

	public long ExpiresAt { get; init; }

	public int MaxChars { get; init; }

	public int PerMinute { get; init; }

	public string MaskedQq { get; init; }

	public ChatJoinReply(long RoomId, string? PeerNickname, bool PeerOnline, long ExpiresAt, int MaxChars, int PerMinute, string MaskedQq)
	{
		this.RoomId = RoomId;
		this.PeerNickname = PeerNickname;
		this.PeerOnline = PeerOnline;
		this.ExpiresAt = ExpiresAt;
		this.MaxChars = MaxChars;
		this.PerMinute = PerMinute;
		this.MaskedQq = MaskedQq;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatJoinReply");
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
		builder.Append("RoomId = ");
		builder.Append(RoomId.ToString());
		builder.Append(", PeerNickname = ");
		builder.Append((object?)PeerNickname);
		builder.Append(", PeerOnline = ");
		builder.Append(PeerOnline.ToString());
		builder.Append(", ExpiresAt = ");
		builder.Append(ExpiresAt.ToString());
		builder.Append(", MaxChars = ");
		builder.Append(MaxChars.ToString());
		builder.Append(", PerMinute = ");
		builder.Append(PerMinute.ToString());
		builder.Append(", MaskedQq = ");
		builder.Append((object?)MaskedQq);
		return true;
	}

	[CompilerGenerated]
	private ChatJoinReply(ChatJoinReply original)
	{
		RoomId = original.RoomId;
		PeerNickname = original.PeerNickname;
		PeerOnline = original.PeerOnline;
		ExpiresAt = original.ExpiresAt;
		MaxChars = original.MaxChars;
		PerMinute = original.PerMinute;
		MaskedQq = original.MaskedQq;
	}

	[CompilerGenerated]
	public void Deconstruct(out long RoomId, out string? PeerNickname, out bool PeerOnline, out long ExpiresAt, out int MaxChars, out int PerMinute, out string MaskedQq)
	{
		RoomId = this.RoomId;
		PeerNickname = this.PeerNickname;
		PeerOnline = this.PeerOnline;
		ExpiresAt = this.ExpiresAt;
		MaxChars = this.MaxChars;
		PerMinute = this.PerMinute;
		MaskedQq = this.MaskedQq;
	}

	static ChatJoinReply()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

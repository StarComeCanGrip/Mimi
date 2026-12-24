using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveFlashFrame
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveFlashFrame).TypeHandle);
		}
	}

	public uint Command { get; init; }

	public string BodyHex { get; init; }

	public uint? Round { get; init; }

	public ArchiveFlashFrame(uint Command, string BodyHex, uint? Round = null)
	{
		this.Command = Command;
		this.BodyHex = BodyHex;
		this.Round = Round;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Command = ");
		builder.Append(Command.ToString());
		builder.Append(", BodyHex = ");
		builder.Append((object?)BodyHex);
		builder.Append(", Round = ");
		builder.Append(Round.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveFlashFrame(ArchiveFlashFrame original)
	{
		Command = original.Command;
		BodyHex = original.BodyHex;
		Round = original.Round;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Command, out string BodyHex, out uint? Round)
	{
		Command = this.Command;
		BodyHex = this.BodyHex;
		Round = this.Round;
	}

	static ArchiveFlashFrame()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

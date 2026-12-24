using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Server;

internal sealed record RankWriteReceipt
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Server.RankWriteReceipt).TypeHandle);
		}
	}

	public int? LadderWritten { get; init; }

	public int? ElementWritten { get; init; }

	public RankWriteReceipt(int? LadderWritten, int? ElementWritten)
	{
		this.LadderWritten = LadderWritten;
		this.ElementWritten = ElementWritten;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RankWriteReceipt");
		stringBuilder.Append(" { ");
		if (!PrintMembers(stringBuilder))
		{
		}
		else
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
		builder.Append("LadderWritten = ");
		builder.Append(LadderWritten.ToString());
		builder.Append(", ElementWritten = ");
		builder.Append(ElementWritten.ToString());
		return true;
	}

	[CompilerGenerated]
	private RankWriteReceipt(RankWriteReceipt original)
	{
		LadderWritten = original.LadderWritten;
		ElementWritten = original.ElementWritten;
	}

	[CompilerGenerated]
	public void Deconstruct(out int? LadderWritten, out int? ElementWritten)
	{
		LadderWritten = this.LadderWritten;
		ElementWritten = this.ElementWritten;
	}

	static RankWriteReceipt()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

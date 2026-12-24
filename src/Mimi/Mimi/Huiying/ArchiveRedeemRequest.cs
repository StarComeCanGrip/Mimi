using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveRedeemRequest
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveRedeemRequest).TypeHandle);
		}
	}

	public string Code { get; init; }

	public ArchiveRedeemRequest(string Code)
	{
		this.Code = Code;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchiveRedeemRequest");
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
		builder.Append("Code = ");
		builder.Append((object?)Code);
		return true;
	}

	[CompilerGenerated]
	private ArchiveRedeemRequest(ArchiveRedeemRequest original)
	{
		Code = original.Code;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Code)
	{
		Code = this.Code;
	}

	static ArchiveRedeemRequest()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

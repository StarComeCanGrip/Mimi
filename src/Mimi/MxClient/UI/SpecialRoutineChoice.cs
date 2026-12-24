using System;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Pet.Recovered;

namespace MxClient.UI;

internal sealed record SpecialRoutineChoice
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(SpecialRoutineChoice);
		}
	}

	public SpecialRoutineKind Kind { get; init; }

	public uint CatchTime { get; init; }

	public SpecialRoutineChoice(SpecialRoutineKind Kind, uint CatchTime)
	{
		this.Kind = Kind;
		this.CatchTime = CatchTime;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SpecialRoutineChoice");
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
		builder.Append("Kind = ");
		builder.Append(Kind.ToString());
		builder.Append(", CatchTime = ");
		builder.Append(CatchTime.ToString());
		return true;
	}

	[CompilerGenerated]
	private SpecialRoutineChoice(SpecialRoutineChoice original)
	{
		Kind = original.Kind;
		CatchTime = original.CatchTime;
	}

	[CompilerGenerated]
	public void Deconstruct(out SpecialRoutineKind Kind, out uint CatchTime)
	{
		Kind = this.Kind;
		CatchTime = this.CatchTime;
	}

	static SpecialRoutineChoice()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

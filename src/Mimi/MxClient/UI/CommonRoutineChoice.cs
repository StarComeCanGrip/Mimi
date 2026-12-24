using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.UI;

internal sealed record CommonRoutineChoice
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CommonRoutineChoice);
		}
	}

	public int Species { get; init; }

	public uint CatchTime { get; init; }

	public ushort Skill { get; init; }

	public int Count { get; init; }

	public bool CancelBloodline { get; init; }

	public CommonRoutineChoice(int Species, uint CatchTime, ushort Skill, int Count, bool CancelBloodline)
	{
		this.Species = Species;
		this.CatchTime = CatchTime;
		this.Skill = Skill;
		this.Count = Count;
		this.CancelBloodline = CancelBloodline;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Species = ");
		builder.Append(Species.ToString());
		builder.Append(", CatchTime = ");
		builder.Append(CatchTime.ToString());
		builder.Append(", Skill = ");
		builder.Append(Skill.ToString());
		builder.Append(", Count = ");
		builder.Append(Count.ToString());
		builder.Append(", CancelBloodline = ");
		builder.Append(CancelBloodline.ToString());
		return true;
	}

	[CompilerGenerated]
	private CommonRoutineChoice(CommonRoutineChoice original)
	{
		Species = original.Species;
		CatchTime = original.CatchTime;
		Skill = original.Skill;
		Count = original.Count;
		CancelBloodline = original.CancelBloodline;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Species, out uint CatchTime, out ushort Skill, out int Count, out bool CancelBloodline)
	{
		Species = this.Species;
		CatchTime = this.CatchTime;
		Skill = this.Skill;
		Count = this.Count;
		CancelBloodline = this.CancelBloodline;
	}

	static CommonRoutineChoice()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

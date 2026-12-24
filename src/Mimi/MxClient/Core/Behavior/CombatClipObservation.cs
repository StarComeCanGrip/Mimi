using System;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

internal sealed record CombatClipObservation
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CombatClipObservation);
		}
	}

	public int Index { get; init; }

	public int Label { get; init; }

	public int Frame { get; init; }

	public int TotalFrames { get; init; }

	public int Playing { get; init; }

	public CombatClipObservation(int Index, int Label, int Frame, int TotalFrames, int Playing)
	{
		this.Index = Index;
		this.Label = Label;
		this.Frame = Frame;
		this.TotalFrames = TotalFrames;
		this.Playing = Playing;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Index = ");
		builder.Append(Index.ToString());
		builder.Append(", Label = ");
		builder.Append(Label.ToString());
		builder.Append(", Frame = ");
		builder.Append(Frame.ToString());
		builder.Append(", TotalFrames = ");
		builder.Append(TotalFrames.ToString());
		builder.Append(", Playing = ");
		builder.Append(Playing.ToString());
		return true;
	}

	[CompilerGenerated]
	private CombatClipObservation(CombatClipObservation original)
	{
		Index = original.Index;
		Label = original.Label;
		Frame = original.Frame;
		TotalFrames = original.TotalFrames;
		Playing = original.Playing;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Index, out int Label, out int Frame, out int TotalFrames, out int Playing)
	{
		Index = this.Index;
		Label = this.Label;
		Frame = this.Frame;
		TotalFrames = this.TotalFrames;
		Playing = this.Playing;
	}

	static CombatClipObservation()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

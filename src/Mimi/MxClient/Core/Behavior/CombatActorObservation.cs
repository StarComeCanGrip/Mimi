using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Behavior;

internal sealed record CombatActorObservation
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Behavior.CombatActorObservation).TypeHandle);
		}
	}

	public int Attached { get; init; }

	public int Label { get; init; }

	public int Frame { get; init; }

	public int TotalFrames { get; init; }

	public int Playing { get; init; }

	public int ScannedChildren { get; init; }

	public int CapturedClips { get; init; }

	public CombatClipObservation[] Clips { get; init; }

	public CombatActorObservation(int Attached, int Label, int Frame, int TotalFrames, int Playing, int ScannedChildren, int CapturedClips, CombatClipObservation[] Clips)
	{
		this.Attached = Attached;
		this.Label = Label;
		this.Frame = Frame;
		this.TotalFrames = TotalFrames;
		this.Playing = Playing;
		this.ScannedChildren = ScannedChildren;
		this.CapturedClips = CapturedClips;
		this.Clips = Clips;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CombatActorObservation");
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
		builder.Append("Attached = ");
		builder.Append(Attached.ToString());
		builder.Append(", Label = ");
		builder.Append(Label.ToString());
		builder.Append(", Frame = ");
		builder.Append(Frame.ToString());
		builder.Append(", TotalFrames = ");
		builder.Append(TotalFrames.ToString());
		builder.Append(", Playing = ");
		builder.Append(Playing.ToString());
		builder.Append(", ScannedChildren = ");
		builder.Append(ScannedChildren.ToString());
		builder.Append(", CapturedClips = ");
		builder.Append(CapturedClips.ToString());
		builder.Append(", Clips = ");
		builder.Append(Clips);
		return true;
	}

	[CompilerGenerated]
	private CombatActorObservation(CombatActorObservation original)
	{
		Attached = original.Attached;
		Label = original.Label;
		Frame = original.Frame;
		TotalFrames = original.TotalFrames;
		Playing = original.Playing;
		ScannedChildren = original.ScannedChildren;
		CapturedClips = original.CapturedClips;
		Clips = original.Clips;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Attached, out int Label, out int Frame, out int TotalFrames, out int Playing, out int ScannedChildren, out int CapturedClips, out CombatClipObservation[] Clips)
	{
		Attached = this.Attached;
		Label = this.Label;
		Frame = this.Frame;
		TotalFrames = this.TotalFrames;
		Playing = this.Playing;
		ScannedChildren = this.ScannedChildren;
		CapturedClips = this.CapturedClips;
		Clips = this.Clips;
	}

	static CombatActorObservation()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

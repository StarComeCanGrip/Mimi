using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Licensing;

public sealed class ClockObservation : IEquatable<ClockObservation>
{

	[CompilerGenerated]
	private Type Nos0g4Lfs1
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Licensing.ClockObservation).TypeHandle);
		}
	}

	public ClockVerdict Verdict { get; init; }

	public ClockState State { get; init; }

	public string Detail { get; init; }

	public long EffectiveNowUnix { get; init; }

	public long SkewSeconds { get; init; }

	public ClockObservation(ClockVerdict Verdict, ClockState State, string Detail, long EffectiveNowUnix, long SkewSeconds)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Verdict = Verdict;
		this.State = State;
		this.Detail = Detail;
		this.EffectiveNowUnix = EffectiveNowUnix;
		this.SkewSeconds = SkewSeconds;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClockObservation");
		stringBuilder.Append(" { ");
		if (Ng506imOOX(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Ng506imOOX(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Verdict = ");
		P_0.Append(Verdict.ToString());
		P_0.Append(", State = ");
		P_0.Append(State);
		P_0.Append(", Detail = ");
		P_0.Append((object?)Detail);
		P_0.Append(", EffectiveNowUnix = ");
		P_0.Append(EffectiveNowUnix.ToString());
		P_0.Append(", SkewSeconds = ");
		P_0.Append(SkewSeconds.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ClockObservation? left, ClockObservation? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ClockObservation? left, ClockObservation? right)
	{
		if ((object)left == right)
		{
			return true;
		}
		return left?.Equals(right) ?? false;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<Type>.Default.GetHashCode(Nos0g4Lfs1) * -1521134295 + EqualityComparer<ClockVerdict>.Default.GetHashCode(this.Verdict)) * -1521134295 + EqualityComparer<ClockState>.Default.GetHashCode(this.State)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Detail)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.EffectiveNowUnix)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.SkewSeconds);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ClockObservation);
	}

	[CompilerGenerated]
	public bool Equals(ClockObservation? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && Nos0g4Lfs1 == other.Nos0g4Lfs1 && EqualityComparer<ClockVerdict>.Default.Equals(this.Verdict, other.Verdict) && EqualityComparer<ClockState>.Default.Equals(this.State, other.State) && EqualityComparer<string>.Default.Equals(this.Detail, other.Detail))
			{
				if (EqualityComparer<long>.Default.Equals(this.EffectiveNowUnix, other.EffectiveNowUnix))
				{
					return EqualityComparer<long>.Default.Equals(this.SkewSeconds, other.SkewSeconds);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ClockObservation(ClockObservation original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Verdict = original.Verdict;
		this.State = original.State;
		this.Detail = original.Detail;
		this.EffectiveNowUnix = original.EffectiveNowUnix;
		this.SkewSeconds = original.SkewSeconds;
	}

	[CompilerGenerated]
	public void Deconstruct(out ClockVerdict Verdict, out ClockState State, out string Detail, out long EffectiveNowUnix, out long SkewSeconds)
	{
		Verdict = this.Verdict;
		State = this.State;
		Detail = this.Detail;
		EffectiveNowUnix = this.EffectiveNowUnix;
		SkewSeconds = this.SkewSeconds;
	}

	static ClockObservation()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}

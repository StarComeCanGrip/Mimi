using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public sealed record UiWorkSample
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(UiWorkSample);
		}
	}

	public UiWorkKind Kind { get; init; }

	public long Calls { get; init; }

	public double TotalMs { get; init; }

	public double PeakMs { get; init; }

	public long SlowCalls { get; init; }

	public UiWorkSample(UiWorkKind Kind, long Calls, double TotalMs, double PeakMs, long SlowCalls)
	{
		this.Kind = Kind;
		this.Calls = Calls;
		this.TotalMs = TotalMs;
		this.PeakMs = PeakMs;
		this.SlowCalls = SlowCalls;
	}

	public UiWorkSample Normalize()
	{
		return this with
		{
			Calls = Math.Max(0L, Calls),
			SlowCalls = Math.Clamp(SlowCalls, 0L, Math.Max(0L, Calls)),
			TotalMs = (double.IsFinite(TotalMs) ? Math.Max(0.0, TotalMs) : 0.0),
			PeakMs = (double.IsFinite(PeakMs) ? Math.Max(0.0, PeakMs) : 0.0)
		};
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UiWorkSample");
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
		builder.Append(", Calls = ");
		builder.Append(Calls.ToString());
		builder.Append(", TotalMs = ");
		builder.Append(TotalMs.ToString());
		builder.Append(", PeakMs = ");
		builder.Append(PeakMs.ToString());
		builder.Append(", SlowCalls = ");
		builder.Append(SlowCalls.ToString());
		return true;
	}

	[CompilerGenerated]
	private UiWorkSample(UiWorkSample original)
	{
		Kind = original.Kind;
		Calls = original.Calls;
		TotalMs = original.TotalMs;
		PeakMs = original.PeakMs;
		SlowCalls = original.SlowCalls;
	}

	[CompilerGenerated]
	public void Deconstruct(out UiWorkKind Kind, out long Calls, out double TotalMs, out double PeakMs, out long SlowCalls)
	{
		Kind = this.Kind;
		Calls = this.Calls;
		TotalMs = this.TotalMs;
		PeakMs = this.PeakMs;
		SlowCalls = this.SlowCalls;
	}

	static UiWorkSample()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

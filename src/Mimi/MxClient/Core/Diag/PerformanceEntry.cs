using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Diag;

internal sealed record PerformanceEntry
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Diag.PerformanceEntry).TypeHandle);
		}
	}

	public long ElapsedMs { get; init; }

	public long ProcessSampleDelayMs { get; init; }

	public PerformanceSample Sample { get; init; }

	public ProcessPerformanceSample? Process { get; init; }

	public PerformanceEntry(long ElapsedMs, long ProcessSampleDelayMs, PerformanceSample Sample, ProcessPerformanceSample? Process)
	{
		this.ElapsedMs = ElapsedMs;
		this.ProcessSampleDelayMs = ProcessSampleDelayMs;
		this.Sample = Sample;
		this.Process = Process;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PerformanceEntry");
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
		builder.Append("ElapsedMs = ");
		builder.Append(ElapsedMs.ToString());
		builder.Append(", ProcessSampleDelayMs = ");
		builder.Append(ProcessSampleDelayMs.ToString());
		builder.Append(", Sample = ");
		builder.Append(Sample);
		builder.Append(", Process = ");
		builder.Append(Process);
		return true;
	}

	[CompilerGenerated]
	private PerformanceEntry(PerformanceEntry original)
	{
		ElapsedMs = original.ElapsedMs;
		ProcessSampleDelayMs = original.ProcessSampleDelayMs;
		Sample = original.Sample;
		Process = original.Process;
	}

	[CompilerGenerated]
	public void Deconstruct(out long ElapsedMs, out long ProcessSampleDelayMs, out PerformanceSample Sample, out ProcessPerformanceSample? Process)
	{
		ElapsedMs = this.ElapsedMs;
		ProcessSampleDelayMs = this.ProcessSampleDelayMs;
		Sample = this.Sample;
		Process = this.Process;
	}

	static PerformanceEntry()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

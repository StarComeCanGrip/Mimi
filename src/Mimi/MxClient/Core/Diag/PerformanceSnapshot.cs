using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Diag;

internal sealed record PerformanceSnapshot
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Diag.PerformanceSnapshot).TypeHandle);
		}
	}

	public PerformanceHeader Header { get; init; }

	public PerformanceEntry[] Samples { get; init; }

	public PerformanceSnapshot(PerformanceHeader Header, PerformanceEntry[] Samples)
	{
		this.Header = Header;
		this.Samples = Samples;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Header = ");
		builder.Append(Header);
		builder.Append(", Samples = ");
		builder.Append(Samples);
		return true;
	}

	[CompilerGenerated]
	private PerformanceSnapshot(PerformanceSnapshot original)
	{
		Header = original.Header;
		Samples = original.Samples;
	}

	[CompilerGenerated]
	public void Deconstruct(out PerformanceHeader Header, out PerformanceEntry[] Samples)
	{
		Header = this.Header;
		Samples = this.Samples;
	}

	static PerformanceSnapshot()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

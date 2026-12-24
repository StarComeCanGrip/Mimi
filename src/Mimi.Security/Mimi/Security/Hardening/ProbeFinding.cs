using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Hardening;

public sealed record ProbeFinding
{

	public string Probe { get; init; }

	public string Detail { get; init; }

	public bool Suspicious { get; init; }

	public ProbeFinding(string Probe, string Detail, bool Suspicious)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Probe = Probe;
		this.Detail = Detail;
		this.Suspicious = Suspicious;
	}

	[CompilerGenerated]
	private ProbeFinding(ProbeFinding original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Probe = original.Probe;
		this.Detail = original.Detail;
		this.Suspicious = original.Suspicious;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Probe, out string Detail, out bool Suspicious)
	{
		Probe = this.Probe;
		Detail = this.Detail;
		Suspicious = this.Suspicious;
	}

	static ProbeFinding()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}


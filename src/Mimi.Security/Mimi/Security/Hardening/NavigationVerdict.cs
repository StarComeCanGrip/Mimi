using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Hardening;

public sealed record NavigationVerdict
{

	public bool Allow { get; init; }

	public string Reason { get; init; }

	public NavigationVerdict(bool Allow, string Reason)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Allow = Allow;
		this.Reason = Reason;
	}

	[CompilerGenerated]
	private NavigationVerdict(NavigationVerdict original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Allow = original.Allow;
		this.Reason = original.Reason;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Allow, out string Reason)
	{
		Allow = this.Allow;
		Reason = this.Reason;
	}

	static NavigationVerdict()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}


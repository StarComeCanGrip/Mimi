using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Integrity;

public sealed record ScriptEntry
{

	public string Path { get; init; }

	public string Hmac { get; init; }

	public long Size { get; init; }

	public ScriptEntry(string Path, string Hmac, long Size)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Path = Path;
		this.Hmac = Hmac;
		this.Size = Size;
	}

	[CompilerGenerated]
	private ScriptEntry(ScriptEntry original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Path = original.Path;
		this.Hmac = original.Hmac;
		this.Size = original.Size;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Path, out string Hmac, out long Size)
	{
		Path = this.Path;
		Hmac = this.Hmac;
		Size = this.Size;
	}

	static ScriptEntry()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}


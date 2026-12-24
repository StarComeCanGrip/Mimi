using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Integrity;

public sealed record IntegrityFile
{

	public string Path { get; init; }

	public string Sha256 { get; init; }

	public long Size { get; init; }

	public bool Critical { get; init; }

	public IntegrityFile(string Path, string Sha256, long Size, bool Critical)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Path = Path;
		this.Sha256 = Sha256;
		this.Size = Size;
		this.Critical = Critical;
	}

	[CompilerGenerated]
	private IntegrityFile(IntegrityFile original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Path = original.Path;
		this.Sha256 = original.Sha256;
		this.Size = original.Size;
		this.Critical = original.Critical;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Path, out string Sha256, out long Size, out bool Critical)
	{
		Path = this.Path;
		Sha256 = this.Sha256;
		Size = this.Size;
		Critical = this.Critical;
	}

	static IntegrityFile()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}


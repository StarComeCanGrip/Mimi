using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Modules;

public sealed record ModuleEntry
{

	public string Id { get; init; }

	public string Version { get; init; }

	public string Sha256 { get; init; }

	public long Size { get; init; }

	public string MinClient { get; init; }

	public ModuleEntry(string Id, string Version, string Sha256, long Size, string MinClient)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Id = Id;
		this.Version = Version;
		this.Sha256 = Sha256;
		this.Size = Size;
		this.MinClient = MinClient;
	}

	[CompilerGenerated]
	private ModuleEntry(ModuleEntry original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Id = original.Id;
		this.Version = original.Version;
		this.Sha256 = original.Sha256;
		this.Size = original.Size;
		this.MinClient = original.MinClient;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Id, out string Version, out string Sha256, out long Size, out string MinClient)
	{
		Id = this.Id;
		Version = this.Version;
		Sha256 = this.Sha256;
		Size = this.Size;
		MinClient = this.MinClient;
	}

	static ModuleEntry()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}


using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Security.Deobfuscation;

using Mimi.Security.Diagnostics;
using Mimi.Security.Editions;

namespace Mimi.Security.Modules;

public sealed class ModuleLoaderOptions
{

	public Edition Edition { get; init; }

	public string? CatalogPublicKeyB64 { get; init; }

	public string? GrantPublicKeyB64 { get; init; }

	public string? PublicKeyB64 { get; init; }

	public string ClientVersion { get; init; }

	public IReadOnlyCollection<string> AllowedModuleIds { get; init; }

	public byte[]? ContentKey { get; init; }

	public ModuleTrustStore? TrustStore { get; init; }

	public SecurityLog? Log { get; init; }

	public ModuleLoaderOptions()
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.ClientVersion = "0.0.0";
		this.AllowedModuleIds = Array.Empty<string>();
	}

	static ModuleLoaderOptions()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using Mimi.Security.Deobfuscation;
using Mimi.Security.Licensing;

namespace Mimi.Security.Editions;

public static class EditionPolicy
{
	public const string ProFeature = "pro";

	public const string StandardModulePrefix = "tj.std.";

	public const string ProModulePrefix = "tj.pro.";

	public static Edition Parse(string? value)
	{
		if (!string.Equals(value, "pro", StringComparison.OrdinalIgnoreCase))
		{
			return Edition.Standard;
		}
		return Edition.Pro;
	}

	public static string ToWire(Edition edition)
	{
		if (edition != Edition.Pro)
		{
			return "standard";
		}
		return "pro";
	}

	public static bool IsModuleAllowed(Edition binaryEdition, string moduleId, IReadOnlyList<string>? features)
	{
		ArgumentNullException.ThrowIfNull(moduleId, "moduleId");
		if (!moduleId.StartsWith("tj.pro.", StringComparison.OrdinalIgnoreCase) && !moduleId.Equals("pro", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (binaryEdition != Edition.Pro)
		{
			return false;
		}
		if (features != null)
		{
			return features.Any((string f) => string.Equals(f, "pro", StringComparison.OrdinalIgnoreCase));
		}
		return false;
	}

	public static bool MatchesToken(Edition binaryEdition, TokenClaims? claims)
	{
		if ((object)claims != null)
		{
			return string.Equals(claims.Edition, ToWire(binaryEdition), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool IsUpdateAllowed(Edition binaryEdition, string? packageEdition)
	{
		return string.Equals(packageEdition ?? "", ToWire(binaryEdition), StringComparison.OrdinalIgnoreCase);
	}

	static EditionPolicy()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}

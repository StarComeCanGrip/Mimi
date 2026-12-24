using System;
using Mimi.Security.Deobfuscation;
using Mimi.Security.Integrity;

namespace Mimi.Security.Editions;

public static class ClientVersion
{

	public static bool IsAtLeast(string? current, string? minimum)
	{
		if (string.IsNullOrWhiteSpace(minimum))
		{
			return true;
		}
		if (!ReleaseGuard.TryParse(current, out Version version))
		{
			return false;
		}
		if (!ReleaseGuard.TryParse(minimum, out Version version2))
		{
			return true;
		}
		return version >= version2;
	}

	static ClientVersion()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class CacheLayout
{
	public static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji");

	public static IEnumerable<string> DefaultRoots()
	{
		yield return Path.Combine(Root, "cache");
		yield return Path.Combine(Root, "assets");
		yield return Path.Combine(Path.GetTempPath(), "tianji-cache");
		yield return Path.Combine(Path.GetTempPath(), "mxcache");
	}

	static CacheLayout()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

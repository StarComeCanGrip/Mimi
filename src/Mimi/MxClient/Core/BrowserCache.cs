using System;
using System.Collections.Generic;
using System.IO;

namespace MxClient.Core;

public static class BrowserCache
{
	public static readonly string[] Targets;

	private static readonly string[] ProtectedNames;

	public static bool IsProtected(string path)
	{
		string name = Path.GetFileName(path.TrimEnd('\\', '/')).ToLowerInvariant();
		return Array.IndexOf(ProtectedNames, name) >= 0;
	}

	public static List<string> Plan(string userDataDir)
	{
		var paths = new List<string>();
		foreach (string profile in PNCyvXn9Oho(userDataDir))
		{
			foreach (string target in Targets)
			{
				string path = Path.Combine(profile, target.Replace('/', Path.DirectorySeparatorChar));
				if (!IsProtected(path) && (Directory.Exists(path) || File.Exists(path)))
				{
					paths.Add(path);
				}
			}
		}
		return paths;
	}

	private static IEnumerable<string> PNCyvXn9Oho(string userDataDir)
	{
		yield return Path.Combine(userDataDir, "EBWebView", "Default");
		yield return Path.Combine(userDataDir, "Default");
		yield return userDataDir;
	}

	public static int Clear(string userDataDir, Action<string>? log = null)
	{
		int completed = 0;
		foreach (string path in Plan(userDataDir))
		{
			try
			{
				if (Directory.Exists(path))
				{
					Directory.Delete(path, recursive: true);
				}
				else if (File.Exists(path))
				{
					File.Delete(path);
				}
				completed++;
			}
			catch (Exception ex)
			{
				log?.Invoke(Path.GetFileName(path) + ": " + ex.Message);
			}
		}
		return completed;
	}

	static BrowserCache()
	{
		Targets = new string[15]
		{
			"Cache", "Code Cache", "GPUCache", "ShaderCache", "GrShaderCache", "DawnCache", "DawnGraphiteCache", "DawnWebGPUCache", "Media Cache", "Service Worker/CacheStorage",
			"History", "History-journal", "Visited Links", "Top Sites", "Session Storage"
		};
		ProtectedNames = new string[9] { "cookies", "cookies-journal", "login data", "login data-journal", "local storage", "indexeddb", "web data", "preferences", "network" };
	}
}

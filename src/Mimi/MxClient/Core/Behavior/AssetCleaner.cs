using System.Collections.Generic;
using System.IO;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class AssetCleaner
{

	public static CleanReport Clean(IEnumerable<string> roots)
	{
		List<CacheFile> list = new List<CacheFile>();
		int num2 = 0;
		foreach (string root in roots)
		{
			if (string.IsNullOrWhiteSpace(root) || !Directory.Exists(root))
			{
				continue;
			}
			IEnumerable<string> enumerable;
			try
			{
				enumerable = Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories);
			}
			catch
			{
				continue;
			}
			foreach (string item in enumerable)
			{
				num2++;
				long bytes = 0L;
				try
				{
					bytes = new FileInfo(item).Length;
				}
				catch
				{
				}
				list.Add(new CacheFile(item, bytes));
			}
		}
		CleanPlan cleanPlan = CleanPolicy.Build(list);
		int num3 = 0;
		int num4 = 0;
		long num5 = 0L;
		foreach (CacheFile file in cleanPlan.Files)
		{
			try
			{
				File.Delete(file.Path);
				num3++;
				num5 += file.Bytes;
			}
			catch
			{
				num4++;
			}
		}
		return new CleanReport(num2, num3, num5, num4, cleanPlan.Protected.Count, cleanPlan.ProtectedBytes);
	}

	public static CleanReport CleanDefault()
	{
		return Clean(CacheLayout.DefaultRoots());
	}

	static AssetCleaner()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior;

public static class CleanPolicy
{
	private static readonly string[] hJbHIBtXviN;

	private static readonly string[] cayHIj2KYd3;

	public static bool IsProtected(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return true;
		}
		string text = Path.GetFileName(path).ToLowerInvariant();
		string[] array = cayHIj2KYd3;
		int num = 0;
		string? obj;
		while (true)
		{
			if (num >= array.Length)
			{
				string extension = Path.GetExtension(text);
				array = hJbHIBtXviN;
				foreach (string text2 in array)
				{
					if (extension == text2)
					{
						return true;
					}
				}
				obj = Path.GetDirectoryName(path) ?? "";
				break;
			}
			string text3 = array[num];
			if (text == text3)
			{
				return true;
			}
			num++;
		}
		if (obj.EndsWith("logs", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	public static CleanPlan Build(IEnumerable<CacheFile> candidates)
	{
		CleanPlan cleanPlan = new CleanPlan();
		foreach (CacheFile candidate in candidates)
		{
			if (!string.IsNullOrWhiteSpace(candidate.Path))
			{
				cleanPlan.Add(candidate);
			}
		}
		return cleanPlan;
	}

	public static string FormatBytes(long bytes)
	{
		if (bytes < 1024)
		{
			return bytes + "B";
		}
		if (bytes < 1048576)
		{
			return ((double)bytes / 1024.0).ToString("F1") + "KB";
		}
		if (bytes < 1073741824)
		{
			double num2 = (double)bytes / 1048576.0;
			return num2.ToString("F1") + "MB";
		}
		return ((double)bytes / 1073741824.0).ToString("F2") + "GB";
	}

	public static string Describe(CleanReport r)
	{
		string text = "资源清理完成：删除 " + r.Deleted + " 个文件 / " + FormatBytes(r.Bytes);
		if (r.Protected > 0)
		{
			text = text + "（跳过 " + r.Protected + " 个受保护文件）";
		}
		if (r.Failed > 0)
		{
			text = text + "，" + r.Failed + " 个删除失败";
		}
		else
		{
		}
		if (r.Deleted == 0 && r.Failed == 0)
		{
			text = "没有可清理的资源（账号与卡密不受影响）";
		}
		return text;
	}

	static CleanPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		hJbHIBtXviN = new string[5] { ".config", ".key", ".cer", ".pfx", ".pem" };
		cayHIj2KYd3 = new string[3] { "mxmicroclient.config", "tianji.config", "license.key" };
	}
}

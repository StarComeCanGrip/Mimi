using System;
using System.IO;
using System.Text.Json;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class BlacklistAvoidanceQuota
{
	public const int DefaultDailyLimit = 2;

	public static string FilePath
	{
		get
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji");
			try
			{
				Directory.CreateDirectory(text);
			}
			catch
			{
			}
			return Path.Combine(text, "blacklist_avoid_quota.json");
		}
	}

	public static bool ShouldAllow(string storedDate, int used, string today, int limit = 2)
	{
		if (limit > 0)
		{
			if (!(storedDate != today))
			{
				return used < limit;
			}
			return true;
		}
		return false;
	}

	public static bool TryTake(out int usedAfter, out int limit)
	{
		limit = 2;
		string text = DateTime.Now.ToString("yyyy-MM-dd");
		string text2 = "";
		int num = 0;
		try
		{
			string filePath = FilePath;
			if (File.Exists(filePath))
			{
				JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(filePath));
				if (jsonDocument.RootElement.TryGetProperty("date", out var value))
				{
					text2 = value.GetString() ?? "";
				}
				if (jsonDocument.RootElement.TryGetProperty("used", out var value2) && value2.TryGetInt32(out var value3))
				{
					num = value3;
				}
				if (jsonDocument.RootElement.TryGetProperty("limit", out var value4) && value4.TryGetInt32(out var value5) && value5 > 0)
				{
					limit = value5;
				}
			}
		}
		catch
		{
		}
		if (ShouldAllow(text2, num, text, limit))
		{
			if (text2 != text)
			{
				num = 0;
			}
			usedAfter = num + 1;
			try
			{
				string filePath2 = FilePath;
				string directoryName = Path.GetDirectoryName(filePath2);
				if (!string.IsNullOrEmpty(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.WriteAllText(filePath2, JsonSerializer.Serialize(new
				{
					date = text,
					used = usedAfter,
					limit = limit
				}));
			}
			catch
			{
			}
			return true;
		}
		usedAfter = num;
		return false;
	}

	static BlacklistAvoidanceQuota()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

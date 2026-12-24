using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Diag;

public static class StallReport
{

	public static string Directory
	{
		get
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji", "reports");
			try
			{
				System.IO.Directory.CreateDirectory(text);
			}
			catch
			{
			}
			return text;
		}
	}

	public static string? Record(uint rivalUin, string rivalName, long? sinceReadyMs, string replyHex, string replyText)
	{
		string result;
		try
		{
			DateTime now = DateTime.Now;
			string text = Path.Combine(Directory, $"卡加载_{rivalUin}_{now:yyyyMMdd-HHmmss}.txt");
			string[] contents = new string[8]
			{
				$"时间：{now:yyyy-MM-dd HH:mm:ss}",
				$"对手 uin：{rivalUin}",
				"对手昵称：" + rivalName,
				(sinceReadyMs >= 0) ? $"我方发出加载完成通知后 {sinceReadyMs} 毫秒收到此回执" : "未记录到我方发出加载完成通知的时间",
				"服务端回包：" + replyHex,
				"服务端原文：" + (string.IsNullOrWhiteSpace(replyText) ? "回执未附文字" : replyText),
				"",
				"说明：本场在开局加载阶段收到失败回执，具体原因请结合双方记录核查。"
			};
			File.WriteAllLines(text, contents);
			result = text;
		}
		catch
		{
			result = null;
		}
		return result;
	}

	public static string[] Recent(int count = 20)
	{
		try
		{
			return System.IO.Directory.GetFiles(Directory, "卡加载_*.txt").OrderByDescending(File.GetLastWriteTime).Take(count)
				.ToArray();
		}
		catch
		{
			return Array.Empty<string>();
		}
	}

	public static string LatestSummary()
	{
		int num = 2;
		string[] array = default(string[]);
		string result = default(string);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 991:
					break;
				default:
					try
					{
						return File.ReadAllText(array[0]).Trim();
					}
					catch
					{
						return "";
					}
				case 1:
					if (array.Length == 0)
					{
						return "";
					}
					goto end_IL_0004;
				case 0:
					return result;
				case 2:
					array = Recent(1);
					goto case 1;
				}
				continue;
				end_IL_0004:
				break;
			}
			num = 3;
		}
	}

	public static void OpenDirectory()
	{
		try
		{
			Process.Start(new ProcessStartInfo(Directory)
			{
				UseShellExecute = true
			});
		}
		catch
		{
		}
	}

	public static void OpenFile(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				Process.Start(new ProcessStartInfo(path)
				{
					UseShellExecute = true
				});
			}
		}
		catch
		{
		}
	}

	static StallReport()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

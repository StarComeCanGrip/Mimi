using System;
using System.IO;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class ErrorPolicy
{

	public static string Tag(Exception? e)
	{
		if (e == null)
		{
			return "unknown@-";
		}
		string text = "";
		try
		{
			text = e.TargetSite?.Name ?? "";
		}
		catch
		{
		}
		return e.GetType().Name + "@" + ((text.Length == 0) ? "-" : text);
	}

	public static string OneLine(Exception? e)
	{
		if (e != null)
		{
			return e.GetType().Name + ": " + e.Message;
		}
		return "(null)";
	}

	public static string Format(Exception? e, string where, DateTime now)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('[').Append(now.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append("] ");
		stringBuilder.Append('[').Append(string.IsNullOrWhiteSpace(where) ? "-" : where).Append("] ");
		stringBuilder.Append(OneLine(e)).Append("  (tag=").Append(Tag(e))
			.Append(')');
		string value = e?.StackTrace;
		if (!string.IsNullOrEmpty(value))
		{
			stringBuilder.Append(Environment.NewLine).Append(value);
		}
		return stringBuilder.ToString();
	}

	public static string FileNameFor(DateTime date)
	{
		return "error-" + date.ToString("yyyyMMdd") + ".log";
	}

	public static string PathFor(string dir, DateTime date)
	{
		return Path.Combine(dir, FileNameFor(date));
	}

	public static string StatusFor(Exception? e)
	{
		return "已屏蔽报错：" + OneLine(e);
	}

	static ErrorPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

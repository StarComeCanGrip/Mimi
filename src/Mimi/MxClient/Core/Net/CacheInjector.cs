using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net;

public static class CacheInjector
{
	private static readonly object NNHggigxUIN;

	[CompilerGenerated]
	private static int vaxggFBqFee;

	[CompilerGenerated]
	private static int d8bgg7CN9yA;

	[CompilerGenerated]
	private static string w7wggnjY4QQ;

	public static int Committed
	{
		[CompilerGenerated]
		get
		{
			return vaxggFBqFee;
		}
		[CompilerGenerated]
		private set
		{
			vaxggFBqFee = value;
		}
	}

	public static int Failed
	{
		[CompilerGenerated]
		get
		{
			return d8bgg7CN9yA;
		}
		[CompilerGenerated]
		private set
		{
			d8bgg7CN9yA = value;
		}
	}

	public static string LastError
	{
		[CompilerGenerated]
		get
		{
			return w7wggnjY4QQ;
		}
		[CompilerGenerated]
		private set
		{
			w7wggnjY4QQ = value;
		}
	}

	[DllImport("wininet.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateUrlCacheEntryW", SetLastError = true)]
	private static extern bool GpHgg5DBe1j(string P_0, int P_1, string? ext, StringBuilder P_3, int P_4);

	[DllImport("wininet.dll", CharSet = CharSet.Unicode, EntryPoint = "CommitUrlCacheEntryW", SetLastError = true)]
	private static extern bool jVDggLOBpWl(string url, string local, long P_2, long P_3, int P_4, string? P_5, int P_6, string? P_7, string? P_8);

	[DllImport("wininet.dll", CharSet = CharSet.Unicode, EntryPoint = "DeleteUrlCacheEntryW", SetLastError = true)]
	private static extern bool kskgg8Yge4p(string P_0);

	[DllImport("wininet.dll", EntryPoint = "InternetSetOptionW", SetLastError = true)]
	private static extern bool If8ggODuqWy(nint P_0, int P_1, nint P_2, int P_3);

	public static void EndBrowserSession()
	{
		try
		{
			If8ggODuqWy(IntPtr.Zero, 42, IntPtr.Zero, 0);
		}
		catch
		{
		}
	}

	public static bool Commit(string url, byte[] body, string ext, string contentType, int days = 365)
	{
		lock (NNHggigxUIN)
		{
			try
			{
				if (GuideResourcePolicy.IsSharedGuideUrl(url))
				{
					return VkmggJM5Dfa("shared guide cache write refused", url, 0);
				}
				kskgg8Yge4p(url);
				StringBuilder stringBuilder = new StringBuilder(2048);
				if (!GpHgg5DBe1j(url, body.Length, ext, stringBuilder, 0))
				{
					return VkmggJM5Dfa("CreateUrlCacheEntry", url, Marshal.GetLastWin32Error());
				}
				string text = stringBuilder.ToString();
				File.WriteAllBytes(text, body);
				string text2 = $"HTTP/1.1 200 OK\r\nContent-Type: {contentType}\r\nContent-Length: {body.Length}\r\n\r\n";
				long num2 = DateTime.UtcNow.AddDays(days).ToFileTimeUtc();
				long num3 = DateTime.UtcNow.ToFileTimeUtc();
				if (!jVDggLOBpWl(url, text, num2, num3, 1, text2, text2.Length, ext, null))
				{
					return VkmggJM5Dfa("CommitUrlCacheEntry", url, Marshal.GetLastWin32Error());
				}
				Committed++;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
				defaultInterpolatedStringHandler.AppendLiteral("ok ");
				defaultInterpolatedStringHandler.AppendFormatted(body.Length);
				defaultInterpolatedStringHandler.AppendLiteral("B ");
				defaultInterpolatedStringHandler.AppendFormatted(url);
				vGlggdc13Xh(defaultInterpolatedStringHandler.ToStringAndClear());
				return true;
			}
			catch (Exception ex)
			{
				Failed++;
				LastError = ex.Message;
				vGlggdc13Xh("ex " + ex.Message + " " + url);
				return false;
			}
		}
	}

	public static void Delete(string url)
	{
		lock (NNHggigxUIN)
		{
			try
			{
				kskgg8Yge4p(url);
			}
			catch
			{
			}
		}
	}

	internal static CacheDeleteResult L28ggDoRUiA(string P_0, Func<(bool, string)> check)
	{
		lock (NNHggigxUIN)
		{
			try
			{
				(bool, string) tuple = check();
				if (tuple.Item2.Length != 0)
				{
					return new CacheDeleteResult(Success: false, Removed: false, tuple.Item2);
				}
				return tuple.Item1 ? TryDelete(P_0) : new CacheDeleteResult(Success: true, Removed: false, "");
			}
			catch (Exception ex)
			{
				return new CacheDeleteResult(Success: false, Removed: false, ex.Message);
			}
		}
	}

	public static CacheDeleteResult TryDelete(string url)
	{
		lock (NNHggigxUIN)
		{
			try
			{
				if (!kskgg8Yge4p(url))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					return (lastWin32Error == 2) ? new CacheDeleteResult(Success: true, Removed: false, "") : new CacheDeleteResult(Success: false, Removed: false, $"删除缓存失败 err={lastWin32Error} ({new Win32Exception(lastWin32Error).Message})");
				}
				return new CacheDeleteResult(Success: true, Removed: true, "");
			}
			catch (Exception ex)
			{
				return new CacheDeleteResult(Success: false, Removed: false, ex.Message);
			}
		}
	}

	private static bool VkmggJM5Dfa(string P_0, string P_1, int P_2)
	{
		Failed++;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		defaultInterpolatedStringHandler.AppendLiteral(" err=");
		defaultInterpolatedStringHandler.AppendFormatted(P_2);
		LastError = defaultInterpolatedStringHandler.ToStringAndClear();
		vGlggdc13Xh($"{P_0} fail err={P_2} ({new Win32Exception(P_2).Message}) {P_1}");
		return false;
	}

	private static void vGlggdc13Xh(string P_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_cache.log"), $"{DateTime.Now:HH:mm:ss.fff} {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	static CacheInjector()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		NNHggigxUIN = new object();
		w7wggnjY4QQ = "";
	}
}

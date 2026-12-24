using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Net;

public static class CacheProbe
{
	[StructLayout(LayoutKind.Sequential)]
	private struct NativeFileTime
	{
		public uint hke0Q6qZDvf;

		public uint hx70QoAobPW;

		[SpecialName]
		public long UaB0QP0yMkm()
		{
			return (long)(((ulong)hx70QoAobPW << 32) | hke0Q6qZDvf);
		}

		static NativeFileTime()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct InternetCacheEntryInfo
	{
		public int rav0QSSFP16;

		public nint WSL0QxvLwmX;

		public nint H7w0QcD3Jpc;

		public int Qr40QrmBQde;

		public int N0k0Q5n4xCh;

		public int nES0QLvhU8h;

		public int lrm0Q8vxLaJ;

		public int pG70QOQnNc4;

		public NativeFileTime uCQ0QDt7kCj;

		public NativeFileTime npv0QJdenfJ;

		public NativeFileTime GHh0Qd2ht3h;

		public NativeFileTime CMG0QYrCkui;

		public nint oHA0Q4gNtQm;

		public int WXi0QeRwTkr;

		public nint djU0Qi0xwZG;

		public int kGq0QFAR4JT;
	}

	public static long NeverSentinel => DateTime.MaxValue.ToFileTimeUtc();

	public static long FreshTtlTicks => 25920000000000L;

	public static long MaxTtlTicks => 3153600000000000L;

	public static long NowFileTime => DateTime.UtcNow.ToFileTimeUtc();

	[DllImport("wininet.dll", CharSet = CharSet.Unicode, EntryPoint = "GetUrlCacheEntryInfoW", SetLastError = true)]
	private static extern bool SmnggCtUbcN(string P_0, nint P_1, ref int P_2);

	[DllImport("wininet.dll", CharSet = CharSet.Unicode, EntryPoint = "FindFirstUrlCacheEntryW", SetLastError = true)]
	private static extern nint xGrgghjN0PW(string? P_0, nint P_1, ref int P_2);

	[DllImport("wininet.dll", CharSet = CharSet.Unicode, EntryPoint = "FindNextUrlCacheEntryW", SetLastError = true)]
	private static extern bool IqTggXR48h7(nint P_0, nint P_1, ref int P_2);

	[DllImport("wininet.dll", EntryPoint = "FindCloseUrlCache", SetLastError = true)]
	private static extern bool KxmggRCKiI9(nint P_0);

	public static CacheEntry Query(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return default(CacheEntry);
		}
		int num2 = 32768;
		nint num3 = Marshal.AllocHGlobal(num2);
		CacheEntry cacheEntry;
		try
		{
			if (SmnggCtUbcN(url, num3, ref num2))
			{
				goto IL_0042;
			}
			if (Marshal.GetLastWin32Error() == 122)
			{
				num3 = Marshal.ReAllocHGlobal(num3, num2);
				if (SmnggCtUbcN(url, num3, ref num2))
				{
					goto IL_0042;
				}
				cacheEntry = default(CacheEntry);
			}
			else
			{
				cacheEntry = default(CacheEntry);
			}
			goto end_IL_0031;
			IL_0042:
			InternetCacheEntryInfo wl0uw20QMEgXHOPxcWww2 = Marshal.PtrToStructure<InternetCacheEntryInfo>(num3);
			long size = ((long)wl0uw20QMEgXHOPxcWww2.pG70QOQnNc4 << 32) | (uint)wl0uw20QMEgXHOPxcWww2.lrm0Q8vxLaJ;
			object obj;
			if (wl0uw20QMEgXHOPxcWww2.H7w0QcD3Jpc != IntPtr.Zero)
			{
				obj = Marshal.PtrToStringUni(wl0uw20QMEgXHOPxcWww2.H7w0QcD3Jpc) ?? "";
			}
			else
			{
				obj = "";
			}
			string localFile = (string)obj;
			cacheEntry = new CacheEntry(Hit: true, size, wl0uw20QMEgXHOPxcWww2.npv0QJdenfJ.UaB0QP0yMkm(), localFile);
			end_IL_0031:;
		}
		catch
		{
			cacheEntry = default(CacheEntry);
		}
		finally
		{
			Marshal.FreeHGlobal(num3);
		}
		return cacheEntry;
	}

	internal static bool Q40ggQCanoC(string P_0, out CacheEntry P_1, out string P_2)
	{
		P_1 = default(CacheEntry);
		P_2 = "";
		if (string.IsNullOrEmpty(P_0))
		{
			P_2 = "缓存URL为空。";
			return false;
		}
		int num2 = 32768;
		nint num3 = Marshal.AllocHGlobal(num2);
		try
		{
			if (!SmnggCtUbcN(P_0, num3, ref num2))
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (lastWin32Error == 2)
				{
					return true;
				}
				if (lastWin32Error != 122 || num2 <= 0 || num2 > 1048576)
				{
					P_2 = "缓存查询失败 err=" + lastWin32Error;
					return false;
				}
				num3 = Marshal.ReAllocHGlobal(num3, num2);
				if (!SmnggCtUbcN(P_0, num3, ref num2))
				{
					lastWin32Error = Marshal.GetLastWin32Error();
					if (lastWin32Error == 2)
					{
						return true;
					}
					P_2 = "缓存查询失败 err=" + lastWin32Error;
					return false;
				}
			}
			InternetCacheEntryInfo wl0uw20QMEgXHOPxcWww2 = Marshal.PtrToStructure<InternetCacheEntryInfo>(num3);
			long size = ((long)wl0uw20QMEgXHOPxcWww2.pG70QOQnNc4 << 32) | (uint)wl0uw20QMEgXHOPxcWww2.lrm0Q8vxLaJ;
			string localFile = ((wl0uw20QMEgXHOPxcWww2.H7w0QcD3Jpc == IntPtr.Zero) ? "" : (Marshal.PtrToStringUni(wl0uw20QMEgXHOPxcWww2.H7w0QcD3Jpc) ?? ""));
			P_1 = new CacheEntry(Hit: true, size, wl0uw20QMEgXHOPxcWww2.npv0QJdenfJ.UaB0QP0yMkm(), localFile);
			return true;
		}
		catch (Exception ex)
		{
			P_2 = "缓存查询异常：" + ex.GetType().Name;
			return false;
		}
		finally
		{
			Marshal.FreeHGlobal(num3);
		}
	}

	public static bool IsFresh(CacheEntry entry, long nowFileTime)
	{
		if (entry.Hit && entry.Size > 0)
		{
			return IsFreshExpire(entry.ExpireFileTime, nowFileTime);
		}
		return false;
	}

	public static IReadOnlyList<CacheItem> Enumerate(int max = 6000)
	{
		bool complete;
		return EnumerateChecked(max, out complete);
	}

	public static IReadOnlyList<CacheItem> EnumerateChecked(int max, out bool complete)
	{
		complete = false;
		if (max <= 0)
		{
			return Array.Empty<CacheItem>();
		}
		List<CacheItem> list = new List<CacheItem>(Math.Min(max, 512));
		int num2 = 65536;
		nint num3 = Marshal.AllocHGlobal(num2);
		nint num4 = IntPtr.Zero;
		try
		{
			int num5 = num2;
			num4 = xGrgghjN0PW(null, num3, ref num5);
			if (num4 == IntPtr.Zero && Marshal.GetLastWin32Error() == 122 && num5 > num2 && num5 <= 1048576)
			{
				num2 = num5;
				num3 = Marshal.ReAllocHGlobal(num3, num2);
				num4 = xGrgghjN0PW(null, num3, ref num5);
			}
			if (num4 == IntPtr.Zero)
			{
				complete = Marshal.GetLastWin32Error() == 259;
				IReadOnlyList<CacheItem> result = list;
				return result;
			}
			while (list.Count < max)
			{
				InternetCacheEntryInfo wl0uw20QMEgXHOPxcWww2 = Marshal.PtrToStructure<InternetCacheEntryInfo>(num3);
				string text = ((wl0uw20QMEgXHOPxcWww2.WSL0QxvLwmX == IntPtr.Zero) ? "" : (Marshal.PtrToStringUni(wl0uw20QMEgXHOPxcWww2.WSL0QxvLwmX) ?? ""));
				string localFile = ((wl0uw20QMEgXHOPxcWww2.H7w0QcD3Jpc == IntPtr.Zero) ? "" : (Marshal.PtrToStringUni(wl0uw20QMEgXHOPxcWww2.H7w0QcD3Jpc) ?? ""));
				if (text.Length > 0)
				{
					long size = ((long)wl0uw20QMEgXHOPxcWww2.pG70QOQnNc4 << 32) | (uint)wl0uw20QMEgXHOPxcWww2.lrm0Q8vxLaJ;
					list.Add(new CacheItem(text, size, localFile, wl0uw20QMEgXHOPxcWww2.npv0QJdenfJ.UaB0QP0yMkm(), wl0uw20QMEgXHOPxcWww2.GHh0Qd2ht3h.UaB0QP0yMkm()));
				}
				int num7 = num2;
				if (!IqTggXR48h7(num4, num3, ref num7))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (lastWin32Error != 122)
					{
						complete = lastWin32Error == 259;
						break;
					}
					if (num7 <= num2 || num7 > 1048576)
					{
						break;
					}
					num2 = num7;
					num3 = Marshal.ReAllocHGlobal(num3, num2);
					if (!IqTggXR48h7(num4, num3, ref num2))
					{
						break;
					}
				}
			}
		}
		catch
		{
		}
		finally
		{
			if (num4 != IntPtr.Zero)
			{
				KxmggRCKiI9(num4);
			}
			Marshal.FreeHGlobal(num3);
		}
		return list;
	}

	public static bool IsFreshExpire(long expireFileTime, long nowFileTime)
	{
		if (expireFileTime <= 0 || expireFileTime > NeverSentinel)
		{
			return false;
		}
		long num2 = expireFileTime - nowFileTime;
		if (num2 >= FreshTtlTicks)
		{
			return num2 <= MaxTtlTicks;
		}
		return false;
	}

	static CacheProbe()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

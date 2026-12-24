using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.Interop;

namespace MxClient.Core.Net;

public static class WinInetTap
{
	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate bool InternetReadFileCallback(nint hFile, nint lpBuffer, int dwNumberOfBytesToRead, out int lpdwNumberOfBytesRead);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Ansi)]
	private delegate nint GetProcAddressCallback(nint hModule, string procName);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate bool WinHttpReadDataCallback(nint hRequest, nint lpBuffer, int dwNumberOfBytesToRead, out int lpdwNumberOfBytesRead);

	private static InternetReadFileCallback? qcPgGfhTBxh;

	private static nint NpYgGzNaRsM;

	private static readonly HashSet<nint> tbyg6bElGtM;

	private static readonly object MJmg6yax9qt;

	private static string cNtg6gKImJh;

	private static readonly object LQVg6HRDtD8;

	private static readonly Dictionary<nint, (BloodGiftChange, MemoryStream)> yTvg60FXd2n;

	private static readonly HashSet<nint> qPEg6Ew62Wp;

	private static volatile Action<BloodGiftChange>? oG8g6ujXsPd;

	private static InternetReadFileCallback? eY3g6KjHTym;

	private static nint mx5g6PyHqSb;

	[CompilerGenerated]
	private static bool nJig6Go2hV0;

	[CompilerGenerated]
	private static bool FYyg66C48wq;

	private static Timer? C4Mg6o1VUX0;

	private static int kRrg6MSW6iB;

	private static readonly Dictionary<string, byte[]> E3tg6SdZJfw;

	private static readonly Dictionary<nint, (byte[], int)> A2dg6xvP5bC;

	[CompilerGenerated]
	private static bool RHhg6crdJNy;

	public static int Replaced;

	public static long Reads;

	[CompilerGenerated]
	private static string TGCg6raPk4W;

	private static GetProcAddressCallback? rAbg65n46Ua;

	private static GetProcAddressCallback? yyag6LZSJdF;

	private static WinHttpReadDataCallback? RmQg6Da1UOq;

	private static nint pyag6Jqv3P7;

	public static bool Hooked
	{
		[CompilerGenerated]
		get
		{
			return nJig6Go2hV0;
		}
		[CompilerGenerated]
		private set
		{
			nJig6Go2hV0 = value;
		}
	}

	public static bool WinHttpHooked
	{
		[CompilerGenerated]
		get
		{
			return FYyg66C48wq;
		}
		[CompilerGenerated]
		private set
		{
			FYyg66C48wq = value;
		}
	}

	public static bool ReplaceEnabled
	{
		[CompilerGenerated]
		get
		{
			return RHhg6crdJNy;
		}
		[CompilerGenerated]
		set
		{
			RHhg6crdJNy = value;
		}
	}

	public static string LastError
	{
		[CompilerGenerated]
		get
		{
			return TGCg6raPk4W;
		}
		[CompilerGenerated]
		private set
		{
			TGCg6raPk4W = value;
		}
	}

	[DllImport("wininet.dll", CharSet = CharSet.Unicode, EntryPoint = "InternetQueryOptionW", SetLastError = true)]
	private static extern bool K2YgGZuUYbU(nint P_0, int P_1, nint P_2, ref int P_3);

	internal static bool SkYgGUXmPPW(Action<BloodGiftChange>? P_0)
	{
		lock (LQVg6HRDtD8)
		{
			oG8g6ujXsPd = P_0;
			yTvg60FXd2n.Clear();
			qPEg6Ew62Wp.Clear();
		}
		if (P_0 == null)
		{
			return false;
		}
		if (mx5g6PyHqSb == IntPtr.Zero)
		{
			try
			{
				ProcessModule processModule = Process.GetCurrentProcess().Modules.Cast<ProcessModule>().FirstOrDefault((ProcessModule m) => m.ModuleName.Equals("urlmon.dll", StringComparison.OrdinalIgnoreCase));
				nint procAddress = GetProcAddress(OdQgGsK0CDs("wininet.dll"), "InternetReadFile");
				if (eY3g6KjHTym == null)
				{
					eY3g6KjHTym = ojhgGmVcGCR;
				}
				if (processModule != null && procAddress != IntPtr.Zero && !ImportAddressTableHook.WCuyhDuCn2n(processModule.BaseAddress, "WININET.dll", procAddress, eY3g6KjHTym, out mx5g6PyHqSb))
				{
					mx5g6PyHqSb = IntPtr.Zero;
				}
			}
			catch
			{
			}
		}
		if (mx5g6PyHqSb == IntPtr.Zero && !Hooked)
		{
			return WinHttpHooked;
		}
		return true;
	}

	private static bool ojhgGmVcGCR(nint P_0, nint P_1, int P_2, out int P_3)
	{
		bool num = Marshal.GetDelegateForFunctionPointer<InternetReadFileCallback>(mx5g6PyHqSb)(P_0, P_1, P_2, out P_3);
		if (num)
		{
			J6igGtU0ogs(P_0, P_1, P_3, P_3: false);
		}
		return num;
	}

	private static void J6igGtU0ogs(nint P_0, nint P_1, int P_2, bool P_3)
	{
		if (oG8g6ujXsPd == null)
		{
			return;
		}
		try
		{
			BloodGiftChange? bloodGiftChange = null;
			lock (LQVg6HRDtD8)
			{
				if (oG8g6ujXsPd == null)
				{
					return;
				}
				if (qPEg6Ew62Wp.Contains(P_0))
				{
					if (P_2 == 0)
					{
						qPEg6Ew62Wp.Remove(P_0);
					}
					return;
				}
				if (!yTvg60FXd2n.TryGetValue(P_0, out var value))
				{
					string url = (P_3 ? fn2gG21Hn70(P_0, 34) : oOlgGkCGoyu(P_0));
					BloodGiftChange? bloodGiftChange2 = BloodGiftWire.ReadChange(url);
					if (!bloodGiftChange2.HasValue)
					{
						if (qPEg6Ew62Wp.Count < 8192)
						{
							qPEg6Ew62Wp.Add(P_0);
						}
						return;
					}
					value = (bloodGiftChange2.GetValueOrDefault(), new MemoryStream());
					yTvg60FXd2n[P_0] = value;
				}
				if (P_2 > 0 && P_1 != IntPtr.Zero && value.Item2.Length + P_2 <= 16384)
				{
					byte[] array = new byte[P_2];
					Marshal.Copy(P_1, array, 0, P_2);
					value.Item2.Write(array);
					try
					{
						if (BloodGiftWire.Accepted(XDocument.Parse(Encoding.UTF8.GetString(value.Item2.GetBuffer(), 0, (int)value.Item2.Length))))
						{
							bloodGiftChange = value.Item1;
						}
					}
					catch (XmlException)
					{
						return;
					}
				}
				yTvg60FXd2n.Remove(P_0);
				if (P_2 > 0)
				{
					qPEg6Ew62Wp.Add(P_0);
				}
			}
			if (bloodGiftChange.HasValue)
			{
				BloodGiftChange valueOrDefault = bloodGiftChange.GetValueOrDefault();
				oG8g6ujXsPd?.Invoke(valueOrDefault);
			}
		}
		catch
		{
		}
	}

	public static void BeginRetry()
	{
		if (C4Mg6o1VUX0 == null)
		{
			sHbgGpxYaTA("retry start");
			C4Mg6o1VUX0 = new Timer(delegate
			{
				VPagGwxIES4();
			}, null, 1200, 1500);
		}
	}

	private static void VPagGwxIES4()
	{
		if (!Hooked || !WinHttpHooked)
		{
			if (++kRrg6MSW6iB <= 80)
			{
				try
				{
					nint num = OdQgGsK0CDs("wininet.dll");
					nint num2 = ((num == IntPtr.Zero) ? IntPtr.Zero : GetProcAddress(num, "InternetReadFile"));
					nint num3 = OdQgGsK0CDs("winhttp.dll");
					nint num4 = ((num3 == IntPtr.Zero) ? IntPtr.Zero : GetProcAddress(num3, "WinHttpReadData"));
					if (qcPgGfhTBxh == null)
					{
						qcPgGfhTBxh = Al9gG9OqAVN;
					}
					if (RmQg6Da1UOq == null)
					{
						RmQg6Da1UOq = S84gGNZuUWM;
					}
					ProcessModuleCollection modules;
					try
					{
						modules = Process.GetCurrentProcess().Modules;
					}
					catch
					{
						return;
					}
					foreach (ProcessModule item in modules)
					{
						nint baseAddress;
						try
						{
							baseAddress = item.BaseAddress;
						}
						catch
						{
							continue;
						}
						if (baseAddress != IntPtr.Zero)
						{
							if (!Hooked && num2 != IntPtr.Zero)
							{
								try
								{
									if (ImportAddressTableHook.WCuyhDuCn2n(baseAddress, "WININET.dll", num2, qcPgGfhTBxh, out NpYgGzNaRsM))
									{
										Hooked = true;
										sHbgGpxYaTA("hook inet in " + item.ModuleName);
									}
								}
								catch
								{
								}
							}
							if (!WinHttpHooked && num4 != IntPtr.Zero)
							{
								try
								{
									if (ImportAddressTableHook.WCuyhDuCn2n(baseAddress, "WINHTTP.dll", num4, RmQg6Da1UOq, out pyag6Jqv3P7))
									{
										WinHttpHooked = true;
										sHbgGpxYaTA("hook winhttp in " + item.ModuleName);
									}
								}
								catch
								{
								}
							}
						}
					}
					return;
				}
				catch (Exception ex)
				{
					sHbgGpxYaTA("retry ex: " + ex.Message);
					return;
				}
			}
			RgxgGCZXFkt();
			sHbgGpxYaTA("give up, hooked=" + Hooked + " winhttp=" + WinHttpHooked);
		}
		else
		{
			RgxgGCZXFkt();
		}
	}

	private static void RgxgGCZXFkt()
	{
		try
		{
			C4Mg6o1VUX0?.Dispose();
		}
		catch
		{
		}
		C4Mg6o1VUX0 = null;
	}

	public static void SetReplacement(string urlFragment, byte[] data)
	{
		lock (MJmg6yax9qt)
		{
			E3tg6SdZJfw[urlFragment] = data;
		}
		sHbgGpxYaTA("replacement set: " + urlFragment + " len=" + data.Length);
	}

	public static bool HookGetProcAddress()
	{
		bool result;
		try
		{
			string P_;
			nint num = ImportAddressTableHook.Dgyyh4JIlFq(out P_);
			if (num != IntPtr.Zero)
			{
				nint procAddress = GetProcAddress(OdQgGsK0CDs("kernel32.dll"), "GetProcAddress");
				if (rAbg65n46Ua == null)
				{
					rAbg65n46Ua = b6IgGX3oEGE;
				}
				if (procAddress == IntPtr.Zero)
				{
					sHbgGpxYaTA("gpa: no proc");
					result = false;
				}
				else
				{
					bool flag = false;
					try
					{
						flag |= ImportAddressTableHook.WCuyhDuCn2n(num, "KERNEL32.dll", procAddress, rAbg65n46Ua, out var P_2) && sj2gGheXoN9(P_2);
					}
					catch
					{
					}
					try
					{
						flag |= ImportAddressTableHook.WCuyhDuCn2n(num, "KERNELBASE.dll", procAddress, rAbg65n46Ua, out var P_3) && sj2gGheXoN9(P_3);
					}
					catch
					{
					}
					sHbgGpxYaTA("gpa hook " + P_ + " = " + flag);
					result = flag;
				}
			}
			else
			{
				sHbgGpxYaTA("gpa: no flash");
				result = false;
			}
		}
		catch (Exception ex)
		{
			sHbgGpxYaTA("gpa ex: " + ex.Message);
			result = false;
		}
		return result;
	}

	private static bool sj2gGheXoN9(nint P_0)
	{
		if (P_0 != IntPtr.Zero && yyag6LZSJdF == null)
		{
			yyag6LZSJdF = Marshal.GetDelegateForFunctionPointer<GetProcAddressCallback>(P_0);
		}
		return yyag6LZSJdF != null;
	}

	private static nint b6IgGX3oEGE(nint P_0, string P_1)
	{
		nint num = IntPtr.Zero;
		try
		{
			num = yyag6LZSJdF?.Invoke(P_0, P_1) ?? IntPtr.Zero;
		}
		catch
		{
		}
		try
		{
			if (P_1 == "InternetReadFile")
			{
				if (NpYgGzNaRsM == IntPtr.Zero && num != IntPtr.Zero)
				{
					NpYgGzNaRsM = num;
				}
				if (NpYgGzNaRsM != IntPtr.Zero)
				{
					if (qcPgGfhTBxh == null)
					{
						qcPgGfhTBxh = Al9gG9OqAVN;
					}
					nint npYgGzNaRsM = NpYgGzNaRsM;
					sHbgGpxYaTA("resolved InternetReadFile -> hook (orig=0x" + ((IntPtr)npYgGzNaRsM).ToString("X") + ")");
					return Marshal.GetFunctionPointerForDelegate(qcPgGfhTBxh);
				}
			}
			if (P_1 == "WinHttpReadData")
			{
				if (pyag6Jqv3P7 == IntPtr.Zero && num != IntPtr.Zero)
				{
					pyag6Jqv3P7 = num;
				}
				if (pyag6Jqv3P7 != IntPtr.Zero)
				{
					if (RmQg6Da1UOq == null)
					{
						RmQg6Da1UOq = S84gGNZuUWM;
					}
					nint num2 = pyag6Jqv3P7;
					sHbgGpxYaTA("resolved WinHttpReadData -> hook (orig=0x" + ((IntPtr)num2).ToString("X") + ")");
					return Marshal.GetFunctionPointerForDelegate(RmQg6Da1UOq);
				}
			}
		}
		catch
		{
		}
		return num;
	}

	public static bool TryHook()
	{
		if (Hooked)
		{
			return true;
		}
		sHbgGpxYaTA("try hook...");
		string P_;
		nint num = ImportAddressTableHook.Dgyyh4JIlFq(out P_);
		string text = P_;
		nint num2 = num;
		sHbgGpxYaTA("module=" + text + " handle=0x" + ((IntPtr)num2).ToString("X"));
		if (num == IntPtr.Zero)
		{
			LastError = "Flash 未加载";
			sHbgGpxYaTA("fail: " + LastError);
			return false;
		}
		nint num3 = OdQgGsK0CDs("wininet.dll");
		if (num3 == IntPtr.Zero)
		{
			LastError = "wininet 未加载";
			return false;
		}
		nint procAddress = GetProcAddress(num3, "InternetReadFile");
		if (procAddress == IntPtr.Zero)
		{
			LastError = "找不到 InternetReadFile";
			return false;
		}
		if (qcPgGfhTBxh == null)
		{
			qcPgGfhTBxh = Al9gG9OqAVN;
		}
		if (!ImportAddressTableHook.WCuyhDuCn2n(num, "WININET.dll", procAddress, qcPgGfhTBxh, out NpYgGzNaRsM))
		{
			LastError = "IAT 里没有 InternetReadFile";
			sHbgGpxYaTA("fail: " + LastError);
			FwHgGQ4VT0g(num);
			return false;
		}
		Hooked = true;
		sHbgGpxYaTA("# hook installed");
		return true;
	}

	[DllImport("winhttp.dll", CharSet = CharSet.Unicode, EntryPoint = "WinHttpQueryOption", SetLastError = true)]
	private static extern bool ah5gGREujmQ(nint P_0, int P_1, nint P_2, ref int P_3);

	private static void FwHgGQ4VT0g(nint P_0)
	{
		try
		{
			nint procAddress = GetProcAddress(OdQgGsK0CDs("winhttp.dll"), "WinHttpReadData");
			if (procAddress == IntPtr.Zero)
			{
				sHbgGpxYaTA("winhttp: no WinHttpReadData");
				return;
			}
			if (RmQg6Da1UOq == null)
			{
				RmQg6Da1UOq = S84gGNZuUWM;
			}
			if (ImportAddressTableHook.WCuyhDuCn2n(P_0, "WINHTTP.dll", procAddress, RmQg6Da1UOq, out pyag6Jqv3P7))
			{
				WinHttpHooked = true;
				sHbgGpxYaTA("winhttp hook ok");
			}
			else
			{
				sHbgGpxYaTA("winhttp: IAT 没有 WinHttpReadData");
			}
		}
		catch (Exception ex)
		{
			sHbgGpxYaTA("winhttp ex: " + ex.Message);
		}
	}

	private static bool S84gGNZuUWM(nint P_0, nint P_1, int P_2, out int P_3)
	{
		bool flag = Marshal.GetDelegateForFunctionPointer<WinHttpReadDataCallback>(pyag6Jqv3P7)(P_0, P_1, P_2, out P_3);
		try
		{
			bool flag2;
			lock (MJmg6yax9qt)
			{
				flag2 = tbyg6bElGtM.Add(P_0);
			}
			if (flag2)
			{
				string text = fn2gG21Hn70(P_0);
				sHbgGpxYaTA("winhttp url: " + (BloodGiftWire.IsEndpoint(text) ? "https://17roco.qq.com/cgi-bin/blood_gift" : text));
			}
		}
		catch
		{
		}
		if (flag)
		{
			J6igGtU0ogs(P_0, P_1, P_3, P_3: true);
		}
		return flag;
	}

	private static string fn2gG21Hn70(nint P_0, int P_1 = 1)
	{
		try
		{
			int P_2 = 4096;
			nint num = Marshal.AllocHGlobal(P_2 * 2);
			try
			{
				if (ah5gGREujmQ(P_0, P_1, num, ref P_2))
				{
					return Marshal.PtrToStringUni(num) ?? "";
				}
			}
			finally
			{
				Marshal.FreeHGlobal(num);
			}
		}
		catch
		{
		}
		return "?";
	}

	private static bool Al9gG9OqAVN(nint P_0, nint P_1, int P_2, out int P_3)
	{
		P_3 = 0;
		bool flag;
		lock (MJmg6yax9qt)
		{
			flag = tbyg6bElGtM.Add(P_0);
		}
		if (flag)
		{
			Interlocked.Increment(ref Reads);
			string text = oOlgGkCGoyu(P_0);
			sHbgGpxYaTA("url: " + (BloodGiftWire.IsEndpoint(text) ? "https://17roco.qq.com/cgi-bin/blood_gift" : text));
			if (ReplaceEnabled)
			{
				byte[] array = null;
				lock (MJmg6yax9qt)
				{
					foreach (KeyValuePair<string, byte[]> item in E3tg6SdZJfw)
					{
						if (text.Contains(item.Key, StringComparison.OrdinalIgnoreCase))
						{
							array = item.Value;
							break;
						}
					}
					if (array != null)
					{
						A2dg6xvP5bC[P_0] = (array, 0);
					}
				}
				if (array != null)
				{
					Interlocked.Increment(ref Replaced);
					sHbgGpxYaTA("REPLACE " + (BloodGiftWire.IsEndpoint(text) ? "https://17roco.qq.com/cgi-bin/blood_gift" : text) + " -> " + array.Length + "B");
				}
			}
		}
		(byte[], int) value = default((byte[], int));
		bool flag2;
		lock (MJmg6yax9qt)
		{
			flag2 = A2dg6xvP5bC.TryGetValue(P_0, out value);
		}
		if (!flag2)
		{
			bool num = Marshal.GetDelegateForFunctionPointer<InternetReadFileCallback>(NpYgGzNaRsM)(P_0, P_1, P_2, out P_3);
			if (num)
			{
				J6igGtU0ogs(P_0, P_1, P_3, P_3: false);
			}
			return num;
		}
		int num2 = Math.Min(P_2, value.Item1.Length - value.Item2);
		if (num2 <= 0)
		{
			P_3 = 0;
			return true;
		}
		Marshal.Copy(value.Item1, value.Item2, P_1, num2);
		lock (MJmg6yax9qt)
		{
			A2dg6xvP5bC[P_0] = (value.Item1, value.Item2 + num2);
		}
		P_3 = num2;
		return true;
	}

	private static string oOlgGkCGoyu(nint P_0)
	{
		try
		{
			int P_1 = 2048;
			nint num = Marshal.AllocHGlobal(P_1 * 2);
			try
			{
				if (K2YgGZuUYbU(P_0, 34, num, ref P_1))
				{
					return Marshal.PtrToStringUni(num) ?? "";
				}
			}
			finally
			{
				Marshal.FreeHGlobal(num);
			}
		}
		catch
		{
		}
		return "?";
	}

	private static void sHbgGpxYaTA(string P_0)
	{
		try
		{
			File.AppendAllText(cNtg6gKImJh, DateTime.Now.ToString("HH:mm:ss.fff ") + P_0 + Environment.NewLine);
		}
		catch
		{
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "LoadLibrary")]
	private static extern nint OdQgGsK0CDs(string P_0);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	private static extern nint GetProcAddress(nint module, string name);

	static WinInetTap()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		tbyg6bElGtM = new HashSet<nint>();
		MJmg6yax9qt = new object();
		cNtg6gKImJh = Path.Combine(Path.GetTempPath(), "mx_wininet.log");
		LQVg6HRDtD8 = new object();
		yTvg60FXd2n = new Dictionary<nint, (BloodGiftChange, MemoryStream)>();
		qPEg6Ew62Wp = new HashSet<nint>();
		E3tg6SdZJfw = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
		A2dg6xvP5bC = new Dictionary<nint, (byte[], int)>();
		RHhg6crdJNy = true;
		TGCg6raPk4W = "";
	}
}

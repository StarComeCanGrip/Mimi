using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;

namespace MxClient.Interop;

internal static class ImportAddressTableHook
{

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetModuleHandle", SetLastError = true)]
	private static extern nint mWByhLMKUAc(string P_0);

	[DllImport("kernel32.dll", EntryPoint = "VirtualProtect", SetLastError = true)]
	private static extern bool CRpyh8uo6Kj(nint P_0, nuint P_1, uint P_2, out uint P_3);

	public static bool URyyhONQbKR(nint P_0, string P_1, string P_2, Delegate P_3, out nint P_4)
	{
		P_4 = IntPtr.Zero;
		bool result;
		if (P_0 != IntPtr.Zero)
		{
			try
			{
				if (Marshal.ReadInt16(P_0) != 23117)
				{
					result = false;
					goto IL_02e6;
				}
				nint num2 = P_0 + Marshal.ReadInt32(P_0 + 60);
				if (Marshal.ReadInt32(num2) != 17744)
				{
					result = false;
					goto IL_02e6;
				}
				nint num3 = num2 + 24;
				bool flag = Marshal.ReadInt16(num3) == 523;
				int num4 = Marshal.ReadInt32(num3 + (flag ? 112 : 96) + 8);
				if (num4 == 0)
				{
					result = false;
					goto IL_02e6;
				}
				nint num5 = P_0 + num4;
				int num6 = 0;
				do
				{
					int num7 = Marshal.ReadInt32(num5 + 0);
					int num8 = Marshal.ReadInt32(num5 + 12);
					int num9 = Marshal.ReadInt32(num5 + 16);
					if (num8 == 0 || num9 == 0)
					{
						break;
					}
					if ((Marshal.PtrToStringAnsi(P_0 + num8) ?? "").Equals(P_1, StringComparison.OrdinalIgnoreCase))
					{
						nint num10 = P_0 + ((num7 != 0) ? num7 : num9);
						nint num11 = P_0 + num9;
						int num12 = 0;
						do
						{
							long num13 = (flag ? Marshal.ReadInt64(num10) : Marshal.ReadInt32(num10));
							if (num13 == 0L)
							{
								break;
							}
							long num15 = num13 & (flag ? long.MaxValue : int.MaxValue);
							if (num15 != num13)
							{
								if ((Marshal.PtrToStringAnsi(P_0 + (nint)num15 + 2) ?? "").Equals(P_2, StringComparison.Ordinal))
								{
									if (!flag)
									{
										Marshal.ReadInt32(num11);
									}
									else
									{
										Marshal.ReadInt64(num11);
									}
									if (CRpyh8uo6Kj(num11, (nuint)(int)(flag ? 8u : 4u), 4u, out var num16))
									{
										if (flag)
										{
											Marshal.WriteInt64(num11, ((IntPtr)Marshal.GetFunctionPointerForDelegate(P_3)).ToInt64());
										}
										else
										{
											Marshal.WriteInt32(num11, ((IntPtr)Marshal.GetFunctionPointerForDelegate(P_3)).ToInt32());
										}
										CRpyh8uo6Kj(num11, (nuint)(int)(flag ? 8u : 4u), num16, out var _);
										result = true;
									}
									else
									{
										result = false;
									}
									goto IL_02e6;
								}
							}
							num12++;
							num10 += (flag ? 8 : 4);
							num11 += (flag ? 8 : 4);
						}
						while (num12 < 4096);
					}
					num6++;
					num5 += 20;
				}
				while (num6 < 256);
			}
			catch (Exception)
			{
			}
			return false;
		}
		return false;
		IL_02e6:
		return result;
	}

	public static bool WCuyhDuCn2n(nint P_0, string P_1, nint P_2, Delegate P_3, out nint P_4)
	{
		P_4 = IntPtr.Zero;
		if (P_0 != IntPtr.Zero && P_2 != IntPtr.Zero)
		{
			try
			{
				nint num2 = P_0 + Marshal.ReadInt32(P_0 + 60) + 24;
				bool flag = Marshal.ReadInt16(num2) == 523;
				int num3 = Marshal.ReadInt32(num2 + (flag ? 112 : 96) + 8);
				if (num3 == 0)
				{
					return false;
				}
				nint num4 = P_0 + num3;
				int num5 = 0;
				do
				{
					int num6 = Marshal.ReadInt32(num4 + 12);
					int num8 = Marshal.ReadInt32(num4 + 16);
					if (num6 == 0)
					{
						break;
					}
					if ((Marshal.PtrToStringAnsi(P_0 + num6) ?? "").Equals(P_1, StringComparison.OrdinalIgnoreCase))
					{
						nint num9 = P_0 + num8;
						int num10 = 0;
						while (num10 < 4096)
						{
							long num11 = (flag ? Marshal.ReadInt64(num9) : Marshal.ReadInt32(num9));
							if (num11 == 0L)
							{
								break;
							}
							if ((nint)num11 == P_2)
							{
								P_4 = (nint)num11;
								if (!CRpyh8uo6Kj(num9, (nuint)(int)(flag ? 8u : 4u), 4u, out var num12))
								{
									return false;
								}
								if (flag)
								{
									Marshal.WriteInt64(num9, ((IntPtr)Marshal.GetFunctionPointerForDelegate(P_3)).ToInt64());
								}
								else
								{
									Marshal.WriteInt32(num9, ((IntPtr)Marshal.GetFunctionPointerForDelegate(P_3)).ToInt32());
								}
								CRpyh8uo6Kj(num9, (nuint)(int)(flag ? 8u : 4u), num12, out var _);
								return true;
							}
							num10++;
							num9 += (flag ? 8 : 4);
						}
					}
					num5++;
					num4 += 20;
				}
				while (num5 < 256);
			}
			catch (Exception)
			{
			}
			return false;
		}
		return false;
	}

	public static bool mZ0yhJEn1nk(nint P_0, string P_1, int P_2, Delegate P_3, out nint P_4)
	{
		P_4 = IntPtr.Zero;
		if (P_0 == IntPtr.Zero)
		{
			return false;
		}
		bool result;
		try
		{
			nint num = P_0 + Marshal.ReadInt32(P_0 + 60) + 24;
			bool flag = Marshal.ReadInt16(num) == 523;
			int num2 = Marshal.ReadInt32(num + (flag ? 112 : 96) + 8);
			if (num2 == 0)
			{
				result = false;
				goto IL_0015;
			}
			nint num4 = P_0 + num2;
			int num5 = 0;
			while (true)
			{
				int num6 = Marshal.ReadInt32(num4 + 0);
				int num7 = Marshal.ReadInt32(num4 + 12);
				int num8 = Marshal.ReadInt32(num4 + 16);
				if (num7 == 0)
				{
					break;
				}
				if ((Marshal.PtrToStringAnsi(P_0 + num7) ?? "").Equals(P_1, StringComparison.OrdinalIgnoreCase))
				{
					nint num9 = P_0 + ((num6 != 0) ? num6 : num8);
					nint num10 = P_0 + num8;
					int num11 = 0;
					while (num11 < 4096)
					{
						long num12 = (flag ? Marshal.ReadInt64(num9) : Marshal.ReadInt32(num9));
						if (num12 != 0L)
						{
							ulong num13 = (ulong)num12;
							if (!(flag ? ((num13 & 0x8000000000000000uL) != 0) : ((num13 & 0x80000000u) != 0)) || (int)(num12 & 0xFFFF) != P_2)
							{
								num11++;
								num9 += (flag ? 8 : 4);
								num10 += (flag ? 8 : 4);
								continue;
							}
							long num14 = (flag ? Marshal.ReadInt64(num10) : Marshal.ReadInt32(num10));
							P_4 = (nint)(flag ? num14 : ((int)num14));
							if (!CRpyh8uo6Kj(num10, (nuint)(int)(flag ? 8u : 4u), 4u, out var num15))
							{
								result = false;
							}
							else
							{
								if (flag)
								{
									Marshal.WriteInt64(num10, ((IntPtr)Marshal.GetFunctionPointerForDelegate(P_3)).ToInt64());
								}
								else
								{
									Marshal.WriteInt32(num10, ((IntPtr)Marshal.GetFunctionPointerForDelegate(P_3)).ToInt32());
								}
								CRpyh8uo6Kj(num10, (nuint)(int)(flag ? 8u : 4u), num15, out var _);
								result = true;
							}
							goto IL_0015;
						}
						break;
					}
				}
				num5++;
				num4 += 20;
				if (num5 >= 256)
				{
					break;
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
		IL_0015:
		return result;
	}

	public static List<string> EuhyhdMvVyb(nint P_0)
	{
		List<string> list = new List<string>();
		try
		{
			nint num = P_0 + Marshal.ReadInt32(P_0 + 60) + 24;
			bool flag = Marshal.ReadInt16(num) == 523;
			int num2 = Marshal.ReadInt32(num + (flag ? 112 : 96) + 8);
			list.Add("base=0x" + ((IntPtr)P_0).ToInt64().ToString("X") + " importRva=0x" + num2.ToString("X") + " is64=" + flag);
			nint num3 = P_0 + num2;
			int num4 = 0;
			do
			{
				int num5 = Marshal.ReadInt32(num3 + 0);
				int num6 = Marshal.ReadInt32(num3 + 12);
				int num7 = Marshal.ReadInt32(num3 + 16);
				if (num6 == 0)
				{
					break;
				}
				if ((Marshal.PtrToStringAnsi(P_0 + num6) ?? "").StartsWith("WS2_32", StringComparison.OrdinalIgnoreCase))
				{
					list.Add("desc oft=0x" + num5.ToString("X") + " name=0x" + num6.ToString("X") + " ft=0x" + num7.ToString("X"));
					nint num8 = P_0 + num5;
					int num9 = 0;
					do
					{
						long num10 = Marshal.ReadInt64(num8);
						string text = "";
						if ((num10 & 0x7FFFFFFFFFFFFFFFL) == num10)
						{
							nint source = P_0 + (nint)num10;
							byte[] array = new byte[24];
							Marshal.Copy(source, array, 0, 24);
							text = "bytes=" + Convert.ToHexString(array) + " str=" + new string(array.Skip(2).Take(20).Select(delegate(byte b)
							{
								return (char)((b < 32 || b >= 127) ? 46 : b);
							})
								.ToArray());
						}
						else
						{
							text = "(ord)";
						}
						list.Add("  [" + num9 + "] 0x" + num10.ToString("X") + " " + text);
						num9++;
						num8 += 8;
					}
					while (num9 < 6);
					break;
				}
				num4++;
				num3 += 20;
			}
			while (num4 < 64);
		}
		catch (Exception ex)
		{
			list.Add("err " + ex.Message);
		}
		return list;
	}

	public static List<string> zeAyhYrY6Zw(nint P_0)
	{
		List<string> list = new List<string>();
		try
		{
			nint num2 = P_0 + Marshal.ReadInt32(P_0 + 60) + 24;
			bool flag = Marshal.ReadInt16(num2) == 523;
			int num3 = Marshal.ReadInt32(num2 + (flag ? 112 : 96) + 8);
			nint num4 = P_0 + num3;
			int num5 = 0;
			while (num5 < 128)
			{
				int num6 = Marshal.ReadInt32(num4 + 0);
				int num7 = Marshal.ReadInt32(num4 + 12);
				int num8 = Marshal.ReadInt32(num4 + 16);
				if (num7 == 0)
				{
					break;
				}
				string text = Marshal.PtrToStringAnsi(P_0 + num7) ?? "";
				List<string> list2 = new List<string>();
				nint num10 = P_0 + ((num6 != 0) ? num6 : num8);
				int num11 = 0;
				while (num11 < 64)
				{
					long num12 = (flag ? Marshal.ReadInt64(num10) : Marshal.ReadInt32(num10));
					if (num12 == 0L)
					{
						break;
					}
					long num13 = num12 & (flag ? long.MaxValue : int.MaxValue);
					if (num13 == num12)
					{
						list2.Add("#" + num12);
					}
					else
					{
						list2.Add(Marshal.PtrToStringAnsi(P_0 + (nint)num13 + 2) ?? "?");
					}
					num11++;
					num10 += (flag ? 8 : 4);
				}
				list.Add(text + ": " + string.Join(",", list2));
				num5++;
				num4 += 20;
			}
		}
		catch (Exception ex)
		{
			list.Add("err " + ex.Message);
		}
		return list;
	}

	public static nint Dgyyh4JIlFq(out string P_0)
	{
		P_0 = "";
		nint result;
		try
		{
			foreach (ProcessModule module in Process.GetCurrentProcess().Modules)
			{
				string moduleName = module.ModuleName;
				if (!moduleName.StartsWith("Flash", StringComparison.OrdinalIgnoreCase) || !moduleName.EndsWith(".ocx", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				P_0 = moduleName;
				result = module.BaseAddress;
				goto end_IL_0007;
			}
			nint num3 = mWByhLMKUAc("Flash64_34_0_0_325.ocx");
			if (num3 == IntPtr.Zero)
			{
				goto IL_00db;
			}
			P_0 = "Flash64_34_0_0_325.ocx";
			result = num3;
			end_IL_0007:;
		}
		catch
		{
			goto IL_00db;
		}
		return result;
		IL_00db:
		return IntPtr.Zero;
	}

	static ImportAddressTableHook()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

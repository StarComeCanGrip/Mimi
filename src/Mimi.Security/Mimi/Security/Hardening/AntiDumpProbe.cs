using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mimi.Security.Deobfuscation;

using Mimi.Security.Diagnostics;

namespace Mimi.Security.Hardening;

public static class AntiDumpProbe
{
	[CompilerGenerated]
	private sealed class CallbackScope1_0
	{
		public string sTVKVB4D5d;

		public CallbackScope1_0()
		{
			SecurityRuntimeInitializationStub.meGW3LfG2Y();
		}

		static CallbackScope1_0()
		{
			SecurityObfuscationRuntime.PYHwOQkJ5s();
		}
	}

	private static readonly string[] LCBxqFWPby;

	public static ProbeReport Run(ProtectionLevel level, SecurityLog? log = null)
	{
		if (level != ProtectionLevel.Off)
		{
			List<ProbeFinding> list = new List<ProbeFinding>();
			int num = 3;
			bool flag = default(bool);
			ProbeVerdict probeVerdict = default(ProbeVerdict);
			while (true)
			{
				int num4;
				switch (num)
				{
				case 997:
					continue;
				case 1:
					if (list.Count <= 0)
					{
						goto case 2;
					}
					num4 = 2;
					goto IL_02ad;
				case 3:
					flag = false;
					goto case 0;
				case 9:
					return new ProbeReport("antidump", level, probeVerdict, list);
				case 6:
					if (!flag)
					{
						goto case 1;
					}
					goto case 4;
				case 2:
					num4 = 1;
					goto IL_02ad;
				case 17:
					if (probeVerdict == ProbeVerdict.Clean)
					{
						goto case 9;
					}
					num = 5;
					goto case 5;
				case 0:
					try
					{
						foreach (ProcessModule module in Process.GetCurrentProcess().Modules)
						{
							CallbackScope1_0 CS_0024_003C_003E8__locals2 = new CallbackScope1_0();
							string text = module.ModuleName ?? "";
							string text2 = module.FileName ?? "";
							CS_0024_003C_003E8__locals2.sTVKVB4D5d = Path.GetFileNameWithoutExtension(text).ToLowerInvariant();
							if (LCBxqFWPby.Any((string d) => CS_0024_003C_003E8__locals2.sTVKVB4D5d.StartsWith(d, StringComparison.Ordinal)))
							{
								list.Add(new ProbeFinding("module", "调试相关模块已加载: " + text, Suspicious: false));
								flag = true;
							}
							else if (text2.Length != 0 && IsSuspiciousDirectory(text2))
							{
								list.Add(new ProbeFinding("module-path", "从临时目录加载: " + text, Suspicious: true));
							}
						}
					}
					catch (Exception ex)
					{
						list.Add(new ProbeFinding("module-enum", "枚举模块失败: " + ex.Message, Suspicious: true));
					}
					try
					{
						(bool, string)? tuple = tXo8zPsjmq();
						if (!tuple.HasValue)
						{
							goto IL_00d1;
						}
						while (!tuple.Value.Item1)
						{
							list.Add(new ProbeFinding("pe-header", tuple.Value.Item2, Suspicious: false));
							int num3 = 11;
							while (true)
							{
								switch (num3)
								{
								case 991:
									break;
								case 11:
									flag = true;
									goto end_IL_0095;
								default:
									goto end_IL_0069;
								case 1:
									goto IL_00d1;
								case 0:
								case 3:
									goto end_IL_0095;
								}
								continue;
								end_IL_0069:
								break;
							}
							continue;
							end_IL_0095:
							break;
						}
						goto end_IL_005e;
						IL_00d1:
						list.Add(new ProbeFinding("pe-header", "读不到自身 PE 头", Suspicious: true));
						end_IL_005e:;
					}
					catch (Exception ex2)
					{
						list.Add(new ProbeFinding("pe-header", "检查异常: " + ex2.Message, Suspicious: true));
					}
					goto case 6;
				case 5:
					if (log == null)
					{
						goto case 9;
					}
					goto case 8;
				case 4:
					num4 = 3;
					goto IL_02ad;
				case 8:
					{
						log.Warn("antidump", probeVerdict.ToString().ToUpperInvariant(), string.Join("; ", list.Select((ProbeFinding f) => f.Probe + "=" + f.Detail)));
						goto case 9;
					}
					IL_02ad:
					probeVerdict = (ProbeVerdict)num4;
					num = 17;
					goto case 17;
				}
				break;
			}
		}
		return new ProbeReport("antidump", level, ProbeVerdict.Disabled, Array.Empty<ProbeFinding>());
	}

	public static bool IsSuspiciousDirectory(string path)
	{
		try
		{
			string fullPath = Path.GetFullPath(Path.GetTempPath());
			string fullPath2 = Path.GetFullPath(path);
			return fullPath2.StartsWith(fullPath, StringComparison.OrdinalIgnoreCase) || fullPath2.Contains("\\downloads\\", StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	private static (bool, string)? tXo8zPsjmq()
	{
		using Process process = Process.GetCurrentProcess();
		ProcessModule mainModule = process.MainModule;
		if (mainModule == null)
		{
			return null;
		}
		nint baseAddress = mainModule.BaseAddress;
		if (baseAddress == IntPtr.Zero)
		{
			return null;
		}
		if (Marshal.ReadInt16(baseAddress) != 23117)
		{
			return (false, "内存镜像缺少 MZ 头（疑似被抹）");
		}
		int num3 = Marshal.ReadInt32(baseAddress, 60);
		if (num3 > 0 && num3 <= 4096)
		{
			if (Marshal.ReadInt32(baseAddress, num3) == 17744)
			{
				return (true, "ok");
			}
			return (false, "内存镜像缺少 PE\\0\\0 签名");
		}
		return (false, "e_lfanew 异常: " + num3);
	}

	static AntiDumpProbe()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		LCBxqFWPby = new string[6] { "dbgshim", "mscordbi", "dbgeng", "dbghelp", "clrdbg", "vsjitdebugger" };
	}
}

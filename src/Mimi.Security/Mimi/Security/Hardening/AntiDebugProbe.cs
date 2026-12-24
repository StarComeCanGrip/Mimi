using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using Mimi.Security.Deobfuscation;

using Mimi.Security.Diagnostics;

namespace Mimi.Security.Hardening;

public static class AntiDebugProbe
{
	private static readonly string[] NfX8mrFyZR;

	public static ProbeReport Run(ProtectionLevel level, SecurityLog? log = null)
	{
		int num = 17;
		ProbeVerdict probeVerdict = default(ProbeVerdict);
		while (level != ProtectionLevel.Off)
		{
			List<ProbeFinding> list = new List<ProbeFinding>();
			bool flag = false;
			try
			{
				if (Debugger.IsAttached)
				{
					list.Add(new ProbeFinding("managed", "Debugger.IsAttached=true", Suspicious: false));
					flag = true;
				}
			}
			catch (Exception ex)
			{
				list.Add(new ProbeFinding("managed", "检查异常: " + ex.Message, Suspicious: false));
			}
			while (true)
			{
				try
				{
					if (qKB8F0HGZ1())
					{
						list.Add(new ProbeFinding("native", "IsDebuggerPresent=1", Suspicious: false));
						flag = true;
					}
				}
				catch (Exception ex2)
				{
					list.Add(new ProbeFinding("native", "检查异常: " + ex2.Message, Suspicious: false));
				}
				while (true)
				{
					IL_0180:
					try
					{
						if (KPb8EXFOEE(Process.GetCurrentProcess().Handle, out var flag2) && flag2)
						{
							list.Add(new ProbeFinding("remote", "CheckRemoteDebuggerPresent=1", Suspicious: false));
							flag = true;
						}
					}
					catch (Exception ex3)
					{
						list.Add(new ProbeFinding("remote", "检查异常: " + ex3.Message, Suspicious: false));
					}
					while (true)
					{
						IL_0205:
						string[] nfX8mrFyZR = NfX8mrFyZR;
						while (true)
						{
							IL_0200:
							int num2 = 0;
							while (true)
							{
								IL_023f:
								if (num2 < nfX8mrFyZR.Length)
								{
									string text = nfX8mrFyZR[num2];
									num = 24;
									while (true)
									{
										switch (num)
										{
										case 1005:
											break;
										case 8:
										case 9:
											goto end_IL_000b;
										case 1:
											goto IL_010b;
										case 10:
											goto end_IL_023f;
										case 0:
										case 14:
											goto IL_0180;
										case 16:
											goto end_IL_02dc;
										case 7:
											goto IL_0200;
										case 3:
											goto IL_0205;
										case 5:
											goto IL_021b;
										case 4:
											goto IL_0224;
										case 12:
											goto IL_0237;
										case 6:
										case 13:
											goto IL_023f;
										case 2:
											goto IL_024c;
										case 24:
											try
											{
												string environmentVariable = Environment.GetEnvironmentVariable(text);
												if (!string.IsNullOrWhiteSpace(environmentVariable))
												{
													if (!text.Contains("ENABLE", StringComparison.OrdinalIgnoreCase))
													{
														goto IL_0294;
													}
													if (!(environmentVariable.Trim() == "1"))
													{
														goto IL_0294;
													}
													list.Add(new ProbeFinding(text, "=1（可疑的 profiler 注入）", Suspicious: true));
												}
												goto end_IL_0252;
												IL_0294:
												if (!text.Contains("ENABLE", StringComparison.OrdinalIgnoreCase))
												{
													list.Add(new ProbeFinding(text, "已设置（可疑）", Suspicious: true));
												}
												end_IL_0252:;
											}
											catch
											{
											}
											num2++;
											goto IL_023f;
										case 17:
											goto end_IL_011a;
										case 15:
											goto IL_02e7;
										default:
											goto IL_02f9;
										}
										continue;
										end_IL_000b:
										break;
									}
								}
								try
								{
									if (Environment.GetEnvironmentVariable("DOTNET_DefaultDiagnosticPortSuspend") == "1")
									{
										list.Add(new ProbeFinding("diag-port", "诊断端口挂起等待调试器", Suspicious: true));
									}
								}
								catch
								{
								}
								goto IL_021b;
								IL_02e7:
								log?.Warn("antidebug", probeVerdict.ToString().ToUpperInvariant(), string.Join("; ", list.Select((ProbeFinding f) => f.Probe + "=" + f.Detail)));
								goto IL_010b;
								IL_010b:
								return new ProbeReport("antidebug", level, probeVerdict, list);
								IL_02fa:
								int num4;
								probeVerdict = (ProbeVerdict)num4;
								if (probeVerdict == ProbeVerdict.Clean)
								{
									goto IL_010b;
								}
								goto IL_02e7;
								IL_021b:
								if (!flag)
								{
									goto IL_0224;
								}
								goto IL_02f9;
								IL_02f9:
								num4 = 3;
								goto IL_02fa;
								IL_0224:
								if (list.Count > 0)
								{
									goto IL_0237;
								}
								goto IL_024c;
								IL_0237:
								probeVerdict = ProbeVerdict.Suspicious;
								goto IL_02e7;
								IL_024c:
								num4 = 1;
								goto IL_02fa;
								end_IL_023f:
								break;
							}
							break;
						}
						break;
					}
					break;
				}
				continue;
				end_IL_011a:
				break;
			}
			continue;
			end_IL_02dc:
			break;
		}
		return new ProbeReport("antidebug", level, ProbeVerdict.Disabled, Array.Empty<ProbeFinding>());
	}

	[DllImport("kernel32.dll", EntryPoint = "IsDebuggerPresent")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool qKB8F0HGZ1();

	[DllImport("kernel32.dll", EntryPoint = "CheckRemoteDebuggerPresent", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool KPb8EXFOEE(nint P_0, out bool P_1);

	static AntiDebugProbe()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		NfX8mrFyZR = new string[4] { "COR_ENABLE_PROFILING", "COR_PROFILER", "CORECLR_ENABLE_PROFILING", "CORECLR_PROFILER" };
	}
}

#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Startup;
using Mimi.Deobfuscation;
using MxClient.Core.Chat;

using MxClient.UI.Recovered;


using MxClient.Core;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Data.Update;
using MxClient.Core.Net;
using MxClient.Core.Pet;
using MxClient.Core.Replay;
using MxClient.Core.Server;
using MxClient.Core.Sniff;
using MxClient.Core.Update;
using MxClient.UI;
using MxClient.Core.Pet.Recovered;

using MxClient.Interop;


using MxClient.UI.Rendering;



using MxClient.Core.Server.Recovered;
using MxClient.UI.Layout;




using MxClient.Core.Diagnostics;
using MxClient.UI.Controls;




using MxClient.Core.Net.Recovered;

namespace MxClient.Startup;

internal static partial class ApplicationStartup
{
	[CompilerGenerated]
	private sealed class CallbackScope17_0
	{
		public string[] G0WHtMYwYos;

		public GameForm G53HtScgVyq;

		public System.Windows.Forms.Timer G8CHtxcO5YD;

		public CallbackScope17_0()
		{
		}

		static CallbackScope17_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope17_1
	{
		public GameForm vmrHtruBOq3;

		public System.Windows.Forms.Timer oWQHt5bR3Ee;

		public CallbackScope17_1()
		{
		}

		static CallbackScope17_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope28_0
	{
		public string PdAHtdn1DF5;

		public CallbackScope28_0()
		{
		}

		static CallbackScope28_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope33_0
	{
		public object IUBHt4l74ta;

		public long bnEHteJiU0F;

		public StreamWriter EstHti6XnPW;

		public Stopwatch xScHtFNykHu;

		public CallbackScope33_0()
		{
		}

		static CallbackScope33_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope37_0
	{
		public StringBuilder HZ2HtnGQaGZ;

		public CallbackScope37_0()
		{
		}

		internal void y0RHt7j0fM6(string s)
		{
			HZ2HtnGQaGZ.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
		}

		static CallbackScope37_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope38_0
	{
		public StringBuilder wCbHt38INms;

		public CallbackScope38_0()
		{
		}

		internal void XBCHtaj7QGG(string s)
		{
			wCbHt38INms.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
		}

		static CallbackScope38_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope39_0
	{
		public StringBuilder VIFHtlpnFu6;

		public CallbackScope39_0()
		{
		}

		internal void ddJHtVDf0yq(string s)
		{
			VIFHtlpnFu6.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
		}

		static CallbackScope39_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope40_0
	{
		public StringBuilder iDKHtq3948g;

		public int yHSHtvNkoam;

		public CallbackScope40_0()
		{
		}

		internal void KqwHtIEljJU(string s)
		{
			iDKHtq3948g.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
		}

		internal string aqPHtWvu8qu(string extra, ref CallbackScope40_1 P_1)
		{
			return "https://17roco.qq.com/cgi-bin/spirit_train?angel_uin=" + Uri.EscapeDataString(P_1.tEMHtBNiBLq.AngelUin) + "&angel_key=" + Uri.EscapeDataString(P_1.tEMHtBNiBLq.AngelKey) + "&time=" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + "&cmd=6&unkown=" + Uri.EscapeDataString(P_1.tEMHtBNiBLq.Unknown) + "&skey=" + Uri.EscapeDataString(P_1.tEMHtBNiBLq.Skey) + "&id=" + yHSHtvNkoam + extra;
		}

		static CallbackScope40_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CallbackScope40_1
	{
		public SpiritTrainCredentials tEMHtBNiBLq;
	}

	[CompilerGenerated]
	private sealed class CallbackScope41_0
	{
		public StringBuilder n9QHtZJirF5;

		public CallbackScope41_0()
		{
		}

		internal void rc1HtjcUHYj(string s)
		{
			n9QHtZJirF5.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
		}

		static CallbackScope41_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope42_0
	{
		public StringBuilder AddHtt31pSm;

		public string V52Htwcs0V2;

		public CallbackScope42_0()
		{
		}

		internal void qoiHtUt67hu(string s)
		{
			AddHtt31pSm.AppendLine(s);
		}

		static CallbackScope42_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope43_0
	{
		public StringBuilder zZbHtCNL9kB;
	}

	[CompilerGenerated]
	private sealed class CallbackScope44_0
	{
		public StringBuilder oYGHtXVBI9S;

		public CallbackScope44_0()
		{
		}

		internal void iM5HthcKxyj(string s)
		{
			oYGHtXVBI9S.AppendLine(DateTime.Now.ToString("HH:mm:ss") + " " + s);
		}

		static CallbackScope44_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope49_0
	{
		public List<MicroOperationPet> HkoHtQagg2b;

		public CallbackScope49_0()
		{
		}

		static CallbackScope49_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope50_0
	{
		public string[] WtoHt2N5hLB;

		public CallbackScope50_0()
		{
		}

		static CallbackScope50_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope52_0
	{
		public string rvpHtktZDRF;

		public Form aYmHtp0BYjS;

		public CallbackScope52_0()
		{
		}

		static CallbackScope52_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope55_0
	{
		public List<string> PwQHtsNksFP;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope56_0
	{
		public string dRwHtT8WT8P;
	}

	[CompilerGenerated]
	private static AppConfig currentConfig;

	[CompilerGenerated]
	private static RocoApi gameApi;

	internal static bool MainWindowStarted;

	internal static bool ifv6gjersF;

	private static string? startupStage;

	[SpecialName]
	[CompilerGenerated]
	internal static AppConfig GetConfig()
	{
		return currentConfig;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void SetConfig(AppConfig P_0)
	{
		currentConfig = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static RocoApi GetGameApi()
	{
		return gameApi;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void SetGameApi(RocoApi P_0)
	{
		gameApi = P_0;
	}

	[SpecialName]
	internal static int GetWindowSlot()
	{
		return AppConfig.gWZyIBEQE4c();
	}

	[STAThread]
	private static int Main(string[] P_0)
	{
		EmbeddedAssemblyResolver.kLjw4iIsCLsZtxc4lksN0j();
		if (P_0.Length >= 3 && P_0[0] == "--export-replay-video")
		{
			try
			{
				MxClient.Core.Media.FastReplayVideoExporter.ExportAsync(P_0[1], P_0[2],
					P_0.Contains("--mirror"), CancellationToken.None).GetAwaiter().GetResult();
				return 0;
			}
			catch (Exception ex)
			{
				File.WriteAllText(P_0[2] + ".error.txt", ex.ToString());
				return 1;
			}
		}
		if (P_0.Length == 0)
		{
			startupStage = "初始化";
		}
		try
		{
			return RunCommandLine(P_0);
		}
		catch (Exception ex) when (startupStage != null)
		{
			ReportStartupFailure(startupStage, ex);
			return 1;
		}
	}

	internal static void ReportStartupFailure(string P_0, Exception P_1)
	{
		ExceptionDiagnostics.mnOgxveYiC5(P_1, "launcher_startup", true);
		Exception baseException = P_1.GetBaseException();
		string text = $"奶龙在「{P_0}」时未能启动。\n{baseException.GetType().Name}（0x{baseException.HResult:X8}）\n请把这个窗口截图发给客服。";
		ShowNativeMessage(IntPtr.Zero, text, "奶龙微端 · 启动失败", 65552u);
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "MessageBoxW", ExactSpelling = true)]
	private static extern int ShowNativeMessage(nint P_0, string P_1, string P_2, uint P_3);

	private static int RunCommandLine(string[] P_0)
	{
		CallbackScope17_0 CS_0024_003C_003E8__locals134 = new CallbackScope17_0();
		CS_0024_003C_003E8__locals134.G0WHtMYwYos = P_0;
		if (CS_0024_003C_003E8__locals134.G0WHtMYwYos != null && CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length == 1)
		{
			if (CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--game-flash-print-guard")
			{
				// Retired helper: exit without starting a second message loop.
				return 0;
			}
		}
		MimiServerConfig.ConfigAccessor = () => GetConfig();
		bool flag;
		if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length == 0 || !CS_0024_003C_003E8__locals134.G0WHtMYwYos[0].StartsWith("--tianji-hosts-", StringComparison.OrdinalIgnoreCase))
		{
			if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--rife-worker")
			{
				return RifeInferenceWorkerHost.nymgMc03ufO(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
			}
			try
			{
				AppDomain.CurrentDomain.ProcessExit += delegate
				{
					int num3 = 2;
					while (true)
					{
						switch (num3)
						{
						case 990:
							continue;
						case 2:
							try
							{
								ResourceProxyController.pAlguk56I1k();
							}
							catch
							{
							}
							break;
						case 0:
							return;
						}
						break;
					}
					try
					{
						HostsPatch.Remove();
					}
					catch
					{
					}
				};
				if (HostsPatch.HealIfStale())
				{
					Trace.WriteLine("[hosts] 清理上次异常退出的 hosts 残留");
				}
			}
			catch
			{
			}
			if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length == 0 || !(CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--apply-update"))
			{
				SelfUpdate.CleanupOldDownloads();
				if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Any((string a) => a.Equals("relay", StringComparison.OrdinalIgnoreCase)))
				{
					Environment.SetEnvironmentVariable("TIANJI_RELAY", "1");
				}
				if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Any((string a) => a.Equals("game-relay", StringComparison.OrdinalIgnoreCase)))
				{
					Environment.SetEnvironmentVariable("TIANJI_GAME_RELAY", "1");
				}
				flag = CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0;
				if (flag)
				{
					string text = CS_0024_003C_003E8__locals134.G0WHtMYwYos[0];
					bool flag2 = ((text == "--live" || text == "live") ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					return DwiGCuUiYx(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
				}
				if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--shot")
				{
					return Shot(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
				}
				if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--shot-stats")
				{
					return uwnGc7VbPC(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
				}
				if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--shot-basic")
				{
					return tyFGLG5Grb(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
				}
				if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length == 0)
				{
				}
				else if (CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--shot-chat")
				{
					return QtwGrkbyKf(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
				}
				if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--license-test")
				{
					return q1JGwPH9Dp(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
				}
				if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length == 0 || !(CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--shot-float"))
				{
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--flash-probe")
					{
						return lZnG8jJ5pP(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--shot-battle")
					{
						return vX7GJMOUfH(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--shot-routine")
					{
						return Gl1GBNNrIq(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0)
					{
						if (CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--shot-pet")
						{
							return sADGvZGdb2(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
						}
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--shot-pressure")
					{
						return GTxGjSPinP(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--scan-cred")
					{
						return D4JGIWytve(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--train-query")
					{
						return g4vGWftkbS(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--train-items")
					{
						return zmoGqmTRbn(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--spirit-probe")
					{
						return rBYGiUxQxv(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--spirit-train")
					{
						return FS7GFWrGi2(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--spirit-c6")
					{
						return yGfG7IfC2H(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--spirit-c6x")
					{
						return paMGnQx93J(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--spirit-dump")
					{
						return tK1G3KIf97(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--spirit-enum")
					{
						return t4eGlYN9nS(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--spirit-c5")
					{
						return qsJGVZOEPl(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--spirit-forget")
					{
						return ctvGaq2Un8(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0)
					{
						if (CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--shot-broadcast")
						{
							return mbVGereFsm(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
						}
					}
					flag = CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0;
					if (flag)
					{
						string text = CS_0024_003C_003E8__locals134.G0WHtMYwYos[0];
						bool flag2 = ((text == "--launcher-shot" || text == "--shot-launcher") ? true : false);
						flag = flag2;
					}
					if (flag)
					{
						return feWGxo5rtH(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
					}
					try
					{
						PetTalentCache.Pw9yY6XEYyI(Enumerable.Range(1, 160));
					}
					catch
					{
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length > 1 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--shot-broadcast")
					{
						return HLSGMi5EJR(CS_0024_003C_003E8__locals134.G0WHtMYwYos[1]);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length > 1 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--replay-dump")
					{
						return Ef1G4ab2lV(CS_0024_003C_003E8__locals134.G0WHtMYwYos[1]);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length > 1 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--capture")
					{
						int result = 0;
						string text2 = CS_0024_003C_003E8__locals134.G0WHtMYwYos.Skip(2).FirstOrDefault((string a) => a.StartsWith("--seconds=", StringComparison.Ordinal));
						if (text2 != null)
						{
							string text = text2;
							int length = "--seconds=".Length;
							int.TryParse(text.Substring(length, text.Length - length), out result);
						}
						return xwbGdAy0Yc(CS_0024_003C_003E8__locals134.G0WHtMYwYos[1], result);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length > 1 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--wpe-check")
					{
						return MDgGYaSSU2(CS_0024_003C_003E8__locals134.G0WHtMYwYos[1]);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length > 1 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--start-dump")
					{
						return fUFGoXBtNu(CS_0024_003C_003E8__locals134.G0WHtMYwYos[1]);
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--login")
					{
						CallbackScope17_1 CS_0024_003C_003E8__locals131 = new CallbackScope17_1();
						SetConfig(AppConfig.Load());
						ConfigureWindowsForms(GetConfig());
						SetGameApi(new RocoApi(GetConfig()));
						LegacyBrowserFeatureControl.Yb86uOd76T();
						CS_0024_003C_003E8__locals131.vmrHtruBOq3 = GameForm.ForLogin();
						if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Any((string a) => a.Equals("demo", StringComparison.OrdinalIgnoreCase)))
						{
							CS_0024_003C_003E8__locals131.oWQHt5bR3Ee = new System.Windows.Forms.Timer
							{
								Interval = 2500
							};
							CS_0024_003C_003E8__locals131.oWQHt5bR3Ee.Tick += delegate
							{
								CS_0024_003C_003E8__locals131.oWQHt5bR3Ee.Stop();
								CS_0024_003C_003E8__locals131.vmrHtruBOq3.u2SIunYtux();
							};
							CS_0024_003C_003E8__locals131.oWQHt5bR3Ee.Start();
						}
						Application.Run(CS_0024_003C_003E8__locals131.vmrHtruBOq3);
						return 0;
					}
					if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 0 && CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--ui")
					{
						SetConfig(AppConfig.Load());
						ConfigureWindowsForms(GetConfig());
						SetGameApi(new RocoApi(GetConfig()));
						bool flag3 = CS_0024_003C_003E8__locals134.G0WHtMYwYos.Any((string a) => a.Equals("browser", StringComparison.OrdinalIgnoreCase));
						CS_0024_003C_003E8__locals134.G53HtScgVyq = new GameForm(new LoginTicket("0", "0", "", "", "", ""), !flag3);
						if (CS_0024_003C_003E8__locals134.G0WHtMYwYos.Any((string a) => a.Equals("battle", StringComparison.OrdinalIgnoreCase)))
						{
							CS_0024_003C_003E8__locals134.G8CHtxcO5YD = new System.Windows.Forms.Timer
							{
								Interval = 1500
							};
							CS_0024_003C_003E8__locals134.G8CHtxcO5YD.Tick += delegate
							{
								CS_0024_003C_003E8__locals134.G8CHtxcO5YD.Stop();
								CS_0024_003C_003E8__locals134.G53HtScgVyq.c1MnfWX96X(CS_0024_003C_003E8__locals134.G0WHtMYwYos.FirstOrDefault((string a) => a.EndsWith(".json")) ?? "protocol/combat/stream8_battle.json");
							};
							CS_0024_003C_003E8__locals134.G8CHtxcO5YD.Start();
						}
						Application.Run(CS_0024_003C_003E8__locals134.G53HtScgVyq);
						return 0;
					}
					startupStage = "分配多开窗口";
					int num2;
					using Mutex mutex = TryAcquireWindowSlot(out num2);
					if (mutex == null)
					{
						ShowNativeMessage(IntPtr.Zero, $"已打开 {10} 个奶龙微端。请先关闭一个窗口，再打开新的窗口。", "奶龙微端 · 多开", 65600u);
						return 0;
					}
					try
					{
						return RunDesktop(CS_0024_003C_003E8__locals134.G0WHtMYwYos, num2);
					}
					finally
					{
						mutex.ReleaseMutex();
					}
				}
				return LJZGD9EKn2(CS_0024_003C_003E8__locals134.G0WHtMYwYos);
			}
			bool flag4 = CS_0024_003C_003E8__locals134.G0WHtMYwYos.Any((string a) => a.Equals("--quiet", StringComparison.OrdinalIgnoreCase));
			return AutoUpdate.ApplyFromCommandLine(CS_0024_003C_003E8__locals134.G0WHtMYwYos, flag4 ? null : ((Action<string>)delegate(string text3)
			{
				try
				{
					MessageBox.Show(text3, "奶龙微端 · 自动更新", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
				catch
				{
				}
			}));
		}
		flag = CS_0024_003C_003E8__locals134.G0WHtMYwYos.Length != 2;
		if (!flag)
		{
			string text = CS_0024_003C_003E8__locals134.G0WHtMYwYos[0];
			bool flag2 = ((text == "--tianji-hosts-add" || text == "--tianji-hosts-remove") ? true : false);
			flag = !flag2;
		}
		if (!flag)
		{
			if (int.TryParse(CS_0024_003C_003E8__locals134.G0WHtMYwYos[1], out var result2) && result2 > 0)
			{
				return HostsPatch.RunHelper(CS_0024_003C_003E8__locals134.G0WHtMYwYos[0] == "--tianji-hosts-add", result2);
			}
		}
		return 64;
	}

	private static Mutex? TryAcquireWindowSlot(out int P_0)
	{
		P_0 = 1;
		while (P_0 <= 10)
		{
			Mutex mutex = new Mutex(initiallyOwned: false, "Tianji.Slot" + P_0);
			try
			{
				if (mutex.WaitOne(0))
				{
					return mutex;
				}
			}
			catch (AbandonedMutexException)
			{
				return mutex;
			}
			mutex.Dispose();
			P_0++;
		}
		P_0 = 0;
		return null;
	}

	private static int fUFGoXBtNu(string P_0)
	{
		int num = 1;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default(DefaultInterpolatedStringHandler);
		while (true)
		{
			if (!File.Exists(P_0))
			{
				Console.WriteLine("no file: " + P_0);
				break;
			}
			while (true)
			{
				IL_005e:
				IEnumerator<string> enumerator = File.ReadLines(P_0).GetEnumerator();
				num = 10;
				while (true)
				{
					switch (num)
					{
					case 991:
						break;
					case 1:
						goto end_IL_0007;
					default:
						return 2;
					case 3:
						goto end_IL_002f;
					case 0:
						goto IL_005e;
					case 10:
						try
						{
							while (enumerator.MoveNext())
							{
								string current = enumerator.Current;
								if (!current.Contains("0B0001"))
								{
									continue;
								}
								try
								{
									using JsonDocument jsonDocument = JsonDocument.Parse(current);
									JsonElement rootElement = jsonDocument.RootElement;
									if (!rootElement.TryGetProperty("cmd", out var value))
									{
										goto IL_0267;
									}
									object obj = value.GetString();
									goto IL_02f6;
									IL_02f6:
									string text = (string)obj;
									if (text == null)
									{
										continue;
									}
									while (text.Equals("0x0B0001", StringComparison.OrdinalIgnoreCase))
									{
										while (true)
										{
											IL_01af:
											if (!rootElement.TryGetProperty("hex", out var value2))
											{
												goto IL_01ed;
											}
											object obj2 = value2.GetString();
											goto IL_0304;
											IL_01ed:
											obj2 = null;
											goto IL_0304;
											IL_0304:
											string text2 = (string)obj2;
											while (!string.IsNullOrEmpty(text2))
											{
												StartResponse startResponse = CombatCodec.DecodeStartResponse(Convert.FromHexString(text2));
												int num2 = 30;
												while (true)
												{
													switch (num2)
													{
													case 1010:
														break;
													case 11:
														defaultInterpolatedStringHandler.AppendLiteral(" my=");
														defaultInterpolatedStringHandler.AppendFormatted(startResponse.MyInfo.Id);
														goto case 13;
													case 22:
														Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
														goto case 21;
													default:
														return 0;
													case 5:
														goto end_IL_0095;
													case 9:
													case 12:
														goto IL_01af;
													case 4:
														defaultInterpolatedStringHandler.AppendFormatted(startResponse.MyInfo.Talents.Count);
														defaultInterpolatedStringHandler.AppendLiteral(" rival.talents=");
														goto case 0;
													case 8:
														defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 3);
														goto case 17;
													case 3:
														goto IL_01ed;
													case 17:
														defaultInterpolatedStringHandler.AppendLiteral("my.spirits=");
														defaultInterpolatedStringHandler.AppendFormatted(startResponse.MyInfo.Spirits.Count);
														goto case 2;
													case 13:
														defaultInterpolatedStringHandler.AppendLiteral(" rival=");
														defaultInterpolatedStringHandler.AppendFormatted(startResponse.RivalInfo.Id);
														goto case 10;
													case 2:
														defaultInterpolatedStringHandler.AppendLiteral(" my.talents=");
														goto case 4;
													case 20:
														defaultInterpolatedStringHandler.AppendLiteral(" combatType=");
														defaultInterpolatedStringHandler.AppendFormatted(startResponse.CombatType);
														goto case 11;
													case 19:
														goto IL_0267;
													case 10:
														Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
														goto case 8;
													case 1:
														defaultInterpolatedStringHandler.AppendLiteral("code=");
														goto case 18;
													case 30:
														defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 4);
														goto case 1;
													case 0:
														defaultInterpolatedStringHandler.AppendFormatted(startResponse.RivalInfo.Talents.Count);
														goto case 22;
													case 6:
														goto IL_02ba;
													case 18:
														defaultInterpolatedStringHandler.AppendFormatted(startResponse.Code.Code);
														num2 = 20;
														goto case 20;
													case 7:
													case 16:
														goto end_IL_018e;
													case 21:
														Console.WriteLine("my talents: " + string.Join(",", startResponse.MyInfo.Talents.Select((TalentInfo t) => t.Type)));
														Console.WriteLine("rival talents: " + string.Join(",", startResponse.RivalInfo.Talents.Select((TalentInfo t) => t.Type)));
														goto case 14;
													case 14:
														Console.WriteLine("my spirits: " + string.Join(",", startResponse.MyInfo.Spirits.Select(delegate(SpiritInfo x)
														{
															DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 2);
															defaultInterpolatedStringHandler2.AppendLiteral("#");
															defaultInterpolatedStringHandler2.AppendFormatted(x.Index);
															defaultInterpolatedStringHandler2.AppendLiteral(":");
															defaultInterpolatedStringHandler2.AppendFormatted(x.Id);
															return defaultInterpolatedStringHandler2.ToStringAndClear();
														})));
														goto default;
													}
													continue;
													end_IL_0095:
													break;
												}
												continue;
												end_IL_018e:
												break;
											}
											break;
										}
										break;
										IL_02ba:;
									}
									goto end_IL_0087;
									IL_0267:
									obj = null;
									goto IL_02f6;
									end_IL_0087:;
								}
								catch (Exception ex)
								{
									Console.WriteLine("err " + ex.Message);
								}
							}
						}
						finally
						{
							enumerator?.Dispose();
						}
						Console.WriteLine("no 0x0B0001 frame");
						goto default;
					}
					continue;
					end_IL_0007:
					break;
				}
				break;
			}
			continue;
			end_IL_002f:
			break;
		}
		return 1;
	}

	private static int HLSGMi5EJR(string P_0)
	{
		RecoveredApplicationConfiguration.Initialize();
		SetConfig(AppConfig.Load());
		BattleBroadcast battleBroadcast = new BattleBroadcast();
		battleBroadcast.Append("===Round:1===");
		battleBroadcast.Append("我方\"煌明火王\"先手发动\"霞云摇岳\"且暴击!");
		battleBroadcast.Append("对方\"蹒跚种子\"后手发动\"缠绕打击\"");
		battleBroadcast.Append("[状态] 我方 #14 3  ｜  对方 束缚 2");
		battleBroadcast.Append("===Round:2===");
		battleBroadcast.Append("对方\"蹒跚种子\"先手发动\"寄生种子\"");
		battleBroadcast.Append("[状态] 我方 #14 2  ｜  对方 束缚 1 寄生 3");
		using BattleReportForm hUn7ZyLnkmaeHu2lBNT = new BattleReportForm(battleBroadcast);
		hUn7ZyLnkmaeHu2lBNT.StartPosition = FormStartPosition.Manual;
		hUn7ZyLnkmaeHu2lBNT.Location = new Point(-4000, -4000);
		hUn7ZyLnkmaeHu2lBNT.Show();
		Application.DoEvents();
		using Bitmap bitmap = new Bitmap(hUn7ZyLnkmaeHu2lBNT.Width, hUn7ZyLnkmaeHu2lBNT.Height);
		hUn7ZyLnkmaeHu2lBNT.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
		bitmap.Save(P_0, ImageFormat.Png);
		hUn7ZyLnkmaeHu2lBNT.Close();
		return 0;
	}

	private static int Shot(string[] args)
	{
		int num = 4;
		while (true)
		{
			if (args.Length <= 1)
			{
				goto IL_007f;
			}
			object path = args[1];
			goto IL_01b8;
			IL_007f:
			path = Path.Combine(AppContext.BaseDirectory, "shot.png");
			goto IL_01b8;
			IL_01b8:
			string fullPath = Path.GetFullPath((string)path);
			while (true)
			{
				IL_00a4:
				RecoveredApplicationConfiguration.Initialize();
				while (true)
				{
					SetConfig(AppConfig.Load());
					while (true)
					{
						IL_0093:
						SetGameApi(new RocoApi(GetConfig()));
						GameForm gameForm = new GameForm(new LoginTicket("0", "0", "", "", "", ""), chromeOnly: true);
						num = 11;
						while (true)
						{
							switch (num)
							{
							case 992:
								break;
							default:
								goto end_IL_0007;
							case 4:
								goto end_IL_0036;
							case 3:
								goto IL_007f;
							case 0:
								goto IL_0093;
							case 2:
								goto IL_00a4;
							case 11:
								try
								{
									gameForm.PrepareSnapshot();
									gameForm.StartPosition = FormStartPosition.Manual;
									gameForm.Location = new Point(-4000, -4000);
									gameForm.Show();
									Application.DoEvents();
									Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
									using (Bitmap bitmap = new Bitmap(gameForm.ClientSize.Width, gameForm.ClientSize.Height))
									{
										gameForm.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
										bitmap.Save(fullPath, ImageFormat.Png);
									}
									gameForm.Close();
									File.WriteAllText(fullPath + ".ok", DateTime.Now.ToString("s"));
									int result = 0;
									return result;
								}
								finally
								{
									((IDisposable)gameForm)?.Dispose();
								}
							}
							continue;
							end_IL_0007:
							break;
						}
						break;
					}
					continue;
					end_IL_0036:
					break;
				}
				break;
			}
		}
	}

	private static void ConfigureWindowsForms(AppConfig P_0)
	{
		Application.EnableVisualStyles();
		HighDpiMode highDpiMode;
		switch (DpiPolicy.Resolve(P_0.UiAutoScale, Environment.GetEnvironmentVariable("TIANJI_DPI")))
		{
		case DpiChoice.System:
			highDpiMode = HighDpiMode.SystemAware;
			break;
		default:
			highDpiMode = HighDpiMode.SystemAware;
			break;
		case DpiChoice.PerMonitor:
			highDpiMode = HighDpiMode.PerMonitorV2;
			break;
		case DpiChoice.Unaware:
		{
			highDpiMode = HighDpiMode.DpiUnaware;
			break;
		}
		case DpiChoice.UnawareGdiScaled:
			highDpiMode = HighDpiMode.DpiUnawareGdiScaled;
			break;
		}
		Application.SetHighDpiMode(highDpiMode);
		Application.SetCompatibleTextRenderingDefault(DpiTextMetrics.NGQyMGsQ7fy());
	}

	private static int feWGxo5rtH(string[] P_0)
	{
float result = default;
		string fullPath = Path.GetFullPath((P_0.Length > 1) ? P_0[1] : Path.Combine(AppContext.BaseDirectory, "launcher.png"));
		RecoveredApplicationConfiguration.Initialize();
		SetConfig(AppConfig.Load());
		SetGameApi(new RocoApi(GetConfig()));
		int result2 = default(int);
		using (LauncherForm launcherForm = new LauncherForm())
		{
			launcherForm.rkbkwdWYJV(1f);
			if (P_0.Length > 2)
			{
				goto IL_00e4;
			}
			goto IL_0146;
			IL_00e4:
			result = default(float);
			if (float.TryParse(P_0[2], NumberStyles.Float, CultureInfo.InvariantCulture, out result))
			{
				goto IL_00fc;
			}
			goto IL_0146;
			IL_0146:
			while (true)
			{
				IL_0146_2:
				launcherForm.uSGkRX6lCr = ((P_0.Length > 3) ? P_0[3] : "verify");
				launcherForm.StartPosition = FormStartPosition.Manual;
				while (true)
				{
					launcherForm.Location = new Point(-4000, -4000);
					launcherForm.Show();
					while (true)
					{
						IL_0092:
						Application.DoEvents();
						Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
						Bitmap bitmap = new Bitmap(launcherForm.Width, launcherForm.Height);
						while (true)
						{
							IL_00a3:
							try
							{
								launcherForm.DrawToBitmap(bitmap, new Rectangle(0, 0, launcherForm.Width, launcherForm.Height));
								bitmap.Save(fullPath, ImageFormat.Png);
							}
							finally
							{
								((IDisposable)bitmap)?.Dispose();
							}
							while (true)
							{
								IL_0107:
								launcherForm.Close();
								int num2 = 16;
								while (true)
								{
									switch (num2)
									{
									case 996:
										break;
									case 16:
										result2 = 0;
										return result2;
									case 4:
										goto end_IL_0014;
									case 6:
										goto IL_0092;
									case 5:
										goto IL_00a3;
									case 0:
										goto end_IL_0066;
									case 3:
										goto IL_00fc;
									case 7:
										goto IL_0107;
									default:
										goto IL_0146_2;
									case 8:
										goto end_IL_0005;
									}
									continue;
									end_IL_0014:
									break;
								}
								break;
							}
							break;
						}
						break;
					}
					continue;
					end_IL_0066:
					break;
				}
				break;
			}
			goto IL_00e4;
			IL_00fc:
			if (result > 0f)
			{
				launcherForm.rkbkwdWYJV(result);
			}
			goto IL_0146;
			end_IL_0005:;
		}
		return result2;
	}

	private static int uwnGc7VbPC(string[] P_0)
	{
		string fullPath = Path.GetFullPath((P_0.Length > 1) ? P_0[1] : Path.Combine(AppContext.BaseDirectory, "stats.png"));
		RecoveredApplicationConfiguration.Initialize();
		SetConfig(AppConfig.Load());
		SetGameApi(new RocoApi(GetConfig()));
		using GameForm gameForm = new GameForm(new LoginTicket("0", "0", "", "", "", ""), chromeOnly: true);
		gameForm.PrepareSnapshot();
		while (true)
		{
			gameForm.DemoStats();
			gameForm.StartPosition = FormStartPosition.Manual;
			int num2 = 4;
			while (true)
			{
				IL_00bf:
				gameForm.Location = new Point(-4000, -4000);
				while (true)
				{
					IL_00e5:
					gameForm.Show();
					Application.DoEvents();
					while (true)
					{
						IL_00d7:
						Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
						while (true)
						{
							IL_0072:
							Size clientSize = gameForm.ClientSize;
							while (true)
							{
								IL_00ee:
								int width = clientSize.Width;
								clientSize = gameForm.ClientSize;
								Bitmap bitmap = new Bitmap(width, clientSize.Height);
								while (true)
								{
									IL_007d:
									try
									{
										gameForm.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
										bitmap.Save(fullPath, ImageFormat.Png);
									}
									finally
									{
										((IDisposable)bitmap)?.Dispose();
									}
									gameForm.Close();
									num2 = 14;
									while (true)
									{
										switch (num2)
										{
										case 994:
											break;
										case 14:
											return 0;
										case 1:
											goto end_IL_0012;
										case 2:
											goto IL_0072;
										case 5:
											goto IL_007d;
										case 4:
											goto IL_00bf;
										case 0:
											goto IL_00d7;
										default:
											goto IL_00e5;
										case 3:
											goto IL_00ee;
										}
										continue;
										end_IL_0012:
										break;
									}
									break;
								}
								break;
							}
							break;
						}
						break;
					}
					break;
				}
				break;
			}
		}
	}

	private static int QtwGrkbyKf(string[] P_0)
	{
		string fullPath = Path.GetFullPath((P_0.Length > 1) ? P_0[1] : Path.Combine(AppContext.BaseDirectory, "chat.png"));
		RecoveredApplicationConfiguration.Initialize();
		SetConfig(AppConfig.Load());
		Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
		ChatSession aNITERHnBj9eyF2HWTIC2 = new ChatSession(132456685u, 2841808290u, "青柠", ChatPrivacyPolicy.RQJHnKnlQY7(2841808290u), DateTimeOffset.UtcNow.ToUnixTimeSeconds());
		aNITERHnBj9eyF2HWTIC2.ckQHnUG7EH0("青柠", new(bool, string)[3]
		{
			(false, "你好，这局好好打"),
			(true, "嗯，先手让你"),
			(false, "谢谢～下局还找你")
		});
		using (ChatForm pIGQQQy4RXBPUAgnVLlQ = new ChatForm(aNITERHnBj9eyF2HWTIC2))
		{
			pIGQQQy4RXBPUAgnVLlQ.StartPosition = FormStartPosition.Manual;
			pIGQQQy4RXBPUAgnVLlQ.Location = new Point(-4000, -4000);
			pIGQQQy4RXBPUAgnVLlQ.Show();
			Application.DoEvents();
			Thread.Sleep(150);
			Application.DoEvents();
			using Bitmap bitmap = new Bitmap(pIGQQQy4RXBPUAgnVLlQ.Width, pIGQQQy4RXBPUAgnVLlQ.Height);
			pIGQQQy4RXBPUAgnVLlQ.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
			bitmap.Save(fullPath, ImageFormat.Png);
			pIGQQQy4RXBPUAgnVLlQ.Close();
		}
		using (PeerPresenceToastForm mT64lRyia8JD2HF3mILH = new PeerPresenceToastForm())
		{
			mT64lRyia8JD2HF3mILH.OkTyiVogVdK("青柠", ChatPrivacyPolicy.RQJHnKnlQY7(2841808290u), true);
			mT64lRyia8JD2HF3mILH.StartPosition = FormStartPosition.Manual;
			mT64lRyia8JD2HF3mILH.Location = new Point(-4000, -4000);
			mT64lRyia8JD2HF3mILH.Show();
			Application.DoEvents();
			Thread.Sleep(100);
			Application.DoEvents();
			using Bitmap bitmap2 = new Bitmap(mT64lRyia8JD2HF3mILH.Width, mT64lRyia8JD2HF3mILH.Height);
			mT64lRyia8JD2HF3mILH.DrawToBitmap(bitmap2, new Rectangle(0, 0, bitmap2.Width, bitmap2.Height));
			bitmap2.Save(Path.Combine(Path.GetDirectoryName(fullPath), Path.GetFileNameWithoutExtension(fullPath) + "-peer.png"), ImageFormat.Png);
			mT64lRyia8JD2HF3mILH.Close();
		}
		return 0;
	}

	[DllImport("user32.dll", EntryPoint = "PrintWindow")]
	private static extern bool jO3G54T2Ld(nint P_0, nint P_1, uint P_2);

	private static int tyFGLG5Grb(string[] P_0)
	{
		CallbackScope28_0 CS_0024_003C_003E8__locals3 = new CallbackScope28_0();
		string fullPath = Path.GetFullPath((P_0.Length > 1) ? P_0[1] : Path.Combine(AppContext.BaseDirectory, "basic.png"));
		int result = default(int);
		while (true)
		{
			RecoveredApplicationConfiguration.Initialize();
			while (true)
			{
				SetConfig(AppConfig.Load());
				while (true)
				{
					IL_020a:
					SetGameApi(new RocoApi(GetConfig()));
					while (true)
					{
						GameForm gameForm = new GameForm(new LoginTicket("0", "0", "", "", "", ""), chromeOnly: true);
						int num = 12;
						while (true)
						{
							switch (num)
							{
							case 992:
								break;
							case 2:
								goto end_IL_0004;
							case 3:
								return result;
							default:
								goto end_IL_0044;
							case 1:
								goto end_IL_0080;
							case 12:
								try
								{
									gameForm.PrepareSnapshot();
									gameForm.ShowBasicSettings();
									gameForm.StartPosition = FormStartPosition.Manual;
									gameForm.Location = new Point(-4000, -4000);
									gameForm.Show();
									Application.DoEvents();
									CS_0024_003C_003E8__locals3.PdAHtdn1DF5 = P_0.Skip(1).FirstOrDefault((string a) => a.StartsWith("--note=", StringComparison.Ordinal));
									if (CS_0024_003C_003E8__locals3.PdAHtdn1DF5 != null)
									{
										Task.Run(delegate
										{
											string text = CS_0024_003C_003E8__locals3.PdAHtdn1DF5;
											int length = "--note=".Length;
											GameData.SetUpdateNote(text.Substring(length, text.Length - length));
										}).Wait(TimeSpan.FromSeconds(2.0));
									}
									Thread.Sleep(200);
									Application.DoEvents();
									Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
									using (Bitmap bitmap = new Bitmap(gameForm.ClientSize.Width, gameForm.ClientSize.Height))
									{
										gameForm.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
										bitmap.Save(fullPath, ImageFormat.Png);
									}
									gameForm.Close();
									return 0;
								}
								finally
								{
									((IDisposable)gameForm)?.Dispose();
								}
							case 0:
								goto IL_020a;
							}
							continue;
							end_IL_0004:
							break;
						}
						continue;
						end_IL_0044:
						break;
					}
					break;
				}
				continue;
				end_IL_0080:
				break;
			}
		}
	}

	private static int lZnG8jJ5pP(string[] P_0)
	{
		int num = 2;
		int num4 = default(int);
		bool value2 = default(bool);
		int num3 = default(int);
		while (true)
		{
			if (P_0.Length <= 1)
			{
				goto IL_0336;
			}
			object path = P_0[1];
			goto IL_0353;
			IL_0336:
			path = Path.Combine(AppContext.BaseDirectory, "flash_probe.txt");
			goto IL_0353;
			IL_0353:
			string fullPath = Path.GetFullPath((string)path);
			RecoveredApplicationConfiguration.Initialize();
			while (true)
			{
				IL_0329:
				List<string> list = new List<string>();
				num = 10;
				while (true)
				{
					switch (num)
					{
					case 991:
						break;
					case 2:
						goto end_IL_0007;
					case 3:
						File.WriteAllLines(fullPath, list);
						return 0;
					case 10:
						try
						{
							using Form form = new Form
							{
								Text = "flash probe",
								Width = 480,
								Height = 320,
								ShowInTaskbar = false,
								StartPosition = FormStartPosition.Manual,
								Location = new Point(-4000, -4000)
							};
							FlashActiveXHost bLK2nb4ypOAMgOcw5st = new FlashActiveXHost
							{
								Dock = DockStyle.Fill
							};
							while (true)
							{
								form.Controls.Add(bLK2nb4ypOAMgOcw5st);
								while (true)
								{
									form.Show();
									int num2 = 21;
									while (true)
									{
										Application.DoEvents();
										Thread.Sleep(300);
										while (true)
										{
											IL_026c:
											Application.DoEvents();
											while (true)
											{
												list.Add("ready=" + bLK2nb4ypOAMgOcw5st.EdH4C2Oew8());
												num2 = 8;
												while (true)
												{
													switch (num2)
													{
													case 1001:
														break;
													case 12:
														list.Add($"ScaleMode int {num4}: set={value2} get={bLK2nb4ypOAMgOcw5st.f9j4uyS6ZE("ScaleMode")}");
														num4++;
														goto case 9;
													case 2:
														goto end_IL_00ac;
													case 8:
														num3 = 0;
														goto case 7;
													case 21:
														goto end_IL_016e;
													case 11:
														goto end_IL_019b;
													case 6:
														value2 = bLK2nb4ypOAMgOcw5st.VSe40MR9nt("ScaleMode", num4);
														goto case 12;
													case 1:
														goto end_IL_01a5;
													case 0:
														num4 = 0;
														goto case 9;
													default:
														if (num3 > 6)
														{
															goto case 0;
														}
														goto case 7;
													case 7:
													{
														bool value = bLK2nb4ypOAMgOcw5st.VSe40MR9nt("Quality", num3);
														list.Add($"Quality int {num3}: set={value} get={bLK2nb4ypOAMgOcw5st.f9j4uyS6ZE("Quality")}");
														goto case 10;
													}
													case 3:
														goto IL_026c;
													case 9:
														if (num4 <= 3)
														{
															goto case 6;
														}
														goto case 4;
													case 10:
														num3++;
														num2 = 13;
														goto default;
													case 4:
														list.Add("final Quality=" + bLK2nb4ypOAMgOcw5st.f9j4uyS6ZE("Quality")?.ToString() + " ScaleMode=" + bLK2nb4ypOAMgOcw5st.f9j4uyS6ZE("ScaleMode"));
														form.Close();
														goto end_IL_0236;
													case 5:
														goto end_IL_0236;
													}
													continue;
													end_IL_00ac:
													break;
												}
												continue;
												end_IL_016e:
												break;
											}
											break;
										}
										continue;
										end_IL_019b:
										break;
									}
									continue;
									end_IL_01a5:
									break;
								}
								continue;
								end_IL_0236:
								break;
							}
						}
						catch (Exception ex)
						{
							list.Add("EX " + ex.GetType().Name + ": " + ex.Message);
						}
						goto case 3;
					default:
						goto IL_0329;
					case 1:
						goto IL_0336;
					}
					continue;
					end_IL_0007:
					break;
				}
				break;
			}
		}
	}

	private static float tKrGO4RS9n()
	{
		if (!float.TryParse(Environment.GetEnvironmentVariable("TIANJI_UI_SCALE"), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !(result > 0.4f))
		{
			return 1f;
		}
		return Math.Clamp(result, 0.5f, 2f);
	}

	private static int LJZGD9EKn2(string[] P_0)
	{
		string fullPath = Path.GetFullPath((P_0.Length > 1) ? P_0[1] : Path.Combine(AppContext.BaseDirectory, "float.png"));
		RecoveredApplicationConfiguration.Initialize();
		BattlePetCardViewModel[] array = new BattlePetCardViewModel[6]
		{
			eELGXgbqjn("♀  [亲密]  美狄亚", 78, "580/739", 0, new string[4] { "黯月凝风", "长恨别吟", "鸠羽长锋", "远信遗音" }, new string[4] { "3/6", "2/3", "8/12", "4/10" }, true),
			eELGXgbqjn("♂  [形影]  破晓凯瑞尔", 100, "656/656", 1, new string[4] { "曦光霁曙", "云涛晓雾", "流辉", "炽霞" }, new string[4] { "1/1", "5/5", "12/12", "8/8" }),
			eELGXgbqjn("♀  [灵犀]  塞勒姆", 100, "656/656", 2, new string[4] { "宣叙凝华", "萦空咏叹", "流云天籁", "瑶阶惊鸿" }, new string[4] { "12/12", "12/12", "10/10", "6/6" }),
			eELGXgbqjn("♂  [灵犀]  寂夜魔王", 100, "667/667", 3, new string[4] { "寂愁不寐", "堕魂冥焰", "漆骨生花", "呼星唤魅" }, new string[4] { "6/6", "10/10", "10/10", "12/12" }),
			eELGXgbqjn("♂  [灵犀]  织魔帅帅", 100, "679/679", 4, new string[4] { "谎言剧幕", "傀影诡途", "假面之邀", "虚言妄语" }, new string[4] { "16/16", "15/15", "10/10", "20/20" }),
			eELGXgbqjn("♂  [灵犀]  华魇萌少", 34, "191/561", 5, new string[4] { "织梦迷魂", "游灵惊魂", "反间", "华光缚灵" }, new string[4] { "12/12", "0/4", "6/6", "10/10" })
		};
		Color color = Color.FromArgb(138, 240, 150);
		Color white = Color.White;
		array[0].Badges.Add(BattleBadgeViewModel.Mark("bud_2", "花蕾：滋养 2 次"));
		array[0].Badges.Add(BattleBadgeViewModel.Mark("gangqi_b", "罡气：1 层"));
		array[0].Badges.Add(BattleBadgeViewModel.Mark("dance", "舞伴 · 希柯莉"));
		array[0].Badges.Add(BattleBadgeViewModel.Mark("yinyang", "阴阳：阳 1 · 阴 2"));
		array[0].Badges.Add(BattleBadgeViewModel.Mark("demon", "魔障（武圣标记）"));
		array[0].Badges.Add(BattleBadgeViewModel.Mark("douqi", "斗气 20", "20"));
		array[0].Badges.Add(BattleBadgeViewModel.Mark("linglu", "灵露 3", "3"));
		array[0].Badges.Add(BattleBadgeViewModel.Mark("salem", "塞勒姆：旋律 2 · 吟唱 1"));
		array[0].Badges.Add(BattleBadgeViewModel.Mark("zhanye", "斩业之力 2", "2"));
		array[0].Badges.Add(BattleBadgeViewModel.Mark("stat_atk", "攻击 +2", "2", color));
		array[0].Badges.Add(BattleBadgeViewModel.Mark("status_burn", "烧伤"));
		array[0].Badges.Add(BattleBadgeViewModel.Mark("equation", "属性方程：御械女帝"));
		array[0].Badges.Add(BattleBadgeViewModel.Mark("layer", "层岚 2/3", "2"));
		array[0].IsHealingTarget = true;
		array[1].StatusTooltip = "剩余罡气：4 层";
		array[1].Badges.Add(BattleBadgeViewModel.Mark("bud_done", "花蕾：已采撷"));
		array[1].Badges.Add(BattleBadgeViewModel.Mark("gangqi_b_2", "罡气：2 层"));
		array[1].Badges.Add(BattleBadgeViewModel.Mark("stat_eva", "闪避 -1", "-1", white));
		array[1].Badges.Add(BattleBadgeViewModel.Mark("caihong", "裁虹之姿（妙舞凝睇 PP=1）"));
		array[1].Badges.Add(BattleBadgeViewModel.Mark("jinyu", "烬羽之姿（妙舞凝睇 PP=2）"));
		array[1].Badges.Add(BattleBadgeViewModel.Mark("baiduo", "白堕 15", "15"));
		array[1].Badges.Add(BattleBadgeViewModel.Mark("seal", "禁锢 2 回合", "2"));
		array[1].Badges.Add(BattleBadgeViewModel.Mark("lingneng", "灵能 4", "4"));
		array[1].Badges.Add(BattleBadgeViewModel.Mark("lingneng_count", "灵能强化 3/4", "3"));
		array[1].Badges.Add(BattleBadgeViewModel.Mark("lingya", "灵芽已触发"));
		array[1].Badges.Add(BattleBadgeViewModel.Mark("demon_energy", "魔能 2", "2"));
		array[1].Badges.Add(BattleBadgeViewModel.Mark("charm", "魅惑"));
		array[1].Badges.Add(BattleBadgeViewModel.Mark("stat_hit", "命中 +2", "2", color));
		array[1].Badges.Add(BattleBadgeViewModel.Mark("stat_crit", "暴击 +2", "2", color));
		array[2].Badges.Add(BattleBadgeViewModel.Mark("status_sleep", "睡眠"));
		array[2].Badges.Add(BattleBadgeViewModel.Mark("status_burn", "烧伤"));
		array[2].Badges.Add(BattleBadgeViewModel.Mark("status_paralysis", "麻醉"));
		array[2].Badges.Add(BattleBadgeViewModel.Mark("status_poison", "中毒"));
		array[2].Badges.Add(BattleBadgeViewModel.Mark("status_toxic", "剧毒"));
		array[2].Badges.Add(BattleBadgeViewModel.Mark("status_confusion", "混乱"));
		array[3].Badges.Add(BattleBadgeViewModel.Mark("status_freeze", "冰冻"));
		array[3].Badges.Add(BattleBadgeViewModel.Mark("status_fear", "恐惧"));
		array[3].Badges.Add(BattleBadgeViewModel.Mark("status_parasite", "寄生"));
		array[3].Badges.Add(BattleBadgeViewModel.Mark("status_curse", "诅咒"));
		array[3].Badges.Add(BattleBadgeViewModel.Mark("status_charm", "迷惑"));
		array[3].Badges.Add(BattleBadgeViewModel.Mark("status_nightmare", "恶梦"));
		array[3].Badges.Add(BattleBadgeViewModel.Mark("status_bind", "束缚"));
		int num2 = 0;
		do
		{
			array[4].Badges.Add(BattleBadgeViewModel.Mark((num2 % 2 == 0) ? "stat_atk" : "stat_def", ((num2 % 2 == 0) ? "攻击 +" : "防御 -") + (num2 % 6 + 1), ((num2 % 2 == 0) ? (num2 % 6 + 1) : (-(num2 % 6 + 1))).ToString(), (num2 % 2 == 0) ? color : white));
			num2++;
		}
		while (num2 < 20);
		array[5].IsHealingTarget = true;
		using TeamBattleOverviewForm hXsd774kIpOnCGpiK8W = new TeamBattleOverviewForm();
		hXsd774kIpOnCGpiK8W.tVv4sRsndE(tKrGO4RS9n());
		hXsd774kIpOnCGpiK8W.aope6UC3l7(array, "我方 6/6 · 精力 92% · 第 5 回合");
		hXsd774kIpOnCGpiK8W.Show();
		Application.DoEvents();
		Thread.Sleep(120);
		Application.DoEvents();
		using (Bitmap bitmap = new Bitmap(hXsd774kIpOnCGpiK8W.Width, hXsd774kIpOnCGpiK8W.Height))
		{
			hXsd774kIpOnCGpiK8W.DrawToBitmap(bitmap, new Rectangle(0, 0, hXsd774kIpOnCGpiK8W.Width, hXsd774kIpOnCGpiK8W.Height));
			bitmap.Save(fullPath, ImageFormat.Png);
		}
		hXsd774kIpOnCGpiK8W.Close();
		return 0;
	}

	private static int vX7GJMOUfH(string[] P_0)
	{
		string fullPath = Path.GetFullPath((P_0.Length > 1 && P_0[1].EndsWith(".png")) ? P_0[1] : Path.Combine(AppContext.BaseDirectory, "battle.png"));
		string? obj = P_0.Skip(1).FirstOrDefault((string a) => a.EndsWith(".json")) ?? Path.Combine("protocol", "combat", "stream8_battle.json");
		RecoveredApplicationConfiguration.Initialize();
		SetConfig(AppConfig.Load());
		SetGameApi(new RocoApi(GetConfig()));
		BattleInsight insight = dD4GZgrF5f(obj);
		using GameForm gameForm = new GameForm(new LoginTicket("0", "0", "", "", "", ""), chromeOnly: true);
		gameForm.PrepareSnapshot();
		gameForm.ApplyInsight(insight);
		gameForm.ShowBattleAssist();
		if (P_0.Any((string a) => a.Equals("emergency", StringComparison.OrdinalIgnoreCase)))
		{
			gameForm.ShowEmergencyPreview();
		}
		gameForm.StartPosition = FormStartPosition.Manual;
		gameForm.Location = new Point(-4000, -4000);
		gameForm.Show();
		Application.DoEvents();
		Thread.Sleep(150);
		Application.DoEvents();
		Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
		using (Bitmap bitmap = new Bitmap(gameForm.ClientSize.Width, gameForm.ClientSize.Height))
		{
			gameForm.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
			bitmap.Save(fullPath, ImageFormat.Png);
		}
		gameForm.Close();
		return 0;
	}

	private static int xwbGdAy0Yc(string P_0, int P_1 = 0)
	{
		CallbackScope33_0 CS_0024_003C_003E8__locals12 = new CallbackScope33_0();
		string fullPath = Path.GetFullPath(P_0);
		Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
		int result = default(int);
		using (AdfSniffer adfSniffer = new AdfSniffer())
		{
			CS_0024_003C_003E8__locals12.IUBHt4l74ta = new object();
			CS_0024_003C_003E8__locals12.xScHtFNykHu = Stopwatch.StartNew();
			CS_0024_003C_003E8__locals12.EstHti6XnPW = new StreamWriter(fullPath, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
			{
				AutoFlush = true
			};
			try
			{
				CS_0024_003C_003E8__locals12.bnEHteJiU0F = 0L;
				while (true)
				{
					CS_0024_003C_003E8__locals12.EstHti6XnPW.WriteLine("{\"t\":\"meta\",\"at\":\"" + DateTimeOffset.Now.ToString("O") + "\",\"ver\":\"capture\"}");
					adfSniffer.FrameWithDir += delegate(Adf.Frame f, bool isClient)
					{
						lock (CS_0024_003C_003E8__locals12.IUBHt4l74ta)
						{
							CS_0024_003C_003E8__locals12.bnEHteJiU0F++;
							CS_0024_003C_003E8__locals12.EstHti6XnPW.WriteLine("{\"ts\":" + CS_0024_003C_003E8__locals12.xScHtFNykHu.ElapsedMilliseconds + ",\"dir\":\"" + (isClient ? "s" : "r") + "\",\"cmd\":\"0x" + f.Head.CmdId.ToString("X6") + "\",\"uin\":\"" + f.Head.Uin + "\",\"ver\":\"" + f.Head.Version + "\",\"ser\":\"0x" + f.Head.Serial.ToString("X8") + "\",\"ck\":\"" + f.Head.CheckSum + "\",\"hex\":\"" + Convert.ToHexString(f.Body) + "\"}");
						}
					};
					while (true)
					{
						adfSniffer.Start();
						while (true)
						{
							IL_00fc:
							if (P_1 <= 0)
							{
								goto IL_0157;
							}
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
							while (true)
							{
								IL_017f:
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
								while (true)
								{
									IL_0129:
									defaultInterpolatedStringHandler.AppendLiteral("抓包中 → ");
									defaultInterpolatedStringHandler.AppendFormatted(fullPath);
									while (true)
									{
										IL_016e:
										defaultInterpolatedStringHandler.AppendLiteral("（");
										defaultInterpolatedStringHandler.AppendFormatted(P_1);
										while (true)
										{
											IL_01d0:
											defaultInterpolatedStringHandler.AppendLiteral(" 秒后自动结束）");
											int num = 6;
											while (true)
											{
												Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
												Thread.Sleep(P_1 * 1000);
												num = 22;
												while (true)
												{
													switch (num)
													{
													case 1002:
														break;
													case 6:
														goto end_IL_0057;
													case 11:
														goto end_IL_00ae;
													case 3:
														goto IL_00fc;
													case 13:
														goto IL_0110;
													default:
														goto IL_011b;
													case 5:
														goto IL_0129;
													case 2:
														goto end_IL_00fc;
													case 1:
													case 14:
														goto IL_0157;
													case 10:
														goto IL_016e;
													case 8:
														goto IL_017f;
													case 7:
														goto end_IL_013f;
													case 12:
														goto IL_01d0;
													case 22:
														goto IL_01e4;
													case 0:
														goto IL_01f3;
													case 9:
														goto end_IL_018b;
													}
													continue;
													end_IL_0057:
													break;
												}
												continue;
												end_IL_00ae:
												break;
											}
											break;
										}
										break;
									}
									break;
								}
								break;
							}
							goto IL_00cc;
							IL_00cc:
							defaultInterpolatedStringHandler.AppendFormatted(fullPath);
							Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
							result = 0;
							return result;
							IL_0157:
							Console.WriteLine("抓包中 → " + fullPath + "（回车结束）");
							goto IL_0110;
							IL_0110:
							Console.ReadLine();
							goto IL_01e4;
							IL_01e4:
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
							defaultInterpolatedStringHandler.AppendLiteral("共 ");
							goto IL_01f3;
							IL_01f3:
							defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals12.bnEHteJiU0F);
							goto IL_011b;
							IL_011b:
							defaultInterpolatedStringHandler.AppendLiteral(" 帧，已保存：");
							goto IL_00cc;
							end_IL_00fc:
							break;
						}
						continue;
						end_IL_013f:
						break;
					}
					continue;
					end_IL_018b:
					break;
				}
			}
			finally
			{
				if (CS_0024_003C_003E8__locals12.EstHti6XnPW != null)
				{
					((IDisposable)CS_0024_003C_003E8__locals12.EstHti6XnPW).Dispose();
				}
			}
		}
		return result;
	}

	private static int MDgGYaSSU2(string P_0)
	{
		WpeScript wpeScript = WpeScript.Load(P_0);
		if (wpeScript == null)
		{
			Console.WriteLine("解析失败：" + P_0);
			return 2;
		}
		List<WpeStep> list = (from s in wpeScript.Expand()
			where s.Kind == WpeStepKind.Frame
			select s).ToList();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 4);
		defaultInterpolatedStringHandler.AppendLiteral("file=");
		defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(P_0));
		defaultInterpolatedStringHandler.AppendLiteral(" scene=");
		defaultInterpolatedStringHandler.AppendFormatted(wpeScript.Scene);
		defaultInterpolatedStringHandler.AppendLiteral(" steps=");
		defaultInterpolatedStringHandler.AppendFormatted(wpeScript.Steps.Count);
		defaultInterpolatedStringHandler.AppendLiteral(" frames=");
		defaultInterpolatedStringHandler.AppendFormatted(list.Count);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		foreach (IGrouping<uint, WpeStep> item in from f in list
			group f by f.Cmd into g
			orderby g.Key
			select g)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler.AppendLiteral("  0x");
			defaultInterpolatedStringHandler.AppendFormatted(item.Key, "X6");
			defaultInterpolatedStringHandler.AppendLiteral(" × ");
			defaultInterpolatedStringHandler.AppendFormatted(item.Count());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		WpeStep wpeStep = list.LastOrDefault();
		if ((object)wpeStep != null)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
			defaultInterpolatedStringHandler.AppendLiteral("  last cmd=0x");
			defaultInterpolatedStringHandler.AppendFormatted(wpeStep.Cmd, "X6");
			defaultInterpolatedStringHandler.AppendLiteral(" raw=");
			byte[]? raw = wpeStep.Raw;
			defaultInterpolatedStringHandler.AppendFormatted((raw != null) ? raw.Length : 0);
			defaultInterpolatedStringHandler.AppendLiteral("B");
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return 0;
	}

	private static int Ef1G4ab2lV(string P_0)
	{
		if (!File.Exists(P_0))
		{
			Console.WriteLine("找不到文件：" + P_0);
			return 2;
		}
		ReplayFeed replayFeed = ReplayFeed.Load(P_0);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 3);
		defaultInterpolatedStringHandler.AppendLiteral("file=");
		defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(P_0));
		defaultInterpolatedStringHandler.AppendLiteral(" frames=");
		defaultInterpolatedStringHandler.AppendFormatted(replayFeed.Count);
		defaultInterpolatedStringHandler.AppendLiteral(" duration=");
		defaultInterpolatedStringHandler.AppendFormatted(replayFeed.DurationMs);
		defaultInterpolatedStringHandler.AppendLiteral("ms");
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		int num2 = 0;
		using (IEnumerator<ReplayFeed.Item> enumerator = replayFeed.ItemsForDump().GetEnumerator())
		{
			while (true)
			{
				if (!enumerator.MoveNext())
				{
					break;
				}
				ReplayFeed.Item current = enumerator.Current;
				if (num2++ >= 40)
				{
					Console.WriteLine("  ...");
					break;
				}
				Adf.Frame frame;
				bool flag = Adf.TryRead(current.Bytes, out frame) > 0 && frame.Head.CmdId == current.Cmd;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 4);
				defaultInterpolatedStringHandler.AppendLiteral("  +");
				defaultInterpolatedStringHandler.AppendFormatted(current.Ts, 6);
				defaultInterpolatedStringHandler.AppendLiteral("ms  cmd=0x");
				defaultInterpolatedStringHandler.AppendFormatted(current.Cmd, "X6");
				defaultInterpolatedStringHandler.AppendLiteral("  len=");
				defaultInterpolatedStringHandler.AppendFormatted(current.Bytes.Length);
				defaultInterpolatedStringHandler.AppendLiteral("  组帧");
				defaultInterpolatedStringHandler.AppendFormatted(flag ? "OK" : "失败");
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		return 0;
	}

	private static int mbVGereFsm(string[] P_0)
	{
		object path;
		if (P_0.Length > 1)
		{
			if (P_0[1].EndsWith(".png"))
			{
				path = P_0[1];
				goto IL_023d;
			}
		}
		path = Path.Combine(AppContext.BaseDirectory, "broadcast.png");
		goto IL_023d;
		IL_023d:
		string fullPath = Path.GetFullPath((string)path);
		RecoveredApplicationConfiguration.Initialize();
		BattleBroadcast battleBroadcast = new BattleBroadcast();
		StartResponse startResponse = new StartResponse
		{
			CombatType = 2
		};
		startResponse.RivalInfo.Id = 803648u;
		startResponse.RivalInfo.NickName = "野怪";
		startResponse.RivalInfo.Spirits.Add(new SpiritInfo
		{
			Index = 1,
			Id = 1767u,
			Level = 100
		});
		battleBroadcast.Begin(startResponse);
		battleBroadcast.Note("===Round:1===");
		battleBroadcast.Note("我方\"圣湮伊莱娜\"先手发动\"沉彩飞光\"且暴击!");
		battleBroadcast.Note("对方\"蹒跚种子\"后手发动\"缠绕打击\"");
		battleBroadcast.Guard(1u, 3, 0);
		battleBroadcast.Note("===Round:2===");
		battleBroadcast.Note("我方\"圣湮伊莱娜\"切换为\"诺格佩勒\"宠");
		battleBroadcast.Guard(2u, 2, 2);
		battleBroadcast.Note("[卡秒] 4 秒没收到战斗回包（对方卡秒/断线），已强制脱战");
		battleBroadcast.Note("历经2回合，战斗结束。");
		using BattleReportForm hUn7ZyLnkmaeHu2lBNT = new BattleReportForm(battleBroadcast);
		hUn7ZyLnkmaeHu2lBNT.MIHLWpJ5Ij(tKrGO4RS9n());
		hUn7ZyLnkmaeHu2lBNT.StartPosition = FormStartPosition.Manual;
		while (true)
		{
			hUn7ZyLnkmaeHu2lBNT.Location = new Point(-4000, -4000);
			while (true)
			{
				hUn7ZyLnkmaeHu2lBNT.Show();
				while (true)
				{
					IL_021c:
					Application.DoEvents();
					int num2 = 4;
					while (true)
					{
						switch (num2)
						{
						case 994:
							break;
						case 3:
							goto end_IL_0131;
						case 0:
							goto end_IL_016b;
						case 2:
						{
							using (Bitmap bitmap = new Bitmap(hUn7ZyLnkmaeHu2lBNT.Width, hUn7ZyLnkmaeHu2lBNT.Height))
							{
								hUn7ZyLnkmaeHu2lBNT.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
								bitmap.Save(fullPath, ImageFormat.Png);
							}
							hUn7ZyLnkmaeHu2lBNT.Close();
							goto case 5;
						}
						case 5:
							return 0;
						case 14:
							Application.DoEvents();
							goto case 6;
						case 4:
							Thread.Sleep(200);
							num2 = 14;
							goto case 14;
						case 6:
							Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
							num2 = 2;
							goto case 2;
						default:
							goto IL_021c;
						}
						continue;
						end_IL_0131:
						break;
					}
					break;
				}
				continue;
				end_IL_016b:
				break;
			}
		}
	}

	private static int rBYGiUxQxv(string[] P_0)
	{
		int num = 4;
		int result = default(int);
		int petId = default(int);
		bool includeBrowsers = default(bool);
		SpiritTrainState result4 = default(SpiritTrainState);
		string text = default(string);
		TaskAwaiter<string> awaiter2 = default(TaskAwaiter<string>);
		while (true)
		{
			CallbackScope37_0 CS_0024_003C_003E8__locals18 = new CallbackScope37_0();
			while (true)
			{
				string path = Path.Combine(Path.GetTempPath(), "spirit_probe.txt");
				CS_0024_003C_003E8__locals18.HZ2HtnGQaGZ = new StringBuilder();
				int num2 = 11;
				while (true)
				{
					IL_0008:
					num = num2;
					while (true)
					{
						switch (num)
						{
						case 992:
							break;
						case 0:
							return result;
						case 11:
							petId = 2949;
							foreach (string item in P_0.Skip(1))
							{
								if (item.StartsWith("--pet=", StringComparison.Ordinal))
								{
									string text2 = item;
									if (int.TryParse(text2.Substring(6, text2.Length - 6), out var result6))
									{
										petId = result6;
									}
								}
							}
							goto case 1;
						case 3:
							goto end_IL_000a;
						case 4:
							goto end_IL_00bf;
						default:
							try
							{
								Stopwatch stopwatch = Stopwatch.StartNew();
								CS_0024_003C_003E8__locals18.y0RHt7j0fM6("probe start pet=" + petId + " browsers=" + includeBrowsers);
								while (true)
								{
									IL_0769:
									CS_0024_003C_003E8__locals18.y0RHt7j0fM6("将扫描：" + string.Join(", ", SpiritTrainCredentialsScanner.CandidateNames(includeBrowsers)));
									if (SpiritTrainCredentialsScanner.CandidateNames(includeBrowsers).Count > 1)
									{
										goto IL_0323;
									}
									goto IL_0410;
									IL_0323:
									while (true)
									{
										IL_0323_2:
										IReadOnlyList<SpiritTrainCredentialsScanner.SpiritTrainUrlHit> readOnlyList = SpiritTrainCredentialsScanner.FindUrlHits(8, delegate(string s)
										{
											CS_0024_003C_003E8__locals18.HZ2HtnGQaGZ.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
										}, includeBrowsers);
										while (true)
										{
											IL_0440:
											string[] obj = new string[5] { "扫到 ", null, null, null, null };
											result = readOnlyList.Count;
											obj[1] = result.ToString();
											obj[2] = " 条含凭证 URL，耗时 ";
											obj[3] = stopwatch.ElapsedMilliseconds.ToString();
											obj[4] = "ms";
											CS_0024_003C_003E8__locals18.y0RHt7j0fM6(string.Concat(obj));
											while (true)
											{
												IL_0728:
												int num3 = 0;
												IEnumerator<SpiritTrainCredentialsScanner.SpiritTrainUrlHit> enumerator = readOnlyList.GetEnumerator();
												while (true)
												{
													IL_051b:
													try
													{
														while (enumerator.MoveNext())
														{
															SpiritTrainCredentialsScanner.SpiritTrainUrlHit current = enumerator.Current;
															SpiritTrainCredentials credentials = current.Credentials;
															string[] obj2 = new string[12]
															{
																"#", null, null, null, null, null, null, null, null, null,
																null, null
															};
															result = ++num3;
															obj2[1] = result.ToString();
															obj2[2] = " api=";
															obj2[3] = current.Api;
															obj2[4] = " uin=";
															obj2[5] = credentials.AngelUin;
															obj2[6] = " keyLen=";
															result = credentials.AngelKey.Length;
															obj2[7] = result.ToString();
															obj2[8] = " skeyLen=";
															result = credentials.Skey.Length;
															obj2[9] = result.ToString();
															obj2[10] = " unkLen=";
															result = credentials.Unknown.Length;
															obj2[11] = result.ToString();
															CS_0024_003C_003E8__locals18.y0RHt7j0fM6(string.Concat(obj2));
														}
													}
													finally
													{
														enumerator?.Dispose();
													}
													while (true)
													{
														IL_0510:
														if (readOnlyList.Count == 0)
														{
															CS_0024_003C_003E8__locals18.y0RHt7j0fM6("结论：没扫到凭证。游戏客户端没开、没登录，或不在扫描白名单里。");
															result = 1;
															break;
														}
														SpiritTrainClient spiritTrainClient = null;
														while (true)
														{
															IL_034a:
															SpiritTrainCredentials spiritTrainCredentials = null;
															while (true)
															{
																IL_07b0:
																foreach (SpiritTrainCredentialsScanner.SpiritTrainUrlHit item2 in readOnlyList.OrderBy((SpiritTrainCredentialsScanner.SpiritTrainUrlHit h) => (h.Credentials.AngelUin == "0") ? 1 : 0).ToList())
																{
																	SpiritTrainClient spiritTrainClient2 = new SpiritTrainClient(item2.Credentials)
																	{
																		Trace = delegate(string s)
																		{
																			CS_0024_003C_003E8__locals18.HZ2HtnGQaGZ.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
																		}
																	};
																	SpiritTrainState result2 = spiritTrainClient2.QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter().GetResult();
																	CS_0024_003C_003E8__locals18.y0RHt7j0fM6("验活 api=" + item2.Api + " -> " + result2.Describe());
																	if (!result2.Ok)
																	{
																		continue;
																	}
																	spiritTrainClient = spiritTrainClient2;
																	spiritTrainCredentials = item2.Credentials;
																	break;
																}
																while (true)
																{
																	IL_033e:
																	if (spiritTrainClient == null)
																	{
																		CS_0024_003C_003E8__locals18.y0RHt7j0fM6("结论：扫到 " + readOnlyList.Count + " 条凭证，但 cmd=0 全部失败（多半已过期，重登一次即可）。");
																		result = 2;
																		break;
																	}
																	CS_0024_003C_003E8__locals18.y0RHt7j0fM6("---- has_item 参数探测（itemId=67373623）----");
																	while (true)
																	{
																		IL_0629:
																		string[] array = new string[5] { "", "0", "1", "2", "4" };
																		while (true)
																		{
																			int num6 = 0;
																			while (true)
																			{
																				IL_0420:
																				int num7;
																				if (num6 >= array.Length)
																				{
																					while (true)
																					{
																						IL_04e9:
																						CS_0024_003C_003E8__locals18.y0RHt7j0fM6("---- 道具持有（flag 解析）----");
																						while (true)
																						{
																							IL_078f:
																							IEnumerator<SpiritTrainItem> enumerator3 = SpiritTrainClient.Items.GetEnumerator();
																							num7 = 11;
																							while (true)
																							{
																								switch (num7)
																								{
																								case 1012:
																									break;
																								case 11:
																									try
																									{
																										while (enumerator3.MoveNext())
																										{
																											SpiritTrainItem current3 = enumerator3.Current;
																											TaskAwaiter<bool?> awaiter = spiritTrainClient.HasItemAsync(current3.Id).GetAwaiter();
																											bool? result3 = awaiter.GetResult();
																											CS_0024_003C_003E8__locals18.y0RHt7j0fM6("道具 " + current3.Name + " id=" + current3.Id + " type=" + current3.Type + " index=" + current3.Index + " 持有=" + ((!result3.HasValue) ? "未知(回包没 flag)" : (result3.Value ? "是" : "否")));
																										}
																									}
																									finally
																									{
																										enumerator3?.Dispose();
																									}
																									goto case 7;
																								case 12:
																									goto end_IL_00fd;
																								case 1:
																									goto IL_02f7;
																								case 7:
																									result4 = spiritTrainClient.QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter().GetResult();
																									goto case 21;
																								case 6:
																									goto end_IL_0294;
																								case 10:
																									goto IL_033e;
																								case 16:
																									goto IL_034a;
																								case 24:
																									goto IL_0410;
																								default:
																									goto IL_0420;
																								case 0:
																									goto IL_0440;
																								case 32:
																									goto IL_0494;
																								case 22:
																									goto IL_04e9;
																								case 19:
																									goto IL_0510;
																								case 17:
																									goto IL_051b;
																								case 8:
																									goto IL_0629;
																								case 21:
																									CS_0024_003C_003E8__locals18.y0RHt7j0fM6("结论：可用。宠物 " + petId + " 今日 " + result4.Times + "/" + result4.Limit + " type=" + result4.Type + " intimacy=" + result4.Intimacy + " 剩余 " + Math.Max(0, result4.Limit - result4.Times) + " 次");
																									result = 0;
																									goto end_IL_033e;
																								case 23:
																									goto IL_0728;
																								case 4:
																									goto IL_0730;
																								case 5:
																									goto IL_0769;
																								case 9:
																									goto IL_078f;
																								case 2:
																									goto IL_07b0;
																								case 13:
																									goto IL_07e7;
																								case 3:
																								case 14:
																								case 15:
																									goto end_IL_033e;
																								}
																								continue;
																								end_IL_00fd:
																								break;
																							}
																							break;
																						}
																						break;
																					}
																					break;
																				}
																				goto IL_0730;
																				IL_02f7:
																				num6++;
																				continue;
																				IL_0730:
																				text = array[num6];
																				goto IL_07e7;
																				IL_07e7:
																				string url = "https://17roco.qq.com/cgi-bin/has_item?angel_uin=" + Uri.EscapeDataString(spiritTrainCredentials.AngelUin) + "&angel_key=" + Uri.EscapeDataString(spiritTrainCredentials.AngelKey) + "&itemId=67373623&platfrom=0" + ((text.Length == 0) ? "" : ("&cmd=" + text));
																				awaiter2 = spiritTrainClient.RawGetAsync(url).GetAwaiter();
																				num7 = 32;
																				goto IL_0494;
																				IL_0494:
																				string result5 = awaiter2.GetResult();
																				CS_0024_003C_003E8__locals18.y0RHt7j0fM6("has_item cmd=[" + text + "] body=" + result5.Replace("\r", " ").Replace("\n", " "));
																				goto IL_02f7;
																			}
																			continue;
																			end_IL_0294:
																			break;
																		}
																		break;
																	}
																	goto IL_0323_2;
																	end_IL_033e:
																	break;
																}
																break;
															}
															break;
														}
														break;
													}
													break;
												}
												break;
											}
											break;
										}
										break;
									}
									break;
									IL_0410:
									CS_0024_003C_003E8__locals18.y0RHt7j0fM6("提示：候选进程只有自己 —— 游戏客户端没开时必然扫不到");
									goto IL_0323;
								}
							}
							catch (Exception ex)
							{
								CS_0024_003C_003E8__locals18.y0RHt7j0fM6("异常：" + ex);
								result = 3;
							}
							finally
							{
								try
								{
									File.WriteAllText(path, CS_0024_003C_003E8__locals18.HZ2HtnGQaGZ.ToString());
								}
								catch
								{
								}
							}
							goto case 0;
						case 1:
							includeBrowsers = P_0.Any((string a) => a.Equals("--browsers", StringComparison.OrdinalIgnoreCase));
							num2 = 2;
							goto IL_0008;
						}
						continue;
						end_IL_000a:
						break;
					}
					break;
				}
				continue;
				end_IL_00bf:
				break;
			}
		}
	}

	private static int FS7GFWrGi2(string[] P_0)
	{
		CallbackScope38_0 CS_0024_003C_003E8__locals16 = new CallbackScope38_0();
		string path = Path.Combine(Path.GetTempPath(), "spirit_train.txt");
		int result4 = default(int);
		SpiritTrainPlanSlot[] array2 = default(SpiritTrainPlanSlot[]);
		int num6 = default(int);
		SpiritTrainPlanSlot[] array = default(SpiritTrainPlanSlot[]);
		SpiritTrainState before = default(SpiritTrainState);
		SpiritTrainRunResult result5 = default(SpiritTrainRunResult);
		TaskAwaiter<SpiritTrainRunResult> awaiter = default(TaskAwaiter<SpiritTrainRunResult>);
		while (true)
		{
			CS_0024_003C_003E8__locals16.wCbHt38INms = new StringBuilder();
			while (true)
			{
				int petId = 2949;
				while (true)
				{
					IL_0689:
					int count = 3;
					int num = 0;
					bool flag = true;
					while (true)
					{
						IL_0693:
						bool autoBuy = true;
						while (true)
						{
							IL_007c:
							IEnumerator<string> enumerator = P_0.Skip(1).GetEnumerator();
							int num2 = 14;
							while (true)
							{
								switch (num2)
								{
								case 994:
									break;
								case 2:
									goto end_IL_0004;
								default:
									goto end_IL_003b;
								case 6:
									goto IL_007c;
								case 4:
									try
									{
										CS_0024_003C_003E8__locals16.XBCHtaj7QGG("train start pet=" + petId + " count=" + count + " autoBuy=" + autoBuy + " dry=" + flag + " targetType=" + num + ((num > 0) ? ("(" + SpiritRelation.NameOf(num) + ")") : ""));
										while (true)
										{
											SpiritTrainCredentials spiritTrainCredentials = SpiritTrainCredentialsScanner.FindValidated(petId, 0u, delegate(string s)
											{
												CS_0024_003C_003E8__locals16.wCbHt38INms.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
											});
											while (true)
											{
												IL_0372:
												if ((object)spiritTrainCredentials == null)
												{
													CS_0024_003C_003E8__locals16.XBCHtaj7QGG("结论：没有可用凭证");
													result4 = 1;
													goto end_IL_0263;
												}
												SpiritTrainClient client = new SpiritTrainClient(spiritTrainCredentials)
												{
													Trace = delegate(string s)
													{
														CS_0024_003C_003E8__locals16.wCbHt38INms.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
													}
												};
												int num4 = 2;
												while (true)
												{
													int num5;
													switch (num4)
													{
													case 1010:
														break;
													case 8:
													case 15:
													{
														SpiritTrainPlanSlot spiritTrainPlanSlot = array2[num6];
														CS_0024_003C_003E8__locals16.XBCHtaj7QGG("  计划 " + spiritTrainPlanSlot.Slot + " " + spiritTrainPlanSlot.ItemName + " type=" + spiritTrainPlanSlot.Type + " index=" + spiritTrainPlanSlot.Index + " itemid=" + spiritTrainPlanSlot.ItemId + " num=" + spiritTrainPlanSlot.Count);
														goto case 3;
													}
													case 2:
														array = new SpiritTrainPlanSlot[3]
														{
															new SpiritTrainPlanSlot("食物", "云朵棉花糖", 0, 0, 67373623L, count),
															new SpiritTrainPlanSlot("健康", "圣水", 1, 2, 67373701L, count),
															new SpiritTrainPlanSlot("活力", "海洋之心", 2, 2, 67373731L, count)
														};
														goto case 21;
													case 14:
														CS_0024_003C_003E8__locals16.XBCHtaj7QGG("加 --yes 才会执行培养。");
														result4 = 0;
														num4 = 30;
														goto end_IL_0263;
													case 13:
														array2 = array;
														goto case 7;
													case 6:
														before = result5.Before;
														goto default;
													case 5:
														if (num6 < array2.Length)
														{
															num4 = 15;
															goto case 8;
														}
														goto case 14;
													case 0:
														goto end_IL_012b;
													case 11:
														num5 = 2;
														goto IL_0517;
													default:
														if ((object)before == null)
														{
															goto case 1;
														}
														num4 = 10;
														goto case 10;
													case 1:
													{
														SpiritTrainState after = result5.After;
														if ((object)after != null)
														{
															CS_0024_003C_003E8__locals16.XBCHtaj7QGG("after : " + after.Describe());
														}
														goto case 20;
													}
													case 10:
														CS_0024_003C_003E8__locals16.XBCHtaj7QGG("before: " + before.Describe());
														goto case 1;
													case 7:
														num6 = 0;
														goto case 5;
													case 22:
														CS_0024_003C_003E8__locals16.XBCHtaj7QGG("result ok=" + result5.Ok + " used=" + result5.Used + " skipped=" + result5.Skipped + " failed=" + result5.Failed);
														CS_0024_003C_003E8__locals16.XBCHtaj7QGG("summary: " + result5.Summary);
														goto case 6;
													case 12:
													case 30:
														goto end_IL_0263;
													case 17:
														goto IL_0372;
													case 9:
														result5 = awaiter.GetResult();
														num4 = 22;
														goto case 22;
													case 21:
														if (flag)
														{
															goto case 16;
														}
														goto case 18;
													case 3:
														num6++;
														goto case 5;
													case 16:
														CS_0024_003C_003E8__locals16.XBCHtaj7QGG("dry-run：查询宠物 → 按档培养（以回包数量为准）→ 满 100 后分配并确认");
														goto case 13;
													case 18:
													case 19:
														awaiter = SpiritTrainRunner.RunAsync(client, petId, array, new SpiritTrainOptions(autoBuy, AutoForget: false, 41, num, (num <= 0) ? 1 : 2, 0L), delegate(string s)
														{
															CS_0024_003C_003E8__locals16.wCbHt38INms.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
														}).GetAwaiter();
														goto case 9;
													case 20:
														{
															CS_0024_003C_003E8__locals16.XBCHtaj7QGG("结论：" + (result5.Ok ? "培养成功" : "培养未成功"));
															if (!result5.Ok)
															{
																goto case 11;
															}
															num5 = 0;
															goto IL_0517;
														}
														IL_0517:
														result4 = num5;
														goto end_IL_0263;
													}
													continue;
													end_IL_012b:
													break;
												}
												break;
											}
											continue;
											end_IL_0263:
											break;
										}
									}
									catch (Exception ex)
									{
										CS_0024_003C_003E8__locals16.XBCHtaj7QGG("异常：" + ex);
										result4 = 3;
									}
									finally
									{
										try
										{
											File.WriteAllText(path, CS_0024_003C_003E8__locals16.wCbHt38INms.ToString());
										}
										catch
										{
										}
									}
									goto case 0;
								case 14:
									try
									{
										while (enumerator.MoveNext())
										{
											string current = enumerator.Current;
											if (current.StartsWith("--pet=", StringComparison.Ordinal))
											{
												string text = current;
												if (int.TryParse(text.Substring(6, text.Length - 6), out var result))
												{
													petId = result;
													continue;
												}
											}
											if (current.StartsWith("--count=", StringComparison.Ordinal))
											{
												string text = current;
												if (int.TryParse(text.Substring(8, text.Length - 8), out var result2))
												{
													count = result2;
													continue;
												}
											}
											if (current.StartsWith("--target=", StringComparison.Ordinal))
											{
												string text = current;
												if (int.TryParse(text.Substring(9, text.Length - 9), out var result3))
												{
													num = result3;
													continue;
												}
											}
											if (!current.Equals("--nobuy", StringComparison.OrdinalIgnoreCase))
											{
												if (current.Equals("--yes", StringComparison.OrdinalIgnoreCase))
												{
													flag = false;
												}
											}
											else
											{
												autoBuy = false;
											}
										}
									}
									finally
									{
										enumerator?.Dispose();
									}
									goto case 4;
								case 5:
									goto IL_0689;
								case 0:
									return result4;
								case 1:
									goto IL_0693;
								}
								continue;
								end_IL_0004:
								break;
							}
							break;
						}
						break;
					}
					break;
				}
				continue;
				end_IL_003b:
				break;
			}
		}
	}

	private static int yGfG7IfC2H(string[] P_0)
	{
		CallbackScope39_0 CS_0024_003C_003E8__locals12 = new CallbackScope39_0();
		string path = Path.Combine(Path.GetTempPath(), "spirit_c6.txt");
		CS_0024_003C_003E8__locals12.VIFHtlpnFu6 = new StringBuilder();
		int petId = 2949;
		List<int> list = new List<int> { 0, 1, 2, 3, 4, 5, 6, 50 };
		foreach (string item in P_0.Skip(1))
		{
			if (item.StartsWith("--pet=", StringComparison.Ordinal))
			{
				string text = item;
				if (int.TryParse(text.Substring(6, text.Length - 6), out var result))
				{
					petId = result;
					continue;
				}
			}
			if (item.StartsWith("--addtypes=", StringComparison.Ordinal))
			{
				string text = item;
				list = (from x in text.Substring(11, text.Length - 11).Split(',', StringSplitOptions.RemoveEmptyEntries)
					select (!int.TryParse(x, out var result6)) ? (-999) : result6 into v
					where v != -999
					select v).ToList();
			}
			else
			{
			}
		}
		try
		{
			CS_0024_003C_003E8__locals12.ddJHtVDf0yq("c6 probe pet=" + petId + " addtypes=" + string.Join(",", list));
			SpiritTrainCredentials spiritTrainCredentials = SpiritTrainCredentialsScanner.FindValidated(petId, 0u, delegate(string s)
			{
				CS_0024_003C_003E8__locals12.VIFHtlpnFu6.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
			});
			if ((object)spiritTrainCredentials != null)
			{
				SpiritTrainClient spiritTrainClient = new SpiritTrainClient(spiritTrainCredentials)
				{
					Trace = delegate(string s)
					{
						CS_0024_003C_003E8__locals12.VIFHtlpnFu6.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
					}
				};
				SpiritTrainState result2 = spiritTrainClient.QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter().GetResult();
				CS_0024_003C_003E8__locals12.ddJHtVDf0yq("探测前 cmd=0 → " + result2.Describe());
				foreach (int item2 in list)
				{
					TaskAwaiter<SpiritTrainResult> awaiter = spiritTrainClient.CommitAsync(petId, result2.CatchTime, item2).GetAwaiter();
					SpiritTrainResult result3 = awaiter.GetResult();
					CS_0024_003C_003E8__locals12.ddJHtVDf0yq("addtype=" + item2 + " → ok=" + result3.Ok + " msg=" + result3.Message.Replace("\r", " ").Replace("\n", " "));
					if (result3.Ok)
					{
						SpiritTrainState result4 = spiritTrainClient.QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter().GetResult();
						CS_0024_003C_003E8__locals12.ddJHtVDf0yq("  ↑ 成功，复查 → " + result4.Describe());
					}
				}
				SpiritTrainState result5 = spiritTrainClient.QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter().GetResult();
				CS_0024_003C_003E8__locals12.ddJHtVDf0yq("探测后 cmd=0 → " + result5.Describe());
				CS_0024_003C_003E8__locals12.ddJHtVDf0yq("结论：见上，成功的那一行就是合法 addtype");
				return 0;
			}
			CS_0024_003C_003E8__locals12.ddJHtVDf0yq("结论：没有可用凭证");
			return 1;
		}
		catch (Exception ex)
		{
			CS_0024_003C_003E8__locals12.ddJHtVDf0yq("异常：" + ex);
			return 3;
		}
		finally
		{
			try
			{
				File.WriteAllText(path, CS_0024_003C_003E8__locals12.VIFHtlpnFu6.ToString());
			}
			catch
			{
			}
		}
	}

	private static int paMGnQx93J(string[] P_0)
	{
		CallbackScope40_0 CS_0024_003C_003E8__locals15 = new CallbackScope40_0();
		string path = Path.Combine(Path.GetTempPath(), "spirit_c6x.txt");
		CallbackScope40_1 _003C_003Ec__DisplayClass40_2 = default(CallbackScope40_1);
		int result2 = default(int);
		while (true)
		{
			CS_0024_003C_003E8__locals15.iDKHtq3948g = new StringBuilder();
			while (true)
			{
				CS_0024_003C_003E8__locals15.yHSHtvNkoam = 2949;
				IEnumerator<string> enumerator = P_0.Skip(1).GetEnumerator();
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 991:
						break;
					case 2:
						goto end_IL_0007;
					case 11:
						try
						{
							while (enumerator.MoveNext())
							{
								string current = enumerator.Current;
								if (current.StartsWith("--pet=", StringComparison.Ordinal))
								{
									string text = current;
									if (int.TryParse(text.Substring(6, text.Length - 6), out var result))
									{
										CS_0024_003C_003E8__locals15.yHSHtvNkoam = result;
									}
								}
							}
						}
						finally
						{
							enumerator?.Dispose();
						}
						goto case 1;
					default:
						goto end_IL_0032;
					case 1:
						try
						{
							_003C_003Ec__DisplayClass40_2.tEMHtBNiBLq = SpiritTrainCredentialsScanner.FindValidated(CS_0024_003C_003E8__locals15.yHSHtvNkoam, 0u, delegate(string s)
							{
								CS_0024_003C_003E8__locals15.iDKHtq3948g.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
							});
							if ((object)_003C_003Ec__DisplayClass40_2.tEMHtBNiBLq == null)
							{
								CS_0024_003C_003E8__locals15.KqwHtIEljJU("结论：没有可用凭证");
								result2 = 1;
							}
							else
							{
								SpiritTrainClient spiritTrainClient = new SpiritTrainClient(_003C_003Ec__DisplayClass40_2.tEMHtBNiBLq)
								{
									Trace = delegate(string s)
									{
										CS_0024_003C_003E8__locals15.iDKHtq3948g.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
									}
								};
								SpiritTrainState result3 = spiritTrainClient.QueryAsync(CS_0024_003C_003E8__locals15.yHSHtvNkoam, 0, default(CancellationToken), 0L).GetAwaiter().GetResult();
								CS_0024_003C_003E8__locals15.KqwHtIEljJU("cmd=0 → " + result3.Describe());
								long catchTime = result3.CatchTime;
								(string, string)[] array = new(string, string)[10]
								{
									("baseline addtype=50", "&addtype=50"),
									("addtype+catchtime", "&addtype=50&catchtime=" + catchTime),
									("addtype+platfrom", "&addtype=50&platfrom=0"),
									("addtype+catchtime+platfrom", "&addtype=50&catchtime=" + catchTime + "&platfrom=0"),
									("addtype+type", "&addtype=50&type=0"),
									("addtype+catchtime+type", "&addtype=50&catchtime=" + catchTime + "&type=0"),
									("addtype+num", "&addtype=50&num=1"),
									("cmd1-like full", "&addtype=50&catchtime=" + catchTime + "&platfrom=0&type=0&index=0&itemid=67373623&num=1"),
									("no addtype + catchtime", "&catchtime=" + catchTime),
									("no addtype", "")
								};
								for (int num3 = 0; num3 < array.Length; num3++)
								{
									(string, string) tuple = array[num3];
									string item = tuple.Item1;
									string item2 = tuple.Item2;
									TaskAwaiter<string> awaiter = spiritTrainClient.RawGetAsync(CS_0024_003C_003E8__locals15.aqPHtWvu8qu(item2, ref _003C_003Ec__DisplayClass40_2)).GetAwaiter();
									string text2 = awaiter.GetResult().Replace("\r", " ").Replace("\n", " ");
									CS_0024_003C_003E8__locals15.KqwHtIEljJU("[" + item + "] -> " + text2);
								}
								SpiritTrainState result4 = spiritTrainClient.QueryAsync(CS_0024_003C_003E8__locals15.yHSHtvNkoam, 0, default(CancellationToken), 0L).GetAwaiter().GetResult();
								CS_0024_003C_003E8__locals15.KqwHtIEljJU("探测后 cmd=0 → " + result4.Describe());
								result2 = 0;
							}
						}
						catch (Exception ex)
						{
							CS_0024_003C_003E8__locals15.KqwHtIEljJU("异常：" + ex);
							result2 = 3;
						}
						finally
						{
							try
							{
								File.WriteAllText(path, CS_0024_003C_003E8__locals15.iDKHtq3948g.ToString());
							}
							catch
							{
							}
						}
						goto case 0;
					case 0:
						return result2;
					}
					continue;
					end_IL_0007:
					break;
				}
				continue;
				end_IL_0032:
				break;
			}
		}
	}

	private static int ctvGaq2Un8(string[] P_0)
	{
		int num = 2;
		int petId = default(int);
		bool flag = default(bool);
		while (true)
		{
			CallbackScope41_0 CS_0024_003C_003E8__locals13 = new CallbackScope41_0();
			while (true)
			{
				string path = Path.Combine(Path.GetTempPath(), "spirit_forget.txt");
				while (true)
				{
					IL_0052:
					CS_0024_003C_003E8__locals13.n9QHtZJirF5 = new StringBuilder();
					num = 12;
					while (true)
					{
						switch (num)
						{
						case 993:
							break;
						case 1:
							goto end_IL_000a;
						case 4:
							goto IL_0052;
						case 0:
							try
							{
								SpiritTrainCredentials spiritTrainCredentials = SpiritTrainCredentialsScanner.FindValidated(petId, 0u, delegate(string s)
								{
									CS_0024_003C_003E8__locals13.n9QHtZJirF5.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
								});
								if ((object)spiritTrainCredentials != null)
								{
									SpiritTrainClient spiritTrainClient = new SpiritTrainClient(spiritTrainCredentials)
									{
										Trace = delegate(string s)
										{
											CS_0024_003C_003E8__locals13.n9QHtZJirF5.AppendLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s);
										}
									};
									TaskAwaiter<SpiritTrainState> awaiter = spiritTrainClient.QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter();
									SpiritTrainState result = awaiter.GetResult();
									CS_0024_003C_003E8__locals13.rc1HtjcUHYj("cmd=0 → " + result.Describe());
									if (result.CatchTime > 0)
									{
										if (!flag)
										{
											CS_0024_003C_003E8__locals13.rc1HtjcUHYj("dry：cmd=8 会带 id=" + petId + " catchtime=" + result.CatchTime);
											CS_0024_003C_003E8__locals13.rc1HtjcUHYj("加 --yes 才会真的发送（真发会把亲密度清零）。");
											return 0;
										}
										SpiritTrainResult result2 = spiritTrainClient.ResetAsync(petId, result.CatchTime).GetAwaiter().GetResult();
										CS_0024_003C_003E8__locals13.rc1HtjcUHYj("cmd=8 → ok=" + result2.Ok + " msg=" + result2.Message + " raw=" + result2.Raw);
										SpiritTrainState result3 = spiritTrainClient.QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter().GetResult();
										CS_0024_003C_003E8__locals13.rc1HtjcUHYj("cmd=0 复查 → " + result3.Describe());
										CS_0024_003C_003E8__locals13.rc1HtjcUHYj("结论：" + (result2.Ok ? "遗忘成功" : ("遗忘失败 " + result2.Message)));
										if (!result2.Ok)
										{
											return 3;
										}
										return 0;
									}
									CS_0024_003C_003E8__locals13.rc1HtjcUHYj("结论：没有 catchtime，无法遗忘");
									return 2;
								}
								CS_0024_003C_003E8__locals13.rc1HtjcUHYj("结论：没有可用凭证");
								return 1;
							}
							catch (Exception ex)
							{
								CS_0024_003C_003E8__locals13.rc1HtjcUHYj("异常：" + ex);
								return 4;
							}
							finally
							{
								try
								{
									File.WriteAllText(path, CS_0024_003C_003E8__locals13.n9QHtZJirF5.ToString());
								}
								catch
								{
								}
							}
						case 12:
							petId = 2949;
							goto case 5;
						default:
							foreach (string item in P_0.Skip(1))
							{
								if (item.StartsWith("--pet=", StringComparison.Ordinal))
								{
									string text = item;
									if (int.TryParse(text.Substring(6, text.Length - 6), out var result4))
									{
										petId = result4;
									}
								}
							}
							goto case 0;
						case 2:
							goto end_IL_0040;
						case 5:
							flag = P_0.Any((string a) => a.Equals("--yes", StringComparison.OrdinalIgnoreCase));
							goto default;
						}
						continue;
						end_IL_000a:
						break;
					}
					break;
				}
				continue;
				end_IL_0040:
				break;
			}
		}
	}

	private static int tK1G3KIf97(string[] P_0)
	{
		CallbackScope42_0 CS_0024_003C_003E8__locals14 = new CallbackScope42_0();
		string path = Path.Combine(Path.GetTempPath(), "spirit_dump.txt");
		int result2 = default(int);
		IEnumerator<string> enumerator = default(IEnumerator<string>);
		string[] needles = default(string[]);
		while (true)
		{
			CS_0024_003C_003E8__locals14.AddHtt31pSm = new StringBuilder();
			while (true)
			{
				CS_0024_003C_003E8__locals14.V52Htwcs0V2 = "";
				int maxHits = 40;
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 992:
						break;
					case 0:
						return result2;
					case 2:
						try
						{
							while (enumerator.MoveNext())
							{
								string current = enumerator.Current;
								if (current.StartsWith("--process=", StringComparison.Ordinal))
								{
									string text = current;
									CS_0024_003C_003E8__locals14.V52Htwcs0V2 = text.Substring(10, text.Length - 10);
									continue;
								}
								if (current.StartsWith("--limit=", StringComparison.Ordinal))
								{
									string text = current;
									if (int.TryParse(text.Substring(8, text.Length - 8), out var result))
									{
										maxHits = result;
										continue;
									}
								}
								if (current.StartsWith("--needle=", StringComparison.Ordinal))
								{
									string text = current;
									needles = text.Substring(9, text.Length - 9).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
								}
							}
						}
						finally
						{
							enumerator?.Dispose();
						}
						goto case 4;
					default:
						goto end_IL_0007;
					case 1:
						goto end_IL_010b;
					case 12:
						needles = new string[6] { "spirit_train", "buy_items", "has_item", "vip_tab_state", "privacy_agreement", "angel_key" };
						enumerator = P_0.Skip(1).GetEnumerator();
						goto case 2;
					case 4:
						try
						{
							List<Process> list = Process.GetProcesses().Where(delegate(Process p)
							{
								try
								{
									bool result3;
									if (CS_0024_003C_003E8__locals14.V52Htwcs0V2.Length == 0)
									{
										if (p.ProcessName.Contains("Mx-Micro", StringComparison.OrdinalIgnoreCase) || p.ProcessName.Contains("明曦", StringComparison.OrdinalIgnoreCase) || p.ProcessName.Contains("KongLing", StringComparison.OrdinalIgnoreCase))
										{
											return true;
										}
										result3 = p.ProcessName.Contains("msedgewebview2", StringComparison.OrdinalIgnoreCase);
									}
									else
									{
										result3 = p.ProcessName.Contains(CS_0024_003C_003E8__locals14.V52Htwcs0V2, StringComparison.OrdinalIgnoreCase);
									}
									return result3;
								}
								catch
								{
									return false;
								}
							}).OrderByDescending(delegate(Process p)
							{
								try
								{
									return p.WorkingSet64;
								}
								catch
								{
									return 0L;
								}
							})
								.ToList();
							string[] obj = new string[7]
							{
								"=== dump start ",
								DateTime.Now.ToString("HH:mm:ss"),
								" match=[",
								CS_0024_003C_003E8__locals14.V52Htwcs0V2,
								"] 进程数=",
								null,
								null
							};
							result2 = list.Count;
							obj[5] = result2.ToString();
							obj[6] = " ===";
							CS_0024_003C_003E8__locals14.qoiHtUt67hu(string.Concat(obj));
							foreach (Process item in list.Take(8))
							{
								long num4 = 0L;
								try
								{
									num4 = item.WorkingSet64 / 1048576;
								}
								catch
								{
								}
								CS_0024_003C_003E8__locals14.qoiHtUt67hu("");
								string[] obj3 = new string[7] { "### ", item.ProcessName, "(", null, null, null, null };
								result2 = item.Id;
								obj3[3] = result2.ToString();
								obj3[4] = ") ";
								obj3[5] = num4.ToString();
								obj3[6] = "MB";
								CS_0024_003C_003E8__locals14.qoiHtUt67hu(string.Concat(obj3));
								foreach (string item2 in SpiritTrainCredentialsScanner.DumpNeedles(item, needles, maxHits))
								{
									CS_0024_003C_003E8__locals14.qoiHtUt67hu(item2);
									foreach (SpiritTrainCredentialsScanner.SpiritTrainUrlHit item3 in SpiritTrainCredentialsScanner.ExtractHits(item2))
									{
										CS_0024_003C_003E8__locals14.qoiHtUt67hu("   => " + item3.Api + " " + item3.Credentials.Describe());
									}
								}
							}
							CS_0024_003C_003E8__locals14.qoiHtUt67hu("");
							CS_0024_003C_003E8__locals14.qoiHtUt67hu("=== dump end ===");
							result2 = 0;
						}
						finally
						{
							try
							{
								File.WriteAllText(path, CS_0024_003C_003E8__locals14.AddHtt31pSm.ToString());
							}
							catch
							{
							}
						}
						goto case 0;
					}
					continue;
					end_IL_0007:
					break;
				}
				continue;
				end_IL_010b:
				break;
			}
		}
	}

	private static int qsJGVZOEPl(string[] P_0)
	{
		string path = Path.Combine(Path.GetTempPath(), "spirit_c5.txt");
		CallbackScope43_0 _003C_003Ec__DisplayClass43_1 = default(CallbackScope43_0);
		_003C_003Ec__DisplayClass43_1.zZbHtCNL9kB = new StringBuilder();
		try
		{
			SpiritTrainCredentials spiritTrainCredentials = SpiritTrainCredentialsScanner.FindValidated(2949, 0u);
			SpiritTrainClient spiritTrainClient = default(SpiritTrainClient);
			string url = default(string);
			TaskAwaiter<string> awaiter = default(TaskAwaiter<string>);
			while (true)
			{
				IL_00ab:
				if ((object)spiritTrainCredentials == null)
				{
					int num2 = 12;
					while (true)
					{
						IL_00b4:
						n3nGROiksb("没有可用凭证", ref _003C_003Ec__DisplayClass43_1);
						num2 = 4;
						while (true)
						{
							switch (num2)
							{
							case 992:
								break;
							case 3:
								goto end_IL_00ab;
							case 4:
								return 1;
							case 1:
								goto end_IL_0039;
							case 2:
								goto IL_00ab;
							case 12:
								goto IL_00b4;
							default:
								goto IL_00c6;
							}
							continue;
							end_IL_0039:
							break;
						}
						break;
					}
					goto IL_0090;
				}
				goto IL_00c6;
				IL_00c6:
				spiritTrainClient = new SpiritTrainClient(spiritTrainCredentials);
				url = "https://17roco.qq.com/cgi-bin/spirit_train?angel_uin=" + Uri.EscapeDataString(spiritTrainCredentials.AngelUin) + "&angel_key=" + Uri.EscapeDataString(spiritTrainCredentials.AngelKey) + "&time=" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + "&cmd=5&unkown=" + Uri.EscapeDataString(spiritTrainCredentials.Unknown) + "&skey=" + Uri.EscapeDataString(spiritTrainCredentials.Skey) + "&platfrom=2";
				goto IL_0090;
				IL_0090:
				awaiter = spiritTrainClient.RawGetAsync(url).GetAwaiter();
				break;
				end_IL_00ab:
				break;
			}
			string result = awaiter.GetResult();
			n3nGROiksb("=== cmd=5 返回原文 ===", ref _003C_003Ec__DisplayClass43_1);
			n3nGROiksb(result, ref _003C_003Ec__DisplayClass43_1);
			return 0;
		}
		catch (Exception ex)
		{
			n3nGROiksb("异常：" + ex, ref _003C_003Ec__DisplayClass43_1);
			return 3;
		}
		finally
		{
			try
			{
				File.WriteAllText(path, _003C_003Ec__DisplayClass43_1.zZbHtCNL9kB.ToString());
			}
			catch
			{
			}
		}
	}

	private static int t4eGlYN9nS(string[] P_0)
	{
		CallbackScope44_0 CS_0024_003C_003E8__locals15 = new CallbackScope44_0();
		string path = Path.Combine(Path.GetTempPath(), "spirit_enum.csv");
		CS_0024_003C_003E8__locals15.oYGHtXVBI9S = new StringBuilder();
		int petId = 3018;
		int num2 = 0;
		int num3 = 50;
		bool flag = P_0.Any((string a) => a.Equals("--yes", StringComparison.OrdinalIgnoreCase));
		foreach (string item in P_0.Skip(1))
		{
			if (item.StartsWith("--pet=", StringComparison.Ordinal))
			{
				string text = item;
				if (int.TryParse(text.Substring(6, text.Length - 6), out var result))
				{
					petId = result;
					continue;
				}
			}
			if (item.StartsWith("--from=", StringComparison.Ordinal))
			{
				string text = item;
				if (int.TryParse(text.Substring(7, text.Length - 7), out var result2))
				{
					num2 = result2;
					continue;
				}
			}
			if (item.StartsWith("--to=", StringComparison.Ordinal))
			{
				string text = item;
				if (int.TryParse(text.Substring(5, text.Length - 5), out var result3))
				{
					num3 = result3;
				}
			}
		}
		List<string> list = new List<string> { "addtype,result,msg,type,attrs" };
		int result5 = default(int);
		try
		{
			SpiritTrainCredentials spiritTrainCredentials = SpiritTrainCredentialsScanner.FindValidated(petId, 0u, delegate(string s)
			{
				CS_0024_003C_003E8__locals15.oYGHtXVBI9S.AppendLine(DateTime.Now.ToString("HH:mm:ss") + " " + s);
			});
			if ((object)spiritTrainCredentials != null)
			{
				SpiritTrainUseResult result6 = default(SpiritTrainUseResult);
				int num7 = default(int);
				int num8 = default(int);
				TaskAwaiter<SpiritTrainUseResult> awaiter2 = default(TaskAwaiter<SpiritTrainUseResult>);
				SpiritTrainResult result7 = default(SpiritTrainResult);
				long catchTime = default(long);
				(int, int, long) tuple = default((int, int, long));
				(int, int, long)[] array2 = default((int, int, long)[]);
				int num9 = default(int);
				TaskAwaiter<SpiritTrainResult> awaiter3 = default(TaskAwaiter<SpiritTrainResult>);
				SpiritTrainResult result9 = default(SpiritTrainResult);
				SpiritTrainResult result10 = default(SpiritTrainResult);
				SpiritTrainState result11 = default(SpiritTrainState);
				while (true)
				{
					IL_041e:
					SpiritTrainClient spiritTrainClient = new SpiritTrainClient(spiritTrainCredentials)
					{
						Trace = delegate(string s)
						{
							CS_0024_003C_003E8__locals15.oYGHtXVBI9S.AppendLine(DateTime.Now.ToString("HH:mm:ss") + " " + s);
						}
					};
					(int, int, long)[] array = new(int, int, long)[3]
					{
						(2, 2, 67373731L),
						(1, 2, 67373701L),
						(0, 0, 67373623L)
					};
					int num5 = 29;
					while (true)
					{
						int num6 = num2;
						while (true)
						{
							IL_032d:
							if (num6 <= num3)
							{
								while (true)
								{
									IL_02b3:
									TaskAwaiter<SpiritTrainState> awaiter = spiritTrainClient.QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter();
									while (true)
									{
										IL_014e:
										SpiritTrainState result4 = awaiter.GetResult();
										CS_0024_003C_003E8__locals15.iM5HthcKxyj("[addtype=" + num6 + "] 起始 " + result4.Describe());
										while (true)
										{
											IL_02f2:
											if (result4.Limit > 0 && result4.Times >= result4.Limit)
											{
												goto IL_0534;
											}
											if (!flag)
											{
												num5 = 5;
												while (true)
												{
													IL_04e8:
													CS_0024_003C_003E8__locals15.iM5HthcKxyj("dry：加 --yes 才真的跑");
													num5 = 48;
													while (true)
													{
														switch (num5)
														{
														case 1028:
															break;
														case 29:
															goto end_IL_0028;
														case 1:
															goto IL_014e;
														case 0:
															goto IL_0171;
														case 35:
															goto IL_0194;
														case 2:
														case 3:
															goto IL_01eb;
														case 10:
															goto IL_01f6;
														case 18:
															goto IL_0218;
														case 8:
															goto IL_022e;
														default:
															goto IL_0233;
														case 4:
															goto IL_0264;
														case 7:
														case 39:
															goto IL_0271;
														case 48:
															result5 = 0;
															return result5;
														case 15:
															goto IL_02a5;
														case 25:
															goto IL_02b3;
														case 28:
															goto IL_02d4;
														case 11:
															goto IL_02e2;
														case 20:
															goto IL_02f2;
														case 22:
															goto end_IL_011e;
														case 9:
															goto IL_031c;
														case 24:
														case 36:
															goto IL_032d;
														case 12:
														case 13:
															goto end_IL_000b;
														case 17:
															goto IL_039f;
														case 16:
														case 23:
														case 31:
														case 32:
															goto IL_03ad;
														case 33:
															goto IL_0402;
														case 27:
															goto IL_041e;
														case 30:
															goto IL_043f;
														case 14:
														case 19:
															goto IL_0444;
														case 37:
															goto IL_0454;
														case 5:
															goto IL_04e8;
														case 34:
															goto IL_050a;
														case 38:
															goto IL_0534;
														case 26:
															goto IL_0544;
														case 40:
															goto IL_0560;
														case 6:
															goto IL_057f;
														}
														continue;
														end_IL_0028:
														break;
													}
													break;
												}
												break;
											}
											goto IL_01f6;
											IL_0171:
											num6++;
											goto IL_032d;
											IL_0218:
											if (!result6.Ok)
											{
												goto IL_0544;
											}
											num7++;
											num8++;
											goto IL_0264;
											IL_039f:
											result6 = awaiter2.GetResult();
											goto IL_0218;
											IL_022e:
											num8 = 0;
											goto IL_0264;
											IL_0534:
											CS_0024_003C_003E8__locals15.iM5HthcKxyj("今日次数已满，停止");
											goto IL_03ad;
											IL_01f6:
											result7 = spiritTrainClient.ResetAsync(petId, result4.CatchTime).GetAwaiter().GetResult();
											CS_0024_003C_003E8__locals15.iM5HthcKxyj("  cmd=8 → ok=" + result7.Ok + " msg=" + result7.Message);
											goto IL_031c;
											IL_031c:
											if (result7.Ok)
											{
												goto IL_0271;
											}
											goto IL_0560;
											IL_0271:
											awaiter = spiritTrainClient.QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter();
											goto IL_02e2;
											IL_02e2:
											catchTime = awaiter.GetResult().CatchTime;
											if (catchTime > 0)
											{
												num7 = 0;
												num5 = 37;
												goto IL_0454;
											}
											goto IL_0233;
											IL_0233:
											CS_0024_003C_003E8__locals15.iM5HthcKxyj("  没有 catchtime，停止");
											goto IL_03ad;
											IL_0264:
											if (num8 < 3)
											{
												awaiter2 = spiritTrainClient.UseItemExAsync(petId, catchTime, tuple.Item1, tuple.Item2, tuple.Item3, 1).GetAwaiter();
												goto IL_039f;
											}
											goto IL_01eb;
											IL_0454:
											array2 = array;
											goto IL_043f;
											IL_043f:
											num9 = 0;
											goto IL_0444;
											IL_0444:
											if (num9 >= array2.Length)
											{
												SpiritTrainState result8 = spiritTrainClient.QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter().GetResult();
												CS_0024_003C_003E8__locals15.iM5HthcKxyj("  培养 x" + num7 + " → " + result8.Describe());
												goto IL_050a;
											}
											tuple = array2[num9];
											goto IL_022e;
											IL_0560:
											CS_0024_003C_003E8__locals15.iM5HthcKxyj("  遗忘失败，停止");
											goto IL_03ad;
											IL_050a:
											awaiter3 = spiritTrainClient.CommitAsync(petId, catchTime, num6).GetAwaiter();
											goto IL_02a5;
											IL_02a5:
											result9 = awaiter3.GetResult();
											awaiter3 = spiritTrainClient.ConfirmAsync(petId, catchTime).GetAwaiter();
											num5 = 33;
											goto IL_0402;
											IL_0402:
											result10 = awaiter3.GetResult();
											goto IL_0194;
											IL_0194:
											awaiter = spiritTrainClient.QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter();
											goto IL_02d4;
											IL_02d4:
											result11 = awaiter.GetResult();
											goto IL_057f;
											IL_057f:
											list.Add(num6 + "," + (result9.Ok ? "ok" : "fail") + "," + (result9.Message + "|c4:" + result10.Message).Replace(",", "/") + "," + result11.Type + "," + string.Join("/", result11.Attrs));
											string[] obj = new string[10]
											{
												"  cmd=6 addtype=",
												num6.ToString(),
												" → ok=",
												result9.Ok.ToString(),
												" msg=",
												result9.Message,
												" | type=",
												null,
												null,
												null
											};
											num9 = result11.Type;
											obj[7] = num9.ToString();
											obj[8] = " attrs=";
											obj[9] = string.Join(",", result11.Attrs);
											CS_0024_003C_003E8__locals15.iM5HthcKxyj(string.Concat(obj));
											goto IL_0171;
											IL_0544:
											CS_0024_003C_003E8__locals15.iM5HthcKxyj("  培养停在 " + result6.Message);
											goto IL_01eb;
											IL_01eb:
											num9++;
											goto IL_0444;
										}
										break;
									}
									break;
								}
								break;
							}
							goto IL_03ad;
							IL_03ad:
							result5 = 0;
							return result5;
						}
						continue;
						end_IL_011e:
						break;
					}
					break;
				}
			}
			CS_0024_003C_003E8__locals15.iM5HthcKxyj("没有可用凭证");
			result5 = 1;
			return result5;
			end_IL_000b:;
		}
		catch (Exception ex)
		{
			CS_0024_003C_003E8__locals15.iM5HthcKxyj("异常：" + ex);
			result5 = 3;
			return result5;
		}
		finally
		{
			try
			{
				File.WriteAllText(path, CS_0024_003C_003E8__locals15.oYGHtXVBI9S.ToString() + "\n\n=== CSV ===\n" + string.Join("\n", list));
			}
			catch
			{
			}
		}
		return result5;
	}

	private static int D4JGIWytve(string[] P_0)
	{
		string path = Path.Combine(Path.GetTempPath(), "spirit_cred_scan.txt");
		SpiritTrainCredentials spiritTrainCredentials = SpiritTrainCredentialsScanner.FindValidated(2949, 414161302u);
		File.WriteAllText(path, ((object)spiritTrainCredentials == null) ? "null" : $"found uin={spiritTrainCredentials.AngelUin} keyLen={spiritTrainCredentials.AngelKey.Length} skeyLen={spiritTrainCredentials.Skey.Length} unkLen={spiritTrainCredentials.Unknown.Length}");
		return 0;
	}

	private static int g4vGWftkbS(string[] P_0)
	{
		string path = Path.Combine(Path.GetTempPath(), "spirit_train_query.txt");
		int result;
		int petId = ((P_0.Length > 1 && int.TryParse(P_0[1], out result)) ? result : 2949);
		SpiritTrainCredentials spiritTrainCredentials = SpiritTrainCredentialsScanner.FindValidated(petId, 0u);
		if ((object)spiritTrainCredentials == null)
		{
			File.WriteAllText(path, "no credentials");
			return 1;
		}
		SpiritTrainState result2 = new SpiritTrainClient(spiritTrainCredentials).QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter().GetResult();
		File.WriteAllText(path, $"ok={result2.Ok} msg={result2.Message} times={result2.Times}/{result2.Limit} pet={result2.PetId} level={result2.Level} catch={result2.CatchTime} intimacy={result2.Intimacy} type={result2.Type} attrs={string.Join(',', result2.Attrs)}");
		if (!result2.Ok)
		{
			return 2;
		}
		return 0;
	}

	private static int zmoGqmTRbn(string[] P_0)
	{
		int num = 2;
		while (true)
		{
			string path = Path.Combine(Path.GetTempPath(), "spirit_train_items.txt");
			while (true)
			{
				IL_0111:
				SpiritTrainCredentials spiritTrainCredentials = SpiritTrainCredentialsScanner.Find();
				if ((object)spiritTrainCredentials != null)
				{
					SpiritTrainClient spiritTrainClient = new SpiritTrainClient(spiritTrainCredentials);
					bool? result = spiritTrainClient.HasItemAsync(67373623L).GetAwaiter().GetResult();
					bool? result2 = spiritTrainClient.HasItemAsync(67373701L).GetAwaiter().GetResult();
					bool? result3 = spiritTrainClient.HasItemAsync(67373731L).GetAwaiter().GetResult();
					File.WriteAllText(path, $"food={result} health={result2} treat={result3}");
				}
				else
				{
					while (true)
					{
						IL_012c:
						File.WriteAllText(path, "no credentials");
						num = 10;
						while (true)
						{
							switch (num)
							{
							case 991:
								break;
							case 10:
								return 1;
							case 3:
								goto end_IL_0008;
							default:
								goto IL_0111;
							case 2:
								goto end_IL_0111;
							case 0:
								goto IL_012c;
							}
							continue;
							end_IL_0008:
							break;
						}
						break;
					}
				}
				return 0;
				end_IL_0111:
				break;
			}
		}
	}

	private static int sADGvZGdb2(string[] P_0)
	{
		string fullPath = Path.GetFullPath((P_0.Length > 1) ? P_0[1] : Path.Combine(AppContext.BaseDirectory, "pet.png"));
		RecoveredApplicationConfiguration.Initialize();
		SetConfig(AppConfig.Load());
		SetGameApi(new RocoApi(GetConfig()));
		using GameForm gameForm = new GameForm(new LoginTicket("0", "0", "", "", "", ""), chromeOnly: true);
		gameForm.PrepareSnapshot();
		int page = (P_0.Any((string a) => a.Equals("talent", StringComparison.OrdinalIgnoreCase)) ? 1 : (P_0.Any((string a) => a.Equals("effort", StringComparison.OrdinalIgnoreCase)) ? 2 : 0));
		gameForm.ShowPetAssistantDemo(page);
		gameForm.StartPosition = FormStartPosition.Manual;
		gameForm.Location = new Point(-4000, -4000);
		gameForm.Show();
		Application.DoEvents();
		Thread.Sleep(250);
		Application.DoEvents();
		Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
		Size clientSize = gameForm.ClientSize;
		using (Bitmap bitmap = new Bitmap(clientSize.Width, gameForm.ClientSize.Height))
		{
			gameForm.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
			bitmap.Save(fullPath, ImageFormat.Png);
		}
		gameForm.Close();
		return 0;
	}

	private static int Gl1GBNNrIq(string[] P_0)
	{
		CallbackScope49_0 CS_0024_003C_003E8__locals2 = new CallbackScope49_0();
		object path;
		if (P_0.Length > 1)
		{
			if (P_0[1].EndsWith(".png"))
			{
				path = P_0[1];
				goto IL_0267;
			}
		}
		path = Path.Combine(AppContext.BaseDirectory, "routine.png");
		goto IL_0267;
		IL_0267:
		string fullPath = Path.GetFullPath((string)path);
		RecoveredApplicationConfiguration.Initialize();
		CS_0024_003C_003E8__locals2.HkoHtQagg2b = new List<MicroOperationPet>
		{
			new MicroOperationPet(1, "圣湮伊莱娜", new MicroOperationSkill[4]
			{
				new MicroOperationSkill(2433, "壁立长云", 6, 6),
				new MicroOperationSkill(2434, "析界成微", 4, 4),
				new MicroOperationSkill(2437, "沉彩飞光", 12, 12),
				new MicroOperationSkill(2436, "天动地坼", 9, 9)
			}),
			new MicroOperationPet(2, "诺格佩勒", new MicroOperationSkill[2]
			{
				new MicroOperationSkill(2686, "金灯烛夜", 12, 12),
				new MicroOperationSkill(2682, "乾明四至", 4, 4)
			}),
			new MicroOperationPet(3, "伊瑟拉", new MicroOperationSkill[1]
			{
				new MicroOperationSkill(2598, "锦瑟", 4, 4)
			})
		};
		int result = default(int);
		using (MicroOperationAssistantForm reoJQFy81QXOu6kjfUlt = new MicroOperationAssistantForm(() => CS_0024_003C_003E8__locals2.HkoHtQagg2b, null, null, (MicroOperationAssistantForm _) => Task.CompletedTask))
		{
			UiScaleManager.GSPyFdn57jA(reoJQFy81QXOu6kjfUlt, tKrGO4RS9n());
			reoJQFy81QXOu6kjfUlt.StartPosition = FormStartPosition.Manual;
			reoJQFy81QXOu6kjfUlt.Location = new Point(-4000, -4000);
			int num2 = 5;
			Bitmap bitmap = default(Bitmap);
			while (true)
			{
				IL_018c:
				reoJQFy81QXOu6kjfUlt.Show();
				Application.DoEvents();
				int num3 = 2;
				while (true)
				{
					num2 = num3;
					while (true)
					{
						switch (num2)
						{
						case 994:
							continue;
						case 14:
							result = 0;
							return result;
						case 2:
							Thread.Sleep(250);
							Application.DoEvents();
							goto case 3;
						case 3:
							Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
							goto case 4;
						case 5:
							break;
						case 4:
							bitmap = new Bitmap(reoJQFy81QXOu6kjfUlt.Width, reoJQFy81QXOu6kjfUlt.Height);
							goto default;
						case 0:
							goto end_IL_012f;
						default:
							try
							{
								reoJQFy81QXOu6kjfUlt.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
								bitmap.Save(fullPath, ImageFormat.Png);
							}
							finally
							{
								((IDisposable)bitmap)?.Dispose();
							}
							goto end_IL_012f;
						case 6:
							goto end_IL_012e;
						}
						goto IL_018c;
						end_IL_012f:
						break;
					}
					reoJQFy81QXOu6kjfUlt.Close();
					num3 = 14;
					continue;
					end_IL_012e:
					break;
				}
				break;
			}
		}
		return result;
	}

	private static int GTxGjSPinP(string[] P_0)
	{
		CallbackScope50_0 CS_0024_003C_003E8__locals3 = new CallbackScope50_0();
		object path;
		if (P_0.Length > 1)
		{
			if (P_0[1].EndsWith(".png"))
			{
				path = P_0[1];
				goto IL_0184;
			}
		}
		path = Path.Combine(AppContext.BaseDirectory, "pressure.png");
		goto IL_0184;
		IL_0184:
		string fullPath = Path.GetFullPath((string)path);
		RecoveredApplicationConfiguration.Initialize();
		CS_0024_003C_003E8__locals3.WtoHt2N5hLB = new string[6] { "光之雪莉", "圣湮伊莱娜", "砾尊狂狮", "煌明火王", "伊瑟拉", "诺格佩勒" };
		using HealthPressurePlanForm kEvSfcySONKsOiGIg6Nx = new HealthPressurePlanForm(CS_0024_003C_003E8__locals3.WtoHt2N5hLB.Select((string _, int i) => new TeamPet(i + 1, i + 1, 100, Array.Empty<TeamSkill>())).ToArray(), delegate(TeamPet p)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 3);
			defaultInterpolatedStringHandler.AppendFormatted(p.Slot);
			defaultInterpolatedStringHandler.AppendLiteral(" 号位 · ");
			defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals3.WtoHt2N5hLB[p.Slot - 1]);
			defaultInterpolatedStringHandler.AppendLiteral(" Lv");
			defaultInterpolatedStringHandler.AppendFormatted(p.Level);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		});
		kEvSfcySONKsOiGIg6Nx.StartPosition = FormStartPosition.Manual;
		kEvSfcySONKsOiGIg6Nx.Location = new Point(-4000, -4000);
		Bitmap bitmap = default(Bitmap);
		while (true)
		{
			kEvSfcySONKsOiGIg6Nx.Show();
			while (true)
			{
				IL_009a:
				Application.DoEvents();
				int num2 = 13;
				while (true)
				{
					switch (num2)
					{
					case 993:
						break;
					case 2:
						goto end_IL_0012;
					case 13:
						Thread.Sleep(250);
						goto default;
					case 0:
						Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
						bitmap = new Bitmap(kEvSfcySONKsOiGIg6Nx.Width, kEvSfcySONKsOiGIg6Nx.Height);
						goto case 5;
					case 3:
						goto IL_009a;
					default:
						Application.DoEvents();
						goto case 0;
					case 4:
						return 0;
					case 5:
						try
						{
							kEvSfcySONKsOiGIg6Nx.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
							bitmap.Save(fullPath, ImageFormat.Png);
						}
						finally
						{
							((IDisposable)bitmap)?.Dispose();
						}
						kEvSfcySONKsOiGIg6Nx.Close();
						goto case 4;
					}
					continue;
					end_IL_0012:
					break;
				}
				break;
			}
		}
	}

	private static BattleInsight? dD4GZgrF5f(string P_0)
	{
		try
		{
			if (!File.Exists(P_0))
			{
				return null;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(P_0));
			BattleWatcher battleWatcher = new BattleWatcher();
			JsonElement.ArrayEnumerator arrayEnumerator = jsonDocument.RootElement.EnumerateArray();
			foreach (JsonElement item in arrayEnumerator)
			{
				if (!item.TryGetProperty("cmd", out var value))
				{
					continue;
				}
				if (!item.TryGetProperty("hex", out var value2))
				{
					continue;
				}
				string text = value.GetString();
				string text2 = value2.GetString();
				if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
				{
					continue;
				}
				uint num3 = Convert.ToUInt32(text.Replace("0x", ""), 16);
				byte[] body = Convert.FromHexString(text2);
				if (num3 == 720900)
				{
					CombatResultInfo combatResInfo = CombatCodec.DecodeFightResult(body).CombatResInfo;
					if (combatResInfo != null && combatResInfo.Finished != 0)
					{
						break;
					}
				}
				battleWatcher.FeedRaw(num3, body);
			}
			return BattleInsight.From(battleWatcher.Model?.State);
		}
		catch
		{
			return null;
		}
	}

	private static void zMEGUQmaeu(string P_0)
	{
		if (MxClient.Core.Privacy.LocalTestPrivacy.OperatorServicesDisabled)
		{
			return;
		}
		CallbackScope52_0 CS_0024_003C_003E8__locals11 = new CallbackScope52_0();
		CS_0024_003C_003E8__locals11.rvpHtktZDRF = P_0;
		try
		{
			CS_0024_003C_003E8__locals11.aYmHtp0BYjS = null;
			int num = 0;
			while (CS_0024_003C_003E8__locals11.aYmHtp0BYjS == null)
			{
				CS_0024_003C_003E8__locals11.aYmHtp0BYjS = Application.OpenForms.Cast<Form>().FirstOrDefault(delegate(Form f)
				{
					return f.Visible && f.IsHandleCreated;
				}) ?? Application.OpenForms.Cast<Form>().FirstOrDefault((Form f) => f.IsHandleCreated);
				if (CS_0024_003C_003E8__locals11.aYmHtp0BYjS == null)
				{
					Thread.Sleep(100);
				}
				num++;
				if (num >= 20)
				{
					break;
				}
			}
			if (CS_0024_003C_003E8__locals11.aYmHtp0BYjS == null)
			{
				Console.Error.WriteLine("[mimi] " + (string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals11.rvpHtktZDRF) ? "该 QQ 已被禁用" : CS_0024_003C_003E8__locals11.rvpHtktZDRF));
				Environment.Exit(0);
				return;
			}
			Task.Delay(TimeSpan.FromSeconds(30.0)).ContinueWith(delegate
			{
				Environment.Exit(0);
			});
			CS_0024_003C_003E8__locals11.aYmHtp0BYjS.BeginInvoke(delegate
			{
				int num3 = 1;
				while (true)
				{
					switch (num3)
					{
					case 989:
						continue;
					case 1:
						try
						{
							using AuthorizationStoppedForm l6I2jxyYp2NpmJhySann2 = new AuthorizationStoppedForm(CS_0024_003C_003E8__locals11.rvpHtktZDRF);
							UiScaleManager.GSPyFdn57jA(l6I2jxyYp2NpmJhySann2, UiScaleManager.j2hyFnuv4WA);
							l6I2jxyYp2NpmJhySann2.ShowDialog(CS_0024_003C_003E8__locals11.aYmHtp0BYjS);
						}
						catch
						{
						}
						break;
					}
					break;
				}
				Environment.Exit(0);
			});
		}
		catch
		{
			Environment.Exit(0);
		}
	}

	[DllImport("kernel32.dll", EntryPoint = "AttachConsole")]
	private static extern bool RdJGmRA3Qe(int P_0);

	private static void QPeGtZulPO()
	{
		try
		{
			if (RdJGmRA3Qe(-1))
			{
				Console.SetOut(new StreamWriter(Console.OpenStandardOutput())
				{
					AutoFlush = true
				});
			}
		}
		catch
		{
		}
	}

	private static int q1JGwPH9Dp(string[] P_0)
	{
		QPeGtZulPO();
		CallbackScope55_0 _003C_003Ec__DisplayClass55_1 = default(CallbackScope55_0);
		_003C_003Ec__DisplayClass55_1.PwQHtsNksFP = new List<string>();
		Version version = Type.GetTypeFromHandle(typeof(global::MxClient.Startup.ApplicationStartup).TypeHandle).Assembly.GetName().Version ?? new Version(1, 0, 0, 0);
		string text = version.Major + "." + version.Minor + "." + version.Build;
		EI6GQwLPpc("version = " + text, ref _003C_003Ec__DisplayClass55_1);
		EI6GQwLPpc("server  = " + (MimiServerConfig.LicenseBaseUrl ?? "(未配置)"), ref _003C_003Ec__DisplayClass55_1);
		EI6GQwLPpc("pubkey  = " + ((MimiServerConfig.LicensePublicKey == null) ? "(未配置)" : "已内置"), ref _003C_003Ec__DisplayClass55_1);
		EI6GQwLPpc("device  = " + MimiLicense.DeviceId(), ref _003C_003Ec__DisplayClass55_1);
		EI6GQwLPpc("enabled = " + MimiServerLicense.Enabled, ref _003C_003Ec__DisplayClass55_1);
		int result = 2;
		try
		{
			if (!MimiServerLicense.Enabled)
			{
				return 2;
			}
			string text2 = ((P_0.Length > 1) ? P_0[1] : "");
			if (!text2.StartsWith("open", StringComparison.OrdinalIgnoreCase))
			{
				if (!MimiLicense.IsWellFormed(text2))
				{
					ServerLicenseState serverLicenseState = MimiServerLicense.Load();
					EI6GQwLPpc((serverLicenseState == null) ? "cache   = (空)" : $"cache   = {serverLicenseState.Key} expires={serverLicenseState.LicenseExpiresAt:u} revoked={serverLicenseState.Revoked}", ref _003C_003Ec__DisplayClass55_1);
					ServerLicenseResult result2 = MimiServerLicense.VerifyAsync(text).GetAwaiter().GetResult();
					EI6GQwLPpc($"verify valid={result2.Valid} reason={result2.Reason} msg={result2.Message}", ref _003C_003Ec__DisplayClass55_1);
					result = ((!result2.Valid) ? 1 : 0);
				}
				else
				{
					ServerLicenseResult result3 = MimiServerLicense.ActivateAsync(text2, text).GetAwaiter().GetResult();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 3);
					defaultInterpolatedStringHandler.AppendLiteral("activate valid=");
					defaultInterpolatedStringHandler.AppendFormatted(result3.Valid);
					defaultInterpolatedStringHandler.AppendLiteral(" reason=");
					defaultInterpolatedStringHandler.AppendFormatted(result3.Reason);
					defaultInterpolatedStringHandler.AppendLiteral(" msg=");
					defaultInterpolatedStringHandler.AppendFormatted(result3.Message);
					EI6GQwLPpc(defaultInterpolatedStringHandler.ToStringAndClear(), ref _003C_003Ec__DisplayClass55_1);
					ServerLicenseState state = result3.State;
					if (state != null)
					{
						EI6GQwLPpc($"  key={state.Key} plan={state.Plan} device={state.Device} expires={state.LicenseExpiresAt:u} tokenLen={state.Token.Length}", ref _003C_003Ec__DisplayClass55_1);
					}
					result = ((!result3.Valid) ? 1 : 0);
				}
			}
			else
			{
				string text3;
				if (!text2.Contains(':'))
				{
					text3 = Environment.GetEnvironmentVariable("TIANJI_QQ");
				}
				else
				{
					string text4 = text2;
					int num3 = text2.IndexOf(':') + 1;
					text3 = text4.Substring(num3, text4.Length - num3);
				}
				string text5 = text3;
				if (!string.IsNullOrWhiteSpace(text5))
				{
					MimiIdentity.SetQq(text5);
				}
				ServerLicenseResult result4 = MimiServerLicense.OpenAsync(text).GetAwaiter().GetResult();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 3);
				defaultInterpolatedStringHandler.AppendLiteral("open valid=");
				defaultInterpolatedStringHandler.AppendFormatted(result4.Valid);
				defaultInterpolatedStringHandler.AppendLiteral(" reason=");
				defaultInterpolatedStringHandler.AppendFormatted(result4.Reason);
				defaultInterpolatedStringHandler.AppendLiteral(" msg=");
				defaultInterpolatedStringHandler.AppendFormatted(result4.Message);
				EI6GQwLPpc(defaultInterpolatedStringHandler.ToStringAndClear(), ref _003C_003Ec__DisplayClass55_1);
				ServerLicenseState state2 = result4.State;
				if (state2 != null)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 4);
					defaultInterpolatedStringHandler.AppendLiteral("  plan=");
					defaultInterpolatedStringHandler.AppendFormatted(state2.Plan);
					defaultInterpolatedStringHandler.AppendLiteral(" device=");
					defaultInterpolatedStringHandler.AppendFormatted(state2.Device);
					defaultInterpolatedStringHandler.AppendLiteral(" expires=");
					defaultInterpolatedStringHandler.AppendFormatted(state2.LicenseExpiresAt, "u");
					defaultInterpolatedStringHandler.AppendLiteral(" tokenLen=");
					defaultInterpolatedStringHandler.AppendFormatted(state2.Token.Length);
					EI6GQwLPpc(defaultInterpolatedStringHandler.ToStringAndClear(), ref _003C_003Ec__DisplayClass55_1);
				}
				result = ((!result4.Valid) ? 1 : 0);
			}
		}
		catch (Exception ex)
		{
			EI6GQwLPpc("error = " + ex.GetType().Name + ": " + ex.Message, ref _003C_003Ec__DisplayClass55_1);
			result = 3;
		}
		finally
		{
			try
			{
				File.WriteAllText(Path.Combine(Path.GetTempPath(), "tianji_license_test.txt"), string.Join(Environment.NewLine, _003C_003Ec__DisplayClass55_1.PwQHtsNksFP) + Environment.NewLine);
			}
			catch
			{
			}
		}
		return result;
	}

	private static int DwiGCuUiYx(string[] P_0)
	{
		QPeGtZulPO();
		if (MimiServerLicense.Enabled)
		{
			MimiIdentity.SetQq(AppConfig.Load().LastUin);
			MimiPresence.Start();
		}
		GameData.EnsureInitialized();
		LiveOptions liveOptions = new LiveOptions();
		CallbackScope56_0 _003C_003Ec__DisplayClass56_1 = default(CallbackScope56_0);
		foreach (string item in P_0.Skip(1))
		{
			_003C_003Ec__DisplayClass56_1.dRwHtT8WT8P = item.Trim();
			switch (sDCGNEIvFZ(ref _003C_003Ec__DisplayClass56_1))
			{
			case "token":
				liveOptions.Token = LlaG21A851(ref _003C_003Ec__DisplayClass56_1);
				break;
			case "out":
				liveOptions.OutDir = LlaG21A851(ref _003C_003Ec__DisplayClass56_1);
				break;
			case "detect":
			{
				string text = LiveRunner.DetectHost();
				if (text != null)
				{
					liveOptions.Host = text;
				}
				break;
			}
			case "fight":
				liveOptions.Fight = true;
				break;
			case "tokenfile":
			{
				liveOptions.TokenFile = LlaG21A851(ref _003C_003Ec__DisplayClass56_1);
				break;
			}
			case "angel_key":
				liveOptions.AngelKey = LlaG21A851(ref _003C_003Ec__DisplayClass56_1);
				break;
			case "bare":
				liveOptions.Bare = true;
				break;
			case "routine":
			{
				liveOptions.Routine = LlaG21A851(ref _003C_003Ec__DisplayClass56_1);
				break;
			}
			case "skey":
				liveOptions.Skey = LlaG21A851(ref _003C_003Ec__DisplayClass56_1);
				break;
			case "pskey":
				liveOptions.Pskey = LlaG21A851(ref _003C_003Ec__DisplayClass56_1);
				break;
			case "code":
				liveOptions.Code = LlaG21A851(ref _003C_003Ec__DisplayClass56_1);
				break;
			case "h":
			case "help":
				Console.WriteLine("mimi --live [options]\r\n  --host=<ip>        游戏服 IP（--detect 自动从运行中的奶龙/明曦取）\r\n  --port=443\r\n  --code=<code|URL>  logintarget 的 code（也可贴整条 URL），用 login3 换票并抓 64hex token\r\n  --token=<64hex>    直接给 0x030001 的 token（跳过 login3）\r\n  --uin=<0x18AF9996> 帧头 uin（原版实测每条上行帧都填，默认 0 会被服务端挑刺）\r\n  --room=1           0x030001 的 roomType（照抄抓包）\r\n  --tokenfile=<path> 候选 token（每行一个），逐个试到能收到回包\r\n  --scene=355        目标场景（默认 355 熔岩流域）\r\n  --rival=0xC36F5    对手（默认 800501 野怪）\r\n  --fight            进场景后自动开战（协议验证脚手架）\r\n  --routine=<name>  按钮例程：fangkong(压防控) / yajingli(压精力) / weicao(战前微操)\r\n  --escape=<n>       打满 n 回合就逃跑（防队伍被多波野怪打穿）\r\n  --seconds=90       运行时长\r\n  --interval=0       两次动作最小间隔 ms（线上建议 4000）\r\n  --bare             只连接不发包（观察服务端，零副作用）\r\n  --noauto           不自动出招（只看包）\r\n  --out=live_out     日志目录\r\n  --tap=<file.jsonl> 只读旁听：把收到的每一帧写 jsonl（供 pp_live 面板实时消费）");
				return 0;
			case "uin":
			{
				liveOptions.Uin = LlaG21A851(ref _003C_003Ec__DisplayClass56_1);
				break;
			}
			case "tap":
				liveOptions.Tap = LlaG21A851(ref _003C_003Ec__DisplayClass56_1);
				break;
			case "host":
				liveOptions.Host = LlaG21A851(ref _003C_003Ec__DisplayClass56_1);
				break;
			case "noauto":
				liveOptions.NoAutoPlay = true;
				break;
			case "port":
			{
				liveOptions.Port = (int.TryParse(LlaG21A851(ref _003C_003Ec__DisplayClass56_1), out var result3) ? result3 : liveOptions.Port);
				break;
			}
			case "room":
			{
				liveOptions.Room = (ushort.TryParse(LlaG21A851(ref _003C_003Ec__DisplayClass56_1), out var result8) ? result8 : liveOptions.Room);
				break;
			}
			case "scene":
			{
				liveOptions.Scene = (ushort.TryParse(LlaG21A851(ref _003C_003Ec__DisplayClass56_1), out var result7) ? result7 : liveOptions.Scene);
				break;
			}
			case "rival":
			{
				liveOptions.Rival = (uint.TryParse(LlaG21A851(ref _003C_003Ec__DisplayClass56_1), out var result5) ? result5 : (uint.TryParse(LlaG21A851(ref _003C_003Ec__DisplayClass56_1).Replace("0x", ""), NumberStyles.HexNumber, null, out var result6) ? result6 : liveOptions.Rival));
				break;
			}
			case "seconds":
			{
				liveOptions.Seconds = (int.TryParse(LlaG21A851(ref _003C_003Ec__DisplayClass56_1), out var result4) ? result4 : liveOptions.Seconds);
				break;
			}
			case "interval":
			{
				liveOptions.IntervalMs = (int.TryParse(LlaG21A851(ref _003C_003Ec__DisplayClass56_1), out var result2) ? result2 : liveOptions.IntervalMs);
				break;
			}
			case "escape":
			{
				liveOptions.EscapeAfterRound = (uint.TryParse(LlaG21A851(ref _003C_003Ec__DisplayClass56_1), out var result) ? result : 0u);
				break;
			}
			}
		}
		return LiveRunner.RunAsync(liveOptions).GetAwaiter().GetResult();
	}

	internal static string tICGhPZP2F(string P_0)
	{
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(P_0))).Substring(0, 16);
	}

	static ApplicationStartup()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		MainObfuscationRuntime.y9vKDXS2hFZ();
		EmbeddedAssemblyResolver.kLjw4iIsCLsZtxc4lksN0j();
		currentConfig = new AppConfig();
		gameApi = null;
	}

	[CompilerGenerated]
	internal static BattlePetCardViewModel eELGXgbqjn(string P_0, int P_1, string P_2, int P_3, string[] P_4, string[] P_5, bool P_6 = false)
	{
		BattlePetCardViewModel kQnsFDy37kplAbWCgm3H = new BattlePetCardViewModel
		{
			DisplayName = P_0,
			HealthPercent = P_1,
			HealthText = P_2,
			PortraitPath = "assets/watcher/pet_" + P_3 + ".png",
			SkillNames = P_4,
			SkillPpLabels = P_5
		};
		kQnsFDy37kplAbWCgm3H.EquipmentIcons = new string[3]
		{
			"assets/watcher/equip_" + P_3 + "_0.png",
			"assets/watcher/equip_" + P_3 + "_1.png",
			"assets/watcher/equip_" + P_3 + "_2.png"
		};
		if (P_6)
		{
			kQnsFDy37kplAbWCgm3H.HighlightPp[0] = true;
		}
		return kQnsFDy37kplAbWCgm3H;
	}

	[CompilerGenerated]
	internal static void n3nGROiksb(string P_0, ref CallbackScope43_0 P_1)
	{
		P_1.zZbHtCNL9kB.AppendLine(P_0);
	}

	[CompilerGenerated]
	internal static void EI6GQwLPpc(string P_0, ref CallbackScope55_0 P_1)
	{
		P_1.PwQHtsNksFP.Add(P_0);
		Console.WriteLine(P_0);
	}

	[CompilerGenerated]
	internal static string sDCGNEIvFZ(ref CallbackScope56_0 P_0)
	{
		return P_0.dRwHtT8WT8P.Split('=', 2)[0].TrimStart('-');
	}

	[CompilerGenerated]
	internal static string LlaG21A851(ref CallbackScope56_0 P_0)
	{
		if (!P_0.dRwHtT8WT8P.Contains('='))
		{
			return "";
		}
		return P_0.dRwHtT8WT8P.Split('=', 2)[1];
	}
}

using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Behavior;

using MxClient.UI.Recovered;
using MxClient.Core.Diagnostics;

namespace MxClient.Core.Diagnostics;

internal static class UnhandledExceptionReporter
{
	private static readonly ErrorDigest RJwdLQPrJP;

	private static bool GBmd8c4tDO;

	private static bool BCcdOXgxeW;

	private static bool TiwdDt6g41;

	private static Action<string>? KeTdJ5DtBN;

	[CompilerGenerated]
	private static string? L1tdd7KsJ0;

	[SpecialName]
	public static bool JqSd6PAgKp()
	{
		return TiwdDt6g41;
	}

	[SpecialName]
	public static void c6OdoLRrCD(bool P_0)
	{
		TiwdDt6g41 = P_0;
	}

	[SpecialName]
	public static int ohldSBrrZj()
	{
		return RJwdLQPrJP.Total;
	}

	[SpecialName]
	[CompilerGenerated]
	public static string? fw7dc3rRRt()
	{
		return L1tdd7KsJ0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void yIIdrn1usn(string? P_0)
	{
		L1tdd7KsJ0 = P_0;
	}

	public static void OesdKCrd6d()
	{
		if (BCcdOXgxeW)
		{
			return;
		}
		BCcdOXgxeW = true;
		AppDomain.CurrentDomain.UnhandledException += delegate(object _, UnhandledExceptionEventArgs e)
		{
			Exception ex = e.ExceptionObject as Exception;
			ExceptionDiagnostics.mnOgxveYiC5(ex, "domain", e.IsTerminating);
			if (GBmd8c4tDO)
			{
				N2wdGGbYhy(ex, "domain");
			}
		};
	}

	public static void uFHdPOYxRr(bool P_0, Action<string>? status = null)
	{
		TiwdDt6g41 = P_0;
		KeTdJ5DtBN = status;
		if (!GBmd8c4tDO)
		{
			GBmd8c4tDO = true;
			Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
			OesdKCrd6d();
			Application.ThreadException += delegate(object _, ThreadExceptionEventArgs e)
			{
				ExceptionDiagnostics.mnOgxveYiC5(e.Exception, "ui", false);
				N2wdGGbYhy(e.Exception, "ui");
			};
			TaskScheduler.UnobservedTaskException += delegate(object? _, UnobservedTaskExceptionEventArgs e)
			{
				ExceptionDiagnostics.mnOgxveYiC5(e.Exception, "task", false);
				N2wdGGbYhy(e.Exception, "task");
				e.SetObserved();
			};
		}
	}

	public static void N2wdGGbYhy(Exception? ex, string P_1)
	{
		string text = Path.Combine(AppConfig.OwnDir, "logs");
		try
		{
			Directory.CreateDirectory(text);
			string text2 = ErrorPolicy.PathFor(text, DateTime.Now);
			File.AppendAllText(text2, ErrorPolicy.Format(ex, P_1, DateTime.Now) + Environment.NewLine);
			yIIdrn1usn(text2);
		}
		catch
		{
		}
		int inWindow = RJwdLQPrJP.Record(ErrorPolicy.Tag(ex), Environment.TickCount64);
		if (TiwdDt6g41)
		{
			if (RJwdLQPrJP.ShouldSurface(inWindow))
			{
				KeTdJ5DtBN?.Invoke(ErrorPolicy.StatusFor(ex));
			}
			return;
		}
		try
		{
			ThemedMessageBox.eYTDnWsiwi(ErrorPolicy.OneLine(ex) + "\n\n日志：" + (fw7dc3rRRt() ?? "-"), "奶龙微端 · 错误", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		catch
		{
		}
	}

	static UnhandledExceptionReporter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		RJwdLQPrJP = new ErrorDigest();
		TiwdDt6g41 = true;
	}
}

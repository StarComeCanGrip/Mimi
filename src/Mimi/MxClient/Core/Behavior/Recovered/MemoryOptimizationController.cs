using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Diagnostics;

namespace MxClient.Core.Behavior.Recovered;

internal sealed class MemoryOptimizationController : IDisposable
{
	private struct ProcessMemoryCounters
	{
		public uint lwR0ioYqx4c;

		public uint pgA0iM1Ub9a;

		public nuint QYO0iSOQXN1;

		public nuint sSu0ix3TM2D;

		public nuint mjh0icKu9WE;

		public nuint ouD0irPEvit;

		public nuint xov0i583Sms;

		public nuint lDj0iLBTBWO;

		public nuint WDM0i8aKMdZ;

		public nuint x5F0iOpbJKZ;
	}

	private readonly AppConfig pi5ydbtYJbC;

	private readonly Action<string> CL5ydy9cZSj;

	private readonly Stopwatch fqTydg5ywVh;

	private readonly Timer crXydHG28FI;

	private Action? h9wyd0i3A35;

	private long IMbydE2Iq5g;

	private long vXsyduS1tvP;

	private int LRSydKtKQg5;

	private int i1vydPVCnW9;

	private nint lH3ydGrvErd;

	private bool nNbyd6NnQUq;

	private bool UkcydouJRRB;

	[CompilerGenerated]
	private int fwxydMaVYCR;

	[CompilerGenerated]
	private long yfAydSufenI;

	[CompilerGenerated]
	private string sUqydxKobkD;

	[DllImport("psapi.dll", EntryPoint = "EmptyWorkingSet", SetLastError = true)]
	private static extern bool upHyJegWHUx(nint P_0);

	[DllImport("kernel32.dll", EntryPoint = "SetProcessWorkingSetSize", SetLastError = true)]
	private static extern bool a0lyJiyE7SG(nint P_0, nint P_1, nint P_2);

	[DllImport("user32.dll", EntryPoint = "RegisterHotKey", SetLastError = true)]
	private static extern bool WLvyJFnAp00(nint P_0, int P_1, int P_2, int P_3);

	[DllImport("user32.dll", EntryPoint = "UnregisterHotKey", SetLastError = true)]
	private static extern bool Fu8yJ7jpAHu(nint P_0, int P_1);

	[DllImport("winmm.dll", EntryPoint = "timeBeginPeriod")]
	private static extern uint Ya4yJnUh5SK(uint P_0);

	[DllImport("winmm.dll", EntryPoint = "timeEndPeriod")]
	private static extern uint tyAyJaB8p3X(uint P_0);

	public MemoryOptimizationController(AppConfig P_0, Action<string> P_1)
	{
		fqTydg5ywVh = Stopwatch.StartNew();
		crXydHG28FI = new Timer();
		i1vydPVCnW9 = 33;
		sUqydxKobkD = "";
		pi5ydbtYJbC = P_0;
		CL5ydy9cZSj = P_1;
		crXydHG28FI.Tick += delegate
		{
			crXydHG28FI.Stop();
			Action action = h9wyd0i3A35;
			h9wyd0i3A35 = null;
			if (action != null)
			{
				IMbydE2Iq5g = P10yJwmfnYW();
				action();
			}
		};
	}

	[SpecialName]
	public long P10yJwmfnYW()
	{
		return fqTydg5ywVh.ElapsedMilliseconds;
	}

	[SpecialName]
	[CompilerGenerated]
	public int CmwyJhNnVBp()
	{
		return fwxydMaVYCR;
	}

	[SpecialName]
	[CompilerGenerated]
	private void iS0yJXR7ZTS(int P_0)
	{
		fwxydMaVYCR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long k8nyJQNCnak()
	{
		return yfAydSufenI;
	}

	[SpecialName]
	[CompilerGenerated]
	private void QOJyJN7v4Kt(long P_0)
	{
		yfAydSufenI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string e7HyJ9J6RGW()
	{
		return sUqydxKobkD;
	}

	[SpecialName]
	[CompilerGenerated]
	private void xJuyJkcppKY(string P_0)
	{
		sUqydxKobkD = P_0;
	}

	public MemoryPlan uv8yJ3fjuoX(bool P_0 = false)
	{
		long num = P10yJwmfnYW() - vXsyduS1tvP;
		if (!pi5ydbtYJbC.IsAutoManagement || P_0 || num < MemoryPolicy.ClampCycle(pi5ydbtYJbC.OptimizationCycle))
		{
			return MemoryPolicy.Evaluate(0L, pi5ydbtYJbC.IsAutoManagement, pi5ydbtYJbC.IdealWorkingSize, pi5ydbtYJbC.OptimizationCycle, num, P_0);
		}
		MemoryPlan result = MemoryPolicy.Evaluate(GDKyJsYNH5A(), pi5ydbtYJbC.IsAutoManagement, pi5ydbtYJbC.IdealWorkingSize, pi5ydbtYJbC.OptimizationCycle, num, P_0);
		if (!result.Trim)
		{
			return result;
		}
		UYLyJl7lfKq("auto");
		vXsyduS1tvP = P10yJwmfnYW();
		return result;
	}

	public MemoryPlan TDjyJVD7SK1(bool P_0)
	{
		MemoryPlan result = MemoryPolicy.Manual(GDKyJsYNH5A(), pi5ydbtYJbC.IdealWorkingSize);
		long workingSet = GDKyJsYNH5A();
		UYLyJl7lfKq("manual");
		vXsyduS1tvP = P10yJwmfnYW();
		if (P_0)
		{
			CL5ydy9cZSj(MemoryPolicy.Describe(MemoryPolicy.Manual(workingSet, pi5ydbtYJbC.IdealWorkingSize)));
		}
		return result;
	}

	private void UYLyJl7lfKq(string P_0)
	{
		long num = P10yJwmfnYW();
		long num2 = GDKyJsYNH5A();
		nint p_ = oqayJWCxuJ7();
		if (!upHyJegWHUx(p_))
		{
			a0lyJiyE7SG(p_, new IntPtr(-1), new IntPtr(-1));
		}
		long num3 = GDKyJsYNH5A();
		int num4 = CmwyJhNnVBp();
		iS0yJXR7ZTS(num4 + 1);
		QOJyJN7v4Kt(k8nyJQNCnak() + Math.Max(0L, num2 - num3));
		xJuyJkcppKY(MemoryPolicy.FormatMb(num2) + "→" + MemoryPolicy.FormatMb(num3));
		if (ExceptionDiagnostics.XdngxwFs8pH())
		{
			ExceptionDiagnostics.neggxWHy6IB("memory_trim", ExceptionDiagnostics.SFPgxqJyY4E(("source", P_0), ("beforeBytes", num2), ("afterBytes", num3), ("durationMs", P10yJwmfnYW() - num)));
		}
	}

	[SpecialName]
	public static long GDKyJsYNH5A()
	{
		try
		{
			ProcessMemoryCounters P_ = new ProcessMemoryCounters
			{
				lwR0ioYqx4c = (uint)Marshal.SizeOf<ProcessMemoryCounters>()
			};
			return (long)(r8MyJIWmx4A(oqayJWCxuJ7(), ref P_, P_.lwR0ioYqx4c) ? P_.sSu0ix3TM2D : 0);
		}
		catch
		{
			return 0L;
		}
	}

	[DllImport("psapi.dll", EntryPoint = "GetProcessMemoryInfo", SetLastError = true)]
	private static extern bool r8MyJIWmx4A(nint P_0, ref ProcessMemoryCounters P_1, uint P_2);

	[DllImport("kernel32.dll", EntryPoint = "GetCurrentProcess")]
	private static extern nint oqayJWCxuJ7();

	public void qYjyJqiNoXY(PlaybackPreset P_0)
	{
		if (P_0.TimerMs != LRSydKtKQg5)
		{
			if (LRSydKtKQg5 > 0)
			{
				tyAyJaB8p3X((uint)LRSydKtKQg5);
			}
			LRSydKtKQg5 = P_0.TimerMs;
			if (LRSydKtKQg5 > 0)
			{
				Ya4yJnUh5SK((uint)LRSydKtKQg5);
			}
		}
		i1vydPVCnW9 = Math.Max(0, P_0.RepaintMs);
		try
		{
			using Process process = Process.GetCurrentProcess();
			ProcessPriorityClass processPriorityClass = (P_0.BoostPriority ? ProcessPriorityClass.AboveNormal : ProcessPriorityClass.Normal);
			if (process.PriorityClass != processPriorityClass)
			{
				process.PriorityClass = processPriorityClass;
			}
		}
		catch
		{
		}
	}

	[SpecialName]
	public int lbeyJAWhdD6()
	{
		return i1vydPVCnW9;
	}

	public void JQRyJvgwYrA(Action P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		int num = i1vydPVCnW9;
		if (num <= 0)
		{
			V4PyJBybX9M();
			IMbydE2Iq5g = P10yJwmfnYW();
			P_0();
			return;
		}
		long num2 = P10yJwmfnYW() - IMbydE2Iq5g;
		if (num2 < num)
		{
			h9wyd0i3A35 = P_0;
			if (!crXydHG28FI.Enabled)
			{
				crXydHG28FI.Interval = (int)Math.Max(1L, num - num2);
				crXydHG28FI.Start();
			}
		}
		else
		{
			V4PyJBybX9M();
			IMbydE2Iq5g = P10yJwmfnYW();
			P_0();
		}
	}

	private void V4PyJBybX9M()
	{
		h9wyd0i3A35 = null;
		crXydHG28FI.Stop();
	}

	public SnapResult Qt3yJjGFK0S(Rectangle P_0)
	{
		Rectangle workingArea = Screen.FromRectangle(P_0).WorkingArea;
		return SnapPolicy.Evaluate(P_0, workingArea);
	}

	public void qnfyJZDlhP7(nint P_0)
	{
		lH3ydGrvErd = P_0;
		Gs3yJm8yWEk();
	}

	private void ykIyJU1q69D()
	{
		nint num = lH3ydGrvErd;
		if (num == IntPtr.Zero)
		{
			return;
		}
		if (pi5ydbtYJbC.QuickHide && !nNbyd6NnQUq)
		{
			nNbyd6NnQUq = WLvyJFnAp00(num, 19800, 3, 72);
			if (!nNbyd6NnQUq)
			{
				CL5ydy9cZSj("快捷隐藏：热键被占用（Ctrl+Alt+H）");
			}
		}
		else if (!pi5ydbtYJbC.QuickHide && nNbyd6NnQUq)
		{
			Fu8yJ7jpAHu(num, 19800);
			nNbyd6NnQUq = false;
		}
		if (!pi5ydbtYJbC.VipImitation || UkcydouJRRB)
		{
			if (!pi5ydbtYJbC.VipImitation && UkcydouJRRB)
			{
				Fu8yJ7jpAHu(num, 19801);
				UkcydouJRRB = false;
			}
		}
		else
		{
			UkcydouJRRB = WLvyJFnAp00(num, 19801, 3, 89);
			if (!UkcydouJRRB)
			{
				CL5ydy9cZSj("御风术：热键被占用（Ctrl+Alt+Y）");
			}
		}
	}

	[SpecialName]
	public bool DWIyJfayIT4()
	{
		return nNbyd6NnQUq;
	}

	public void Gs3yJm8yWEk()
	{
		ykIyJU1q69D();
		if (pi5ydbtYJbC.OptimizationCycle < 500)
		{
			pi5ydbtYJbC.OptimizationCycle = 500;
		}
	}

	public void Dispose()
	{
		if (LRSydKtKQg5 > 0)
		{
			try
			{
				tyAyJaB8p3X((uint)LRSydKtKQg5);
			}
			catch
			{
			}
			LRSydKtKQg5 = 0;
		}
		crXydHG28FI.Dispose();
		if (nNbyd6NnQUq && lH3ydGrvErd != IntPtr.Zero)
		{
			Fu8yJ7jpAHu(lH3ydGrvErd, 19800);
		}
		if (UkcydouJRRB && lH3ydGrvErd != IntPtr.Zero)
		{
			Fu8yJ7jpAHu(lH3ydGrvErd, 19801);
		}
		nNbyd6NnQUq = false;
		UkcydouJRRB = false;
	}

	[CompilerGenerated]
	private void eNQyJtQ8o0d(object? _, EventArgs P_1)
	{
		crXydHG28FI.Stop();
		Action action = h9wyd0i3A35;
		h9wyd0i3A35 = null;
		if (action != null)
		{
			IMbydE2Iq5g = P10yJwmfnYW();
			action();
		}
	}

	static MemoryOptimizationController()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

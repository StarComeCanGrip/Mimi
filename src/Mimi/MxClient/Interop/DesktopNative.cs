using System;
using System.Runtime.InteropServices;

namespace MxClient.Interop;

internal static class DesktopNative
{
	[StructLayout(LayoutKind.Sequential)]
	private struct ProcessMemoryCounters
	{
		public uint Size;
		public uint PageFaultCount;
		public nuint PeakWorkingSetSize;
		public nuint WorkingSetSize;
		public nuint QuotaPeakPagedPoolUsage;
		public nuint QuotaPagedPoolUsage;
		public nuint QuotaPeakNonPagedPoolUsage;
		public nuint QuotaNonPagedPoolUsage;
		public nuint PagefileUsage;
		public nuint PeakPagefileUsage;
	}

	[DllImport("kernel32.dll")]
	private static extern nint GetCurrentProcess();

	[DllImport("psapi.dll", SetLastError = true)]
	private static extern bool GetProcessMemoryInfo(nint process, ref ProcessMemoryCounters counters, uint size);

	[DllImport("psapi.dll", SetLastError = true)]
	private static extern bool EmptyWorkingSet(nint process);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetProcessWorkingSetSize(nint process, nint minimum, nint maximum);

	[DllImport("user32.dll", SetLastError = true)]
	internal static extern bool RegisterHotKey(nint window, int id, int modifiers, int key);

	[DllImport("user32.dll", SetLastError = true)]
	internal static extern bool UnregisterHotKey(nint window, int id);

	[DllImport("winmm.dll", EntryPoint = "timeBeginPeriod")]
	internal static extern uint BeginPeriod(uint milliseconds);

	[DllImport("winmm.dll", EntryPoint = "timeEndPeriod")]
	internal static extern uint EndPeriod(uint milliseconds);

	internal static long ReadWorkingSet()
	{
		try
		{
			var counters = new ProcessMemoryCounters { Size = (uint)Marshal.SizeOf<ProcessMemoryCounters>() };
			return GetProcessMemoryInfo(GetCurrentProcess(), ref counters, counters.Size) ? (long)counters.WorkingSetSize : 0;
		}
		catch
		{
			return 0;
		}
	}

	internal static void TrimWorkingSet()
	{
		var process = GetCurrentProcess();
		if (!EmptyWorkingSet(process)) SetProcessWorkingSetSize(process, -1, -1);
	}
}

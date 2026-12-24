using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;
using MxClient.Core.Diag;


namespace MxClient.Core.Diagnostics;

internal sealed class ProcessPerformanceSampler
{
	private struct ProcessMemoryCounters
	{
		public uint eIC01AE0Uj3;

		public uint XpJ011snT2t;

		public nuint oFP01feQJUr;

		public nuint xFf01zDPKRk;

		public nuint Ucq0fbgvbYF;

		public nuint i5k0fyqDI8L;

		public nuint TbO0fgXul7m;

		public nuint IGo0fHyRc79;

		public nuint VxA0f0AfkQB;

		public nuint rl40fEwAbhY;

		public nuint kWH0fuyf5k3;
	}

	private readonly struct NativeFileTime
	{
		private readonly uint J5G0f6S7vpN;

		private readonly uint fkD0foDf2Cj;

		[SpecialName]
		public ulong o400fPVMEDA()
		{
			return ((ulong)fkD0foDf2Cj << 32) | J5G0f6S7vpN;
		}

		static NativeFileTime()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private long NOhgrLDjqw0;

	private ulong DsAgr8ptxjH;

	public ProcessPerformanceSample? rDwgr6tWsq1()
	{
		if (OperatingSystem.IsWindows())
		{
			try
			{
				nint num2 = dVOgrSM6uRU();
				ProcessMemoryCounters dn7QWa01TNTZJHOt1FRG2 = new ProcessMemoryCounters
				{
					eIC01AE0Uj3 = (uint)Marshal.SizeOf<ProcessMemoryCounters>()
				};
				bool flag = K1rgrxeqOZZ(num2, ref dn7QWa01TNTZJHOt1FRG2, dn7QWa01TNTZJHOt1FRG2.eIC01AE0Uj3);
				uint value;
				bool flag2 = bmrgrc5BTTi(num2, out value);
				double? cpuPercent = null;
				long tickCount = Environment.TickCount64;
				if (w7CgrrBe9g2(num2, out var _, out var _, out var xMuuY40fKd0xOOOHmtwr4, out var xMuuY40fKd0xOOOHmtwr5))
				{
					ulong num3 = xMuuY40fKd0xOOOHmtwr4.o400fPVMEDA() + xMuuY40fKd0xOOOHmtwr5.o400fPVMEDA();
					if (NOhgrLDjqw0 != 0L && tickCount > NOhgrLDjqw0 && num3 >= DsAgr8ptxjH)
					{
						cpuPercent = Math.Clamp((double)(num3 - DsAgr8ptxjH) / (100.0 * (double)(tickCount - NOhgrLDjqw0) * (double)Environment.ProcessorCount), 0.0, 100.0);
					}
					DsAgr8ptxjH = num3;
					NOhgrLDjqw0 = tickCount;
				}
				return new ProcessPerformanceSample
				{
					WorkingSetBytes = (flag ? I64gro5lohO(dn7QWa01TNTZJHOt1FRG2.xFf01zDPKRk) : ((long?)null)),
					PrivateBytes = (flag ? I64gro5lohO(dn7QWa01TNTZJHOt1FRG2.kWH0fuyf5k3) : ((long?)null)),
					PageFaults = (flag ? new uint?(dn7QWa01TNTZJHOt1FRG2.XpJ011snT2t) : ((uint?)null)),
					Handles = (flag2 ? new uint?(value) : ((uint?)null)),
					GdiObjects = BZMgrMrQMrG(num2, 0u),
					UserObjects = BZMgrMrQMrG(num2, 1u),
					CpuPercent = cpuPercent,
					LogicalProcessors = Environment.ProcessorCount,
					ManagedHeapBytes = GC.GetTotalMemory(forceFullCollection: false),
					ManagedAllocatedBytes = GC.GetTotalAllocatedBytes(),
					ManagedGc0 = GC.CollectionCount(0),
					ManagedGc1 = GC.CollectionCount(1),
					ManagedGc2 = GC.CollectionCount(2)
				};
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	private static long? I64gro5lohO(nuint P_0)
	{
		if (((UIntPtr)P_0).ToUInt64() > long.MaxValue)
		{
			return null;
		}
		return (long)((UIntPtr)P_0).ToUInt64();
	}

	private static uint? BZMgrMrQMrG(nint P_0, uint P_1)
	{
		uint num2 = MPggr57KA6P(P_0, P_1);
		if (num2 != 0 || Marshal.GetLastPInvokeError() == 0)
		{
			return num2;
		}
		return null;
	}

	[DllImport("kernel32.dll", EntryPoint = "GetCurrentProcess")]
	private static extern nint dVOgrSM6uRU();

	[DllImport("psapi.dll", EntryPoint = "GetProcessMemoryInfo", SetLastError = true)]
	private static extern bool K1rgrxeqOZZ(nint P_0, ref ProcessMemoryCounters P_1, uint P_2);

	[DllImport("kernel32.dll", EntryPoint = "GetProcessHandleCount", SetLastError = true)]
	private static extern bool bmrgrc5BTTi(nint P_0, out uint P_1);

	[DllImport("kernel32.dll", EntryPoint = "GetProcessTimes", SetLastError = true)]
	private static extern bool w7CgrrBe9g2(nint P_0, out NativeFileTime P_1, out NativeFileTime P_2, out NativeFileTime P_3, out NativeFileTime P_4);

	[DllImport("user32.dll", EntryPoint = "GetGuiResources", SetLastError = true)]
	private static extern uint MPggr57KA6P(nint P_0, uint P_1);

	public ProcessPerformanceSampler()
	{
	}

	static ProcessPerformanceSampler()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class MemoryPolicy
{
	public const long Mb = 1048576L;

	public const int DefaultIdealMb = 400;

	public const int MinCycleMs = 500;

	public const int MaxCycleMs = 3600000;

	public static long Margin(long target)
	{
		return Math.Max(target / 10, 16777216L);
	}

	public static long TargetBytes(int idealMb)
	{
		return (long)((idealMb <= 0) ? 400 : Math.Clamp(idealMb, 1, 65536)) * 1048576L;
	}

	public static int ClampCycle(int cycleMs)
	{
		return Math.Clamp(cycleMs, 500, 3600000);
	}

	public static bool HoldForBattleTransition(long now, long lastBattleAt, long matchRequestedAt)
	{
		if (lastBattleAt > 0)
		{
			long num = now - lastBattleAt;
			if (num >= 0 && num < 15000)
			{
				return true;
			}
		}
		if (matchRequestedAt > 0)
		{
			long num = now - matchRequestedAt;
			if (num >= 0)
			{
				return num < 60000;
			}
			return false;
		}
		return false;
	}

	public static MemoryPlan Evaluate(long workingSet, bool auto, int idealMb, int cycleMs, long idleMs, bool hold = false)
	{
		long num2 = TargetBytes(idealMb);
		long num3 = num2 + Margin(num2);
		int num4 = ClampCycle(cycleMs);
		if (!auto)
		{
			return new MemoryPlan(Trim: false, workingSet, num2, num3, idleMs, "off");
		}
		if (hold)
		{
			return new MemoryPlan(Trim: false, workingSet, num2, num3, idleMs, "battle");
		}
		if (idleMs < num4)
		{
			return new MemoryPlan(Trim: false, workingSet, num2, num3, idleMs, "cycle");
		}
		if (workingSet <= num3)
		{
			return new MemoryPlan(Trim: false, workingSet, num2, num3, idleMs, "under");
		}
		return new MemoryPlan(Trim: true, workingSet, num2, num3, idleMs, "over");
	}

	public static MemoryPlan Manual(long workingSet, int idealMb)
	{
		long num = TargetBytes(idealMb);
		return new MemoryPlan(Trim: true, workingSet, num, num + Margin(num), 0L, "manual");
	}

	public static string Describe(MemoryPlan p)
	{
		string result;
		switch (p.Reason)
		{
		case "battle":
		{
			result = "战斗中不优化内存（脱战后再压）";
			break;
		}
		default:
			result = p.Reason;
			break;
		case "cycle":
			result = "未到优化周期（" + ClampCycle((int)p.IdleMs) + "ms）";
			break;
		case "under":
			result = "内存 " + FormatMb(p.WorkingSet) + "，未超过 " + FormatMb(p.Threshold);
			break;
		case "over":
			result = "内存 " + FormatMb(p.WorkingSet) + " → 压到 " + FormatMb(p.Target);
			break;
		case "manual":
			result = "内存 " + FormatMb(p.WorkingSet) + " 已优化";
			break;
		case "off":
			result = "内存自动优化已关闭";
			break;
		}
		return result;
	}

	public static string FormatMb(long bytes)
	{
		return ((double)bytes / 1048576.0).ToString("F1") + "MB";
	}

	static MemoryPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

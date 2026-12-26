using System;

namespace MxClient.Core.Behavior;

public static class MemoryPolicy
{
	public const long Mb = 1048576L;
	public const int DefaultIdealMb = 400;
	public const int MinCycleMs = 500;
	public const int MaxCycleMs = 3600000;

	public static long Margin(long target) => Math.Max(target / 10, 16 * Mb);

	public static long TargetBytes(int idealMb) =>
		(idealMb <= 0 ? DefaultIdealMb : Math.Clamp(idealMb, 1, 65536)) * Mb;

	public static int ClampCycle(int cycleMs) => Math.Clamp(cycleMs, MinCycleMs, MaxCycleMs);

	public static bool HoldForBattleTransition(long now, long lastBattleAt, long matchRequestedAt) =>
		(lastBattleAt > 0 && now - lastBattleAt is >= 0 and < 15000) ||
		(matchRequestedAt > 0 && now - matchRequestedAt is >= 0 and < 60000);

	public static MemoryPlan Evaluate(long workingSet, bool auto, int idealMb, int cycleMs, long idleMs, bool hold = false)
	{
		long target = TargetBytes(idealMb);
		long threshold = target + Margin(target);
		string reason = !auto ? "off" : hold ? "battle" : idleMs < ClampCycle(cycleMs) ? "cycle" :
			workingSet <= threshold ? "under" : "over";
		return new MemoryPlan(reason == "over", workingSet, target, threshold, idleMs, reason);
	}

	public static MemoryPlan Manual(long workingSet, int idealMb)
	{
		long target = TargetBytes(idealMb);
		return new MemoryPlan(true, workingSet, target, target + Margin(target), 0, "manual");
	}

	public static string Describe(MemoryPlan plan) => plan.Reason switch
	{
		"battle" => "战斗中不优化内存（脱战后再压）",
		"cycle" => $"未到优化周期（{ClampCycle((int)plan.IdleMs)}ms）",
		"under" => $"内存 {FormatMb(plan.WorkingSet)}，未超过 {FormatMb(plan.Threshold)}",
		"over" => $"内存 {FormatMb(plan.WorkingSet)} → 压到 {FormatMb(plan.Target)}",
		"manual" => $"内存 {FormatMb(plan.WorkingSet)} 已优化",
		"off" => "内存自动优化已关闭",
		_ => plan.Reason
	};

	public static string FormatMb(long bytes) => ((double)bytes / Mb).ToString("F1") + "MB";
}

using System;
using MxClient.Core.Diagnostics;

namespace MxClient.Core.Behavior.Recovered;

internal sealed class MemoryOptimizationController(AppConfig config, Func<long> clock, Func<long> workingSet, Action trim)
{
	private long _lastTrim;

	internal int TrimCount { get; private set; }
	internal long TrimmedBytes { get; private set; }

	internal MemoryPlan EvaluateAutomatic(bool hold)
	{
		long idle = clock() - _lastTrim;
		bool enabled = config.IsAutoManagement;
		int cycle = config.OptimizationCycle;
		long bytes = enabled && !hold && idle >= MemoryPolicy.ClampCycle(cycle) ? workingSet() : 0;
		var plan = MemoryPolicy.Evaluate(bytes, enabled, config.IdealWorkingSize, cycle, idle, hold);
		if (plan.Trim) Trim("auto");
		return plan;
	}

	internal MemoryPlan OptimizeNow()
	{
		long before = workingSet();
		Trim("manual");
		return MemoryPolicy.Manual(before, config.IdealWorkingSize);
	}

	private void Trim(string source)
	{
		long started = clock();
		long before = workingSet();
		trim();
		long after = workingSet();
		TrimCount++;
		TrimmedBytes += Math.Max(0, before - after);
		if (ExceptionDiagnostics.XdngxwFs8pH())
			ExceptionDiagnostics.neggxWHy6IB("memory_trim", ExceptionDiagnostics.SFPgxqJyY4E(
				("source", source), ("beforeBytes", before), ("afterBytes", after), ("durationMs", clock() - started)));
		_lastTrim = clock();
	}
}

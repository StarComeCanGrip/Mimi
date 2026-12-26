using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;

internal static class Program
{
    private const long Megabyte = 1_048_576;

    private static int Main(string[] args)
    {
        bool controller = args.Length == 2 && args[0] == "--controller";
        if ((!controller && args.Length != 1) || args[^1] == "--controller")
        {
            Console.Error.WriteLine("Usage: DesktopRuntimeChecks [--controller] <Mimi.dll>");
            return 2;
        }

        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        try
        {
            var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[^1]));
            if (controller)
            {
                var observations = CheckController(assembly);
                Console.WriteLine(JsonSerializer.Serialize(new { controller = observations }, new JsonSerializerOptions { WriteIndented = true }));
                return 0;
            }
            var memory = ReadMemory(assembly.GetType("MxClient.Core.Behavior.MemoryPolicy", throwOnError: true)!);
            var refresh = ReadRefresh(
                assembly.GetType("MxClient.Core.Combat.BattleRefreshPump", throwOnError: true)!,
                assembly.GetType("MxClient.Core.Combat.BattleSnapshot", throwOnError: true)!);
            Console.WriteLine(JsonSerializer.Serialize(new { memory, refresh }, new JsonSerializerOptions { WriteIndented = true }));
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine($"Desktop runtime check failed ({error.GetBaseException().GetType().Name}).");
            if (controller)
                Console.Error.WriteLine(error.GetBaseException().Message);
            return 1;
        }
    }

    private static object CheckController(Assembly assembly)
    {
        const BindingFlags instance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        const long target = 100 * Megabyte;
        const long threshold = 116 * Megabyte;
        var type = assembly.GetType("MxClient.Core.Behavior.Recovered.MemoryOptimizationController", throwOnError: true)!;
        var configType = assembly.GetType("MxClient.Core.AppConfig", throwOnError: true)!;
        var constructor = type.GetConstructor(instance, null,
            [configType, typeof(Func<long>), typeof(Func<long>), typeof(Action)], null)
            ?? throw new MissingMethodException("Controller constructor with injected clock, working set and trim.");
        var config = RuntimeHelpers.GetUninitializedObject(configType);
        void Configure(string name, object value) => configType.GetProperty(name, instance)!.SetValue(config, value);
        Configure("IdealWorkingSize", 100);
        Configure("OptimizationCycle", 1);
        Configure("IsAutoManagement", true);

        long now = 0;
        long workingSet = threshold + 1;
        long afterTrim = target;
        int reads = 0;
        int trimCalls = 0;
        Func<long> readWorkingSet = () =>
        {
            reads++;
            return workingSet;
        };
        Action trim = () =>
        {
            trimCalls++;
            workingSet = afterTrim;
            now += 10;
        };
        var controller = constructor.Invoke([config, (Func<long>)(() => now), readWorkingSet, trim]);
        var automatic = type.GetMethod("EvaluateAutomatic", instance)!;
        var manual = type.GetMethod("OptimizeNow", instance)!;
        var observations = new List<object>();

        void Expect(string step, string member, object? actual, object expected)
        {
            if (!Equals(actual, expected))
                throw new InvalidOperationException($"{step}.{member}: expected {expected}, got {actual ?? "<null>"}.");
        }

        void Check(string step, string reason, long idleMs, long sampledBytes, int expectedReads,
            int count, long trimmedBytes, bool hold = false)
        {
            bool isManual = reason == "manual";
            bool shouldTrim = isManual || reason == "over";
            reads = 0;
            var plan = (isManual ? manual.Invoke(controller, null) : automatic.Invoke(controller, [hold]))!;
            var actualCount = type.GetProperty("TrimCount", instance)!.GetValue(controller);
            var actualBytes = type.GetProperty("TrimmedBytes", instance)!.GetValue(controller);
            Expect(step, "Reason", Read(plan, "Reason"), reason);
            Expect(step, "Trim", Read(plan, "Trim"), shouldTrim);
            Expect(step, "IdleMs", Read(plan, "IdleMs"), idleMs);
            Expect(step, "WorkingSet", Read(plan, "WorkingSet"), sampledBytes);
            Expect(step, "Target", Read(plan, "Target"), target);
            Expect(step, "Threshold", Read(plan, "Threshold"), threshold);
            Expect(step, "workingSetReads", reads, expectedReads);
            Expect(step, "trimCalls", trimCalls, count);
            Expect(step, "TrimCount", actualCount, count);
            Expect(step, "TrimmedBytes", actualBytes, trimmedBytes);
            observations.Add(new { step, reason, idleMs, workingSet = sampledBytes, reads, trimCalls, trimmedBytes });
        }

        Check("startup", "cycle", 0, 0, 0, 0, 0);
        now = 499;
        Check("beforeMinimumCycle", "cycle", 499, 0, 0, 0, 0);
        now = 500;
        Check("holdAtCycle", "battle", 500, 0, 0, 0, 0, hold: true);
        workingSet = threshold;
        Check("equalThreshold", "under", 500, threshold, 1, 0, 0);
        workingSet = threshold + 1;
        long firstReduction = workingSet - afterTrim;
        Check("aboveThreshold", "over", 500, workingSet, 3, 1, firstReduction);
        now = 1009;
        Check("beforeCycleAfterAuto", "cycle", 499, 0, 0, 1, firstReduction);
        now = 1010;
        Check("atCycleAfterAuto", "under", 500, target, 1, 1, firstReduction);

        Configure("IsAutoManagement", false);
        Check("disabledDuringHold", "off", 500, 0, 0, 1, firstReduction, hold: true);
        afterTrim = target + 1;
        Check("manualBelowThresholdWhileDisabled", "manual", 0, target, 3, 2, firstReduction);

        Configure("IsAutoManagement", true);
        Configure("OptimizationCycle", 750);
        workingSet = threshold + 2;
        afterTrim = target;
        now = 1769;
        Check("beforeConfiguredCycleAfterManual", "cycle", 749, 0, 0, 2, firstReduction);
        now = 1770;
        Check("atConfiguredCycleAfterManual", "over", 750, workingSet, 3, 3, firstReduction + workingSet - afterTrim);
        return observations;
    }

    private static object ReadMemory(Type policy)
    {
        object Call(string method, params object[] arguments) =>
            policy.GetMethod(method, BindingFlags.Public | BindingFlags.Static)!.Invoke(null, arguments)!;

        object ObservePlan(object plan) => new
        {
            trim = Read(plan, "Trim"),
            reason = Read(plan, "Reason"),
            workingSet = Read(plan, "WorkingSet"),
            target = Read(plan, "Target"),
            threshold = Read(plan, "Threshold"),
            idleMs = Read(plan, "IdleMs"),
            description = Call("Describe", plan)
        };

        object Evaluate(long workingSet, bool auto = true, long idleMs = 500, bool hold = false, int cycleMs = 500) =>
            ObservePlan(Call("Evaluate", workingSet, auto, 100, cycleMs, idleMs, hold));

        const long threshold = 116 * Megabyte;
        const long now = 100_000;
        return new
        {
            windows = new
            {
                missing = Call("HoldForBattleTransition", now, 0L, 0L),
                future = Call("HoldForBattleTransition", now, now + 1, now + 1),
                battleStart = Call("HoldForBattleTransition", now, now, 0L),
                battleInside = Call("HoldForBattleTransition", now, now - 14_999, 0L),
                battleEnd = Call("HoldForBattleTransition", now, now - 15_000, 0L),
                matchStart = Call("HoldForBattleTransition", now, 0L, now),
                matchInside = Call("HoldForBattleTransition", now, now - 15_000, now - 59_999),
                matchEnd = Call("HoldForBattleTransition", now, 0L, now - 60_000),
                battleWithExpiredMatch = Call("HoldForBattleTransition", now, now, now - 60_000)
            },
            targets = new[] { -1, 0, 1, 400, 65_536, 65_537 }.Select(value => Call("TargetBytes", value)).ToArray(),
            margins = new[] { 100 * Megabyte, 160 * Megabyte, 400 * Megabyte }.Select(value => Call("Margin", value)).ToArray(),
            cycles = new[] { 0, 500, 501, 3_600_000, 3_600_001 }.Select(value => Call("ClampCycle", value)).ToArray(),
            plans = new
            {
                disabled = Evaluate(threshold + 1, auto: false, idleMs: 0, hold: true),
                held = Evaluate(threshold + 1, idleMs: 0, hold: true),
                beforeCycle = Evaluate(threshold + 1, idleMs: 499, cycleMs: 1),
                below = Evaluate(threshold - 1),
                equal = Evaluate(threshold),
                above = Evaluate(threshold + 1),
                manual = ObservePlan(Call("Manual", Megabyte / 2, 400))
            },
            formats = new[] { 0L, Megabyte / 2, Megabyte + Megabyte / 4, -Megabyte / 2 }
                .Select(value => Call("FormatMb", value)).ToArray()
        };
    }

    private static object ReadRefresh(Type pumpType, Type snapshotType)
    {
        long now = 0;
        var delivered = new List<long>();
        var observations = new List<object>();
        object pump = null!;
        var post = pumpType.GetMethod("Post", [snapshotType])!;
        var tryFlush = pumpType.GetMethod("TryFlush", Type.EmptyTypes)!;
        var flushNow = pumpType.GetMethod("FlushNow", Type.EmptyTypes)!;
        var versionProperty = snapshotType.GetProperty("Version")!;
        var callbackError = new InvalidOperationException("Synthetic callback failure.");

        long? Version(object? snapshot) =>
            snapshot is null ? null : (long)versionProperty.GetValue(snapshot)!;

        void Post(long version)
        {
            object snapshot = Activator.CreateInstance(snapshotType)!;
            versionProperty.SetValue(snapshot, version);
            post.Invoke(pump, [snapshot]);
        }

        bool Flush(MethodInfo method) => (bool)method.Invoke(pump, null)!;

        void Observe(string step, bool? flushed = null)
        {
            observations.Add(new
            {
                step,
                flushed,
                posted = Read(pump, "Posted"),
                applied = Read(pump, "Applied"),
                coalesced = Read(pump, "Coalesced"),
                hasPending = Read(pump, "HasPending"),
                pending = Version(Read(pump, "Pending")),
                lastApplied = Version(Read(pump, "LastApplied")),
                delivered = delivered.ToArray()
            });
        }

        Action<object> apply = snapshot =>
        {
            long version = Version(snapshot)!.Value;
            delivered.Add(version);
            if (version == 5)
            {
                Post(5);
                Post(6);
                Observe("reentrantTryFlush", Flush(tryFlush));
            }
            if (version == 7)
            {
                Post(8);
                throw callbackError;
            }
        };

        var parameter = Expression.Parameter(snapshotType, "snapshot");
        var callback = Expression.Lambda(typeof(Action<>).MakeGenericType(snapshotType),
            Expression.Invoke(Expression.Constant(apply), Expression.Convert(parameter, typeof(object))), parameter).Compile();
        pump = Activator.CreateInstance(pumpType, callback, (Func<long>)(() => now), 33)!;

        Observe("empty", Flush(tryFlush));
        Post(1);
        Post(3);
        Post(2);
        Post(3);
        Observe("merged");
        Observe("firstFlush", Flush(tryFlush));
        Post(2);
        Post(3);
        Observe("staleAfterFlush");
        Post(4);
        now = 32;
        Observe("beforeThrottle", Flush(tryFlush));
        now = 33;
        Observe("atThrottle", Flush(tryFlush));
        Post(5);
        Observe("forceDuringThrottle", Flush(flushNow));
        Observe("forceReentrantPending", Flush(flushNow));
        Post(7);
        bool callbackThrew = false;
        try
        {
            Flush(flushNow);
        }
        catch (TargetInvocationException error) when (ReferenceEquals(error.InnerException, callbackError))
        {
            callbackThrew = true;
        }
        Observe("afterCallbackException");
        Observe("recoveryStillThrottled", Flush(tryFlush));
        now = 66;
        Observe("recoveryFlush", Flush(tryFlush));
        Observe("emptyForce", Flush(flushNow));
        return new { throttleMs = Read(pump, "ThrottleMs"), callbackThrew, observations };
    }

    private static object? Read(object instance, string property) =>
        instance.GetType().GetProperty(property, BindingFlags.Public | BindingFlags.Instance)!.GetValue(instance);
}

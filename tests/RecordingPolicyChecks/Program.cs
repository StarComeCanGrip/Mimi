using System.Drawing;
using System.Reflection;
using System.Runtime.Loader;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: RecordingPolicyChecks <Mimi.dll>");
    return 2;
}

try
{
    var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
    var policy = assembly.GetType("MxClient.Core.Media.RecordingPolicy", true)!;
    var timeline = assembly.GetType("MxClient.Core.Media.RecordingTimeline", true)!;
    int checks = 0;
    int failures = 0;

    void Expect<T>(string name, T expected, T actual)
    {
        checks++;
        if (EqualityComparer<T>.Default.Equals(expected, actual)) return;
        failures++;
        Console.Error.WriteLine($"FAIL {name}: expected {expected ?? (object)"null"}, got {actual ?? (object)"null"}");
    }

    MethodInfo PolicyMethod(string name) =>
        policy.GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic)
        ?? throw new MissingMethodException(policy.FullName, name);

    var canStart = PolicyMethod("CanStart").CreateDelegate<Func<bool, bool, long, long, bool, bool, bool, bool, bool>>();
    bool[] flags = [false, true];
    (long Start, long Previous, bool Fresh)[] starts =
    [
        (0, 0, false), (0, 8, false), (8, 8, false), (8, 0, true), (9, 8, true), (7, 8, true)
    ];
    foreach (var (start, previous, fresh) in starts)
    foreach (bool enabled in flags)
    foreach (bool inBattle in flags)
    foreach (bool minimized in flags)
    foreach (bool wild in flags)
    foreach (bool routine in flags)
    foreach (bool replay in flags)
    {
        bool expected = (enabled, inBattle, fresh, minimized, wild, routine, replay) is
            (true, true, true, false, false, false, false) or (true, true, true, false, _, _, true);
        Expect($"CanStart({enabled},{inBattle},{start},{previous},{minimized},{wild},{routine},{replay})",
            expected, canStart(enabled, inBattle, start, previous, minimized, wild, routine, replay));
    }

    var shouldStop = PolicyMethod("ShouldStop").CreateDelegate<Func<bool, long, long, long, long, bool>>();
    (long End, long Now, bool Ready)[] gracePeriods =
    [
        (0, 1, true), (5000, 4999, false), (5000, 5000, false),
        (5000, 6999, false), (5000, 7000, true), (5000, 7001, true)
    ];
    foreach (var (end, now, ready) in gracePeriods)
    {
        Expect($"same battle {end}/{now}", false, shouldStop(true, 22, 22, end, now));
        Expect($"new battle {end}/{now}", ready, shouldStop(true, 23, 22, end, now));
        Expect($"left battle {end}/{now}", ready, shouldStop(false, 22, 22, end, now));
        Expect($"cleared battle {end}/{now}", ready, shouldStop(false, 0, 22, end, now));
    }

    var atLimit = PolicyMethod("AtLimit").CreateDelegate<Func<long, long, bool>>();
    const long MiB = 1024 * 1024;
    Expect("zero limit", true, atLimit(0, 0));
    (long Limit, long Threshold)[] limits =
    [
        (9, 9), (10, 9), (109, 99), (40 * MiB - 1, 36 * MiB), (40 * MiB, 36 * MiB),
        (40 * MiB + 10, 36 * MiB + 10), (8192 * MiB, 8188 * MiB), (long.MaxValue, long.MaxValue - 4 * MiB)
    ];
    foreach (var (limit, threshold) in limits)
    {
        Expect($"AtLimit {limit} below", false, atLimit(threshold - 1, limit));
        Expect($"AtLimit {limit} exact", true, atLimit(threshold, limit));
        Expect($"AtLimit {limit} above", true, atLimit(threshold + 1, limit));
    }

    var outputSize = PolicyMethod("OutputSize");
    var presetType = outputSize.GetParameters()[1].ParameterType;
    var preset = Activator.CreateInstance(presetType, 30, 1280, 720, 1200000u, 60u)!;
    (Rectangle Source, Size Expected)[] sizes =
    [
        (Rectangle.Empty, new(64, 64)), (new(0, 0, 1, 63), new(64, 64)),
        (new(-10, 7, 801, 603), new(800, 602)), (new(0, 0, 1280, 720), new(1280, 720)),
        (new(5, 8, 2560, 1440), new(1280, 720)), (new(0, 0, 2560, 800), new(1280, 400)),
        (new(0, 0, 1080, 1920), new(404, 720)), (new(0, 0, 4000, 1), new(1280, 64))
    ];
    foreach (var (source, expected) in sizes)
        Expect($"OutputSize {source}", expected, (Size)outputSize.Invoke(null, [source, preset])!);

    var fit = PolicyMethod("Fit").CreateDelegate<Func<Rectangle, int, int, Rectangle>>();
    (Rectangle Source, Rectangle Expected)[] placements =
    [
        (new(-90, 70, 640, 360), new(0, 0, 1280, 720)),
        (new(0, 0, 1920, 1440), new(160, 0, 960, 720)),
        (new(0, 0, 2560, 800), new(0, 160, 1280, 400)),
        (new(0, 0, 1080, 1920), new(437, 0, 405, 720)),
        (new(0, 0, 4000, 1), new(0, 359, 1280, 1)),
        (new(0, 0, 1, 4000), new(639, 0, 1, 720))
    ];
    foreach (var (source, expected) in placements)
        Expect($"Fit {source}", expected, fit(source, 1280, 720));

    const BindingFlags instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    foreach (var (fps, ticks, interval) in new[] { (24, 416666L, 41), (30, 333333L, 33), (60, 166666L, 16) })
    {
        var clock = Activator.CreateInstance(timeline, instance, null, [fps], null)!;
        T Bind<T>(string name) where T : Delegate => timeline.GetMethod(name, instance)!.CreateDelegate<T>(clock);
        var next = Bind<Func<long, bool, long?>>("Next");
        var written = Bind<Action<long>>("Written");
        var delay = Bind<Func<long, int>>("Delay");
        var checkLimit = Bind<Func<long, bool>>("CheckLimit");
        var duration = Bind<Func<TimeSpan>>("get_Duration");

        Expect($"{fps} frame ticks", ticks, Bind<Func<long>>("get_FrameTicks")());
        Expect($"{fps} initial duration", TimeSpan.Zero, duration());
        Expect($"{fps} immediate", 0, delay(0));
        Expect<long?>($"{fps} initial pause", null, next(0, true));
        Expect<long?>($"{fps} first frame", 0, next(0, false));
        Expect($"{fps} pending write", TimeSpan.Zero, duration());
        written(0);
        Expect($"{fps} first duration", ticks, duration().Ticks);
        Expect($"{fps} interval", interval, delay(0));
        Expect<long?>($"{fps} duplicate", null, next(interval, false));
        Expect<long?>($"{fps} next frame", 1, next(interval + 1, false));
        written(1);
        Expect($"{fps} late", 0, delay(500));
        Expect<long?>($"{fps} paused", null, next(500, true));
        Expect($"{fps} paused delay", interval, delay(500));
        Expect($"{fps} paused duration", 2 * ticks, duration().Ticks);
        Expect<long?>($"{fps} resume", fps / 2, next(500, false));
        written(fps / 2);
        Expect($"{fps} resumed duration", (fps / 2 + 1) * ticks, duration().Ticks);
        Expect<long?>($"{fps} skip", fps * 3, next(3000, false));
        Expect($"{fps} skipped pending", (fps / 2 + 1) * ticks, duration().Ticks);
        written(fps * 3);
        Expect($"{fps} skipped duration", (fps * 3 + 1) * ticks, duration().Ticks);
        Expect<long?>($"{fps} stale", null, next(2999, false));
        Expect($"{fps} stale delay", interval + 1, delay(2999));

        foreach (var (elapsed, due) in new[] { (0, false), (999, false), (1000, true), (1000, false),
                                              (1999, false), (2000, true), (4500, true), (5499, false), (5500, true) })
            Expect($"{fps} limit check at {elapsed} expected {due}", due, checkLimit(elapsed));
    }

    Console.WriteLine($"{checks - failures}/{checks} checks passed.");
    return failures == 0 ? 0 : 1;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

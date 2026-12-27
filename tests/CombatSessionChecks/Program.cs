using System.Reflection;
using System.Runtime.CompilerServices;
using MxClient.Core.Combat;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: CombatSessionChecks <Mimi.dll>");
    return 2;
}

try
{
    return Run(Assembly.LoadFrom(Path.GetFullPath(args[0])));
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

[MethodImpl(MethodImplOptions.NoInlining)]
static int Run(Assembly target)
{
    if (typeof(CombatSession).Assembly != target)
        throw new InvalidOperationException("CombatSession was resolved from a different assembly.");

    Console.WriteLine($"Checking {target.Location}");
    (string Name, Action Check)[] cases =
    [
        ("default opening, action and settlement", SessionChecks.Opening),
        ("animated opening and settlement with automatic actions disabled", SessionChecks.Animated),
        ("720904 short, full and repeated flags", SessionChecks.MovieFlags),
        ("720904 inside 720900 with automatic skip only", SessionChecks.ReentrantMovie),
        ("720903 and 720904 inside 720900 with automatic movie end only", SessionChecks.ReentrantReplacement),
        ("nested terminal 720900 during a continuing round", SessionChecks.NestedFinish),
        ("animated 720904 then replacement inside settlement", SessionChecks.AnimatedReentry),
        ("720904 inside terminal settlement without animation", () => SessionChecks.TerminalMovie(true)),
        ("720904 inside terminal settlement with animation", () => SessionChecks.TerminalMovie(false)),
        ("knockout and both replacements without animation", () => SessionChecks.Replacements(true)),
        ("knockout and both replacements with animation", () => SessionChecks.Replacements(false)),
        ("terminal settlement, 720904 and restart without animation", () => SessionChecks.Finish(true)),
        ("terminal settlement, 720904 and restart with animation", () => SessionChecks.Finish(false))
    ];

    int failures = 0;
    foreach (var test in cases)
    {
        try
        {
            test.Check();
            Console.WriteLine($"PASS {test.Name}");
        }
        catch (Exception error)
        {
            failures++;
            Console.Error.WriteLine($"FAIL {test.Name}: {error}");
        }
    }

    Console.WriteLine($"{cases.Length - failures}/{cases.Length} checks passed.");
    return failures == 0 ? 0 : 1;
}

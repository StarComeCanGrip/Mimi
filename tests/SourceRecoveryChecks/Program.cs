using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;

var loadContext = new AssemblyLoadContext("recovery-differential", isCollectible: true);
var assembly = loadContext.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
var fixture = assembly.GetType("FlowFixture", throwOnError: true)!;
var log = fixture.GetField("Trace")!;
var results = new List<object>();
int[] inputs = [int.MinValue, -100, -7, -2, -1, 0, 1, 2, 7, 100, int.MaxValue];
foreach (var method in fixture.GetMethods(BindingFlags.Public | BindingFlags.Static).OrderBy(method => method.Name))
{
    foreach (int input in inputs)
    {
        log.SetValue(null, "");
        object? value = null;
        string? exception = null;
        try { value = method.Invoke(null, [input]); }
        catch (TargetInvocationException error) { exception = error.InnerException!.GetType().FullName; }
        results.Add(new { method = method.Name, input, value, exception, trace = log.GetValue(null) });
    }
}
File.WriteAllText(args[1], JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Recorded {results.Count} input/output/exception/side-effect observations.");

public static class FlowFixture
{
    public static string Trace = "";

    public static int SplitDispatch(int input)
    {
        int state;
        if (input > 0) { state = 1; goto Dispatch; }
        state = 2;
        goto Dispatch;
        Dispatch:
        switch (state)
        {
            case 1: Trace += "positive;"; return unchecked(input + 1);
            case 2: Trace += "nonpositive;"; return unchecked(input - 1);
            default: throw new InvalidOperationException("Unreachable dispatch");
        }
    }

    public static int DispatchAcrossFinally(int input)
    {
        int state;
        try { state = input > 0 ? 1 : 2; Trace += "try;"; }
        finally { Trace += "finally;"; }
        switch (state)
        {
            case 1: return unchecked(input + 1);
            case 2: return unchecked(input - 1);
            default: throw new InvalidOperationException("Unreachable dispatch");
        }
    }

    public static int Flattened(int input)
    {
        int state = 18;
        while (true)
        {
            switch (state)
            {
                case 18: Trace += "start;"; goto case 9;
                case 9: Trace += "result;"; return unchecked(input * 7);
                case 999: Trace += "unreachable;"; continue;
                case 5: throw new InvalidOperationException("Unreachable exception");
                default: return -1;
            }
        }
    }

    public static int DynamicState(int input)
    {
        int state = input & 3;
        int total = 0;
        while (state < 5)
        {
            switch (state)
            {
                case 0: total += 10; break;
                case 1: total += 20; break;
                case 2: total += 30; break;
                default: total += state; break;
            }
            Trace += state + ";";
            state++;
        }
        return total;
    }

    public static int FinallyWritesLocal(int input)
    {
        int state = 18;
        try { Trace += "try;"; if (input < 0) return input; }
        finally { state = input; Trace += "finally;"; }
        switch (state)
        {
            case 18: return 100;
            case 0: return 200;
            default: return state;
        }
    }

    public static int RefWritesLocal(int input)
    {
        int state = 18;
        Replace(ref state, input);
        switch (state)
        {
            case 18: return 100;
            case 0: return 200;
            default: return state;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Replace(ref int destination, int value) { destination = value; Trace += "ref;"; }

    public static int ExceptionFilter(int input)
    {
        int state = 18;
        try
        {
            state = input;
            Trace += "before;";
            if (input < 0) throw new InvalidOperationException();
            Trace += "after;";
            return state;
        }
        catch (InvalidOperationException) when (RecordFilter(state))
        {
            Trace += "catch;";
            return state + 1;
        }
        finally { Trace += "finally;"; }
    }

    private static bool RecordFilter(int input) { Trace += "filter;"; return input != -7; }

    public static int CheckedOverflow(int input)
    {
        int state = checked(input + 1);
        return state == 0 ? 100 : state;
    }

    public static int NarrowConversion(int input)
    {
        byte state = unchecked((byte)input);
        Trace += state + ";";
        return state == 0 ? 100 : state;
    }

    public static long WideInteger(int input)
    {
        long state = (long)input + uint.MaxValue;
        return state == 0 ? 100 : state;
    }

    public static int NestedHandlers(int input)
    {
        int state = 18;
        try
        {
            try { Trace += "inner;"; if (input < 0) throw new ArgumentException(); }
            finally { state = input; Trace += "inner-finally;"; }
            return state;
        }
        catch (ArgumentException) { Trace += "outer-catch;"; return state - 1; }
        finally { Trace += "outer-finally;"; }
    }

    public static int ConstantArithmetic(int input)
    {
        int state = (17 ^ 9) + 2;
        state = unchecked(state * 3);
        switch (state)
        {
            case 78: Trace += "expected;"; return input;
            default: Trace += "unexpected;"; return -999;
        }
    }

    public static int ConstantAcrossCleanup(int input)
    {
        int state;
        try { Trace += "try;"; state = 18; }
        finally { Trace += "dispose;"; }
        switch (state)
        {
            case 18: Trace += "known;"; return input;
            default: throw new InvalidOperationException("Unreachable state after cleanup");
        }
    }

    public static int NestedCleanupWritesOuterLocal(int input)
    {
        int state = 18;
        try
        {
            try { Trace += "try;"; }
            finally { Trace += "inner;"; state = input; }
        }
        finally { Trace += "outer;"; }
        return state == 18 ? 7 : state;
    }

    public static int NestedCleanupWritesFromHandler(int input)
    {
        int state = 18;
        try { Trace += "try;"; }
        finally
        {
            try { if (input < 0) throw new ArgumentException(); }
            catch (ArgumentException) { state = input; Trace += "catch;"; }
            finally { Trace += "nested-finally;"; }
        }
        return state == 18 ? 7 : state;
    }

    public static int CleanupKeepsOtherLocal(int input)
    {
        int state = 18, other = 5;
        try { Trace += "try;"; }
        finally { other = input; Trace += "other;"; }
        return state == 18 ? other : -999;
    }

    public static int CleanupWritesThroughReference(int input)
    {
        int state = 18;
        try { Trace += "try;"; }
        finally { Replace(ref state, input); }
        return state == 18 ? 7 : state;
    }

    public static int CleanupThrowsBeforeContinuation(int input)
    {
        int state = 18;
        try { Trace += "try;"; }
        finally { Trace += "finally;"; if (input < 0) throw new ArgumentException(); }
        Trace += "continued;";
        return state == 18 ? input : -999;
    }

    public static int CatchUpdatesStateBeforeLeave(int input)
    {
        int state = 18;
        try { Trace += "try;"; if (input < 0) throw new ArgumentException(); }
        catch (ArgumentException) { state = 7; Trace += "caught;"; }
        finally { Trace += "finally;"; }
        return state == 18 ? 100 : state;
    }

    public static int BooleanConstantDispatch(int input)
    {
        bool ready = true;
        int state = 18;
        while (ready)
        {
            Trace += "ready;";
            if (state == 18) return input;
            state = 18;
        }
        throw new InvalidOperationException("Unreachable boolean exit");
    }

    public static int BooleanCleanupMutation(int input)
    {
        bool ready = true;
        try { Trace += "try;"; }
        finally { ready = input > 0; Trace += "mutated;"; }
        return ready ? 7 : -7;
    }

    public static int BooleanBranchMerge(int input)
    {
        bool ready;
        if (input > 0) ready = true;
        else ready = false;
        Trace += "merged;";
        return ready ? input : unchecked(-input);
    }
}

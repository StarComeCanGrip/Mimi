using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Runtime.CompilerServices;
using System.Text.Json;

internal static class Program
{
    private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static Assembly app = null!;
    private static readonly List<object> results = new();
    private static Dictionary<string, string> methodNames = new();

    [STAThread]
    private static void Main(string[] args)
    {
        string output = Path.GetFullPath(args[0]);
        if (args.Length > 3) methodNames = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(args[3]))!;
        AssemblyLoadContext.Default.Resolving += (_, name) =>
        {
            string file = Path.Combine(output, name.Name + ".dll");
            return File.Exists(file) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(file) : null;
        };
        app = Assembly.LoadFrom(Path.Combine(output, "Mimi.dll"));
        var random = new Random(7891);
        const string damage = "MxClient.Core.Combat.BattleDamageCalculator";
        foreach (int stage in new[] { int.MinValue, -100, -7, -6, -1, 0, 1, 6, 7, 100, int.MaxValue })
            Observe(damage, "StageMultiplier", stage);
        for (int index = 0; index < 2000; index++)
        {
            Observe(damage, "Power", random.Next(-1, 101), random.Next(-10, 1000) / 3.0,
                random.Next(-10, 1000) / 3.0, random.Next(-10, 1000) / 3.0,
                random.Next(-8, 9), random.Next(-8, 9), random.Next(-2, 9) / 4.0,
                random.Next(-5, 9) / 4.0, random.Next(-2, 7) / 4.0);
            Observe(damage, "aZdgY57yCjt", random.Next(-1, 10001), random.Next(-1, 10001), random.Next(-1, 102));
        }
        foreach (double value in new[] { double.NaN, double.NegativeInfinity, double.PositiveInfinity, double.MaxValue, 0.0, -1.0 })
            Observe(damage, "Power", 100, value, 100.0, 100.0, 0, 0, 1.0, 0.0, 0.0);

        string?[] tips = [null, "", "普通提示", "厄影队友：甲（已阵亡）、乙", "厄影[甲（已阵亡）]", "幽魂[乙（幽魂阵亡）]",
            "  厄影队友：甲（已阵亡），乙（已阵亡） · 其他", "幽魂：乙（幽魂阵亡）\n厄影队友：甲（已阵亡）", "\r\n", "😀（已阵亡）"];
        foreach (string? tip in tips) Observe("MxClient.Core.Behavior.MarkTipParser", "Parse", tip);
        for (int index = 0; index < 150; index++)
            Observe("MxClient.Core.Behavior.MarkTipParser", "Parse", string.Join("\n", Enumerable.Range(0, random.Next(1, 8)).Select(_ => tips[random.Next(tips.Length)])));

        foreach (string? text in new string?[] { null, "", "1|1000|60|1|30|20|1024|512", "1|0|0|0|0|0||", "2|1000|60|1|30|20|1024|512",
            "1|-1|60|1|30|20|1024|512", "1|1000|4294967296|1|30|20|1024|512", "1|1000|60|1|30|20|NaN|512", new('1', 257) })
            Observe("MxClient.Core.Behavior.FlashPerformanceSample", "TryParse", text, null);

        for (int index = 0; index <= 255; index++)
            foreach (byte? reference in new byte?[] { null, 0, 1, 6, 100, 255 })
                Observe("MxClient.Core.Combat.Recovered.HealingAmountEstimator", "csRHo0tnRyq", (byte)index, reference);

        foreach (int length in new[] { 0, 1, 2, 3, 4, 8, 12, 16, 24, 32, 64, 128, 256 })
        {
            Observe("MxClient.Core.Combat.TeamSnapshotCodec", "Parse", new byte[length]);
            Observe("MxClient.Core.Combat.TeamSnapshotCodec", "IsEmptySnapshot", new byte[length]);
        }

        foreach (string name in new[] { "MxClient.UI.Layout.ClientControlLayoutDefaults", "MxClient.Core.Combat.Recovered.GuardKnowledgeCatalog", "MxClient.Core.Combat.RoutinePresets" })
        {
            var type = app.GetType(name, true)!;
            var values = new SortedDictionary<string, object?>();
            foreach (var field in type.GetFields(All).Where(field => field.IsStatic && !typeof(Delegate).IsAssignableFrom(field.FieldType)))
                values[field.Name] = Snapshot(field.GetValue(null), 0);
            results.Add(new { snapshot = name, values });
        }

        ObserveOfflineAsyncPaths();

        using var batch = JsonDocument.Parse(File.ReadAllText(args[2]));
        var contracts = new SortedDictionary<string, object>();
        foreach (var item in batch.RootElement.GetProperty("files").EnumerateArray())
        {
            string name = item.GetProperty("file").GetString()![..^3].Replace('/', '.');
            var type = app.GetType(name, true)!;
            contracts[name] = new
            {
                baseType = type.BaseType?.FullName,
                interfaces = type.GetInterfaces().Select(type => type.FullName).Order().ToArray(),
                fields = type.GetFields(All | BindingFlags.DeclaredOnly).Where(field => field.IsPublic || field.IsAssembly)
                    .Select(field => $"{field.Attributes} {field.FieldType} {field.Name}").Order().ToArray(),
                methods = type.GetMethods(All | BindingFlags.DeclaredOnly).Where(method => method.IsPublic || method.IsAssembly)
                    .Select(method => $"{method.Attributes} {method.ReturnType} {method.Name}({string.Join(',', method.GetParameters().Select(parameter => parameter.ParameterType.ToString()))})").Order().ToArray()
            };
        }
        File.WriteAllText(args[1], JsonSerializer.Serialize(new { observations = results.Count, contracts, results }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Recorded {results.Count} behavioral observations and {contracts.Count} type contracts.");
    }

    private static void ObserveOfflineAsyncPaths()
    {
        var configType = app.GetType("MxClient.Core.AppConfig", true)!;
        object config = Activator.CreateInstance(configType)!;
        configType.GetProperty("VipImitation")!.SetValue(config, false);
        var startup = app.GetType("MxClient.Startup.ApplicationStartup", true)!;
        startup.GetMethod("SetConfig", All)!.Invoke(null, [config]);
        var formType = app.GetType("MxClient.UI.GameForm", true)!;
        // These cases deliberately exercise no-session early returns and delayed
        // continuations, without constructing UI, writing settings, or logging in.
        object form = RuntimeHelpers.GetUninitializedObject(formType);
        GC.SuppressFinalize(form);
        (string Method, object?[] Arguments)[] cases =
        [
            ("DShnbPSRhF", [(ushort)0]), ("DShnbPSRhF", [(ushort)446]),
            ("hdangpbkvK", []), ("gMrnHyFyxn", []),
            ("fIZaQsAN5I", ["offline recovery check"]),
            ("uhba958dRm", ["offline recovery check"]),
            ("YKg3ZK2wZC", [Array.Empty<byte>(), 0u]),
            ("Qgl3NVX4rk", [false]), ("Qgl3NVX4rk", [true]),
            ("LUv39eUaNq", [CancellationToken.None]),
            ("IJM3kbqPq2", [(ushort)446, CancellationToken.None]),
            ("IJM3kbqPq2", [(ushort)144, new CancellationToken(true)]),
            ("mAX3pHBAvc", ["offline recovery check", null, null, (ushort)0]),
            ("mAX3pHBAvc", ["offline recovery check", null, null, (ushort)144]),
            ("mAX3pHBAvc", ["offline recovery check", null, null, (ushort)446]),
            ("x1ma1SlIVN", [null, 25]),
            ("OruISnqg5Z", [null, null, false])
        ];
        foreach (var item in cases)
        {
            object? value = null;
            string? error = null;
            bool? completedSynchronously = null;
            try
            {
                var method = formType.GetMethod(item.Method, All)
                    ?? formType.GetMethod(methodNames[item.Method], All)!;
                var task = (Task)method.Invoke(form, item.Arguments)!;
                completedSynchronously = task.IsCompleted;
                task.WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();
                value = Snapshot(task.GetType().GetProperty("Result")?.GetValue(task), 0);
            }
            catch (Exception exception)
            {
                error = (exception is TargetInvocationException invocation ? invocation.InnerException! : exception).GetType().FullName;
            }
            results.Add(new { asyncMethod = item.Method, completedSynchronously, value, error,
                flyRevision = formType.GetField("jnlttW03T3", All)!.GetValue(form),
                loginZoomRevision = formType.GetField("v1nhyQ7koa", All)!.GetValue(form) });
        }
    }

    private static void Observe(string typeName, string methodName, params object?[] arguments)
    {
        var method = app.GetType(typeName, true)!.GetMethods(All).Single(method => method.Name == methodName && method.GetParameters().Length == arguments.Length);
        object? input = Snapshot(arguments, 0);
        object? value = null;
        string? error = null;
        try { value = Snapshot(method.Invoke(null, arguments), 0); }
        catch (TargetInvocationException exception) { error = exception.InnerException!.GetType().FullName; }
        results.Add(new { typeName, methodName, input, value, error, afterArguments = Snapshot(arguments, 0) });
    }

    private static object? Snapshot(object? value, int depth)
    {
        if (value == null) return null;
        if (depth > 20) throw new InvalidOperationException("Snapshot nesting exceeds the tested object graph.");
        var type = value.GetType();
        if (value is string || value is bool || value is char) return value;
        if (type.IsEnum || type.IsPrimitive || value is decimal)
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        if (value is IEnumerable sequence)
            return sequence.Cast<object?>().Select(item => Snapshot(item, depth + 1)).ToArray();
        var result = new SortedDictionary<string, object?>();
        foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.Public))
            result[field.Name] = Snapshot(field.GetValue(value), depth + 1);
        foreach (var property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public).Where(property => property.GetIndexParameters().Length == 0 && property.GetMethod != null))
            result[property.Name] = Snapshot(property.GetValue(value), depth + 1);
        if (result.Count == 0 && type != typeof(object)) result["type"] = type.FullName;
        return result;
    }
}

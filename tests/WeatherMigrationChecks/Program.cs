using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

if (args.Length is < 1 or > 2)
{
    Console.Error.WriteLine("Usage: WeatherMigrationChecks <Mimi.dll> [BattleExperience directory]");
    return 2;
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var failures = new SortedDictionary<string, int>(StringComparer.Ordinal);
int synthetic = 0, files = 0, steps = 0, boards = 0;

try
{
    var checks = new WeatherChecks(AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0])));
    foreach (var sample in new (int Id, uint End, int Left, bool InBattle)[]
    {
        (42, 13, 3, true),
        (42, 11, 1, true),
        (100, 13, 3, true),
        (42, 10, 0, true),
        (42, 9, 0, true),
        (42, 13, 3, false),
        (0, 13, 0, true)
    })
    {
        synthetic++;
        checks.Verify(10, sample.End, sample.Id, sample.Left, sample.InBattle, "synthetic", Fail);
    }

    if (args.Length == 2)
    {
        foreach (string path in Directory.EnumerateFiles(args[1], "*.json"))
        {
            files++;
            try
            {
                using var stream = File.OpenRead(path);
                using var document = JsonDocument.Parse(stream);
                foreach (var step in document.RootElement.GetProperty("Steps").EnumerateArray())
                {
                    steps++;
                    foreach (string phase in new[] { "Before", "After" })
                    {
                        try
                        {
                            var board = step.GetProperty(phase);
                            int weather = board.GetProperty("Weather").GetInt32();
                            int left = board.GetProperty("WeatherLeft").GetInt32();
                            if (left < 0) throw new FormatException();
                            boards++;
                            checks.Verify(10, 10 + (uint)left, weather, left, true, phase, Fail);
                        }
                        catch (Exception)
                        {
                            Fail($"{phase} board could not be read or checked");
                        }
                    }
                }
            }
            catch (Exception)
            {
                Fail("Experience file could not be read");
            }
        }
        if (boards == 0) Fail("No experience boards checked");
    }
}
catch (Exception)
{
    Fail("Weather checks could not run");
}

Console.WriteLine($"synthetic={synthetic} files={files} steps={steps} boards={boards} failures={failures.Values.Sum()}");
foreach (var failure in failures)
    Console.Error.WriteLine($"{failure.Key} ({failure.Value})");
return failures.Count == 0 ? 0 : 1;

void Fail(string key) => failures[key] = failures.GetValueOrDefault(key) + 1;

sealed class WeatherChecks(Assembly assembly)
{
    private const BindingFlags StaticMethod = BindingFlags.Static | BindingFlags.NonPublic;
    private readonly Type stateType = Find(assembly, "BattleState");
    private readonly Type snapshotType = Find(assembly, "BattleSnapshot");
    private readonly Type spiritType = Find(assembly, "SpiritState");
    private readonly MethodInfo describe = Find(assembly, "CombatWeather").GetMethod("DescribeField", StaticMethod)!;
    private readonly MethodInfo capture = Find(assembly, "AdviceBoard").GetMethod("Capture", StaticMethod)!;

    public void Verify(uint round, uint end, int weather, int left, bool inBattle, string group, Action<string> fail)
    {
        var state = Activator.CreateInstance(stateType)!;
        Set(state, "Round", round);
        Set(state, "WeatherEndRound", end);
        Set(state, "WeatherId", weather);
        foreach (string side in new[] { "My", "Rival" })
        {
            var spirit = Activator.CreateInstance(spiritType)!;
            Set(spirit, "Index", 1);
            Set(spirit, "Hp", (ushort)100);
            Set(spirit, "MaxHp", (ushort)100);
            ((IList)Get(state, side + "Spirits")!).Add(spirit);
            Set(state, side + "ActiveIndex", 1);
        }

        if (!Equals(Get(state, "WeatherLeft"), left)) fail($"{group} BattleState.WeatherLeft mismatch");

        bool visible = left > 0 && weather is not (0 or 100);
        var snapshot = Activator.CreateInstance(snapshotType)!;
        Set(snapshot, "State", state);
        Set(snapshot, "InBattle", inBattle);
        string expected = visible && inBattle ? $"场地#{weather} · 剩{left}回合" : "";
        if (!Equals(describe.Invoke(null, [snapshot, null]), expected))
            fail($"{group} CombatWeather.DescribeField mismatch");

        var advice = capture.Invoke(null, [state, null, null, null])!;
        if (!Equals(Get(advice, "Weather"), visible ? weather : 0))
            fail($"{group} AdviceBoard.Weather mismatch");
        if (!Equals(Get(advice, "WeatherLeft"), visible ? left : 0))
            fail($"{group} AdviceBoard.WeatherLeft mismatch");
        if (Get(advice, "FieldEffect") is not null)
            fail($"{group} AdviceBoard.FieldEffect mismatch");
    }

    private static Type Find(Assembly assembly, string name) => assembly.GetType($"MxClient.Core.Combat.{name}", true)!;
    private static object? Get(object target, string name) => target.GetType().GetProperty(name)!.GetValue(target);
    private static void Set(object target, string name, object value) => target.GetType().GetProperty(name)!.SetValue(target, value);
}

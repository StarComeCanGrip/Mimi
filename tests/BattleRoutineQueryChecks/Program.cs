using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;

internal static class Program
{
    private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static Assembly app = null!;
    private static readonly List<object?> observations = new();
    private static Type Type(string name) => app.GetType(name, true)!;
    private static object Create(string name) => Activator.CreateInstance(Type("MxClient.Core.Combat." + name))!;
    private static object? Get(object value, string property) => value.GetType().GetProperty(property, All)!.GetValue(value);
    private static void Set(object value, string property, object? data) => value.GetType().GetProperty(property, All)!.SetValue(value, data);
    private static void Observe(MethodInfo method, object? instance, params object?[] args)
    {
        try { observations.Add(new { value = method.Invoke(instance, args), reason = args.Length == 1 && method.GetParameters()[0].IsOut ? args[0] : null }); }
        catch (TargetInvocationException ex) { observations.Add(new { error = ex.InnerException!.GetType().FullName }); }
    }
    [STAThread]
    private static void Main(string[] args)
    {
        string output = Path.GetFullPath(args[0]);
        AssemblyLoadContext.Default.Resolving += (_, name) =>
        {
            string path = Path.Combine(output, name.Name + ".dll");
            return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
        };
        app = Assembly.LoadFrom(Path.Combine(output, "Mimi.dll"));
        var map = args.Length > 2 ? JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(args[2]))! : new();
        Type formType = Type("MxClient.UI.GameForm");
        MethodInfo Method(string name) => formType.GetMethod(map.GetValueOrDefault(name, name), All)!;
        MethodInfo supports = Method("cpoalK9vwP"), pp = Method("nE5aWNd1f8"), hint = Method("k4JavWNJXC"), escape = Method("DftaNCwIJs");
        Type petType = Type("MxClient.Core.Combat.TeamPet"), skillType = Type("MxClient.Core.Combat.TeamSkill");
        object Pet(int species, params ushort[] skills)
        {
            Array values = Array.CreateInstance(skillType, skills.Length);
            for (int i = 0; i < skills.Length; i++) values.SetValue(Activator.CreateInstance(skillType, skills[i], 4), i);
            return Activator.CreateInstance(petType, 2, species, 100, values, 7u)!;
        }
        void Team(params object?[] pets)
        {
            Array team = Array.CreateInstance(petType, pets.Length);
            for (int i = 0; i < pets.Length; i++) team.SetValue(pets[i], i);
            Observe(supports, null, team);
        }
        Observe(supports, null, new object?[] { null }); Team(); Team(null, Pet(1654)); Team(Pet(1654), null);
        for (int skill = 0; skill <= ushort.MaxValue; skill++) Team(Pet(1, (ushort)skill));
        foreach (int species in new[] { int.MinValue, -1, 0, 1, 1653, 1654, 1655, 2809, 2810, 2811, 2961, 2962, 2963, 3219, 3220, 3221, int.MaxValue })
            foreach (ushort[] skills in new ushort[][] { [], [0], [2433], [2682], [3383], [1, 3383], [1, 2], [65535, 2682] })
            {
                Team(Pet(species, skills)); Team(Pet(1, 0), Pet(species, skills)); Team(Pet(species, skills), null);
            }
        int supportCount = observations.Count;

        for (int length = 0; length <= 6; length++)
            for (byte mask = 0; mask < 16; mask++)
                foreach (byte value in new byte[] { 0, 1, 3, 255 })
                {
                    object model = Create("CombatModel"), spirit = Create("SpiritState"), other = Create("SpiritState");
                    Set(spirit, "Index", 2); Set(other, "Index", 5);
                    ushort[] skills = Enumerable.Range(0, length).Select(i => (ushort)(2682 + i)).ToArray();
                    (spirit.GetType().GetField("qNqgFVsVD1y", All)
                        ?? spirit.GetType().GetField("<SkillIds>k__BackingField", All)
                        ?? throw new MissingFieldException("SpiritState.SkillIds backing field")).SetValue(spirit, skills);
                    (spirit.GetType().GetField("_knownPpMask", All) ?? spirit.GetType().GetField("k3TgFekohTN", All))!.SetValue(spirit, mask);
                    Array.Fill((byte[])Get(spirit, "Pps")!, value);
                    var spirits = (IList)Get(model, "MySpirits")!;
                    spirits.Add(spirit); spirits.Add(other);
                    Set(model, "MyActiveIndex", 2);
                    foreach (int slot in new[] { -1, 0, 2, 5, 99 })
                        foreach (ushort skill in new ushort[] { 0, 2682, 2683, 2684, 2685, 2686, 2687, ushort.MaxValue })
                            Observe(pp, null, model, slot, skill);
                    Set(model, "MyActiveIndex", 99);
                    Observe(pp, null, model, 99, (ushort)2682);
                }
        Observe(pp, null, Create("CombatModel"), 0, (ushort)0);
        Observe(pp, null, null, 0, (ushort)2682);
        int ppCount = observations.Count - supportCount;

        Type watcherType = Type("MxClient.Core.Sniff.BattleWatcher");
        object watcher = RuntimeHelpers.GetUninitializedObject(watcherType);
        object form = RuntimeHelpers.GetUninitializedObject(formType);
        object battleModel = Create("CombatModel");
        watcherType.GetField("jSnywPdjHxo", All)!.SetValue(watcher, battleModel);
        formType.GetField("_battleWatcher", All)!.SetValue(form, watcher);
        foreach (int code in new[] { int.MinValue, -1, 0, 1, 8, 10, 255, 65535, int.MaxValue })
            foreach (string? message in new string?[] { null, "", "拒绝", "reply\n😀" })
            {
                Set(watcher, "LastStartCode", code); Set(watcher, "LastStartMessage", message);
                Observe(hint, null, watcher);
            }
        int hintCount = observations.Count - ppCount - supportCount;
        foreach (bool inBattle in new[] { false, true })
            foreach (bool byRoutine in new[] { false, true })
                for (int type = 0; type <= byte.MaxValue; type++)
                {
                    Set(watcher, "InBattle", inBattle); Set(watcher, "CurrentBattleByRoutine", byRoutine);
                    Set(Get(battleModel, "State")!, "CombatType", (byte)type);
                    Observe(escape, form, new object?[] { null });
                }
        formType.GetField("_battleWatcher", All)!.SetValue(form, null);
        Observe(escape, form, new object?[] { null });
        int escapeCount = observations.Count - hintCount - ppCount - supportCount;
        File.WriteAllText(args[1], JsonSerializer.Serialize(new { supportCount, ppCount, hintCount, escapeCount, observations }));
        Console.WriteLine($"{observations.Count} observations: support={supportCount}, pp={ppCount}, start={hintCount}, escape={escapeCount}");
    }
}

using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;
using MxClient.Core.Combat;

internal static class Program
{
    private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static readonly Dictionary<string, string> names = new()
    {
        ["Ap7HJOR4fJk"] = "IsWindowActivated",
        ["ubvHJZfpFTM"] = "ObserveRound",
        ["dyEHJYDUjxJ"] = "HasNegativeStageReversal",
        ["QYcHJrLAP6R"] = "ApplyObservedStageChanges"
    };

    private static void Main(string[] args)
    {
        string output = Path.GetFullPath(args[0]);
        AssemblyLoadContext.Default.Resolving += (_, name) =>
        {
            string path = Path.Combine(output, name.Name + ".dll");
            return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
        };
        Assembly.LoadFrom(Path.Combine(output, "Mimi.dll"));
        if (args.Length > 3)
            foreach (var (original, replacement) in JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(args[3]))!)
                names[original] = replacement;
        Run(args[1], args[2]);
    }

    private static MethodInfo Method(Type type, string old) => type.GetMethod(old, All) ?? type.GetMethod(names[old], All)!;
    private static object? Call(MethodInfo method, object? target, params object?[] args) => method.Invoke(target, args);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Run(string data, string report)
    {
        var assembly = typeof(CombatModel).Assembly;
        Type trackerType = assembly.GetType("MxClient.Core.Combat.Recovered.ImplicitContinuationTracker", true)!;
        Type catalogType = assembly.GetType("MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog", true)!;
        Type conditionType = catalogType.GetNestedType("ActivationCondition", All)!;
        Type windowType = catalogType.GetNestedType("Window", All)!;
        Type petType = trackerType.GetNestedType("Pet", All)!;
        Type observationType = trackerType.GetNestedType("SettlementObservationState", All)!;
        MethodInfo activate = Method(trackerType, "Ap7HJOR4fJk");
        MethodInfo observe = Method(trackerType, "ubvHJZfpFTM");
        MethodInfo reverse = Method(trackerType, "dyEHJYDUjxJ");
        MethodInfo applyStages = Method(trackerType, "QYcHJrLAP6R");
        var catalog = CombatCatalog.Load(data);
        object[] conditions = Enum.GetValues(conditionType).Cast<object>().Append(Enum.ToObject(conditionType, int.MaxValue)).ToArray();
        var constructor = windowType.GetConstructors(All).Single(c => c.GetParameters().Length == 13);
        var results = new List<object>();
        var outcomes = new SortedDictionary<string, HashSet<string>>();
        uint[] species = [2949, 2675, 3141, 3220, 3092, 3277, 2930, 2379];
        ushort[] skills = [2398, 2690, 2152, 3268, 3909, 3965, 2600, 101, 3385, 3666, 2997, 2137, 2436];
        int[] stages = [-12, -7, -6, -1, 0, 1, 2, 6, 7];

        for (int variant = 0; variant < 128; variant++)
        {
            var model = new CombatModel();
            var rules = new CombatRules(model);
            var broadcast = new BattleBroadcast();
            var start = new StartResponse { CombatType = 3, CanCombat = 1 };
            start.MyInfo.Id = 123;
            start.RivalInfo.Id = 456;
            start.MyInfo.CIndex = start.RivalInfo.CIndex = 1;
            foreach (var team in new[] { start.MyInfo, start.RivalInfo })
            for (int slot = 1; slot <= 6; slot++)
            {
                var pet = new SpiritInfo { Index = slot, Id = species[(variant + slot) % species.Length], Level = 100, CurHp = 450, MaxHp = 500 };
                for (int i = 0; i < 4; i++) pet.Skills.Add(new SpiritSkillInfo(skills[(variant + i) % skills.Length], 20, 0));
                team.Spirits.Add(pet);
            }
            CombatRound.Start(model, rules, broadcast, start, catalog);
            object tracker = typeof(BattleBroadcast).GetFields(All).Single(f => f.FieldType == trackerType).GetValue(broadcast)!;
            Call(observe, tracker, new FightResult { Round = 1 }, model, catalog, null, null, null, null, null, null);
            var observations = (IDictionary)trackerType.GetField("dCIHdKHiPKW", All)!.GetValue(tracker)!;
            int observationIndex = 0;
            foreach (object observation in observations.Values)
            {
                observationType.GetField("VTZutpgEQNT", All)!.SetValue(observation, Enumerable.Range(0, 8).Select(i => stages[(variant + i) % stages.Length]).ToArray());
                observationType.GetField("W9nutQvFVRE", All)!.SetValue(observation, 450 + (variant % 3 - 1) * observationIndex++ * 10);
                observationType.GetField("FBWutNGfuRt", All)!.SetValue(observation, variant % 3 == 0 ? null : (byte)(variant % 3 == 1 ? 0 : 100));
                observationType.GetField("dtout2hoZO3", All)!.SetValue(observation, (byte)(variant % 2 == 0 ? 0 : 255));
                observationType.GetField("oLout9h1G1Q", All)!.SetValue(observation, variant % 3 == 0);
            }
            trackerType.GetField("aDYHdlvWMa7", All)!.SetValue(tracker, (variant % 4) switch { 0 => 0, 1 => 4, 2 => 13, _ => 17 });
            var attack = new AttackResInfo();
            byte[] bytes = [0, 1, 4, 6, 10, 13, 15, 17, 65, 70, 75, 100, 255];
            ushort[] shorts = [0, 1, 8, 8191, 0x8000, 0x8080, ushort.MaxValue];
            int propertyIndex = 0;
            foreach (var property in typeof(AttackResInfo).GetProperties(BindingFlags.Instance | BindingFlags.Public).Where(p => p.SetMethod?.IsPublic == true).OrderBy(p => p.Name))
            {
                int index = variant + propertyIndex++;
                if (property.PropertyType == typeof(byte)) property.SetValue(attack, bytes[index % bytes.Length]);
                if (property.PropertyType == typeof(ushort)) property.SetValue(attack, shorts[index % shorts.Length]);
                if (property.PropertyType == typeof(bool)) property.SetValue(attack, index % 3 == 0);
            }
            attack.OffenseId = (variant & 1) == 0 ? model.MyUin : model.RivalUin;
            attack.DefenseId = (variant & 1) == 0 ? model.RivalUin : model.MyUin;
            attack.OffenseIndex = attack.DefenseIndex = 1;
            attack.SkillType = variant % 3 == 0 ? (byte)5 : (byte)1;
            attack.SkillId = skills[variant % skills.Length];
            attack.IsMiss = variant % 5 == 0;
            foreach (uint account in new[] { attack.OffenseId, attack.DefenseId })
            {
                var affect = new AttackAffect { Id = account, Index = 1, HpVar = new HpVar(1, (short)(variant % 2 == 0 ? -20 : 20), 430), IsPp = variant % 3 == 0,
                    ProVars = new SpiritProps(-1, 2, -3, 4, -5, 6, -1, 2) };
                attack.AttackAffects.Add(affect);
            }
            object source = Activator.CreateInstance(petType, All, null, [attack.OffenseId, (byte)1], null)!;
            object target = Activator.CreateInstance(petType, All, null, [attack.DefenseId, (byte)1], null)!;
            foreach (object condition in conditions)
            foreach (bool useCatalog in new[] { false, true })
            {
                var values = constructor.GetParameters().Select(p => p.HasDefaultValue ? p.DefaultValue : null).ToArray();
                values[0] = variant % 2 == 0 ? "weakness" : "damage-reduction";
                values[1] = 3;
                values[2] = condition;
                foreach (int index in new[] { 3, 4, 5, 6, 7, 10, 11, 12 }) values[index] = (variant & (1 << (index % 7))) != 0;
                object window = constructor.Invoke(values);
                object? value = null;
                string? error = null;
                try { value = Call(activate, tracker, window, attack, source, target, model, useCatalog ? catalog : null, null); }
                catch (TargetInvocationException ex) { error = ex.InnerException!.GetType().FullName; }
                string name = condition.ToString()!;
                if (!outcomes.TryGetValue(name, out var observed)) outcomes[name] = observed = [];
                observed.Add(error ?? value?.ToString() ?? "null");
                results.Add(new { kind = "activation", variant, condition = name, useCatalog, value, error });
            }
            results.Add(new { kind = "stage-reversal", variant, value = Call(reverse, tracker, attack, source) });
            attack.SkillType = 5;
            attack.IsMiss = false;
            for (int index = 0; index < 8; index++)
            foreach (short delta in new short[] { 1, 2 })
            {
                int[] observedStages = new int[8];
                observedStages[index] = -1;
                observationType.GetField("VTZutpgEQNT", All)!.SetValue(observations[source], observedStages);
                short[] changes = new short[8];
                changes[index] = delta;
                attack.AttackAffects.Clear();
                attack.AttackAffects.Add(new AttackAffect { Id = attack.OffenseId, Index = 1,
                    ProVars = new SpiritProps(changes[0], changes[1], changes[2], changes[3], changes[4], changes[5], changes[6], changes[7]) });
                bool value = (bool)Call(reverse, tracker, attack, source)!;
                if (value != (index < 7 && delta == 2)) throw new InvalidOperationException("Stage reversal boundary failed.");
                results.Add(new { kind = "stage-reversal-boundary", variant, index, delta, value });
            }
        }

        int[] initial = [int.MinValue, -13, -12, -7, -6, -1, 0, 1, 6, 7, int.MaxValue];
        short[] deltas = [short.MinValue, -12, -6, -1, 0, 1, 6, 12, short.MaxValue];
        foreach (int value in initial)
        foreach (short delta in deltas)
        {
            object observation = Activator.CreateInstance(observationType, true)!;
            var field = observationType.GetField("VTZutpgEQNT", All)!;
            field.SetValue(observation, Enumerable.Repeat(value, 8).ToArray());
            Call(applyStages, null, observation, new SpiritProps(delta, delta, delta, delta, delta, delta, delta, delta));
            results.Add(new { kind = "stage-clamp", value, delta, stages = field.GetValue(observation) });
        }
        var summary = outcomes.ToDictionary(pair => pair.Key, pair => pair.Value.Order().ToArray());
        if (!summary.Values.Any(values => values.Contains("True")) || !summary.Values.Any(values => values.Contains("False")))
            throw new InvalidOperationException("Activation fixture failed to exercise both outcomes.");
        File.WriteAllText(report, JsonSerializer.Serialize(new { observations = results.Count, conditions = summary, results }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Recorded {results.Count} actual-assembly observations across {conditions.Length} activation values, reversal and stage limits.");
    }
}

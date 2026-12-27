using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using MxClient.Core.Combat;

internal static class Program
{
    private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static readonly JsonSerializerOptions Json = new() { NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals };
    private static int depthLimits;

    private static void Main(string[] args)
    {
        string directory = Path.GetFullPath(args[0]);
        AssemblyLoadContext.Default.Resolving += (_, name) =>
        {
            string path = Path.Combine(directory, name.Name + ".dll");
            return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
        };
        Assembly.LoadFrom(Path.Combine(directory, "Mimi.dll"));
        Run(args[1], args[2], args.Length > 3 ? args[3] : null);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Run(string dataDirectory, string report, string? extraFamilies)
    {
        var catalog = CombatCatalog.Load(dataDirectory);
        (uint Species, ushort[] Skills)[] families =
        [
            (2675, [2150, 2151, 2152, 101]),
            (3141, [3188, 3189, 2152, 101]),
            (3220, [3383, 3385, 3386, 3387]),
            (3092, [3016, 3045, 3046, 3047]),
            (3277, [3598, 3599, 3600, 3602]),
            (1, [2358, 3351, 3352, 2891]),
            (1, [1750, 1636, 2591, 3666]),
            (1, [2152, 3268, 3673, 2997]),
            (1, [3457, 3694, 2379, 878]),
            (1, [3599, 3600, 3601, 3602])
        ];
        if (extraFamilies != null)
        {
            using var extra = JsonDocument.Parse(File.ReadAllText(extraFamilies));
            families = families.Concat(extra.RootElement.EnumerateArray().Select(item =>
                (item.GetProperty("species").GetUInt32(), item.GetProperty("skills").EnumerateArray().Select(skill => skill.GetUInt16()).ToArray()))).ToArray();
        }
        var results = new List<object>();
        var changedCollections = new SortedDictionary<string, SortedSet<string>>();
        int rounds = 0, duplicates = 0, switches = 0;
        for (int family = 0; family < families.Length; family++)
        for (int variant = 0; variant < 4; variant++)
        {
            int scenario = family * 4 + variant;
            var model = new CombatModel();
            var rules = new CombatRules(model);
            var broadcast = new BattleBroadcast { ShowGuard = true, ShowExtras = true };
            var start = new StartResponse { CombatType = 3, CanCombat = 1 };
            start.MyInfo.Id = 10000001;
            start.RivalInfo.Id = 10000002;
            start.MyInfo.NickName = "fixture-my";
            start.RivalInfo.NickName = "fixture-rival";
            start.MyInfo.CIndex = start.RivalInfo.CIndex = 1;
            foreach (var team in new[] { start.MyInfo, start.RivalInfo })
            for (int slot = 1; slot <= 6; slot++)
            {
                var familyData = families[(family + slot - 1) % families.Length];
                var pet = new SpiritInfo { Index = slot, Id = familyData.Species, Level = 100, CurHp = 450, MaxHp = 500 };
                foreach (ushort skill in familyData.Skills) pet.Skills.Add(new SpiritSkillInfo(skill, 20, 0));
                team.Spirits.Add(pet);
            }
            CombatRound.Start(model, rules, broadcast, start, catalog);
            object implicitTracker = typeof(BattleBroadcast).GetFields(Fields)
                .Single(field => field.FieldType.Name == "ImplicitContinuationTracker").GetValue(broadcast)!;
            object[] modules = [rules.FlatHealing, rules.ImmortalSeals, rules.ThunderAngel, rules.Sea,
                rules.SpiritLure, rules.FlightDance, rules.Continuations, rules.ExplicitContinuations, broadcast, implicitTracker];
            if (extraFamilies != null) modules = [.. modules, rules.GuardFormula];
            var initialCollections = new Dictionary<string, Dictionary<string, string>>();
            foreach (object module in modules)
            {
                string name = module.GetType().Name;
                changedCollections.TryAdd(name, new SortedSet<string>());
                initialCollections[name] = CollectionHashes(module);
            }
            var trace = new List<string>();
            Capture("start", null);
            for (int step = 1; step <= 12; step++)
            {
                uint round = (uint)(step + (variant == 3 && step >= 8 ? 3 : 0));
                var frame = MakeFrame(round, step, variant);
                bool settled = CombatRound.Settle(model, rules, broadcast, frame, catalog, trace.Add, 100000 + step * 1000);
                rounds++;
                Capture("settle", settled);
                if (variant == 2 && step % 3 == 0)
                {
                    bool repeated = CombatRound.Settle(model, rules, broadcast, MakeFrame(round, step, variant), catalog, trace.Add, 100100 + step * 1000);
                    duplicates++;
                    Capture("duplicate", repeated);
                }
                if (variant == 1 && step == 6)
                {
                    var change = new ReplaceSpirit { Id = model.MyUin, OldIndex = (byte)model.MyActiveIndex,
                        NewIndex = 2, CanCombat = 1 };
                    CombatRound.Switch(model, rules, broadcast, change, catalog, 100200 + step * 1000);
                    switches++;
                    Capture("switch", null);
                }
                Capture("ready", CombatRound.Ready(model, rules, broadcast, catalog, 100500 + step * 1000));
            }
            CombatRound.Start(model, rules, broadcast, start, catalog);
            Capture("restart", null);

            FightResult MakeFrame(uint round, int step, int variant)
            {
                var frame = new FightResult { Round = round, Spirit0Uid = model.MyUin, Spirit1Uid = model.RivalUin };
                if (variant % 2 == 0) frame.CombatResInfo = new CombatResultInfo { Finished = 0 };
                foreach (bool mine in new[] { true, false })
                {
                    uint owner = mine ? model.MyUin : model.RivalUin;
                    uint other = mine ? model.RivalUin : model.MyUin;
                    byte slot = (byte)(mine ? model.MyActiveIndex : model.RivalActiveIndex);
                    byte otherSlot = (byte)(mine ? model.RivalActiveIndex : model.MyActiveIndex);
                    ushort[] skills = families[(family + slot - 1) % families.Length].Skills;
                    uint skill = skills[(step / 4 + (mine ? 0 : 1)) % skills.Length];
                    byte kind = (byte)(step % 4 == 1 ? 1 : 5);
                    if (variant == 1 && step == 5) { kind = 2; skill = 2; }
                    if (variant == 3 && step == 11) kind = 4;
                    var attack = new AttackResInfo { OffenseId = owner, DefenseId = other, OffenseIndex = slot,
                        DefenseIndex = otherSlot, SkillType = kind, SkillId = skill, IsMiss = variant == 1 && step % 3 == 0,
                        IsHurt = step % 2 == 0, MyUsePp = kind == 1 ? (byte)1 : (byte)0, Weather = (byte)(step % 4) };
                    if (step % 5 != 0)
                    {
                        attack.AttackAffects.Add(new AttackAffect { Id = other, Index = otherSlot,
                            HpVar = new HpVar(1, -20, (ushort)(450 - step * 10)), IsPp = true,
                            PpVar = [(byte)(20 - step), 20, 20, 20] });
                        attack.AttackAffects.Add(new AttackAffect { Id = owner, Index = slot,
                            HpVar = new HpVar(1, 6, (ushort)(440 + step)), IsPp = true,
                            PpVar = [(byte)(20 - step), 20, 20, 20] });
                    }
                    var buff = new BuffAffect { Id = owner, Index = slot, BuffId = 0,
                        HpVar = new HpVar(1, -2, (ushort)(440 - step)) };
                    if (step % 3 == 0 && variant == 3) frame.Blocks.Add(new FightBlock(0, FightBlockKind.Buff, buff));
                    if (step != 8) frame.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, attack));
                    if (step % 3 == 0 && variant != 3 || step == 8) frame.Blocks.Add(new FightBlock(0, FightBlockKind.Buff, buff));
                }
                return frame;
            }

            void Capture(string step, object? outcome)
            {
                var state = new SortedDictionary<string, string>();
                foreach (object module in modules)
                {
                    string name = module.GetType().Name;
                    state[name] = Hash(module);
                    foreach (var (field, hash) in CollectionHashes(module))
                        if (hash != initialCollections[name][field]) changedCollections[name].Add(field);
                }
                if (extraFamilies != null)
                {
                    state["guardQueries"] = Hash(new[] { model.MyUin, model.RivalUin }.SelectMany(uid =>
                    {
                        int index = uid == model.MyUin ? model.MyActiveIndex : model.RivalActiveIndex;
                        return families[family].Skills.Select(skill => new object?[]
                        {
                            uid, index, skill, rules.GuardFormula.ResolveRange(uid, index, skill),
                            rules.GuardFormula.Resolve(uid, index, skill), rules.GuardFormula.IsConfirmedPrimary(uid, index, skill),
                            rules.GuardFormula.IsConfirmedPrimaryAttempt(uid, index, skill),
                            rules.GuardFormula.ReadPrisonFlame(uid, index), rules.GuardFormula.IsFirstActor(uid)
                        });
                    }));
                }
                results.Add(new { scenario, step, round = model.Round, outcome, state,
                    model = Hash(model.State), lines = broadcast.Lines.ToArray(), trace = trace.ToArray() });
                trace.Clear();
            }
        }
        if (depthLimits != 0) throw new InvalidOperationException($"Snapshot depth was exceeded {depthLimits} times.");
        foreach (var (module, fields) in changedCollections)
            if (fields.Count == 0) throw new InvalidOperationException($"No mutable collection exercised for {module}.");
        File.WriteAllText(report, JsonSerializer.Serialize(new { scenarios = families.Length * 4, rounds, duplicates, switches,
            observations = results.Count, changedCollections, depthLimits,
            scope = "Actual CombatRound pipeline; deterministic synthetic frames, private module field snapshots; no live game or exhaustive skill coverage.", results }, Json));
        Console.WriteLine($"Recorded {results.Count} pipeline snapshots across {rounds} rounds, {duplicates} repeated reports and {switches} switches.");
    }

    private static Dictionary<string, string> CollectionHashes(object module) => module.GetType().GetFields(Fields)
        .Where(field => field.GetValue(module) is IEnumerable and not string)
        .ToDictionary(SnapshotKey, field => Hash(field.GetValue(module)));

    private static string Hash(object? value)
    {
        var path = new HashSet<object>(ReferenceEqualityComparer.Instance);
        string json = JsonSerializer.Serialize(Snapshot(value, path, 0), Json);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json)));
    }

    private static object? Snapshot(object? value, HashSet<object> path, int depth)
    {
        if (value == null) return null;
        Type type = value.GetType();
        if (type.IsEnum) return Convert.ToInt64(value);
        if (type.IsPrimitive || value is string or decimal) return value;
        if (value is DateTime) return "wall-clock";
        if (value is CombatModel or CombatRules or CombatCatalog or Delegate) return type.FullName;
        if (value is Type reflected) return reflected.FullName;
        if (value is StringBuilder text) return text.ToString();
        if (depth > 16) { depthLimits++; return type.FullName; }
        if (!type.IsValueType && !path.Add(value)) return "cycle:" + type.FullName;
        try
        {
            if (value is IDictionary dictionary)
            {
                var entries = new List<object?[]>();
                foreach (DictionaryEntry entry in dictionary)
                    entries.Add([Snapshot(entry.Key, path, depth + 1), Snapshot(entry.Value, path, depth + 1)]);
                return entries;
            }
            if (value is IEnumerable sequence)
                return sequence.Cast<object?>().Select(item => Snapshot(item, path, depth + 1)).ToArray();
            return type.GetFields(Fields).OrderBy(SnapshotKey)
                .ToDictionary(SnapshotKey, field => Snapshot(field.GetValue(value), path, depth + 1));
        }
        finally { if (!type.IsValueType) path.Remove(value); }
    }

    private static string SnapshotKey(FieldInfo field) => (field.DeclaringType?.FullName, field.Name) switch
    {
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_model") => "fwNg2UbQpOK",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_cycles") => "lsNg2m4WKBE",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_settlement") => "h43g2tnMIqK",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_activeSlots") => "L8rg2wyGQvx",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_hp") => "Tycg2Ck6SN6",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_actedOwners") => "tk3g2hYZ04p",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_readouts") => "IgIg2XcTZlq",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_holyEffects") => "cFJg2RkJySa",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_notices") => "osGg2Qw6p2I",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_reportedPhases") => "cOwg2N2F1lO",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_suppressedCasts") => "JOhg22cBXyp",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_order") => "jGtg293wEE1",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_observing") => "oYmg2kkBPbK",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics", "_round") => "IC2g2pnIrcM",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics+Pet", "<Uin>k__BackingField") => "OVUEWNmsvar",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics+Pet", "<Index>k__BackingField") => "pDxEW2X7niB",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics+Cycle", "<Start>k__BackingField") => "WwZEqumhulR",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics+Cycle", "<Last>k__BackingField") => "eoeEqKpZvMR",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics+Cycle", "<Phase>k__BackingField") => "vSeEqPMaQTC",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics+HolyEffect", "<Start>k__BackingField") => "qxMEq7Lchb2",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics+HolyEffect", "<Notified>k__BackingField") => "zgwEqapfJEK",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics+HolyEffect", "<LeaveOrder>k__BackingField") => "PguEq3IGcZm",
        ("MxClient.Core.Combat.ExplicitContinuationMechanics+HolyEffect", "<SwitchedOut>k__BackingField") => "TxfEqVRpPQq",
        ("MxClient.Core.Combat.GuardState", "_turns") => "p2Kgi4WIvXU",
        ("MxClient.Core.Combat.SpiritState", "<GuardReceipts>k__BackingField") => "YhAgFalWoDZ",
        ("MxClient.Core.Combat.SpiritState", "<GuardReceiptRound>k__BackingField") => "fJugF3djDfk",
        ("MxClient.Core.Combat.Recovered.SummaryGuardReceipt", "<Skill>k__BackingField") => "vHug1xipDcN",
        ("MxClient.Core.Combat.Recovered.SummaryGuardReceipt", "<EndsAt>k__BackingField") => "hXLg1cjimE5",
        ("MxClient.Core.Combat.Recovered.SummaryGuardReceipt", "<Exact>k__BackingField") => "Nmwg1r46T9k",
        ("MxClient.Core.Combat.Recovered.SummaryGuardReceipt", "<FromThoughtModel>k__BackingField") => "RPvg15aqgdh",
        ("MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog+Window", "<Turns>k__BackingField") => "G0fuU4wXuFi",
        ("MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog+Window", "<Trigger>k__BackingField") => "OQDuUeGoRy6",
        ("MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog+Window", "<TargetBound>k__BackingField") => "S2auUixQ4P7",
        ("MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog+Window", "<HealingReceipt>k__BackingField") => "Au6uUF5NGaI",
        ("MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog+Window", "<MissApplies>k__BackingField") => "aCMuU74LN9P",
        ("MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog+Window", "<EmptyStart>k__BackingField") => "m7yuUnPVuE4",
        ("MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog+Window", "<GuardReceipt>k__BackingField") => "nWiuUaZXyc5",
        ("MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog+Window", "<MinimumTurns>k__BackingField") => "SoPuU32FdIH",
        ("MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog+Window", "<TargetActionReceipt>k__BackingField") => "CfEuUlvQTj5",
        ("MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog+Window", "<IncomingDamageReceipt>k__BackingField") => "kPouUIhmOlT",
        ("MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog+Window", "<UseGuardDuration>k__BackingField") => "okpuUWecdZx",
        _ => field.Name
    };
}

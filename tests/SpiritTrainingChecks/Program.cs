using System.Globalization;
using System.Reflection;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: SpiritTrainingChecks <path-to-Mimi.dll>");
    return 2;
}

try
{
    CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
    var assembly = Assembly.LoadFrom(Path.GetFullPath(args[0]));
    Type Find(string name) => assembly.GetType("MxClient.Core.Pet." + name, true)!;
    var stateType = Find("SpiritTrainState");
    var runner = Find("SpiritTrainRunner");
    var rules = assembly.GetType("MxClient.Core.Pet.SpiritTrainRules") ?? runner;
    const BindingFlags Static = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    object? Policy(string method, params object?[] values) =>
        (rules.GetMethod(method, Static) ?? throw new MissingMethodException(rules.FullName, method))
        .Invoke(null, values);

    int checks = 0;
    void Check(string label, object? expected, object? actual)
    {
        if (!Equals(expected, actual))
            throw new InvalidOperationException($"{label}: expected [{expected}], got [{actual}]");
        checks++;
    }

    static object? Read(object value, string property) => value.GetType().GetProperty(property)!.GetValue(value);
    static object Create(Type type, params object?[] values) => Activator.CreateInstance(type, values)!;
    int[] attrs = [0, 251, 252];
    const long Identity = 4_294_967_296L;
    object State(int times = 2, int limit = 5, int relation = 0, bool ok = true, int[]? attributes = null) =>
        Create(stateType, ok, "synthetic", times, limit, 42, 100, Identity, 99, relation, attributes ?? attrs, "");

    object state = State();
    Check("state description", "ok=True times=2/5 pet=42 lv=100 catch=4294967296 intimacy=99 type=0 attrs=0,251,252",
        stateType.GetMethod("Describe")!.Invoke(state, null));
    Check("shared attributes equality", true, state.Equals(State()));
    Check("equal state hash", state.GetHashCode(), State().GetHashCode());
    Check("distinct attributes equality", false, state.Equals(State(attributes: [0, 251, 252])));
    Check("daily limit field", 5, Read(state, "Limit"));
    Check("intimacy cap", 100, runner.GetField("IntimacyCap")!.GetRawConstantValue());
    Check("attribute cap", 252, runner.GetField("AttrCap")!.GetRawConstantValue());

    foreach (var (times, limit, expected) in new[]
    {
        (0, 5, 5), (4, 5, 1), (5, 5, 0), (6, 5, 0),
        (4, 0, int.MaxValue), (4, -1, int.MaxValue), (0, int.MaxValue, int.MaxValue)
    })
        Check($"remaining uses {times}/{limit}", expected, Policy("RemainingUses", State(times, limit)));

    foreach (int? maxRounds in new int?[] { null, 1, 2 })
    {
        Check("available quota", null, Policy("QuotaError", state, maxRounds));
        Check("exhausted quota", "培养已停止，今日培养次数已用完", Policy("QuotaError", State(5), maxRounds));
        Check("unknown quota", maxRounds.HasValue ? null : "培养已停止，游戏未返回今日培养次数上限",
            Policy("QuotaError", State(limit: 0), maxRounds));
    }

    const string UnknownPet = "培养已停止，无法确认是所选宠物，请重新获取背包";
    Check("wrong species", UnknownPet, Policy("ValidatePet", state, 43, Identity));
    Check("wrong individual", UnknownPet, Policy("ValidatePet", state, 42, Identity + 1));
    Check("zero timestamp", UnknownPet, Policy("ValidatePet", state, 42, 0L));
    Check("negative timestamp", UnknownPet, Policy("ValidatePet", state, 42, -1L));
    Check("query failure takes precedence", "培养已停止，查询宠物失败：synthetic",
        Policy("ValidatePet", State(relation: 6, ok: false), 43, 0L));
    for (int relation = -1; relation <= 6; relation++)
        Check($"relation {relation}", relation is >= 0 and <= 5 ? null : "培养已停止，游戏返回了未知的亲密关系",
            Policy("ValidatePet", State(relation: relation), 42, Identity));

    if (rules.GetMethod("CanUseSlot", Static) is MethodInfo canUseSlot)
    {
        var slotType = Find("SpiritTrainPlanSlot");
        foreach (var (item, attribute, itemId, count, expected) in new (string?, int, long, int, bool)[]
        {
            ("synthetic", 1, 101L, 1, true), ("synthetic", 2, 101L, 1, false),
            ("synthetic", 0, 0L, 1, false), (null, 0, 0L, 1, true),
            ("", 0, 0L, 1, true), (null, 0, 0L, 0, false),
            (null, 0, 0L, -1, false), (null, -1, 0L, 1, true),
            (null, 3, 0L, 1, true)
        })
        {
            object slot = Create(slotType, "fixture", item, attribute, 0, itemId, count);
            Check($"slot {item}/{attribute}/{itemId}/{count}", expected, canUseSlot.Invoke(null, [slot, state]));
        }
    }

    if (rules.GetMethod("ConfirmedUses", Static) is MethodInfo confirmedUses)
    {
        foreach (var (requested, reported, expected) in new[]
        {
            (1, 0, 1), (1, 1, 1), (1, 2, 0), (3, 1, 1),
            (3, 3, 3), (3, 4, 0), (3, 0, 0), (3, -1, 0)
        })
            Check($"confirmed uses {requested}/{reported}", expected, confirmedUses.Invoke(null, [requested, reported]));
    }

    var useType = Find("SpiritTrainUseResult");
    object Use(int count) => Create(useType, true, "synthetic", 7, 99, attrs, count, "payload");
    var used = Use(2);
    Check("use result equality", used, Use(2));
    Check("use count affects equality", false, used.Equals(Use(1)));
    object?[] useParts = new object?[7];
    useType.GetMethod("Deconstruct")!.Invoke(used, useParts);
    object?[] expectedParts = [true, "synthetic", 7, 99, attrs, 2, "payload"];
    for (int index = 0; index < expectedParts.Length; index++)
        Check($"use result part {index}", expectedParts[index], useParts[index]);

    var resultType = Find("SpiritTrainResult");
    var commit = Create(resultType, true, "synthetic", "");
    var equalCommit = Create(resultType, true, "synthetic", "");
    Check("commit result equality", commit, equalCommit);
    Check("unspecified relation", null, Read(commit, "RelationType"));
    resultType.GetProperty("RelationType")!.SetValue(commit, 5);
    Check("mutable relation", 5, Read(commit, "RelationType"));
    Check("relation affects equality", false, commit.Equals(equalCommit));

    var runType = Find("SpiritTrainRunResult");
    object Failed(object? before) => runType.GetMethod("Fail", Static)!.Invoke(null, ["synthetic", before])!;
    var failure = Failed(state);
    var expectedFailure = new (string Property, object? Expected)[]
    {
        ("Ok", false), ("Summary", "synthetic"), ("Used", 0), ("Skipped", 0), ("Failed", 0),
        ("Before", state), ("After", null), ("Commit", null), ("Rounds", 1),
        ("RelationMatched", false), ("TargetType", 0)
    };
    foreach (var (property, expected) in expectedFailure)
        Check($"failure {property}", expected, Read(failure, property));
    Check("failure retains state reference", true, ReferenceEquals(state, Read(failure, "Before")));
    Check("failure permits missing state", null, Read(Failed(null), "Before"));
    Check("failure result equality", Failed(state), failure);
    runType.GetProperty("Commit")!.SetValue(failure, commit);
    Check("mutable commit", commit, Read(failure, "Commit"));
    Check("commit affects run equality", false, failure.Equals(Failed(state)));

    Console.WriteLine($"SpiritTrainingChecks passed ({checks} assertions).");
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

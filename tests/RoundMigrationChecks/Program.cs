using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: RoundMigrationChecks <Mimi.dll>");
    return 2;
}

try
{
    var checks = new RoundChecks(AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0])));
    return checks.Run();
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

sealed partial class RoundChecks(Assembly mimi)
{
    private const BindingFlags StaticMethods = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    private const BindingFlags InstanceMethods = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    public int Run()
    {
        (string Name, Action Check)[] cases =
        [
            ("maximum suffix/prefix overlap", () => CheckMerge(
                [Attack(9), Attack(1), Attack(2), Attack(1)],
                [Attack(1), Attack(2), Attack(1), Attack(3)],
                [Attack(9), Attack(1), Attack(2), Attack(1), Attack(3)])),
            ("zero overlap with common interior block", () => CheckMerge(
                [Attack(1), Attack(2)], [Attack(1), Attack(3)],
                [Attack(1), Attack(2), Attack(1), Attack(3)])),
            ("entire fragment replay", () => CheckMerge(
                [Attack(1), Buff(), Attack(1)], [Attack(1), Buff(), Attack(1)],
                [Attack(1), Buff(), Attack(1)])),
            ("legitimate adjacent repeats", () => CheckMerge(
                [Attack(1), Attack(1)], [Attack(1), Buff(), Buff()],
                [Attack(1), Attack(1), Buff(), Buff()])),
            ("attack order, buffs, and ignored blocks", CheckOrder),
            ("same-round multiplicity and Tag", CheckOccurrences),
            ("partially enumerated read", CheckPartialRead),
            ("round jumps, stale rounds, and reset", CheckRoundChanges),
            ("ReceiveReport rejects stale settled reports", CheckLateReport),
            ("ReceiveReport holds and merges knockout fragments", CheckPendingMerge),
            ("Ready settles a pending knockout report", CheckReadyFlush),
            ("Start discards the previous battle's pending report", CheckStartReset),
            ("repeated switches and Ready yield one entry per round", CheckRepeatedEntry),
            ("Switch settles a pending knockout before announcing the replacement", CheckKnockoutEntry),
            ("Start discards deferred entries before reusing the same round", CheckEntryReset)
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

    private void CheckMerge(object[] earlierBlocks, object[] laterBlocks, object[] expected)
    {
        var earlier = Result(12, earlierBlocks);
        var later = Result(12, laterBlocks);
        (string Name, object Earlier, object Later)[] metadata =
        [
            ("Spirit0Uid", 11u, 21u),
            ("Spirit1Uid", 12u, 22u),
            ("Spirit0CaptureRatio", 13u, 23u),
            ("Spirit1CaptureRatio", 14u, 24u),
            ("Spirit0Base", SpiritProps(1), SpiritProps(2)),
            ("Spirit1Base", SpiritProps(3), SpiritProps(4)),
            ("CombatResInfo", Payload("CombatResultInfo", "Version", 15u),
                Payload("CombatResultInfo", "Version", 25u)),
            ("Trailing", 16, 26)
        ];
        foreach (var property in metadata)
        {
            Set(earlier, property.Name, property.Earlier);
            Set(later, property.Name, property.Later);
        }

        var merge = FindMethod(CombatType("CombatRound"), StaticMethods, "MergeFragments", "odogBzOw9vt",
            earlier.GetType(), later.GetType());
        var merged = merge.Invoke(null, [earlier, later])!;

        ExpectSequence("merged blocks", Blocks(merged).Cast<object>().Select(Describe), expected.Select(Describe));
        ExpectSequence("earlier input blocks", Blocks(earlier).Cast<object>().Select(Describe), earlierBlocks.Select(Describe));
        ExpectSequence("later input blocks", Blocks(later).Cast<object>().Select(Describe), laterBlocks.Select(Describe));
        ExpectEqual("Round", 12u, Get(merged, "Round"));
        foreach (var property in metadata)
        {
            ExpectEqual(property.Name, Describe(property.Later), Describe(Get(merged, property.Name)));
        }
    }

    private void CheckOrder()
    {
        var tracker = NewTracker();
        var beforeAttack = Buff(81);
        var afterAttack = Buff(82);
        var firstAttack = Attack(1);
        var secondAttack = Attack(2);
        var ignored = Block(30, "Result", Payload("CombatResultInfo", "Version", 1u));
        ExpectRead("block order", tracker, Result(3, ignored, beforeAttack, firstAttack, ignored, afterAttack, secondAttack),
            (beforeAttack, 0), (firstAttack, 1), (afterAttack, 1), (secondAttack, 2));
    }

    private void CheckOccurrences()
    {
        var tracker = NewTracker();
        ExpectRead("initial occurrences", tracker, Result(5, Attack(1), Buff()), (Attack(1), 1), (Buff(), 1));
        ExpectRead("same-round replay", tracker, Result(5, Attack(1), Buff()));
        ExpectRead("more copies and distinct Tag", tracker,
            Result(5, Attack(1), Buff(), Attack(1), Buff(), Buff(tag: 8)),
            (Attack(1), 2), (Buff(), 2), (Buff(tag: 8), 2));
        ExpectRead("shorter report keeps maximum counts", tracker, Result(5, Attack(1), Buff()));
        ExpectRead("full report replay", tracker, Result(5, Attack(1), Buff(), Attack(1), Buff(), Buff(tag: 8)));
    }

    private void CheckPartialRead()
    {
        var tracker = NewTracker();
        var report = Result(7, Attack(1), Buff(), Attack(1));
        Read(tracker, report);
        var iterator = Read(tracker, report).GetEnumerator();
        try
        {
            if (!iterator.MoveNext())
            {
                throw new InvalidOperationException("Expected the first attack.");
            }

            ExpectEqual("first yielded item", ExpectedItem(Attack(1), 1), ReadItem(iterator.Current));
        }
        finally
        {
            (iterator as IDisposable)?.Dispose();
        }

        ExpectRead("remaining occurrences after disposal", tracker, report, (Buff(), 1), (Attack(1), 2));
        ExpectRead("replay after finishing", tracker, report);
    }

    private void CheckRoundChanges()
    {
        var tracker = NewTracker();
        ExpectRead("initial round", tracker, Result(4, Attack(1)), (Attack(1), 1));
        ExpectRead("jump forward", tracker, Result(9, Attack(1)), (Attack(1), 1));
        ExpectRead("stale round", tracker, Result(4, Attack(2)));
        ExpectRead("stale report keeps current round", tracker, Result(9, Attack(1)));
        FindMethod(tracker.GetType(), InstanceMethods, "Reset", "EjiHbK1rPca").Invoke(tracker, null);
        ExpectRead("same round after reset", tracker, Result(9, Attack(1)), (Attack(1), 1));
        FindMethod(tracker.GetType(), InstanceMethods, "Reset", "EjiHbK1rPca").Invoke(tracker, null);
        ExpectRead("lower round after reset", tracker, Result(4, Attack(1)), (Attack(1), 1));
    }

    private void ExpectRead(string label, object tracker, object report, params (object Block, int Order)[] expected)
    {
        ExpectSequence(label, Read(tracker, report).Cast<object>().Select(ReadItem),
            expected.Select(item => ExpectedItem(item.Block, item.Order)));
    }

    private IEnumerable Read(object tracker, object report)
    {
        var read = FindMethod(tracker.GetType(), InstanceMethods, "Read", "jhIHbPSdaYp", report.GetType());
        return (IEnumerable)read.Invoke(tracker, [report])!;
    }

    private static (string Block, int Order) ReadItem(object item)
    {
        var tuple = (ITuple)item;
        return ExpectedItem(tuple[0]!, (int)tuple[1]!);
    }

    private static (string Block, int Order) ExpectedItem(object block, int order) => (Describe(block), order);

    private object NewTracker() => Activator.CreateInstance(CombatType("Recovered.FightBlockOccurrenceTracker"))!;

    private object Attack(uint skillId) => Block(1, "Attack", Payload("AttackResInfo", "SkillId", skillId));

    private object Buff(uint id = 80, byte tag = 2) => Block(tag, "Buff", Payload("BuffAffect", "Id", id));

    private object Block(byte tag, string kind, object payload) =>
        Activator.CreateInstance(CombatType("FightBlock"), tag, Enum.Parse(CombatType("FightBlockKind"), kind), payload)!;

    private object SpiritProps(sbyte first) =>
        Activator.CreateInstance(CombatType("SpiritProps8"), [first, (sbyte)0, (sbyte)0, (sbyte)0,
            (sbyte)0, (sbyte)0, (sbyte)0, (sbyte)0])!;

    private object Result(uint round, params object[] blocks)
    {
        var result = Payload("FightResult", "Round", round);
        foreach (var block in blocks)
        {
            Blocks(result).Add(block);
        }

        return result;
    }

    private object Payload(string type, string property, object value)
    {
        var result = Activator.CreateInstance(CombatType(type))!;
        Set(result, property, value);
        return result;
    }

    private Type CombatType(string name) => mimi.GetType($"MxClient.Core.Combat.{name}", throwOnError: true)!;

    private static MethodInfo FindMethod(Type type, BindingFlags flags, string name, string legacyName, params Type[] parameters) =>
        type.GetMethod(name, flags, null, parameters, null)
        ?? type.GetMethod(legacyName, flags, null, parameters, null)
        ?? throw new MissingMethodException(type.FullName, $"{name} / {legacyName}");

    private static IList Blocks(object result) => (IList)Get(result, "Blocks");

    private static object Get(object target, string name) => Property(target, name).GetValue(target)!;

    private static void Set(object target, string name, object value) => Property(target, name).SetValue(target, value);

    private static PropertyInfo Property(object target, string name) =>
        target.GetType().GetProperty(name) ?? throw new MissingMemberException(target.GetType().FullName, name);

    private static string Describe(object value) => JsonSerializer.Serialize(value);

    private static void ExpectEqual<TValue>(string label, TValue expected, TValue actual)
    {
        if (!EqualityComparer<TValue>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"{label}: expected {expected}, got {actual}.");
        }
    }

    private static void ExpectSequence<TValue>(string label, IEnumerable<TValue> actual, IEnumerable<TValue> expected)
    {
        var actualItems = actual.ToArray();
        var expectedItems = expected.ToArray();
        ExpectEqual($"{label} count", expectedItems.Length, actualItems.Length);
        for (int index = 0; index < expectedItems.Length; index++)
        {
            ExpectEqual($"{label} item {index}", expectedItems[index], actualItems[index]);
        }
    }
}

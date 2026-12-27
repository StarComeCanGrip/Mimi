using System.Buffers.Binary;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: TeamCarryChecks <path-to-Mimi.dll>");
    return 2;
}

try
{
    await new Checks(Assembly.LoadFrom(Path.GetFullPath(args[0]))).Run();
    return 0;
}
catch (Exception ex)
{
    if (ex is TargetInvocationException { InnerException: { } inner })
        ex = inner;
    Console.Error.WriteLine($"FAIL {ex.GetType().Name}: {ex.Message}");
    return 1;
}

internal sealed class Checks(Assembly assembly)
{
    private const uint Bag = 722458, Store = 720916, Carry = 720915,
        Ack = 722195, Warehouse = 720999, Done = 722513;
    private const uint Pb = 1297633346, Fz = 1297630810;

    public async Task Run()
    {
        CheckFromBag();
        Console.WriteLine("PASS FromBag");
        await CheckRejections();
        Console.WriteLine("PASS rejection");
        await CheckCounts();
        Console.WriteLine("PASS bag count");
        await CheckStore();
        Console.WriteLine("PASS store");
        await CheckIndividuals();
        Console.WriteLine("PASS individual carry and partial load");
        await CheckSpecies();
        Console.WriteLine("PASS species carry");
    }

    private Type Pet(string name) => assembly.GetType("MxClient.Core.Pet." + name, true)!;
    private Type Combat(string name) => assembly.GetType("MxClient.Core.Combat." + name, true)!;

    private void CheckFromBag()
    {
        var type = Combat("TeamPet");
        var skills = Array.CreateInstance(Combat("TeamSkill"), 0);
        var bag = Array.CreateInstance(type, 3);
        bag.SetValue(Activator.CreateInstance(type, 3, 101, 60, skills, 303u), 0);
        bag.SetValue(Activator.CreateInstance(type, 2, 102, 60, skills, 0u), 1);
        bag.SetValue(Activator.CreateInstance(type, 1, 101, 60, skills, 101u), 2);
        var result = (ITuple)Pet("TeamCarryRunner").GetMethod("FromBag")!.Invoke(null, [bag])!;
        Require((int)result[1]! == 1, "FromBag missing count");
        Require(((IEnumerable)result[0]!).Cast<object>().Select(Identity)
            .SequenceEqual(new[] { (101, 101u), (101, 303u) }), "FromBag identities and order");
    }

    private async Task CheckRejections()
    {
        foreach (var (battle, canSend) in new[] { (true, true), (false, false) })
        {
            var (runner, link) = Fixture();
            link.InBattle = battle;
            link.CanSend = canSend;
            var error = await Call<string?>(runner, "StoreAllAsync");
            Require(!string.IsNullOrEmpty(error), "Blocked store error");
            if (battle)
                Require(error == (string?)runner.GetType().GetField("InBattleText")!.GetRawConstantValue(),
                    "Battle rejection text");
            AssertCarry(await Call<(int, string?)>(runner, "CarryAsync", Plans((101, 1u))), 0, true);
            AssertCarry(await Call<(int, string?)>(runner, "CarrySpeciesAsync", new[] { 101 }), 0, true);
            link.Verify();
        }

        var (emptyRunner, emptyLink) = Fixture();
        AssertCarry(await Call<(int, string?)>(emptyRunner, "CarryAsync", Plans()), 0, true);
        AssertCarry(await Call<(int, string?)>(emptyRunner, "CarrySpeciesAsync", Array.Empty<int>()), 0, true);
        emptyLink.Verify();
    }

    private async Task CheckCounts()
    {
        var (runner, link) = Fixture(BagStep(0), BagStep(6), BagStep(7),
            new Step(Bag, Pb, "00000000", [Bag], new byte[8]),
            new Step(Bag, Pb, "00000000", [Bag], null),
            new Step(Bag, Pb, "00000000", [Bag], null, false));
        foreach (var expected in new[] { 0, 6, -1, -1, -1, -1 })
            Require(await Call<int>(runner, "BagCountAsync") == expected, $"Bag count expected {expected}");
        link.Verify();
    }

    private async Task CheckStore()
    {
        var stored = new List<int>();
        var (runner, link) = Fixture(BagStep(3), StoreStep(2), StoreStep(0));
        runner.GetType().GetProperty("Stored")!.SetValue(runner, (Action<int>)stored.Add);
        Require(await Call<string?>(runner, "StoreAllAsync") is null, "Store completion");
        Require(stored.SequenceEqual(new[] { 2, 0, 0 }), "Store callbacks");
        link.Verify();

        var (stalled, stalledLink) = Fixture(BagStep(2), StoreStep(2));
        Require(!string.IsNullOrEmpty(await Call<string?>(stalled, "StoreAllAsync")), "Store stalled error");
        stalledLink.Verify();
    }

    private async Task CheckIndividuals()
    {
        var (runner, link) = Fixture(BagStep(1), StoreStep(0),
            CarryStep(101, 22), BagStep(1), CarryStep(101, 11), BagStep(1),
            CarryStep(103, 33, null), BagStep(2), DoneStep());
        var carried = ObserveCarried(runner);
        var result = await Call<(int, string?)>(runner, "CarryAsync", Plans((101, 22), (101, 11), (103, 33)));
        AssertCarry(result, 2, true);
        Require(result.Item2!.EndsWith("101", StringComparison.Ordinal), "Missing individual species");
        Require(carried.SequenceEqual(new[] { (101, 22u), (103, 33u) }), "Individual carry callbacks");
        link.Verify();

        var identities = Enumerable.Range(1, 7).Select(i => (104, (uint)i)).ToArray();
        var steps = new List<Step> { BagStep(0) };
        for (int i = 1; i <= 6; i++)
        {
            steps.Add(CarryStep(104, (uint)i));
            steps.Add(BagStep((byte)i));
        }
        steps.Add(DoneStep());
        var (fullRunner, fullLink) = Fixture(steps.ToArray());
        AssertCarry(await Call<(int, string?)>(fullRunner, "CarryAsync", Plans(identities)), 6, false);
        fullLink.Verify();
    }

    private async Task CheckSpecies()
    {
        var (runner, link) = Fixture(BagStep(0),
            new Step(Warehouse, 0, "00000000", [Warehouse], WarehouseBody(
                (101, 11, 11, 30), (101, 22, 23, 90), (102, 44, 44, 60))),
            CarryStep(101, 22), BagStep(0), CarryStep(101, 23), BagStep(1),
            CarryStep(101, 11), BagStep(2), CarryStep(102, 44), BagStep(3), DoneStep());
        var carried = ObserveCarried(runner);
        var result = await Call<(int, string?)>(runner, "CarrySpeciesAsync", new[] { 101, 101, 999, 102 });
        AssertCarry(result, 3, true);
        Require(result.Item2!.EndsWith("999", StringComparison.Ordinal), "Missing warehouse species");
        Require(carried.SequenceEqual(new[] { (101, 23u), (101, 11u), (102, 44u) }),
            "Species carry callbacks");
        link.Verify();
    }

    private Array Plans(params (int Id, uint Time)[] entries)
    {
        var type = Pet("TeamPlanPet");
        var result = Array.CreateInstance(type, entries.Length);
        for (int i = 0; i < entries.Length; i++)
            result.SetValue(Activator.CreateInstance(type, entries[i].Id, entries[i].Time, null), i);
        return result;
    }

    private static (int, uint) Identity(object pet) =>
        ((int)pet.GetType().GetProperty("Id")!.GetValue(pet)!,
         (uint)pet.GetType().GetProperty("CatchTime")!.GetValue(pet)!);

    private List<(int, uint)> ObserveCarried(object runner)
    {
        var result = new List<(int, uint)>();
        var property = runner.GetType().GetProperty("Carried")!;
        var parameter = System.Linq.Expressions.Expression.Parameter(Pet("TeamPlanPet"));
        Action<object> record = pet => result.Add(Identity(pet));
        var invoke = System.Linq.Expressions.Expression.Invoke(
            System.Linq.Expressions.Expression.Constant(record),
            System.Linq.Expressions.Expression.Convert(parameter, typeof(object)));
        property.SetValue(runner, System.Linq.Expressions.Expression.Lambda(
            property.PropertyType, invoke, parameter).Compile());
        return result;
    }

    private (object Runner, MemoryLink Link) Fixture(params Step[] steps)
    {
        var proxy = DispatchProxy.Create(Pet("ITeamLink"), typeof(MemoryLink));
        var link = (MemoryLink)proxy;
        link.Steps = new Queue<Step>(steps);
        var type = Pet("TeamCarryRunner");
        var runner = Activator.CreateInstance(type, proxy, null)!;
        type.GetProperty("GapMs")!.SetValue(runner, 0);
        return (runner, link);
    }

    private static async Task<T> Call<T>(object runner, string method, object? input = null)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        object?[] args = input is null ? [timeout.Token] : [input, timeout.Token];
        var task = (Task<T>)runner.GetType().GetMethod(method)!.Invoke(runner, args)!;
        return await task.WaitAsync(timeout.Token);
    }

    private static void AssertCarry((int Count, string? Error) result, int count, bool error)
    {
        Require(result.Count == count, $"Expected {count} carried, got {result.Count}");
        Require(error ? !string.IsNullOrEmpty(result.Error) : result.Error is null, "Carry error status");
    }

    internal static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static byte[] CountBody(byte count) => [0, 0, 0, 0, 0, 0, 0, 0, count];
    private static Step BagStep(byte count) => new(Bag, Pb, "00000000", [Bag], CountBody(count));
    private static Step StoreStep(byte count) => new(Store, Fz, "01", [Store], CountBody(count));
    private static Step CarryStep(int id, uint time) => CarryStep(id, time, []);
    private static Step CarryStep(int id, uint time, byte[]? reply) =>
        new(Carry, Pb, $"{id:X8}{time:X8}00", [Ack, Carry], reply);
    private static Step DoneStep() => new(Done, Pb, "", [], null);

    private static byte[] WarehouseBody(params (uint Id, uint Time1, uint Time2, byte Level)[] entries)
    {
        var body = new byte[14 + entries.Length * 16];
        BinaryPrimitives.WriteUInt16BigEndian(body.AsSpan(6), (ushort)entries.Length);
        for (int i = 0; i < entries.Length; i++)
        {
            var entry = entries[i];
            var row = body.AsSpan(14 + i * 16, 16);
            BinaryPrimitives.WriteUInt32BigEndian(row, entry.Id);
            BinaryPrimitives.WriteUInt32BigEndian(row[4..], entry.Time1);
            BinaryPrimitives.WriteUInt32BigEndian(row[8..], entry.Time2);
            row[12] = entry.Level;
        }
        return body;
    }
}

internal sealed record Step(uint Command, uint Serial, string Body, uint[] WaitFor, byte[]? Reply, bool Accept = true);

public class MemoryLink : DispatchProxy
{
    internal Queue<Step> Steps { get; set; } = new();
    internal bool InBattle { get; set; }
    internal bool CanSend { get; set; } = true;
    private TaskCompletionSource<byte[]?>? pending;

    internal void Verify() => Checks.Require(Steps.Count == 0 && pending is null, "Unconsumed link steps");

    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        switch (method!.Name)
        {
            case "get_InBattle": return InBattle;
            case "get_CanSend": return CanSend;
            case "WaitAsync":
                Checks.Require(pending is null && Steps.TryPeek(out _), "Unexpected wait");
                Checks.Require(((uint[])args![0]!).SequenceEqual(Steps.Peek().WaitFor)
                    && Steps.Peek().WaitFor.Length > 0, "Wait commands");
                pending = new(TaskCreationOptions.RunContinuationsAsynchronously);
                return pending.Task;
            case "Send":
                Checks.Require(Steps.TryDequeue(out var expected), "Unexpected link command");
                var step = expected!;
                Checks.Require((uint)args![0]! == step.Command, $"Expected command {step.Command}, got {args[0]}");
                Checks.Require((uint)args[2]! == step.Serial
                    && Convert.ToHexString((byte[])args[1]!) == step.Body, $"Payload for {step.Command}");
                Checks.Require((pending is null) == (step.WaitFor.Length == 0), "Wait must precede request");
                pending?.SetResult(step.Reply);
                pending = null;
                return step.Accept;
            default: throw new MissingMethodException(method.Name);
        }
    }
}

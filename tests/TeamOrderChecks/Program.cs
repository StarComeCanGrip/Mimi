using System.Reflection;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: TeamOrderChecks <path-to-Mimi.dll>");
    return 2;
}

try
{
    Assembly assembly = Assembly.LoadFrom(Path.GetFullPath(args[0]));
    var checks = new TeamOrderChecks(assembly);
    checks.CheckInvalidInputs();
    int permutations = checks.CheckPermutations();
    TeamPlanStoreChecks.Run(assembly);
    checks.CheckPlanSnapshot(assembly);
    Console.WriteLine($"TeamOrderChecks passed ({permutations} permutations and invalid inputs).");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex);
    return 1;
}

internal sealed class TeamOrderChecks
{
    private const string InvalidOrder = "背包已变化，请刷新后重试。";
    private const string UnconfirmedIdentity = "暂时无法确认每只宠物，请刷新背包后重试。";
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private readonly record struct PetIdentity(int Species, uint CatchTime);

    private static readonly PetIdentity[] Pets =
    [
        new(101, 1001), new(101, 1002), new(102, 1001), new(103, 1003),
        new(104, 1004), new(105, 1005), new(106, 1006)
    ];

    private readonly Type petType;
    private readonly ConstructorInfo petConstructor;
    private readonly Array emptySkills;
    private readonly MethodInfo create;
    private readonly PropertyInfo hasChanges;
    private readonly MethodInfo matches;
    private readonly MethodInfo tryAdvance;

    public TeamOrderChecks(Assembly assembly)
    {
        petType = assembly.GetType("MxClient.Core.Combat.TeamPet", throwOnError: true)!;
        Type skillType = assembly.GetType("MxClient.Core.Combat.TeamSkill", throwOnError: true)!;
        Type planType = assembly.GetType("MxClient.Core.Pet.TeamOrderPlan", throwOnError: true)!;
        Type petListType = typeof(IReadOnlyList<>).MakeGenericType(petType);
        Type intByRef = typeof(int).MakeByRefType();

        emptySkills = Array.CreateInstance(skillType, 0);
        petConstructor = petType.GetConstructor(
            [typeof(int), typeof(int), typeof(int), typeof(IReadOnlyList<>).MakeGenericType(skillType), typeof(uint)])
            ?? throw new MissingMethodException(petType.FullName, ".ctor");
        create = planType.GetMethod("Create", BindingFlags.Static | BindingFlags.NonPublic,
            null, [petListType, typeof(IReadOnlyList<int>), planType.MakeByRefType()], null)
            ?? throw new MissingMethodException(planType.FullName, "Create");
        hasChanges = planType.GetProperty("HasChanges", Instance)
            ?? throw new MissingMemberException(planType.FullName, "HasChanges");
        matches = planType.GetMethod("Matches", Instance, null, [petListType], null)
            ?? throw new MissingMethodException(planType.FullName, "Matches");
        tryAdvance = planType.GetMethod("TryAdvance", Instance, null, [intByRef, intByRef], null)
            ?? throw new MissingMethodException(planType.FullName, "TryAdvance");
    }

    public void CheckPlanSnapshot(Assembly assembly)
    {
        Type? snapshot = assembly.GetType("MxClient.Core.Pet.TeamPlanSnapshot");
        if (snapshot == null) return;
        const BindingFlags helpers = BindingFlags.Static | BindingFlags.NonPublic;
        var match = snapshot.GetMethod("Matches", helpers)!;
        var merge = snapshot.GetMethod("WithEquipment", helpers)!;
        Type entry = assembly.GetType("MxClient.Core.Pet.TeamPlanPet", true)!;
        Type equipment = assembly.GetType("MxClient.Core.Pet.PlanEquip", true)!;
        var equips = entry.GetProperty("Equips")!;
        Array saved = Array.CreateInstance(entry, 3);
        for (int index = 0; index < saved.Length; index++)
            saved.SetValue(Activator.CreateInstance(entry, Pets[index].Species, Pets[index].CatchTime, null), index);
        var bag = Snapshot([Pets[2], Pets[1], Pets[0]]);
        bool IsMatch(object plan, Array? current, uint expected = 41, uint actual = 41) =>
            (bool)match.Invoke(null, [expected, actual, plan, current])!;
        Require(IsMatch(saved, bag), "Slot order must take precedence over array order");
        Require(!IsMatch(saved, bag, 0, 0) && !IsMatch(saved, bag, 41, 42), "Account not confirmed");
        Require(!IsMatch(saved, null) && !IsMatch(saved, Snapshot(Pets[..2])), "Missing bag or pet");
        Require(!IsMatch(Array.CreateInstance(entry, 0), Snapshot([])), "Empty team");
        Require(!IsMatch(saved, Snapshot([Pets[2], Pets[0], Pets[1]])), "Slot swap");
        Require(!IsMatch(saved, Snapshot([Pets[2], Pets[1], Pets[0] with { CatchTime = 0 }])), "Unknown identity");
        Require(!IsMatch(saved, Snapshot([Pets[2], Pets[1], Pets[0] with { CatchTime = 9999 }])), "Different individual");
        Require(!IsMatch(saved, Snapshot([Pets[2], Pets[1], Pets[0] with { Species = 99 }])), "Different species");

        var listType = typeof(List<>).MakeGenericType(equipment);
        var mapType = typeof(Dictionary<,>).MakeGenericType(typeof((int, uint)), listType);
        var map = (System.Collections.IDictionary)Activator.CreateInstance(mapType)!;
        foreach (int index in new[] { 1, 0 })
        {
            var items = (System.Collections.IList)Activator.CreateInstance(listType)!;
            items.Add(Activator.CreateInstance(equipment, (uint)(50 + index), 0u));
            map.Add((Pets[index].Species, Pets[index].CatchTime), items);
        }
        var result = (System.Collections.IList)merge.Invoke(null, [saved, map])!;
        Require(IsMatch(result, bag), "Equipment must not affect identity");
        for (int index = 0; index < saved.Length; index++)
        {
            Require(equips.GetValue(saved.GetValue(index)) == null, "Original plan mutated");
            var items = (System.Collections.IList)equips.GetValue(result[index])!;
            Require(index == 2 ? items.Count == 0 : items.Count == 1 &&
                (uint)equipment.GetProperty("ServerId")!.GetValue(items[0])! == 50 + index, "Equipment assigned to wrong individual");
        }
        var form = assembly.GetType("MxClient.UI.GameForm", true)!;
        foreach (string name in new[] { "SaveTeamAsync", "RefreshTeamNowAsync", "RunTeamAsync" })
        {
            Require(form.GetMethod(name, Instance)?.ReturnType == typeof(Task), name + " must be awaitable");
            Require(form.GetNestedType(name + "StateMachine", BindingFlags.NonPublic) == null, name + " retained legacy state machine");
        }
        Console.WriteLine("TeamPlanSnapshot checks passed (account, slots, individuals, equipment and async entry points).");
    }

    public void CheckInvalidInputs()
    {
        CheckInvalid([], [], InvalidOrder, "empty team");
        CheckInvalid(Pets[..1], [0], InvalidOrder, "one pet");
        CheckInvalid(Pets, Enumerable.Range(0, Pets.Length).ToArray(), InvalidOrder, "seven pets");
        CheckInvalid(Pets[..2], [], InvalidOrder, "empty order");
        CheckInvalid(Pets[..2], [0], InvalidOrder, "short order");
        CheckInvalid(Pets[..2], [0, 1, 2], InvalidOrder, "long order");
        CheckInvalid(Pets[..2], [0, 0], InvalidOrder, "duplicate index");
        CheckInvalid(Pets[..2], [-1, 0], InvalidOrder, "negative index");
        CheckInvalid(Pets[..2], [0, 2], InvalidOrder, "index equal to count");
        CheckInvalid([Pets[0], Pets[1] with { CatchTime = 0 }], [0, 1],
            UnconfirmedIdentity, "zero catch time");
        CheckInvalid([Pets[0], Pets[0]], [1, 0], UnconfirmedIdentity, "duplicate identity");
        CheckInvalid([Pets[0], Pets[0]], [0, 0], InvalidOrder, "order error precedes identity error");
    }

    public int CheckPermutations()
    {
        int count = 0;
        for (int size = 2; size <= 6; size++)
        {
            PetIdentity[] displayed = Pets[..size];
            foreach (int[] order in Permutations(Enumerable.Range(0, size).ToArray(), 0))
            {
                CheckPermutation(displayed, order);
                count++;
            }
        }

        Require(count == 872, $"Expected 872 permutations, got {count}.");
        return count;
    }

    private void CheckInvalid(PetIdentity[] displayed, int[] order, string expected, string label)
    {
        object?[] arguments = [Snapshot(displayed), order, null];
        object? error = create.Invoke(null, arguments);
        Require(Equals(error, expected) && arguments[2] is null,
            $"{label}: expected '{expected}' and a null plan, got '{error}' and {arguments[2]?.GetType().Name ?? "null"}.");
    }

    private void CheckPermutation(PetIdentity[] displayed, int[] order)
    {
        string label = $"size {displayed.Length}, order [{string.Join(", ", order)}]";
        object?[] arguments = [Snapshot(displayed), order, null];
        object? error = create.Invoke(null, arguments);
        Require(error is null && arguments[2] is not null, $"{label}: Create failed: {error}");
        object plan = arguments[2]!;

        PetIdentity[] target = order.Select(index => displayed[index]).ToArray();
        PetIdentity[] current = (PetIdentity[])displayed.Clone();
        Require((bool)hasChanges.GetValue(plan)! == !current.SequenceEqual(target), $"{label}: HasChanges");
        Require(Matches(plan, current), $"{label}: initial snapshot");
        Require(!Matches(plan, current[..^1]), $"{label}: shorter snapshot");
        Require(!Matches(plan, [.. current, Pets[6]]), $"{label}: longer snapshot");
        Require(!Matches(plan, [current[0] with { Species = 999 }, .. current[1..]]),
            $"{label}: different species");
        Require(!Matches(plan, [current[0] with { CatchTime = 9999 }, .. current[1..]]),
            $"{label}: different catch time");
        Require(!Matches(plan, current.Reverse().ToArray()), $"{label}: reversed snapshot");

        object?[] swap = [0, 0];
        for (int to = 0; to < target.Length; to++)
        {
            if (current[to] == target[to])
                continue;

            int from = Array.IndexOf(current, target[to], to + 1);
            Require((bool)tryAdvance.Invoke(plan, swap)!, $"{label}: missing swap {from} -> {to}");
            Require((int)swap[0]! == from && (int)swap[1]! == to,
                $"{label}: expected swap {from} -> {to}, got {swap[0]} -> {swap[1]}");
            Require(!Matches(plan, current), $"{label}: accepted stale snapshot after {from} -> {to}");
            (current[from], current[to]) = (current[to], current[from]);
            Require(Matches(plan, current), $"{label}: rejected snapshot after {from} -> {to}");
            Require(Matches(plan, target) == current.SequenceEqual(target),
                $"{label}: incorrect target match after {from} -> {to}");
        }

        Require((bool)tryAdvance.Invoke(plan, swap)! == false, $"{label}: unexpected extra swap");
        Require((bool)tryAdvance.Invoke(plan, swap)! == false, $"{label}: completed plan advanced again");
        Require(Matches(plan, target), $"{label}: final snapshot");
    }

    private bool Matches(object plan, PetIdentity[] pets) =>
        (bool)matches.Invoke(plan, [Snapshot(pets)])!;

    private Array Snapshot(PetIdentity[] pets)
    {
        Array snapshot = Array.CreateInstance(petType, pets.Length);
        for (int index = 0; index < pets.Length; index++)
        {
            PetIdentity pet = pets[index];
            snapshot.SetValue(petConstructor.Invoke(
                [pets.Length - 1 - index, pet.Species, 1, emptySkills, pet.CatchTime]), index);
        }

        return snapshot;
    }

    private static IEnumerable<int[]> Permutations(int[] order, int index)
    {
        if (index == order.Length)
        {
            yield return (int[])order.Clone();
            yield break;
        }

        for (int next = index; next < order.Length; next++)
        {
            (order[index], order[next]) = (order[next], order[index]);
            foreach (int[] permutation in Permutations(order, index + 1))
                yield return permutation;
            (order[index], order[next]) = (order[next], order[index]);
        }
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}

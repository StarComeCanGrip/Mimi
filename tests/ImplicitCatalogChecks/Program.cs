using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

sealed partial class Program(Type catalog)
{
    const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic;

    static int Main(string[] args)
    {
        if (args.Length != 1 || !string.Equals(Path.GetFileName(args[0]), "Mimi.dll", StringComparison.OrdinalIgnoreCase)
            || !File.Exists(args[0]))
        {
            Console.Error.WriteLine("Usage: ImplicitCatalogChecks <Mimi.dll>");
            return 2;
        }

        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        Console.OutputEncoding = new UTF8Encoding(false);
        try
        {
            var assembly = Assembly.LoadFrom(Path.GetFullPath(args[0]));
            var checks = new Program(assembly.GetType("MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog", true)!);
            checks.CheckSkills();
            checks.CheckWindows();
            checks.CheckCasts();
            checks.CheckGuards();
            checks.CheckAttacks();
            Console.WriteLine("PASS ImplicitCatalogChecks");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    MethodInfo Query(string name, string? legacy = null) =>
        catalog.GetMethod(name, Members | BindingFlags.Static)
        ?? catalog.GetMethod(legacy ?? name, Members | BindingFlags.Static)
        ?? throw new MissingMethodException(catalog.FullName, name);

    static void Set(object target, string name, object? value) =>
        target.GetType().GetProperty(name)!.SetValue(target, value);

    static void Equal<TValue>(TValue expected, TValue actual, string label)
    {
        if (!EqualityComparer<TValue>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"{label}: expected {expected}, got {actual}");
    }

    static void Report(string label, StringBuilder rows, string baseline)
    {
        string digest = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rows.ToString())));
        Console.WriteLine($"{label} sha256={digest}");
        Equal(baseline, digest, label);
    }

    static IEnumerable<uint> Skills()
    {
        for (uint skill = 0; skill <= ushort.MaxValue; skill++)
            yield return skill;
        foreach (uint boundary in new uint[] { 65536, 65537, 0x7ffffffe, 0x7fffffff, 0x80000000,
                     0x80000001, 0xffff0000, uint.MaxValue - 1, uint.MaxValue })
            yield return boundary;
        foreach (uint prefix in new uint[] { 0x10000, 0x80000000, 0xffff0000 })
        foreach (uint skill in new uint[] { 44, 300, 1426, 1750, 2331, 2437, 3146, 3228, 3268, 3296, 3673, 3695, 3909 })
            yield return prefix | skill;
    }

    void CheckSkills()
    {
        var implicitOnly = Query("IsImplicitOnly", "pDuHDVWXI2a").CreateDelegate<Func<uint, bool>>();
        var continuous = Query("IsContinuousSkill", "jPcHDlID8rx").CreateDelegate<Func<uint, bool>>();
        var opening = Query("CountsOpeningPhase", "hGdHDWq3X9R").CreateDelegate<Func<uint, bool>>();
        var separate = Query("HasSeparateSettlement", "s9pHDv3JnwA").CreateDelegate<Func<uint, bool>>();
        var weakness = Query("GetWeaknessDuration").CreateDelegate<Func<uint, int>>();
        var duration = Query("GuardDuration", "WGBHDZiuZxy").CreateDelegate<Func<uint, int>>();
        var immunity = Query("ExpectedImmunity", "cDjHDUv3Zhx").CreateDelegate<Func<uint, ushort?>>();
        var induction = Query("IsInductionSkill", "aj1HDwRww10").CreateDelegate<Func<uint, bool>>();
        var paired = Query("IsPaired3146", "HLyHDQhpaKY").CreateDelegate<Func<uint, bool>>();
        var cycle = Query("IsCycle3228", "mGSHDNBe1WG").CreateDelegate<Func<uint, bool>>();
        var expiry = Query("HasTargetExpiry", "LZqHD2L9Lr4").CreateDelegate<Func<uint, bool>>();
        var mask = Query("HasGuardMask", "Gu5HDXOEXsO").CreateDelegate<Func<ushort, bool>>();
        var rows = new StringBuilder();
        int count = 0, maskMatches = 0;
        foreach (uint skill in Skills())
        {
            bool only = implicitOnly(skill), continues = continuous(skill), starts = opening(skill);
            bool split = separate(skill), induced = induction(skill), pair = paired(skill);
            bool cyclic = cycle(skill), expires = expiry(skill);
            ushort? expectedMask = immunity(skill);
            Equal(skill is 3296 or 3398 or 3448 or 3874, only, $"implicit {skill}");
            Equal(continues && skill is not (3268 or 3909), starts, $"opening {skill}");
            Equal(skill is 1400 or 1438 or 2398 or 2437 or 2591 or 2623 or 3198 or 3229 or 3791 or 3909 or 3911,
                split, $"separate {skill}");
            Equal(skill is 3695 or 3696 or 3698, induced, $"induction {skill}");
            Equal(skill is 3146 or 3147, pair, $"paired {skill}");
            Equal(skill == 3228, cyclic, $"cycle {skill}");
            Equal(skill is 2437 or 2623, expires, $"expiry {skill}");
            Equal<ushort?>(skill switch
            {
                2710 or 3240 => 0, 3044 or 3495 or 3497 => 515, 3489 or 3490 => 385,
                3598 => 48, 3673 => 5323, 3694 => 128, 3790 => 1600, 3807 => 264, 3810 => 4747, _ => null
            }, expectedMask, $"immunity {skill}");
            rows.Append($"{skill}:{only},{continues},{starts},{split},{induced},{pair},{cyclic},{expires},");
            rows.Append($"{weakness(skill)},{duration(skill)},{expectedMask?.ToString() ?? "null"}");
            if (skill <= ushort.MaxValue)
            {
                bool matched = mask((ushort)skill);
                Equal((skill & 5323) == 5323, matched, $"guard mask {skill}");
                if (matched) maskMatches++;
                rows.Append($",{matched}");
            }
            rows.Append('\n');
            count++;
        }
        Report($"skills={count} masks=65536 matches={maskMatches}", rows,
            "53FD945667905D6934039234C67C26128F0CC6544AFBD5A69B80DB6BCC53356C");
    }

    void CheckWindows()
    {
        var windows = Query("Windows");
        var windowType = windows.ReturnType.GetElementType()!;
        const BindingFlags instance = Members | BindingFlags.Instance;
        MethodInfo Getter(string name, string? legacy = null) =>
            windowType.GetProperty(name, instance)?.GetMethod
            ?? windowType.GetMethod(legacy ?? name, instance)
            ?? throw new MissingMemberException(windowType.FullName, name);
        MethodInfo[] fields = [Getter("Effect"), Getter("Turns", "BjduZR6jWPa"), Getter("Trigger", "K6buZ2HK8y7"),
            Getter("TargetBound", "MEUuZpasecd"), Getter("HealingReceipt", "jm1uZAAbV8u"), Getter("MissApplies", "T2HuZzXT2U6"),
            Getter("EmptyStart", "owLuUgstFs4"), Getter("GuardReceipt", "acAuUEp9k0n"), Getter("MinimumTurns", "iW8uUPHH6ek"),
            Getter("Kind"), Getter("TargetActionReceipt", "TouuUSQ3Rsl"), Getter("IncomingDamageReceipt", "BoXuUrt98D5"),
            Getter("UseGuardDuration", "HGfuU8a0beG")];
        var canSettle = windowType.GetMethod("CanSettleImplicitly", instance) ?? windowType.GetMethod("nItuUJrU9hc", instance)!;
        var rows = new StringBuilder();
        int nonempty = 0, multiple = 0, total = 0, eligible = 0;
        foreach (uint skill in Skills())
        {
            var results = (Array)windows.Invoke(null, [skill])!;
            rows.Append($"{skill}:{results.Length}\n");
            if (results.Length > 0) nonempty++;
            if (results.Length > 1) multiple++;
            if (skill == 1426) Equal(2, results.Length, "window count 1426");
            if (skill > ushort.MaxValue) Equal(0, results.Length, $"high windows {skill}");
            for (int index = 0; index < results.Length; index++)
            {
                var window = results.GetValue(index)!;
                var values = fields.Select(field => field.Invoke(window, null)).ToArray();
                if (skill == 1426)
                {
                    Equal(index == 0 ? "weakness" : "self-weakness", values[0], $"effect 1426/{index}");
                    Equal(3, values[1], $"turns 1426/{index}");
                }
                bool settles = (bool)canSettle.Invoke(window, null)!;
                rows.Append($"{index}:{string.Join('|', values)}|{settles}\n");
                total++;
                if (settles) eligible++;
            }
        }
        Report($"windows={total} skills={nonempty} multi={multiple} settle={eligible}", rows,
            "CB718CE8C8F478362D19F9DAEE56AB56974891A515E7B099CBB338C67C98B70D");
    }
}

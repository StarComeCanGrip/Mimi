using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.Loader;
using System.Text.Json;
using System.Text.Json.Nodes;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: DataDirectoryChecks <Mimi.dll>");
    return 2;
}

try
{
    string assemblyPath = Path.GetFullPath(args[0]);
    string assemblyDirectory = Path.GetDirectoryName(assemblyPath)!;
    AssemblyLoadContext.Default.Resolving += (context, name) =>
    {
        string candidate = Path.Combine(assemblyDirectory, name.Name + ".dll");
        return File.Exists(candidate) ? context.LoadFromAssemblyPath(candidate) : null;
    };
    var checks = new DirectoryChecks(AssemblyLoadContext.Default.LoadFromAssemblyPath(assemblyPath));
    DirectoryInfo root = Directory.CreateTempSubdirectory("mimi-directory-checks-");
    try
    {
        checks.Run(root.FullName);
    }
    finally
    {
        root.Delete(recursive: true);
    }
    Console.WriteLine("PASS DataDirectoryChecks");
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

sealed class DirectoryChecks(Assembly assembly)
{
    private const string DataNamespace = "MxClient.Core.Data.";
    private const string Skills = "spirit_skills.json";
    private const string SkillDescriptions = "skill_desc.json";
    private const string Unrelated = "nested/keep.txt";
    private const BindingFlags StaticMethods = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;

    public void Run(string root)
    {
        CheckValidation(NewDirectory(root, "validation"));
        CheckCounts(NewDirectory(root, "counts"));
        CheckSwitch(NewDirectory(root, "switch"));
        CheckRejected(NewDirectory(root, "cancel"), new CancellationToken(true));
        CheckRejected(NewDirectory(root, "invalid"), CancellationToken.None);
        CheckWriteFailure(NewDirectory(root, "write-failure"));
        CheckPromotion(NewDirectory(root, "no-next"), "None");
        CheckPromotion(NewDirectory(root, "broken-manifest"), "Rejected");
        CheckPromotion(NewDirectory(root, "next-schema"), "Blocked");
        CheckPromotion(NewDirectory(root, "current-schema"), "Blocked", blockCurrent: true);
        CheckPromotion(NewDirectory(root, "promote"), "Promoted");
        CheckPromotion(NewDirectory(root, "rollback"), "RolledBack");
        CheckPromotion(NewDirectory(root, "locked-first-install"), "RolledBack", firstInstall: true);
        CheckPromotion(NewDirectory(root, "broken-current"), "Promoted", brokenCurrent: true);
        CheckPromotion(NewDirectory(root, "weather-policy"), "Rejected", invalidWeather: true);
        CheckQuarantine(NewDirectory(root, "quarantine"));
    }

    private void CheckPromotion(string root, string outcome, bool blockCurrent = false,
        bool firstInstall = false, bool brokenCurrent = false, bool invalidWeather = false)
    {
        string current = firstInstall ? Path.Combine(root, "current") : SeedCurrent(root);
        string previous = Path.Combine(root, "prev");
        string next = Path.Combine(root, "next");
        Replace(previous, 99, CancellationToken.None);
        if (outcome != "None")
            Replace(next, 202, CancellationToken.None, weatherRows: invalidWeather ? 25 : 26);
        if (outcome == "Rejected" && !invalidWeather)
            File.WriteAllText(Path.Combine(next, "manifest.json"), "{");
        if (brokenCurrent)
            File.WriteAllText(Path.Combine(current, Skills), "{");
        if (invalidWeather)
            CheckCatalog(next, 202);
        if (outcome == "Blocked")
        {
            string path = Path.Combine(blockCurrent ? current : next, "manifest.json");
            var json = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
            json["schemaVersion"] = 999;
            File.WriteAllText(path, json.ToJsonString());
        }

        var original = firstInstall ? null : Snapshot(current);
        var oldPrevious = Snapshot(previous);
        var pending = Directory.Exists(next) ? Snapshot(next) : null;
        object store = CreateStore(root);
        object? result;
        if (outcome == "RolledBack")
        {
            using var locked = File.Open(Path.Combine(next, Skills), FileMode.Open, FileAccess.Read, FileShare.Read);
            result = InstanceCall(store, "PromoteIfReady");
        }
        else
        {
            result = InstanceCall(store, "PromoteIfReady");
        }
        string? actual = result?.GetType().GetProperty("Outcome")?.GetValue(result)?.ToString();
        string expected = firstInstall && store.GetType().GetMethod("PromotePendingDirectory",
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly) != null
            ? "Rejected" : outcome;
        Require(actual == expected, $"Expected promotion outcome {expected}, got {result}.");

        if (firstInstall)
        {
            CheckSnapshot(previous, oldPrevious);
            CheckSnapshot(next, pending!);
            CheckEntries(root, "prev", "next");
            Console.WriteLine("PASS PromoteIfReady locked-first-install");
            return;
        }

        switch (outcome)
        {
            case "Promoted":
                CheckCatalog(current, 202);
                CheckSnapshot(current, pending!);
                if (brokenCurrent)
                {
                    string quarantinedCurrent = Directory.EnumerateDirectories(root, "current.bad-*").Single();
                    CheckQuarantined(quarantinedCurrent, original!);
                    CheckSnapshot(previous, oldPrevious);
                    CheckEntries(root, "current", "prev", Path.GetFileName(quarantinedCurrent));
                }
                else
                {
                    CheckSnapshot(previous, original!);
                    CheckEntries(root, "current", "prev");
                }
                break;
            case "RolledBack":
                CheckSnapshot(current, original!);
                CheckSnapshot(next, pending!);
                CheckEntries(root, "current", "next");
                break;
            case "Rejected":
                string quarantine = Directory.EnumerateDirectories(root, "next.bad-*").Single();
                CheckQuarantined(quarantine, pending!);
                CheckSnapshot(current, original!);
                CheckSnapshot(previous, oldPrevious);
                CheckEntries(root, "current", "prev", Path.GetFileName(quarantine));
                break;
            default:
                CheckSnapshot(current, original!);
                CheckSnapshot(previous, oldPrevious);
                if (pending != null)
                    CheckSnapshot(next, pending);
                CheckEntries(root, pending == null ? ["current", "prev"] : ["current", "prev", "next"]);
                break;
        }
        Console.WriteLine($"PASS PromoteIfReady {Path.GetFileName(root)} ({outcome})");
    }

    private void CheckQuarantine(string root)
    {
        string current = SeedCurrent(root);
        var original = Snapshot(current);
        object store = CreateStore(root);
        const string reason = "synthetic quarantine reason";
        Require(InstanceCall(store, "QuarantineNext", reason) is null, "Absent next was quarantined.");
        CheckEntries(root, "current");
        string next = NewDirectory(root, "next");
        File.WriteAllText(Path.Combine(next, "payload.txt"), "synthetic pending file");
        var pending = Snapshot(next);
        string quarantine = (string?)InstanceCall(store, "QuarantineNext", reason)
            ?? throw new InvalidOperationException("Quarantine did not return a path.");
        Require(Path.GetDirectoryName(quarantine) == root &&
            Path.GetFileName(quarantine).StartsWith("next.bad-", StringComparison.Ordinal), "Unexpected quarantine path.");
        CheckQuarantined(quarantine, pending, reason);
        CheckSnapshot(current, original);
        CheckEntries(root, "current", Path.GetFileName(quarantine));
        Require(InstanceCall(store, "QuarantineNext", reason) is null, "Quarantine consumed next twice.");
        Console.WriteLine("PASS QuarantineNext");
    }

    private static void CheckQuarantined(string directory, Dictionary<string, byte[]> pending, string? reason = null)
    {
        var actual = Snapshot(directory);
        Require(actual.Remove("quarantine.txt", out byte[]? log), "Quarantine diagnostic is missing.");
        string message = System.Text.Encoding.UTF8.GetString(log!);
        Require(!string.IsNullOrWhiteSpace(message) && (reason == null || message.Contains(reason, StringComparison.Ordinal)),
            "Quarantine diagnostic did not record the reason.");
        CheckSnapshot(actual, pending);
    }

    private object CreateStore(string root) => Activator.CreateInstance(DataType("Update.DataStore"), root)!;

    private static object? InstanceCall(object instance, string name, params object?[] arguments) =>
        instance.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.Public)!.Invoke(instance, arguments);

    private void CheckValidation(string directory)
    {
        foreach (string method in new[] { "IsDataDirComplete", "ValidateJsonFiles", "ValidateCodexFiles" })
        {
            string file = method == "ValidateCodexFiles" ? SkillDescriptions : Skills;
            WriteJsonFixture(directory);
            CheckValidator(method, directory, true);
            File.Delete(Path.Combine(directory, file));
            CheckValidator(method, directory, false);
            File.WriteAllText(Path.Combine(directory, file), "");
            CheckValidator(method, directory, false);
            File.WriteAllText(Path.Combine(directory, file), file == Skills ? "{}" : "[]");
            CheckValidator(method, directory, method == "IsDataDirComplete");
        }
        WriteJsonFixture(directory);
        File.WriteAllText(Path.Combine(directory, SkillDescriptions), "[]");
        CheckValidator("ValidateJsonFiles", directory, false);
    }

    private void CheckCounts(string directory)
    {
        WriteJsonFixture(directory);
        const string repeatedIds = """[{"id":10},{"id":10},{"id":11}]""";
        File.WriteAllText(Path.Combine(directory, Skills), repeatedIds);
        File.WriteAllText(Path.Combine(directory, "spirits.json"), repeatedIds);
        object counts = StoreCall("TryCountsForDirectory", directory)
            ?? throw new InvalidOperationException("Counts missing without manifest.");
        foreach (var (property, expected) in new[]
        {
            ("Skills", 3), ("SkillIds", 2), ("Spirits", 3), ("SpiritIds", 2),
            ("Items", 1), ("Weathers", 1), ("SkillDesc", 1), ("Talents", 1)
        })
            Require(Equals(counts.GetType().GetProperty(property)!.GetValue(counts), expected), $"Wrong {property} count.");

        foreach (string invalid in new[] { "{", "{}" })
        {
            File.WriteAllText(Path.Combine(directory, Skills), invalid);
            Require(StoreCall("TryCountsForDirectory", directory) is null, "Invalid table produced counts.");
        }
        File.Delete(Path.Combine(directory, Skills));
        Require(StoreCall("TryCountsForDirectory", directory) is null, "Missing table produced counts.");
    }

    private void CheckSwitch(string root)
    {
        string current = SeedCurrent(root);
        var original = Snapshot(current);
        string backup = (string?)Replace(current, 202, CancellationToken.None)
            ?? throw new InvalidOperationException("Replacement did not return a backup.");
        Require(Path.GetDirectoryName(backup) == root &&
            Path.GetFileName(backup).StartsWith("current-backup-", StringComparison.Ordinal), "Unexpected backup path.");
        CheckSnapshot(backup, original);
        CheckCatalog(backup, 101);
        CheckCatalog(current, 202);
        Require(File.ReadAllBytes(Path.Combine(current, Unrelated)).SequenceEqual(original[Unrelated]),
            "Unrelated file changed.");
        CheckEntries(root, "current", Path.GetFileName(backup));
    }

    private void CheckRejected(string root, CancellationToken cancellation)
    {
        string current = SeedCurrent(root);
        var original = Snapshot(current);
        if (cancellation.IsCancellationRequested)
        {
            ExpectFailure<OperationCanceledException>(() => Replace(current, 202, cancellation));
        }
        else
        {
            ExpectFailure<InvalidDataException>(() => Replace(current, 202, cancellation, "invalid"));
        }
        CheckSnapshot(current, original);
        CheckEntries(root, "current");
    }

    private void CheckWriteFailure(string root)
    {
        string current = SeedCurrent(root);
        string collision = Path.Combine(current, "weathers.json");
        File.Delete(collision);
        Directory.CreateDirectory(collision);
        File.WriteAllText(Path.Combine(collision, "keep.txt"), "synthetic collision");
        var original = Snapshot(current);
        ExpectFailure<UnauthorizedAccessException>(() => Replace(current, 202, CancellationToken.None));
        CheckSnapshot(current, original);
        CheckEntries(root, "current");
    }

    private string SeedCurrent(string root)
    {
        string current = Path.Combine(root, "current");
        Require(Replace(current, 101, CancellationToken.None) is null, "First install created a backup.");
        CheckCatalog(current, 101);
        Directory.CreateDirectory(Path.Combine(current, "nested"));
        File.WriteAllText(Path.Combine(current, Unrelated), "synthetic unrelated file");
        CheckEntries(root, "current");
        return current;
    }

    private void CheckCatalog(string directory, uint expectedId)
    {
        Type manifestType = DataType("Update.DataManifest");
        object manifest = Invoke(manifestType.GetMethod("TryRead", [typeof(string)])!, [directory])
            ?? throw new InvalidOperationException("Written manifest could not be read.");
        object?[] verification = [directory, manifest, null];
        Require(StoreCall("VerifyDataDir", verification) is true, $"Written catalog failed validation: {verification[2]}");
        using JsonDocument skills = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory, Skills)));
        Require(skills.RootElement.GetArrayLength() == 1 &&
            skills.RootElement[0].GetProperty("id").GetUInt32() == expectedId, "Wrong skill after switch.");
    }

    private void CheckValidator(string method, string directory, bool expected)
    {
        object?[] arguments = [directory, null];
        Require(Equals(StoreCall(method, arguments), expected) &&
            (expected ? arguments[1] is null : arguments[1] is string { Length: > 0 }),
            $"{method} expected {expected}, diagnostic: {arguments[1]}");
    }

    private object? Replace(string directory, uint id, CancellationToken cancellation, string? hash = null, int weatherRows = 1)
    {
        object manifest = Create("Update.DataManifest",
            ("SourceVersion", $"synthetic-{id}"), ("SourceSha256", hash ?? new string('A', 64)));
        object tables = Invoke(DataType("CombatTables").GetConstructors(BindingFlags.Instance |
            BindingFlags.Public | BindingFlags.NonPublic).Single(),
        [
            Row("CombatSkillRow", ("Id", id), ("Name", $"skill-{id}"), ("Power", "10"), ("PpMax", 5)),
            Row("CombatSpiritRow", ("Id", id), ("Name", $"spirit-{id}"), ("Features", Array.Empty<int>()),
                ("Group", Array.Empty<int>())),
            Row("CombatItemRow", ("Id", id), ("Name", "item"), ("Type", 1), ("SubType", 1)),
            WeatherRows(id, weatherRows),
            Row("CodexSkillRow", ("Id", id), ("Name", "skill"), ("Description", "description")),
            Row("CodexTalentRow", ("Id", (int)id), ("Name", "talent"), ("Des", "description"))
        ])!;
        return StoreCall("ReplaceDirectory", directory, tables, manifest, cancellation);
    }

    private Array WeatherRows(uint firstId, int count)
    {
        Array rows = Array.CreateInstance(DataType("CombatWeatherRow"), count);
        for (int index = 0; index < count; index++)
            rows.SetValue(Create("CombatWeatherRow", ("Id", (int)firstId + index), ("Tooltip", "weather")), index);
        return rows;
    }

    private Type DataType(string name) => assembly.GetType(DataNamespace + name, throwOnError: true)!;

    private object Create(string name, params (string Property, object Value)[] properties)
    {
        Type type = DataType(name);
        object instance = Activator.CreateInstance(type)!;
        foreach (var (property, value) in properties)
            type.GetProperty(property)!.SetValue(instance, value);
        return instance;
    }

    private Array Row(string name, params (string Property, object Value)[] properties)
    {
        Array rows = Array.CreateInstance(DataType(name), 1);
        rows.SetValue(Create(name, properties), 0);
        return rows;
    }

    private object? StoreCall(string name, params object?[] arguments) =>
        Invoke(DataType("Update.DataStore").GetMethod(name, StaticMethods)
            ?? throw new MissingMethodException("DataStore", name), arguments);

    private static object? Invoke(MethodBase method, object?[] arguments)
    {
        try
        {
            return method is ConstructorInfo constructor
                ? constructor.Invoke(arguments)
                : method.Invoke(null, arguments);
        }
        catch (TargetInvocationException error) when (error.InnerException is not null)
        {
            ExceptionDispatchInfo.Throw(error.InnerException);
            throw;
        }
    }

    private static void WriteJsonFixture(string directory)
    {
        foreach (string name in new[] { Skills, "spirits.json", "items.json", "weathers.json" })
            File.WriteAllText(Path.Combine(directory, name), """[{"id":10}]""");
        foreach (string name in new[] { SkillDescriptions, "talents.json" })
            File.WriteAllText(Path.Combine(directory, name), """{"10":{}}""");
    }

    private static string NewDirectory(string root, string name) =>
        Directory.CreateDirectory(Path.Combine(root, name)).FullName;

    private static Dictionary<string, byte[]> Snapshot(string directory) =>
        Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories).ToDictionary(
            path => Path.GetRelativePath(directory, path).Replace('\\', '/'), File.ReadAllBytes);

    private static void CheckSnapshot(string directory, Dictionary<string, byte[]> expected) =>
        CheckSnapshot(Snapshot(directory), expected);

    private static void CheckSnapshot(Dictionary<string, byte[]> actual, Dictionary<string, byte[]> expected)
    {
        Require(actual.Count == expected.Count, "Snapshot file count changed.");
        foreach (var (relativePath, bytes) in expected)
            Require(actual.TryGetValue(relativePath, out byte[]? contents) && contents.SequenceEqual(bytes),
                $"Snapshot mismatch for {relativePath}.");
    }

    private static void CheckEntries(string root, params string[] expected)
    {
        var actual = Directory.EnumerateFileSystemEntries(root).Select(Path.GetFileName);
        Require(actual.ToHashSet(StringComparer.Ordinal).SetEquals(expected), "Unexpected backup or staging entry.");
    }

    private static void ExpectFailure<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }
        throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}

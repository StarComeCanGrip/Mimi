using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.Loader;
using System.Text.Json;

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
    }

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

    private object? Replace(string directory, uint id, CancellationToken cancellation, string? hash = null)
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
            Row("CombatWeatherRow", ("Id", (int)id), ("Tooltip", "weather")),
            Row("CodexSkillRow", ("Id", id), ("Name", "skill"), ("Description", "description")),
            Row("CodexTalentRow", ("Id", (int)id), ("Name", "talent"), ("Des", "description"))
        ])!;
        return StoreCall("ReplaceDirectory", directory, tables, manifest, cancellation);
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

    private static void CheckSnapshot(string directory, Dictionary<string, byte[]> expected)
    {
        var actual = Snapshot(directory);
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

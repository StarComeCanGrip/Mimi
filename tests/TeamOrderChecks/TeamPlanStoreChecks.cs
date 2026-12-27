using System.Reflection;
using System.Text.Json;

internal static class TeamPlanStoreChecks
{
    private const string LegacyJson = """
        {
          "阵容甲": [null, {"id":0,"catchTime":1}, {"id":8,"catchTime":4294967296},
            {"id":101,"catchTime":4294967295,"equips":[{"sid":0,"uid":1},
              {"sid":9}, {"sid":9,"uid":-1}, {"sid":9,"uid":4294967296},
              {"sid":4294967295,"uid":0}, {"sid":3,"uid":4294967295}]},
            {"id":102,"catchTime":2}, {"id":103,"catchTime":3,"equips":[]}],
          "ignored": {}, "empty": [], "second":[{"id":104,"catchTime":4}]
        }
        """;

    public static void Run(Assembly assembly)
    {
        Type type = assembly.GetType("MxClient.Core.Pet.TeamPlanStore", true)!;
        bool checkRollback = assembly.GetType("MxClient.Core.Pet.TeamPlanJson") is not null;
        string root = Directory.CreateTempSubdirectory("mimi-team-plan-").FullName;
        try
        {
            CheckPersistence(type, root);
            CheckWriteFailures(type, root, checkRollback);
            CheckLockedDestination(type, root, checkRollback);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
        Console.WriteLine(checkRollback
            ? "TeamPlanStore checks passed, including write rollback."
            : "TeamPlanStore checks passed. Write rollback skipped on baseline.");
    }

    private static void CheckPersistence(Type type, string root)
    {
        string path = (string)type.GetMethod("PathFor")!.Invoke(null, [root, "1001"])!;
        Require(path == Path.Combine(root, "users", "1001", "TeamConfig.json"), "account file path");
        Store store = new(type, path);
        Require(store.FilePath == path && !store.Load() && !File.Exists(path), "missing file");
        store.ExpectNames();
        store.Parse(LegacyJson);
        store.ExpectNames("阵容甲", "second");
        Require(store.Get("missing") is null && store.Get("Second") is null, "exact name lookup");
        using (JsonDocument document = JsonDocument.Parse(store.Json))
        {
            JsonElement pets = document.RootElement.GetProperty("阵容甲");
            Require(pets.EnumerateArray().Select(p => p.GetProperty("id").GetInt32())
                .SequenceEqual(new[] { 101, 102, 103 }), "pet filtering and order");
            Require(pets[0].GetProperty("catchTime").GetUInt32() == uint.MaxValue, "catch time limit");
            var equips = pets[0].GetProperty("equips").EnumerateArray()
                .Select(e => (e.GetProperty("sid").GetUInt32(), e.GetProperty("uid").GetUInt32()));
            Require(equips.SequenceEqual(new[] { (uint.MaxValue, 0u), (3u, uint.MaxValue) }),
                "equipment bounds and order");
            Require(!pets[1].TryGetProperty("equips", out _) &&
                !pets[2].TryGetProperty("equips", out _), "omit absent and empty equipment");
        }

        object equipped = store.Get("阵容甲")!;
        object other = store.Get("second")!;
        Require(!File.Exists(path), "Parse creates no file");
        Require(store.Save("  new  ", equipped) is null, "save new plan");
        store.ExpectNames("阵容甲", "second", "new");
        string before = store.Json;
        Require(File.ReadAllText(path) == before, "save writes current JSON");
        Require(store.Save("new", other) is not null, "duplicate save rejected");
        Require(store.Save(" ", other) is not null, "blank name rejected");
        Type petType = type.Assembly.GetType("MxClient.Core.Pet.TeamPlanPet", true)!;
        Require(store.Save("empty", Array.CreateInstance(petType, 0)) is not null, "empty team rejected");
        Require(store.Rename("new", "second") is not null, "duplicate rename rejected");
        Require(store.Rename("missing", "unused") is not null, "missing rename rejected");
        Require(store.Delete("missing") is not null, "missing delete rejected");
        Require(store.Rename("new", " new ") is null, "rename to same name");
        Require(store.Json == before && File.ReadAllText(path) == before, "invalid mutations preserve state");
        Require(store.Save("second", equipped, overwrite: true) is null, "overwrite");
        store.ExpectNames("阵容甲", "second", "new");
        Require(store.Rename("second", " renamed ") is null, "rename");
        store.ExpectNames("阵容甲", "renamed", "new");
        Require(store.Delete("阵容甲") is null, "delete");
        store.ExpectNames("renamed", "new");

        string source = Path.Combine(root, "legacy.json");
        File.WriteAllText(source, LegacyJson);
        Store reload = new(type, path);
        Require(!reload.Load(source) && reload.Json == store.Json, "local file wins over import");
        reload.ExpectNames("renamed", "new");
        using (JsonDocument document = JsonDocument.Parse(reload.Json))
        {
            JsonElement renamed = document.RootElement.GetProperty("renamed");
            Require(renamed.GetArrayLength() == 3 && renamed[0].GetProperty("equips").GetArrayLength() == 2,
                "overwrite and rename persist equipped pets");
        }

        string destination = Path.Combine(root, "other", "TeamConfig.json");
        Store imported = new(type, destination);
        Require(imported.Load(source), "import when local file is missing");
        imported.ExpectNames("阵容甲", "second");
        Require(File.ReadAllText(destination) == imported.Json && File.ReadAllText(source) == LegacyJson,
            "import persists destination and preserves source");
        Require(!imported.Load(source), "reloading local file returns false");
        File.WriteAllText(destination, """{"valid":[{"id":1,"catchTime":2}],"bad":[{"id":"bad","catchTime":3}]}""");
        Require(!imported.Load(source), "malformed local data returns false");
        imported.ExpectNames();
        File.Delete(destination);
        File.WriteAllText(source, "[]");
        Require(!imported.Load(source) && !File.Exists(destination), "empty import writes no file");
        imported.ExpectNames();
    }

    private static void CheckLockedDestination(Type type, string root, bool checkRollback)
    {
        string directory = Directory.CreateDirectory(Path.Combine(root, "locked")).FullName;
        string path = Path.Combine(directory, "TeamConfig.json");
        File.WriteAllText(path, LegacyJson);
        Store store = new(type, path);
        store.Load();
        string before = store.Json;
        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            Require(store.Delete("second") != null, "locked destination should reject replacement");
            Require(File.ReadAllText(path) == LegacyJson, "locked file content changed");
            Require(Directory.EnumerateFiles(directory).Single() == path, "staging file was not removed");
            if (checkRollback) Require(store.Json == before, "locked replacement mutated the in-memory plan");
        }
        if (!checkRollback) store.Load();
        Require(store.Delete("second") == null, "retry failed after unlock");
        store.Load();
        store.ExpectNames("阵容甲");
    }

    private static void CheckWriteFailures(Type type, string root, bool checkRollback)
    {
        string obstruction = Path.Combine(root, "blocked");
        File.WriteAllText(obstruction, "obstruction");
        Store store = new(type, Path.Combine(obstruction, "TeamConfig.json"));
        (string Name, Func<string?> Mutate)[] mutations =
        [
            ("save new", () => store.Save("new", store.Get("second")!)),
            ("overwrite", () => store.Save("阵容甲", store.Get("second")!, overwrite: true)),
            ("rename", () => store.Rename("阵容甲", "renamed")),
            ("delete", () => store.Delete("阵容甲"))
        ];
        foreach (var (name, mutate) in mutations)
        {
            store.Parse(LegacyJson);
            string before = store.Json;
            Require(!string.IsNullOrEmpty(mutate()), $"{name} reports blocked write");
            Require(File.ReadAllText(obstruction) == "obstruction" && !File.Exists(store.FilePath),
                $"{name} preserves the blocking file");
            if (checkRollback)
            {
                store.ExpectNames("阵容甲", "second");
                Require(store.Json == before, $"{name} preserves in-memory pets and equipment");
            }
        }
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException($"TeamPlanStore: {message}");
    }

    private sealed class Store(Type type, string path)
    {
        private readonly object instance = Activator.CreateInstance(type, path)!;

        public string FilePath => (string)type.GetProperty("FilePath")!.GetValue(instance)!;
        public string Json => (string)Call("ToJson")!;

        public void ExpectNames(params string[] expected)
        {
            var names = (IReadOnlyList<string>)type.GetProperty("Names")!.GetValue(instance)!;
            Require(names.SequenceEqual(expected),
                $"expected names [{string.Join(", ", expected)}], got [{string.Join(", ", names)}]");
        }

        public void Parse(string json) => Call("Parse", json);
        public bool Load(string? import = null) => (bool)Call("Load", import)!;
        public object? Get(string name) => Call("Get", name);
        public string? Save(string name, object pets, bool overwrite = false) =>
            (string?)Call("Save", name, pets, overwrite);
        public string? Rename(string from, string to) => (string?)Call("Rename", from, to);
        public string? Delete(string name) => (string?)Call("Delete", name);

        private object? Call(string method, params object?[] args) =>
            type.GetMethod(method)!.Invoke(instance, args);
    }
}

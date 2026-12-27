using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json.Nodes;

if (args.Length != 1 || !File.Exists(args[0]))
{
    Console.Error.WriteLine("Usage: AppConfigMigrationChecks <Mimi.dll>");
    return 2;
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
var assemblyPath = Path.GetFullPath(args[0]);
var scratch = Path.Combine(AppContext.BaseDirectory, "fixtures-" + Guid.NewGuid().ToString("N"));
var failures = 0;
try
{
    var resolver = new AssemblyDependencyResolver(assemblyPath);
    AssemblyLoadContext.Default.Resolving += (context, name) =>
        resolver.ResolveAssemblyToPath(name) is string path ? context.LoadFromAssemblyPath(path) : null;
    var type = AssemblyLoadContext.Default.LoadFromAssemblyPath(assemblyPath)
        .GetType("MxClient.Core.AppConfig", throwOnError: true)!;
    var load = type.GetMethod("Load", new[] { typeof(string), typeof(string) })!;
    var save = type.GetMethod("TrySave", new[] { typeof(string) })!;
    var config = Activator.CreateInstance(type)!;

    object? Get(object instance, string name) => type.GetProperty(name)!.GetValue(instance);
    void Set(object instance, string name, object value) => type.GetProperty(name)!.SetValue(instance, value);
    object Load(string file, string? seed = null) => load.Invoke(null, new object?[] { file, seed })!;
    bool Save(object instance, string file) => (bool)save.Invoke(instance, new object[] { file })!;
    void Check(string name, object? expected, object? actual)
    {
        var passed = Equals(expected, actual);
        if (!passed)
            failures++;
        Console.WriteLine($"{(passed ? "PASS" : "FAIL")} {name} actual={Format(actual)} expected={Format(expected)}");
    }

    Check("default.quality", 2, Get(config, "DefaultQuality"));
    Check("default.font", 10.5f, Get(config, "BroadcastFontPt"));
    Check("default.scale", 100, Get(config, "WindowScalePercent"));
    Check("default.auto-scale", true, Get(config, "UiAutoScale"));
    Check("default.speed", 1.00m, Get(config, "SpeedFactor"));
    Check("default.optional-mark", null, Get(config, "MarkControlStatus"));
    Check("default.preferences", 0, ((System.Collections.IDictionary)Get(config, "SkillPressurePreferences")!).Count);
    Set(config, "RecordBattles", false);
    Check("record-battles.setter", true, Get(config, "RecordBattles"));
    foreach (var scale in new[] { 75, 100, 125, 150, 175, 200, 0, 99, 201 })
    {
        Set(config, "WindowScalePercent", scale);
        Check($"scale.{scale}", scale is >= 75 and <= 200 && scale % 25 == 0 ? scale : 100,
            Get(config, "WindowScalePercent"));
    }

    Directory.CreateDirectory(scratch);
    var seed = Path.Combine(scratch, "legacy.json");
    var file = Path.Combine(scratch, "nested", "config.json");
    const string fixture = """
        {"lastUin":"fixture-outer","config":{"LastUin":"fixture-inner","defaultquality":3,
        "WindowScalePercent":123,"ConciseState":2,"LiveModeEnabled":true,"SpeedFactor":1.75,
        "UseMitm":true,"VipImitation":true,"OfflineMode":true,"ResPrefetch":false,
        "MisclickGuard":false,"TianjiChatEnabled":true,"TianjiChatDefaultApplied":true,
        "TianjiCounterDisplayOrder":["fixture"],"FoldToolbar":true,"ToolbarHidden":"\u4fee\u590d\u767d\u5c4f"}}
        """;
    File.WriteAllText(seed, fixture);
    var migrated = Load(file, seed);
    Check("seed.concise", 0, Get(migrated, "ConciseState"));
    Check("seed.live", false, Get(migrated, "LiveModeEnabled"));
    Check("seed.source-intact", true, File.ReadAllText(seed) == fixture);
    Check("legacy.outer-last-uin", "fixture-outer", Get(migrated, "LastUin"));
    Check("legacy.case-insensitive", 3, Get(migrated, "DefaultQuality"));
    Check("legacy.invalid-scale", 100, Get(migrated, "WindowScalePercent"));
    Check("legacy.counter-order", "fixture", ((List<string>)Get(migrated, "MimiCounterDisplayOrder")!).Single());
    Check("legacy.toolbar-fold", false, Get(migrated, "FoldToolbar"));
    Check("legacy.toolbar-hidden", "", Get(migrated, "ToolbarHidden"));
    Check("upgrade.speed", 1.00m, Get(migrated, "SpeedFactor"));
    foreach (var name in new[] { "PlaybackSpeedMigrated", "ProxyRetired", "VipDefaultApplied",
        "ResPrefetch", "ResPrefetchDefaultApplied", "MisclickGuard", "MisclickGuardDefaultApplied",
        "CompatModeHidden", "MimiChatOptInMigrated" })
        Check("upgrade." + name, true, Get(migrated, name));
    foreach (var name in new[] { "UseMitm", "VipImitation", "OfflineMode", "MimiChatEnabled" })
        Check("upgrade." + name, false, Get(migrated, name));

    var saved = JsonNode.Parse(File.ReadAllText(file))!;
    Check("save.envelope-last-uin", "fixture-outer", saved["lastUin"]!.GetValue<string>());
    Check("save.envelope-version", Get(migrated, "Version"), saved["version"]!.GetValue<string>());
    var payload = saved["config"]!.AsObject();
    Check("save.legacy-chat-key", false, payload["TianjiChatEnabled"]!.GetValue<bool>());
    Check("save.legacy-counter-key", "fixture", payload["TianjiCounterDisplayOrder"]![0]!.GetValue<string>());
    Check("save.ignored-property", false, payload.ContainsKey("UseCodexAdvice"));
    Set(migrated, "SpeedFactor", 1.25m);
    Set(migrated, "MimiChatEnabled", true);
    Check("save.overwrite", true, Save(migrated, file));
    var beforeReload = File.ReadAllText(file);
    var reloaded = Load(file, seed);
    Check("reload.speed-preserved", 1.25m, Get(reloaded, "SpeedFactor"));
    Check("reload.chat-preserved", true, Get(reloaded, "MimiChatEnabled"));
    Check("reload.file-stable", true, beforeReload == File.ReadAllText(file));

    const BindingFlags internalStatic = BindingFlags.Static | BindingFlags.NonPublic;
    var loadProfile = type.GetMethod("LoadProfile", internalStatic) ?? type.GetMethod("zlHyIqGo081", internalStatic)!;
    var windowDirectory = type.GetMethod("GetWindowDirectory", internalStatic) ?? type.GetMethod("WRryIWlI1Si", internalStatic)!;
    foreach (int slot in new[] { -1, 0, 1, 2, 10 })
    {
        string expected = slot > 1 ? Path.Combine("root", "windows", "slot-" + slot) : "root";
        Check("profile.slot." + slot, expected, windowDirectory.Invoke(null, new object[] { "root", slot }));
    }
    var secondary = Path.Combine(scratch, "secondary.json");
    var profile = JsonNode.Parse(beforeReload)!;
    var preferences = profile["config"]!;
    preferences["ConciseState"] = 2;
    preferences["LiveModeEnabled"] = true;
    preferences["SharedDataDefaultsHandled"] = new JsonArray(42);
    preferences["SharedDataAcceptances"] = new JsonObject { ["42"] = new JsonObject() };
    preferences["HuiyingAcceptances"] = new JsonObject { ["42"] = new JsonObject() };
    File.WriteAllText(seed, profile.ToJsonString());
    var copy = loadProfile.Invoke(null, new object[] { secondary, seed, true })!;
    Check("profile.identity", "", Get(copy, "LastUin"));
    Check("profile.concise", 2, Get(copy, "ConciseState"));
    Check("profile.live", true, Get(copy, "LiveModeEnabled"));
    Check("profile.speed", 1.25m, Get(copy, "SpeedFactor"));
    Check("profile.persisted", true, File.Exists(secondary));
    foreach (var name in new[] { "SharedDataDefaultsHandled", "SharedDataAcceptances", "HuiyingAcceptances" })
        Check("profile.clear." + name, 0, ((System.Collections.IEnumerable)Get(copy, name)!).Cast<object>().Count());
    Set(copy, "LastUin", "secondary-fixture");
    Check("profile.save", true, Save(copy, secondary));
    var reopened = loadProfile.Invoke(null, new object[] { secondary, seed, true })!;
    Check("profile.reopen", "secondary-fixture", Get(reopened, "LastUin"));
    Check("profile.original-intact", true, File.ReadAllText(seed) == profile.ToJsonString());

    foreach (var (name, content) in new (string, string?)[]
        { ("missing", null), ("malformed", "{"), ("wrong-type", "{\"config\":{\"DefaultQuality\":[]}}"), ("no-envelope", "{}") })
    {
        var input = Path.Combine(scratch, name + ".json");
        if (content is not null)
            File.WriteAllText(input, content);
        var recovered = Load(input, content is null ? null : seed);
        Check(name + ".default-quality", 2, Get(recovered, "DefaultQuality"));
        Check(name + ".repaired", true, JsonNode.Parse(File.ReadAllText(input))?["config"] is JsonObject);
    }

    var directoryTarget = Directory.CreateDirectory(Path.Combine(scratch, "directory-target")).FullName;
    Check("save.directory-target", false, Save(config, directoryTarget));
    Check("save.failure-temp-cleanup", 0, Directory.GetFiles(scratch, "*.tmp-*").Length);
    Check("load.unwritable-target", 2, Get(Load(directoryTarget), "DefaultQuality"));
}
catch (Exception ex)
{
    failures++;
    Console.WriteLine($"FAIL execution exception={ex.GetBaseException().GetType().FullName}");
}
finally
{
    if (Directory.Exists(scratch))
        Directory.Delete(scratch, recursive: true);
}

Console.WriteLine($"RESULT failures={failures}");
return failures == 0 ? 0 : 1;

static string Format(object? value) => value switch
{
    null => "null",
    string text => System.Text.Json.JsonSerializer.Serialize(text),
    _ => Convert.ToString(value, CultureInfo.InvariantCulture)!
};

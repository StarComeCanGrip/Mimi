using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

bool reload = args.Length == 2 && args[0] == "--reload";
if (args.Length != 1 && !reload)
{
    Console.Error.WriteLine("Usage: GameDataChecks [--reload] <Mimi.dll>");
    return 2;
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string dll = Path.GetFullPath(args[^1]);
DirectoryInfo? scratch = null;
try
{
    scratch = Directory.CreateTempSubdirectory("Mimi.GameDataChecks-");
    var context = new AssemblyLoadContext("Mimi.GameDataChecks");
    context.Resolving += (loadContext, name) =>
    {
        string dependency = Path.Combine(Path.GetDirectoryName(dll)!, name.Name + ".dll");
        return File.Exists(dependency) ? loadContext.LoadFromAssemblyPath(dependency) : null;
    };
    Assembly assembly = context.LoadFromAssemblyPath(dll);
    var checks = new GameDataChecks(assembly, scratch.FullName);
    object result = checks.Run(reload);
    Console.WriteLine(JsonSerializer.Serialize(result));
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine(exception);
    return 1;
}
finally
{
    scratch?.Delete(recursive: true);
}

sealed class GameDataChecks
{
    private const uint OverrideSkill = 4000000000;
    private const ushort OverrideTalent = 65000;
    private readonly Assembly assembly;
    private readonly Type gameData;
    private readonly Type codex;
    private readonly EventInfo changed;
    private readonly object store;
    private readonly string root;
    private int notifications;

    public GameDataChecks(Assembly assembly, string root)
    {
        this.assembly = assembly;
        this.root = root;
        gameData = assembly.GetType("MxClient.Core.GameData", throwOnError: true)!;
        codex = assembly.GetType("MxClient.Core.Combat.Codex", throwOnError: true)!;
        changed = gameData.GetEvent("Changed")!;
        Type storeType = assembly.GetType("MxClient.Core.Data.Update.DataStore", throwOnError: true)!;
        store = Activator.CreateInstance(storeType, Path.Combine(root, "store"))!;
        storeType.GetField("defaultStore", BindingFlags.NonPublic | BindingFlags.Static)?.SetValue(null, store);
    }

    public object Run(bool reload)
    {
        string broken = MakeDirectory("broken");
        string builtIn = MakeDirectory("built-in");
        string external = MakeDirectory("external");
        File.WriteAllText(Path.Combine(broken, "spirit_skills.json"), "[]");
        WriteOverrides(external);
        Action count = () => notifications++;
        changed.AddEventHandler(null, count);
        try
        {
            Require(!Read<bool>(gameData, "Ready") && Current is null, "initial state");
            Require(!Initialize(broken), "empty startup table is rejected");
            Require(!Read<bool>(gameData, "Ready") && Current is null && notifications == 1, "failed startup state");
            Require(Read<string>(gameData, "StatusText").Contains("broken", StringComparison.Ordinal), "startup failure diagnostic");

            Require(Initialize(builtIn), "retry with built-in tables");
            object builtInCatalog = CheckReady(builtIn, 2);
            uint skillId = EmbeddedId("skill_desc.json", uint.MaxValue);
            ushort talentId = (ushort)EmbeddedId("talents.json", ushort.MaxValue);
            Require(Skill(skillId) is not null && Talent(talentId) is not null, "built-in Codex lookups");
            Require(Skill(OverrideSkill) is null && Talent(OverrideTalent) is null, "unknown Codex lookups");
            int builtInSkillRows = Read<int>(builtInCatalog, "SkillRows");
            int builtInSpiritRows = Read<int>(builtInCatalog, "SpiritRows");
            Require(builtInSkillRows >= Read<int>(builtInCatalog, "SkillCount")
                && Read<int>(builtInCatalog, "SkillCount") > 0, "built-in skill counts");
            Require(builtInSpiritRows >= Read<int>(builtInCatalog, "SpiritCount")
                && Read<int>(builtInCatalog, "SpiritCount") > 0, "built-in spirit counts");

            object? builtInSkill = Skill(skillId);
            Require(Initialize(broken), "non-forced initialization uses cache");
            Require(ReferenceEquals(CheckReady(builtIn, 2), builtInCatalog)
                && ReferenceEquals(Skill(skillId), builtInSkill), "cache preserves catalog and Codex");

            Require(Initialize(external, force: true), "external tables load");
            object externalCatalog = CheckReady(external, 3);
            CheckOverrides(externalCatalog, builtInSpiritRows);

            const string note = "game-data-check-note";
            string baseShort = Read<string>(gameData, "BaseShort");
            string statusText = Read<string>(gameData, "StatusText");
            Invoke(gameData, "SetUpdateNote", note);
            Require(Read<string>(gameData, "UpdateNote") == note
                && Read<string>(gameData, "StatusShort").StartsWith(baseShort, StringComparison.Ordinal)
                && Read<string>(gameData, "StatusShort").EndsWith(note, StringComparison.Ordinal)
                && Read<string>(gameData, "StatusText") == statusText, "set update note");
            Require(ReferenceEquals(CheckReady(external, 4), externalCatalog), "note preserves catalog");
            Invoke(gameData, "SetUpdateNote", "  ");
            Require(Read<string?>(gameData, "UpdateNote") is null
                && Read<string>(gameData, "StatusShort") == baseShort, "clear update note");
            Require(ReferenceEquals(CheckReady(external, 5), externalCatalog), "clear note preserves catalog");

            if (reload)
                CheckReload(external, externalCatalog, builtInSpiritRows);

            return new { mode = reload ? "reload" : "default", builtInSkillRows, builtInSpiritRows, externalSkillRows = 2, externalSkillCount = 1, notifications };
        }
        finally
        {
            changed.RemoveEventHandler(null, count);
        }
    }

    private void CheckReload(string external, object previousCatalog, int spiritRows)
    {
        string candidate = MakeDirectory("reload");
        WriteOverrides(candidate, "candidate");
        string talentFile = Path.Combine(candidate, "talents.json");
        File.WriteAllText(talentFile, "{");
        object? previousSkill = Skill(OverrideSkill);
        object? previousTalent = Talent(OverrideTalent);
        int laterNotifications = 0;
        Action throwing = () => throw new InvalidOperationException("synthetic subscriber failure");
        Action later = () => laterNotifications++;
        changed.AddEventHandler(null, throwing);
        changed.AddEventHandler(null, later);
        try
        {
            Require(!Initialize(candidate, force: true), "malformed reload returns false");
            Require(Read<string>(gameData, "StatusText").Contains("talents.json", StringComparison.Ordinal),
                "reload identifies the broken table");
            Require(ReferenceEquals(CheckReady(external, 6), previousCatalog), "failed reload preserves current generation");
            Require(ReferenceEquals(Skill(OverrideSkill), previousSkill)
                && ReferenceEquals(Talent(OverrideTalent), previousTalent), "failed reload preserves Codex");
            Require(laterNotifications == 1, "throwing handler does not block failure notification");

            WriteOverrides(candidate, "candidate");
            Require(Initialize(candidate, force: true), "corrected reload succeeds");
            object nextCatalog = CheckReady(candidate, 7);
            Require(!ReferenceEquals(nextCatalog, previousCatalog), "corrected reload publishes new catalog");
            CheckOverrides(nextCatalog, spiritRows, "candidate");
            Require(laterNotifications == 2, "throwing handler does not block success notification");
        }
        finally
        {
            changed.RemoveEventHandler(null, later);
            changed.RemoveEventHandler(null, throwing);
        }
    }

    private void CheckOverrides(object catalog, int spiritRows, string label = "external")
    {
        Require(Read<int>(catalog, "SkillRows") == 2 && Read<int>(catalog, "SkillCount") == 1
            && Read<int>(catalog, "SpiritRows") == spiritRows, "override row and unique counts");
        Require(Read<string>(catalog.GetType().GetMethod("Skill")!.Invoke(catalog, [OverrideSkill])!, "Name") == label,
            "last duplicate skill row wins");
        Require(Read<int>(codex, "SkillCount") == 1 && Read<int>(codex, "TalentCount") == 1
            && Read<string>(Skill(OverrideSkill)!, "Desc") == label
            && Read<string>(Talent(OverrideTalent)!, "Des") == label, "external Codex tables win");
    }

    private static void WriteOverrides(string directory, string label = "external")
    {
        File.WriteAllText(Path.Combine(directory, "spirit_skills.json"),
            $$"""[{"id":{{OverrideSkill}},"name":"first"},{"id":{{OverrideSkill}},"name":"{{label}}"}]""");
        File.WriteAllText(Path.Combine(directory, "skill_desc.json"),
            $$"""{"{{OverrideSkill}}":{"name":"override skill","desc":"{{label}}" } }""");
        File.WriteAllText(Path.Combine(directory, "talents.json"),
            $$"""{"{{OverrideTalent}}":{"name":"override talent","des":"{{label}}" } }""");
    }

    private uint EmbeddedId(string file, uint maximum)
    {
        using Stream stream = assembly.GetManifestResourceStream("Mimi.DefaultData." + file)!;
        using JsonDocument document = JsonDocument.Parse(stream);
        return document.RootElement.EnumerateObject()
            .Select(entry => uint.TryParse(entry.Name, NumberStyles.None, CultureInfo.InvariantCulture, out uint id)
                && id <= maximum ? (uint?)id : null)
            .First(id => id.HasValue)!.Value;
    }

    private string MakeDirectory(string name) => Directory.CreateDirectory(Path.Combine(root, name)).FullName;
    private bool Initialize(string directory, bool force = false) => (bool)Invoke(gameData, "Initialize", directory, force, store)!;
    private object? Current => Read<object?>(gameData, "Current");
    private object? Skill(uint id) => Invoke(codex, "SkillDesc", id);
    private object? Talent(ushort id) => Invoke(codex, "TalentDesc", id);

    private object CheckReady(string directory, int expectedNotifications)
    {
        object? catalog = Current;
        Require(Read<bool>(gameData, "Ready") && catalog is not null, "ready catalog");
        Require(Read<string>(gameData, "SourceDir") == directory, "source directory");
        Require(notifications == expectedNotifications, $"Changed count is {expectedNotifications}");
        return catalog!;
    }

    private static object? Invoke(Type type, string name, params object?[] arguments) =>
        type.GetMethod(name)!.Invoke(null, arguments);

    private static TValue Read<TValue>(object target, string name) =>
        target is Type type
            ? (TValue)type.GetProperty(name)!.GetValue(null)!
            : (TValue)target.GetType().GetProperty(name)!.GetValue(target)!;

    private static void Require(bool condition, string check)
    {
        if (!condition)
            throw new InvalidOperationException("Check failed: " + check);
    }
}

using System.Buffers.Binary;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text;
using System.Text.Json;

if (args.Length != 1 || !Path.GetFileName(args[0]).Equals("Mimi.dll", StringComparison.OrdinalIgnoreCase))
{
    Console.Error.WriteLine("Usage: ReplayListingChecks <path to Mimi.dll>");
    return 2;
}

string dll = Path.GetFullPath(args[0]);
if (!File.Exists(dll))
{
    Console.Error.WriteLine("Mimi.dll was not found.");
    return 2;
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = new UTF8Encoding(false);
var temporary = Directory.CreateTempSubdirectory("Mimi-ReplayListing-");
string? oldTemp = Environment.GetEnvironmentVariable("TEMP");
string? oldTmp = Environment.GetEnvironmentVariable("TMP");
try
{
    Environment.SetEnvironmentVariable("TEMP", temporary.FullName);
    Environment.SetEnvironmentVariable("TMP", temporary.FullName);
    Check(Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.GetTempPath()))
        .Equals(temporary.FullName, StringComparison.OrdinalIgnoreCase), "diagnostic temp directory is isolated");
    Run(dll, temporary.FullName);
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
finally
{
    Environment.SetEnvironmentVariable("TEMP", oldTemp);
    Environment.SetEnvironmentVariable("TMP", oldTmp);
    temporary.Delete(recursive: true);
}

static void Run(string dll, string temporary)
{
    const uint current = 810001;
    const uint other = 810002;
    const string currentFolder = "accounts/810001";
    const string otherFolder = "accounts/810002";
    var stamp = new DateTime(2020, 2, 3, 12, 0, 0, DateTimeKind.Local);
    DateTime today = DateTime.Today;
    string day = today.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
    string root = Path.Combine(temporary, "library");
    var localFiles = new List<string>();
    for (int index = 0; index < 305; index++)
    {
        (int mode, int line) = index switch
        {
            304 => (17, 40),
            303 => (17, 41),
            302 => (1, 1),
            301 => (2, 1),
            300 => (4, 1),
            _ => (3, 1)
        };
        localFiles.Add(Write($"{currentFolder}/{day}/replay-{index:D3}.jsonl",
            Packet(current, "FixtureCurrent", (byte)mode, line), stamp.AddSeconds(index)));
    }
    string otherOwned = Write($"{otherFolder}/{day}/owned.jsonl", Packet(other, "FixtureOther", 17), stamp);
    string otherLegacy = Write($"{day}/other-legacy.jsonl", Packet(other, "FixtureOther", 3), stamp.AddSeconds(2));
    string legacy = Write($"{day}/legacy.jsonl", Packet(current, "FixtureCurrent", 3), stamp.AddSeconds(1));
    string migrated = Path.GetFullPath(Path.Combine(root, currentFolder, day, "legacy.jsonl"));
    string source = Path.Combine(temporary, "incoming.jsonl");
    File.WriteAllText(source, Packet(current, "FixtureImport", 4));

    var loader = new AssemblyLoadContext("ReplayListingChecks");
    loader.Resolving += (context, name) =>
    {
        string dependency = Path.Combine(Path.GetDirectoryName(dll)!, name.Name + ".dll");
        return File.Exists(dependency) ? context.LoadFromAssemblyPath(dependency) : null;
    };
    Assembly app = loader.LoadFromAssemblyPath(dll);
    const BindingFlags staticMethods = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
    var recorder = app.GetType("MxClient.Core.Diag.BattleRecorder", throwOnError: true)!;
    Check(recorder.GetProperty("CurrentPath", staticMethods)!.GetValue(null) is null, "no active recording");
    var form = app.GetType("MxClient.UI.GameForm", throwOnError: true)!;
    MethodInfo read = form.GetMethod("ReadReplayLibrary", staticMethods, null,
        [typeof(string), typeof(uint), typeof(uint), typeof(string)], null)!;
    var storage = app.GetType("MxClient.Core.Replay.Recovered.ReplayAccountStorage", throwOnError: true)!;
    MethodInfo import = storage.GetMethod("Import", staticMethods, null,
        [typeof(string), typeof(uint), typeof(string)], null)!;
    string imported = (string)import.Invoke(null, [root, other, source])!;
    Check(Relative(imported) == $"{otherFolder}/imported/incoming.jsonl" &&
        File.ReadAllText(imported) == File.ReadAllText(source), "import copies into selected account");
    File.SetLastWriteTime(imported, stamp.AddSeconds(3));

    var anonymous = Read(0, 0);
    Check(anonymous.Accounts.Length == 0 && anonymous.Rows.Count == 0 && anonymous.All.Length == 0, "signed-out listing");
    var selected = Read(current, other);
    Check(selected.Accounts.SequenceEqual([new(current, "FixtureCurrent"), new(other, "FixtureOther")]), "account order and own nickname");
    Check(selected.Rows.Select(row => row.Path).SequenceEqual([imported, otherLegacy, otherOwned]), "other account and import isolation");
    Check(selected.Rows[0].Label == "[系别] 20/02/03-12:00:03 导入", "import mode, timestamp and label");
    Check(File.Exists(legacy) && File.Exists(otherLegacy) && !File.Exists(migrated), "browsing a different account leaves legacy files in place");

    var defaultList = Read(current, current);
    var fullList = localFiles.Append(migrated).ToArray();
    var top = localFiles.AsEnumerable().Reverse().Take(300).ToArray();
    Check(defaultList.Rows.Select(row => row.Path).SequenceEqual(top), "default view is the newest 300 files");
    Check(defaultList.All.ToHashSet(StringComparer.Ordinal).SetEquals(fullList) &&
        defaultList.All.Length == fullList.Length, "complete file list includes hidden rows and migrated file");
    Check(File.Exists(migrated) && !File.Exists(legacy) && File.Exists(otherLegacy), "only current account's legacy file moves");
    Check(defaultList.Rows.Take(6).Select(row => row.Label.Split(']')[0] + "]")
        .SequenceEqual(["[天梯]", "[对战]", "[野怪]", "[野怪]", "[系别]", "[自由]"]), "mode names and line 40/41 boundary");
    Check(defaultList.Rows[0].Label == "[天梯] 20/02/03-12:05:04", "deterministic timestamp");

    var keep = Read(current, current, migrated.ToUpperInvariant());
    Check(keep.Rows.Select(row => row.Path).SequenceEqual(top.Append(migrated)), "case-insensitive keep beyond the limit");
    Check(keep.Rows[^1].Label == "[自由] 20/02/03-12:00:01", "legacy migration preserves display timestamp");
    var keepVisible = Read(current, current, top[0]);
    Check(keepVisible.Rows.SequenceEqual(defaultList.Rows), "keeping a visible file does not duplicate it");
    Check(DateTime.Today == today, "local date did not change during the fixture");

    Emit("signed-out", anonymous);
    Emit("other-account", selected);
    Emit("default-limit", defaultList);
    Emit("keep-hidden", keep);
    Emit("keep-visible", keepVisible);
    Print(new
    {
        name = "legacy-layout",
        files = Directory.EnumerateFiles(root, "*.jsonl", SearchOption.AllDirectories)
            .Select(Relative).Order(StringComparer.Ordinal).ToArray()
    });

    string Write(string relative, string contents, DateTime modified)
    {
        string file = Path.GetFullPath(Path.Combine(root, relative));
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, contents);
        File.SetLastWriteTime(file, modified);
        return file;
    }

    Listing Read(uint loggedIn, uint selectedAccount, string? keepPath = null)
    {
        var tuple = (ITuple)read.Invoke(null, [root, loggedIn, selectedAccount, keepPath])!;
        var accounts = ((Array)tuple[0]!).Cast<object>().Select(account =>
        {
            Type type = account.GetType();
            return new Account((uint)type.GetProperty("Id")!.GetValue(account)!,
                (string?)type.GetProperty("Nickname")!.GetValue(account));
        }).ToArray();
        return new Listing(accounts, (List<(string Label, string Path)>)tuple[1]!, (string[])tuple[2]!);
    }

    string Relative(string path)
    {
        string relative = Path.GetRelativePath(root, path);
        Check(!Path.IsPathRooted(relative) && relative != ".." &&
            !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal), "listing stays in fixture");
        return string.Join("/", relative.Split(Path.DirectorySeparatorChar)
            .Select(part => part == day ? "today" : part));
    }

    void Emit(string name, Listing listing) => Print(new
    {
        name,
        accounts = listing.Accounts,
        rows = listing.Rows.Select(row => new { label = row.Label, path = Relative(row.Path) }),
        all = listing.All.Select(Relative).Order(StringComparer.Ordinal)
    });
}

static string Packet(uint account, string nickname, byte mode, int line = 1)
{
    byte[] name = Encoding.ASCII.GetBytes(nickname);
    byte[] body = new byte[8 + 20 + name.Length + 20 + 168];
    body[6] = mode;
    body[7] = 1;
    body[8] = 3;
    BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(9), account);
    BinaryPrimitives.WriteUInt16BigEndian(body.AsSpan(13), (ushort)name.Length);
    name.CopyTo(body, 15);
    int rival = 28 + name.Length;
    body[rival] = 3;
    BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(rival + 1), 810099);
    return string.Concat(Enumerable.Repeat("{}\n", line - 1)) +
        JsonSerializer.Serialize(new { cmd = "0x0B0001", dir = "r", hex = Convert.ToHexString(body), uin = account, ts = 0 }) + "\n";
}

static void Check(bool condition, string assertion)
{
    if (!condition) throw new InvalidOperationException(assertion);
}

static void Print<T>(T observation)
{
    Console.Out.Write(JsonSerializer.Serialize(observation));
    Console.Out.Write('\n');
}

record Account(uint Id, string? Nickname);
record Listing(Account[] Accounts, List<(string Label, string Path)> Rows, string[] All);

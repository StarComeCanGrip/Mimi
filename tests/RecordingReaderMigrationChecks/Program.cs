using System.Buffers.Binary;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.ExceptionServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

internal sealed record AccessRule(string Name, string Kind);
internal sealed record MemberMap(Dictionary<string, string> Names, Dictionary<string, AccessRule> Access);
internal static class Program
{
    private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private const uint Self = 12345678, Rival = 23456789;
    private static Assembly app = null!;
    private static MemberMap map = null!;
    private static string temporary = "";
    private static int assertions;
    private static readonly List<object> results = new();
    private static readonly DateTime Written = new(2026, 11, 30, 4, 0, 0, DateTimeKind.Utc);
    private static Type Reader => T("MxClient.Core.Replay.Recovered.BattleRecordingReader");
    private static Type Migrator => T("MxClient.Core.Replay.Recovered.RecordingStorageMigrator");
    private static Type Storage => T("MxClient.Core.Replay.RecordingStorage");
    private static Type T(string name) => app.GetType(name, true)!;
    private static Type Nested(Type parent, string name) => parent.GetNestedType(name, All)!;
    private static MethodInfo Method(Type type, string name) => type.GetMethod(name, All)
        ?? type.GetMethods(All).Single(m => map.Names.GetValueOrDefault(m.Name) == name);
    private static object? Invoke(MethodInfo method, object? target, params object?[] args)
    {
        try { return method.Invoke(target, args); }
        catch (TargetInvocationException ex) { ExceptionDispatchInfo.Capture(ex.InnerException!).Throw(); throw; }
    }
    private static object? Call(Type type, string name, params object?[] args) => Invoke(Method(type, name), null, args);
    private static object? Get(object value, string name)
    {
        Type type = value.GetType();
        PropertyInfo? property = type.GetProperty(name, All) ?? type.GetProperties(All).SingleOrDefault(p => map.Names.GetValueOrDefault(p.Name) == name);
        if (property != null) return property.GetValue(value);
        FieldInfo? field = type.GetField(name, All) ?? type.GetFields(All).SingleOrDefault(f => map.Names.GetValueOrDefault(f.Name) == name);
        if (field != null) return field.GetValue(value);
        string old = map.Access.Single(p => p.Value.Name == name && p.Value.Kind == "get" && type.GetMethod(p.Key, All) != null).Key;
        return Invoke(type.GetMethod(old, All)!, value);
    }
    private static void Set(object value, string name, object? newValue)
    {
        Type type = value.GetType();
        PropertyInfo? property = type.GetProperty(name, All) ?? type.GetProperties(All).SingleOrDefault(p => map.Names.GetValueOrDefault(p.Name) == name);
        if (property != null) { property.SetValue(value, newValue); return; }
        string old = map.Access.Single(p => p.Value.Name == name && p.Value.Kind == "set" && type.GetMethod(p.Key, All) != null).Key;
        Invoke(type.GetMethod(old, All)!, value, newValue);
    }
    private static object New(Type type, params object?[] args) => Activator.CreateInstance(type, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, args, CultureInfo.InvariantCulture)!;
    private static string Normalize(string value) => value.Replace(temporary, "<root>", StringComparison.OrdinalIgnoreCase).Replace('\\', '/');
    private static object? Snap(object? value)
    {
        if (value == null || value.GetType().IsPrimitive || value is decimal) return value;
        if (value is string text) return Normalize(text);
        if (value is DateTime date) return date.ToString("O");
        if (value is DateTimeOffset offset) return offset.ToString("O");
        if (value is FileInfo file) return Normalize(file.FullName);
        if (value is byte[] bytes) return Convert.ToHexString(bytes);
        if (value is IEnumerable sequence) return sequence.Cast<object?>().Select(Snap).ToArray();
        string[]? fields = value.GetType().Name switch
        {
            "Match" => ["Path", "OpeningLine", "OpenedAt", "Account", "Opponent", "OpponentName", "Mode"],
            "Move" => ["Round", "Player", "Slot", "Kind", "Value", "Miss", "Critical", "StateSequence"],
            "Frame" => ["Account", "OffsetMs", "Hex"],
            "FileIndex" => ["Account", "Length", "Written", "Matches", "AllModes"],
            "MigrationResult" => ["Moved", "Deduplicated", "Skipped", "BytesFreed", "Canceled"],
            "Entry" => ["Source", "Folder", "LegacyDate"],
            "ReplayAccount" => ["Id", "Nickname"],
            _ => null
        };
        if (fields != null) return fields.ToDictionary(n => n, n => Snap(Get(value, n)));
        if (value.GetType() == Nested(Reader, "Detail"))
        {
            object? timeline = Get(value, "Timeline");
            return new { opening = Snap(Get(value, "Opening")), result = Get(value, "Result"), lastRound = Get(value, "LastRound"),
                moves = Snap(Get(value, "Moves")), flash = Snap(Get(value, "FlashReplay")),
                timeline = timeline == null ? null : new { points = Snap(Invoke(Method(timeline.GetType(), "doKyso18drI"), timeline)), valid = Invoke(Method(timeline.GetType(), "GLBysSmxYh1"), timeline) } };
        }
        var snapshot = new SortedDictionary<string, object?>();
        foreach (FieldInfo field in value.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance)) snapshot[field.Name] = Snap(field.GetValue(value));
        foreach (PropertyInfo property in value.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.GetIndexParameters().Length == 0)) snapshot[property.Name] = Snap(property.GetValue(value));
        return snapshot;
    }
    private static object? Observe(string name, Func<object?> action)
    {
        try { object? value = action(); results.Add(new { name, value = Snap(value), error = (string?)null }); return value; }
        catch (Exception ex)
        {
            if (ex is TypeInitializationException or MissingMethodException or NullReferenceException) throw;
            results.Add(new { name, value = (object?)null, error = ex.GetType().FullName }); return null;
        }
    }
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException("FAILED: " + name);
        assertions++;
    }
    private static void Throws<TException>(Action action, string name) where TException : Exception
    {
        try { action(); } catch (TException) { assertions++; return; }
        throw new InvalidOperationException("Expected " + typeof(TException).Name + ": " + name);
    }
    private static object[] Items(object? value) => ((IEnumerable)value!).Cast<object>().ToArray();
    private static string Write(string relative, string text)
    {
        string path = Path.GetFullPath(Path.Combine(temporary, relative));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!); File.WriteAllText(path, text, new UTF8Encoding(false)); File.SetLastWriteTimeUtc(path, Written); return path;
    }
    private static object Tree(string directory) => Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal)
        .Select(p => new { path = Normalize(p), hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))), written = File.GetLastWriteTimeUtc(p).ToString("O") }).ToArray();
    private static byte[] Start(uint self = Self, uint rival = Rival, byte mode = 17, string nickname = "Alice", bool pets = false)
    {
        using MemoryStream stream = new();
        void U16(ushort n) { Span<byte> bytes = stackalloc byte[2]; BinaryPrimitives.WriteUInt16BigEndian(bytes, n); stream.Write(bytes); }
        void U32(uint n) { Span<byte> bytes = stackalloc byte[4]; BinaryPrimitives.WriteUInt32BigEndian(bytes, n); stream.Write(bytes); }
        U32(0); U16(0); stream.WriteByte(mode); stream.WriteByte(1);
        foreach (var role in new[] { (self, nickname), (self ^ rival, "Bob") })
        {
            stream.WriteByte(3); U32(role.Item1); byte[] name = Encoding.ASCII.GetBytes(role.Item2); U16((ushort)name.Length); stream.Write(name);
            stream.WriteByte(1); U16(pets ? (ushort)1 : (ushort)0);
            if (pets)
            {
                U32(1001); stream.WriteByte(100); stream.WriteByte(1); U16(100); U16(100); U16(0); U16(1);
                U16(123); stream.WriteByte(10); stream.WriteByte(10); stream.Write(new byte[24]);
            }
            stream.Write(new byte[10]);
        }
        stream.Write(new byte[168]); return stream.ToArray();
    }
    private static byte[] Result(uint round = 1, byte finished = 0, uint attacker = Self, byte kind = 1, uint skill = 123, int trailing = 0)
    {
        byte[] body = new byte[105 + trailing]; BinaryPrimitives.WriteUInt32BigEndian(body, round); body[4] = 1;
        BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(5), attacker); body[9] = 3; body[10] = 1;
        BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(11), Rival); body[15] = 3; body[16] = 1; body[17] = kind;
        BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(18), skill); body[26] = 1; body[27] = 1;
        body[46] = 3; body[48] = finished; return body;
    }
    private static byte[] Replacement(int trailing = 0)
    {
        byte[] bytes = new byte[10 + trailing]; BinaryPrimitives.WriteUInt32BigEndian(bytes, Self); bytes[4] = 3; bytes[5] = 1; bytes[6] = 1; bytes[7] = 1; return bytes;
    }
    private static string Row(string command, byte[] body, uint account = Self, int offset = 0) => JsonSerializer.Serialize(new { cmd = command, dir = "r", hex = Convert.ToHexString(body), uin = account, ts = offset });
    private static string Opening(uint account = Self, byte mode = 17, bool pets = false) => Row("0x0B0001", Start(account, mode: mode, pets: pets), account);
    private static object Match(string path, int line = 1, uint account = Self, uint rival = Rival, byte mode = 17) => New(Nested(Reader, "Match"), path, line, null, account, rival, "Bob", mode);

    [STAThread]
    private static void Main(string[] args)
    {
        if (args[0] == "--debug-symbols")
        {
            CheckDebugSymbols(args[1], args[2], args[3], args[4]);
            return;
        }
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string output = Path.GetFullPath(args[0]); map = JsonSerializer.Deserialize<MemberMap>(File.ReadAllText(args[2]))!;
        AssemblyLoadContext.Default.Resolving += (_, name) => File.Exists(Path.Combine(output, name.Name + ".dll")) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(output, name.Name + ".dll")) : null;
        app = Assembly.LoadFrom(Path.Combine(output, "Mimi.dll"));
        temporary = Path.Combine(Path.GetTempPath(), "Mimi-ReaderMigration-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(temporary);
        try
        {
            CheckRecords(); CheckParsing(); CheckLists(); CheckDetails(); CheckMigration(); CheckFileBoundaries();
            File.WriteAllText(args[1], JsonSerializer.Serialize(new { observations = results.Count, assertions, results }, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine($"Passed {results.Count} reader/migration observations and {assertions} assertions.");
        }
        catch (Exception ex)
        {
            File.WriteAllText(args[1] + ".failed.json", JsonSerializer.Serialize(new { error = ex.ToString(), recent = results.TakeLast(6) }, new JsonSerializerOptions { WriteIndented = true }));
            Console.Error.WriteLine(ex); Environment.ExitCode = 1;
        }
        finally { Directory.Delete(temporary, true); }
    }

    private static void CheckDebugSymbols(string output, string sourceRoot, string reviewedFiles, string report)
    {
        using FileStream assembly = File.OpenRead(Path.Combine(output, "Mimi.dll"));
        using var pe = new PEReader(assembly);
        CodeViewDebugDirectoryData codeView = pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e => e.Type == DebugDirectoryEntryType.CodeView));
        using FileStream symbols = File.OpenRead(Path.Combine(output, "Mimi.pdb"));
        using MetadataReaderProvider provider = MetadataReaderProvider.FromPortablePdbStream(symbols);
        MetadataReader metadata = provider.GetMetadataReader();
        Check(new Guid(metadata.DebugMetadataHeader!.Id.AsSpan(0, 16)) == codeView.Guid, "PDB matches assembly identity");
        using JsonDocument reviewed = JsonDocument.Parse(File.ReadAllText(reviewedFiles));
        var documents = new List<object>();
        foreach (JsonElement item in reviewed.RootElement.EnumerateArray())
        {
            string path = Path.GetFullPath(Path.Combine(sourceRoot, item.GetProperty("file").GetString()!));
            DocumentHandle handle = metadata.Documents.Single(h => string.Equals(metadata.GetString(metadata.GetDocument(h).Name), path, StringComparison.OrdinalIgnoreCase));
            Document document = metadata.GetDocument(handle);
            Guid algorithm = metadata.GetGuid(document.HashAlgorithm);
            Check(algorithm == new Guid("8829d00f-11b8-4213-878b-770e8597ac16"), "PDB document uses SHA256");
            Check(metadata.GetBlobBytes(document.Hash).SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))), "PDB source checksum:" + path);
            int points = 0;
            foreach (MethodDebugInformationHandle method in metadata.MethodDebugInformation)
            {
                MethodDebugInformation information = metadata.GetMethodDebugInformation(method);
                foreach (SequencePoint point in information.GetSequencePoints())
                    if (!point.IsHidden && (point.Document.IsNil ? information.Document : point.Document) == handle) points++;
            }
            Check(points > 0, "debugger source locations:" + path);
            documents.Add(new { file = item.GetProperty("file").GetString(), sequencePoints = points, checksumMatched = true });
        }
        File.WriteAllText(report, JsonSerializer.Serialize(new { passed = true, assertions, documents }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Verified assembly/PDB identity and source checksums/sequence points for {documents.Count} files.");
    }

    private static void CheckRecords()
    {
        object opening = Call(T("MxClient.Core.Combat.CombatCodec"), "DecodeStartResponse", Start())!;
        Array moves = Array.CreateInstance(Nested(Reader, "Move"), 0), matches = Array.CreateInstance(Nested(Reader, "Match"), 0);
        foreach (var spec in new[]
        {
            (Nested(Reader, "Match"), new object?[] { "a.jsonl", 5, new DateTimeOffset(Written), Self, Rival, "Bob", (byte)17 }, new[] { "Path", "OpeningLine", "OpenedAt", "Account", "Opponent", "OpponentName", "Mode" }),
            (Nested(Reader, "Detail"), new object?[] { opening, (byte?)1, (uint?)3, moves, null, null }, new[] { "Opening", "Result", "LastRound", "Moves", "Timeline", "FlashReplay" }),
            (Nested(Reader, "Move"), new object?[] { 2u, Self, (byte)1, (byte)5, 123u, true, false, (int?)4 }, new[] { "Round", "Player", "Slot", "Kind", "Value", "Miss", "Critical", "StateSequence" }),
            (Nested(Reader, "Frame"), new object?[] { Self, (int?)100, "00AB" }, new[] { "Account", "OffsetMs", "Hex" }),
            (Nested(Reader, "FileIndex"), new object?[] { Self, 4L, Written, matches, true }, new[] { "Account", "Length", "Written", "Matches", "AllModes" }),
            (Nested(Migrator, "Entry"), new object?[] { new FileInfo(Path.Combine(temporary, "record.jsonl")), "20261130", true }, new[] { "Source", "Folder", "LegacyDate" })
        })
        {
            object value = New(spec.Item1, spec.Item2), equal = New(spec.Item1, spec.Item2);
            Check(value.Equals(equal) && value.GetHashCode() == equal.GetHashCode(), "record equality:" + spec.Item1.Name);
            Check(!object.Equals(value, null) && !value.Equals(new object()), "record unrelated:" + spec.Item1.Name);
            Observe("record-text:" + spec.Item1.Name, () => value!.ToString());
            Observe("record-value:" + spec.Item1.Name, () => value);
            MethodInfo deconstruct = spec.Item1.GetMethods(All).Single(m => m.GetParameters().Length == spec.Item3.Length && m.GetParameters().All(p => p.IsOut));
            object?[] outputs = new object?[spec.Item3.Length]; Invoke(deconstruct, value, outputs);
            for (int i = 0; i < outputs.Length; i++) Check(Equals(outputs[i], spec.Item2[i]), "deconstruct:" + spec.Item1.Name + i);
            for (int i = 0; i < spec.Item3.Length; i++)
            {
                object? old = spec.Item2[i];
                object? replacement = old switch { uint n => n + 1, int n => n + 1, byte n => (byte)(n + 1), long n => n + 1, bool n => !n, string n => n + "x", DateTime n => n.AddSeconds(1), DateTimeOffset n => n.AddSeconds(1), _ => null };
                if (Equals(old, replacement)) continue;
                object changed = New(spec.Item1, spec.Item2); Set(changed, spec.Item3[i], replacement);
                Check(!value!.Equals(changed), "record includes field:" + spec.Item1.Name + spec.Item3[i]);
                Observe("record-changed:" + spec.Item1.Name + spec.Item3[i], () => changed);
            }
        }
    }

    private static void CheckParsing()
    {
        foreach (string line in new[] { "", "invalid", "[]", "null", "{}", "{\"cmd\":\"0x0B0001\"}", Opening(), Opening().ToLowerInvariant() })
            Observe("parse:" + line, () => Call(Reader, "ReadFrame", line, "0x0B0001"));
        foreach (object? uin in new object?[] { null, -1, 0, Self, uint.MaxValue, 4294967296L, "123", true, 1.5 })
            foreach (object? ts in new object?[] { null, -1, 0, int.MinValue, int.MaxValue, 2147483648L, "1", true })
                Observe("frame-fields", () => Call(Reader, "ReadFrame", JsonSerializer.Serialize(new { cmd = "0x0B0001", dir = "r", hex = "AB", uin, ts }), "0x0B0001"));
        foreach (string? line in new string?[] { null, "", "{}", "[]", "broken", "{\"t\":\"META\",\"at\":\"2026-11-30T12:00:00+08:00\"}", "{\"t\":\"meta\",\"at\":3}", "{\"t\":\"meta\",\"at\":\"no\"}" })
            Observe("meta", () => Call(Reader, "ReadStartedAt", line));
        foreach (DateTimeOffset? start in new DateTimeOffset?[] { null, DateTimeOffset.MinValue, DateTimeOffset.MaxValue, new(Written) })
            foreach (int? delta in new int?[] { null, int.MinValue, -1, 0, 1, int.MaxValue })
                Observe("timestamp", () => Call(Reader, "OpenedAt", start, delta));
        string good = Opening();
        foreach (string text in new[] { "", "invalid\n", good, good + "\n" + good, good + "\n" + Opening(Rival), good + "\n" + Row("0x0B0001", [0]), Row("0x0B0001", Start(), Rival), Row("0x0B0001", Start(nickname: " New Name ")), Row("0x0B0001", Start(nickname: "bad\tname")), Opening(0) })
        {
            Observe("account", () => Call(Reader, "ReadAccount", new StringReader(text), CancellationToken.None));
            Observe("account-canceled", () => Call(Reader, "ReadAccount", new StringReader(text), new CancellationToken(true)));
        }
        object account = Call(Reader, "ReadAccount", new StringReader(good), CancellationToken.None)!;
        Check(Equals(Get(account, "Id"), Self) && Equals(Get(account, "Nickname"), "Alice"), "account body is actually decoded");
    }

    private static void CheckLists()
    {
        string root = Path.Combine(temporary, "lists"); Directory.CreateDirectory(root);
        string valid = Write("lists/accounts/" + Self + "/20261130/a.jsonl", "{\"t\":\"meta\",\"at\":\"2026-11-30T04:00:00Z\"}\n" + Opening() + "\n" + Opening());
        string active = Write("lists/20261130/active.jsonl", Opening());
        Write("lists/accounts/" + Self + "/imported/ignored.jsonl", Opening());
        Write("lists/20260230/ignored.jsonl", Opening());
        Write("lists/20261130/foreign.jsonl", Opening(Rival));
        for (int i = 0; i < 256; i++) Write($"lists/20261130/mode{i:D3}.jsonl", Opening(mode: (byte)i));
        object cache = New(typeof(Dictionary<,>).MakeGenericType(typeof(string), Nested(Reader, "FileIndex")));
        foreach (uint account in new[] { 0u, Self, Rival })
            foreach (bool all in new[] { false, true })
            {
                object[] found = Items(Observe("matches:" + account + ":" + all, () => Call(Reader, "ReadMatches", root, active, account, CancellationToken.None, cache, all)));
                if (account == Self) Check(found.Length == (all ? 6 : 3), "mode filters and imported exclusion");
                Observe("matches-cached", () => Call(Reader, "ReadMatches", root, active, account, CancellationToken.None, cache, all));
            }
        Observe("match-cache", () => ((IDictionary)cache).Keys.Cast<string>().Order().Select(k => new { key = Normalize(k), value = Snap(((IDictionary)cache)[k]) }).ToArray());
        Write("lists/accounts/" + Self + "/20261130/a.jsonl", Opening());
        Observe("length-invalidates-cache", () => Call(Reader, "ReadMatches", root, active, Self, CancellationToken.None, cache, false));
        File.SetLastWriteTimeUtc(valid, Written.AddSeconds(1));
        Observe("time-invalidates-cache", () => Call(Reader, "ReadMatches", root, active, Self, CancellationToken.None, cache, false));
        using (var locked = new FileStream(valid, FileMode.Open, FileAccess.Read, FileShare.None))
            Observe("locked-file", () => Call(Reader, "ReadMatches", root, active, Self, CancellationToken.None, null, false));
        Throws<OperationCanceledException>(() => Call(Reader, "ReadMatches", root, null, Self, new CancellationToken(true), null, false), "list cancellation");
        Check(Items(Call(Reader, "ReadMatches", root + "-missing", null, Self, new CancellationToken(true), null, false)).Length == 0, "missing root returns before cancellation");
    }

    private static void CheckDetails()
    {
        string start = Opening(pets: true), round = Row("0x0B0004", Result()), finish = Row("0x0B0004", Result(2, 1));
        var cases = new Dictionary<string, string>
        {
            ["empty"] = "", ["invalid"] = "bad", ["opening-only"] = start, ["complete"] = start + "\n" + round + "\n" + finish,
            ["duplicate"] = start + "\n" + round + "\n" + round.ToLowerInvariant() + "\n" + finish,
            ["out-of-order"] = start + "\n" + Row("0x0B0004", Result(4)) + "\n" + round + "\n" + Row("0x0B0004", Result(5, 1)),
            ["foreign-result"] = start + "\n" + Row("0x0B0004", Result(1, 1), Rival),
            ["next-match"] = start + "\n" + round + "\n" + Opening(Rival) + "\n" + finish,
            ["broken-result"] = start + "\n" + Row("0x0B0004", [1]) + "\n" + finish,
            ["hex-error"] = start + "\n" + "{\"cmd\":\"0x0B0004\",\"dir\":\"r\",\"hex\":\"ZZ\"}\n" + finish,
            ["replacement"] = start + "\n" + Row("0x0B0007", Replacement()) + "\n" + finish,
            ["replacement-tail"] = start + "\n" + Row("0x0B0007", Replacement(1)) + "\n" + finish,
            ["replacement-broken"] = start + "\n" + Row("0x0B0007", [1]) + "\n" + finish,
            ["result-tail"] = start + "\n" + Row("0x0B0004", Result(1, 1, trailing: 1)),
            ["foreign-attacker"] = start + "\n" + Row("0x0B0004", Result(1, 1, attacker: 42)),
            ["too-many-frames"] = start + "\n" + string.Join("\n", Enumerable.Repeat(Row("0x0B0007", Replacement()), 1024)) + "\n" + finish
        };
        foreach (var (name, content) in cases)
        {
            string path = Write("details/" + name + ".jsonl", content);
            foreach (bool flash in new[] { false, true })
            {
                object? detail = Observe("detail:" + name + ":" + flash, () => Call(Reader, "ReadDetail", Match(path), CancellationToken.None, flash));
                if (name is "complete" or "duplicate")
                {
                    Check(detail != null && Equals(Get(detail, "Result"), (byte)1), "completed match decoded");
                    Check(Items(Get(detail!, "Moves")).Length == 2, "moves and duplicate filtering");
                    Check((Get(detail!, "FlashReplay") != null) == flash, "valid flash replay available");
                }
                if (name is "broken-result" or "replacement-tail" or "replacement-broken" or "result-tail" or "too-many-frames")
                    Check(detail != null && Get(detail, "FlashReplay") == null, "invalid flash excluded:" + name);
            }
        }
        string file = Write("details/line.jsonl", "ignored\n" + start + "\n" + finish);
        foreach (int line in new[] { -1, 0, 1, 2, 3, 99 }) Observe("opening-line:" + line, () => Call(Reader, "ReadDetail", Match(file, line), CancellationToken.None, true));
        foreach (byte mode in new byte[] { 1, 3, 17, 21, 23, 255 }) Observe("match-mode:" + mode, () => Call(Reader, "ReadDetail", Match(file, 2, mode: mode), CancellationToken.None, true));
        Throws<OperationCanceledException>(() => Call(Reader, "ReadDetail", Match(file, 2), new CancellationToken(true), false), "detail cancellation");
        foreach (byte kind in new byte[] { 0, 1, 5, 255 })
            foreach (uint skill in new uint[] { 0, 123, 65535, 65536, uint.MaxValue })
            {
                string path = Write("details/skill.jsonl", start + "\n" + Row("0x0B0004", Result(1, 1, kind: kind, skill: skill)));
                Observe("skill-filter:" + kind + ":" + skill, () => Call(Reader, "ReadDetail", Match(path), CancellationToken.None, true));
            }
    }

    private sealed class InlineProgress(Action<string> callback) : IProgress<string> { public void Report(string value) => callback(value); }
    private static void CheckMigration()
    {
        Type resultType = Nested(Migrator, "MigrationResult");
        object result = New(resultType);
        for (int i = 0; i < 8; i++) Invoke(Method(resultType, "AddSkipped"), result, "folder/file" + i, "reason" + i);
        string summary = (string)Invoke(Method(resultType, "Summary"), result)!;
        Check(Equals(Get(result, "Skipped"), 8) && summary.Contains("reason4") && !summary.Contains("reason5"), "skip sample capped at five");
        Observe("migration-summary", () => summary);
        foreach (string name in new[] { "20261130", "20260230", "20240229", "2026113", "2026-11-30", "00010101", "99991231", "imported" })
            Observe("date-folder:" + name, () => Call(Migrator, "IsDateFolder", name));
        string scan = Path.Combine(temporary, "enumeration"); Directory.CreateDirectory(scan);
        foreach (string relative in new[] { "20261130", "20260230", "imported", $"accounts/{Self}/20261130", $"accounts/{Self}/IMPORTED", "accounts/0/20261130", "accounts/0123/20261130", "accounts/-1/20261130", "accounts/4294967295/20261130", "accounts/4294967296/20261130", "accounts/1/notes" })
            Write("enumeration/" + relative + "/a.jsonl", Opening());
        object scanResult = New(resultType);
        IEnumerable sequence = (IEnumerable)Call(Migrator, "EnumerateReplays", scan, scanResult)!;
        Check(Equals(Get(scanResult, "Skipped"), 0), "enumeration is deferred");
        Observe("enumeration-first", () => sequence);
        Check(Equals(Get(scanResult, "Skipped"), 1), "legacy shared import rejected");
        Observe("enumeration-again", () => sequence);
        Check(Equals(Get(scanResult, "Skipped"), 2), "enumeration is reusable");
        IEnumerator iterator = sequence.GetEnumerator(); Check(iterator.MoveNext(), "enumerator starts");
        Throws<NotSupportedException>(() => iterator.Reset(), "enumerator reset unsupported"); ((IDisposable)iterator).Dispose();
        Observe("enumerator-after-dispose", () => iterator.MoveNext());

        const string videoName = "天机对战_20261130_120000_0123456789abcdef0123456789abcdef.mp4";
        foreach (string scenario in new[] { "owned", "legacy", "shared-import", "invalid", "no-owner", "same-copy", "collision", "collision-conflict", "locked", "cancel-before", "cancel-progress", "video", "capacity", "missing", "progress-io", "progress-other" })
        {
            string prefix = "migration-" + scenario;
            string oldVideo = Path.Combine(temporary, prefix, "old", "天机录屏"), oldReplay = Path.Combine(temporary, prefix, "old", "天机回放");
            string newVideo = Path.Combine(temporary, prefix, "new", "天机录屏"), newReplay = Path.Combine(temporary, prefix, "new", "天机回放");
            Directory.CreateDirectory(oldVideo); Directory.CreateDirectory(oldReplay); Directory.CreateDirectory(newVideo); Directory.CreateDirectory(newReplay);
            string relative = scenario == "legacy" || scenario == "no-owner" ? "20261130/a.jsonl" : scenario == "shared-import" ? "imported/a.jsonl" : $"accounts/{Self}/20261130/a.jsonl";
            string content = scenario == "invalid" ? "invalid" : scenario == "no-owner" ? Opening() + "\n" + Opening(Rival) : Opening();
            string source = Write(prefix + "/old/天机回放/" + relative, content);
            if (scenario is "video" or "capacity") { File.Delete(source); source = Write(prefix + "/old/天机录屏/" + videoName, "video-bytes"); }
            if (scenario == "missing") File.Delete(source);
            string target = Path.Combine(newReplay, relative);
            if (scenario is "same-copy" or "collision" or "collision-conflict")
                Write(prefix + "/new/天机回放/" + relative, scenario == "same-copy" ? content : "existing");
            if (scenario == "collision-conflict")
            {
                string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content))).ToLowerInvariant();
                Write(prefix + "/new/天机回放/" + relative.Replace("a.jsonl", "a-" + hash + ".jsonl"), "also different");
            }
            if (scenario == "capacity")
            {
                string large = Write(prefix + "/new/天机录屏/" + videoName.Replace("120000", "120001"), "");
                using (FileStream sized = new(large, FileMode.Open, FileAccess.Write)) sized.SetLength(108000000);
                File.SetLastWriteTimeUtc(large, Written);
            }
            object configuration = New(Storage, newVideo, newReplay, 0.1m);
            using var cts = new CancellationTokenSource(); if (scenario == "cancel-before") cts.Cancel();
            using var locked = scenario == "locked" ? new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read) : null;
            int notifications = 0;
            var progress = new InlineProgress(_ => { notifications++; if (scenario == "cancel-progress") cts.Cancel(); if (scenario == "progress-io") throw new IOException("progress failed"); if (scenario == "progress-other") throw new InvalidOperationException("progress failed"); });
            object? moved = Observe("move:" + scenario, () => Call(Migrator, "Move", oldVideo, oldReplay, configuration, progress, cts.Token));
            bool success = scenario is "owned" or "legacy" or "same-copy" or "collision" or "video";
            Check(File.Exists(source) == (!success && scenario != "missing"), "original preserved on failure:" + scenario);
            Check(!Directory.EnumerateFiles(Path.Combine(temporary, prefix), "*.part", SearchOption.AllDirectories).Any(), "no migration temporary files:" + scenario);
            if (success) Check(Equals(Get(moved!, scenario == "same-copy" ? "Deduplicated" : "Moved"), 1), "successful file count:" + scenario);
            if (scenario.StartsWith("cancel")) Check(Equals(Get(moved!, "Canceled"), true), "cancellation recorded");
            if (scenario == "progress-other") Check(moved == null, "unexpected progress error propagates");
            Observe("tree:" + scenario, () => Tree(Path.Combine(temporary, prefix)));
            Observe("progress:" + scenario, () => notifications);
        }
        string folder = Path.Combine(temporary, "validation"); Directory.CreateDirectory(folder);
        object before = New(Storage, Path.Combine(folder, "old", "天机录屏"), Path.Combine(folder, "old", "天机回放"), 1m);
        object after = New(Storage, Path.Combine(folder, "new", "天机录屏"), Path.Combine(folder, "new", "天机回放"), 1m);
        Observe("source-folders-changed", () => Call(Migrator, "GetSourceFolders", before, after));
        Set(before, "PreviousVideoDirectory", Path.Combine(folder, "previous", "天机录屏"));
        Set(before, "PreviousReplayDirectory", Path.Combine(folder, "previous", "天机回放"));
        Observe("source-folders-resume", () => Call(Migrator, "GetSourceFolders", before, before));
        Throws<IOException>(() => Call(Migrator, "Move", Get(before, "VideoDirectory"), Get(before, "ReplayDirectory"), before, null, CancellationToken.None), "same paths rejected");
        Throws<IOException>(() => Call(Migrator, "Move", Path.Combine(folder, "wrong"), Get(before, "ReplayDirectory"), after, null, CancellationToken.None), "unrecognized source rejected");
    }

    private sealed class CancelAfterReadStream(string path, CancellationTokenSource cancellation) : FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)
    {
        public override int Read(Span<byte> buffer)
        {
            int read = base.Read(buffer);
            if (read > 0) cancellation.Cancel();
            return read;
        }
    }

    private static void CheckFileBoundaries()
    {
        string file = Write("boundaries/hash.bin", new string('x', 300000));
        byte[] expected = SHA256.HashData(File.ReadAllBytes(file));
        using (FileStream stream = File.OpenRead(file))
        {
            byte[] hash = (byte[])Call(Migrator, "HashStream", stream, new byte[262144], CancellationToken.None)!;
            Check(hash.SequenceEqual(expected) && stream.Position == stream.Length, "stream hash and position");
            Observe("stream-hash", () => hash);
        }
        foreach (long length in new[] { 0L, 299999L, 300000L, 300001L })
            foreach (bool correct in new[] { false, true })
            {
                object? matched = Observe("file-hash:" + length + ":" + correct, () => Call(Migrator, "MatchesFile", file, correct ? expected : new byte[32], length, new byte[13], CancellationToken.None));
                Check(Equals(matched, length == 300000 && correct), "existing file requires hash and size");
            }
        using (var cancellation = new CancellationTokenSource())
        using (var stream = new CancelAfterReadStream(file, cancellation))
        {
            Throws<OperationCanceledException>(() => Call(Migrator, "HashStream", stream, new byte[512], cancellation.Token), "cancellation after a real file read");
            Check(stream.Position == 512 && File.Exists(file), "canceled read preserves source");
        }
        string empty = Write("boundaries/empty.bin", "");
        using (FileStream stream = File.OpenRead(empty))
            Observe("empty-hash-already-canceled", () => Call(Migrator, "HashStream", stream, new byte[16], new CancellationToken(true)));

        Type entryType = Nested(Migrator, "Entry"), resultType = Nested(Migrator, "MigrationResult");
        foreach (string scenario in new[] { "cancel-hash", "part-directory", "target-locked", "video-quota", "same-empty-video" })
        {
            string prefix = "file-" + scenario, source = Write(prefix + "/source/a.jsonl", Opening());
            string destination = Path.Combine(temporary, prefix, "target"); Directory.CreateDirectory(destination);
            string? relative = "20261130";
            if (scenario is "video-quota" or "same-empty-video")
            {
                File.Delete(source); source = Write(prefix + "/source/天机对战_20261130_120000_0123456789abcdef0123456789abcdef.mp4", scenario == "same-empty-video" ? "" : "video"); relative = null;
            }
            string targetFolder = relative == null ? destination : Path.Combine(destination, relative); Directory.CreateDirectory(targetFolder);
            string target = Path.Combine(targetFolder, Path.GetFileName(source));
            if (scenario == "target-locked") Write(prefix + "/target/20261130/a.jsonl", "existing");
            if (scenario == "same-empty-video") Write(prefix + "/target/" + Path.GetFileName(source), "");
            string hashText = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(source))).ToLowerInvariant();
            if (scenario == "part-directory") Directory.CreateDirectory(Path.Combine(targetFolder, ".tianji-migrate-" + hashText + ".part"));
            using var locked = scenario == "target-locked" ? new FileStream(target, FileMode.Open, FileAccess.Read, FileShare.None) : null;
            object entry = New(entryType, new FileInfo(source), relative, false), result = New(resultType);
            Observe("move-file:" + scenario, () => Call(Migrator, "MoveFile", entry, destination, scenario == "video-quota" ? 0L : 1000000L, result, new byte[262144], new CancellationToken(scenario == "cancel-hash")));
            Check(File.Exists(source) == (scenario != "same-empty-video"), "file boundary preserves original:" + scenario);
            if (scenario == "same-empty-video") Check(Equals(Get(result, "Deduplicated"), 1), "empty existing video deduplicated");
            Observe("move-file-counts:" + scenario, () => result);
        }

        string mutexName = "Local\\Mimi.MigrationCheck." + Guid.NewGuid().ToString("N");
        using (Mutex owned = (Mutex)Call(Migrator, "AcquireMutex", mutexName, "busy")!) owned.ReleaseMutex();
        using var ready = new ManualResetEventSlim(); using var release = new ManualResetEventSlim();
        var owner = new Thread(() => { using Mutex held = new(false, mutexName); held.WaitOne(); ready.Set(); release.Wait(); held.ReleaseMutex(); });
        owner.Start(); ready.Wait();
        try { Throws<IOException>(() => Call(Migrator, "AcquireMutex", mutexName, "busy"), "busy migration mutex rejected"); }
        finally { release.Set(); owner.Join(); }
        using Mutex abandoned = new(false, mutexName);
        var abandoning = new Thread(() => abandoned.WaitOne()); abandoning.Start(); abandoning.Join();
        using (Mutex recovered = (Mutex)Call(Migrator, "AcquireMutex", mutexName, "busy")!) recovered.ReleaseMutex();
        Check(true, "abandoned migration mutex recovered");
    }
}

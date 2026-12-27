using System.Buffers.Binary;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Json;

internal static class Program
{
    private const uint Account = 11;
    private const uint Rival = 22;
    private static readonly DateTime Now = new(2026, 11, 30, 12, 0, 0, DateTimeKind.Local);
    private const string Today = "accounts/11/20261130";

    private static int Main(string[] args)
    {
        if (args.Length != 1 || !Path.GetFileName(args[0]).Equals("Mimi.dll", StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine("Usage: RecordedHistoryChecks <path-to-Mimi.dll>");
            return 2;
        }

        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        Console.OutputEncoding = new UTF8Encoding(false);

        try
        {
            string assemblyPath = Path.GetFullPath(args[0]);
            AssemblyLoadContext.Default.Resolving += (_, name) =>
            {
                string sibling = Path.Combine(Path.GetDirectoryName(assemblyPath)!, name.Name + ".dll");
                return File.Exists(sibling) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(sibling) : null;
            };
            Assembly assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(assemblyPath);
            Type history = assembly.GetType("MxClient.Core.Replay.RecordedBattleHistory", throwOnError: true)!;
            Type query = assembly.GetType("MxClient.Core.Replay.BattleHistoryQuery", throwOnError: true)!;
            Type catalog = assembly.GetType("MxClient.Core.Combat.CombatCatalog", throwOnError: true)!;
            MethodInfo read = history.GetMethod("ReadFromDirectory", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public,
                binder: null, [query, typeof(uint), typeof(uint), catalog, typeof(CancellationToken), typeof(string), typeof(string), typeof(DateTime)], modifiers: null)
                ?? throw new MissingMethodException(history.FullName, "ReadFromDirectory");

            DirectoryInfo workspace = Directory.CreateTempSubdirectory("Mimi-RecordedHistory-");
            try
            {
                Run(read, query, workspace.FullName);
            }
            finally
            {
                workspace.Delete(recursive: true);
            }
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error is TargetInvocationException { InnerException: { } cause } ? cause : error);
            return 1;
        }
    }

    private static void Run(MethodInfo read, Type query, string workspace)
    {
        var observations = new List<object>();

        void Check(string name, string root, string kind, uint target, string? expected, string? active = null, uint account = Account)
        {
            var actual = (string?)read.Invoke(null, [Enum.Parse(query, kind), target, account, null, CancellationToken.None, root, active, Now]);
            if (!string.Equals(actual, expected, StringComparison.Ordinal))
                throw new InvalidOperationException($"{name}: expected {JsonSerializer.Serialize(expected)}, got {JsonSerializer.Serialize(actual)}");
            observations.Add(new { name, value = actual });
        }

        string scope = Directory.CreateDirectory(Path.Combine(workspace, "scope")).FullName;
        Write(scope, Today + "/win.jsonl", -300, Opening(), Round(2));
        Write(scope, Today + "/loss.jsonl", -301, Opening(), Round(1));
        Write(scope, Today + "/escape.jsonl", -302, Opening(), Round(3));
        Write(scope, Today + "/element.jsonl", -303, Opening(mode: 21), Round(2));
        Write(scope, Today + "/other-mode.jsonl", -304, Opening(mode: 99), Round(2));
        Write(scope, Today + "/incomplete.jsonl", -305, Opening(), Round(0));
        Write(scope, Today + "/wrong-perspective.jsonl", -306, Opening(self: Rival, rival: Account), Round(2));
        Write(scope, Today + "/bad.jsonl", -307, "invalid JSON");
        Write(scope, "accounts/11/20261129/yesterday.jsonl", -10, Opening(nickname: "Yesterday"), Round(2));
        Write(scope, "accounts/11/20261201/tomorrow.jsonl", -11, Opening(nickname: "Tomorrow"), Round(2));
        Write(scope, "accounts/33/20261130/other.jsonl", -12, Opening(nickname: "OtherAccount"), Round(2));
        Write(scope, "accounts/11/imported/import.jsonl", -13, Opening(nickname: "Imported"), Round(2));
        Write(scope, "imported/shared.jsonl", -14, Opening(nickname: "SharedImport"), Round(2));
        string active = Write(scope, "20261130/active.jsonl", -600, Opening(nickname: "Active"), Round(2));
        Check("ladder-today-account-only", scope, "LadderResults", Account, Summary("天梯", 1, 1, 1), active);
        Check("element-today-account-only", scope, "ElementResults", Account, Summary("系别", 1, 0, 0), active);
        Check("lineup-self", scope, "Lineup", Account, "本机回放阵容 · Alice（11）\n2026-11-30 11:55\n1. #1001", active);
        Check("lineup-rival", scope, "Lineup", Rival, "本机回放阵容 · Bob（22）\n2026-11-30 11:55\n1. #1002", active);
        Check("lineup-unknown-player", scope, "Lineup", 99, null, active);
        Check("missing-account", scope, "LadderResults", Account, null, active, account: 44);

        string legacy = Directory.CreateDirectory(Path.Combine(workspace, "legacy")).FullName;
        string owned = Write(legacy, "20261130/owned.jsonl", -600, Opening(), Round(2));
        string foreign = Write(legacy, "20261130/foreign.jsonl", -601, Opening(self: 33), Round(1));
        Check("legacy-owned-recording-is-counted", legacy, "LadderResults", Account, Summary("天梯", 1, 0, 0));
        if (File.Exists(owned) || !File.Exists(Path.Combine(legacy, Today, "owned.jsonl")) || !File.Exists(foreign))
            throw new InvalidOperationException("Legacy migration must move only the recording owned by the selected account.");
        Check("legacy-recording-counted-once-after-migration", legacy, "LadderResults", Account, Summary("天梯", 1, 0, 0));

        string boundary = Directory.CreateDirectory(Path.Combine(workspace, "boundary")).FullName;
        Write(boundary, Today + "/two-openings.jsonl", -300, Opening(), Round(0), Opening(offset: 20), Round(2, offset: 30));
        Check("settlement-cannot-cross-opening", boundary, "LadderResults", Account, null);
        Write(boundary, Today + "/finished-first.jsonl", -301, Opening(), Round(1), Opening(offset: 20), Round(3, offset: 30));
        Check("settlement-before-next-opening", boundary, "LadderResults", Account, Summary("天梯", 0, 1, 0));

        string limit = Directory.CreateDirectory(Path.Combine(workspace, "limit")).FullName;
        for (int index = 1; index <= 149; index++)
            Write(limit, $"{Today}/{index:D3}.jsonl", -index, Opening(), Round(0));
        Write(limit, Today + "/150.jsonl", -150, Opening(), Round(2));
        Write(limit, Today + "/151.jsonl", -151, Opening(), Round(1));
        Check("includes-file-150-excludes-file-151", limit, "LadderResults", Account, Summary("天梯", 1, 0, 0));
        Write(limit, Today + "/newest.jsonl", -1, Opening(), Round(0));
        Check("new-file-pushes-result-out-of-window", limit, "LadderResults", Account, null);

        Console.WriteLine(JsonSerializer.Serialize(new { checks = observations.Count, observations }));
    }

    private static string Summary(string mode, int wins, int losses, int escapes) =>
        $"今日{mode}战绩（{Account}） · {wins + losses + escapes} 场\n胜 {wins} · 负 {losses} · 逃跑 {escapes}\n统计当天最近最多 150 份自动回放中的完整结算";

    private static string Write(string root, string relativePath, int seconds, params string[] rows)
    {
        string file = Path.Combine(root, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllLines(file, rows);
        File.SetLastWriteTime(file, Now.AddSeconds(seconds));
        return file;
    }

    private static string Opening(uint self = Account, uint rival = Rival, byte mode = 17, string nickname = "Alice", int offset = 0)
    {
        using var body = new MemoryStream();
        void U16(ushort value)
        {
            Span<byte> bytes = stackalloc byte[2];
            BinaryPrimitives.WriteUInt16BigEndian(bytes, value);
            body.Write(bytes);
        }
        void U32(uint value)
        {
            Span<byte> bytes = stackalloc byte[4];
            BinaryPrimitives.WriteUInt32BigEndian(bytes, value);
            body.Write(bytes);
        }

        U32(0);
        U16(0);
        body.WriteByte(mode);
        body.WriteByte(1);
        foreach (var (id, name, pet) in new[] { (self, nickname, 1001u), (self ^ rival, "Bob", 1002u) })
        {
            body.WriteByte(3);
            U32(id);
            byte[] nameBytes = Encoding.ASCII.GetBytes(name);
            U16((ushort)nameBytes.Length);
            body.Write(nameBytes);
            body.WriteByte(1);
            U16(1);
            U32(pet);
            body.WriteByte(100);
            body.WriteByte(1);
            U16(100);
            U16(100);
            U16(0);
            U16(1);
            U16(123);
            body.WriteByte(10);
            body.WriteByte(10);
            body.Write(new byte[24]);
            body.Write(new byte[10]);
        }
        body.Write(new byte[168]);
        return Row("0x0B0001", body.ToArray(), self, offset);
    }

    private static string Round(byte result, int offset = 10)
    {
        byte[] body = new byte[63];
        BinaryPrimitives.WriteUInt32BigEndian(body, 1);
        body[4] = 3;
        body[6] = result;
        return Row("0x0B0004", body, Account, offset);
    }

    private static string Row(string command, byte[] body, uint account, int offset) =>
        JsonSerializer.Serialize(new { cmd = command, dir = "r", hex = Convert.ToHexString(body), uin = account, ts = offset });
}

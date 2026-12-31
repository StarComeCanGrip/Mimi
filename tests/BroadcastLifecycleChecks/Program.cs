using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

if (args.Length != 1 || !string.Equals(Path.GetFileName(args[0]), "Mimi.dll", StringComparison.OrdinalIgnoreCase)
    || !File.Exists(args[0]))
{
    Console.Error.WriteLine("Usage: BroadcastLifecycleChecks <path/to/Mimi.dll>");
    return 2;
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
var path = Path.GetFullPath(args[0]);
var observations = Exercise(new MimiAssembly(path).LoadFromAssemblyPath(path));
if (Environment.ExitCode != 0)
    return Environment.ExitCode;
var json = new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
foreach (var observation in observations)
    Console.Write(JsonSerializer.Serialize(observation, json) + "\n");
return 0;

static List<Observation> Exercise(Assembly assembly)
{
    Type TypeOf(string name) => assembly.GetType("MxClient.Core.Combat." + name, throwOnError: true)!;
    object New(string name, params object?[] values) => Activator.CreateInstance(TypeOf(name), values)!;
    static void Set(object target, string name, object value) => target.GetType().GetProperty(name)!.SetValue(target, value);
    static object Get(object target, string name) => target.GetType().GetProperty(name)!.GetValue(target)!;

    var broadcast = New("BattleBroadcast");
    var methods = broadcast.GetType();
    object? Call(string name, params object?[] values) => methods.GetMethod(name)!.Invoke(broadcast, values);
    var cursor = New("BattleBroadcast+BroadcastCursor");
    var buffer = new List<string> { "stale caller buffer" };
    var trace = new List<Observation>();
    void Read(string step, bool expectedUpdate, string[] expectedLines, object? reader = null)
    {
        var updated = (bool)Call("Read", reader ?? cursor, buffer)!;
        if (updated != expectedUpdate || !buffer.SequenceEqual(expectedLines, StringComparer.Ordinal))
        {
            Console.Error.WriteLine($"{step}: expected Read={expectedUpdate}, received Read={updated}; "
                + $"expected {expectedLines.Length} lines, received {buffer.Count}.");
            for (var i = 0; i < Math.Max(buffer.Count, expectedLines.Length); i++)
            {
                var expected = expectedLines.ElementAtOrDefault(i);
                var actual = buffer.ElementAtOrDefault(i);
                if (!string.Equals(expected, actual, StringComparison.Ordinal))
                    Console.Error.WriteLine($"  [{i}] expected {expected ?? "<missing>"}; received {actual ?? "<missing>"}");
            }
            Environment.ExitCode = 1;
        }
        trace.Add(new Observation(step, updated, buffer.ToArray()));
    }

    var state = New("BattleState");
    Set(state, "MyUin", 101u);
    Set(state, "RivalUin", 202u);
    var start = New("StartResponse");
    var rival = Get(start, "RivalInfo");
    Set(rival, "Id", 202u);
    Set(rival, "NickName", "离线对手");
    var noBuffs = Array.CreateInstance(TypeOf("BuffInfo"), 0);
    void Entry(bool mine, int oldIndex, int newIndex, uint round) =>
        Call("RenderEntry", state, mine, oldIndex, newIndex, round, null, noBuffs);

    Read("initial empty", true, []);
    Call("Append", "上一局");
    Call("Begin", start);
    Read("begin discards previous lines", true, []);
    Call("Note", "");
    Call("Guard", 1u, 2, -1);
    Call("Guard", 1u, 9, 9);
    Call("DelayNotice", 1u, 1);
    Call("Note", "本局备注");
    Read("compact round, guard deduplication, delay and note order", true, 
    [
        "===Round:1===",
        "[防控] 我方 2  ｜  对方 0",
        "[卡秒] 检测到对方卡秒（本局第 1 次）",
        "本局备注",
    ]);
    Read("poll without new lines", false, []);
    var replacement = New("ReplaceSpirit");
    Set(replacement, "Id", 101u);
    Set(replacement, "OldIndex", (byte)1);
    Set(replacement, "NewIndex", (byte)2);
    var switched = New("SpiritSwitchedEvent", 1u, replacement);
    Call("Render", switched, state, null);
    Read("compact switch event", true, ["我方\"#1\"切换为\"#2\"宠"]);
    Set(broadcast, "ShowGuard", false);
    Call("Guard", 2u, 3, 4);
    Entry(true, 1, 2, 2);
    Read("guard and entry options disabled", false, []);
    Set(broadcast, "ShowGuard", true);
    Set(broadcast, "ShowExtras", true);
    Call("Render", switched, state, null);
    Read("verbose switch event", true, ["[Round-2] 我方1宠切换为2宠“#2”。"]);
    Call("Guard", 2u, 3, 4);
    Entry(true, 1, 1, 2);
    Entry(true, 1, 0, 2);
    Entry(true, 1, 2, 2);
    Entry(true, 1, 2, 2);
    Entry(false, 1, 2, 2);
    Entry(true, 0, 3, 2);
    Read("verbose guard and valid entries in order", true, 
    [
        "[Round-2] [防控] 我方 3  ｜  对方 4",
        "[Round-2] 我方1宠切换为2宠“#2”。",
        "[Round-2] 对方1宠切换为2宠“#2”。",
        "[Round-2] 我方召唤3宠“#3”替补登场！",
    ]);
    Entry(true, 1, 2, 3);
    Read("same switch in a later round", true, ["[Round-3] 我方1宠切换为2宠“#2”。"]);

    var result = New("CombatResultInfo");
    Call("Render", New("RoundEndedEvent", 3u, result), state, null);
    Read("unfinished round", false, []);
    Set(result, "Finished", (byte)1);
    Call("Render", New("RoundEndedEvent", 3u, result), state, null);
    Read("finished round", true, ["[Round-3] 历经3回合，战斗结束。"]);
    Call("Clear");
    Read("clear resets existing reader", true, []);
    Call("Guard", 2u, 3, 4);
    Entry(true, 1, 2, 2);
    Read("clear permits the same guard and switch again", true, ["[Round-2] [防控] 我方 3  ｜  对方 4","[Round-2] 我方1宠切换为2宠“#2”。"]);
    Call("Begin", start);
    Entry(true, 1, 2, 2);
    Read("begin resets deduplication and retains display options", true, ["[Round-2] 我方1宠切换为2宠“#2”。"]);

    Call("Clear");
    Set(broadcast, "ShowExtras", false);
    Call("DelayNotice", 4u, 1);
    Call("DelayNotice", 4u, 2);
    Read("compact display restored with one heading and two notices", true, 
    [
        "===Round:4===",
        "[卡秒] 检测到对方卡秒（本局第 1 次）",
        "[卡秒] 检测到对方卡秒（本局第 2 次）",
    ]);
    Call("Note", "清局前尚未读取的消息");
    Call("Clear");
    Read("reader caught up before queue overflow", true, []);
    var otherCursor = New("BattleBroadcast+BroadcastCursor");
    for (var i = 0; i < 405; i++)
        Call("Append", $"消息 {i:D3}");
    var retained = Enumerable.Range(5, 400).Select(i => $"消息 {i:D3}").ToArray();
    Read("lagging reader receives retained queue in FIFO order", true, retained);
    Read("independent reader receives the same retained queue", true, retained, otherCursor);
    Call("Append", "重复消息");
    Call("Append", "重复消息");
    Read("identical direct messages are both delivered", true, ["重复消息","重复消息"]);
    Read("second reader independently receives both messages", true, ["重复消息","重复消息"], otherCursor);
    Read("queue drained for first reader", false, []);
    Call("Clear");
    Call("Append", "清局后首条消息");
    Read("first reader resumes after clearing an overflowed queue", true, ["清局后首条消息"]);
    Read("second reader resumes after clearing an overflowed queue", true, ["清局后首条消息"], otherCursor);
    return trace;
}

sealed record Observation(string Name, bool Updated, string[] Lines);

sealed class MimiAssembly(string path) : AssemblyLoadContext
{
    private readonly AssemblyDependencyResolver resolver = new(path);

    protected override Assembly? Load(AssemblyName name)
    {
        var dependency = resolver.ResolveAssemblyToPath(name);
        return dependency is null ? null : LoadFromAssemblyPath(dependency);
    }
}

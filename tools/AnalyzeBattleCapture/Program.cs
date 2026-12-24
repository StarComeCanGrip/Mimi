using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

if (args.Length != 3)
{
    Console.Error.WriteLine("Usage: AnalyzeBattleCapture <Mimi.dll> <replay.jsonl> <report.json>");
    return 2;
}

string assemblyPath = Path.GetFullPath(args[0]);
AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    string path = Path.Combine(Path.GetDirectoryName(assemblyPath)!, name.Name + ".dll");
    return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
};
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var codec = Assembly.LoadFrom(assemblyPath).GetType("MxClient.Core.Combat.CombatCodec", true)!;
var decoders = new Dictionary<uint, string>
{
    [0x0B0001] = "DecodeStartResponse",
    [0x0B0002] = "DecodeResLoadedAck",
    [0x0B0003] = "DecodeFightAck",
    [0x0B0004] = "DecodeFightResult",
    [0x0B0005] = "DecodeReplaceSkill",
    [0x0B0007] = "DecodeReplaceSpirit",
    [0x0B001F] = "DecodeSpiritUpgrade"
};
var frames = new JsonArray();
int errors = 0;
int lineNumber = 0;
// Share the file with the recorder; only complete JSONL lines are analyzed.
using var stream = new FileStream(args[1], FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
using var reader = new StreamReader(stream, Encoding.UTF8);
string snapshot = reader.ReadToEnd();
foreach (string line in snapshot[..(snapshot.LastIndexOf('\n') + 1)].Split('\n', StringSplitOptions.RemoveEmptyEntries))
{
    lineNumber++;
    var row = JsonNode.Parse(line)!;
    if (row["cmd"] is null)
        continue;
    string command = row["cmd"]!.GetValue<string>();
    byte[] body = Convert.FromHexString(row["hex"]!.GetValue<string>());
    var frame = new JsonObject
    {
        ["line"] = lineNumber,
        ["ts"] = row["ts"]!.DeepClone(),
        ["dir"] = row["dir"]!.DeepClone(),
        ["cmd"] = command,
        ["bytes"] = body.Length
    };
    frames.Add(frame);
    if (row["dir"]!.GetValue<string>() != "r")
        continue;
    if (!decoders.TryGetValue(Convert.ToUInt32(command, 16), out string? method))
    {
        frame["unparsedHex"] = Convert.ToHexString(body);
        continue;
    }
    try
    {
        object decoded = codec.GetMethod(method)!.Invoke(null, new object[] { body })!;
        var data = JsonSerializer.SerializeToNode(decoded, decoded.GetType())!;
        frame["decoded"] = data;
        int trailing = data["Trailing"]!.GetValue<int>();
        frame["consumedBytes"] = body.Length - trailing;
        frame["trailingHex"] = Convert.ToHexString(body.AsSpan(body.Length - trailing));
    }
    catch (TargetInvocationException exception)
    {
        errors++;
        frame["decodeError"] = exception.InnerException!.ToString();
        frame["unparsedHex"] = Convert.ToHexString(body);
    }
}
var report = new JsonObject
{
    ["recording"] = Path.GetFileName(args[1]),
    ["assembly"] = assemblyPath,
    ["snapshotBytes"] = stream.Position,
    ["endsWithNewline"] = snapshot.EndsWith('\n'),
    ["frameCount"] = frames.Count,
    ["decodeErrors"] = errors,
    ["frames"] = frames
};
File.WriteAllText(args[2], report.ToJsonString(new JsonSerializerOptions { WriteIndented = true }), Encoding.UTF8);
Console.WriteLine($"Frames: {frames.Count}; decode errors: {errors}; report: {args[2]}");
return errors == 0 ? 0 : 1;

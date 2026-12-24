using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

if (args.Length != 7)
    throw new ArgumentException("Usage: ConstantLookupChecks <before-dir> <after-dir> <type> <before-method> <after-method> <partition-report.json> <result.json>");
using var proof = JsonDocument.Parse(File.ReadAllText(args[5]));
var ranges = proof.RootElement.GetProperty("ranges").EnumerateArray().Select(item =>
    (First: item.GetProperty("First").GetUInt32(), Last: item.GetProperty("Last").GetUInt32(), Value: item.GetProperty("Value").GetInt64())).ToArray();
ulong next = 0;
foreach (var range in ranges)
{
    if (range.First != next || range.Last < range.First) throw new InvalidOperationException("Incomplete or overlapping partition report.");
    next = (ulong)range.Last + 1;
}
if (next != 1UL << 32) throw new InvalidOperationException("Partitions do not cover all uint inputs.");
var inputs = Enumerable.Range(0, 65536).Select(value => (uint)value).ToHashSet();
foreach (var range in ranges)
{
    inputs.Add(range.First);
    inputs.Add(range.Last);
    inputs.Add(range.First + (range.Last - range.First) / 2);
}
var random = new Random(7891);
for (int i = 0; i < 20000; i++) inputs.Add((uint)random.NextInt64(1L << 32));
foreach (uint value in new uint[] { 0, 1, int.MaxValue, (uint)int.MaxValue + 1, uint.MaxValue - 1, uint.MaxValue }) inputs.Add(value);
var beforeContext = new LookupContext(args[0]);
var afterContext = new LookupContext(args[1]);
MethodInfo Find(LookupContext context, string directory, string method) => context.LoadFromAssemblyPath(Path.GetFullPath(Path.Combine(directory, "Mimi.dll")))
    .GetType(args[2], true)!.GetMethod(method, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)!;
var before = Find(beforeContext, args[0], args[3]);
var after = Find(afterContext, args[1], args[4]);
int partition = 0;
foreach (uint input in inputs.Order())
{
    while (input > ranges[partition].Last) partition++;
    long expected = ranges[partition].Value;
    long oldValue = Convert.ToInt64(before.Invoke(null, [input]));
    long newValue = Convert.ToInt64(after.Invoke(null, [input]));
    if (oldValue != expected || newValue != expected)
        throw new InvalidOperationException($"Lookup mismatch at {input}: {oldValue}, {newValue}, expected {expected}");
}
File.WriteAllText(args[6], JsonSerializer.Serialize(new { passed = true, comparisons = inputs.Count, partitions = ranges.Length,
    domain = "uint", partitionCoverageComplete = true, beforeMethod = args[3], afterMethod = args[4],
    note = "Concrete checks complement the original-source predicate proof; sampling alone is not a proof of all inputs." }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"PASS: {inputs.Count} compiled comparisons, {ranges.Length} complete uint partitions.");

internal sealed class LookupContext(string directory) : AssemblyLoadContext(isCollectible: true)
{
    protected override Assembly? Load(AssemblyName name)
    {
        string path = Path.GetFullPath(Path.Combine(directory, name.Name + ".dll"));
        return File.Exists(path) ? LoadFromAssemblyPath(path) : null;
    }
}

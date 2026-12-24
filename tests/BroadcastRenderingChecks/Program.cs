using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

string assemblyPath = Path.GetFullPath(args[0]);
string dependencyDirectory = args.Length > 2 ? Path.GetFullPath(args[2]) : Path.GetDirectoryName(assemblyPath)!;
AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    string path = Path.Combine(dependencyDirectory, name.Name + ".dll");
    return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
};
var assembly = Assembly.LoadFrom(assemblyPath);
var type = assembly.GetType("MxClient.Core.Combat.BattleBroadcast", true)!;
const BindingFlags all = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
var rowsMethod = type.GetMethod("EnumerateDisplayRows", all) ?? type.GetMethod("YBpgJsbuTHm", all)!;
var cursorType = type.GetNestedType("BroadcastCursor")!;
var checks = new List<string>();
void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
    checks.Add(message);
}
object Create() => Activator.CreateInstance(type)!;
void Append(object broadcast, int round, string text)
{
    type.GetProperty("Round")!.SetValue(broadcast, round);
    type.GetMethod("Append")!.Invoke(broadcast, new object[] { text });
}
int[] Positions(object broadcast, int start, int end, int maximum)
{
    var rows = (IEnumerable)rowsMethod.Invoke(broadcast, new object[] { start, end })!;
    // Bound enumeration even against a broken baseline, without calling the unbounded UI reader.
    return rows.Cast<object>().Take(maximum)
        .Select(row => (int)row.GetType().GetMethod("jlJEHELoq9i")!.Invoke(row, null)!).ToArray();
}
bool Read(object broadcast, object cursor, List<string> lines) =>
    (bool)type.GetMethod("Read")!.Invoke(broadcast, new object[] { cursor, lines })!;
object Cursor() => Activator.CreateInstance(cursorType)!;

object probe = Create();
Append(probe, 1, "alpha");
Append(probe, 1, "beta");
Append(probe, 2, "gamma");
int[] observed = Positions(probe, 0, 3, 8);
if (!observed.SequenceEqual(new[] { 1, 2, 3 }))
{
    string failed = JsonSerializer.Serialize(new { passed = false, expected = new[] { 1, 2, 3 }, observed,
        reason = "Three report rows must terminate after three results; probe stopped after eight yields." },
        new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(args[1], failed);
    Console.WriteLine(failed);
    return 1;
}
Check(true, "three report rows enumerate exactly once and terminate");
Check(Positions(probe, 1, 3, 8).SequenceEqual(new[] { 2, 3 }), "incremental range excludes earlier rows");
Check(Positions(probe, 0, 2, 8).SequenceEqual(new[] { 1, 2 }), "through position limits enumeration");
Check(Positions(probe, 3, 3, 8).Length == 0, "empty range terminates immediately");
object cursor = Cursor();
var lines = new List<string>();
Check(Read(probe, cursor, lines) && lines.SequenceEqual(new[] { "alpha", "beta", "gamma" }), "public reader returns complete text once");
Check(!Read(probe, cursor, lines) && lines.Count == 0, "second read has no duplicate lines");
Append(probe, 2, "delta");
Check(Positions(probe, 3, 4, 8).SequenceEqual(new[] { 4 }), "same-round append advances position");
Check(Read(probe, cursor, lines) && lines.SequenceEqual(new[] { "delta" }), "public reader returns only the appended line");
var rounds = new List<int>();
var reader = type.GetMethod("AD2gDC3ft3L", all)!;
object sections = Enum.Parse(reader.GetParameters()[5].ParameterType, "All");
reader.Invoke(probe, new object?[] { Cursor(), lines, rounds, null, false, sections });
Check(lines.SequenceEqual(new[] { "alpha", "beta", "gamma", "delta" }) && rounds.SequenceEqual(new[] { 1, 1, 2, 2 }),
    "UI reader returns matching text and round lists");
int generation = (int)type.GetProperty("Generation")!.GetValue(probe)!;
reader.Invoke(probe, new object?[] { Cursor(), lines, rounds, (generation, 2), false, sections });
Check(lines.SequenceEqual(new[] { "alpha", "beta" }) && rounds.SequenceEqual(new[] { 1, 1 }), "UI reader respects snapshot boundary");
object export = type.GetMethod("guigDw1kyHU", all)!.Invoke(probe, new object?[] { null })!;
var exported = ((IEnumerable)export.GetType().GetProperty("hItEbOCDInV")!.GetValue(export)!).Cast<(int, string)>().ToArray();
Check(exported.SequenceEqual(new[] { (1, "alpha"), (1, "beta"), (2, "gamma"), (2, "delta") }), "export enumerates every line once");

object marked = Create();
Append(marked, 1, "mine status");
Append(marked, 1, "rival action");
Append(marked, 1, "mine action");
var orderField = type.GetField("HdBgdFGTprY", all)!;
var orderEntries = (IDictionary)orderField.GetValue(marked)!;
Type entryType = orderField.FieldType.GenericTypeArguments[1];
Type slotType = entryType.GenericTypeArguments[1];
void Slot(int position, bool mine, bool action)
{
    object slot = Activator.CreateInstance(slotType, new object?[] { mine, 0, action, true, null, -1, false, false })!;
    orderEntries[position] = Activator.CreateInstance(entryType, 1, slot)!;
}
Slot(1, true, false);
Slot(2, false, true);
Slot(3, true, true);
int[] Markers() => ((IEnumerable)rowsMethod.Invoke(marked, new object[] { 0, 3 })!).Cast<object>().Take(4)
    .Select(row => (int)row.GetType().GetMethod("tArEHPkmuPB")!.Invoke(row, null)!).ToArray();
Check(Markers().SequenceEqual(new[] { 0, 1, 2 }), "action rows take priority over status rows for side markers");
orderEntries.Clear();
Slot(1, true, false);
Slot(2, false, false);
Check(Markers().SequenceEqual(new[] { 1, 2, 0 }), "first side row is used when no action row exists");
orderEntries.Clear();
Slot(3, true, false);
var fallback = (Dictionary<(int, bool), int>)type.GetField("BQ2gdn2xi5C", all)!.GetValue(marked)!;
fallback[(1, false)] = 2;
Check(Markers().SequenceEqual(new[] { 0, 0, 2 }), "missing opposite side uses its recorded round position");

object ordered = Create();
object orderedCursor = Cursor();
Append(ordered, 1, "first");
Append(ordered, 1, "anchor");
Read(ordered, orderedCursor, lines);
Append(ordered, 1, "inserted-before-anchor");
var anchors = (Dictionary<int, (int, bool)>)type.GetField("l98gd7JpBt8", all)!.GetValue(ordered)!;
anchors[3] = (2, false);
Check(Positions(ordered, 0, 3, 8).SequenceEqual(new[] { 1, 3, 2 }), "relative-before ordering is preserved");
Check(Read(ordered, orderedCursor, lines) && lines.SequenceEqual(new[] { "first", "inserted-before-anchor", "anchor" })
    && (bool)cursorType.GetField("Reset")!.GetValue(orderedCursor)!, "changed same-round ordering resets the cursor");
anchors[3] = (1, true);
Check(Positions(ordered, 0, 3, 8).SequenceEqual(new[] { 1, 3, 2 }), "relative-after ordering is preserved");

type.GetMethod("Clear")!.Invoke(probe, null);
Append(probe, 1, "new battle");
Check(Read(probe, cursor, lines) && lines.SequenceEqual(new[] { "new battle" })
    && (bool)cursorType.GetField("Reset")!.GetValue(cursor)!, "new battle generation resets reading");

object stress = Create();
object stressCursor = Cursor();
long before = GC.GetTotalMemory(true);
var timer = Stopwatch.StartNew();
int delivered = 0;
for (int round = 1; round <= 200; round++)
{
    for (int item = 0; item < 10; item++) Append(stress, round, $"round={round}; item={item}");
    Check(Positions(stress, (round - 1) * 10, round * 10, 11).Length == 10, $"round {round}: enumeration is bounded");
    Read(stress, stressCursor, lines);
    if (lines.Count != 10 || lines.Distinct().Count() != 10) throw new Exception("Unexpected repeated report rows");
    delivered += lines.Count;
}
timer.Stop();
long retainedGrowth = GC.GetTotalMemory(true) - before;
Check(delivered == 2000, "200 rounds deliver exactly 2000 lines");
Check(retainedGrowth < 16 * 1024 * 1024, "retained memory stays below 16 MiB for 2000 lines");
string json = JsonSerializer.Serialize(new { passed = true, checks = checks.Count, observed, delivered,
    elapsedMilliseconds = timer.ElapsedMilliseconds, retainedGrowthBytes = retainedGrowth, details = checks },
    new JsonSerializerOptions { WriteIndented = true });
File.WriteAllText(args[1], json);
Console.WriteLine(JsonSerializer.Serialize(new { passed = true, checks = checks.Count, delivered, elapsedMilliseconds = timer.ElapsedMilliseconds, retainedGrowthBytes = retainedGrowth }));
return 0;

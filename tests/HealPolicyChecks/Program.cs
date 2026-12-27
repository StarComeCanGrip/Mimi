using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var dll = Path.GetFullPath(args.SingleOrDefault() ??
    Path.Combine(AppContext.BaseDirectory, "../../../../../src/Mimi/bin/Release/net8.0-windows/Mimi.dll"));
var assembly = Assembly.LoadFrom(dll);
Type Resolve(string name) => assembly.GetType("MxClient.Core.Behavior." + name, throwOnError: true)!;
var policy = Resolve("HealPolicy");
var candidate = Resolve("HealCandidate");
var plan = Resolve("HealPlan");
var planFor = policy.GetMethod("PlanFor")!;
var ppPlanFor = policy.GetMethod("PpPlanFor")!;
var pickTarget = policy.GetMethod("PickTarget", [typeof(IReadOnlyList<>).MakeGenericType(candidate), plan, typeof(int), typeof(int)])!;
var pickPpTargets = policy.GetMethod("PickPpTargets")!;
var healer = typeof(ValueTuple<,>).MakeGenericType(typeof(int), plan);

object Pp(int skill, int remaining, bool extraCost = false, int sketch = -1) =>
    ppPlanFor.Invoke(null, [skill, remaining, extraCost, sketch])!;
string Format(object value) => string.Join("/", new[] { "Scope", "Pick", "BenchOnly", "PreHealPercent" }
    .Select(name => plan.GetProperty(name)!.GetValue(value)));
void Check(string name, object actual, object expected)
{
    if (!Equals(actual, expected)) throw new InvalidOperationException($"{name}: expected {expected}, got {actual}");
    Console.WriteLine($"{name}={actual}");
}

const string none = "None/Static/False/0";
const string lowestHp = "Ally/LowestHpValue/True/0";
const string lowestMax = "Ally/LowestMaxHp/True/0";
foreach (var row in new (string Name, int Skill, string? Description, int Pp, int MaxPp, string Expected)[]
{
    ("zero", 0, "回复自身精力", 0, 3, none),
    ("self", 0, "回复自身精力", 1, 3, "SelfOnly/Static/False/0"),
    ("team", 0, "回复我方全体宠物精力", 1, 3, "Team/Static/False/0"),
    ("pp-only", 0, "恢复队友PP", 1, 3, none),
    ("unknown-pp", 2647, null, -1, 3, lowestMax),
    ("unknown-with-zero-max", 2647, null, -1, 0, none),
    ("two-pp", 2647, null, 2, 3, lowestHp),
    ("three-pp", 2647, null, 3, 3, lowestMax)
})
    Check("plan." + row.Name, Format(planFor.Invoke(null, [row.Skill, row.Description, row.Pp, row.MaxPp])!), row.Expected);

Check("pp.1605", Format(Pp(1605, 1)), "Ally/LowestHpValue/True/30");
Check("pp.1827", Format(Pp(1827, 1)), "Ally/LowestHpValue/True/20");
Check("pp.1871", Format(Pp(1871, 1)), lowestHp);
Check("pp.zero", Format(Pp(1605, 0)), none);
Check("pp.unrecognized", Format(Pp(19, 3)), none);
Check("pp.3748.below-threshold", Format(Pp(3748, 2)), none);
Check("pp.3748.at-threshold", Format(Pp(3748, 3)), lowestMax);
Check("pp.3748.extra-cost", Format(Pp(3748, 3, true)), none);

Array CreateCandidates(params object[][] rows)
{
    var result = Array.CreateInstance(candidate, rows.Length);
    for (int index = 0; index < rows.Length; index++)
        result.SetValue(Activator.CreateInstance(candidate, rows[index]), index);
    return result;
}

var allies = CreateCandidates([4, 10, 100, true, 10], [3, 40, 50, true, 20],
    [2, 30, 100, true, 30], [1, 100, 200, true, 200], [5, 0, 1, false, 0]);
var capped = CreateCandidates([3, 25, 40, true, 10], [2, 50, 40, true, 20], [1, 100, 200, true, 200]);
Check("target.excludes-active-and-dead", pickTarget.Invoke(null, [allies, Pp(1871, 1), 1, 4])!, 3);
Check("target.excludes-healer", pickTarget.Invoke(null, [allies, Pp(1871, 1), 3, 4])!, 2);
Check("target.raw-hp", pickTarget.Invoke(null, [capped, Pp(1871, 1), 1, -1])!, 3);
Check("target.preheal-cap-and-index-tie", pickTarget.Invoke(null, [capped, Pp(1605, 1), 1, -1])!, 2);
Check("target.no-plan", pickTarget.Invoke(null, [allies, Pp(19, 1), 1, 4])!, -1);

void CheckTargets(string name, string expected, params (int Index, object Plan)[] entries)
{
    var healers = Array.CreateInstance(healer, entries.Length);
    for (int index = 0; index < entries.Length; index++)
        healers.SetValue(Activator.CreateInstance(healer, entries[index].Index, entries[index].Plan), index);
    var result = (ITuple)pickPpTargets.Invoke(null, [allies, healers, 4])!;
    Check("targets." + name, $"{result[0]}/{result[1]}", expected);
}

CheckTargets("sketch-at-five", "3/4", (1, Pp(3748, 5, sketch: 4)));
CheckTargets("sketch-extra-cost", "3/-1", (1, Pp(3748, 5, true, 4)));
CheckTargets("sketch-duplicates-primary", "3/-1", (1, Pp(3748, 5, sketch: 3)));
CheckTargets("sketch-is-healer", "3/-1", (1, Pp(3748, 5, sketch: 1)));
CheckTargets("sketch-is-dead", "3/-1", (1, Pp(3748, 5, sketch: 5)));
CheckTargets("first-applicable-healer", "4/-1", (1, Pp(2647, 2)), (1, Pp(1871, 1)));
CheckTargets("skip-dead-healer", "3/-1", (5, Pp(2647, 2)), (1, Pp(1871, 1)));
CheckTargets("skip-inapplicable-plan", "3/-1", (1, Pp(19, 1)), (1, Pp(1871, 1)));
CheckTargets("no-eligible-healer", "-1/-1", (5, Pp(1871, 1)));

var parse = policy.GetMethod("Plan")!;
var descriptions = Path.Combine(Path.GetDirectoryName(dll)!, "data", "skill_desc.json");
using var catalog = JsonDocument.Parse(File.ReadAllBytes(descriptions));
int descriptionsChecked = 0;
foreach (var row in catalog.RootElement.EnumerateObject().OrderBy(item => item.Name, StringComparer.Ordinal))
{
    foreach (string field in new[] { "desc", "desc2" })
    {
        if (!row.Value.TryGetProperty(field, out var value) || string.IsNullOrWhiteSpace(value.GetString())) continue;
        var parsed = parse.Invoke(null, [value.GetString()])!;
        int selected = (int)pickTarget.Invoke(null, [allies, parsed, 1, 4])!;
        Console.WriteLine($"{row.Name}.{field}={parsed}/{selected}");
        descriptionsChecked++;
    }
}
if (descriptionsChecked == 0) throw new InvalidOperationException("Empty skill catalog");
Console.WriteLine($"Checked {descriptionsChecked} skill descriptions");

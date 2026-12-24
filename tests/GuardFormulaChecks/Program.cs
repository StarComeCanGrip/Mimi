using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

string output = Path.GetFullPath(args[0]);
AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    string path = Path.Combine(output, name.Name + ".dll");
    return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
};
var assembly = Assembly.LoadFrom(Path.Combine(output, "Mimi.dll"));
var observer = assembly.GetType("MxClient.Core.Combat.GuardFormulaObserver", true)!;
var policy = assembly.GetType("MxClient.Core.Combat.Recovered.GuardSkillPolicy", true)!;
const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
MethodInfo Find(string oldName, string newName) => observer.GetMethod(oldName, flags) ?? observer.GetMethod(newName, flags)!;
MethodInfo supports = Find("Supports", "Supports");
MethodInfo onMiss = Find("WRDgsS3mOjd", "CanActivateOnMiss");
MethodInfo duration = Find("SrYgsvZtEsI", "GetDefaultDuration");
MethodInfo policyDuration = policy.GetMethod("Wq7HoPIJbaZ", flags)!;
var inputs = new SortedSet<uint>(Enumerable.Range(0, ushort.MaxValue + 1).Select(value => (uint)value));
inputs.UnionWith([65536, 65537, int.MaxValue, 0x80000000, uint.MaxValue - 1, uint.MaxValue]);
var random = new Random(7891);
for (int i = 0; i < 2048; i++) inputs.Add((uint)random.NextInt64(65538, uint.MaxValue));
var results = new List<object?[]>();
foreach (uint skill in inputs)
{
    object[] argument = [skill];
    results.Add([skill, supports.Invoke(null, argument), onMiss.Invoke(null, argument), duration.Invoke(null, argument), policyDuration.Invoke(null, argument)]);
}
File.WriteAllText(args[1], JsonSerializer.Serialize(new
{
    inputs = inputs.Count,
    observations = inputs.Count * 4,
    columns = new[] { "skill", "supports", "canActivateOnMiss", "defaultDuration", "policyDuration" },
    results
}));
Console.WriteLine($"Recorded {inputs.Count * 4} actual lookup results over {inputs.Count} skill inputs.");

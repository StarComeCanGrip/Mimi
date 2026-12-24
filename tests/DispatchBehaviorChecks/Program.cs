using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

string directory = Path.GetFullPath(args[0]);
AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
};
var app = Assembly.LoadFrom(Path.Combine(directory, "Mimi.dll"));
var results = new List<object>();
const string policy = "MxClient.Core.Behavior.RecoveryPolicy";
void Observe(string type, string method, params object?[] arguments)
{
    object? value = null; string? error = null;
    try
    {
        value = app.GetType(type, true)!.GetMethod(method, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, arguments);
        if (value is Enum) value = Convert.ToInt32(value);
    }
    catch (TargetInvocationException exception) { error = exception.InnerException!.GetType().FullName; }
    results.Add(new { type, method, arguments, value, error });
}
foreach (byte combat in new byte[] { 0, 1, 2, 3, 17, 21, 255 })
foreach (uint rival in new uint[] { 0, 799999, 800000, 1048575, 1048576, 9999999, 10000000, uint.MaxValue })
{
    Observe(policy, "IsWildBattle", combat, rival);
    foreach (bool routine in new[] { false, true })
    {
        Observe(policy, "IsLadderOrFree", combat, rival, routine);
        foreach (int vip in new[] { -1, 0, 1, 2 })
        foreach (bool imitate in new[] { false, true }) Observe(policy, "PlanMatchRecovery", combat, rival, routine, vip, imitate);
    }
}
foreach (bool inBattle in new[] { false, true })
foreach (bool ready in new[] { false, true })
foreach (ushort scene in new ushort[] { 0, 1, 57, 65535 })
foreach (ushort hospital in new ushort[] { 0, 57, 65535 }) Observe(policy, "PlanHospital", inBattle, ready, scene, hospital);
foreach (int bits in Enumerable.Range(0, 32))
foreach (long ended in new[] { 0L, 1, 10000, long.MinValue, long.MaxValue })
foreach (long now in new[] { -1L, 0, 1499, 1500, 10000, 10001, long.MinValue, long.MaxValue })
    Observe(policy, "ShouldAutoRecover", (bits & 1) != 0, (bits & 2) != 0, (bits & 4) != 0, (bits & 8) != 0, ended, now, 1500, 10000, (bits & 16) != 0);
foreach (bool mine in new[] { false, true })
foreach (string? name in new string?[] { null, "", "  ", " 小洛克 ", "a\r\nb", "😀", "()", "0" })
foreach (uint uin in new uint[] { 0, 1, 10000000, uint.MaxValue })
foreach (string? rank in new string?[] { null, "", "  ", " 黄金 ", "a\r\nb" })
    Observe("MxClient.Core.Combat.Recovered.BattlePlayerNameFormatter", "Format", mine, name, uin, rank);
File.WriteAllText(args[1], JsonSerializer.Serialize(new { observations = results.Count, results }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Recorded {results.Count} recovery-policy and name-formatting cases.");

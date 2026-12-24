using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

string directory = Path.GetFullPath(args[0]);
AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
};
var assembly = Assembly.LoadFrom(Path.Combine(directory, "Mimi.dll"));
var parser = ParserCases.Run(assembly);
var downloads = await AngelDownloadCases.Run(assembly);
var offline = new List<object>();
const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
var self = assembly.GetType("MxClient.Core.Update.SelfUpdate", true)!;
var manifest = self.GetMethod("GetManifestTextAsync", flags) ?? self.GetMethod("trDyZ1uCHXZ", flags)!;
var updates = assembly.GetType("MxClient.Core.Server.MimiUpdateClient", true)!;
foreach (bool canceled in new[] { false, true })
foreach (string? channel in new string?[] { null, "stable", "test + 中文" })
{
    var token = new CancellationToken(canceled);
    foreach (var item in new (string Name, MethodInfo Method, object?[] Arguments)[]
    {
        ("self-manifest", manifest, [channel, token]),
        ("manifest", updates.GetMethod("FetchManifestAsync", flags)!, [channel, 1, token]),
        ("download", updates.GetMethods(flags).Single(m => m.Name == "DownloadAsync" && m.GetParameters().Length == 4), [null, null, null, token])
    })
    {
        string? error = null, reason = null; object? result = null;
        try
        {
            var task = (Task)item.Method.Invoke(null, item.Arguments)!;
            await task.WaitAsync(TimeSpan.FromSeconds(5));
            result = task.GetType().GetProperty("Result")!.GetValue(task);
        }
        catch (Exception ex)
        {
            if (ex is TargetInvocationException invocation) ex = invocation.InnerException!;
            error = ex.GetType().FullName;
            reason = ex.GetType().GetProperty("Reason")?.GetValue(ex)?.ToString();
            if (ex is TimeoutException) throw;
        }
        if (item.Name == "self-manifest" && (error != null || result != null)) throw new Exception("Disabled self update did not return null.");
        if (item.Name != "self-manifest" && reason != "DISABLED") throw new Exception("Operator update boundary was not disabled.");
        offline.Add(new { item.Name, canceled, channel, error, reason, result });
    }
}
File.WriteAllText(args[1], JsonSerializer.Serialize(new
{
    parserCases = parser.Count, angelDownloadCases = downloads.Count, operatorDisabledCases = offline.Count,
    scope = "Actual loaded assemblies. Parser inputs and Angel downloads use controlled in-memory HTTP responses; operator services remain disabled.",
    parser, downloads, offline
}, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Checked {parser.Count} parser inputs, {downloads.Count} actual Angel download scenarios, {offline.Count} disabled-service calls.");

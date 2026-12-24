using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using MxClient.Core.Combat;
using MxClient.Core.Media;

if (args.Length != 3)
{
    Console.Error.WriteLine("Usage: ExportBattleVideo <app-directory> <replay.jsonl> <output.mp4>");
    return 2;
}
string app = Path.GetFullPath(args[0]);
AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    string path = Path.Combine(app, name.Name + ".dll");
    return File.Exists(path) ? Assembly.LoadFrom(path) : null;
};
var clock = Stopwatch.StartNew();
var catalog = CombatCatalog.Load(Path.Combine(app, "data"));
string output = Path.GetFullPath(args[2]);
Directory.CreateDirectory(Path.GetDirectoryName(output)!);
int last = -1;
var result = OfflineBattleVideoExporter.Export(args[1], output, catalog,
    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji", "icons"),
    CancellationToken.None, percent => { if (percent / 10 != last) { last = percent / 10; Console.WriteLine($"Rendering: {percent}%"); } });
string report = JsonSerializer.Serialize(new { source = Path.GetFileName(args[1]), output, result,
    generationSeconds = clock.Elapsed.TotalSeconds, bytes = new FileInfo(output).Length }, new JsonSerializerOptions { WriteIndented = true });
File.WriteAllText(Path.ChangeExtension(output, ".json"), report);
Console.WriteLine(report);
return 0;

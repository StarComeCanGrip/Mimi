using System.Reflection;
using System.Text.Json;
using MxClient.Core.Media;

internal static partial class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        CheckPanel();
        CheckBattleSelection();
        if (args.Length == 1 && args[0] == "--selection-only") return;
        SynchronizationContext.SetSynchronizationContext(null);
        CheckExports(args).GetAwaiter().GetResult();
    }

    private static void CheckPanel()
    {
        var type = typeof(FastReplayVideoExporter).Assembly.GetType("MxClient.UI.Recovered.BattleRecordingPanel")!;
        using var panel = (Control)Activator.CreateInstance(type, false, true, true, true, false, false, 1)!;
        type.GetMethod("SetFiles")!.Invoke(panel, new object[] { new List<(string, string)> { ("sample", "sample.jsonl") }, "sample.jsonl" });
        Button Button(string field) => (Button)type.GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(panel)!;
        type.GetMethod("SetVideoExporting")!.Invoke(panel, new object[] { true });
        if (!Button("_stopButton").Enabled || Button("_exportVideoButton").Enabled || Button("_playButton").Enabled)
            throw new Exception("Export UI must allow cancellation and disable conflicting actions");
        type.GetMethod("SetVideoExporting")!.Invoke(panel, new object[] { false });
        if (Button("_stopButton").Enabled || !Button("_exportVideoButton").Enabled)
            throw new Exception("Export UI did not recover");
    }

    private static async Task CheckExports(string[] args)
    {
        string source = Path.GetFullPath(args[0]), directory = Path.GetFullPath(args[1]);
        Directory.CreateDirectory(directory);
        string destination = Path.Combine(directory, "cancel-preserves-existing.mp4");
        byte[] existing = { 1, 2, 3, 4 };
        await File.WriteAllBytesAsync(destination, existing);
        using var stop = new CancellationTokenSource();
        bool generating = false;
        var progress = new InlineProgress(message =>
        {
            if (message.Contains("%")) { generating = true; stop.Cancel(); }
        });
        bool cancelled = false;
        try { await FastReplayVideoExporter.ExportAsync(source, destination, false, stop.Token, progress); }
        catch (OperationCanceledException) { cancelled = true; }
        if (!generating || !cancelled || !(await File.ReadAllBytesAsync(destination)).SequenceEqual(existing)
            || Directory.EnumerateFiles(directory, ".mimi-export-*").Any())
            throw new Exception("Cancellation must preserve existing output and clean partials");

        // Reusing the same profile after cancellation also checks child-process cleanup.
        await FastReplayVideoExporter.ExportAsync(source, destination, false, CancellationToken.None);
        string mirrored = Path.Combine(directory, "mirrored.mp4");
        await FastReplayVideoExporter.ExportAsync(source, mirrored, true, CancellationToken.None);
        using var normal = JsonDocument.Parse(File.ReadAllText(Path.ChangeExtension(destination, ".json")));
        using var mirror = JsonDocument.Parse(File.ReadAllText(Path.ChangeExtension(mirrored, ".json")));
        var first = normal.RootElement.GetProperty("teams");
        var second = mirror.RootElement.GetProperty("teams");
        if (first[0][0].GetProperty("id").GetInt32() != second[1][0].GetProperty("id").GetInt32()
            || first[1][0].GetProperty("id").GetInt32() != second[0][0].GetProperty("id").GetInt32())
            throw new Exception("Mirrored export did not swap teams");
        int Result(JsonDocument document) => document.RootElement.GetProperty("audit").EnumerateArray()
            .Single(entry => entry.TryGetProperty("result", out _)).GetProperty("result").GetInt32();
        if (Result(normal) + Result(mirror) != 3)
            throw new Exception("Mirrored export did not swap victory and defeat");

        string incomplete = Path.Combine(directory, "incomplete.jsonl");
        File.WriteAllText(incomplete, File.ReadLines(source).First(line => line.Contains("0x0B0001")));
        bool rejected = false;
        try { await FastReplayVideoExporter.ExportAsync(incomplete, destination, false, CancellationToken.None); }
        catch (InvalidDataException) { rejected = true; }
        if (!rejected) throw new Exception("Incomplete recording accepted");
        var report = new { panel = true, cancellation = true, existingOutputPreserved = true,
            partialsCleaned = true, exportAfterCancellation = true, mirroredTeams = true, mirroredResult = true, incompleteRejected = true };
        string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(Path.Combine(directory, "checks.json"), json);
        Console.WriteLine(json);
    }

    private sealed class InlineProgress(Action<string> action) : IProgress<string>
    {
        public void Report(string value) => action(value);
    }
}

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MxClient.Core.Replay;

namespace MxClient.Core.Media;

public static class FastReplayVideoExporter
{
    private static readonly SemaphoreSlim ExportLock = new(1, 1);

    public static Task ExportAsync(string recording, string destination, bool mirror,
        CancellationToken cancellation, IProgress<string>? progress = null) =>
        RunExportAsync(destination, cancellation, progress,
            () => NativeReplayPlanBuilder.Build(recording, GameData.DefaultDataDirectory, mirror, cancellation));

    internal static Task ExportBattleAsync(ReplayRecording.Battle battle, string destination, bool mirror,
        CancellationToken cancellation, IProgress<string>? progress) =>
        RunExportAsync(destination, cancellation, progress,
            () => NativeReplayPlanBuilder.BuildBattle(battle, GameData.DefaultDataDirectory, mirror, cancellation));

    private static async Task RunExportAsync(string destination, CancellationToken cancellation,
        IProgress<string>? progress, Func<string> buildPlan)
    {
        if (!await ExportLock.WaitAsync(0, cancellation).ConfigureAwait(false)) throw new IOException("已有视频正在导出");
        try
        {
            await ExportCoreAsync(destination, cancellation, progress, buildPlan).ConfigureAwait(false);
        }
        finally { ExportLock.Release(); }
    }

    private static async Task ExportCoreAsync(string destination, CancellationToken cancellation,
        IProgress<string>? progress, Func<string> buildPlan)
    {
        string work = Path.Combine(Path.GetTempPath(), "MimiReplayVideo", Guid.NewGuid().ToString("N"));
        try
        {
            string runtime = Path.Combine(AppContext.BaseDirectory, "replay-video");
            string python = Path.Combine(runtime, "python", "python.exe");
            if (!File.Exists(python) || !File.Exists(Path.Combine(runtime, "ReplayVideoWorker.exe")))
                throw new IOException("视频导出组件不完整，请使用完整程序目录");
            Directory.CreateDirectory(work);
            progress?.Report("正在读取选中的录像");
            string plan = await Task.Run(buildPlan, cancellation).ConfigureAwait(false);
            string planPath = Path.Combine(work, "plan.json");
            await File.WriteAllTextAsync(planPath, plan, cancellation).ConfigureAwait(false);
            string temporary = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(destination))!,
                ".mimi-export-" + Guid.NewGuid().ToString("N") + ".mp4");
            var start = CreateWorker(runtime, python, temporary, planPath);
            progress?.Report("正在准备视频素材");
            using var process = Process.Start(start) ?? throw new IOException("无法启动视频导出组件");
            Task<string> errors = process.StandardError.ReadToEndAsync();
            using var stop = cancellation.Register(() => StopWorker(process));
            try
            {
                while (await process.StandardOutput.ReadLineAsync(cancellation).ConfigureAwait(false) is { } line)
                {
                    if (line.StartsWith("STATUS ", StringComparison.Ordinal)) progress?.Report(line[7..]);
                    if (line.StartsWith("PROGRESS ", StringComparison.Ordinal)) progress?.Report("正在生成视频：" + line[9..] + "%");
                }
                await process.WaitForExitAsync(cancellation).ConfigureAwait(false);
                cancellation.ThrowIfCancellationRequested();
                string error = await errors.ConfigureAwait(false);
                if (process.ExitCode != 0 || !File.Exists(temporary))
                    throw new IOException("导出组件失败：" + (error.Split('\n', StringSplitOptions.RemoveEmptyEntries).LastOrDefault()?.Trim() ?? "未生成视频文件"));
                ReplayVideoPublication.Publish(temporary, destination, cancellation);
            }
            finally
            {
                StopWorker(process);
                await process.WaitForExitAsync().ConfigureAwait(false);
                foreach (string extension in new[] { ".mp4", ".partial.mp4", ".json", ".partial.json", ".timing.json" })
                    ReplayVideoPublication.TryDelete(Path.ChangeExtension(temporary, extension));
            }
        }
        finally
        {
            ReplayVideoPublication.TryDelete(Path.Combine(work, "plan.json"));
            try { Directory.Delete(work); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static void StopWorker(Process process)
    {
        try { if (!process.HasExited) process.Kill(entireProcessTree: true); }
        catch (InvalidOperationException) { }
        catch (System.ComponentModel.Win32Exception) when (process.HasExited) { }
    }

    private static ProcessStartInfo CreateWorker(string runtime, string python, string temporary, string planPath)
    {
        var start = new ProcessStartInfo(python)
        {
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true,
            RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8, WorkingDirectory = runtime
        };
        foreach (string argument in new[] { "-u", Path.Combine(runtime, "export_fast.py"), temporary,
            "--plan", planPath, "--cache", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Mimi", "ReplayVideo") })
            start.ArgumentList.Add(argument);
        start.Environment["PYTHONIOENCODING"] = "utf-8";
        return start;
    }
}

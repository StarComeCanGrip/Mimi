using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Media;

public static class FastReplayVideoExporter
{
    private static readonly SemaphoreSlim ExportLock = new(1, 1);

    public static async Task ExportAsync(string recording, string destination, bool mirror,
        CancellationToken cancellation, IProgress<string>? progress = null)
    {
        if (!await ExportLock.WaitAsync(0, cancellation).ConfigureAwait(false)) throw new IOException("已有视频正在导出");
        string work = Path.Combine(Path.GetTempPath(), "MimiReplayVideo", Guid.NewGuid().ToString("N"));
        try
        {
            string runtime = Path.Combine(AppContext.BaseDirectory, "replay-video");
            string python = Path.Combine(runtime, "python", "python.exe");
            if (!File.Exists(python) || !File.Exists(Path.Combine(runtime, "ReplayVideoWorker.exe")))
                throw new IOException("视频导出组件不完整，请使用完整程序目录");
            Directory.CreateDirectory(work);
            progress?.Report("正在读取选中的录像");
            string plan = await Task.Run(() => NativeReplayPlanBuilder.Build(recording,
                GameData.DefaultDataDirectory, mirror, cancellation), cancellation).ConfigureAwait(false);
            string planPath = Path.Combine(work, "plan.json");
            await File.WriteAllTextAsync(planPath, plan, cancellation).ConfigureAwait(false);
            string temporary = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(destination))!,
                ".mimi-export-" + Guid.NewGuid().ToString("N") + ".mp4");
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
            progress?.Report("正在准备视频素材");
            using var process = Process.Start(start) ?? throw new IOException("无法启动视频导出组件");
            Task<string> errors = process.StandardError.ReadToEndAsync();
            using var stop = cancellation.Register(() => { if (!process.HasExited) process.Kill(entireProcessTree: true); });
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
                File.Move(temporary, destination, overwrite: true);
                foreach (string extension in new[] { ".json", ".timing.json" })
                    File.Move(Path.ChangeExtension(temporary, extension), Path.ChangeExtension(destination, extension), overwrite: true);
            }
            finally
            {
                if (!process.HasExited) process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync().ConfigureAwait(false);
                foreach (string extension in new[] { ".mp4", ".partial.mp4", ".json", ".partial.json", ".timing.json" })
                    File.Delete(Path.ChangeExtension(temporary, extension));
            }
        }
        finally
        {
            if (Directory.Exists(work)) Directory.Delete(work, recursive: true);
            ExportLock.Release();
        }
    }
}

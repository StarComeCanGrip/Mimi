using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace MxClient.Core.Media;

internal static class ReplayVideoPublication
{
    internal static void Publish(string temporary, string destination, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var files = new[]
        {
            (Source: Path.ChangeExtension(temporary, ".json"), Target: Path.ChangeExtension(destination, ".json")),
            (Source: Path.ChangeExtension(temporary, ".timing.json"), Target: Path.ChangeExtension(destination, ".timing.json")),
            (Source: temporary, Target: destination)
        };
        foreach (var file in files)
        {
            if (!File.Exists(file.Source)) throw new IOException("导出组件未生成完整的视频与附属文件");
            if (Directory.Exists(file.Target)) throw new IOException("导出目标已被目录占用：" + file.Target);
        }

        var published = new Stack<(string Target, string? Backup)>(files.Length);
        try
        {
            foreach (var file in files)
            {
                cancellation.ThrowIfCancellationRequested();
                string? backup = null;
                if (File.Exists(file.Target))
                {
                    backup = file.Source + ".backup";
                    File.Replace(file.Source, file.Target, backup);
                }
                else File.Move(file.Source, file.Target);
                published.Push((file.Target, backup));
            }
        }
        catch (Exception failure)
        {
            var errors = new List<Exception> { failure };
            while (published.TryPop(out var file))
            {
                try
                {
                    if (file.Backup == null) File.Delete(file.Target);
                    else File.Move(file.Backup, file.Target, overwrite: true);
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                {
                    errors.Add(new IOException("恢复失败，请检查：" + (file.Backup ?? file.Target), error));
                }
            }
            if (errors.Count > 1) throw new AggregateException("导出中断，部分文件未能恢复", errors);
            throw;
        }
        foreach (var file in published)
            if (file.Backup != null) TryDelete(file.Backup);
    }

    internal static void TryDelete(string path)
    {
        try { File.Delete(path); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}

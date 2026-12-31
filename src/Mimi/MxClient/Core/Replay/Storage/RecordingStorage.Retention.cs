using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;

namespace MxClient.Core.Replay;

internal sealed partial record RecordingStorage
{
    internal static bool IsAutomaticVideo(FileInfo file, bool allowLegacy)
    {
        if ((file.Attributes & FileAttributes.ReparsePoint) != 0) return false;
        string[] parts = Path.GetFileNameWithoutExtension(file.Name).Split('_');
        if (parts.Length is not (3 or 4)) return false;
        if (parts[0] is not ("天机天梯" or "天机对战" or "天机回放" or "米米天梯" or "米米对战" or "米米回放")) return false;
        if (!DateTime.TryParseExact(parts[1] + "_" + parts[2], "yyyyMMdd_HHmmss", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _)) return false;
        return parts.Length == 3 ? allowLegacy : Guid.TryParseExact(parts[3], "N", out _);
    }

    internal static void TrimVideos(string directory, long limit)
    {
        if (!Directory.Exists(directory)) return;
        using var mutex = new Mutex(false, TrimMutex);
        try { if (!mutex.WaitOne(5000)) return; }
        catch (AbandonedMutexException) { }
        try
        {
            bool legacy = SameFolder(directory, Default.VideoDirectory);
            var options = new EnumerationOptions { AttributesToSkip = FileAttributes.ReparsePoint };
            var videos = new DirectoryInfo(directory).EnumerateFiles("*.mp4", options)
                .Where(file => IsAutomaticVideo(file, legacy))
                .OrderBy(file => file.LastWriteTimeUtc).ThenBy(file => file.Name, StringComparer.Ordinal)
                .Select(file => (file.FullName, file.Length)).ToList();
            long total = videos.Sum(video => video.Length);
            foreach (var video in videos)
            {
                if (total <= limit) break;
                try
                {
                    using var exclusive = new FileStream(video.FullName, FileMode.Open, FileAccess.ReadWrite,
                        FileShare.None, 1, FileOptions.DeleteOnClose);
                }
                catch (FileNotFoundException) { }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException) { continue; }
                total -= video.Length;
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        finally { mutex.ReleaseMutex(); }
    }
}

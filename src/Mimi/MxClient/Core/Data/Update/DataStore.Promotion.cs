using System;
using System.Globalization;
using System.IO;
using MxClient.Core.Combat;

namespace MxClient.Core.Data.Update;

public sealed partial class DataStore
{
    public string? QuarantineNext(string reason)
    {
        lock (writeLock) return Quarantine(NextDir, "next.bad-", reason);
    }

    private string? Quarantine(string directory, string prefix, string reason)
    {
        if (!Directory.Exists(directory)) return null;
        string stamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
        string path = Path.Combine(Root, prefix + stamp);
        string destination = path;
        for (int suffix = 1; Directory.Exists(destination); suffix++)
            destination = path + "-" + suffix.ToString(CultureInfo.InvariantCulture);
        try { Directory.Move(directory, destination); }
        catch (IOException) { return null; }
        catch (UnauthorizedAccessException) { return null; }

        try
        {
            string entry = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture) + " " + reason;
            File.AppendAllText(Path.Combine(destination, "quarantine.txt"), entry + Environment.NewLine);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return destination;
    }

    public PromoteResult PromoteIfReady()
    {
        lock (writeLock)
        {
            try { return PromotePendingDirectory(); }
            catch (Exception error) { return new(PromoteOutcome.Rejected, "切换失败: " + error.Message); }
        }
    }

    private PromoteResult PromotePendingDirectory()
    {
        if (!Directory.Exists(NextDir)) return new(PromoteOutcome.None, "没有待切换数据");
        var pending = ReadNextManifest(out string? error);
        if (pending == null) return RejectPending(error ?? "next 缺少 manifest.json", null);
        if (pending.SchemaVersion != DataManifest.CurrentSchemaVersion)
            return new(PromoteOutcome.Blocked, $"数据版本 {pending.SchemaVersion} 需要更新奶龙，保留旧数据", pending);
        var current = ReadCurrentManifest(out _);
        if (current != null && current.SchemaVersion != DataManifest.CurrentSchemaVersion)
            return new(PromoteOutcome.Blocked, $"当前数据版本 {current.SchemaVersion} 需要更新奶龙，不切换", pending);
        if (!VerifyDataDir(NextDir, pending, out error))
            return RejectPending(error ?? "next 校验失败", pending);

        bool hasCurrent = Directory.Exists(CurrentDir);
        bool keepCurrent = hasCurrent && CanLoadCatalog(CurrentDir);
        var baseline = keepCurrent ? TryCountsForDirectory(CurrentDir) : null;
        string? violation = DataUpdatePolicy.Check(pending.Counts, baseline, pending.Counts.Weathers);
        if (violation != null) return RejectPending(violation, pending);

        if (keepCurrent)
        {
            if (!DeleteStagingDirectory(PrevDir))
                return new(PromoteOutcome.Rejected, "无法清理 prev，保留 current 和 next", pending);
            Directory.Move(CurrentDir, PrevDir);
        }
        else if (hasCurrent && Quarantine(CurrentDir, "current.bad-", "current 不可加载，切换时隔离") == null)
        {
            return new(PromoteOutcome.Rejected, "current 不可加载且无法隔离，保留 next", pending);
        }

        try { Directory.Move(NextDir, CurrentDir); }
        catch (Exception failure)
        {
            if (!keepCurrent) return new(PromoteOutcome.Rejected, "切换到 current 失败: " + failure.Message, pending);
            try { Directory.Move(PrevDir, CurrentDir); }
            catch (Exception rollback)
            {
                return new(PromoteOutcome.Rejected, $"切换到 current 失败: {failure.Message}；恢复 prev 失败: {rollback.Message}", pending);
            }
            return new(PromoteOutcome.RolledBack, "切换到 current 失败，已回滚: " + failure.Message, pending);
        }

        string version = string.IsNullOrWhiteSpace(pending.SourceVersion) ? "?" : pending.SourceVersion;
        return new(PromoteOutcome.Promoted, $"已切换到新数据（版本 {version}）", pending);
    }

    private PromoteResult RejectPending(string reason, DataManifest? manifest)
    {
        QuarantineNext(reason);
        return new(PromoteOutcome.Rejected, reason, manifest);
    }

    private static bool CanLoadCatalog(string directory)
    {
        if (!IsDataDirComplete(directory, out _)) return false;
        try
        {
            var catalog = CombatCatalog.Load(directory);
            return catalog.SkillCount != 0 && catalog.SpiritCount != 0 && ValidateCodexFiles(directory, out _);
        }
        catch { return false; }
    }
}

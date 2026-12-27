using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using MxClient.Core.Combat;

namespace MxClient.Core.Data.Update;

public sealed partial class DataStore
{
    private static readonly Lazy<DataStore> DefaultStore = new(() => new DataStore(
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji", "data")));
    private readonly object writeLock = new();

    public static DataStore Default => DefaultStore.Value;

    public string Root { get; }

    public string CurrentDir => Path.Combine(Root, "current");

    public string NextDir => Path.Combine(Root, "next");

    public string PrevDir => Path.Combine(Root, "prev");

    public string SourceDir => Path.Combine(Root, "source");

    public string StatePath => Path.Combine(Root, "update-state.json");

    public string LogPath => Path.Combine(Root, "update.log");

    public static IReadOnlyList<string> DataFileNames => CombatTableWriter.FileNames;

    public DataStore(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root, "root");
        Root = Path.GetFullPath(root);
    }

    public static string Sha256File(string path)
    {
        using FileStream source = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536);
        return Convert.ToHexString(SHA256.HashData(source));
    }

    public static string Sha256Bytes(ReadOnlySpan<byte> bytes)
    {
        return Convert.ToHexString(SHA256.HashData(bytes));
    }

    public DataManifest? ReadManifest(string dir, out string? error)
    {
        return DataManifest.TryRead(dir, out error);
    }

    public DataManifest? ReadCurrentManifest(out string? error)
    {
        return DataManifest.TryRead(CurrentDir, out error);
    }

    public DataManifest? ReadNextManifest(out string? error)
    {
        return DataManifest.TryRead(NextDir, out error);
    }

    public bool HasPendingNext()
    {
        try { return Directory.Exists(NextDir) && Directory.EnumerateFileSystemEntries(NextDir).Any(); }
        catch (IOException) { return false; }
        catch (UnauthorizedAccessException) { return false; }
    }

    public string? PendingNote()
    {
        if (!HasPendingNext()) return null;
        var manifest = ReadNextManifest(out _);
        return manifest != null && manifest.SchemaVersion != DataManifest.CurrentSchemaVersion
            ? "请更新奶龙" : "数据待重启";
    }

    private static bool VerifyFileHashes(string directory, DataManifest manifest, out string? error)
    {
        error = null;
        var names = DataFileNames.AsEnumerable();
        if (manifest.Files.ContainsKey(CombatTableWriter.CombatItemsFile))
            names = names.Append(CombatTableWriter.CombatItemsFile);
        foreach (string name in names)
        {
            if (!manifest.Files.TryGetValue(name, out string? hash) || string.IsNullOrWhiteSpace(hash))
            {
                error = "manifest 缺少 " + name + " 的哈希";
                return false;
            }
            string path = Path.Combine(directory, name);
            if (!File.Exists(path))
            {
                error = "缺少 " + name;
                return false;
            }
            if (!string.Equals(Sha256File(path), hash, StringComparison.OrdinalIgnoreCase))
            {
                error = name + " 哈希不符";
                return false;
            }
        }
        return true;
    }

    public static bool VerifyDataDir(string dir, DataManifest manifest, out string? error)
    {
        error = null;
        if (manifest.SchemaVersion != DataManifest.CurrentSchemaVersion)
        {
            error = $"schemaVersion={manifest.SchemaVersion}，本客户端只支持 {DataManifest.CurrentSchemaVersion}";
            return false;
        }
        if (string.IsNullOrWhiteSpace(manifest.SourceSha256) || manifest.SourceSha256.Length != 64)
        {
            error = "manifest 缺少有效的 sourceSha256";
            return false;
        }
        if (!VerifyFileHashes(dir, manifest, out error)) return false;
        try
        {
            CombatCatalog catalog = CombatCatalog.Load(dir);
            ManifestCounts counts = manifest.Counts;
            if (catalog.SkillRows != counts.Skills || catalog.SkillCount != counts.SkillIds
                || catalog.SpiritRows != counts.Spirits || catalog.SpiritCount != counts.SpiritIds
                || catalog.ItemCount != counts.Items || catalog.WeatherCount != counts.Weathers)
            {
                error = "数据条数与 manifest 不符";
                return false;
            }
            if (counts.SkillDesc <= 0 || counts.Talents <= 0)
            {
                error = "manifest 的 skillDesc/talents 条数无效";
                return false;
            }
            foreach (var (file, expected) in new[] { ("skill_desc.json", counts.SkillDesc), ("talents.json", counts.Talents) })
                if (CountObjectEntries(Path.Combine(dir, file)) != expected)
                {
                    error = file + " 条数与 manifest 不符";
                    return false;
                }
            if (manifest.Files.ContainsKey(CombatTableWriter.CombatItemsFile)
                && CountArrayRows(Path.Combine(dir, CombatTableWriter.CombatItemsFile), out _) != counts.CombatItems)
            {
                error = "combat_items.json 条数与 manifest 不符";
                return false;
            }
            return true;
        }
        catch (Exception ex)
        {
            error = "数据库回读校验失败: " + ex.Message;
            return false;
        }
    }

    private static void WriteValidatedDirectory(string directory, CombatTables tables, DataManifest manifest)
    {
        CombatTableWriter.Write(tables, directory);
        manifest.SchemaVersion = DataManifest.CurrentSchemaVersion;
        if (string.IsNullOrWhiteSpace(manifest.GeneratedAt))
            manifest.GeneratedAt = DateTimeOffset.UtcNow.ToString("O");
        manifest.Counts = ManifestCounts.FromTables(tables);
        manifest.Files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string name in DataFileNames.Concat(new[] { CombatTableWriter.CombatItemsFile }))
            manifest.Files[name] = Sha256File(Path.Combine(directory, name));
        DataManifest.Write(directory, manifest);
        if (!VerifyDataDir(directory, manifest, out string? error))
            throw new InvalidDataException(error ?? "写后回读校验失败");
    }

    internal static string? ReplaceDirectory(string directory, CombatTables tables, DataManifest manifest, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        string stage = Path.Combine(Path.GetDirectoryName(directory)!, ".data-update-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(stage);
            if (Directory.Exists(directory)) CopyExistingFiles(directory, stage, cancellation);
            cancellation.ThrowIfCancellationRequested();
            WriteValidatedDirectory(stage, tables, manifest);
            cancellation.ThrowIfCancellationRequested();
            return CommitDirectory(stage, directory);
        }
        finally
        {
            if (Directory.Exists(stage)) Directory.Delete(stage, recursive: true);
        }
    }

    private static void CopyExistingFiles(string directory, string stage, CancellationToken cancellation)
    {
        foreach (string file in Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories))
        {
            cancellation.ThrowIfCancellationRequested();
            string destination = Path.Combine(stage, Path.GetRelativePath(directory, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }
    }

    private static string? CommitDirectory(string stage, string directory)
    {
        string? backup = null;
        if (Directory.Exists(directory))
        {
            backup = directory + "-backup-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N")[..8];
            Directory.Move(directory, backup);
        }
        try
        {
            Directory.Move(stage, directory);
            return backup;
        }
        catch
        {
            if (backup != null) Directory.Move(backup, directory);
            throw;
        }
    }

    public string? WriteNext(CombatTables tables, DataManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(tables);
        ArgumentNullException.ThrowIfNull(manifest);
        lock (writeLock)
        {
            string? stage = null;
            try
            {
                Directory.CreateDirectory(Root);
                stage = Path.Combine(Root, ".next-" + Guid.NewGuid().ToString("N"));
                WriteValidatedDirectory(stage, tables, manifest);
                if (Directory.Exists(NextDir))
                {
                    var pending = DataManifest.TryRead(NextDir);
                    if (pending != null && pending.SchemaVersion != DataManifest.CurrentSchemaVersion)
                        throw new InvalidDataException("已有更新版本的数据待切换，保留不动");
                    if (QuarantineNext("被新的 next 替换") == null)
                        throw new IOException("旧 next 无法隔离，放弃本次写入");
                }
                Directory.Move(stage, NextDir);
                stage = null;
                return null;
            }
            catch (Exception ex) { return ex.Message; }
            finally
            {
                if (stage != null) DeleteStagingDirectory(stage);
            }
        }
    }

    private static bool DeleteStagingDirectory(string directory)
    {
        try
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
            return true;
        }
        catch
        {
            return false;
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace MxClient.Core.Data.Update;

public sealed partial class DataStore
{
    private static readonly string[] DescriptionFiles = [CombatTableWriter.SkillDescFile, CombatTableWriter.TalentsFile];

    public static bool IsDataDirComplete(string? dir, out string? error)
    {
        error = null;
        if (string.IsNullOrWhiteSpace(dir)) error = "数据目录为空";
        else if (!Directory.Exists(dir)) error = "数据目录不存在: " + dir;
        else
        {
            try
            {
                foreach (string name in DataFileNames)
                {
                    var file = new FileInfo(Path.Combine(dir, name));
                    if (!file.Exists) error = "缺少 " + name;
                    else if (file.Length == 0) error = name + " 为空";
                    if (error != null) break;
                }
            }
            catch (Exception exception) { error = "数据目录不可读: " + exception.Message; }
        }
        return error == null;
    }

    public static bool ValidateJsonFiles(string? dir, out string? error) =>
        IsDataDirComplete(dir, out error) && ValidateTableShapes(dir!, DataFileNames, "JSON 不可读", out error);

    public static bool ValidateCodexFiles(string? dir, out string? error)
    {
        if (!string.IsNullOrWhiteSpace(dir)) return ValidateTableShapes(dir, DescriptionFiles, "图鉴 JSON 不可读", out error);
        error = "数据目录为空";
        return false;
    }

    private static bool ValidateTableShapes(string directory, IEnumerable<string> files, string failure, out string? error)
    {
        foreach (string name in files)
        {
            try
            {
                string path = Path.Combine(directory, name);
                if (!File.Exists(path))
                {
                    error = "缺少 " + name;
                    return false;
                }
                using var document = JsonDocument.Parse(File.ReadAllBytes(path));
                bool description = DescriptionFiles.Contains(name);
                if (document.RootElement.ValueKind == (description ? JsonValueKind.Object : JsonValueKind.Array)) continue;
                error = name + (description ? " 不是对象" : " 不是数组");
                return false;
            }
            catch (Exception exception)
            {
                error = $"{failure}: {name}: {exception.Message}";
                return false;
            }
        }
        error = null;
        return true;
    }

    public static ManifestCounts? TryCountsForDirectory(string dir)
    {
        if (!Directory.Exists(dir)) return null;
        var stored = DataManifest.TryRead(dir, out _)?.Counts;
        if (stored is { IsEmpty: false }) return stored;
        try
        {
            int skills = CountArrayRows(Path.Combine(dir, CombatTableWriter.SkillsFile), out int skillIds);
            int spirits = CountArrayRows(Path.Combine(dir, CombatTableWriter.SpiritsFile), out int spiritIds);
            return new ManifestCounts
            {
                Skills = skills,
                SkillIds = skillIds,
                Spirits = spirits,
                SpiritIds = spiritIds,
                Items = CountArrayRows(Path.Combine(dir, CombatTableWriter.ItemsFile), out _),
                Weathers = CountArrayRows(Path.Combine(dir, CombatTableWriter.WeathersFile), out _),
                SkillDesc = CountObjectEntries(Path.Combine(dir, CombatTableWriter.SkillDescFile)),
                Talents = CountObjectEntries(Path.Combine(dir, CombatTableWriter.TalentsFile))
            };
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            return null;
        }
    }

    private static int CountArrayRows(string path, out int uniqueIds)
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(path));
        var rows = document.RootElement;
        if (rows.ValueKind != JsonValueKind.Array) throw new InvalidDataException(Path.GetFileName(path) + " 不是数组");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows.EnumerateArray())
            if (row.ValueKind == JsonValueKind.Object && row.TryGetProperty("id", out var id)) ids.Add(id.GetRawText());
        uniqueIds = ids.Count;
        return rows.GetArrayLength();
    }

    private static int CountObjectEntries(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(path));
        if (document.RootElement.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException(Path.GetFileName(path) + " 不是对象");
        return document.RootElement.EnumerateObject().Count();
    }
}

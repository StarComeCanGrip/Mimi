using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using MxClient.Core.Combat;
using MxClient.Core.Data.Update;

namespace MxClient.Core;

public static class GameData
{
    private sealed record Snapshot(CombatCatalog? Catalog, Codex.Descriptions Descriptions, DataStore Store,
        string Directory, string Status, string Summary, string? Note = null)
    {
        internal string ShortStatus => Note == null ? Summary : Summary + " · " + Note;
    }

    private static readonly object LoadGate = new();
    private static readonly object StateGate = new();
    private static volatile Snapshot _state = new(null,
        new Codex.Descriptions(new Dictionary<string, Codex.SkillInfo>(), new Dictionary<string, Codex.TalentInfo>()),
        DataStore.Default, "", "未加载", "数据库未加载");

    public static CombatCatalog? Current => _state.Catalog;
    public static bool Ready => Current != null;
    public static string DefaultDataDirectory => Path.Combine(Path.GetDirectoryName(Environment.ProcessPath) ?? AppContext.BaseDirectory, "data");
    public static string SourceDir => _state.Directory;
    public static string StatusText => _state.Status;
    public static string StatusShort => _state.ShortStatus;
    public static string BaseShort => _state.Summary;
    public static string? UpdateNote => _state.Note;
    public static event Action? Changed;

    internal static Codex.Descriptions Descriptions => _state.Descriptions;

    internal static void ReplaceDescriptions(Codex.Descriptions descriptions)
    {
        lock (StateGate) _state = _state with { Descriptions = descriptions };
    }

    public static bool EnsureInitialized() => Ready || Initialize();

    public static bool Initialize(string? dataDir = null, bool force = false, DataStore? store = null)
    {
        bool loaded;
        lock (LoadGate)
        {
            if (Ready && !force) return true;
            store ??= DataStore.Default;
            string directory = dataDir ?? DefaultDataDirectory;
            try
            {
                directory = Path.GetFullPath(directory);
                var next = LoadSnapshot(directory, store, dataDir == null);
                lock (StateGate) _state = next;
                loaded = true;
            }
            catch (Exception error)
            {
                string message = $"加载失败: {Path.GetFileName(Path.TrimEndingDirectorySeparator(directory))}: {error.Message}";
                lock (StateGate)
                {
                    _state = Ready
                        ? _state with { Status = message, Note = "重新加载失败，沿用原资料" }
                        : new Snapshot(null, Descriptions, store, directory, message, "数据库加载失败");
                }
                loaded = false;
            }
        }
        NotifyChanged();
        return loaded;
    }

    private static Snapshot LoadSnapshot(string directory, DataStore store, bool useDefault)
    {
        var catalog = CombatCatalog.Load(directory);
        if (catalog.SkillCount == 0 || catalog.SpiritCount == 0)
            throw new InvalidDataException("技能表或精灵表为空");
        var descriptions = Codex.Read(directory);
        bool previous = useDefault && !IsSameDirectory(directory, store.CurrentDir) && IsSameDirectory(directory, store.PrevDir);
        string summary = previous ? $"已加载 · 上一代 {catalog.SkillRows:N0} 技能" : $"已加载 · {catalog.SkillRows:N0} 技能";
        bool hasOverrides = CombatTableWriter.FileNames.Any(name => File.Exists(Path.Combine(directory, name)));
        string status = summary + $" / {catalog.SpiritRows:N0} 精灵 · " + (hasOverrides ? "外部资料优先：" + directory : "内置数据库");
        return new Snapshot(catalog, descriptions, store, directory, status, summary);
    }

    public static void SetUpdateNote(string? note)
    {
        lock (StateGate)
        {
            var current = _state;
            string? pending = string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("TIANJI_DATA_DIR"))
                ? current.Store.PendingNote() : null;
            string? display = string.IsNullOrWhiteSpace(note) ? pending : note;
            if (string.IsNullOrWhiteSpace(display) && IsSameDirectory(current.Directory, current.Store.CurrentDir)
                && current.Store.ReadCurrentManifest(out _) is { SchemaVersion: not 1 })
                display = "请更新奶龙";
            if (!string.IsNullOrEmpty(pending) && display != pending) display += " · " + pending;
            _state = current with { Note = string.IsNullOrWhiteSpace(display) ? null : display };
        }
        NotifyChanged();
    }

    private static void NotifyChanged()
    {
        var subscribers = Changed;
        if (subscribers == null) return;
        foreach (Action subscriber in subscribers.GetInvocationList())
        {
            try { subscriber(); }
            catch (Exception error) { Trace.WriteLine(error.Message); }
        }
    }

    private static bool IsSameDirectory(string first, string second) =>
        string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
}

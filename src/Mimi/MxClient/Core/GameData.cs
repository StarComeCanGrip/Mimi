using System;
using System.IO;
using System.Linq;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.Core.Data.Update;

namespace MxClient.Core;

/// <summary>以内置资料为默认数据库，优先读取 EXE 旁 data 中的同名表。</summary>
public static class GameData
{
    private static readonly object SyncRoot;
    private static DataStore _store;

    public static CombatCatalog? Current { get; private set; }
    public static bool Ready => Current != null;

    // 单文件程序的程序集会解包到临时目录；用户编辑的 data 必须跟随实际 EXE。
    public static string DefaultDataDirectory => Path.Combine(Path.GetDirectoryName(Environment.ProcessPath) ?? AppContext.BaseDirectory, "data");
    public static string SourceDir { get; private set; }
    public static string StatusText { get; private set; }
    public static string StatusShort { get; private set; }
    public static string BaseShort { get; private set; }
    public static string? UpdateNote { get; private set; }
    public static event Action? Changed;

    public static bool EnsureInitialized() => Ready || Initialize();

    public static bool Initialize(string? dataDir = null, bool force = false, DataStore? store = null)
    {
        lock (SyncRoot)
        {
            if (Ready && !force)
                return true;

            _store = store ?? DataStore.Default;
            string directory = Path.GetFullPath(dataDir ?? DefaultDataDirectory);
            try
            {
                CombatCatalog catalog = CombatCatalog.Load(directory);
                if (catalog.SkillCount == 0 || catalog.SpiritCount == 0)
                    throw new InvalidDataException("技能表或精灵表为空");

                Codex.Load(directory);
                Current = catalog;
                SourceDir = directory;
                bool previousGeneration = dataDir == null
                    && !IsSameDirectory(directory, _store.CurrentDir)
                    && IsSameDirectory(directory, _store.PrevDir);
                BaseShort = previousGeneration
                    ? $"已加载 · 上一代 {catalog.SkillRows:N0} 技能"
                    : $"已加载 · {catalog.SkillRows:N0} 技能";
                bool hasOverrides = CombatTableWriter.FileNames.Any(name => File.Exists(Path.Combine(directory, name)));
                StatusText = BaseShort + $" / {catalog.SpiritRows:N0} 精灵 · "
                    + (hasOverrides ? "外部资料优先：" + directory : "内置数据库");
                UpdateNote = null;
                StatusShort = BaseShort;
                Changed?.Invoke();
                return true;
            }
            catch (Exception ex)
            {
                // 文件系统、JSON 和图鉴加载错误统一转换为启动界面可显示的状态。
                Current = null;
                SourceDir = directory;
                StatusText = "加载失败: " + Path.GetFileName(directory.TrimEnd(Path.DirectorySeparatorChar)) + ": " + ex.Message;
                StatusShort = "数据库加载失败";
                UpdateNote = null;
                BaseShort = StatusShort;
            }
            Changed?.Invoke();
            return false;
        }
    }

    public static void SetUpdateNote(string? note)
    {
        lock (SyncRoot)
        {
            // 旧更新状态仅用于兼容显示，不参与外置数据库的目录选择。
            string? pendingNote = GetPendingUpdateNote();
            string? displayNote = string.IsNullOrWhiteSpace(note) ? pendingNote : note;
            if (string.IsNullOrWhiteSpace(displayNote))
                displayNote = GetSchemaCompatibilityNote();
            if (!string.IsNullOrEmpty(pendingNote) && !string.Equals(displayNote, pendingNote, StringComparison.Ordinal))
                displayNote += " · " + pendingNote;

            UpdateNote = string.IsNullOrWhiteSpace(displayNote) ? null : displayNote;
            StatusShort = UpdateNote == null ? BaseShort : BaseShort + " · " + UpdateNote;
        }
        Changed?.Invoke();
    }

    private static string? GetPendingUpdateNote()
    {
        if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("TIANJI_DATA_DIR")))
            return null;
        return _store.PendingNote();
    }

    private static string? GetSchemaCompatibilityNote()
    {
        if (!IsSameDirectory(SourceDir, _store.CurrentDir))
            return null;
        DataManifest manifest = _store.ReadCurrentManifest(out _);
        return manifest != null && manifest.SchemaVersion != 1 ? "请更新奶龙" : null;
    }

    private static bool IsSameDirectory(string first, string second)
    {
        try
        {
            return string.Equals(Path.GetFullPath(first), Path.GetFullPath(second), StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    static GameData()
    {
        // 其余未整理代码仍依赖旧资源运行时；本轮保留真实初始化入口。
        MainObfuscationRuntime.y9vKDXS2hFZ();
        SyncRoot = new object();
        _store = DataStore.Default;
        SourceDir = "";
        StatusText = "未加载";
        BaseShort = StatusShort = "数据库未加载";
    }
}

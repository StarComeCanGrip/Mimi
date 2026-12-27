using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MxClient.Core;

public sealed partial class AppConfig
{
    private static readonly JsonSerializerOptions ReadOptions = new() { PropertyNameCaseInsensitive = true };
    private static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented = true };

    internal static int WindowSlot { get; set; }
    public static string Dir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tencent", "MingXi", "MxMicroClient");
    public static string OwnDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji");
    internal static string WindowDirectory => GetWindowDirectory(OwnDir, WindowSlot);
    internal static string BrowserDirectory => Path.Combine(WindowDirectory, "WebView2");
    public static string FilePath => Path.Combine(WindowDirectory, "tianji.config");
    public static string LegacyFilePath => Path.Combine(Dir, "MxMicroClient.config");

    internal static string GetWindowDirectory(string root, int slot) =>
        slot > 1 ? Path.Combine(root, "windows", "slot-" + slot) : root;

    public static string OwnPath(string relative, bool seedFromMingxi = false)
    {
        string destination = Path.Combine(OwnDir, relative);
        if (!seedFromMingxi || File.Exists(destination))
            return destination;

        try
        {
            string source = Path.Combine(Dir, relative);
            if (File.Exists(source))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                File.Copy(source, destination, overwrite: false);
            }
        }
        catch
        {
        }
        return destination;
    }

    public static AppConfig Load() => WindowSlot > 1
        ? LoadProfile(FilePath, Path.Combine(OwnDir, "tianji.config"), secondaryWindow: true)
        : Load(FilePath, LegacyFilePath);

    public static AppConfig Load(string file, string? seedFile) => LoadProfile(file, seedFile, secondaryWindow: false);

    internal static AppConfig LoadProfile(string file, string? seedFile, bool secondaryWindow)
    {
        AppConfig config;
        bool seeded = false;
        try
        {
            if (File.Exists(file))
            {
                config = ParseProfile(File.ReadAllText(file));
            }
            else if (!string.IsNullOrEmpty(seedFile) && File.Exists(seedFile))
            {
                config = ParseProfile(File.ReadAllText(seedFile));
                if (secondaryWindow)
                {
                    config.LastUin = "";
                    config.SharedDataAcceptances = new();
                    config.SharedDataDefaultsHandled = new();
                    config.HuiyingAcceptances = new();
                }
                else
                {
                    config.ConciseState = 0;
                    config.LiveModeEnabled = false;
                }
                seeded = true;
            }
            else
            {
                config = new AppConfig();
            }
        }
        catch
        {
            config = new AppConfig();
        }

        if (config.ApplyUpgrades() || seeded)
            config.TrySave(file);
        return config;
    }

    private static AppConfig ParseProfile(string json)
    {
        JsonObject document = JsonNode.Parse(json)!.AsObject();
        if (document["config"]?.AsObject() is not { } payload)
            return new AppConfig();

        var config = payload.Deserialize<AppConfig>(ReadOptions) ?? new AppConfig();
        config.LastUin = document["lastUin"]?.GetValue<string>() ?? config.LastUin;
        config.FoldToolbar = false;
        if (config.ToolbarHidden == "修复白屏")
            config.ToolbarHidden = string.Empty;
        CommunityLinks.MigrateLegacyDefaults(config);
        return config;
    }

    private bool ApplyUpgrades()
    {
        bool changed = false;
        if (!PlaybackSpeedMigrated)
        {
            SpeedFactor = 1.00m;
            PlaybackSpeedMigrated = true;
            changed = true;
        }
        if (!ProxyRetired)
        {
            UseMitm = false;
            ProxyRetired = true;
            changed = true;
        }
        if (!VipDefaultApplied)
        {
            VipImitation = false;
            VipDefaultApplied = true;
            changed = true;
        }
        if (!ResPrefetchDefaultApplied)
        {
            ResPrefetch = true;
            ResPrefetchDefaultApplied = true;
            changed = true;
        }
        if (!MisclickGuardDefaultApplied)
        {
            MisclickGuard = true;
            MisclickGuardDefaultApplied = true;
            changed = true;
        }
        if (!CompatModeHidden)
        {
            OfflineMode = false;
            CompatModeHidden = true;
            changed = true;
        }
        if (!MimiChatOptInMigrated)
        {
            if (MimiChatDefaultApplied)
                MimiChatEnabled = false;
            MimiChatDefaultApplied = true;
            MimiChatOptInMigrated = true;
            changed = true;
        }
        return changed;
    }

    public void Save() => TrySave();
    public void Save(string file) => TrySave(file);
    public bool TrySave() => TrySave(FilePath);

    public bool TrySave(string file)
    {
        try
        {
            string? directory = Path.GetDirectoryName(file);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var document = new JsonObject
            {
                ["config"] = JsonSerializer.SerializeToNode(this),
                ["version"] = Version,
                ["lastUin"] = LastUin
            };
            string temporary = file + ".tmp-" + Guid.NewGuid().ToString("N");
            try
            {
                File.WriteAllText(temporary, document.ToJsonString(WriteOptions));
                File.Move(temporary, file, overwrite: true);
                return true;
            }
            finally
            {
                try { File.Delete(temporary); } catch { }
            }
        }
        catch
        {
            return false;
        }
    }
}

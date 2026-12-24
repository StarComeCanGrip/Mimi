using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

string assemblyPath = Path.GetFullPath(args[0]);
AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    string path = Path.Combine(Path.GetDirectoryName(assemblyPath)!, name.Name + ".dll");
    return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
};
var assembly = Assembly.LoadFrom(assemblyPath);
const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
var storage = assembly.GetType("MxClient.Core.Replay.RecordingStorage", true)!;
var migrator = assembly.GetType("MxClient.Core.Replay.Recovered.RecordingStorageMigrator", true)!;
var pickFolder = storage.GetMethod("PickFolder", all)!;
var videoName = storage.GetMethod("VideoName", all)!;
var isAutomaticVideo = storage.GetMethod("IsAutomaticVideo", all)!;
var validateFolders = migrator.GetMethod("ValidateFolders", all)!;
var checks = new List<string>();
var failures = new List<string>();
void Check(bool passed, string label)
{
    checks.Add(label);
    if (!passed) failures.Add(label);
}
string temporaryRoot = Path.GetFullPath(Path.GetTempPath());
string scratch = Path.Combine(temporaryRoot, "mimi-branding-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(scratch);
try
{
    Check(assembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company == "奶龙", "assembly company identifies 奶龙");
    Check(assembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product == "奶龙微端", "assembly product identifies the branded client");
    var skinType = assembly.GetType("MxClient.Core.ClientUiSkin", true)!;
    var configType = assembly.GetType("MxClient.Core.AppConfig", true)!;
    var palette = assembly.GetType("MxClient.UI.Theming.ClientSkinPalette", true)!;
    var apply = assembly.GetType("MxClient.UI.Theming.ClientAppearanceSettings", true)!.GetMethod("Apply", all)!;
    object config = Activator.CreateInstance(configType)!;
    Check(!(bool)configType.GetProperty("AcknowledgmentsShownOnce")!.GetValue(config)!, "new profiles show acknowledgments on first launch");
    void Set(string key, object value) => configType.GetProperty(key)!.SetValue(config, value);
    T ReadPalette<T>(string key) => (T)palette.GetProperty(key, all)!.GetValue(null)!;
    void Apply() => apply.Invoke(null, new[] { config, scratch });
    var dialogType = assembly.GetType("MxClient.UI.ConfigDialog", true)!;
    var thanksType = assembly.GetType("MxClient.UI.Recovered.AcknowledgmentsForm", true)!;
    var buildTabs = assembly.GetType("MxClient.UI.GameForm", true)!.GetMethod("BuildAssistantTabs", all)!;
    foreach (bool concise in new[] { false, true })
    {
        var tabs = ((System.Collections.IEnumerable)buildTabs.Invoke(null, new object[] { concise })!).Cast<object>().ToArray();
        string TabName(object tab) => (string)tab.GetType().GetField("TabName", all)!.GetValue(tab)!;
        int helpIndex = Array.FindIndex(tabs, tab => TabName(tab) == "学习声明");
        Check(helpIndex >= 0 && helpIndex + 1 < tabs.Length && TabName(tabs[helpIndex + 1]) == "致谢",
            $"acknowledgments is adjacent to help (concise={concise})");
    }
    foreach (bool dark in new[] { false, true })
    {
        Set("ThemeDark", dark);
        Apply();
        var skin = skinType.GetField(dark ? "MilkDragonDark" : "MilkDragonLight", all)!.GetValue(null)!;
        Check((bool)skinType.GetMethod("IsValid")!.Invoke(skin, null)!, $"default skin passes color and contrast validation (dark={dark})");
        Check(ReadPalette<bool>("IsMilkDragon") && !ReadPalette<bool>("UseCardWorkspace"), $"default theme keeps standard layout (dark={dark})");
        Color background = ReadPalette<Color>("Background");
        Check(background.ToArgb() == ColorTranslator.FromHtml((string)skinType.GetProperty("Background")!.GetValue(skin)!).ToArgb(),
            $"configured background matches default skin (dark={dark})");
        int revision = ReadPalette<int>("Revision");
        Apply();
        Check(ReadPalette<int>("Revision") == revision, "reapplying identical colors keeps cached resources");
        using var dialog = (Form)Activator.CreateInstance(dialogType, new object[] { dark })!;
        var portrait = dialog.Controls.OfType<Panel>().SelectMany(panel => panel.Controls.OfType<PictureBox>()).Single();
        Check(portrait.Image?.Width == 96 && portrait.Bounds.Height >= 32, $"settings loads embedded avatar (dark={dark})");
        using var preview = new Bitmap(dialog.Width, dialog.Height);
        dialog.DrawToBitmap(preview, dialog.ClientRectangle);
        Check(dialog.Controls.OfType<Panel>().Any(panel => panel.Controls.OfType<CheckBox>().Any()),
            $"settings renders editable options (dark={dark})");
    }
    Set("ThemeDark", false);
    Set("ColorCard", "#FFF5D7");
    Set("ColorCardHover", "#FAD696");
    Apply();
    Check(ReadPalette<Color>("Card").ToArgb() == ColorTranslator.FromHtml("#FFF5D7").ToArgb() &&
        ReadPalette<Color>("Selected").ToArgb() == ColorTranslator.FromHtml("#FAD696").ToArgb(), "manual card colors take effect");
    Set("ClientUiTheme", Activator.CreateInstance(skinType)!);
    Set("ClientUiCardWorkspace", true);
    Apply();
    Check(!ReadPalette<bool>("IsMilkDragon") && ReadPalette<bool>("UseCardWorkspace") &&
        ReadPalette<Color>("Accent").ToArgb() == ColorTranslator.FromHtml("#2563EB").ToArgb(), "imported skin takes precedence");
    var builtInType = assembly.GetType("MxClient.Core.BuiltInTheme", true)!;
    var miku = Enum.Parse(builtInType, "HatsuneMiku");
    Set("SelectedBuiltInTheme", miku);
    foreach (bool dark in new[] { false, true })
    {
        Set("ThemeDark", dark);
        Apply();
        var preset = skinType.GetField(dark ? "MikuDark" : "MikuLight", all)!.GetValue(null)!;
        Check((bool)skinType.GetMethod("IsValid")!.Invoke(preset, null)!, $"Miku text contrast passes (dark={dark})");
        Check(ReadPalette<bool>("IsMiku") && !ReadPalette<bool>("UseCardWorkspace") &&
            ReadPalette<Color>("Background").ToArgb() == ColorTranslator.FromHtml((string)skinType.GetProperty("Background")!.GetValue(preset)!).ToArgb(),
            $"Miku palette replaces imported appearance (dark={dark})");
    }
    string profilePath = Path.Combine(scratch, "theme.config");
    var brandType = assembly.GetType("MxClient.UI.Theming.ClientBrand", true)!;
    var mikuTitle = (Bitmap)brandType.GetProperty("TitleIcon", all)!.GetValue(null)!;
    using (var dialog = (Form)Activator.CreateInstance(dialogType, new object[] { true })!)
    {
        var portrait = dialog.Controls.OfType<Panel>().SelectMany(panel => panel.Controls.OfType<PictureBox>()).Single();
        Check(dialog.Text == "初音未来微端 · 设置" && portrait.AccessibleName == "初音未来头像" &&
            portrait.Image?.Size == new Size(96, 96) && dialog.Icon?.Width == 32 && mikuTitle.Width == 16,
            "Miku theme supplies the window title, settings portrait and native window icons");
    }
    Set("AcknowledgmentsShownOnce", true);
    Check((bool)configType.GetMethod("TrySave", new[] { typeof(string) })!.Invoke(config, new object[] { profilePath })!, "save selected theme");
    var reloaded = configType.GetMethod("Load", new[] { typeof(string), typeof(string) })!.Invoke(null, new object?[] { profilePath, null });
    Check(Equals(configType.GetProperty("SelectedBuiltInTheme")!.GetValue(reloaded), miku), "restore selected theme from disk");
    Check((bool)configType.GetProperty("AcknowledgmentsShownOnce")!.GetValue(reloaded)!, "restore acknowledgments read state from disk");
    foreach (var (themeName, displayName) in new[] { ("Kobe", "科比"), ("DreamGalaxy", "挽梦坠星河") })
    {
        var theme = Enum.Parse(builtInType, themeName);
        Set("SelectedBuiltInTheme", theme);
        foreach (bool dark in new[] { false, true })
        {
            Set("ThemeDark", dark);
            Apply();
            var preset = skinType.GetField(themeName + (dark ? "Dark" : "Light"), all)!.GetValue(null)!;
            Check((bool)skinType.GetMethod("IsValid")!.Invoke(preset, null)!, $"{themeName} text contrast passes (dark={dark})");
            Check(Equals(ReadPalette<object>("ActiveBuiltInTheme"), theme) && !ReadPalette<bool>("UseCardWorkspace"),
                $"{themeName} replaces the imported workspace (dark={dark})");
            foreach (string color in new[] { "Background", "Panel", "Card", "Selected", "Accent", "Text", "Muted", "Edge" })
                Check(ReadPalette<Color>(color).ToArgb() == ColorTranslator.FromHtml((string)skinType.GetProperty(color)!.GetValue(preset)!).ToArgb(),
                    $"{themeName} {color} uses its preset despite saved card overrides (dark={dark})");
            using var dialog = (Form)Activator.CreateInstance(dialogType, new object[] { dark })!;
            var portrait = dialog.Controls.OfType<Panel>().SelectMany(panel => panel.Controls.OfType<PictureBox>()).Single();
            var title = (Bitmap)brandType.GetProperty("TitleIcon", all)!.GetValue(null)!;
            Check(dialog.Text == displayName + "微端 · 设置" && portrait.AccessibleName == displayName + "头像" &&
                portrait.Image?.Size == new Size(96, 96) && dialog.Icon?.Width == 32 && title.Width == 16 && !ReferenceEquals(title, mikuTitle),
                $"{themeName} supplies its title, avatar and icons (dark={dark})");
            using var preview = new Bitmap(dialog.Width, dialog.Height);
            dialog.DrawToBitmap(preview, dialog.ClientRectangle);
            if (args.Length > 2)
            {
                Directory.CreateDirectory(args[2]);
                dialog.StartPosition = FormStartPosition.Manual;
                dialog.Location = new Point(-30000, -30000);
                dialog.Show();
                Application.DoEvents();
                dialog.DrawToBitmap(preview, new Rectangle(Point.Empty, preview.Size));
                preview.Save(Path.Combine(args[2], themeName + (dark ? "-dark" : "-light") + ".png"));
                dialog.Hide();
                using var thanks = (Form)Activator.CreateInstance(thanksType, nonPublic: true)!;
                thanks.StartPosition = FormStartPosition.Manual;
                thanks.Location = new Point(-30000, -30000);
                thanks.Show();
                Application.DoEvents();
                var body = thanks.Controls.OfType<TextBox>().Single();
                var profile = thanks.Controls.OfType<Panel>().SelectMany(panel => panel.Controls.OfType<Button>()).Single();
                Check(body.Text.Count(character => character is >= '\u4e00' and <= '\u9fff') >= 5000 &&
                    body.ReadOnly && body.ScrollBars == ScrollBars.Vertical && profile.Bottom <= body.Top &&
                    profile.AccessibleDescription == "https://space.bilibili.com/1830397102",
                    $"acknowledgments renders complete text with profile button above scrolling body ({themeName}, dark={dark})");
                using var thanksPreview = new Bitmap(thanks.Width, thanks.Height);
                thanks.DrawToBitmap(thanksPreview, new Rectangle(Point.Empty, thanksPreview.Size));
                thanksPreview.Save(Path.Combine(args[2], "Thanks-" + themeName + (dark ? "-dark" : "-light") + ".png"));
                thanks.Hide();
            }
            int revision = ReadPalette<int>("Revision");
            Apply();
            Check(ReadPalette<int>("Revision") == revision, $"{themeName} keeps cached resources when reapplied (dark={dark})");
        }
        Check((bool)configType.GetMethod("TrySave", new[] { typeof(string) })!.Invoke(config, new object[] { profilePath })!, $"save {themeName}");
        reloaded = configType.GetMethod("Load", new[] { typeof(string), typeof(string) })!.Invoke(null, new object?[] { profilePath, null });
        Check(Equals(configType.GetProperty("SelectedBuiltInTheme")!.GetValue(reloaded), theme), $"restore {themeName} from disk");
    }
    Set("SelectedBuiltInTheme", Enum.Parse(builtInType, "MilkDragon"));
    Apply();
    Check(ReadPalette<bool>("IsMilkDragon"), "switch back to Milk Dragon");
    Check((string)brandType.GetProperty("Name", all)!.GetValue(null)! == "奶龙微端" &&
        !ReferenceEquals(mikuTitle, brandType.GetProperty("TitleIcon", all)!.GetValue(null)),
        "switching back restores the Milk Dragon name and frog icon");
    configType.GetProperty("SelectedBuiltInTheme")!.SetValue(config, null);
    Apply();
    Check(ReadPalette<bool>("UseCardWorkspace"), "restore saved custom appearance after using presets");
    foreach (bool video in new[] { true, false })
    {
        string currentName = video ? "米米录屏" : "米米回放";
        string oldName = video ? "天机录屏" : "天机回放";
        string parent = Path.Combine(scratch, video ? "video" : "replay");
        string Pick(string folder) => (string)pickFolder.Invoke(null, new object[] { folder, video })!;
        Check(Pick(parent) == Path.Combine(parent, currentName), $"{currentName}: choosing a parent creates Mimi folder name");
        string current = Path.Combine(parent, currentName);
        string old = Path.Combine(parent, oldName);
        Check(Pick(current) == current, $"{currentName}: selecting existing Mimi folder does not nest another folder");
        Check(Pick(old) == old, $"{currentName}: selecting legacy folder preserves its location");
        Check(Pick(current + Path.DirectorySeparatorChar) == current, $"{currentName}: trailing separator is normalized");
        object defaults = storage.GetProperty("Default", all)!.GetValue(null)!;
        string defaultFolder = (string)storage.GetProperty(video ? "VideoDirectory" : "ReplayDirectory", all)!.GetValue(defaults)!;
        Check(Pick(defaultFolder) == defaultFolder, $"{currentName}: default storage path is preserved");
    }
    foreach (string from in new[] { "天机", "米米" })
    foreach (string to in new[] { "天机", "米米" })
    {
        string sourceRoot = Path.Combine(scratch, from + "-to-" + to, "source");
        string targetRoot = Path.Combine(scratch, from + "-to-" + to, "target");
        object target = Activator.CreateInstance(storage, Path.Combine(targetRoot, to + "录屏"), Path.Combine(targetRoot, to + "回放"), 1m)!;
        validateFolders.Invoke(null, new[] { (object)Path.Combine(sourceRoot, from + "录屏"), Path.Combine(sourceRoot, from + "回放"), target });
        Check(true, $"migration accepts {from} source and {to} destination names");
    }
    object invalidTarget = Activator.CreateInstance(storage, Path.Combine(scratch, "unrelated"), Path.Combine(scratch, "target", "米米回放"), 1m)!;
    try
    {
        validateFolders.Invoke(null, new[] { (object)Path.Combine(scratch, "source", "天机录屏"), Path.Combine(scratch, "source", "天机回放"), invalidTarget });
        Check(false, "migration rejects unrelated directory names");
    }
    catch (TargetInvocationException exception) when (exception.InnerException is IOException)
    {
        Check(true, "migration rejects unrelated directory names");
    }
    bool Recognized(string name, bool allowLegacy)
    {
        string file = Path.Combine(scratch, name);
        File.WriteAllText(file, "fixture");
        return (bool)isAutomaticVideo.Invoke(null, new object[] { new FileInfo(file), allowLegacy })!;
    }
    foreach (string kind in new[] { "天梯", "对战", "回放" })
    {
        string generated = (string)videoName.Invoke(null, new object[] { kind, new DateTime(2026, 12, 1, 12, 30, 45) })!;
        Check(generated.StartsWith($"米米{kind}_20261201_123045_", StringComparison.Ordinal), $"{kind}: new video file uses Mimi prefix");
        Check(Recognized(generated, false), $"{kind}: newly generated filename is recognized");
        foreach (string brand in new[] { "天机", "米米" })
        {
            string dated = $"{brand}{kind}_20261201_123045";
            Check(Recognized(dated + "_0123456789abcdef0123456789abcdef.mp4", false), $"{brand}{kind}: dated GUID filename is recognized");
            Check(!Recognized(dated + ".mp4", false), $"{brand}{kind}: old filename format requires explicit legacy permission");
            Check(Recognized(dated + ".mp4", true), $"{brand}{kind}: permitted legacy filename remains recognized");
            Check(!Recognized(dated + "_not-a-guid.mp4", true), $"{brand}{kind}: invalid GUID is rejected");
        }
    }
    Check(!Recognized("personal-video.mp4", true), "unrelated videos are not treated as automatic recordings");
    Check(!Recognized("米米对战_20261399_999999_0123456789abcdef0123456789abcdef.mp4", true), "invalid recording date is rejected");
}
finally
{
    if (!Path.GetFullPath(scratch).StartsWith(Path.TrimEndingDirectorySeparator(temporaryRoot) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("Fixture cleanup escaped the temporary directory.");
    Directory.Delete(scratch, recursive: true);
}
File.WriteAllText(args[1], JsonSerializer.Serialize(new { passed = failures.Count == 0, checks = checks.Count, failures, details = checks }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine(JsonSerializer.Serialize(new { passed = failures.Count == 0, checks = checks.Count, failureCount = failures.Count, failures }));
return failures.Count == 0 ? 0 : 1;

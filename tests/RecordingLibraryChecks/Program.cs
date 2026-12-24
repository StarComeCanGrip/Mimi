using System.Buffers.Binary;
using System.Collections;
using System.Drawing.Imaging;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

internal sealed record AccessRule(string Name, string Kind);
internal sealed record MemberMap(Dictionary<string, string> Names, Dictionary<string, AccessRule> Access);
internal static class Program
{
    private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static Assembly app = null!;
    private static MemberMap map = null!;
    private static string temporary = "", screenshots = "";
    private static int assertions;
    private static readonly List<object> results = new();
    private static readonly List<string> events = new();
    private static readonly DateTime Now = new(2026, 11, 30, 12, 0, 0, DateTimeKind.Local);
    private static Type Storage => T("MxClient.Core.Replay.Recovered.ReplayAccountStorage");
    private static Type Account => T("MxClient.Core.Replay.Recovered.ReplayAccount");
    private static Type Panel => T("MxClient.UI.Recovered.BattleRecordingPanel");
    private static Type T(string name) => app.GetType(name, true)!;
    private static MethodInfo Method(Type type, string name) => type.GetMethod(name, All)
        ?? type.GetMethods(All).Single(m => map.Names.GetValueOrDefault(m.Name) == name);
    private static object? Invoke(MethodInfo method, object? target, params object?[] args)
    {
        try { return method.Invoke(target, args); }
        catch (TargetInvocationException ex) { ExceptionDispatchInfo.Capture(ex.InnerException!).Throw(); throw; }
    }
    private static object? Call(Type type, string name, object? target, params object?[] args) => Invoke(Method(type, name), target, args);
    private static object? Get(object value, string name)
    {
        PropertyInfo? property = value.GetType().GetProperty(name, All);
        if (property != null) return property.GetValue(value);
        string old = map.Access.Single(p => p.Value.Name == name && p.Value.Kind == "get" && value.GetType().GetMethod(p.Key, All) != null).Key;
        return Invoke(value.GetType().GetMethod(old, All)!, value);
    }
    private static object? Field(object value, string name) => (value.GetType().GetField(name, All)
        ?? value.GetType().GetFields(All).Single(f => map.Names.GetValueOrDefault(f.Name) == name)).GetValue(value);
    private static string Normalize(string value) => Regex.Replace(value.Replace(temporary, "<root>", StringComparison.OrdinalIgnoreCase).Replace('\\', '/'), @"(?<=-)[0-9a-f]{32}(?=\.jsonl)", "<collision>");
    private static object? Snap(object? value)
    {
        if (value == null || value.GetType().IsPrimitive) return value;
        if (value is string text) return Normalize(text);
        if (value is byte[] bytes) return Convert.ToHexString(bytes);
        if (value is FileInfo file) return Normalize(file.FullName);
        if (value is IEnumerable enumerable) return enumerable.Cast<object?>().Select(Snap).ToArray();
        if (value.GetType() == Account) return new { Id = Get(value, "Id"), Nickname = Get(value, "Nickname") };
        return value.GetType().GetProperties().Where(p => p.GetIndexParameters().Length == 0).ToDictionary(p => p.Name, p => Snap(p.GetValue(value)));
    }
    private static object? Observe(string name, Func<object?> action)
    {
        try { object? value = action(); results.Add(new { name, value = Snap(value), error = (string?)null }); return value; }
        catch (Exception ex)
        {
            if (ex is TypeInitializationException) throw;
            results.Add(new { name, value = (object?)null, error = ex.GetType().FullName }); return null;
        }
    }
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException("FAILED: " + name);
        assertions++;
    }
    private static object NewAccount(uint id, string? nickname = null) => Activator.CreateInstance(Account, id, nickname)!;
    private static Array Accounts(params object[] values)
    {
        Array array = Array.CreateInstance(Account, values.Length);
        for (int i = 0; i < values.Length; i++) array.SetValue(values[i], i);
        return array;
    }

    [STAThread]
    private static void Main(string[] args)
    {
        string output = Path.GetFullPath(args[0]);
        map = JsonSerializer.Deserialize<MemberMap>(File.ReadAllText(args[2]))!;
        map.Names["W5VyTnKFWQm"] = "ReadAccount";
        map.Names["rw3yTiWtFmk"] = "FindNickname";
        AssemblyLoadContext.Default.Resolving += (_, name) =>
        {
            string file = Path.Combine(output, name.Name + ".dll");
            return File.Exists(file) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(file) : null;
        };
        app = Assembly.LoadFrom(Path.Combine(output, "Mimi.dll"));
        temporary = Path.Combine(Path.GetTempPath(), "Mimi-Library-" + Guid.NewGuid().ToString("N"));
        screenshots = args[3]; Directory.CreateDirectory(temporary); Directory.CreateDirectory(screenshots);
        try
        {
            if (args.Length < 5 || args[4] != "panel-only")
            {
                CheckAccounts();
                CheckStorage();
            }
            Application.SetHighDpiMode(HighDpiMode.DpiUnaware); Application.EnableVisualStyles();
            CheckPanel();
            File.WriteAllText(args[1], JsonSerializer.Serialize(new { observations = results.Count, assertions, results }, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine($"Passed {results.Count} library/panel observations and {assertions} assertions.");
        }
        catch (Exception ex)
        {
            File.WriteAllText(args[1] + ".failed.json", JsonSerializer.Serialize(new { error = ex.ToString(), recent = results.TakeLast(8) }, new JsonSerializerOptions { WriteIndented = true }));
            Console.Error.WriteLine(ex); Environment.ExitCode = 1;
        }
        finally { Directory.Delete(temporary, true); }
    }

    private static void CheckAccounts()
    {
        foreach (uint id in new[] { 0u, 11u, uint.MaxValue })
            foreach (string? name in new string?[] { null, "", "Alice", "玩家甲" })
            {
                object account = NewAccount(id, name), other = NewAccount(id, name);
                Check(account.Equals(other) && !account.Equals(NewAccount(id ^ 1, name)), "account equality");
                Check(account.GetHashCode() == unchecked(id.GetHashCode() * -1521134295 + (name?.GetHashCode() ?? 0)), "account hash order");
                Observe("account-label", () => account.ToString());
                Type optionType = Panel.GetNestedType("ReplayAccountOption", All)!;
                foreach (bool current in new[] { false, true })
                {
                    object option = Activator.CreateInstance(optionType, account, current)!;
                    Observe("account-option", () => option.ToString());
                    Check(option.Equals(Activator.CreateInstance(optionType, other, current)), "account option value equality");
                }
            }
    }

    private static byte[] Start(uint account, string nickname)
    {
        byte[] name = Encoding.ASCII.GetBytes(nickname);
        byte[] body = new byte[8 + 20 + name.Length + 20 + 168]; body[6] = 1; body[7] = 1;
        body[8] = 3; BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(9), account);
        BinaryPrimitives.WriteUInt16BigEndian(body.AsSpan(13), (ushort)name.Length); name.CopyTo(body, 15);
        int rival = 28 + name.Length; body[rival] = 3; BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(rival + 1), account ^ 99u);
        return body;
    }
    private static string Recording(uint account, string nickname = "Alice") => JsonSerializer.Serialize(new { cmd = "0x0B0001", dir = "r", hex = Convert.ToHexString(Start(account, nickname)), uin = account, ts = 0 }) + "\n";
    private static string Write(string root, string relative, string text, int age = 600)
    {
        string file = Path.GetFullPath(Path.Combine(root, relative)); Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, text, new UTF8Encoding(false)); File.SetLastWriteTime(file, Now.AddSeconds(-age)); return file;
    }
    private static object Tree(string root) => Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
        .Select(file => new { name = Normalize(Path.GetRelativePath(root, file)), content = File.ReadAllText(file) }).OrderBy(f => f.name).ToArray();

    private static void CheckStorage()
    {
        string root = Path.Combine(temporary, "paths"); Directory.CreateDirectory(root);
        foreach (uint id in new[] { 0u, 11u, uint.MaxValue }) Observe("account-folder", () => Call(Storage, "AccountFolder", null, root, id));
        Observe("import-dialog-before", () => Call(Storage, "ImportDialogFolder", null, root));
        Directory.CreateDirectory(Path.Combine(root, "accounts")); Observe("import-dialog-after", () => Call(Storage, "ImportDialogFolder", null, root));
        foreach (string relative in new[] { "accounts/11/imported/a.jsonl", "accounts/11/20261130/a.jsonl", "accounts/11/a.jsonl", "accounts/22/20261130/a.jsonl", "accounts/11/20261130/deep/a.jsonl", "../outside.jsonl", "../paths-extra/a.jsonl" })
        {
            string path = Path.GetFullPath(Path.Combine(root, relative));
            foreach (uint id in new[] { 0u, 11u, 22u }) Observe("owned:" + relative, () => Call(Storage, "IsAccountFile", null, root, id, path));
            foreach (string extension in new[] { ".jsonl", ".JSONL", ".mp4" }) Observe("export:" + relative, () => Call(Storage, "IsExportOutsideRoot", null, path, extension, root));
        }
        foreach (string mode in new[] { "owned", "legacy", "foreign", "active", "recent", "boundary", "locked", "extension", "outside", "nested", "zero", "missing" })
        {
            string folder = Path.Combine(temporary, "delete-" + mode); Directory.CreateDirectory(folder);
            string rel = mode is "owned" or "active" or "locked" or "missing" ? "accounts/11/imported/a.jsonl" : mode == "extension" ? "20261130/a.txt" : mode == "outside" ? "a.jsonl" : mode == "nested" ? "20261130/deep/a.jsonl" : "20261130/a.jsonl";
            string file = Write(folder, rel, Recording(mode == "foreign" ? 22u : 11u), mode == "recent" ? 179 : mode == "boundary" ? 180 : 600);
            if (mode == "missing") File.Delete(file);
            using var locked = mode == "locked" ? new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.None) : null;
            object? result = Observe("delete:" + mode, () => Call(Storage, "TryDelete", null, folder, mode == "zero" ? 0u : 11u, file, mode == "active" ? file : null, Now));
            bool deleted = mode is "owned" or "legacy" or "boundary";
            Check(File.Exists(file) == (!deleted && mode != "missing"), "delete preserves unauthorized or active file: " + mode);
            if (deleted) Check(Equals(result, true), "authorized deletion: " + mode);
        }
        root = Path.Combine(temporary, "library"); Directory.CreateDirectory(root);
        string owned = Write(root, "accounts/11/20261130/owned.jsonl", Recording(11, "Own"));
        Write(root, "accounts/11/imported/imported.jsonl", Recording(11, "Imported"), 400);
        Write(root, "accounts/22/20261130/other.jsonl", Recording(22, "Other"));
        Write(root, "accounts/011/20261130/invalid.jsonl", Recording(11, "LeadingZero"));
        Write(root, "accounts/0/20261130/invalid.jsonl", Recording(0));
        Write(root, "accounts/33/a.jsonl", Recording(33));
        Write(root, "accounts/33/deep/child/a.jsonl", Recording(33));
        Write(root, "accounts/44/imported/empty.jsonl", "invalid\n");
        Write(root, "20261130/legacy.jsonl", Recording(33, "Legacy"));
        string active = Write(root, "20261130/active.jsonl", Recording(55));
        Write(root, "20261130/recent.jsonl", Recording(66), 179);
        Write(root, "20260230/invalid-date.jsonl", Recording(77));
        Write(root, "notes/a.jsonl", Recording(88));
        foreach (uint account in new[] { 0u, 11u, 22u, 33u, 44u, 99u })
        {
            Observe("enumerate:" + account, () => Call(Storage, "EnumerateAccountFiles", null, root, account));
            Observe("library:" + account, () =>
            {
                object result = Call(Storage, "ReadLibrary", null, root, 11u, account, active, Now)!;
                return new { accounts = result.GetType().GetField("Item1")!.GetValue(result), files = result.GetType().GetField("Item2")!.GetValue(result) };
            });
        }
        var info = new FileInfo(owned);
        Check(Equals(Get(Call(Storage, "ReadAccount", null, info)!, "Nickname"), "Own"), "valid recording decoded");
        var fileList = new List<FileInfo> { new(Path.Combine(root, "accounts/11/imported/imported.jsonl")), info };
        Check(Equals(Call(Storage, "FindNickname", null, 11u, fileList), "Own"), "owned nickname preferred to imported");
        Observe("date-folders", () => Call(Storage, "DateFolders", null, root));
        Observe("files-on-date", () => Call(Storage, "FilesForDate", null, root, Now));
        var deferred = (IEnumerable)Call(Storage, "EnumerateAccountFiles", null, root, 99u)!;
        Write(root, "accounts/99/20261130/later.jsonl", Recording(99));
        Check(deferred.Cast<object>().Count() == 1 && deferred.Cast<object>().Count() == 1, "enumeration is deferred and reusable");
        var enumerator = deferred.GetEnumerator(); Check(enumerator.MoveNext(), "enumerator first item");
        Observe("iterator-reset", () => { enumerator.Reset(); return null; });
        (enumerator as IDisposable)?.Dispose();
        File.Delete(Path.Combine(root, "accounts/99/20261130/later.jsonl"));

        foreach (string mode in new[] { "normal", "collision", "invalid", "owned", "zero", "missing" })
        {
            string folder = Path.Combine(temporary, "import-" + mode); Directory.CreateDirectory(folder);
            string file = Write(folder, mode == "owned" ? "accounts/11/imported/input.jsonl" : "input.jsonl", mode == "invalid" ? "invalid" : Recording(11));
            if (mode == "collision") Write(folder, "accounts/11/imported/input.jsonl", "keep");
            if (mode == "missing") File.Delete(file);
            object? imported = Observe("import:" + mode, () => Call(Storage, "Import", null, folder, mode == "zero" ? 0u : 11u, file));
            Check(!Directory.EnumerateFiles(folder, "*.part", SearchOption.AllDirectories).Any(), "import temporary files removed");
            if (mode is "normal" or "collision" or "owned") Check(imported is string dest && File.Exists(dest) && File.Exists(file), "import preserves source");
            Observe("import-tree:" + mode, () => Tree(folder));
        }
        foreach (string mode in new[] { "normal", "collision", "active", "recent", "locked", "foreign", "zero" })
        {
            string folder = Path.Combine(temporary, "migrate-" + mode); Directory.CreateDirectory(folder);
            string file = Write(folder, "20261130/input.jsonl", Recording(mode == "foreign" ? 22u : 11u), mode == "recent" ? 179 : 600);
            if (mode == "collision") Write(folder, "accounts/11/20261130/input.jsonl", "keep");
            using var locked = mode == "locked" ? new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.None) : null;
            Observe("migrate:" + mode, () => Call(Storage, "MigrateLegacyFiles", null, folder, mode == "zero" ? 0u : 11u, mode == "active" ? file : null, Now));
            Check(File.Exists(file) == (mode is not ("normal" or "collision")), "migration respects ownership and inactive age");
            if (locked == null) Observe("migrate-tree:" + mode, () => Tree(folder));
        }
    }

    private static void Event(string name, object?[] args) => events.Add(name + ":" + JsonSerializer.Serialize(args));
    private static Delegate Handler(Type type, string name)
    {
        var parameters = type.GetMethod("Invoke")!.GetParameters().Select(p => Expression.Parameter(p.ParameterType)).ToArray();
        return Expression.Lambda(type, Expression.Call(typeof(Program).GetMethod(nameof(Event), All)!, Expression.Constant(name),
            Expression.NewArrayInit(typeof(object), parameters.Select(p => Expression.Convert(p, typeof(object))))), parameters).Compile();
    }
    private static void Subscribe(object panel, string name, Delegate handler, bool add)
    {
        EventInfo? ev = Panel.GetEvents(All).FirstOrDefault(e => e.Name == name || map.Names.GetValueOrDefault(e.Name) == name);
        if (ev != null) { if (add) ev.AddEventHandler(panel, handler); else ev.RemoveEventHandler(panel, handler); return; }
        string method = map.Access.Single(p => p.Value.Name == name && p.Value.Kind == (add ? "add" : "remove")).Key;
        Invoke(Panel.GetMethod(method, All)!, panel, handler);
    }
    private static object View(Control control) => new
    {
        type = control.GetType().Name, control.Text, bounds = control.Bounds.ToString(), control.Enabled, control.Visible,
        control.AccessibleName, control.AccessibleDescription, font = new { control.Font.Name, control.Font.Size, style = control.Font.Style.ToString() },
        fore = control.ForeColor.ToArgb(), back = control.BackColor.ToArgb(),
        state = control switch
        {
            CheckBox c => (object)new { c.Checked }, RadioButton r => new { r.Checked },
            ComboBox c => new { c.SelectedIndex, items = c.Items.Cast<object>().Select(i => i.ToString()).ToArray() },
            NumericUpDown n => new { n.Value, n.Minimum, n.Maximum }, _ => null
        },
        children = control.Controls.Cast<Control>().Select(View).ToArray()
    };
    private static void Capture(string name, Control panel) => Observe(name, () => new { view = View(panel), events = events.ToArray(), file = Get(panel, "SelectedFile"), account = Get(panel, "SelectedAccountText") });
    private static void Render(string name, Control panel)
    {
        using var bitmap = new Bitmap(panel.Width, panel.Height);
        panel.DrawToBitmap(bitmap, new Rectangle(Point.Empty, panel.Size));
        bitmap.Save(Path.Combine(screenshots, name + ".png"), ImageFormat.Png);
        using var stream = new MemoryStream(); bitmap.Save(stream, ImageFormat.Bmp);
        Observe("pixels:" + name, () => Convert.ToHexString(SHA256.HashData(stream.ToArray())));
    }
    private static void CheckPanel()
    {
        for (int flags = 0; flags < 64; flags++)
        {
            using var panel = (Control)Activator.CreateInstance(Panel, Enumerable.Range(0, 6).Select(i => (object)((flags & (1 << i)) != 0)).Append(1).ToArray())!;
            events.Clear(); Capture("initial:" + flags, panel);
            var recording = (CheckBox)Field(panel, "_recordingCheck")!;
            Check(recording.Checked && !recording.Enabled, "recording remains locked on");
        }
        using var host = new Form { ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-20000, -20000) };
        var active = (Control)Activator.CreateInstance(Panel, true, true, true, true, false, false, 1)!;
        host.Controls.Add(active); host.ClientSize = active.Size;
        var eventNames = map.Names.Where(p => Panel.GetField(p.Key, All)?.FieldType.BaseType == typeof(MulticastDelegate))
            .Select(p => p.Value).Concat(Panel.GetEvents(BindingFlags.Public | BindingFlags.Instance).Where(e => e.DeclaringType == Panel).Select(e => e.Name)).Distinct().ToArray();
        eventNames = eventNames.Select(n => map.Names.GetValueOrDefault(n, n)).Distinct().ToArray();
        Check(eventNames.Length == 21, "twenty-one panel events including video export");
        foreach (string name in eventNames)
        {
            Type type = (Panel.GetField(name, All) ?? Panel.GetFields(All).Single(f => map.Names.GetValueOrDefault(f.Name) == name)).FieldType;
            Delegate handler = Handler(type, name);
            Subscribe(active, name, handler, true); Subscribe(active, name, handler, true); Subscribe(active, name, handler, false);
            Check(((Delegate)Field(active, name)!).GetInvocationList().Length == 1, "remove one duplicate handler");
            var extras = Enumerable.Range(0, 20).Select(i => Handler(type, name + i)).ToArray();
            Parallel.ForEach(extras, h => Subscribe(active, name, h, true));
            Check(((Delegate)Field(active, name)!).GetInvocationList().Length == 21, "concurrent event add");
            Parallel.ForEach(extras, h => Subscribe(active, name, h, false));
            Check(((Delegate)Field(active, name)!).GetInvocationList().Length == 1, "concurrent event removal");
        }
        host.Show(); Application.DoEvents(); events.Clear();
        Call(Panel, "SetAccounts", active, Accounts(NewAccount(11, "Alice"), NewAccount(22)), 11u, 11u);
        Call(Panel, "SetFiles", active, new (string, string)[] { ("第一场", "one.jsonl"), ("第二场", "two.jsonl") }, "one.jsonl");
        Capture("selected", active); Render("selected", active);
        Check(Equals(Get(active, "SelectedFile"), "one.jsonl"), "selected recording");
        foreach (string field in new[] { "_playButton", "_refreshButton", "_exportButton", "_exportVideoButton", "_deleteButton", "_clearButton", "_importButton" }) ((Button)Field(active, field)!).PerformClick();
        Capture("idle-buttons", active);
        Check(events.Any(e => e.StartsWith("PlayRequested:[\"one.jsonl\",false]")), "play receives path and mirror");
        Check(events.Any(e => e.StartsWith("ExportVideoRequested:[\"one.jsonl\",false]")), "video export receives path and perspective");
        var exportVideo = (Button)Field(active, "_exportVideoButton")!;
        Check(exportVideo.Parent!.ClientRectangle.Contains(exportVideo.Bounds), "video export button is fully visible");
        Call(Panel, "SetVideoExporting", active, true);
        Call(Panel, "SetPlaybackState", active, true, false);
        Call(Panel, "SetProgress", active, 2, 10);
        int exportEvents = events.Count;
        foreach (string field in new[] { "_playButton", "_exportVideoButton", "_pauseButton", "_skipRoundButton", "_seekButton", "_deleteButton" })
            ((Button)Field(active, field)!).PerformClick();
        var exportProgress = (Control)Field(active, "_progressLabel")!;
        typeof(Control).GetMethod("OnMouseClick", All)!.Invoke(exportProgress, [new MouseEventArgs(MouseButtons.Left, 1, exportProgress.Width - 1, 5, 0)]);
        Check(events.Count == exportEvents, "export prevents concurrent playback, deletion, pause and seek");
        ((Button)Field(active, "_stopButton")!).PerformClick();
        Check(events.Count == exportEvents + 1 && events.Last().StartsWith("StopRequested:"), "export can still be stopped");
        Call(Panel, "SetPlaybackState", active, false, false);
        Check(!exportVideo.Enabled && !((ComboBox)Field(active, "_replayList")!).Enabled, "encoding finalization keeps selection locked");
        Call(Panel, "SetVideoExporting", active, false);
        Check(exportVideo.Enabled && ((ComboBox)Field(active, "_replayList")!).Enabled, "export restores controls after finalization");
        foreach ((bool playing, bool paused) in new[] { (true, false), (true, true), (false, false) })
        {
            Call(Panel, "SetPlaybackState", active, playing, paused); Capture("state:" + playing + ":" + paused, active);
            ((Button)Field(active, "_pauseButton")!).PerformClick(); ((Button)Field(active, "_stopButton")!).PerformClick();
        }
        Call(Panel, "SetDeleting", active, true); Capture("deleting", active); Call(Panel, "SetDeleting", active, false);
        Call(Panel, "SetPlaybackState", active, true, false);
        foreach ((int current, int total) in new[] { (-1, -1), (0, 0), (0, 10), (2, 10), (10, 10), (11, 10), (2, 1), (0, 9999) })
        {
            Observe("progress-call", () => Call(Panel, "SetProgress", active, current, total)); Capture("progress:" + current + ":" + total, active);
        }
        Call(Panel, "SetProgress", active, 3, 10); ((Button)Field(active, "_seekButton")!).PerformClick();
        var progress = (Control)Field(active, "_progressLabel")!;
        typeof(Control).GetMethod("OnMouseClick", All)!.Invoke(progress, [new MouseEventArgs(MouseButtons.Left, 1, progress.Width - 1, 5, 0)]);
        Capture("seek", active); Render("playing", active);
        int before = events.Count;
        Call(Panel, "SetScreenRecording", active, true); Check(events.Count == before, "programmatic recording update is silent");
        ((CheckBox)Field(active, "_screenRecordingCheck")!).Checked = false; Capture("screen-toggle", active);
        Call(Panel, "SetPlaybackState", active, false, false);
        foreach (int mode in Enumerable.Range(0, 256))
        {
            before = events.Count; Call(Panel, "SetDisplayMode", active, mode);
            Check(events.Count == before, "programmatic display update is silent"); Capture("mode:" + mode, active);
        }
        ((CheckBox)Field(active, "_keepOriginalCheck")!).Checked = false;
        foreach (string radio in new[] { "_simplePetsRadio", "_noEffectsRadio", "_standardEffectsRadio" }) ((RadioButton)Field(active, radio)!).Checked = true;
        Capture("display-user", active);
        foreach (string range in new[] { "_recordLadderCheck", "_recordElementCheck", "_recordFreeCheck", "_recordWildCheck" })
        {
            var check = (CheckBox)Field(active, range)!; check.Checked = !check.Checked;
        }
        Capture("scope-user", active);
        Call(Panel, "BuildScreenRecordingMenu", active);
        var menu = (ContextMenuStrip)Field(active, "_screenRecordingMenu")!;
        foreach (ToolStripMenuItem submenu in menu.Items.OfType<ToolStripMenuItem>().Take(2))
            foreach (ToolStripMenuItem item in submenu.DropDownItems) item.PerformClick();
        menu.Items.OfType<ToolStripMenuItem>().Last().PerformClick(); Capture("recording-menu", active);
        Check(events.Count(e => e.StartsWith("ScreenRecordingOptionsChanged:")) >= 5, "menu callbacks preserve each captured choice");
        Call(Panel, "SetFiles", active, new (string, string)[] { ("第一场", "one.jsonl"), ("第二场", "two.jsonl") }, "two.jsonl");
        Capture("same-list-new-selection", active);
        Call(Panel, "SetAccounts", active, Accounts(NewAccount(11, "Alice"), NewAccount(22)), 11u, 22u); Capture("foreign-account", active);
        Call(Panel, "SetFiles", active, Array.Empty<(string, string)>(), null); Capture("empty-list", active);
        Render("empty", active);
        host.Close(); Check(active.IsDisposed, "host close disposes panel");
    }
}

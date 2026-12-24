using System.Collections;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Drawing.Imaging;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

internal sealed record Scenario(string Name, int Mode, string Team, string Preferences,
    string Refresh = "none", bool CloseWhileWaiting = false, int? Target = null);

internal static class Program
{
    private const BindingFlags All = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    private static Type formType = null!, petType = null!, skillType = null!, snapshotType = null!, modeType = null!, preferenceType = null!, preferencesType = null!;
    private static Dictionary<string, string> names = null!;
    private static readonly List<object> observations = new();
    private static string screenshots = "";
    private static bool actions;

    [STAThread]
    private static void Main(string[] args)
    {
        string output = Path.GetFullPath(args[0]);
        AssemblyLoadContext.Default.Resolving += (_, name) =>
        {
            string file = Path.Combine(output, name.Name + ".dll");
            return File.Exists(file) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(file) : null;
        };
        var app = Assembly.LoadFrom(Path.Combine(output, "Mimi.dll"));
        formType = app.GetType("MxClient.UI.Recovered.HealthPressurePlanForm", true)!;
        petType = app.GetType("MxClient.Core.Combat.TeamPet", true)!;
        skillType = app.GetType("MxClient.Core.Combat.TeamSkill", true)!;
        modeType = app.GetType("MxClient.Core.Combat.PressureMode", true)!;
        snapshotType = formType.GetNestedType("Snapshot", All)!;
        preferenceType = formType.GetNestedType("PetPreference", All)!;
        preferencesType = formType.GetNestedType("Preferences", All)!;
        names = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(args[2]))!;
        screenshots = args[3];
        actions = args.Length > 4 && args[4] == "--actions";
        Directory.CreateDirectory(screenshots);
        Application.SetHighDpiMode(HighDpiMode.DpiUnaware);
        Application.EnableVisualStyles();
        var scenarios = new List<Scenario>();
        foreach (int mode in new[] { 0, 1, 2, 99 })
            foreach (string team in new[] { "empty", "mixed", "unconfirmed", "with-null", "seven" })
                foreach (string preferences in new[] { "none", "valid", "duplicates", "invalid" })
                    scenarios.Add(new($"initial/{mode}/{team}/{preferences}", mode, team, preferences));
        foreach (int mode in new[] { 0, 1, 2 })
            foreach (string refresh in new[] { "success", "null", "error", "cancel", "throw", "delayed-success", "delayed-null", "delayed-error", "delayed-cancel" })
                scenarios.Add(new($"refresh/{mode}/{refresh}", mode, "mixed", "valid", refresh));
        foreach (string refresh in new[] { "delayed-success", "delayed-null", "delayed-error", "delayed-cancel" })
            scenarios.Add(new("closed/" + refresh, 0, "mixed", "valid", refresh, true));
        if (actions)
        {
            scenarios.Clear();
            foreach (int mode in new[] { 0, 1, 2 })
            {
                foreach (string refresh in new[] { "success", "null", "error", "cancel", "throw", "delayed-success", "delayed-null", "delayed-error", "delayed-cancel" })
                    scenarios.Add(new($"refresh-click/{mode}/{refresh}", mode, "mixed", "valid", refresh));
                foreach (int target in new[] { 0, 1, 50, 51, 60, 65585 })
                    scenarios.Add(new($"accept/{mode}/{target}", mode, "mixed", "valid", "success", Target: target));
            }
        }
        foreach (Scenario scenario in scenarios) Run(scenario);
        File.WriteAllText(args[1], JsonSerializer.Serialize(new { scenarios = scenarios.Count, observations = observations.Count,
            scope = "Actual loaded WinForms controls, event handlers and pressure models; injected team refresh delegate; no game or operator requests.", results = observations }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"{scenarios.Count} actual pressure-form scenarios; {observations.Count} observations completed");
    }

    private static void Run(Scenario scenario)
    {
        using var pump = new Pump();
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int calls = 0;
        Array team = Team(scenario.Team);
        Func<object?> refreshResult = () =>
        {
            if (scenario.Refresh.EndsWith("error")) throw new IOException("fixture refresh error");
            if (scenario.Refresh.EndsWith("cancel")) throw new OperationCanceledException("fixture refresh canceled");
            if (scenario.Refresh.EndsWith("null")) return null;
            return Activator.CreateInstance(snapshotType, [Team("refreshed"), (int?)50]);
        };
        Func<Task<object?>> invokeRefresh = () =>
        {
            calls++;
            if (scenario.Refresh == "throw") throw new InvalidOperationException("fixture callback threw");
            return Fetch();
        };
        async Task<object?> Fetch()
        {
            if (scenario.Refresh.StartsWith("delayed-")) await gate.Task;
            return refreshResult();
        }
        Delegate? refresh = scenario.Refresh == "none" ? null : (Delegate)typeof(Program).GetMethod(nameof(RefreshDelegate), All)!.MakeGenericMethod(snapshotType).Invoke(null, [invokeRefresh])!;
        Delegate formatter = (Delegate)typeof(Program).GetMethod(nameof(Formatter), All)!.MakeGenericMethod(petType).Invoke(null, null)!;
        using var form = (Form)Activator.CreateInstance(formType, All, null,
            [team, formatter, refresh, Enum.ToObject(modeType, scenario.Mode), Preferences(scenario.Preferences)], null)!;
        SynchronizationContext.SetSynchronizationContext(pump);
        object state = FindState(form);
        var combo = form.Controls.OfType<ComboBox>().Single();
        var checks = form.Controls.OfType<CheckBox>().OrderBy(c => c.Top).ToArray();
        var targets = form.Controls.OfType<NumericUpDown>().OrderBy(c => c.Top).ToArray();
        var refreshButton = form.Controls.OfType<Button>().Single(b => b.Text == "刷新背包");
        var startButton = form.Controls.OfType<Button>().Single(b => b.DialogResult == DialogResult.OK);
        Check(checks.Length == 6 && targets.Length == 6, "six editable rows");
        observations.Add(new { scenario = scenario.Name, phase = "constructor", view = View(form, state), calls });
        form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(-20000, -20000);
        form.Show();
        Application.DoEvents();
        pump.Ready();
        bool suspended = pump.Outstanding > 0;
        if (scenario.Refresh.StartsWith("delayed-"))
            Check(suspended && calls == 1 && !refreshButton.Enabled && !startButton.Enabled, "refresh genuinely suspended with buttons disabled");
        if (scenario.Refresh == "none") Check(calls == 0, "missing callback not called");
        observations.Add(new { scenario = scenario.Name, phase = "shown", view = View(form, state), calls, suspended, errors = pump.Errors.ToArray() });
        if (scenario.CloseWhileWaiting) form.Close();
        gate.TrySetResult();
        pump.Drain();
        Application.DoEvents();
        observations.Add(new { scenario = scenario.Name, phase = "refresh-finished", view = View(form, state), calls, errors = pump.Errors.ToArray() });
        if (!form.IsDisposed)
        {
            if (scenario.Refresh.EndsWith("success"))
                Check(calls == 1 && (int?)Field(state, "fHt0dwlsRXY") == 50 && !(bool)Field(state, "jmS0dts2Jla")!, "successful refresh updates guard bonus");
            if (actions)
            {
                if (scenario.Target.HasValue)
                {
                    combo.SelectedIndex = scenario.Mode;
                    foreach (CheckBox check in checks) check.Checked = false;
                    checks[0].Checked = true;
                    if (targets[0].Enabled) targets[0].Value = scenario.Target.Value;
                    startButton.PerformClick();
                    observations.Add(new { scenario = scenario.Name, phase = "accept-target", view = View(form, state), calls });
                }
                else
                {
                    gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                    refreshButton.PerformClick();
                    Application.DoEvents();
                    pump.Ready();
                    Check(calls == 2, "refresh button invokes the actual second handler");
                    bool clickSuspended = pump.Outstanding > 0;
                    if (scenario.Refresh.StartsWith("delayed-"))
                        Check(clickSuspended && !refreshButton.Enabled && !startButton.Enabled, "clicked refresh genuinely suspended");
                    observations.Add(new { scenario = scenario.Name, phase = "refresh-clicked", view = View(form, state), calls, clickSuspended, errors = pump.Errors.ToArray() });
                    gate.TrySetResult();
                    pump.Drain();
                    observations.Add(new { scenario = scenario.Name, phase = "refresh-click-finished", view = View(form, state), calls, errors = pump.Errors.ToArray() });
                }
                form.Close();
                Check(pump.Outstanding == 0, "additional event handlers completed");
                SynchronizationContext.SetSynchronizationContext(null);
                return;
            }
            foreach (int mode in new[] { 2, 1, 0, 2 })
            {
                combo.SelectedIndex = mode;
                for (int i = 0; i < checks.Length; i++)
                    if (checks[i].Enabled && checks[i].Tag != null)
                    {
                        checks[i].Checked = i % 2 == 0;
                        if (targets[i].Enabled) targets[i].Value = i == 0 ? 0 : 60;
                    }
                observations.Add(new { scenario = scenario.Name, phase = "mode-" + mode, view = View(form, state), calls });
            }
            foreach (CheckBox check in checks) check.Checked = false;
            startButton.PerformClick();
            observations.Add(new { scenario = scenario.Name, phase = "accept-empty", view = View(form, state), calls });
            foreach (CheckBox check in checks.Where(c => c.Enabled && c.Tag != null)) check.Checked = true;
            startButton.PerformClick();
            observations.Add(new { scenario = scenario.Name, phase = "accept-selected", view = View(form, state), calls });
            if (scenario.Name == "initial/2/mixed/none")
            {
                using var bitmap = new Bitmap(form.Width, form.Height);
                form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
                bitmap.Save(Path.Combine(screenshots, "pressure-plan.png"), ImageFormat.Png);
            }
            form.Close();
        }
        Check(pump.Outstanding == 0, "async handlers completed");
        SynchronizationContext.SetSynchronizationContext(null);
    }

    private static Func<Task<T?>> RefreshDelegate<T>(Func<Task<object?>> invoke) where T : class
        => async () => (T?)await invoke();
    private static Func<T, string> Formatter<T>() => pet => $"{Property(pet!, "Slot")}号 / 宠物{Property(pet!, "Species")}";
    private static Array Team(string kind)
    {
        int count = kind == "empty" ? 0 : kind == "seven" ? 7 : 6;
        Array result = Array.CreateInstance(petType, count);
        for (int i = 0; i < count; i++)
        {
            if (kind == "with-null" && i == 2) continue;
            int species = i % 2 == 0 ? 2368 : 100 + i;
            uint caught = kind == "unconfirmed" && i == 1 ? 0u : (uint)(1000 + i);
            object pet = Activator.CreateInstance(petType, [i + 1, species, 100, Array.CreateInstance(skillType, 0), caught])!;
            petType.GetProperty("BagHp")!.SetValue(pet, (ushort)(kind == "refreshed" ? 40 + i : 100 + i));
            petType.GetProperty("BagMaxHp")!.SetValue(pet, (ushort)300);
            result.SetValue(pet, i);
        }
        return result;
    }
    private static object? Preferences(string kind)
    {
        if (kind == "none") return null;
        var values = new List<object?>();
        for (int i = 0; i < 6; i++)
            values.Add(Activator.CreateInstance(preferenceType, [i % 2 == 0 ? 2368 : 100 + i, (uint)(1000 + i), i + 1, i % 2 == 0, i == 0, i == 0 ? 0 : 80]));
        if (kind == "duplicates") values.Add(values[0]);
        if (kind == "invalid")
        {
            values.Add(null);
            foreach (object[] item in new[] { new object[] { -1, 100u, 1, true, true, 10 }, new object[] { 2368, 0u, 1, true, true, 10 }, new object[] { 2368, 1001u, 1, true, true, -1 }, new object[] { 2368, 1002u, 1, true, true, 65586 } })
                values.Add(Activator.CreateInstance(preferenceType, item));
        }
        Array array = Array.CreateInstance(preferenceType, values.Count);
        for (int i = 0; i < values.Count; i++) array.SetValue(values[i], i);
        return Activator.CreateInstance(preferencesType, [Enum.ToObject(modeType, 0), array]);
    }
    private static object? Property(object value, string name) => value.GetType().GetProperty(name, All)!.GetValue(value);
    private static object? Field(object state, string name) => (state.GetType().GetField(name, All) ?? state.GetType().GetField(names[name], All))!.GetValue(state);
    private static object FindState(Form form)
    {
        var stateType = formType.GetNestedType("CallbackScope20_0", All) ?? formType.GetNestedType("PlanEditorState", All)!;
        object? Find(object? target, int depth)
        {
            if (target == null || depth > 3) return null;
            if (target.GetType() == stateType) return target;
            foreach (var field in target.GetType().GetFields(All).Where(f => !f.IsStatic && f.FieldType.IsNested && f.FieldType.Assembly == formType.Assembly))
            {
                object? found = Find(field.GetValue(target), depth + 1);
                if (found != null) return found;
            }
            return null;
        }
        object key = typeof(Control).GetFields(All).Single(f => f.IsStatic && f.Name.Equals("s_clickEvent", StringComparison.OrdinalIgnoreCase)).GetValue(null)!;
        foreach (Button button in form.Controls.OfType<Button>())
        {
            var events = (EventHandlerList)typeof(Component).GetProperty("Events", All)!.GetValue(button)!;
            foreach (Delegate handler in events[key]?.GetInvocationList() ?? [])
            {
                object? found = Find(handler.Target, 0);
                if (found != null) return found;
            }
        }
        throw new InvalidOperationException("Actual event handler does not retain expected editor state");
    }
    private static object View(Form form, object state)
    {
        var values = new SortedDictionary<string, object?>
        {
            ["disposed"] = form.IsDisposed,
            ["refreshing"] = Field(state, "qqQ0dmjquSn"), ["refreshFailed"] = Field(state, "jmS0dts2Jla"),
            ["guardBonus"] = Field(state, "fHt0dwlsRXY"),
            ["regular"] = Dictionary(Field(state, "nSQ0djXc9ZL")!),
            ["snow"] = Dictionary(Field(state, "ylR0dB3rbOC")!),
            ["targets"] = Dictionary(Field(state, "xWN0dZsXW2F")!)
        };
        if (form.IsDisposed) return values;
        values["title"] = form.Text;
        values["size"] = new[] { form.ClientSize.Width, form.ClientSize.Height };
        values["dialogResult"] = form.DialogResult.ToString();
        values["controls"] = form.Controls.Cast<Control>().Select(c => new
        {
            type = c.GetType().Name, text = c.Text, bounds = new[] { c.Left, c.Top, c.Width, c.Height },
            c.Enabled, c.Visible, c.AccessibleName, font = c.Font.Name, size = c.Font.Size,
            checkedValue = c is CheckBox check ? (bool?)check.Checked : null,
            number = c is NumericUpDown number ? (decimal?)number.Value : null,
            selected = c is ComboBox combo ? (int?)combo.SelectedIndex : null,
            pet = c.Tag?.GetType() == petType ? new { slot = Property(c.Tag, "Slot"), species = Property(c.Tag, "Species"), caught = Property(c.Tag, "CatchTime"), hp = Property(c.Tag, "BagHp") } : null
        }).ToArray();
        object? plan = formType.GetProperty("y2bySevVlad", All)!.GetValue(form);
        values["plan"] = plan == null ? null : plan.GetType().GetProperties(All).Where(p => p.GetMethod?.IsPublic == true && p.GetIndexParameters().Length == 0).ToDictionary(p => p.Name, p => p.GetValue(plan));
        object? preferences = formType.GetProperty("YUiyS38yqLW", All)!.GetValue(form);
        values["preferences"] = preferences == null ? null : new
        {
            mode = Property(preferences, "Mode")!.ToString(),
            pets = ((IEnumerable)Property(preferences, "Pets")!).Cast<object>().Select(p => new { species = Property(p, "Species"), caught = Property(p, "CatchTime"), slot = Property(p, "Slot"), regular = Property(p, "RegularPicked"), snow = Property(p, "SnowPicked"), target = Property(p, "TargetHp") }).ToArray()
        };
        var selections = (IEnumerable)formType.GetMethod("EeXySidiqFA", All)!.Invoke(form, null)!;
        values["selections"] = selections.Cast<object>().Select(s => new { slot = Property(Property(s, "Pet")!, "Slot"), target = s.GetType().GetMethod("Ert0JXN0SRY", All)!.Invoke(s, null) }).ToArray();
        values["acceptedGuardBonus"] = formType.GetMethod("rbEySVnWiQi", All)!.Invoke(form, null);
        return values;
    }
    private static object Dictionary(object dictionary) => ((IDictionary)dictionary).Keys.Cast<object>().Select(key => new { key = key.ToString(), value = ((IDictionary)dictionary)[key] }).OrderBy(item => item.key).ToArray();
    private static void Check(bool condition, string reason)
    {
        if (!condition) throw new InvalidOperationException("FAILED: " + reason);
    }
}

internal sealed class Pump : SynchronizationContext, IDisposable
{
    private readonly ConcurrentQueue<(SendOrPostCallback Callback, object? State)> queue = new();
    private readonly AutoResetEvent ready = new(false);
    internal int Outstanding;
    internal readonly List<string> Errors = new();
    public override void OperationStarted() => Outstanding++;
    public override void OperationCompleted() => Outstanding--;
    public override void Post(SendOrPostCallback d, object? state) { queue.Enqueue((d, state)); ready.Set(); }
    internal void Ready()
    {
        while (queue.TryDequeue(out var item))
        {
            try { item.Callback(item.State); }
            catch (Exception ex) { Errors.Add(ex.GetType().Name + ":" + ex.Message); }
        }
    }
    internal void Drain()
    {
        DateTime deadline = DateTime.UtcNow.AddSeconds(10);
        while (Outstanding != 0 || !queue.IsEmpty)
        {
            if (DateTime.UtcNow > deadline) throw new TimeoutException("Pressure form handler did not finish");
            Ready();
            Application.DoEvents();
            if (Outstanding != 0 && queue.IsEmpty) ready.WaitOne(10);
        }
    }
    public void Dispose() => ready.Dispose();
}

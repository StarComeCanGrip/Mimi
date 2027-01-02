using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Json;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: MicroOperationFormChecks <Mimi.dll>");
            return 2;
        }

        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.OutputEncoding = new UTF8Encoding(false);
        try
        {
            var app = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
            var run = typeof(Program).GetMethod(nameof(Run), BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(app.GetType("MxClient.UI.Recovered.MicroOperationAssistantForm", true)!,
                    app.GetType("MxClient.Core.Pet.Recovered.MicroOperationPet", true)!,
                    app.GetType("MxClient.Core.Pet.Recovered.MicroOperationSkill", true)!);
            return (int)run.Invoke(null, [app])!;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.GetBaseException());
            return 1;
        }
    }

    private static int Run<TForm, TPet, TSkill>(Assembly app) where TForm : Form
    {
        var choiceType = app.GetType("MxClient.UI.CommonRoutineChoice", true)!;
        var preferencesType = app.GetType("MxClient.UI.RoutinePreferences", true)!;
        var click = typeof(Control).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int failures = 0;
        void Observe(string name, object state, bool valid)
        {
            Console.Write(JsonSerializer.Serialize(new { name, state }) + "\n");
            if (valid) return;
            failures++;
            Console.Error.WriteLine($"FAIL {name}");
        }

        static TPet Pet(int slot, int species, uint time, params (ushort Id, int Pp)[] skills)
        {
            var entries = skills.Select(skill => (TSkill)Activator.CreateInstance(typeof(TSkill),
                skill.Id, $"skill-{skill.Id}", skill.Pp, 8)!).ToArray();
            return (TPet)Activator.CreateInstance(typeof(TPet), slot, $"pet-{species}", entries, species, time)!;
        }

        object Choice(int species, uint time, ushort skill, int count, bool cancel) =>
            Activator.CreateInstance(choiceType, species, time, skill, count, cancel)!;

        static object? Property(object value, string name) => value.GetType().GetProperty(name)!.GetValue(value);
        static T Selection<T>(TForm form, string name, string legacy) =>
            typeof(TForm).GetProperty(name) is { } property ? (T)property.GetValue(form)!
                : (T)typeof(TForm).GetMethod(legacy, Type.EmptyTypes)!.Invoke(form, null)!;

        const string ready = "请在对局开始前执行。";
        const string missing = "上次选择的宠物不在当前队伍，请重新选择。";
        const string changed = "上次选择的技能已更换，请重新选择技能。";
        const string depleted = "当前技能 PP 已耗尽，请选择其他技能。";
        const string empty = "请先点「刷新队伍」。列表仍为空时，请在游戏里打开宠物背包后再试。";
        const string noSkills = "当前宠物暂无可选技能，请更换宠物或刷新队伍。";
        const string refreshed = "队伍已刷新。";
        string rejected = "暂时无法刷新，执行前会重新确认队伍。";
        const string busy = "正在刷新队伍…";
        const string triple = "妙舞凝睇可连用 3 次，按回合结算核对 PP。";
        bool legacyForm = typeof(TForm).GetProperty("CancelBloodline") == null;
        if (legacyForm) rejected = "暂时无法刷新，可继续使用当前队伍。";

        void CheckHint(string name, string text, string expected)
        {
            bool garbled = text.IndexOfAny(['?', '？', '�']) >= 0;
            Observe(name + "-hint", new { text, garbled }, text == expected && !garbled);
        }

        var first = Pet(1, 100, 101, (11, 5), (12, 0), (13, -1));
        var second = Pet(2, 100, 202, (21, 4), (22, 6));
        var combo = Pet(3, 3285, 303, (3615, 1), (23, 2));
        TPet[] team = [];
        Func<Task<bool>> refresh = () => Task.FromResult(true);
        Func<TForm, Task> execute = _ => Task.CompletedTask;
        int callbacks = 0;

        TForm Create(object? choice = null)
        {
            Func<IReadOnlyList<TPet>> readTeam = () => team;
            Func<Task<bool>> request = () => refresh();
            Func<TForm, Task> submit = form =>
            {
                callbacks++;
                return execute(form);
            };
            var preferences = choice == null ? null : Activator.CreateInstance(preferencesType, false, choice, null);
            return (TForm)Activator.CreateInstance(typeof(TForm), readTeam, request, preferences, submit)!;
        }

        void Check(TForm form, string name, int pet, int skill, int maximum, int count, bool cancel, string hint)
        {
            var ui = new CommonPage(form);
            bool enabled = hint is ready or refreshed or triple || hint == rejected;
            var state = new
            {
                pets = ui.Pets.Items.Cast<object>().Select(item => item.ToString()).ToArray(),
                skills = ui.Skills.Items.Cast<object>().Select(item => item.ToString()).ToArray(),
                pet = ui.Pets.SelectedIndex, skill = ui.Skills.SelectedIndex, pp = ui.Pp.Text,
                maximum = ui.Count.Maximum, count = ui.Count.Value, cancel = ui.Cancel.Checked,
                petsEnabled = ui.Pets.Enabled, skillsEnabled = ui.Skills.Enabled, countEnabled = ui.Count.Enabled,
                refreshEnabled = ui.Refresh.Enabled, runEnabled = ui.Run.Enabled, callbacks
            };
            Observe(name, state, !form.Visible && ui.Tabs.Enabled && state.pet == pet && state.skill == skill &&
                state.maximum == maximum && state.count == count && state.cancel == cancel &&
                state.petsEnabled && state.refreshEnabled && state.countEnabled == enabled &&
                state.runEnabled == enabled && state.skillsEnabled == (skill >= 0 || hint == changed));
            CheckHint(name, ui.Hint.Text, hint);
        }

        void CheckInitial(string name, object? choice, int pet, int skill, int max, int count, bool cancel, string hint)
        {
            using var form = Create(choice);
            Check(form, name, pet, skill, max, count, cancel, hint);
        }

        CheckInitial("empty", null, -1, -1, 1, 1, false, empty);
        team = [Pet(1, 100, 101)];
        CheckInitial("no-skills", null, 0, -1, 1, 1, false, noSkills);
        team = [first, second, combo];
        CheckInitial("zero-time-preference", Choice(100, 0, 22, 5, true), 0, 0, 5, 1, false, ready);
        CheckInitial("stale-pet", Choice(100, 999, 22, 2, true), -1, -1, 1, 1, false, missing);
        CheckInitial("wrong-species", Choice(101, 202, 22, 2, true), -1, -1, 1, 1, false, missing);
        CheckInitial("stale-skill", Choice(100, 202, 55, 2, true), 1, -1, 1, 1, false, changed);
        CheckInitial("remember-upper", Choice(100, 202, 22, 99, true), 1, 1, 6, 6, true, ready);
        CheckInitial("remember-lower", Choice(100, 202, 21, 0, false), 1, 0, 4, 1, false, ready);
        team = [first, Pet(2, 100, 101, (11, 4))];
        CheckInitial("duplicate-time", Choice(100, 101, 11, 1, false), -1, -1, 1, 1, false, missing);

        team = [first, second, combo];
        using var main = Create();
        var page = new CommonPage(main);
        Check(main, "default", 0, 0, 5, 1, false, ready);
        page.Skills.SelectedIndex = 1;
        Check(main, "zero-pp", 0, 1, 1, 1, false, depleted);
        page.Skills.SelectedIndex = 2;
        Check(main, "unknown-pp", 0, 2, 10, 1, false, ready);
        page.Count.Value = 7;
        page.Cancel.Checked = true;
        page.Pets.SelectedIndex = 2;
        Check(main, "change-pet", 2, 0, 3, 1, false, triple);
        page.Count.Value = 3;
        page.Skills.SelectedIndex = 1;
        Check(main, "skill-clamp", 2, 1, 2, 2, false, ready);
        page.Pets.SelectedIndex = 1;
        page.Skills.SelectedIndex = 1;
        page.Count.Value = 5;
        page.Cancel.Checked = true;

        void Refresh(string name, bool success, params TPet[] nextTeam)
        {
            int calls = 0;
            bool disabled = false;
            string text = "";
            refresh = () =>
            {
                calls++;
                disabled = !page.Pets.Enabled && !page.Skills.Enabled && !page.Count.Enabled &&
                    !page.Refresh.Enabled && !page.Run.Enabled;
                text = page.Hint.Text;
                team = nextTeam;
                return Task.FromResult(success);
            };
            click.Invoke(page.Refresh, [EventArgs.Empty]);
            Observe(name + "-busy", new { calls, disabled }, calls == 1 && disabled);
            CheckHint(name + "-busy", text, busy);
        }

        var moved = Pet(4, 100, 202, (22, 3), (21, 4));
        Refresh("success", true, moved, first);
        Check(main, "reordered", 0, 0, 3, 3, true, refreshed);
        Refresh("failed", false, moved, first);
        Check(main, "keep-selection", 0, 0, 3, 3, true, rejected);
        Refresh("removed", true, first);
        Check(main, "missing-after-refresh", -1, -1, 1, 1, false, missing);
        Refresh("restored", true, first, moved);
        Check(main, "restored-selection", 1, 0, 3, 3, true, refreshed);

        void Submit(TForm form, string name, int slot, uint time, ushort skill, int rounds, bool cancel)
        {
            var ui = new CommonPage(form);
            string title = form.Text;
            int before = callbacks;
            execute = sender =>
            {
                var preferences = Property(sender, "Preferences")!;
                var common = Property(preferences, "Common");
                var special = typeof(TForm).GetProperty("Special") ?? typeof(TForm).GetProperty("MGuyOdkJhwh")!;
                var actual = new
                {
                    slot = (int)Property(sender, "Slot")!,
                    species = Selection<int>(sender, "Species", "IsTyOGcqHnd"),
                    skill = Selection<ushort>(sender, "Skill", "q0YyOMWdHMc"),
                    rounds = Selection<int>(sender, "Rounds", "OopyOcErXK4"),
                    cancelBloodline = Selection<bool>(sender, "CancelBloodline", "xWhyOLFV2p0"),
                    special = special.GetValue(sender) != null, specialTab = (bool)Property(preferences, "SpecialTab")!,
                    common, tabsEnabled = ui.Tabs.Enabled, title = sender.Text
                };
                var expected = time == 0 ? null : Choice(100, time, skill, rounds, cancel);
                Observe(name, actual, ReferenceEquals(form, sender) && !sender.Visible && !actual.tabsEnabled &&
                    actual.title == title + " · 执行中" && actual.slot == slot && actual.species == 100 && actual.skill == skill &&
                    actual.rounds == rounds && actual.cancelBloodline == cancel && !actual.special && !actual.specialTab &&
                    Equals(common, expected));
                return Task.CompletedTask;
            };
            click.Invoke(ui.Run, [EventArgs.Empty]);
            Observe(name + "-return", new { callbacks, form.Text, ui.Tabs.Enabled },
                callbacks == before + 1 && form.Text == title && ui.Tabs.Enabled && !form.Visible);
        }

        Submit(main, "callback", 4, 202, 22, 3, true);
        Check(main, "after-submit", 1, 0, 3, 3, true, ready);
        Refresh("lost-skill", true, Pet(4, 100, 202, (21, 4)));
        Check(main, "skill-replaced", 0, -1, 1, 1, false, changed);
        page.Skills.SelectedIndex = 0;
        Check(main, "reselected", 0, 0, 4, 1, false, ready);
        team = [Pet(3, 100, 0, (33, 2))];
        using var unconfirmed = Create();
        Submit(unconfirmed, "unconfirmed-callback", 3, 0, 33, 1, false);
        Check(unconfirmed, "slot-fallback", 0, 0, 2, 1, false, ready);

        foreach (string scenario in new[] { "throw", "faulted-task" })
        {
            using var form = Create();
            var ui = new CommonPage(form);
            var failure = new InvalidOperationException("synthetic");
            refresh = () => scenario == "throw" ? throw failure : Task.FromException<bool>(failure);
            var previous = SynchronizationContext.Current;
            var context = new RefreshContext();
            try
            {
                SynchronizationContext.SetSynchronizationContext(context);
                click.Invoke(ui.Refresh, [EventArgs.Empty]);
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(previous);
            }
            var result = new
            {
                error = context.Error?.Message, refreshEnabled = ui.Refresh.Enabled, petsEnabled = ui.Pets.Enabled,
                skillsEnabled = ui.Skills.Enabled, countEnabled = ui.Count.Enabled, runEnabled = ui.Run.Enabled, callbacks
            };
            Observe(scenario, result, ReferenceEquals(context.Error, legacyForm ? failure : null) &&
                result.refreshEnabled == !legacyForm && result.petsEnabled == !legacyForm &&
                !result.skillsEnabled && !result.countEnabled && !result.runEnabled && callbacks == 2);
            CheckHint(scenario, ui.Hint.Text, legacyForm ? busy : "刷新失败：synthetic");
        }
        return failures == 0 ? 0 : 1;
    }
}

internal sealed class RefreshContext : SynchronizationContext
{
    public Exception? Error { get; private set; }

    public override void Post(SendOrPostCallback callback, object? state)
    {
        try
        {
            callback(state);
        }
        catch (InvalidOperationException error) when (error.Message == "synthetic")
        {
            Error = error;
        }
    }
}

internal sealed class CommonPage
{
    public TabControl Tabs { get; }
    public ComboBox Pets { get; }
    public ComboBox Skills { get; }
    public NumericUpDown Count { get; }
    public CheckBox Cancel { get; }
    public Button Refresh { get; }
    public Button Run { get; }
    public Label Pp { get; }
    public Label Hint { get; }

    public CommonPage(Form form)
    {
        Tabs = form.Controls.OfType<TabControl>().Single();
        var page = Tabs.TabPages.Cast<TabPage>().Single(tab => tab.Text == "通用技能 PP");
        var inputs = page.Controls.OfType<Panel>().Single().Controls;
        Pets = inputs.OfType<ComboBox>().Single(box => box.AccessibleName == "出战宠物");
        Skills = inputs.OfType<ComboBox>().Single(box => box.AccessibleName == "施放技能");
        Count = inputs.OfType<NumericUpDown>().Single();
        Cancel = inputs.OfType<CheckBox>().Single();
        Refresh = inputs.OfType<Button>().Single();
        Run = page.Controls.OfType<Button>().Single();
        Pp = inputs.OfType<Label>().Single(label => label.Text.StartsWith("剩余 PP", StringComparison.Ordinal));
        Hint = page.Controls.OfType<Label>().Single(label => label.Top > Run.Top - Run.Height);
    }
}

using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Json;

internal static class Program
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: SpecialRoutinePanelChecks <Mimi.dll>");
            return 2;
        }

        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.OutputEncoding = new UTF8Encoding(false);
        try
        {
            var app = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
            Type PetType(string name) => app.GetType("MxClient.Core.Pet.Recovered." + name, true)!;
            var run = typeof(Program).GetMethod(nameof(Run), BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(PetType("MicroOperationPet"), PetType("MicroOperationSkill"), PetType("SpecialRoutineSelection"));
            return (int)run.Invoke(null, [app])!;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.GetBaseException());
            return 1;
        }
    }

    private static int Run<TPet, TSkill, TSelection>(Assembly app) where TPet : class
    {
        var panelType = app.GetType("MxClient.UI.Recovered.SpecialRoutinePanel", true)!;
        var constructor = panelType.GetConstructors(Instance).Single();
        var refreshTargets = panelType.GetMethod("RefreshTargets", Instance) ?? panelType.GetMethod("v9nyd3nGYRE", Instance)
            ?? throw new MissingMethodException(panelType.FullName, "RefreshTargets");
        var kindType = app.GetType("MxClient.Core.Pet.Recovered.SpecialRoutineKind", true)!;
        var choiceType = app.GetType("MxClient.UI.SpecialRoutineChoice", true)!;
        var times = new Dictionary<TPet, uint>(ReferenceEqualityComparer.Instance);
        TPet[] team = [];
        int actions = 0;
        int failures = 0;

        TPet Pet(int slot, int species, uint time, params (ushort Id, int Pp)[] skills)
        {
            var entries = skills.Select(skill => (TSkill)Activator.CreateInstance(typeof(TSkill),
                skill.Id, $"skill-{skill.Id}", skill.Pp, 4)!).ToArray();
            var pet = (TPet)Activator.CreateInstance(typeof(TPet), slot, $"pet-{species}", entries, species, time)!;
            times.Add(pet, time);
            return pet;
        }

        TPet Noge(int slot, uint time, int pp = 4) => Pet(slot, 2962, time, (2682, pp), (2684, 2));

        UserControl Create(Func<Task<bool>>? refresh, string? kind = null, uint time = 0)
        {
            var choice = kind == null ? null : Activator.CreateInstance(choiceType, Enum.Parse(kindType, kind), time);
            Func<IReadOnlyList<TPet>> readTeam = () => team;
            Action<TSelection> recordOnly = _ => actions++;
            return (UserControl)constructor.Invoke([readTeam, refresh, recordOnly, choice]);
        }

        static Button RefreshButton(Control panel) => panel.Controls.OfType<Button>().Single(button => button.Name != "specialRun");
        static string Ready(int pp) => $"当前防控 PP：{pp}。请在对局开始前执行。";
        const string missing = "队伍中没有对应宠物，请刷新队伍。";
        const string choose = "请选择要操作的那只宠物。";
        const string depleted = "当前防控技能已是 0 PP，无需再压。";

        void Check(Control panel, string name, int modeIndex, uint[] expected, int selected, string hint,
            bool canRun = false, bool busy = false)
        {
            var mode = (ComboBox)panel.Controls["specialMode"]!;
            var targets = (ComboBox)panel.Controls["specialPet"]!;
            var actual = new
            {
                name, mode = mode.SelectedIndex, modeName = mode.SelectedItem?.ToString(),
                times = targets.Items.Cast<TPet>().Select(pet => times[pet]).ToArray(),
                selected = targets.SelectedIndex,
                catchTime = targets.SelectedItem is TPet pet ? times[pet] : (uint?)null,
                hint = panel.Controls["specialHint"]!.Text,
                run = panel.Controls["specialRun"]!.Enabled,
                modeEnabled = mode.Enabled, petEnabled = targets.Enabled, refreshEnabled = RefreshButton(panel).Enabled,
                actions
            };
            Console.Write(JsonSerializer.Serialize(actual) + "\n");
            if (actual.mode == modeIndex && actual.times.SequenceEqual(expected) && actual.selected == selected &&
                actual.catchTime == (selected < 0 ? (uint?)null : expected[selected]) && actual.hint == hint &&
                actual.run == canRun && actual.modeEnabled == !busy && actual.petEnabled == !busy &&
                actual.refreshEnabled == !busy && actions == 0) return;
            failures++;
            Console.Error.WriteLine($"FAIL {name}: expected mode {modeIndex}, targets [{string.Join(',', expected)}], index {selected}, hint {hint}, run {canRun}, busy {busy}");
        }

        Func<Task<bool>> onRefresh = () => Task.FromResult(true);
        using var panel = Create(() => onRefresh());
        var modes = (ComboBox)panel.Controls["specialMode"]!;
        var targets = (ComboBox)panel.Controls["specialPet"]!;
        void ReplaceTeam(params TPet[] pets)
        {
            team = pets;
            refreshTargets.Invoke(panel, null);
        }

        Check(panel, "empty", 0, [], -1, missing);
        var other = Pet(1, 100, 101, (2682, 4));
        var aodenuo = Pet(3, 3220, 303, (3383, 2));
        var elena = Pet(4, 2810, 404, (2433, 3));
        ReplaceTeam(other, aodenuo, elena);
        Check(panel, "wrong-species", 0, [], -1, missing);
        ReplaceTeam(other, Noge(2, 101), aodenuo, elena);
        Check(panel, "only-match", 0, [101], 0, Ready(4), true);
        modes.SelectedIndex = 2;
        Check(panel, "aodenuo", 2, [303], 0, Ready(2), true);
        modes.SelectedIndex = 3;
        Check(panel, "elena", 3, [404], 0, Ready(3), true);
        ReplaceTeam(other, Noge(2, 101), Noge(3, 202), elena);
        modes.SelectedIndex = 0;
        Check(panel, "same-species", 0, [101, 202], -1, choose);
        targets.SelectedIndex = 1;
        Check(panel, "manual-choice", 0, [101, 202], 1, Ready(4), true);
        ReplaceTeam(Noge(1, 202), Noge(2, 101));
        Check(panel, "reordered", 0, [202, 101], 0, Ready(4), true);
        ReplaceTeam(Noge(2, 101));
        Check(panel, "selected-gone", 0, [101], -1, choose);
        ReplaceTeam(Noge(1, 202), Noge(2, 202));
        Check(panel, "duplicate-time", 0, [202, 202], -1, choose);
        ReplaceTeam(Noge(1, 101), Noge(2, 202));
        Check(panel, "selected-returns", 0, [101, 202], 1, Ready(4), true);
        using (var remembered = Create(null, "NogeZero", 101))
            Check(remembered, "remembered-mode", 1, [101, 202], 0, Ready(4), true);
        using (var stale = Create(null, "NogeOne", 999))
            Check(stale, "remembered-stale", 0, [101, 202], -1, choose);

        ReplaceTeam(Noge(1, 0));
        targets.SelectedIndex = 0;
        Check(panel, "unconfirmed", 0, [0], 0, "请刷新队伍，确认当前宠物。");
        ReplaceTeam(Pet(1, 2962, 202, (2684, 4)));
        targets.SelectedIndex = 0;
        Check(panel, "missing-skill", 0, [202], 0, "所选宠物未携带需要的防控技能，请更换技能后刷新。");
        ReplaceTeam(Noge(1, 202, -1));
        Check(panel, "unknown-pp", 0, [202], 0, "当前 PP 未知，请刷新队伍。");
        ReplaceTeam(Noge(1, 202, 1));
        Check(panel, "already-one", 0, [202], 0, "乾明四至已是 1 PP，无需再压。");
        ReplaceTeam(Noge(1, 202, 3));
        Check(panel, "insufficient-pp", 0, [202], 0, "请先将乾明四至恢复到 4 PP，再执行压 1。");
        ReplaceTeam(Pet(1, 2962, 202, (2682, 4)));
        Check(panel, "missing-secondary", 0, [202], 0, "压 1 需要携带若木凰仪，请更换技能后刷新。");
        ReplaceTeam(Pet(1, 2962, 202, (2682, 4), (2684, 2), (2670, 1)));
        Check(panel, "conflicting-skill", 0, [202], 0, "已携带萤光业焰，请恢复原技能配置后再执行压 1。");
        modes.SelectedIndex = 1;
        Check(panel, "same-species-mode-change", 1, [202], 0, Ready(4), true);
        ReplaceTeam(Noge(1, 202, 0));
        Check(panel, "depleted", 1, [202], 0, depleted);

        void ClickRefresh(string name, Func<Task<bool>> response, string expectedHint, bool canRun = false)
        {
            int calls = 0;
            onRefresh = () =>
            {
                calls++;
                Check(panel, name + "-busy", 1, [202], 0, "正在刷新队伍…", busy: true);
                return response();
            };
            RefreshButton(panel).PerformClick();
            if (calls != 1) throw new InvalidOperationException($"{name}: refresh callback count {calls}");
            Check(panel, name, 1, [202], 0, expectedHint, canRun);
        }

        ClickRefresh("success", () =>
        {
            team = [Noge(2, 202, 2)];
            return Task.FromResult(true);
        }, Ready(2), true);
        ClickRefresh("rejected", () => Task.FromResult(false), "未能刷新队伍，请稍后重试。");
        ClickRefresh("throw", () => throw new InvalidOperationException("synthetic"), "刷新失败：synthetic");
        ClickRefresh("faulted", () => Task.FromException<bool>(new InvalidOperationException("fault")), "刷新失败：fault");
        ClickRefresh("retry", () => Task.FromResult(true), Ready(2), true);
        return failures == 0 ? 0 : 1;
    }
}

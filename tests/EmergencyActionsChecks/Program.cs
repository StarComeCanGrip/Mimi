using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: EmergencyActionsChecks <Mimi.dll>");
            return 2;
        }

        try
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
            var app = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
            var run = typeof(Program).GetMethod(nameof(Run), BindingFlags.Static | BindingFlags.NonPublic)!
                .MakeGenericMethod(app.GetType("MxClient.Core.Pet.Recovered.EmergencyPetOption", true)!,
                    app.GetType("MxClient.Core.Pet.Recovered.EmergencySkillOption", true)!);
            return (int)run.Invoke(null, [app.GetType("MxClient.UI.Recovered.EmergencyActionsForm", true)])!;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.GetBaseException());
            return 1;
        }
    }

    private static int Run<TPet, TSkill>(Type formType)
    {
        static TPet Pet(int slot, string name, params (ushort Id, string Name)[] skills)
        {
            var options = skills.Select(skill => (TSkill)Activator.CreateInstance(typeof(TSkill), skill.Id, skill.Name)!).ToArray();
            return (TPet)Activator.CreateInstance(typeof(TPet), slot, name, options)!;
        }

        var lead = Pet(1, "甲", (101, "一技"), (0, "占位"), (103, ""), (104, "四技"));
        var reserve = Pet(3, "乙", (301, "后排技"), (302, "二技"));
        var last = Pet(6, "丙", (601, "末位技"));
        TPet[] team = [];
        int active = 0;
        var dead = new HashSet<int>();
        bool canSwitch = false;
        var calls = new List<string>();
        Func<(IReadOnlyList<TPet>, int, IReadOnlySet<int>, bool)> data = () => (team, active, dead, canSwitch);
        using var form = (Form)Activator.CreateInstance(formType, data,
            new Action<int, ushort>((slot, skill) => calls.Add($"skill:{slot}:{skill}")),
            new Action<int>(slot => calls.Add($"switch:{slot}")),
            new Action(() => calls.Add("enter")),
            new Action<int, ushort>((slot, skill) => calls.Add($"reserve-skill:{slot}:{skill}")),
            new Action<int, int>((from, to) => calls.Add($"reserve-switch:{from}:{to}")),
            new Action(() => calls.Add("cancel")))!;

        MethodInfo Command(params Type[] signature) => formType
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Single(method => method.ReturnType == typeof(void) &&
                method.GetParameters().Select(parameter => parameter.ParameterType).SequenceEqual(signature));
        var refresh = Command(typeof(bool)).CreateDelegate<Action<bool>>(form);
        var resetReservation = Command().CreateDelegate<Action>(form);
        var setBattleState = Command(typeof(bool), typeof(bool)).CreateDelegate<Action<bool, bool>>(form);
        var click = typeof(Control).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!;
        void Click(Control control)
        {
            if (!control.Enabled || control.IsDisposed) throw new InvalidOperationException($"Unavailable: {control.Text}");
            click.Invoke(control, [EventArgs.Empty]);
        }

        var layout = form.Controls.OfType<Panel>().Single().Controls.OfType<TableLayoutPanel>().Single();
        var pets = (TableLayoutPanel)layout.GetControlFromPosition(0, 1)!;
        var swap = (Button)layout.GetControlFromPosition(0, 2)!;
        var skills = (TableLayoutPanel)layout.GetControlFromPosition(0, 3)!;
        var reserveBox = layout.Controls.OfType<CheckBox>().Single();
        var status = (Label)layout.GetControlFromPosition(0, 5)!;
        var enter = (Button)layout.GetControlFromPosition(0, 6)!;
        Control Slot(int number) => pets.GetControlFromPosition((number - 1) % 2, (number - 1) / 2)!;
        Button Skill(int number) => (Button)skills.GetControlFromPosition((number - 1) % 2, (number - 1) / 2)!;
        var json = new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
        int failures = 0;
        void Check(string name, bool valid, params string[] expectedCalls)
        {
            static object View(Control control) => new { kind = control.GetType().Name, control.Text, control.Enabled };
            var state = new
            {
                form.Visible, active, dead = dead.Order().ToArray(), canSwitch,
                pets = Enumerable.Range(1, 6).Select(index => View(Slot(index))).ToArray(),
                skills = Enumerable.Range(1, 4).Select(index => View(Skill(index))).ToArray(),
                swap = View(swap), reservation = new { reserveBox.Text, reserveBox.Enabled, reserveBox.Checked },
                status = status.Text, enter = View(enter), calls = calls.ToArray()
            };
            Console.Write(JsonSerializer.Serialize(new { name, state }, json) + "\n");
            if (!valid || form.Visible || !calls.SequenceEqual(expectedCalls))
            {
                failures++;
                Console.Error.WriteLine($"FAIL {name}: callbacks [{string.Join(",", calls)}], expected [{string.Join(",", expectedCalls)}]");
            }
            calls.Clear();
        }

        refresh(true);
        Check("empty", pets.Controls.OfType<Button>().Count() == 0 && !reserveBox.Enabled && !swap.Enabled &&
            skills.Controls.OfType<Button>().All(button => !button.Enabled) && !enter.Enabled);
        team = [reserve, last, lead];
        active = 1;
        canSwitch = true;
        dead.Add(6);
        refresh(false);
        Check("sparse-team", Slot(1).Text == "★ 1 · 甲" && Slot(2) is Label && Slot(3).Enabled && !Slot(6).Enabled &&
            Skill(1).Text == "一技" && !Skill(2).Enabled && Skill(3).Text == "#103" && !swap.Enabled && reserveBox.Enabled);
        var original = Skill(1);
        refresh(false);
        Check("same-data", ReferenceEquals(original, Skill(1)));
        Click(Skill(4));
        Check("fourth-skill", status.Text == "正在提交技能请求……", "skill:1:104");
        Click(Slot(3));
        Check("select-bench", Skill(1).Text == "后排技" && !Skill(3).Enabled && swap.Enabled && swap.Text == "换上 3 号 · 乙");
        Click(Skill(2));
        Check("bench-skill", Skill(2).Text == "二技", "skill:3:302");
        Click(swap);
        Check("switch-now", status.Text == "正在提交换宠请求……", "switch:3");
        dead.Clear();
        active = 6;
        refresh(false);
        Check("manual-selection-persists", Skill(1).Text == "后排技" && Slot(6).Text == "★ 6 · 丙");
        active = 3;
        refresh(false);
        Check("selected-becomes-active", !swap.Enabled && Skill(1).Text == "后排技");
        active = 1;
        refresh(false);
        Check("follow-active", Skill(1).Text == "一技" && !swap.Enabled);
        Click(Slot(6));
        refresh(true);
        Check("forced-reset", Skill(1).Text == "一技" && status.Text == "");

        const string staleSkill = "宠物或技能已变化，请确认当前列表后重新点击。";
        const string staleSwap = "当前无法换上所选宠物，请确认出战位和存活状态。";
        team = [Pet(1, "甲", (111, "一技")), reserve, last];
        Click(Skill(1));
        Check("skill-id-changed", status.Text == staleSkill && !Skill(4).Enabled);
        Click(Skill(1));
        Check("confirm-replacement", status.Text != staleSkill, "skill:1:111");
        team = [lead, reserve, last];
        refresh(true);
        team = [Pet(1, "甲"), reserve, last];
        Click(Skill(4));
        Check("skill-removed", status.Text == staleSkill && !Skill(4).Enabled);
        team = [lead, reserve, last];
        refresh(true);
        Click(Slot(3));
        dead.Add(3);
        Click(Skill(1));
        Check("selected-died", status.Text == staleSkill && !Slot(3).Enabled && Skill(1).Text == "一技");
        Click(Slot(6));
        dead.Add(6);
        Click(swap);
        Check("switch-target-died", status.Text == staleSwap && !swap.Enabled && !Slot(6).Enabled);
        dead.Clear();
        refresh(true);
        Click(Slot(3));
        canSwitch = false;
        Click(swap);
        Check("switch-closed", status.Text == staleSwap && !swap.Enabled && reserveBox.Enabled);

        Click(reserveBox);
        Check("reserve-on", reserveBox.Checked && swap.Enabled && swap.Text == "下回合换上 3 号 · 乙" && status.Text.Contains("请选择技能"));
        Click(swap);
        Check("reserve-switch", reserveBox.Checked, "reserve-switch:1:3");
        Click(Slot(1));
        Click(Skill(3));
        Check("reserve-skill", !swap.Enabled && reserveBox.Checked, "reserve-skill:1:103");
        team = [Pet(1, "甲", (0, "空")), reserve, last];
        Click(Skill(1));
        Check("reserve-reject-stale", status.Text == staleSkill && !Skill(1).Enabled);
        Click(reserveBox);
        Check("user-cancel", !reserveBox.Checked, "cancel");
        Click(reserveBox);
        resetReservation();
        Check("silent-reset", !reserveBox.Checked);
        team = [reserve, last, lead];
        refresh(true);
        Click(reserveBox);
        Click(Slot(6));
        dead.Add(1);
        Click(swap);
        Check("reserve-source-died", !reserveBox.Enabled && !swap.Enabled && status.Text == staleSwap);
        resetReservation();
        refresh(true);
        Check("fallback-first-living", !Slot(1).Enabled && Skill(1).Text == "后排技" && !reserveBox.Enabled);
        dead.UnionWith([3, 6]);
        refresh(false);
        Check("all-dead", pets.Controls.OfType<Button>().All(button => !button.Enabled) && !swap.Enabled &&
            skills.Controls.OfType<Button>().All(button => !button.Enabled));
        dead.Clear();
        active = 0;
        refresh(false);
        Check("no-active", !reserveBox.Enabled && Skill(1).Text == "后排技");
        setBattleState(false, true);
        Check("enter-enabled", enter.Enabled && enter.Text == "强进对局");
        Click(enter);
        Check("fake-enter", status.Text == "正在提交进入对局请求……", "enter");
        setBattleState(true, false);
        Click(enter);
        Check("return-no-callback", enter.Enabled && enter.Text == "返回对局");
        return failures == 0 ? 0 : 1;
    }
}

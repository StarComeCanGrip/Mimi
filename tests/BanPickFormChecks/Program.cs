using System.Globalization;
using System.Reflection;
using System.Text;

internal static class Program
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: BanPickFormChecks <Mimi.dll>");
            return 2;
        }

        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.OutputEncoding = new UTF8Encoding(false);
        try
        {
            var assembly = Assembly.LoadFrom(Path.GetFullPath(args[0]));
            var formType = assembly.GetType("MxClient.UI.Recovered.BanPickForm") ?? assembly.GetType("MxClient.UI.BanPickForm", true)!;
            var messageType = assembly.GetType("MxClient.Core.Combat.RecruitMsg", true)!;
            typeof(Program).GetMethod(nameof(Run), BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(messageType).Invoke(null, [formType]);
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine($"FAIL {error.GetBaseException().Message}");
            return 1;
        }
    }

    private static void Run<TMessage>(Type formType) where TMessage : struct, Enum
    {
        MethodInfo Method(string modern, string legacy, params Type[] parameters) =>
            formType.GetMethod(modern, Instance, null, parameters, null) ??
            formType.GetMethod(legacy, Instance, null, parameters, null) ??
            throw new MissingMethodException(formType.FullName, modern);

        EventInfo Event(string modern, string legacy) => formType.GetEvent(modern, Instance) ??
            formType.GetEvent(legacy, Instance) ?? throw new MissingMemberException(formType.FullName, modern);

        var boardGetter = formType.GetProperty("Board", Instance)?.GetMethod ?? Method("get_Board", "nIPyccX8rxG");
        var applyRemote = Method("ApplyRemote", "VA5yxphQr8U", typeof(TMessage), typeof(int));
        var closeFromPeer = Method("CloseFromPeer", "QUjyxsyKUqM", typeof(string));
        var confirm = Method("ConfirmSelection", "XmqyxAOhmUe");
        var cancelled = Event("Cancelled", "yCiycdjSnJd");
        var completed = Event("Completed", "rD1yceqDp5h");
        var ban = Enum.Parse<TMessage>("Ban");
        var pick = Enum.Parse<TMessage>("Pick");
        const string order = "ABBAABBAABBA" + "BAABBAABBAAB";
        const string allTitle = "全部（编号 2000~4000）";
        const string commonTitle = "常用（天梯常见 2 只）";
        (int, string)[] pool = [(3266, "Beta"), (3220, "Alpha"),
            .. Enumerable.Range(2100, 24).Select(id => (id, $"Pet{id - 2100:D2}"))];
        Func<int, Action, string?> icon = (petId, ready) => null;
        string[] scenarios = ["filter", "solo", "red", "blue", "cancel", "closing", "peer-close", "send-failed"];
        int assertions = 0;
        foreach (string scenario in scenarios)
        {
            void Expect(string label, object? expected, object? actual)
            {
                if (!Equals(expected, actual))
                    throw new InvalidOperationException($"{scenario}/{label}: expected [{expected}], got [{actual}]");
                assertions++;
            }

            bool solo = scenario == "solo";
            bool red = scenario != "blue";
            bool magic = scenario == "filter";
            using var form = (Form)Activator.CreateInstance(formType, Instance, null,
                [pool, solo, red, "Synthetic BP", icon, magic], null)!;
            var board = boardGetter.Invoke(form, null)!;
            var list = form.Controls.OfType<ListBox>().Single();
            var search = form.Controls.OfType<TextBox>().Single();
            var buttons = form.Controls.OfType<Button>().ToArray();
            var cancel = buttons.Single(button => button.Text == "取消 BP");
            var action = buttons.Single(button => button != cancel);
            var events = new List<string>();
            var expectedEvents = new List<string>();
            int Step() => (int)board.GetType().GetProperty("Step")!.GetValue(board)!;
            string Rows() => string.Join("|", list.Items.Cast<object>());
            void Confirm() => confirm.Invoke(form, null);
            void Click(Button button) => typeof(Control).GetMethod("OnClick", Instance)!.Invoke(button, [EventArgs.Empty]);
            void Closing() => typeof(Form).GetMethod("OnFormClosing", Instance)!.Invoke(form,
                [new FormClosingEventArgs(CloseReason.UserClosing, false)]);
            void Select(int id)
            {
                string row = $"Pet{id - 2100:D2} ({id})";
                list.SelectedItem = list.Items.Cast<object>().Single(item => item.ToString() == row);
            }

            Func<TMessage, int, bool> send = (kind, id) =>
            {
                events.Add($"send:{kind}:{id}@{Step()}");
                return scenario != "send-failed";
            };
            if (formType.GetProperty("SendChoice", Instance) is { } property)
                property.SetValue(form, send);
            else
                (formType.GetField("SendChoice", Instance) ?? formType.GetField("I9Yyc20Zgiq", Instance)!).SetValue(form, send);
            cancelled.AddEventHandler(form, (Action<string>)(reason => events.Add($"cancel:{reason}")));
            completed.AddEventHandler(form, (Action<IReadOnlyList<int>>)(picks => events.Add($"done:{string.Join(",", picks)}")));
            Expect("hidden", false, form.Visible || form.IsHandleCreated);
            Expect("initial", 0, Step());
            Expect("magic", magic, board.GetType().GetProperty("MagicMode")!.GetValue(board));

            switch (scenario)
            {
                case "filter":
                    string ordinary = string.Join("|", pool.Skip(2).Select(pet => $"{pet.Item2} ({pet.Item1})"));
                    string initial = $"{commonTitle}　· 色块数字 = 魔力|Alpha (3220)|Beta (3266)|{allTitle}|{ordinary}";
                    Expect("common-first", initial, Rows());
                    list.SelectedIndex = -1;
                    Confirm();
                    foreach (int header in new[] { 0, 3 })
                    {
                        list.SelectedIndex = header;
                        Confirm();
                        Expect("header ignored", 0, Step());
                    }
                    Select(2107);
                    search.Text = "  pET07  ";
                    Expect("name", $"{allTitle}|Pet07 (2107)", Rows());
                    Expect("keep selection", "Pet07 (2107)", list.SelectedItem?.ToString());
                    search.Text = "266";
                    Expect("id", "常用（天梯常见 1 只）　· 色块数字 = 魔力|Beta (3266)", Rows());
                    Expect("drop selection", -1, list.SelectedIndex);
                    search.Text = "no-match";
                    Expect("empty", "", Rows());
                    Confirm();
                    search.Text = "";
                    Expect("restore", initial, Rows());
                    list.SelectedIndex = 1;
                    Click(action);
                    expectedEvents.Add("send:Ban:3220@1");
                    search.Text = "alpha";
                    Expect("used common hidden", "", Rows());
                    Expect("single move", 1, Step());
                    break;
                case "cancel":
                    Click(cancel);
                    Expect("cancel closes", true, form.IsDisposed);
                    expectedEvents.Add("cancel:你取消了 BP");
                    break;
                case "closing":
                    Closing();
                    Closing();
                    expectedEvents.Add("cancel:你关闭了 BP 窗口");
                    break;
                case "peer-close":
                    closeFromPeer.Invoke(form, ["synthetic peer close"]);
                    Expect("peer closes silently", true, form.IsDisposed);
                    break;
                case "send-failed":
                    Select(2100);
                    Confirm();
                    Expect("applied before failure", 1, Step());
                    Expect("failed send closes", true, form.IsDisposed);
                    expectedEvents.Add("send:Ban:2100@1");
                    expectedEvents.Add("cancel:暗号没发出去（不在场景里或正在对战），BP 已取消");
                    break;
                default:
                    Expect("standard header", commonTitle, list.Items[0]!.ToString());
                    for (int step = 0; step < order.Length; step++)
                    {
                        bool local = solo || red == (order[step] == 'A');
                        int id = 2100 + step;
                        var kind = step < 12 ? ban : pick;
                        Expect("button turn", local, action.Enabled);
                        Expect("button phase", step < 12 ? "禁用" : "选择", action.Text);
                        Select(id);
                        if (local)
                        {
                            if (!solo)
                            {
                                Expect("wrong remote turn", "还没轮到这一方", applyRemote.Invoke(form, [kind, id]));
                                expectedEvents.Add($"send:{kind}:{id}@{step + 1}");
                            }
                            Confirm();
                        }
                        else
                        {
                            Confirm();
                            Expect("waiting", step, Step());
                            Expect("wrong remote phase", step < 12 ? "现在是禁用阶段" : "现在是选择阶段",
                                applyRemote.Invoke(form, [step < 12 ? pick : ban, id]));
                            if (step > 0) Expect("duplicate", "已经被禁 / 选过了", applyRemote.Invoke(form, [kind, id - 1]));
                            Expect("remote rejected", step, Step());
                            Expect("remote accepted", null, applyRemote.Invoke(form, [kind, id]));
                        }
                        Expect("one step", step + 1, Step());
                        Expect("used hidden", false, Rows().Contains($"({id})", StringComparison.Ordinal));
                        if (step == 23) expectedEvents.Add(red ? "done:2113,2114,2117,2118,2121,2122" : "done:2112,2115,2116,2119,2120,2123");
                        Expect("callback order", string.Join("|", expectedEvents), string.Join("|", events));
                    }
                    Expect("done button", "已完成", action.Text);
                    Expect("done disabled", false, action.Enabled);
                    list.SelectedIndex = 1;
                    Confirm();
                    Expect("late remote", "BP 已经结束", applyRemote.Invoke(form, [pick, 3220]));
                    Closing();
                    Expect("still done", 24, Step());
                    break;
            }
            Expect("no window", false, form.Visible || form.IsHandleCreated);
            Expect("final events", string.Join("|", expectedEvents), string.Join("|", events));
            Console.WriteLine($"{scenario} step={Step()} events=[{string.Join("|", events)}]");
        }
        Console.WriteLine($"{scenarios.Length} scenarios, {assertions} assertions passed.");
    }
}

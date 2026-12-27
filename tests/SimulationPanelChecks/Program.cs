using System.Globalization;
using System.Reflection;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var path = Path.GetFullPath(args.SingleOrDefault() ?? Path.Combine(AppContext.BaseDirectory,
            "../../../../../artifacts/migration-baseline/healing/installed/Mimi.dll"));
        var assembly = Assembly.LoadFrom(path);
        var type = assembly.GetType("MxClient.UI.Recovered.BattleSimulationPanel") ??
            assembly.GetType("MxClient.UI.BattleSimulationPanel", throwOnError: true)!;
        var trace = new List<string>();
        var constructor = type.GetConstructor([typeof(Action<string>), typeof(bool), typeof(int), typeof(bool), typeof(bool)])!;
        using var panel = (Control)constructor.Invoke([(Action<string>)(message => trace.Add("status:" + message)), true, 9, true, true]);
        const BindingFlags declared = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        MethodInfo Method(string modern, string legacy, params Type[] signature) =>
            type.GetMethod(modern, declared, null, signature, null) ??
            type.GetMethod(legacy, declared, null, signature, null) ??
            throw new MissingMethodException(type.FullName, modern);

        Action Subscribe(string name, string legacyAdd, string legacyRemove, Delegate handler)
        {
            if (type.GetEvent(name, declared) is { } named)
            {
                if (named.EventHandlerType != handler.GetType())
                    throw new InvalidOperationException($"Unexpected delegate type for {name}: {named.EventHandlerType}");
                named.GetAddMethod(true)!.Invoke(panel, [handler]);
                return () => named.GetRemoveMethod(true)!.Invoke(panel, [handler]);
            }
            Method(legacyAdd, legacyAdd, handler.GetType()).Invoke(panel, [handler]);
            return () => Method(legacyRemove, legacyRemove, handler.GetType()).Invoke(panel, [handler]);
        }

        Action Record(string name) => () => trace.Add(name);
        Action<T> RecordValue<T>(string name) => value => trace.Add($"{name}:{value}");
        var removeSky = Subscribe("SkyCityRequested", "HvaikD0w7o", "BP0ipi651a", Record("sky"));
        var removeBoss = Subscribe("BossChanged", "xWhiTr0cLt", "qmdiAYFShA", RecordValue<uint>("boss"));
        Subscribe("VipImitationChanged", "RYnFSY9sb2", "YM7FxfmU6T", RecordValue<bool>("vip"));
        Subscribe("FlightChanged", "lk3Fr04uA4", "NW4F5cdZBX", RecordValue<bool>("flight"));
        Subscribe("VirtualMovementChanged", "XDRF841TxH", "WWuFOekZXh", RecordValue<bool>("movement"));
        Subscribe("AnimationMaskChanged", "jnEF4vsNEs", "MypFevIfZO", RecordValue<int>("mask"));
        Subscribe("AutoContinueMatchChanged", "JLPFFETxlK", "uI9F7WQEbd", RecordValue<bool>("match"));
        Subscribe("ReturnToSceneRequested", "ReturnToSceneRequested", "ReturnToSceneRequested", Record("return"));
        Subscribe("OnlineTimeCalibrationRequested", "OnlineTimeCalibrationRequested", "OnlineTimeCalibrationRequested", Record("calibrate"));
        Subscribe("DisconnectRequested", "DisconnectRequested", "DisconnectRequested", Record("disconnect"));

        T Find<T>(string text) where T : Control =>
            panel.Controls.OfType<T>().Single(control => control.Text == text);
        var enabled = Find<CheckBox>("勾选启用");
        var boss = panel.Controls.OfType<NumericUpDown>().Single();
        var vip = Find<CheckBox>("模仿会员");
        var flight = Find<CheckBox>("仿真飞行");
        var movement = Find<CheckBox>("虚空位移");
        var match = Find<CheckBox>("自续匹配");
        var experience = Find<CheckBox>("经验增加");
        var critical = Find<CheckBox>("暴击特效");
        var talent = Find<CheckBox>("天赋改造");
        var setVip = Method("SetVipImitation", "qjxilCSByS", typeof(bool));
        var setMovement = Method("SetVirtualMovement", "mFniIqU2Tb", typeof(bool));
        var reset = Method("ResetSimulation", "osGiq82l5y");
        var setFlight = Method("SetFlightState", "eLiiv4IAwc", typeof(bool?), typeof(bool));

        void Check(string scenario, string expected)
        {
            var actual = string.Join(",", trace);
            if (actual != expected) throw new InvalidOperationException($"{scenario}: expected [{expected}], got [{actual}]");
            Console.WriteLine($"{scenario}={actual}");
            trace.Clear();
        }

        void State<T>(string name, T actual, T expected)
        {
            if (!EqualityComparer<T>.Default.Equals(actual, expected))
                throw new InvalidOperationException($"{name}: expected {expected}, got {actual}");
            Console.WriteLine($"{name}={actual}");
        }

        // Dispatch only the WinForms Click event. No window or input automation is needed.
        void Click(string label)
        {
            var button = Find<Button>(label);
            State(label + ".enabled", button.Enabled, true);
            typeof(Control).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(button, [EventArgs.Empty]);
        }

        State("panel.unparented", panel.Parent == null, true);
        State("defaults", $"{enabled.Checked}/{boss.Minimum}/{boss.Value}/{boss.Maximum}/{vip.Checked}/{movement.Checked}/{match.Checked}/{flight.Checked}/{flight.Enabled}/{experience.Checked}/{critical.Checked}/{talent.Checked}",
            "False/1/117000/999999/True/True/True/False/False/True/True/False");
        Check("initial.callbacks", "");

        boss.Value = boss.Minimum;
        enabled.Checked = true;
        boss.Value = boss.Maximum;
        enabled.Checked = false;
        Check("boss.toggle-and-edit", "boss:1,boss:999999,boss:0");
        enabled.Checked = true;
        Check("boss.reenable", "boss:999999");
        reset.Invoke(panel, null);
        State("boss.reset.checked", enabled.Checked, false);
        State("boss.reset.value", boss.Value, boss.Maximum);
        Check("boss.reset.callbacks", "");
        removeBoss();
        enabled.Checked = true;
        Check("boss.unsubscribe", "");

        setVip.Invoke(panel, [false]);
        setMovement.Invoke(panel, [false]);
        State("options.synced", $"{vip.Checked}/{movement.Checked}", "False/False");
        Check("options.sync.callbacks", "");
        vip.Checked = true;
        movement.Checked = true;
        match.Checked = false;
        Check("options.changes", "vip:True,movement:True,match:False");

        setFlight.Invoke(panel, [true, false]);
        State("flight.locked", $"{flight.Checked}/{flight.Enabled}", "True/False");
        setFlight.Invoke(panel, [null, true]);
        State("flight.unknown", $"{flight.Checked}/{flight.Enabled}", "False/False");
        setFlight.Invoke(panel, [false, true]);
        State("flight.available", $"{flight.Checked}/{flight.Enabled}", "False/True");
        Check("flight.sync.callbacks", "");
        flight.Checked = true;
        flight.Checked = false;
        Check("flight.changes", "flight:True,flight:False");

        experience.Checked = false;
        talent.Checked = true;
        critical.Checked = false;
        experience.Checked = true;
        Check("mask.changes", "mask:8,mask:10,mask:2,mask:3");
        Click("天空城Go");
        Click("校准在线");
        Click("返回场景");
        Click("断开连接");
        Check("actions", "sky,calibrate,return,disconnect");
        removeSky();
        Click("天空城Go");
        Check("sky.unsubscribe", "");
        State("panel.handle-created", panel.IsHandleCreated, false);
    }
}

using System.Reflection;

internal static class WorkspacePanelChecks
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static readonly Rectangle Docked = new(40, 50, 300, 180);
    private static readonly Rectangle Workspace = new(0, 0, 640, 480);

    internal static int Run(Assembly assembly)
    {
        var type = assembly.GetType("MxClient.UI.Controls.DockableWorkspacePanel", throwOnError: true)!;
        var constructor = type.GetConstructor(Instance, null,
            [typeof(string), typeof(int), typeof(float), typeof(Action), typeof(Action),
             typeof(string), typeof(Action), typeof(int)], null)!;
        int failures = 0;

        void Check(string name, Action<Control> test, Action? extra = null)
        {
            try
            {
                using var parent = new Panel { Size = Workspace.Size };
                using var card = (Control)constructor.Invoke(["Test workspace", 30, 1f, null, null,
                    extra == null ? null : "Test action", extra, 0]);
                parent.Controls.Add(card);
                Call(card, "SetWorkspaceBounds", "cOTyEiWWfgS", Docked, Workspace);
                test(card);
                Console.WriteLine($"PASS {name}");
            }
            catch (Exception exception)
            {
                failures++;
                Console.Error.WriteLine($"FAIL {name}: {exception}");
            }
        }

        int actions = 0;
        Check("Workspace initialization and repeated theme application", card =>
        {
            var content = (Panel)Read(card, "Content", "MyRyEvB62Px");
            Expect(content.Parent == card && content.Dock == DockStyle.Fill, "Expected a dock-filled content panel");
            Expect(!card.Visible && !WantsVisible(card) && !IsFloating(card), "Card must start hidden and docked");
            Expect(card.Bounds == Docked, "Initial workspace bounds were not applied");
            var header = card.Controls.OfType<Panel>().Single(panel => panel.Dock == DockStyle.Top);
            var title = header.Controls.OfType<Label>().Single();
            var button = header.Controls.OfType<Button>().Single(item => item.Text == "Test action");
            Expect(header.Height == 30 && title.Text == "Test workspace", "Header did not use constructor arguments");
            for (int i = 0; i < 3; i++)
                Call(card, "ApplyTheme", "M0myEeJ77aX");
            Expect(ReferenceEquals(content, Read(card, "Content", "MyRyEvB62Px")) && content.Parent == card,
                "Theme application replaced the content panel");
            Expect(content.BackColor == card.BackColor && header.BackColor == card.BackColor,
                "Theme colors were not applied consistently");
            Expect(!card.Visible && !WantsVisible(card) && card.Bounds == Docked, "Theme application changed card state");
            SetVisible(card, true);
            button.PerformClick();
            Expect(actions == 1, "The themed button must invoke its action exactly once");
        }, () => actions++);

        Check("Workspace immediate visibility, callback and reset", card =>
        {
            int callbacks = 0;
            Action hidden = () =>
            {
                Expect(!card.Visible && !WantsVisible(card), "Hide callback ran before the card became hidden");
                callbacks++;
            };
            SetVisible(card, true, () => throw new InvalidOperationException("Show invoked the hide callback"));
            Expect(card.Visible && WantsVisible(card) && card.Bounds == Docked, "Immediate show did not restore docked bounds");
            SetVisible(card, false, hidden);
            Expect(callbacks == 1, "Immediate hide must invoke its callback synchronously");
            SetVisible(card, false, hidden);
            Expect(callbacks == 1, "Repeated hide invoked the callback again");
            SetVisible(card, true);
            card.Location = new Point(100, 110);
            Call(card, "ResetCard", "rXZyE7jT8GQ");
            Expect(!card.Visible && !WantsVisible(card) && card.Bounds == Docked, "Reset did not hide and restore the docked card");
            SetVisible(card, true);
            Expect(card.Visible && WantsVisible(card) && card.Bounds == Docked, "Card did not reopen after reset");
        });

        Check("Workspace floating and return to dock", card =>
        {
            var returned = type.GetEvent("ReturnedToDock", Instance) ?? type.GetEvent("ckNyENVIdhU", Instance)!;
            int callbacks = 0;
            Action handler = () =>
            {
                Expect(!IsFloating(card) && card.Bounds == Docked, "Return callback ran before restoring the hidden card");
                callbacks++;
            };
            returned.GetAddMethod(nonPublic: true)!.Invoke(card, [handler]);
            try
            {
                SetVisible(card, true);
                Call(card, "ToggleFloating", "MpUyEniy97i");
                Expect(IsFloating(card) && card.Visible && WantsVisible(card) && callbacks == 0,
                    "Floating did not preserve visibility or raised a return event");
                SetVisible(card, false);
                card.Location = new Point(100, 110);
                Call(card, "ReturnToDock", "BDNyEaU8P1k");
                Expect(!IsFloating(card) && !card.Visible && !WantsVisible(card) && callbacks == 1,
                    "Returning to dock did not preserve hidden state or raised the wrong number of events");
                Call(card, "ReturnToDock", "BDNyEaU8P1k");
                Expect(callbacks == 1, "Returning an already docked card raised another event");
            }
            finally
            {
                returned.GetRemoveMethod(nonPublic: true)!.Invoke(card, [handler]);
            }
        });

        return failures;
    }

    private static bool IsFloating(Control card) => (bool)Read(card, "IsFloating", "O1lyEj4tJEJ");
    private static bool WantsVisible(Control card) => (bool)Read(card, "WantsVisible", "VJtyEmGEbML");

    private static object Read(Control card, string property, string legacyMethod) =>
        card.GetType().GetProperty(property, Instance)?.GetValue(card) ?? Call(card, legacyMethod, legacyMethod)!;

    private static void SetVisible(Control card, bool visible, Action? hidden = null) =>
        Call(card, "SetCardVisible", "DxiyEFFIfT9", visible, false, hidden);

    private static object? Call(Control card, string method, string legacyMethod, params object?[] args)
    {
        var type = card.GetType();
        var target = type.GetMethod(method, Instance) ?? type.GetMethod(legacyMethod, Instance)
            ?? throw new MissingMethodException(type.FullName, method);
        return target.Invoke(card, args);
    }

    private static void Expect(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}

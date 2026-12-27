using System.Reflection;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: HoverAnimationChecks <Mimi.dll>");
            return 2;
        }

        var assembly = Assembly.LoadFrom(Path.GetFullPath(args[0]));
        var attach = assembly.GetType("MxClient.UI.Rendering.HoverAnimationPainter", true)!
            .GetMethod("Attach", BindingFlags.Public | BindingFlags.Static)!;
        int failures = 0;

        void Check(string name, Action<TestButton> run)
        {
            try
            {
                using var button = new TestButton();
                attach.Invoke(null, new object[] { button });
                run(button);
                Console.WriteLine($"PASS {name}");
            }
            catch (Exception exception)
            {
                failures++;
                Console.Error.WriteLine($"FAIL {name}: {exception}");
            }
        }

        Check("Click disposes before MouseUp", button =>
        {
            _ = button.Handle;
            button.Click += (_, _) => button.Dispose();
            button.RaiseClick();
            Expect(button.IsDisposed && !button.IsHandleCreated, "Click must dispose the button");
            button.RaiseMouseUp();
            Expect(!button.IsHandleCreated, "MouseUp recreated a disposed handle");
        });
        Check("MouseUp before handle creation", button => CheckWithoutHandle(button));
        Check("MouseUp after handle destruction", button =>
        {
            _ = button.Handle;
            button.RemoveHandle();
            CheckWithoutHandle(button);
        });
        Check("MouseUp with a live handle", button =>
        {
            var handle = button.Handle;
            button.RaiseMouseUp();
            Expect(button.IsHandleCreated && button.Handle == handle, "MouseUp changed the live handle");
        });

        return failures + WorkspacePanelChecks.Run(assembly) == 0 ? 0 : 1;
    }

    private static void CheckWithoutHandle(TestButton button)
    {
        Expect(!button.IsDisposed && !button.IsHandleCreated, "Expected a live button without a handle");
        button.HandleCreated += (_, _) => throw new InvalidOperationException("MouseUp created a handle");
        button.RaiseMouseUp();
        Expect(!button.IsHandleCreated, "MouseUp left a handle behind");
    }

    private static void Expect(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private sealed class TestButton : Button
    {
        public void RaiseClick() => OnClick(EventArgs.Empty);
        public void RaiseMouseUp() => OnMouseUp(new MouseEventArgs(MouseButtons.Left, 1, 1, 1, 0));
        public void RemoveHandle() => DestroyHandle();
    }
}

using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        string output = Path.GetFullPath(args[0]);
        string report = Path.GetFullPath(args[1]);
        string movie = Path.Combine(Path.GetTempPath(), "mimi-print-test-" + Guid.NewGuid().ToString("N") + ".swf");
        var results = new List<object>();
        try
        {
            File.WriteAllBytes(movie, Convert.FromBase64String("RldTCRwAAABgAD6AAB9AAAwBAEMCZKDcQAAAAA=="));
            AssemblyLoadContext.Default.Resolving += (_, name) =>
            {
                string file = Path.Combine(output, name.Name + ".dll");
                return File.Exists(file) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(file) : null;
            };
            var assembly = Assembly.LoadFrom(Path.Combine(output, "Mimi.dll"));
            var type = assembly.GetType("MxClient.UI.Controls.FlashActiveXHost", true)!;
            object? Call(string method, object target, params object[] values) => type.GetMethod(method, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.Invoke(target, values);
            using var form = new Form { Text = "奶龙 · 原生打印验证", Width = 320, Height = 240 };
            using var flash = (Control)Activator.CreateInstance(type)!;
            ((System.ComponentModel.ISupportInitialize)flash).BeginInit();
            flash.Dock = DockStyle.Fill;
            form.Controls.Add(flash);
            ((System.ComponentModel.ISupportInitialize)flash).EndInit();
            form.Show();
            flash.CreateControl();
            Call("VSe40MR9nt", flash, "Movie", movie);
            var deadline = DateTime.UtcNow.AddSeconds(5);
            while ((int)Call("PercentLoaded", flash)! != 100 && DateTime.UtcNow < deadline) { Application.DoEvents(); Thread.Sleep(20); }
            if ((int)Call("PercentLoaded", flash)! != 100) throw new InvalidOperationException("Local test movie did not load");
            Call("VSe40MR9nt", flash, "Menu", false);

            for (int run = 1; run <= 2; run++)
            {
                bool dialogSeen = false;
                string status = "";
                using var cancelDialog = new System.Windows.Forms.Timer { Interval = 50 };
                cancelDialog.Tick += (_, _) => EnumThreadWindows(GetCurrentThreadId(), (window, _) =>
                {
                    var name = new StringBuilder(128);
                    GetClassName(window, name, name.Capacity);
                    if (name.ToString() != "#32770") return true;
                    var title = new StringBuilder(256);
                    GetWindowText(window, title, title.Capacity);
                    if (title.ToString().Contains("打印") || title.ToString().Contains("Print", StringComparison.OrdinalIgnoreCase))
                    {
                        dialogSeen = true;
                        PostMessage(window, 0x10, 0, 0);
                    }
                    return true;
                }, 0);
                cancelDialog.Start();
                Call("ShowGamePrintDialog", flash, new Action<string>(text => status = text));
                deadline = DateTime.UtcNow.AddSeconds(8);
                while (!dialogSeen && DateTime.UtcNow < deadline) { Application.DoEvents(); Thread.Sleep(20); }
                var settle = DateTime.UtcNow.AddMilliseconds(300);
                while (DateTime.UtcNow < settle) { Application.DoEvents(); Thread.Sleep(20); }
                cancelDialog.Stop();
                bool menuRestored = Call("f9j4uyS6ZE", flash, "Menu") is false;
                bool requestReleased = type.GetField("printMenuTimer", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(flash) is null;
                results.Add(new { run, dialogSeen, menuRestored, requestReleased, status });
                if (!dialogSeen || !menuRestored || !requestReleased) throw new InvalidOperationException("Print dialog or cleanup check failed");
            }
            form.Close();
            string json = JsonSerializer.Serialize(new { passed = true, physicalPrintSubmitted = false, realGameCountTested = false, runs = results }, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(report, json);
            Console.WriteLine(json);
            return 0;
        }
        catch (Exception exception)
        {
            string json = JsonSerializer.Serialize(new { passed = false, runs = results, error = exception.ToString() }, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(report, json);
            Console.WriteLine(json);
            return 1;
        }
        finally { File.Delete(movie); }
    }
    private delegate bool Callback(nint window, nint parameter);
    [DllImport("user32.dll")] private static extern bool EnumThreadWindows(uint thread, Callback callback, nint parameter);
    [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassName(nint window, StringBuilder text, int count);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(nint window, StringBuilder text, int count);
    [DllImport("user32.dll")] private static extern bool PostMessage(nint window, uint message, nint wParam, nint lParam);
}
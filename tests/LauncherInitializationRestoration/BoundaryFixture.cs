using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Text.Json;

internal sealed record Scenario(string Name, string Verification = "none", string Loading = "none",
    bool Permission = true, bool EnterPending = false, bool Upgrade = false,
    bool HasLicense = false, bool Disposed = false, bool Disposing = false,
    string DuringWait = "none", string Failure = "none", bool DialogOk = true);

internal static class Probe
{
    internal static Scenario Current = null!;
    internal static readonly List<string> Events = new();
    internal static void Hit(string value)
    {
        Events.Add(value);
        if (Current.Failure == value) throw new InvalidOperationException(value);
    }
}

internal sealed class Pump : SynchronizationContext, IDisposable
{
    private readonly ConcurrentQueue<(SendOrPostCallback Callback, object? State)> queue = new();
    private readonly AutoResetEvent ready = new(false);
    internal int Outstanding;
    public override void OperationStarted() => Outstanding++;
    public override void OperationCompleted() => Outstanding--;
    public override void Post(SendOrPostCallback d, object? state)
    {
        queue.Enqueue((d, state));
        ready.Set();
    }
    internal void Drain()
    {
        DateTime deadline = DateTime.UtcNow.AddSeconds(5);
        while (Outstanding != 0 || !queue.IsEmpty)
        {
            if (DateTime.UtcNow > deadline) throw new TimeoutException("Async void did not complete");
            if (!queue.TryDequeue(out var item)) { ready.WaitOne(10); continue; }
            try { item.Callback(item.State); }
            catch (Exception ex) { Probe.Events.Add("unhandled:" + ex.GetType().Name + ":" + ex.Message); }
        }
    }
    public void Dispose() => ready.Dispose();
}

internal class FormBoundary
{
    public bool IsDisposed;
    public bool Disposing;
    protected virtual void OnShown(EventArgs e) => Probe.Hit("base-shown");
    public void Invalidate() => Probe.Hit("invalidate");
    public void Close() { Probe.Hit("close"); IsDisposed = true; }
    public void BeginInvoke(Action action) => Probe.Hit("queue-upgrade");
}

internal sealed class InputBoundary { public void Focus() => Probe.Hit("focus"); }
internal enum DialogResult { Cancel, OK }
internal sealed class GroupVerificationForm : IDisposable
{
    internal GroupVerificationForm(object config, Func<uint> account) => Probe.Hit("dialog-create");
    internal DialogResult ShowDialog(LauncherForm owner)
    {
        Probe.Hit("dialog-show");
        return Probe.Current.DialogOk ? DialogResult.OK : DialogResult.Cancel;
    }
    public void Dispose() => Probe.Hit("dialog-dispose");
}
internal static class ApplicationStartup
{
    internal static object GetConfig() => new();
    internal static void ReportStartupFailure(string operation, Exception ex)
        => Probe.Hit("report:" + operation + ":" + ex.GetType().Name);
}
internal static class GroupVerificationClient
{
    internal static bool saiypSSHVOh(object config)
    {
        Probe.Hit("permission");
        return Probe.Current.Permission;
    }
}
internal static class ExceptionDiagnostics
{
    internal static void mnOgxveYiC5(Exception ex, string operation, bool enabled)
        => Probe.Hit("diagnostic:" + operation + ":" + ex.GetType().Name);
}
internal static class MimiServerLicense { internal static bool Enabled => true; }
internal static class MimiPresence { internal static void Start() => Probe.Hit("presence"); }

internal partial class LauncherForm : FormBoundary
{
    internal Task<bool>? sjxptFu1h1;
    internal Task? BrkpwkpikD;
    internal Action? warphye1S3;
    internal bool WkHpC9870f;
    internal bool ysWpaArc3J;
    internal bool aYApmHnuFm;
    internal string? uSGkRX6lCr;
    internal readonly InputBoundary dJxprkDGvu = new();
    internal void ShowForTest() => OnShown(EventArgs.Empty);
    private void i5hkUkkZQH(EventArgs e) => base.OnShown(e);
    private void XIk9OGHuHF() => Probe.Hit("background");
    private void A2e9AW6uKU() => Probe.Hit("upgrade");
    private void c7vkxCoAgc() => Probe.Hit("auto-register");
    private void gt4kDeDdsq()
    {
        Probe.Hit("enter");
        if (Probe.Current.DuringWait == "enter-disposes") IsDisposed = true;
        if (Probe.Current.DuringWait == "enter-transitions") aYApmHnuFm = true;
    }
    private Task kkl9ipioj0() { Probe.Hit("wallpaper"); return Task.CompletedTask; }
    private Task IQS91jF6TU() { Probe.Hit("update-prompt"); return Task.CompletedTask; }
}

internal static class Program
{
    private static void Main(string[] args)
    {
        var scenarios = new List<Scenario>();
        foreach (string verification in new[] { "none", "true", "false", "error", "cancel", "delayed-true", "delayed-false", "delayed-error", "delayed-cancel" })
            foreach (string loading in new[] { "none", "success", "error", "cancel", "delayed-success", "delayed-error", "delayed-cancel" })
                foreach (bool permission in new[] { false, true })
                    scenarios.Add(new($"{verification}/{loading}/{permission}", verification, loading, permission));
        foreach (string task in new[] { "none", "delayed" })
        {
            string verification = task == "none" ? "none" : "delayed-true";
            string loading = task == "none" ? "none" : "delayed-success";
            scenarios.Add(new("disposed/" + task, verification, loading, Disposed: true));
            scenarios.Add(new("disposing/" + task, verification, loading, Disposing: true));
            scenarios.Add(new("upgrade/" + task, verification, loading, Upgrade: true));
            scenarios.Add(new("license/" + task, verification, loading, HasLicense: true));
            scenarios.Add(new("enter/" + task, verification, loading, EnterPending: true));
            scenarios.Add(new("enter-disposes/" + task, verification, loading, EnterPending: true, DuringWait: "enter-disposes"));
            scenarios.Add(new("enter-transitions/" + task, verification, loading, EnterPending: true, DuringWait: "enter-transitions"));
        }
        foreach (string phase in new[] { "verification", "loading" })
            foreach (string state in new[] { "dispose", "disposing", "replace-task" })
                scenarios.Add(new($"during-{phase}/{state}", phase == "verification" ? "delayed-true" : "none",
                    phase == "loading" ? "delayed-success" : "none", DuringWait: state));
        foreach (string failure in new[] { "base-shown", "focus", "background", "permission", "invalidate", "ready", "presence", "auto-register", "enter", "wallpaper", "update-prompt" })
            scenarios.Add(new("throws/" + failure, "true", "success", EnterPending: failure == "enter", Failure: failure));
        foreach (string failure in new[] { "none", "dialog-create", "dialog-show", "dialog-dispose" })
            foreach (bool dialogOk in new[] { false, true })
                scenarios.Add(new($"dialog/{failure}/{dialogOk}", "false", Failure: failure, DialogOk: dialogOk));

        var observations = new List<object>();
        foreach (Scenario scenario in scenarios)
        {
            Probe.Current = scenario;
            Probe.Events.Clear();
            using var pump = new Pump();
            SynchronizationContext.SetSynchronizationContext(pump);
            var verificationGate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var loadingGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            Task<bool>? verification = Verification(scenario.Verification, verificationGate);
            Task? loading = Loading(scenario.Loading, loadingGate);
            var form = new LauncherForm
            {
                sjxptFu1h1 = verification, BrkpwkpikD = loading,
                WkHpC9870f = scenario.EnterPending, ysWpaArc3J = scenario.Upgrade,
                uSGkRX6lCr = scenario.HasLicense ? "test" : null,
                IsDisposed = scenario.Disposed, Disposing = scenario.Disposing,
                warphye1S3 = () => Probe.Hit("ready")
            };
            form.ShowForTest();
            bool suspended = pump.Outstanding != 0;
            if (suspended)
            {
                if (scenario.DuringWait == "dispose") form.IsDisposed = true;
                if (scenario.DuringWait == "disposing") form.Disposing = true;
                if (scenario.DuringWait == "replace-task")
                { form.sjxptFu1h1 = Task.FromResult(false); form.BrkpwkpikD = Task.CompletedTask; }
            }
            Complete(scenario.Verification, verificationGate);
            Complete(scenario.Loading, loadingGate);
            pump.Drain();
            observations.Add(new { scenario = scenario.Name, suspended, events = Probe.Events.ToArray(),
                disposed = form.IsDisposed, disposing = form.Disposing,
                verificationCleared = form.sjxptFu1h1 == null, loadingCleared = form.BrkpwkpikD == null,
                enterPending = form.WkHpC9870f, entering = form.aYApmHnuFm });
            _ = verification?.Exception; _ = loading?.Exception;
            SynchronizationContext.SetSynchronizationContext(null);
        }
        File.WriteAllText(args[0], JsonSerializer.Serialize(observations, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"{observations.Count} launcher initialization scenarios completed");
    }

    private static Task<bool>? Verification(string mode, TaskCompletionSource<bool> gate) => mode switch
    {
        "none" => null,
        "true" => Task.FromResult(true), "false" => Task.FromResult(false),
        "error" => Task.FromException<bool>(new IOException("verification")),
        "cancel" => Task.FromCanceled<bool>(new CancellationToken(true)),
        _ => gate.Task
    };
    private static Task? Loading(string mode, TaskCompletionSource gate) => mode switch
    {
        "none" => null, "success" => Task.CompletedTask,
        "error" => Task.FromException(new IOException("loading")),
        "cancel" => Task.FromCanceled(new CancellationToken(true)),
        _ => gate.Task
    };
    private static void Complete(string mode, TaskCompletionSource<bool> gate)
    {
        if (mode.EndsWith("error")) gate.TrySetException(new IOException("verification"));
        else if (mode.EndsWith("cancel")) gate.TrySetCanceled();
        else gate.TrySetResult(!mode.EndsWith("false"));
    }
    private static void Complete(string mode, TaskCompletionSource gate)
    {
        if (mode.EndsWith("error")) gate.TrySetException(new IOException("loading"));
        else if (mode.EndsWith("cancel")) gate.TrySetCanceled();
        else gate.TrySetResult();
    }
}

namespace Mimi.Deobfuscation
{
    internal static class MainObfuscationRuntime { internal static void y9vKDXS2hFZ() { } }
}

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;

namespace MxClient.UI;

internal sealed record Scenario(bool Delayed = true, string Mode = "normal", string At = "", string Fault = "", string Change = "");
internal sealed class UiContext : SynchronizationContext
{
    private readonly ConcurrentQueue<(SendOrPostCallback Callback, object? State)> queue = new();
    public override void Post(SendOrPostCallback callback, object? state) => queue.Enqueue((callback, state));
    public bool Pump() { if (!queue.TryDequeue(out var call)) return false; call.Callback(call.State); return true; }
}
internal sealed class FixtureException : Exception
{
    public FixtureException(int hresult) : base("fixture initialization failure") { HResult = hresult; }
}
internal static class Probe
{
    internal static readonly ConcurrentQueue<string> Trace = new();
    internal static readonly ConcurrentQueue<(string Stage, Action Complete)> Pending = new();
    internal static Scenario Test = null!;
    internal static GameForm Form = null!;
    internal static bool InjectionApplied;
    internal static int BoundaryCalls, EnvironmentCount;
    internal static void Note(string message) => Trace.Enqueue(message);
    internal static void Reset(Scenario test)
    {
        Trace.Clear(); Pending.Clear(); Test = test; InjectionApplied = false; BoundaryCalls = EnvironmentCount = 0;
        Form = new(); Form._loginBrowser = Form.View;
    }
    internal static Task<T> Call<T>(string stage, T value)
    {
        BoundaryCalls++; Note("boundary:" + stage);
        var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Complete()
        {
            if (Test.At == stage)
            {
                InjectionApplied = true;
                if (Test.Change == "stale") Form._loginBrowser = new();
                if (Test.Change == "disposed") Form.View.Dispose();
                if (Test.Fault == "never") return;
                if (Test.Fault != "")
                {
                    completion.SetException(new FixtureException(Test.Fault == "mapped" ? -2147019873 : -1234));
                    return;
                }
            }
            if (Test.Mode == "fallback-fails" && stage == "create2")
            {
                completion.SetException(new FixtureException(-1234)); return;
            }
            completion.SetResult(value);
        }
        if (Test.Delayed) Pending.Enqueue((stage, Complete)); else Complete();
        return completion.Task;
    }
}
internal partial class GameForm
{
    internal bool FtshQZnLZS = true, jrBhgFMKmm = true, YunhE8YV1Q = true;
    internal double n8MUvkLxHJ = 1.25;
    internal string KgEhub9vUg = "initial";
    internal WebView2? _loginBrowser;
    internal readonly WebView2 View = new();
    internal readonly Panel rQSUAayTSL = new();
    internal bool FLKI6EbGs6(WebView2 view) => view == _loginBrowser && !view.Disposed;
    internal Task dM3WHZCtgI(WebView2 view) => Probe.Call("clean", true);
    internal void SetStatus(string text) => Probe.Note("status:" + text);
    internal Task SGeIcVuOL1(WebView2 view, string ticket) { Probe.Note("ticket:" + ticket); return Task.CompletedTask; }
    internal Task FitLoginZoomAsync(WebView2 view, CoreWebView2 browser, bool P_2 = false)
    { Probe.Note("fit-zoom:" + P_2); return Task.CompletedTask; }
    internal static bool pyhIx18Mad(string url, out string ticket)
    { ticket = "fixture-ticket"; return url.Contains("ticket=", StringComparison.Ordinal); }
    internal Task Invoke() => rgiIMZbOM8(View);
    internal object Snapshot() => new
    {
        cleanCachePending = FtshQZnLZS, clearCookiesPending = jrBhgFMKmm, YunhE8YV1Q, KgEhub9vUg,
        current = _loginBrowser == View, hasBrowser = _loginBrowser != null,
        View.Disposed, View.ZoomFactor, handlers = View.CoreWebView2.HandlerCount,
        View.CoreWebView2.Settings.AreDefaultContextMenusEnabled,
        View.CoreWebView2.Settings.IsStatusBarEnabled, View.CoreWebView2.Settings.AreDevToolsEnabled
    };
}
internal static class MainObfuscationRuntime { public static void y9vKDXS2hFZ() { } }
internal static class Directory
{
    public static void CreateDirectory(string path)
    {
        Probe.Note("profile-directory:" + path);
        if (Probe.Test.Mode == "directory-fails") throw new FixtureException(-1234);
    }
}
internal static class AppConfig { public static string iaTyIt0hbDa() => "fixture-profile"; }
internal sealed class Panel { public ControlCollection Controls = new(); }
internal sealed class ControlCollection { public void Remove(WebView2 view) => Probe.Note("remove-view"); }
internal sealed class WebView2
{
    public CoreWebView2 CoreWebView2 = new();
    public bool Disposed;
    public int DeviceDpi = 144;
    public double ZoomFactor;
    public Uri? Source = new("https://fixture.invalid/");
    public Task EnsureCoreWebView2Async(CoreWebView2Environment environment) => Probe.Call("ensure" + environment.Index, true);
    public void Dispose() { Disposed = true; Probe.Note("dispose-view"); }
}
internal sealed class CoreWebView2EnvironmentOptions(string arguments) { public string Arguments = arguments; }
internal sealed class CoreWebView2Environment
{
    public int Index;
    public string BrowserVersionString => "fixture-runtime";
    public static Task<CoreWebView2Environment> CreateAsync(string? executable, string folder, CoreWebView2EnvironmentOptions options)
    {
        Probe.Note("environment-options:" + options.Arguments);
        var environment = new CoreWebView2Environment { Index = ++Probe.EnvironmentCount };
        return Probe.Call("create" + environment.Index, environment);
    }
}
internal sealed class BrowserSettings
{
    public bool AreDefaultContextMenusEnabled = true, IsStatusBarEnabled = true, AreDevToolsEnabled = true;
}
internal sealed class CookieManager
{
    public void DeleteAllCookies()
    {
        Probe.Note("delete-cookies");
        if (Probe.Test.Mode == "cookies-fail") throw new FixtureException(-1234);
    }
}
internal sealed class CoreWebView2
{
    public readonly BrowserSettings Settings = new();
    public readonly CookieManager CookieManager = new();
    private readonly Dictionary<string, ProtocolReceiver> receivers = new();
    public event EventHandler<CoreWebView2WebResourceResponseReceivedEventArgs>? WebResourceResponseReceived;
    public event EventHandler<CoreWebView2ServerCertificateErrorDetectedEventArgs>? ServerCertificateErrorDetected;
    public event EventHandler<CoreWebView2NavigationStartingEventArgs>? NavigationStarting, FrameNavigationStarting;
    public event EventHandler<CoreWebView2SourceChangedEventArgs>? SourceChanged;
    public event EventHandler<CoreWebView2NewWindowRequestedEventArgs>? NewWindowRequested;
    public int HandlerCount => (WebResourceResponseReceived?.GetInvocationList().Length ?? 0)
        + (ServerCertificateErrorDetected?.GetInvocationList().Length ?? 0)
        + (NavigationStarting?.GetInvocationList().Length ?? 0) + (FrameNavigationStarting?.GetInvocationList().Length ?? 0)
        + (SourceChanged?.GetInvocationList().Length ?? 0) + (NewWindowRequested?.GetInvocationList().Length ?? 0)
        + receivers.Values.Sum(receiver => receiver.HandlerCount);
    public ProtocolReceiver GetDevToolsProtocolEventReceiver(string name)
    {
        Probe.Note("register-protocol:" + name);
        if (Probe.Test.Mode == "receiver-fails" && name == "Network.responseReceived") throw new FixtureException(-1234);
        if (!receivers.TryGetValue(name, out var receiver)) receivers[name] = receiver = new();
        return receiver;
    }
    public Task<string> CallDevToolsProtocolMethodAsync(string method, string data)
    { Probe.Note("protocol-call:" + method + ":" + data); return Probe.Call("devtools", "{}"); }
    public void Navigate(string url) => Probe.Note("navigate:" + url);
    public void FireAll(WebView2 view)
    {
        WebResourceResponseReceived?.Invoke(this, new());
        ServerCertificateErrorDetected?.Invoke(this, new());
        foreach (string url in new[] { "https://17roco.qq.com/login.html", "https://GRAPH.QQ.COM/", "https://fixture.invalid/?ticket=1" })
        {
            var args = new CoreWebView2NavigationStartingEventArgs { Uri = url };
            NavigationStarting?.Invoke(this, args); Probe.Note("navigation-cancel:" + args.Cancel);
        }
        var frame = new CoreWebView2NavigationStartingEventArgs { Uri = "https://fixture.invalid/?ticket=2" };
        FrameNavigationStarting?.Invoke(this, frame); Probe.Note("frame-cancel:" + frame.Cancel);
        view.Source = new("https://fixture.invalid/?ticket=3"); SourceChanged?.Invoke(this, new());
        view.Source = null; SourceChanged?.Invoke(this, new());
        foreach (string url in new[] { "", "https://fixture.invalid/new" })
        {
            var args = new CoreWebView2NewWindowRequestedEventArgs { Uri = url };
            NewWindowRequested?.Invoke(this, args); Probe.Note("new-window-handled:" + args.Handled);
        }
        foreach (var receiver in receivers) receiver.Value.Fire(receiver.Key);
    }
}
internal sealed class ProtocolReceiver
{
    public event EventHandler<CoreWebView2DevToolsProtocolEventReceivedEventArgs>? DevToolsProtocolEventReceived;
    public int HandlerCount => DevToolsProtocolEventReceived?.GetInvocationList().Length ?? 0;
    public void Fire(string kind) => DevToolsProtocolEventReceived?.Invoke(this, new() { ParameterObjectAsJson = kind });
}
internal sealed class CoreWebView2NavigationStartingEventArgs : EventArgs { public string Uri = ""; public bool Cancel; }
internal sealed class CoreWebView2SourceChangedEventArgs : EventArgs;
internal sealed class CoreWebView2NewWindowRequestedEventArgs : EventArgs { public string Uri = ""; public bool Handled; }
internal sealed class CoreWebView2DevToolsProtocolEventReceivedEventArgs : EventArgs { public string ParameterObjectAsJson = "{}"; }
internal sealed class CoreWebView2ServerCertificateErrorDetectedEventArgs : EventArgs { public string RequestUri = "https://fixture.invalid/"; }
internal sealed class CoreWebView2WebResourceResponseReceivedEventArgs : EventArgs
{
    public Request Request = new(); public Response Response = new();
}
internal sealed class Request { public string Uri = "https://fixture.invalid/"; }
internal sealed class Response { public int StatusCode = 200; }
internal sealed class NetworkConnectivityDiagnostics(Action<int, string, string> report)
{
    public static Task<bool?> f64grJhAq2M() => Probe.Call<bool?>("dns", Probe.Test.Mode == "mapping-null" ? null : Probe.Test.Mode != "mapping-false");
    public void KOcgre2grhm(string uri, int code) { Probe.Note("response:" + uri + ":" + code); report(80, "response", code.ToString()); }
    public void EdqgriPb8bD(string uri) => Probe.Note("certificate:" + uri);
    public void J7hgr4yLMqQ() => Probe.Note("reset-diagnostics");
    public void nFYgrFw5M7v(string kind, string json) => Probe.Note("diagnostic-event:" + kind + ":" + json);
}
internal static class ExceptionDiagnostics
{
    public static object SFPgxqJyY4E(params (string Name, object? Value)[] fields) => fields.ToDictionary(p => p.Name, p => p.Value);
    public static void neggxWHy6IB(string category, object value) => Probe.Note("diagnostic:" + category + ":" + JsonSerializer.Serialize(value));
}

internal static class Program
{
    private static int Main(string[] args)
    {
        try { Run(args[0]); return 0; }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
    private static void Run(string output)
    {
        var cases = new List<Scenario>();
        foreach (bool delayed in new[] { false, true })
            foreach (string mode in new[] { "normal", "mapping-false", "mapping-null", "no-clean", "keep-cookies",
                "cookies-fail", "directory-fails", "receiver-fails", "zoom-low", "zoom-high", "dpi-zero", "stale-at-start" })
                cases.Add(new(delayed, mode));
        foreach (string stage in new[] { "clean", "dns", "create1", "ensure1", "devtools" })
            foreach (bool delayed in new[] { false, true })
            {
                cases.Add(new(delayed, At: stage, Fault: "other"));
                cases.Add(new(delayed, At: stage, Change: "stale"));
                cases.Add(new(delayed, At: stage, Change: "disposed"));
            }
        foreach (string stage in new[] { "create1", "ensure1" })
            foreach (string mode in new[] { "normal", "mapping-false", "fallback-fails" })
                foreach (bool delayed in new[] { false, true }) cases.Add(new(delayed, mode, stage, "mapped"));
        cases.Add(new(At: "create1", Fault: "mapped", Change: "stale"));
        cases.Add(new(At: "devtools", Fault: "never"));
        var results = new List<object>();
        foreach (Scenario test in cases)
        {
            Probe.Reset(test);
            var form = Probe.Form;
            switch (test.Mode)
            {
                case "no-clean": form.FtshQZnLZS = false; break;
                case "keep-cookies": form.jrBhgFMKmm = false; break;
                case "zoom-low": form.n8MUvkLxHJ = 0.01; break;
                case "zoom-high": form.n8MUvkLxHJ = 100; break;
                case "dpi-zero": form.View.DeviceDpi = 0; break;
                case "stale-at-start": form._loginBrowser = new(); break;
            }
            var context = new UiContext();
            SynchronizationContext.SetSynchronizationContext(context);
            Task task = form.Invoke();
            var suspensions = new List<object>();
            var watch = Stopwatch.StartNew();
            while (!task.IsCompleted)
            {
                if (watch.Elapsed > TimeSpan.FromSeconds(5)) throw new TimeoutException(test.ToString());
                if (Probe.Pending.TryDequeue(out var pending))
                {
                    suspensions.Add(new { pending.Stage, state = form.Snapshot() }); pending.Complete();
                }
                if (!context.Pump()) Thread.Sleep(1);
            }
            SynchronizationContext.SetSynchronizationContext(null);
            string? error = null;
            try { task.GetAwaiter().GetResult(); } catch (Exception ex) { error = ex.GetType().FullName; }
            form.View.CoreWebView2.FireAll(form.View);
            var afterEvents = form.Snapshot();
            form._loginBrowser = new();
            Probe.Note("stale-events"); form.View.CoreWebView2.FireAll(form.View);
            results.Add(new { delayed = test.Delayed, test.Mode, test.At, test.Fault, test.Change,
                normalSuccess = test.Mode == "normal" && test.At == "", injectedBoundary = test.At != "",
                injectionApplied = Probe.InjectionApplied, suspensions, afterEvents, final = form.Snapshot(),
                error, boundaryCalls = Probe.BoundaryCalls, trace = Probe.Trace.ToArray() });
        }
        File.WriteAllText(output, JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Observed {results.Count} login initialization and callback scenarios.");
    }
}

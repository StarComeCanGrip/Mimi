using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace MxClient.UI;

// The method bodies under test are extracted verbatim from the two source files.
// Only UI, disk and service boundaries are controlled here; no game connection is opened.
internal static class Probe
{
    internal static readonly ConcurrentQueue<string> Trace = new();
    internal static TaskCompletionSource<bool> Gate = null!;
    internal static TaskCompletionSource<bool> Started = null!;
    internal static string Outcome = "success";
    internal static string Variant = "normal";
    internal static CancellationToken LastToken;
    internal static int BoundaryCalls;
    internal static void Note(string value) => Trace.Enqueue(value);
    internal static void Reset(bool delayed, string outcome, string variant)
    {
        Trace.Clear();
        Gate = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Outcome = outcome;
        Variant = variant;
        LastToken = default;
        BoundaryCalls = 0;
        if (!delayed) Gate.SetResult(true);
    }
    internal static async Task<T> Call<T>(string name, T value, CancellationToken token = default)
    {
        Note(name);
        Interlocked.Increment(ref BoundaryCalls);
        LastToken = token;
        Started.TrySetResult(true);
        await Gate.Task.ConfigureAwait(false);
        if (Outcome == "fault") throw new InvalidOperationException("fixture failure");
        if (Outcome == "cancel") throw new OperationCanceledException(token);
        return value;
    }
    internal static T Sync<T>(string name, T value) => Call(name, value).GetAwaiter().GetResult();
}

internal sealed class TrackingContext : SynchronizationContext
{
    internal int Posts;
    internal readonly TaskCompletionSource<bool> VoidFinished = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public override void Post(SendOrPostCallback callback, object? state)
    {
        Interlocked.Increment(ref Posts);
        ThreadPool.QueueUserWorkItem(_ => callback(state));
    }
    public override void OperationStarted() => Probe.Note("void-started");
    public override void OperationCompleted() { Probe.Note("void-completed"); VoidFinished.TrySetResult(true); }
}

internal partial class GameForm
{
    public bool IsDisposed, Disposing, SnapshotMode, h0wmpWrUax, n79wk5ycDG, gimwpeKixO,
        AOvC5XgyDb, dYQCJTAa1W, EdCXjlahk0, np5XZ1wVe8, AiBCmW6Mi8, NtoXBafdPD;
    public bool Enabled = true;
    public int NXgR7td8tw, ViRmk2oQDO, jNHRWDTRj6 = 3;
    public long xrEwsPN0Kn, AbTRqJO9mn;
    public string? qlbR3WcP4S;
    public object? d7FtFM8XD7, XaGRmoRNe8;
    public DateTime eR5t3cpcZe = new(2026, 1, 1);
    public LoginTicket? YxwUjXNJWl = new();
    public BattleWatcher? _battleWatcher = new();
    public Panel rufmHU6gV5 = new(), YpyCekxsWw = new();
    public PairWindow cyRCIyU5o9 = new();
    public CancellationTokenSource GQxCiNQGNm = new();
    public FlashActiveXHost _gameFlashHost = new();
    public FlashPlaybackResourceSession _playbackResources = new();
    public Proxy? _httpsProxy = new();
    public WebView2? _loginBrowser = new();
    public MagicLedger? WIShSCpioM;
    public event Action<object?, FormClosedEventArgs>? FormClosed;
    public void RaiseClosed() => FormClosed?.Invoke(this, new());
    public void Close() => Probe.Note("close");
    public void BeginInvoke(Action action) { Probe.Note("queue-close"); action(); }
    public void SetStatus(string text) => Probe.Note("status:" + text);
    public static void qtOILAAUid(string text) => Probe.Note("log:" + text);
    public Task LQ77tQNuXQ(bool a, bool b, bool c, bool d) => Probe.Call($"load:{a}:{b}:{c}:{d}", true);
    public Task<bool> NPE3bJMHHt() => Probe.Call("finish-intimacy", true);
    public Task<bool> RequestPetBagAsync(BattleWatcher watcher, int command) => Probe.Call("pet-bag:" + command, Probe.Variant != "false-result");
    public bool mvuazXOPAs() => Probe.Variant != "not-ready";
    public bool L5KZPaGmrI() => Probe.Variant == "routine-running";
    public bool C6SUb93R86() => Probe.Variant == "busy";
    public uint CuvlOKXAfr() => YxwUjXNJWl?.AngelUin ?? 0;
    public void lLHaT0p957(TeamPet[] pets, object catalog) => Probe.Note("render-pets:" + pets.Length);
    public int WL9ZY35OdR() => 7;
    public void Invalidate(int area) => Probe.Note("invalidate:" + area);
    private bool p9gBwPdoEM(ref CallbackScope712_0 context) => Probe.Variant != "stale";
    public bool b3olWXthbR() => Probe.Variant != "busy";
    public void RPkqLH4adk() => Probe.Note("apply-background");
    public object Snapshot() => new
    {
        IsDisposed, Disposing, Enabled, changingRoom = h0wmpWrUax, gameLoadCount = NXgR7td8tw,
        effortRefreshPending = n79wk5ycDG, refreshingEffort = gimwpeKixO,
        calibratingTime = AOvC5XgyDb, repairingGuide = dYQCJTAa1W,
        resourceCloseInProgress = EdCXjlahk0, resourceCloseApproved = np5XZ1wVe8,
        huiyingChangeInProgress = AiBCmW6Mi8, releasingProxy = NtoXBafdPD,
        xrEwsPN0Kn, qlbR3WcP4S, intimacyPresent = d7FtFM8XD7 != null,
        backgroundDeadlineSet = AbTRqJO9mn != 0, proxyPresent = _httpsProxy != null,
        handlers = FormClosed?.GetInvocationList().Length ?? 0,
        calibrated = eR5t3cpcZe.Year != 2026 || eR5t3cpcZe.Month != 1 || eR5t3cpcZe.Day != 1
    };
    public Task Invoke(string name, TrackingContext context) => name switch
    {
        "change-room" => pyi7UsF0HM(),
        "load-game" => rDM7m3BlcT(true, false, true, false),
        "warm-talents" => BbxnJKHWDh(),
        "finish-intimacy" => IoZ3grrFQW(),
        "effort-bag" => eLUV3KwUS2(_battleWatcher!),
        "calibrate-online" => ru3l5gOuuL(),
        "repair-guide" => sFJlqW99MU(),
        "revoke-pairing" => X2GlzjPG9s(),
        "close-resources" => H74Wsm5pNL(),
        "release-proxy" => InvokeVoid(context),
        "background" => E85q8xd6qH(_playbackResources, Probe.Variant == "empty" ? "" : "background", jNHRWDTRj6),
        "browser-cache" => sOv3zUc8xd(),
        "claim-ledger" => BjEIiQgqAm(GQxCiNQGNm.Token),
        _ => throw new ArgumentException(name)
    };
    private Task InvokeVoid(TrackingContext context) { oTpWT7LVPw(); return context.VoidFinished.Task; }
}

internal sealed class FormClosedEventArgs : EventArgs;
internal static class MainObfuscationRuntime { public static void y9vKDXS2hFZ() { } }
internal sealed class LoginTicket { public string AngelKey = "fixture-key", Skey = "fixture-skey"; public uint AngelUin = 10; }
internal sealed class TeamPet;
internal sealed class BattleWatcher
{
    public uint MyUin = 10;
    public int Room = 2, Scene = 30;
    public long SceneRevision = 4, TeamSnapshotRevision = 5, BattleStartedAt, MatchRequestAt;
    public bool InBattle, CanInject = true, SceneReady = true;
    public object Catalog = new();
    public void Republish() => Probe.Note("republish");
    public TeamPet[] MlpymVZu67L(uint playerId) => Probe.Variant == "empty-pets" ? [] : [new()];
    public Task<uint?> loHymNWPqJx() => Probe.Call<uint?>("online-time", Probe.Variant == "null-result" ? null : 65);
}
internal sealed class Panel
{
    public void ouVyKDtWG8Z(bool value) => Probe.Note("intimacy-ui:" + value);
    public void J0EyKyxU0GP(string message, bool P_1 = false) => Probe.Note($"effort-ui:{message}:{P_1}");
    public void NB0NJWX5dG(string message) => Probe.Note("pairing-ui:" + message);
}
internal sealed class PairWindow { public void Close() => Probe.Note("close-pairing"); }
internal sealed class FlashActiveXHost;
internal sealed class FlashPlaybackResourceSession { public string lATgHl65XQV(string path) => Probe.Sync("background", path); }
internal static class SceneBackgroundStore { public static string bKXydNY7VUi(string id) => "path:" + id; }
internal static class PetTalentCache { public static Task<bool> MFryYuEhXHO(CancellationToken token) => Probe.Call("talents", Probe.Variant != "false-result", token); }
internal static class TheaterTrace { public static void Note(string value) => Probe.Note("theater:" + value); }
internal static class HuiyingApiClient { public static Task QITyA7y4oT8(uint id, CancellationToken token) => Probe.Call("revoke:" + id, true, token); }
internal sealed class GuideCacheRepairReport { public string Summary = "fixture repair"; }
internal static class GuideResourceBlocker { public static Task<GuideCacheRepairReport> RepairLegacyAsync() => Probe.Call("repair-guide", new GuideCacheRepairReport()); }
internal sealed class ResourceResetResult
{
    public bool s6NgKdbSn1A() => Probe.Variant != "incomplete" && Probe.Variant != "close-anyway";
    public string aYtgKeOnUXj() => "fixture resources";
}
internal static class ResourceProxyController
{
    public static Task<ResourceResetResult> N4lguTBcvo8() => Probe.Call("close-resources", new ResourceResetResult());
    public static Task<ResourceResetResult> WJAgKb55uSC(bool P_0) => Probe.Call("release-proxy:" + P_0, new ResourceResetResult());
    public static void c0xguAE1GKZ() => Probe.Note("cancel-resource-close");
}
internal sealed class Proxy { public void Dispose() => Probe.Note("dispose-proxy"); }
internal sealed class Config { public bool OfflineMode => Probe.Variant == "offline"; }
internal static class ApplicationStartup { public static Config GetConfig() => new(); }
internal enum MessageBoxButtons { OK, YesNo }
internal enum MessageBoxIcon { None, Exclamation }
internal enum MessageBoxDefaultButton { Button1, Button2 }
internal enum DialogResult { No, Yes }
internal static class ThemedMessageBox
{
    public static DialogResult KxVDa71I1h(GameForm owner, string message, string title = "",
        MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None,
        MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
    {
        Probe.Note($"dialog:{message}:{title}:{buttons}:{icon}:{defaultButton}");
        return Probe.Variant == "close-anyway" ? DialogResult.Yes : DialogResult.No;
    }
}
internal sealed class WebView2 { public CoreWebView2 CoreWebView2 = new(); }
internal sealed class CoreWebView2 { public BrowserProfile Profile = new(); }
internal sealed class BrowserProfile
{
    public Task ClearBrowsingDataAsync(CoreWebView2BrowsingDataKinds kinds) => Probe.Call("browser-clear:" + kinds, true);
}
[Flags] internal enum CoreWebView2BrowsingDataKinds { DiskCache = 1, BrowsingHistory = 2 }
internal static class AppConfig { public static string iaTyIt0hbDa() => "fixture-cache"; }
internal static class BrowserCache
{
    public static int Clear(string path, Action<string> log) { int count = Probe.Sync("browser-disk:" + path, 2); log("cleared"); return count; }
}
internal static class AssetCleaner { public static string CleanDefault() => Probe.Sync("asset-clean", "fixture assets"); }
internal static class CleanPolicy { public static string Describe(string value) => value; }
internal static class ResPrefetch { public static int ClearInjected() { Probe.Note("injected-clear"); return 3; } }
internal sealed class LedgerResult
{
    public bool Ok => Probe.Variant != "denied" && Probe.Variant != "no-message";
    public int Money => Probe.Variant == "zero-money" ? 0 : 2;
    public string? Message => Probe.Variant == "no-message" ? null : "fixture denied";
}
internal sealed class MagicLedger
{
    public MagicLedger(object? value, Action<int, string> progress) => Probe.Note("ledger-create");
    public Task<LedgerResult> ClaimAsync(uint id, string key, string skey, CancellationToken token) => Probe.Call("ledger:" + id, new LedgerResult(), token);
}

internal static class Program
{
    private static async Task Main(string[] args)
    {
        string[] methods = ["change-room", "load-game", "warm-talents", "finish-intimacy", "effort-bag", "calibrate-online",
            "repair-guide", "revoke-pairing", "close-resources", "release-proxy", "background", "browser-cache", "claim-ledger"];
        var cases = new List<(string Method, bool Delayed, string Outcome, string Variant)>();
        foreach (string method in methods)
        {
            foreach (bool delayed in new[] { false, true })
                foreach (string outcome in new[] { "success", "fault", "cancel" })
                    cases.Add((method, delayed, outcome, "normal"));
            cases.Add((method, true, "success", "disposed-during-await"));
        }
        foreach (var item in new (string Method, string[] Variants)[]
        {
            ("change-room", ["in-flight", "pet-busy"]), ("warm-talents", ["false-result", "closed-during-await", "in-battle"]),
            ("effort-bag", ["false-result", "empty-pets", "not-ready", "account-changed", "scene-changed"]),
            ("calibrate-online", ["null-result", "in-flight", "busy", "account-changed", "scene-changed"]),
            ("repair-guide", ["in-flight", "stale", "busy", "snapshot"]),
            ("revoke-pairing", ["in-flight", "no-login", "account-changed"]),
            ("close-resources", ["incomplete", "close-anyway"]), ("release-proxy", ["incomplete", "offline"]),
            ("background", ["empty", "scene-changed", "account-changed"]), ("browser-cache", ["no-browser"]),
            ("claim-ledger", ["no-login", "empty-key", "denied", "no-message", "zero-money"])
        }) foreach (string variant in item.Variants) cases.Add((item.Method, true, "success", variant));
        cases.Add(("warm-talents", true, "cancel", "closed-during-await"));
        cases.Add(("browser-cache", true, "fault", "no-browser"));
        var results = new List<object>();
        foreach (var test in cases)
        {
            Probe.Reset(test.Delayed, test.Outcome, test.Variant);
            var form = new GameForm();
            var context = new TrackingContext();
            switch (test.Variant)
            {
                case "in-flight": form.h0wmpWrUax = form.AOvC5XgyDb = form.dYQCJTAa1W = form.AiBCmW6Mi8 = true; break;
                case "pet-busy": form.d7FtFM8XD7 = new(); break;
                case "no-login": form.YxwUjXNJWl = null; break;
                case "empty-key": form.YxwUjXNJWl!.AngelKey = ""; break;
                case "no-browser": form._loginBrowser = null; break;
                case "snapshot": form.SnapshotMode = true; break;
                case "in-battle": form._battleWatcher!.InBattle = true; break;
            }
            object? pending = null, value = null;
            string? error = null;
            Task task;
            SynchronizationContext.SetSynchronizationContext(context);
            try { task = form.Invoke(test.Method, context); }
            finally { SynchronizationContext.SetSynchronizationContext(null); }
            if (test.Delayed && !task.IsCompleted)
            {
                await Probe.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));
                if (task.IsCompleted) throw new InvalidOperationException("Fixture did not suspend: " + test);
                pending = form.Snapshot();
                switch (test.Variant)
                {
                    case "disposed-during-await": form.IsDisposed = true; break;
                    case "closed-during-await": form.RaiseClosed(); break;
                    case "account-changed": form.YxwUjXNJWl = new() { AngelUin = 11 }; form._playbackResources = new(); break;
                    case "scene-changed": form._battleWatcher!.SceneRevision++; form.jNHRWDTRj6++; break;
                }
            }
            Probe.Gate.TrySetResult(true);
            try
            {
                await task.WaitAsync(TimeSpan.FromSeconds(5));
                if (task is Task<string> text) value = text.Result;
            }
            catch (TimeoutException) { throw; }
            catch (Exception ex) { error = ex.GetType().FullName; }
            // A missed event unsubscribe would call Cancel on an already-disposed source.
            try { form.RaiseClosed(); } catch (Exception ex) { Probe.Note("closed-after-task:" + ex.GetType().Name); }
            results.Add(new { test.Method, test.Delayed, test.Outcome, test.Variant, pending,
                final = form.Snapshot(), value, error, trace = Probe.Trace.ToArray(),
                posts = context.Posts, boundaryCalls = Probe.BoundaryCalls,
                tokenCancelled = Probe.LastToken.IsCancellationRequested });
        }
        File.WriteAllText(args[0], JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Observed {results.Count} source-method scenarios.");
    }
}

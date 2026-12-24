using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MxClient.UI;

internal sealed record Scenario(string Method, bool Delayed = true, int Flags = 0, string Mode = "normal",
    string At = "", string Change = "", string Fault = "");

internal sealed class UiContext : SynchronizationContext
{
    private readonly ConcurrentQueue<(SendOrPostCallback Callback, object? State)> queue = new();
    public override void Post(SendOrPostCallback callback, object? state) => queue.Enqueue((callback, state));
    public bool Pump()
    {
        if (!queue.TryDequeue(out var work)) return false;
        work.Callback(work.State);
        return true;
    }
}

internal static class Probe
{
    internal static readonly ConcurrentQueue<string> Trace = new();
    internal static readonly ConcurrentQueue<(string Stage, Action Complete)> Pending = new();
    internal static Scenario Test = null!;
    internal static GameForm Form = null!;
    internal static Config Config = null!;
    internal static bool InjectionApplied;
    internal static int BoundaryCalls;
    internal static byte[]? QueriedTicket;
    internal static CancellationToken RenewalToken;
    internal static void Note(string text) => Trace.Enqueue(text);
    internal static void Reset(Scenario test)
    {
        Trace.Clear(); Pending.Clear(); Test = test; InjectionApplied = false; BoundaryCalls = 0;
        QueriedTicket = null; RenewalToken = default;
        Config = new() { ExtremeSmooth = (test.Flags & 16) != 0, IsCombatMode = test.Mode == "combat" };
        Form = new GameForm();
    }
    internal static Task<T> Call<T>(string stage, T value)
    {
        Interlocked.Increment(ref BoundaryCalls);
        Note("boundary:" + stage + ":ui=" + (SynchronizationContext.Current is UiContext));
        var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Complete()
        {
            if (Test.At == stage)
            {
                InjectionApplied = true;
                switch (Test.Change)
                {
                    case "account": Form.YxwUjXNJWl = new() { AngelUin = "11" }; break;
                    case "host": Form._gameFlashHost = new(); break;
                    case "revision": Form.ViRmk2oQDO++; break;
                    case "disposed": Form.IsDisposed = true; break;
                    case "closing": Form._resourceCloseInProgress = true; break;
                    case "scene": Form._battleWatcher!.SceneRevision++; break;
                    case "watcher": Form._battleWatcher = new(); break;
                    case "battle": Form._battleWatcher!.InBattle = true; Form._battleWatcher.BattleStartedAt++; break;
                    case "mode": Config.ExtremeSmooth = !Config.ExtremeSmooth; break;
                    case "cancel": Form.QueryCancellation.Cancel(); break;
                    case "busy": Form.RepairAllowed = false; Form.SafeModeAllowed = false; break;
                }
                Exception? error = Test.Fault switch
                {
                    "invalid" => new InvalidOperationException("fixture failure"),
                    "http" => new HttpRequestException("fixture HTTP"),
                    "io" => new IOException("fixture IO"),
                    "data" => new InvalidDataException("fixture data"),
                    "xml" => new System.Xml.XmlException("fixture XML"),
                    "socket" => new SocketException(10061),
                    "cancel" => new OperationCanceledException(Form.QueryCancellation.Token),
                    _ => null
                };
                if (error != null) { completion.SetException(error); return; }
            }
            completion.SetResult(value);
        }
        if (Test.Delayed) Pending.Enqueue((stage, Complete));
        else Complete();
        return completion.Task;
    }
}

internal partial class GameForm
{
    internal bool IsDisposed, Disposing, _resourceCloseInProgress, _resourceCloseApproved, YIpwj7fI0P, LOUmXFeaPK;
    internal int ViRmk2oQDO = 5, fS2h0Bd9ZM = 3, InGameRenewalCalls;
    internal FlashActiveXHost? _gameFlashHost = new();
    internal LoginTicket? YxwUjXNJWl = new();
    internal BattleWatcher? _battleWatcher = new();
    internal LocalCacheProxy? _localCacheProxy;
    internal FlashPlaybackResourceSession? _playbackResources;
    internal bool RepairAllowed = true, SafeModeAllowed = true;
    internal RenewalTracker E51RiwAfih = new();
    internal FakeTimer KwVtvmJTSV = new();
    internal readonly CancellationTokenSource QueryCancellation = new();
    internal Func<bool>? DeferredGuard;
    public void SetStatus(string text) => Probe.Note("status:" + text);
    public static void qtOILAAUid(string text) => Probe.Note("log:" + text);
    public bool gcdqrBQwEn(bool forced)
    {
        InGameRenewalCalls++;
        Probe.Note("game-renew:" + InGameRenewalCalls);
        bool renewed = Probe.Test.Mode == "in-game-renewal"
            || (Probe.Test.Mode == "renew-fallback" && InGameRenewalCalls >= 3);
        if (renewed) YxwUjXNJWl = new() { AngelKey = "in-game-key" };
        return renewed;
    }
    public Task<bool> RepairStaleResourceHostsAsync() => Probe.Call("hosts", Probe.Test.Mode != "hosts-failed");
    public bool b3olWXthbR(bool ignoreLoad) { Probe.Note("repair-allowed:" + ignoreLoad); return RepairAllowed; }
    public bool dIF3hfOfHq(bool notify) { Probe.Note("mode-allowed:" + notify); return SafeModeAllowed; }
    public void QbgWgsaX1Y(LoginTicket ticket) => Probe.Note("adopt-ticket:" + ticket.AngelKey);
    public void JBqadLIojp(bool closeOld) => Probe.Note("prepare-room-change:" + closeOld);
    public bool C6SUb93R86() => Probe.Test.Mode == "replay";
    public uint CuvlOKXAfr() => uint.TryParse(YxwUjXNJWl?.AngelUin, out uint id) ? id : 0;
    public void WhR7w0n4Ey(bool scene, FlashPlaybackResourceSession? movie, Func<bool>? guard,
        bool repair, int revision, bool fallback, string reason)
    {
        Probe.Note($"load-flash:{scene}:{movie != null}:{repair}:{revision}:{fallback}:{reason}");
        DeferredGuard = guard;
        if (guard != null) Probe.Note("load-guard:" + guard());
        if (Probe.Test.Mode == "adopt-throws") throw new InvalidOperationException("fixture adopt failure");
        if (Probe.Test.Mode != "do-not-adopt") _playbackResources = movie;
        if (Probe.Test.Mode == "adopt-then-throws") throw new InvalidOperationException("fixture after-adopt failure");
    }
    internal Task Invoke() => Probe.Test.Method == "query" ? R1SlI7flO4(QueryCancellation.Token)
        : LQ77tQNuXQ((Probe.Test.Flags & 1) != 0, (Probe.Test.Flags & 2) != 0,
            (Probe.Test.Flags & 4) != 0, (Probe.Test.Flags & 8) != 0);
    internal object Snapshot() => new
    {
        IsDisposed, Disposing, _resourceCloseInProgress, _resourceCloseApproved, YIpwj7fI0P,
        loadRevision = ViRmk2oQDO, InGameRenewalCalls, loginId = YxwUjXNJWl?.AngelUin,
        loginKey = YxwUjXNJWl?.AngelKey, movieAdopted = _playbackResources != null,
        adoptedDisposed = _playbackResources?.Disposed,
        queriedTicket = Probe.QueriedTicket == null ? null : Convert.ToHexString(Probe.QueriedTicket),
        queryCancelled = QueryCancellation.IsCancellationRequested
    };
}

internal static class MainObfuscationRuntime { public static void y9vKDXS2hFZ() { } }
internal sealed class FlashActiveXHost;
internal sealed class LoginTicket { public string AngelUin = "10", AngelKey = new('A', 64); }
internal sealed class LocalCacheProxy { public bool Running; }
internal sealed class BattleWatcher
{
    public uint MyUin = 10;
    public int Room = 7;
    public long SceneRevision = 3, BattleStartedAt = 2;
    public bool InBattle;
    public TicketStore m1wytOgLlI4() => new();
}
internal sealed class TicketStore
{
    public byte[]? VJfyQFbLl1P(uint playerId)
    {
        Probe.Note("ticket:" + playerId);
        return Probe.Test.Mode is "missing-ticket" or "bad-key" or "null-key" ? null : [1, 2, 3];
    }
}
internal static class LiveProto { internal sealed record DirEntry(int RoomId, int Online); }
internal static class GameDirectoryClient
{
    public static Task<IReadOnlyList<LiveProto.DirEntry>> OG1yjOeeVUd(uint id, byte[] ticket, CancellationToken token)
    {
        Probe.QueriedTicket = ticket;
        Probe.Note("query-input:" + id + ":" + Convert.ToHexString(ticket));
        IReadOnlyList<LiveProto.DirEntry> rooms = Probe.Test.Mode switch
        {
            "empty-rooms" => [], "tied-rooms" => [new(3, 5), new(4, 5)],
            "overflow" => [new(1, int.MaxValue), new(2, int.MaxValue)],
            _ => [new(3, 1000), new(1, 20), new(9, 500)]
        };
        return Probe.Call("directory", rooms);
    }
}
internal sealed class Config { public bool ExtremeSmooth, IsCombatMode; }
internal static class ApplicationStartup
{
    public static Config GetConfig() => Probe.Config;
    public static GameApi GetGameApi() => new();
}
internal sealed class GameApi
{
    public Task<LoginTicket?> RenewRoomTicketAsync(LoginTicket ticket, CancellationToken cancellation)
    {
        Probe.RenewalToken = cancellation;
        Probe.Note("renew-input:" + ticket.AngelKey + ":cancellable=" + cancellation.CanBeCanceled);
        return Probe.Call<LoginTicket?>("renew", Probe.Test.Mode is "no-renewed-ticket" or "renew-fallback" ? null
            : Probe.Test.Mode == "same-ticket" ? ticket : new() { AngelKey = "renewed-key" });
    }
}
internal sealed class RenewalTracker { public void ManualSucceeded(long now) => Probe.Note("renewal-success"); }
internal sealed class FakeTimer { public void Stop() => Probe.Note("stop-timer"); }
internal sealed class GuidePreparation : IDisposable
{
    public bool Enabled => Probe.Test.Mode != "guide-disabled";
    public bool Isolated => Probe.Test.Mode == "isolated";
    public string Error => "fixture guide disabled";
    public string LegacyWarning => Probe.Test.Mode == "warning" ? "fixture warning" : "";
    public void Dispose() => Probe.Note("dispose-guide");
}
internal static class GuideResourceBlocker
{
    public static Task<GuidePreparation> PrepareAsync(CancellationToken token, bool extreme)
    {
        Probe.Note("guide-input:" + extreme);
        return Probe.Call("guide", new GuidePreparation());
    }
}
internal sealed class FlashPlaybackResourceSession : IDisposable
{
    public bool Disposed;
    public static Task<FlashPlaybackResourceSession> iV0gHI4o42K(GuidePreparation guide, bool bridge, bool extreme, bool combat)
    {
        Probe.Note($"movie-input:{bridge}:{extreme}:{combat}");
        return Probe.Call<FlashPlaybackResourceSession>("movie", Probe.Test.Mode == "movie-null" ? null! : new());
    }
    public static string wBogHhvWjZR() => "fixture fallback";
    public void Dispose() { Disposed = true; Probe.Note("dispose-movie"); }
}
internal static class ExceptionDiagnostics
{
    public static object SFPgxqJyY4E(params (string Name, object? Value)[] fields) => fields.ToDictionary(p => p.Name, p => p.Value);
    public static void neggxWHy6IB(string category, object data)
    {
        var node = JsonSerializer.SerializeToNode(data)!.AsObject();
        foreach (string name in new[] { "beforeGuideMs", "guideMs", "movieMs" }) if (node.ContainsKey(name)) node[name] = 0;
        Probe.Note("diagnostic:" + category + ":" + node.ToJsonString());
    }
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
        var tests = new List<Scenario>();
        foreach (bool delayed in new[] { false, true })
        {
            for (int flags = 0; flags < 32; flags++) tests.Add(new("core", delayed, flags));
            tests.Add(new("query", delayed));
        }
        foreach (string mode in new[] { "no-host", "no-login", "closing", "approved", "no-watcher", "repair-busy",
            "mode-busy", "hosts-failed", "in-game-renewal", "no-renewed-ticket", "same-ticket", "renew-fallback",
            "bad-uin", "guide-disabled", "movie-null", "do-not-adopt", "adopt-throws", "adopt-then-throws",
            "isolated", "warning", "combat", "proxy-running", "bridge-disabled", "local-proxy" })
        {
            tests.Add(new("core", true, 0, mode));
            tests.Add(new("core", true, 15, mode));
        }
        foreach (string stage in new[] { "hosts", "renew", "guide", "movie" })
        {
            int flags = stage == "hosts" ? 6 : 14;
            foreach (string change in new[] { "account", "host", "revision", "disposed", "closing", "scene", "watcher", "battle", "mode", "busy" })
                tests.Add(new("core", true, flags, At: stage, Change: change));
            foreach (string error in new[] { "invalid", "http", "io", "data", "xml", "socket", "cancel" })
                tests.Add(new("core", true, flags, At: stage, Fault: error));
        }
        foreach (string error in new[] { "http", "io", "data", "xml", "cancel" })
            tests.Add(new("core", true, 2, "renew-fallback", "renew", Fault: error));
        foreach (string mode in new[] { "replay", "in-battle", "no-watcher", "no-login", "bad-uin", "missing-ticket",
            "bad-key", "null-key", "empty-rooms", "tied-rooms", "overflow" }) tests.Add(new("query", Mode: mode));
        foreach (string error in new[] { "invalid", "http", "io", "data", "xml", "socket", "cancel" })
        {
            tests.Add(new("query", At: "directory", Fault: error));
            tests.Add(new("query", At: "directory", Change: "cancel", Fault: error));
            tests.Add(new("query", At: "directory", Change: "account", Fault: error));
        }
        tests.Add(new("query", At: "directory", Change: "account"));
        var observations = new List<object>();
        string? previousBridge = Environment.GetEnvironmentVariable("TIANJI_PLAYBACK_BRIDGE");
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("zh-CN");
        foreach (Scenario test in tests)
        {
            Probe.Reset(test);
            var form = Probe.Form;
            switch (test.Mode)
            {
                case "no-host": form._gameFlashHost = null; break;
                case "no-login": form.YxwUjXNJWl = null; break;
                case "closing": form._resourceCloseInProgress = true; break;
                case "approved": form._resourceCloseApproved = true; break;
                case "no-watcher": form._battleWatcher = null; break;
                case "repair-busy": form.RepairAllowed = false; break;
                case "mode-busy": form.SafeModeAllowed = false; break;
                case "bad-uin": form.YxwUjXNJWl!.AngelUin = "invalid"; break;
                case "bad-key": form.YxwUjXNJWl!.AngelKey = "not-hex"; break;
                case "null-key": form.YxwUjXNJWl!.AngelKey = null!; break;
                case "in-battle": form._battleWatcher!.InBattle = true; break;
                case "proxy-running": form._localCacheProxy = new() { Running = true }; break;
                case "local-proxy": form.LOUmXFeaPK = true; break;
            }
            Environment.SetEnvironmentVariable("TIANJI_PLAYBACK_BRIDGE", test.Mode == "bridge-disabled" ? "0" : null);
            var context = new UiContext();
            SynchronizationContext.SetSynchronizationContext(context);
            var suspensions = new List<object>();
            Task task = form.Invoke();
            var clock = Stopwatch.StartNew();
            while (!task.IsCompleted)
            {
                if (clock.Elapsed > TimeSpan.FromSeconds(5)) throw new TimeoutException(test.ToString());
                if (Probe.Pending.TryDequeue(out var pending))
                {
                    suspensions.Add(new { pending.Stage, state = form.Snapshot() });
                    pending.Complete();
                }
                if (!context.Pump()) Thread.Sleep(1);
            }
            SynchronizationContext.SetSynchronizationContext(null);
            string? error = null, value = null;
            try { task.GetAwaiter().GetResult(); if (task is Task<string> result) value = result.Result; }
            catch (Exception ex) { error = ex.GetType().FullName; }
            bool? guardBefore = form.DeferredGuard?.Invoke();
            form.ViRmk2oQDO++;
            bool? guardAfter = form.DeferredGuard?.Invoke();
            bool? renewalTokenDisposed = null;
            if (Probe.RenewalToken.CanBeCanceled)
            {
                try { _ = Probe.RenewalToken.WaitHandle; renewalTokenDisposed = false; }
                catch (ObjectDisposedException) { renewalTokenDisposed = true; }
            }
            observations.Add(new { method = test.Method, delayed = test.Delayed, test.Flags, test.Mode,
                test.At, test.Change, test.Fault, normalSuccess = test.Mode == "normal" && test.At == "",
                injectedBoundary = test.At != "", injectionApplied = Probe.InjectionApplied,
                suspensions, final = form.Snapshot(), value, error, guardBefore, guardAfter,
                renewalTokenDisposed, boundaryCalls = Probe.BoundaryCalls, trace = Probe.Trace.ToArray() });
            form.QueryCancellation.Dispose();
        }
        Environment.SetEnvironmentVariable("TIANJI_PLAYBACK_BRIDGE", previousBridge);
        File.WriteAllText(output, JsonSerializer.Serialize(observations, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Observed {observations.Count} loading and directory-query scenarios.");
    }
}

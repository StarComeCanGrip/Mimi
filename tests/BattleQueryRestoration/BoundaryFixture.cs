using System.Buffers.Binary;
using System.Text.Json;

class BoundaryException : Exception;
class CombatDecodeException : Exception;
static class MainObfuscationRuntime { public static void y9vKDXS2hFZ() { } }
record GuardianSelection(int Value);
record PlayerProfile(uint Uin);
record struct QueryRank(uint Uin, int RankLevel);
record struct QueryLadder(int Value);
static class Adf
{
    public record struct Header(uint CmdId, uint Uin, uint Serial);
    public record struct Frame(Header Head, byte[] Body);
    public static Frame Create(uint command, uint account, uint serial, byte[] body, int _) => new(new(command, account, serial), body);
}

static class TestClock
{
    public const long Ticks = 123456;
    public static Context Current = null!;
    public static Task<T> Wait<T>(Task<T> task, TimeSpan timeout, CancellationToken cancellationToken)
    {
        var context = Current;
        context.Events.Add($"wait:{timeout.TotalSeconds}:{cancellationToken.CanBeCanceled}");
        var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Finish()
        {
            if (context.Mode == "cancel")
            {
                context.Cancellation.Cancel();
                completion.TrySetCanceled(context.Cancellation.Token);
                return;
            }
            try
            {
                if (context.Deferred)
                    context.Deliver();
            }
            catch (Exception ex)
            {
                context.Events.Add("dispatch-error:" + ex.GetType().Name);
            }
            if (context.Mode == "account-change") context.Owner.MyUin++;
            if (context.Mode == "scene-change") context.Owner.SceneRevision++;
            if (context.Mode == "battle-change") context.Owner.BattleStartedAt++;
            if (context.Mode == "become-disposed") context.Owner.gQQywOj2UeS = true;
            if (context.Mode == "become-replay") context.Owner.y1BywEBheXQ.ReplayActive = true;
            if (context.Mode == "timeout" || !task.IsCompleted)
                completion.TrySetException(new TimeoutException());
            else if (task.IsFaulted)
                completion.TrySetException(task.Exception!.InnerExceptions);
            else if (task.IsCanceled)
                completion.TrySetCanceled();
            else
                completion.TrySetResult(task.GetAwaiter().GetResult());
        }
        if (context.Deferred) context.Resume = Finish;
        else Finish();
        return completion.Task;
    }
}

sealed class Context
{
    public string Mode = "normal";
    public bool Deferred;
    public BattleWatcher Owner = null!;
    public List<string> Events = new();
    public CancellationTokenSource Cancellation = new();
    public Action? Resume;
    public Adf.Frame LastRequest;
    public int Injections;

    public void Deliver()
    {
        var head = LastRequest.Head;
        if (Mode == "wrong-command") head = head with { CmdId = head.CmdId + 1 };
        if (Mode == "wrong-account") head = head with { Uin = head.Uin + 1 };
        if (Mode == "wrong-serial") head = head with { Serial = head.Serial + 1 };
        byte[] body = head.CmdId == 196659 ? new byte[10] : new byte[] { 1, 2, 3, 4 };
        if (Mode == "timeout") return;
        if (Mode == "malformed") body = Array.Empty<byte>();
        Owner.Emit(new(head, body));
    }

    public object State() => new { handlers = Owner.Handlers, lockHeld = Monitor.IsEntered(Owner.cwjyw8K7dTC),
        injections = Injections, account = Owner.MyUin, scene = Owner.SceneRevision, battle = Owner.BattleStartedAt,
        settledAt = Owner.K1dywhWLJ0l, lastQuery = Owner.PiByC0nEqxG };
}

class SocketTap(Context context)
{
    public bool ReplayActive;
    public bool Inject(uint command, byte[] body, uint serial, bool sceneOnly = false)
    {
        context.Injections++;
        context.Events.Add($"inject:{command}:{serial}:{Convert.ToHexString(body)}:{sceneOnly}:lock={Monitor.IsEntered(context.Owner.cwjyw8K7dTC)}:listeners={context.Owner.Handlers}");
        context.LastRequest = Adf.Create(command, context.Owner.MyUin, serial, body, 0);
        if (context.Mode == "inject-throw") throw new BoundaryException();
        if (context.Mode == "inject-false") return false;
        if (!context.Deferred) context.Deliver();
        return true;
    }
}

class DirectoryCache(Context context)
{
    public void ObserveClientFrame(Adf.Frame frame) => context.Events.Add($"observe:{frame.Head.CmdId}:{frame.Head.Uin}:{frame.Head.Serial}:{Convert.ToHexString(frame.Body)}");
    public QueryLadder[] GetLeaderboardSnapshot()
    {
        context.Events.Add("cached-ladder");
        return [new(99)];
    }
}

static class GameDirectoryClient
{
    public static byte[] CreateRankQueryBody(uint account)
    {
        TestClock.Current.Events.Add("encode-rank:" + account);
        return BitConverter.GetBytes(account);
    }
    public static QueryRank? ParseRankReply(uint account, byte[] body)
    {
        Parse("rank");
        return body.Length > 0 ? new(account, 12) : null;
    }
    public static QueryLadder[] EQayjYGLOhE(byte[] body)
    {
        Parse("ladder");
        return body.Length > 0 && TestClock.Current.Mode != "parse-empty" ? [new(7), new(8)] : [];
    }
    internal static void Parse(string name)
    {
        TestClock.Current.Events.Add("parse:" + name);
        if (TestClock.Current.Mode == "parse-throw") throw new BoundaryException();
    }
}
static class GuardianSelectionParser
{
    public static GuardianSelection? MtmgTqUonQy(byte[] body)
    {
        GameDirectoryClient.Parse("guardian");
        return body.Length == 0 || TestClock.Current.Mode == "parse-empty" ? null : new(7);
    }
}
static class PlayerMarkCodec
{
    public static PlayerProfile? DecodeUserDetail(byte[] body)
    {
        GameDirectoryClient.Parse("player");
        if (body.Length == 0 || TestClock.Current.Mode == "parse-empty") return null;
        return new(TestClock.Current.Mode == "wrong-player" ? 999u : 456u);
    }
}
static class LadderMatchRetryPolicy
{
    public static bool TryReadElementTeamComplete(byte[] body, out int value)
    {
        GameDirectoryClient.Parse("team");
        value = 1;
        return body.Length > 0 && TestClock.Current.Mode != "parse-empty";
    }
}
class CombatReader(byte[] body)
{
    public int Remaining => TestClock.Current.Mode == "wrong-remaining" ? 3 : body.Length - 6;
    public uint U32() { TestClock.Current.Events.Add("u32"); return 789; }
}
static class CombatCodec
{
    public record ReturnCode(int Code);
    public static ReturnCode ReadReturnCode(CombatReader reader)
    {
        GameDirectoryClient.Parse("return-code");
        if (TestClock.Current.Mode == "decode-error") throw new CombatDecodeException();
        return new(TestClock.Current.Mode == "return-error" ? 1 : 0);
    }
}

partial class BattleWatcher
{
    public readonly object cwjyw8K7dTC = new();
    public bool AxQywxW2HRC = true, gQQywOj2UeS, InBattle, RoutineBattleLease, ServerBattleStuck;
    public bool CanInject = true, SceneReady = true;
    public uint MyUin = 123, LastRivalId = 456;
    public long MatchRequestAt, SceneRevision = 10, BattleStartedAt = 20, K1dywhWLJ0l = 20, PiByC0nEqxG;
    public int LastCombatType = 17;
    public SocketTap y1BywEBheXQ;
    public Action<string>? Log;
    private readonly Context context;
    private Action<Adf.Frame>? frames;
    public int Handlers => frames?.GetInvocationList().Length ?? 0;
    public BattleWatcher(Context context)
    {
        this.context = context;
        context.Owner = this;
        y1BywEBheXQ = new(context);
        Log = message => { context.Events.Add("log:" + message); if (context.Mode == "log-throw") throw new BoundaryException(); };
    }
    public event Action<Adf.Frame> FrameIn
    {
        add { frames += value; context.Events.Add("subscribe"); }
        remove { frames -= value; context.Events.Add("unsubscribe"); }
    }
    public void Emit(Adf.Frame frame) => frames?.Invoke(frame);
    private DirectoryCache m1wytOgLlI4() => new(context);
    private static uint NextQuerySerial() { TestClock.Current.Events.Add("serial"); return 321; }
    private int? uK9ytbrOycG(uint account)
    {
        context.Events.Add("cached-rank:" + account);
        return context.Mode == "settled-cache" ? 6 : null;
    }
    private string? UjbytytVDii(uint account)
    {
        context.Events.Add("cached-profile:" + account);
        return context.Mode == "settled-cache" ? "rank" : null;
    }

    public async Task<object?> Run(string method)
    {
        uint target = context.Mode == "zero" ? 0u : 456u;
        var token = context.Cancellation.Token;
        switch (method)
        {
            case "rank": return await QueryRankAsync(target, token);
            case "guardian": return await QueryOwnGuardianAsync(context.Mode == "zero" ? 0u : MyUin, token);
            case "player": return await QueryPlayerAsync(target, token);
            case "ladder": return await QueryLadderAsync(token);
            case "online": return await QueryOnlineSecondsAsync();
            case "team": return await RefreshElementLadderTeamAsync();
            case "settled": await RefreshSettledRankAsync(); return null;
            case "request":
                return await RequestQueryFrameAsync(722481, [5, 6], 321, frame =>
                {
                    context.Events.Add("match:" + frame.Head.Serial);
                    if (context.Mode == "predicate-throw") throw new BoundaryException();
                    return context.Mode != "predicate-false" && frame.Head.Serial == 321;
                }, token, true, () =>
                {
                    context.Events.Add("guard");
                    if (context.Mode == "guard-throw") throw new BoundaryException();
                    return context.Mode != "guard-false";
                });
            default: throw new ArgumentException(method);
        }
    }
}

static class Program
{
    static async Task Main(string[] args)
    {
        List<object> results = [];
        string[] modes = ["normal", "zero", "not-running", "disposed", "replay", "battle", "no-inject", "no-account", "match", "lease", "stuck", "no-scene",
            "scene-change", "battle-change", "become-disposed", "become-replay", "pre-cancel", "cancel", "timeout", "inject-false", "inject-throw",
            "predicate-throw", "predicate-false", "wrong-command", "wrong-account", "wrong-serial", "malformed", "account-change", "settled-cache", "settled-ineligible",
            "guard-false", "guard-throw", "parse-throw", "parse-empty", "wrong-player", "decode-error", "return-error", "wrong-remaining", "log-throw"];
        foreach (string method in new[] { "rank", "guardian", "player", "ladder", "online", "team", "settled", "request" })
        foreach (bool deferred in new[] { false, true })
        foreach (string mode in modes)
        {
            var context = new Context { Mode = mode, Deferred = deferred };
            TestClock.Current = context;
            var owner = new BattleWatcher(context);
            switch (mode)
            {
                case "not-running": owner.AxQywxW2HRC = false; break;
                case "disposed": owner.gQQywOj2UeS = true; break;
                case "replay": owner.y1BywEBheXQ.ReplayActive = true; break;
                case "battle": owner.InBattle = true; break;
                case "no-inject": owner.CanInject = false; break;
                case "no-account": owner.MyUin = 0; break;
                case "match": owner.MatchRequestAt = 9; break;
                case "lease": owner.RoutineBattleLease = true; break;
                case "stuck": owner.ServerBattleStuck = true; break;
                case "no-scene": owner.SceneReady = false; break;
                case "pre-cancel": context.Cancellation.Cancel(); break;
                case "settled-ineligible": owner.K1dywhWLJ0l = 19; break;
            }
            Task<object?> task = owner.Run(method);
            var pending = new { suspended = !task.IsCompleted, handlers = owner.Handlers, lockHeld = Monitor.IsEntered(owner.cwjyw8K7dTC) };
            context.Resume?.Invoke();
            string? error = null;
            object? value = null;
            try { value = await task.WaitAsync(TimeSpan.FromSeconds(5)); }
            catch (Exception ex) { error = ex.GetType().Name; }
            if (error == "TimeoutException") throw new Exception($"Fixture hung: {method}/{mode}/{deferred}");
            results.Add(new { method, mode, deferred, value, error, pending, after = context.State(), events = context.Events.ToArray() });
            context.Cancellation.Dispose();
        }
        File.WriteAllText(args[0], JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Observed {results.Count} query scenarios.");
    }
}

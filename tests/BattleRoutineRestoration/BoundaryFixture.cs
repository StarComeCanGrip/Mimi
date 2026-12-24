using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;

namespace MxClient.UI;

internal sealed record Scenario(string Mode, string Delay = "all", string At = "", string Effect = "", string SecondAt = "");
internal sealed class UiContext : SynchronizationContext
{
    private readonly ConcurrentQueue<(SendOrPostCallback Callback, object? State)> queue = new();
    public override void Post(SendOrPostCallback callback, object? state) => queue.Enqueue((callback, state));
    public bool Pump()
    {
        if (!queue.TryDequeue(out var item)) return false;
        item.Callback(item.State);
        return true;
    }
}
internal static class Probe
{
    internal static Scenario Test = null!;
    internal static GameForm Form = null!;
    internal static readonly List<string> Trace = new(), Steps = new();
    internal static readonly Dictionary<string, int> Counts = new();
    internal static readonly ConcurrentQueue<Action> Pending = new();
    internal static int Injections;
    internal static void Note(string value) => Trace.Add(value);
    internal static string Mark(string name)
    {
        Counts.TryGetValue(name, out int count);
        Counts[name] = ++count;
        string key = name + "#" + count;
        Steps.Add(key);
        Note(key);
        if (key == Test.SecondAt || key == Test.At && Test.Effect == "throw")
        {
            Injections++;
            throw new InvalidOperationException("injected:" + key);
        }
        return key;
    }
    internal static Task<T> Call<T>(string name, Func<T> result)
    {
        string key = Mark("async:" + name);
        var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Complete()
        {
            Note("complete:" + key);
            if (Test.At == key && Test.Effect is "fault" or "cancel")
            {
                Injections++;
                if (Test.Effect == "cancel") completion.SetCanceled();
                else completion.SetException(new InvalidOperationException("injected:" + key));
                return;
            }
            T value = result();
            if (Test.At == key && Test.Effect != "")
            {
                Injections++;
                switch (Test.Effect)
                {
                    case "busy": Form.Busy = true; break;
                    case "replay": Form.Replay = true; break;
                    case "matching": Form._battleWatcher.MatchRequestAt = 1; break;
                    case "in-battle": Form._battleWatcher.InBattle = true; break;
                    case "no-battle": Form._battleWatcher.InBattle = false; break;
                    case "no-watcher": Form._battleWatcher = null; break;
                    case "new-watcher": Form._battleWatcher = new BattleWatcher(); break;
                    case "uin": Form.Original.MyUin++; break;
                    case "room": Form.Original.Room++; break;
                    case "ticket": Form.YxwUjXNJWl = new LoginTicket(2); break;
                    case "slot": Form.Original.Team[0].Slot++; break;
                    default: throw new InvalidOperationException("Unknown injection " + Test.Effect);
                }
            }
            completion.SetResult(value);
        }
        void CompleteSafely()
        {
            try { Complete(); }
            catch (Exception ex) { completion.SetException(ex); }
        }
        if (Test.Delay == "all" || Test.Delay == key) Pending.Enqueue(CompleteSafely); else CompleteSafely();
        return completion.Task;
    }
    internal static void Reset(Scenario test)
    {
        Test = test; Trace.Clear(); Steps.Clear(); Counts.Clear(); Pending.Clear(); Injections = 0;
        Form = new GameForm();
    }
}
internal partial class GameForm
{
    internal BattleWatcher _battleWatcher;
    internal readonly BattleWatcher Original = new();
    internal LoginTicket YxwUjXNJWl = new(1);
    internal bool Busy, Replay;
    private int starts, presses, ppReads;
    private string Mode => Probe.Test.Mode;
    internal GameForm()
    {
        _battleWatcher = Original;
        Original.Team.Add(new TeamPet { Slot = 2, Species = 2810, Key = 7, Skills = [new(2682)] });
        Original.Model.MySpirits.Add(new SpiritState { Index = 2, Id = 2810, SkillIds = [2682] });
        if (Mode.StartsWith("elena") || Mode == "selected-elena")
        {
            Original.Team[0].Skills = [new(2433)];
            Original.Model.MySpirits[0].SkillIds = [2433];
        }
        if (Mode == "aodenuo") Original.Model.MySpirits[0].SkillIds = [3383];
        if (Mode == "priority")
            Original.Model.MySpirits.Insert(0, new SpiritState { Index = 5, Id = 22, SkillIds = [2433, 3383, 2682] });
        if (Mode == "first-spirit")
            Original.Model.MySpirits.Insert(0, new SpiritState { Index = 5, Id = 22, SkillIds = [2433] });
        if (Mode == "selected-missing") Original.Team[0].Key++;
        if (Mode == "selected-duplicate") Original.Team.Add(Original.Team[0]);
        if (Mode == "selected-missing-skill") Original.Team[0].Skills = [new(123)];
        if (Mode == "selected-species") Original.Model.MySpirits[0].Id++;
        if (Mode == "model-missing") Original.Model.MySpirits.Clear();
        if (Mode == "no-watcher") _battleWatcher = null;
        if (Mode == "busy") Busy = true;
        if (Mode == "replay") Replay = true;
        if (Mode == "matching") Original.MatchRequestAt = 1;
        if (Mode == "in-battle") Original.InBattle = true;
    }
    internal Task Invoke()
    {
        OneHpPetKey? target = Mode.StartsWith("selected") ? new OneHpPetKey(2810, 7) : null;
        return InvokeRoutineEntry(Mode == "other-name" ? "普通例程" : "压防控", Mode == "ignored-id" ? uint.MaxValue : 803648u,
            (ushort)(Mode == "selected-elena" ? 2433 : 2682), target);
    }
    private bool L5KZPaGmrI() { Probe.Mark("busy-query"); return Busy; }
    private bool C6SUb93R86() { Probe.Mark("replay-query"); return Replay; }
    private void l9NZGLksA6(bool P_0) { Probe.Mark("set-busy:" + P_0); Busy = P_0; }
    private void SetStatus(string text) { Probe.Note("status:" + text); Probe.Mark("status"); }
    private static void cl5atN1WIo(string text) { Probe.Note("log:" + text); Probe.Mark("log"); }
    private void ji8aU2Dg5W(string title, string text) { Probe.Note("refused:" + title + ":" + text); Probe.Mark("refused"); }
    private void FiramkOc3j(string title, string text, bool P_2)
    { Probe.Note("dialog:" + title + ":" + text + ":" + P_2); Probe.Mark("dialog"); }
    private Task<bool> EnsureIntimacyTeamReadyAsync(string name) => Probe.Call("intimacy", () => Mode != "intimacy-false");
    private Task<bool> GZ27EcnIxI() => Probe.Call("special-target", () => Mode == "target-handled");
    private static bool cpoalK9vwP(IReadOnlyList<TeamPet> pets) { Probe.Mark("supported-team"); return Probe.Test.Mode != "unsupported"; }
    private Task<bool> ClearStuckBattleIfAnyAsync(string name) => Probe.Call("clear", () => Mode != "clear-false");
    private Task<bool> EnsureNotInTheaterAsync(CancellationToken cancellation) => Probe.Call("theater", () => Mode != "theater-false");
    private Task j3PaqkoaPy(uint encounter, ushort skill, int slot, int extra)
    {
        int index = ++starts;
        Probe.Note($"start:{encounter}:{skill}:{slot}:{extra}");
        return Probe.Call("start" + index, () =>
        {
            bool retry = Mode.StartsWith("retry");
            _battleWatcher.InBattle = Mode != "start-fails" && !(retry && index == 1) && Mode != "retry-still-fails"
                && !(Mode == "elena-first-not-start" && index == 2)
                && !(Mode == "elena-second-not-start" && index == 3)
                && !(Mode == "elena-third-not-start" && index == 4);
            _battleWatcher.LastStartCode = retry ? 10 : 8;
            if (Mode == "selected-slot-changed") _battleWatcher.Team[0].Slot++;
            return true;
        });
    }
    private Task<bool> JumpToAsync(ushort scene, CancellationToken cancellation)
    {
        Probe.Note("jump:" + scene);
        return Probe.Call("jump", () => { if (Mode == "retry-jump-fails") return false; _battleWatcher.Scene = scene; return true; });
    }
    private Task<bool> Bn6aB6T0Ol(int slot, ushort skill, int rounds)
    {
        int index = ++presses;
        Probe.Note($"press:{slot}:{skill}:{rounds}");
        return Probe.Call("press" + index, () =>
        {
            _battleWatcher.InBattle = false;
            return Mode != "noge-fails" && !(Mode == "elena-probe-fails" && index == 1)
                && !(Mode == "elena-first-fails" && index == 2)
                && !(Mode == "elena-second-fails" && index == 3)
                && !(Mode == "elena-third-fails" && index == 4);
        });
    }
    private static int nE5aWNd1f8(BattleModel model, int slot, ushort skill)
    {
        Probe.Note($"pp:{slot}:{skill}"); Probe.Mark("pp-read");
        var form = Probe.Form;
        int read = ++form.ppReads;
        return form.Mode switch
        {
            "pp-positive" => read == 1 ? 6 : 3,
            "pp-unknown" => -1,
            "pp-fallback-positive" => read == 1 ? 6 : -1,
            "pp-fallback-zero" => read == 1 ? 2 : -1,
            _ => read == 1 ? 3 : 0
        };
    }
    private static string k4JavWNJXC(BattleWatcher battle) { Probe.Mark("start-error"); return "开战失败"; }
    private bool DftaNCwIJs(out string reason) { Probe.Mark("escape-needed"); reason = ""; return Mode != "no-escape"; }
    private Task<bool> RoutineEscapeOrSkipAsync(string name) => Probe.Call("escape", () => Mode != "escape-false");
    private Task RestoreRoutineFallbackSceneAsync(string name, BattleWatcher watcher, LoginTicket ticket, ushort scene)
    {
        Probe.Note($"restore-scene:{scene}:ticket={ticket.Id}:original={watcher == Original}:current={watcher == _battleWatcher}");
        return Probe.Call("restore-scene", () => true);
    }
    private sealed class ScheduledBattleRoutine
    {
        internal ScheduledBattleRoutine(GameForm form, BattleWatcher watcher) { Probe.Mark("recovery-ctor"); }
        internal Task Lg6HAL5lFI8() => Probe.Call("prepare", () => true);
        internal Task<string?> Nl9HA8FIvUg() => Probe.Call<string?>("recover", () => Probe.Test.Mode == "recovery-message" ? "恢复完成" : null);
    }
    internal object Snapshot() => new { Busy, Replay, starts, presses, ppReads, Original.Leases, Original.Disposals,
        Original.MyUin, Original.Room, Original.Scene, Original.InBattle, hasWatcher = _battleWatcher != null,
        sameWatcher = _battleWatcher == Original, ticket = YxwUjXNJWl.Id };
}
internal sealed class BattleWatcher
{
    internal bool InBattle;
    internal long MatchRequestAt;
    internal int LastStartCode, ActionAcks = 4, LastActionCode = 8, Room = 2, Leases, Disposals;
    internal uint MyUin = 42;
    internal ushort Scene = 123;
    internal readonly BattleModel Model = new();
    internal readonly List<TeamPet> Team = new();
    internal IReadOnlyList<TeamPet> TeamPetsSnapshot() { Probe.Mark("team-snapshot"); return Team; }
    internal IDisposable TakeRoutineBattleLease() { Probe.Mark("lease-acquire"); Leases++; return new Lease(this); }
    private sealed class Lease(BattleWatcher watcher) : IDisposable
    {
        public void Dispose() { Probe.Mark("lease-dispose"); watcher.Disposals++; }
    }
}
internal sealed class BattleModel { internal readonly List<SpiritState> MySpirits = new(); }
internal sealed class SpiritState { internal int Index, Id; internal ushort[] SkillIds = []; }
internal sealed record TeamSkill(ushort Id);
internal sealed class TeamPet { internal int Slot, Species, Key; internal TeamSkill[] Skills = []; }
internal readonly record struct OneHpPetKey(int Species, int Key)
{
    internal static OneHpPetKey Of(TeamPet pet) => new(pet.Species, pet.Key);
}
internal sealed record LoginTicket(int Id);
internal sealed record RoutineGate(bool Blocked, string Reason);
internal static class RoutineGuard
{
    internal static RoutineGate CheckTeam(IReadOnlyList<TeamPet> pets) { Probe.Mark("team-gate"); return new(Probe.Test.Mode == "team-blocked", "队伍不符"); }
}
internal static class MainObfuscationRuntime { internal static void y9vKDXS2hFZ() { } }
internal static class Program
{
    private static readonly List<object> Results = new();
    private static string[] Run(Scenario test)
    {
        Probe.Reset(test);
        var context = new UiContext();
        SynchronizationContext.SetSynchronizationContext(context);
        string? error = null;
        int suspensions = 0;
        Task task = Probe.Form.Invoke();
        var deadline = Stopwatch.StartNew();
        while (!task.IsCompleted)
        {
            if (deadline.Elapsed.TotalSeconds > 5) throw new TimeoutException(JsonSerializer.Serialize(test));
            if (Probe.Pending.TryDequeue(out var complete)) { suspensions++; complete(); }
            else if (!context.Pump()) Thread.Yield();
        }
        try { task.GetAwaiter().GetResult(); }
        catch (Exception ex) { error = ex.GetType().FullName + ":" + ex.Message; }
        if (test.At != "" && Probe.Injections == 0) throw new Exception("Injection missed: " + JsonSerializer.Serialize(test));
        if (!Probe.Pending.IsEmpty) throw new Exception("Pending operation leaked");
        if (test.At == "" && error != null) throw new Exception("Unexpected baseline failure: " + error);
        Results.Add(new { test, error, canceled = task.IsCanceled, suspensions, Probe.Injections,
            state = Probe.Form.Snapshot(), trace = Probe.Trace.ToArray() });
        SynchronizationContext.SetSynchronizationContext(null);
        return Probe.Steps.ToArray();
    }
    private static void Main(string[] args)
    {
        string[] modes = ["normal", "other-name", "ignored-id", "elena", "aodenuo", "priority", "first-spirit", "selected",
            "selected-elena", "selected-missing", "selected-duplicate", "selected-missing-skill", "selected-slot-changed", "selected-species",
            "model-missing", "no-watcher", "busy", "replay", "matching", "in-battle", "unsupported", "team-blocked",
            "intimacy-false", "target-handled", "clear-false", "theater-false", "start-fails", "retry", "retry-jump-fails", "retry-still-fails",
            "noge-fails", "elena-probe-fails", "elena-first-fails", "elena-second-fails", "elena-third-fails",
            "elena-first-not-start", "elena-second-not-start", "elena-third-not-start", "pp-positive", "pp-unknown", "pp-fallback-positive",
            "pp-fallback-zero", "no-escape", "escape-false", "recovery-message"];
        foreach (string mode in modes)
        {
            string[] steps = Run(new(mode));
            Run(new(mode, "none"));
            foreach (string stage in steps.Where(s => s.StartsWith("async:")))
                Run(new(mode, stage));
            if (mode is not ("normal" or "elena" or "retry" or "selected" or "recovery-message")) continue;
            foreach (string stage in steps)
            {
                foreach (string delay in new[] { "all", "none" })
                {
                    Run(new(mode, delay, stage, "throw"));
                    if (stage.StartsWith("async:"))
                    {
                        Run(new(mode, delay, stage, "fault"));
                        Run(new(mode, delay, stage, "cancel"));
                    }
                }
                if (!stage.StartsWith("async:")) continue;
                foreach (string change in new[] { "busy", "replay", "matching", "in-battle", "no-battle", "no-watcher", "new-watcher", "uin", "room", "ticket", "slot" })
                    Run(new(mode, "all", stage, change));
            }
        }
        Run(new("normal", "all", "async:prepare#1", "fault", "status#1"));
        Run(new("normal", "none", "async:prepare#1", "fault", "status#1"));
        File.WriteAllText(args[0], JsonSerializer.Serialize(Results, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"{Results.Count} routine observations");
    }
}

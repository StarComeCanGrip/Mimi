using System.Collections.Concurrent;
using System.ComponentModel;
using System.Text.Json;

internal sealed record Scenario(string Name, string Kind, bool Deferred, string Option = "normal",
    string Trigger = "", string Change = "", int TriggerAt = 1);

internal static class Probe
{
    internal static Scenario Case = null!;
    internal static GameForm Form = null!;
    internal static BattleWatcher Watcher = null!;
    internal static ReplayPlan Plan = null!;
    internal static readonly List<string> Events = new();
    internal static readonly Dictionary<string,int> Counts = new();
    internal static int DelayCount;
    internal static int Scans;
    internal static int Deletes;
    internal static bool Changed;
    internal static void Hit(string value)
    {
        Events.Add(value);
        Counts.TryGetValue(value,out int count);Counts[value]=++count;
        if (!Changed && Case.Trigger == value && count == Case.TriggerAt)
        {
            Changed=true;
            Change(Case.Change);
        }
    }
    internal static void Change(string change)
    {
        Events.Add("change:"+change);
        switch(change)
        {
            case "cancel": Form.RNcXlmUUJ5?.Cancel();break;
            case "live": Watcher.Emit(new Adf.Frame(new Adf.Head(720897),new byte[4]));break;
            case "short-live": Watcher.Emit(new Adf.Frame(new Adf.Head(720897),new byte[3]));break;
            case "failed-live": Watcher.Emit(new Adf.Frame(new Adf.Head(720897),new byte[]{0,0,0,1}));break;
            case "dirty": Form.MhQXeD2NTR=true;break;
            case "account": Form.Account=22;Form.MhQXeD2NTR=true;break;
            case "selected": Form.LtfX72HkKO=22;Form.MhQXeD2NTR=true;break;
            case "root": Form.hnmXilSAMu="other";break;
            case "recorder-root": BattleRecorder.RootDir="other";break;
            case "preferred": Form.R27X3MhOg3="new-choice";break;
            case "disposed": Form.IsDisposed=true;break;
            case "disposing": Form.Disposing=true;break;
            case "panel-disposed": Form.Go2XdBhWv5!.IsDisposed=true;break;
            case "replace-panel": Form.Go2XdBhWv5=new();break;
            case "replace-watcher": Form._battleWatcher=new();break;
            case "replace-host": Form._gameFlashHost=new();break;
            case "battle": Watcher.InBattle=true;break;
            case "matching": Watcher.MatchRequestAt=1;break;
            case "routine": Form.Routine=true;break;
            case "skip": Form.q1gXWu3mOI=2;break;
            case "unpause": Form.BLVXIaScrf=false;break;
            case "close-report": Form.JJNXYaF8EO?.Close();break;
            case "invalidate-file": Form.ValidFile=false;break;
            case "throw": throw new InvalidOperationException("boundary failure");
        }
    }
    internal static Exception Failure(string kind) => kind switch
    {
        "io" => new IOException("fixture io"), "access" => new UnauthorizedAccessException("fixture access"),
        "win32" => new Win32Exception(5), "cancel" => new OperationCanceledException(),
        "decode" => new CombatDecodeException("fixture decode"), _ => new InvalidOperationException("fixture other")
    };
}

internal sealed class Pump : SynchronizationContext
{
    private readonly ConcurrentQueue<(SendOrPostCallback,object?)> queue=new();
    public override void Post(SendOrPostCallback callback,object? state)=>queue.Enqueue((callback,state));
    internal void Drain(Task task)
    {
        int iterations=0;
        while(!task.IsCompleted)
        {
            if(++iterations>20000)throw new TimeoutException("Fixture continuation did not terminate");
            if(queue.TryDequeue(out var item))item.Item1(item.Item2);
            else Thread.Yield();
        }
        task.GetAwaiter().GetResult();
    }
}

internal static class Clock
{
    internal static long Ticks;
    internal static DateTime Now=>new(2026,11,30,12,0,0);
    internal static Task Delay(int milliseconds,CancellationToken ct=default)
    {
        Probe.Hit("delay:"+milliseconds);
        if(++Probe.DelayCount>5000)throw new InvalidOperationException("fixture delay limit");
        void Complete()
        {
            Ticks+=milliseconds;
            if(Probe.Case.Option!="stalled" && Probe.Watcher.Pending>0)Probe.Watcher.Pending=0;
            if(Probe.Case.Option=="late-ready")Probe.Watcher.Signal(720898);
            if(Probe.Case.Option=="late-animation")Probe.Watcher.Signal(720902);
            if(Probe.Case.Option=="late-invite" && milliseconds>=3000)InGameReplay.ReplayCompletionSignal.Current?.Accept();
        }
        if(!Probe.Case.Deferred)
        {
            Complete();return ct.IsCancellationRequested?Task.FromCanceled(ct):Task.CompletedTask;
        }
        var tcs=new TaskCompletionSource();
        SynchronizationContext.Current!.Post(_=>
        {
            Complete();if(ct.IsCancellationRequested)tcs.SetCanceled(ct);else tcs.SetResult();
        },null);
        return tcs.Task;
    }
    internal static async Task WaitAsync(Task notification,TimeSpan timeout,CancellationToken ct)
    {
        Probe.Hit("notification:"+(int)timeout.TotalMilliseconds);
        if(!notification.IsCompleted)await Delay((int)timeout.TotalMilliseconds,ct);
        if(notification.IsCompleted){await notification;return;}
        ct.ThrowIfCancellationRequested();throw new TimeoutException();
    }
}

internal static class Work
{
    internal static Task<T> Run<T>(Func<T> body)
    {
        if(!Probe.Case.Deferred)
        {
            try{return Task.FromResult(body());}catch(Exception ex){return Task.FromException<T>(ex);}
        }
        var tcs=new TaskCompletionSource<T>();
        SynchronizationContext.Current!.Post(_=>
        {
            try{tcs.SetResult(body());}catch(Exception ex){tcs.SetException(ex);}
        },null);
        return tcs.Task;
    }
}

internal static class MainObfuscationRuntime { internal static void y9vKDXS2hFZ(){} }
internal class FormClosedEventArgs:EventArgs{}
internal enum DialogResult{No,Yes}
internal enum MessageBoxButtons{YesNo}
internal sealed class CombatDecodeException(string message):Exception(message);
internal sealed class CombatResultInfo { public int Finished; }
internal sealed class DecodedResult { public CombatResultInfo? CombatResInfo; }
internal static class CombatCodec
{
    internal static DecodedResult DecodeFightResult(byte[] body)
    {
        if(body.Length==0||body[0]>=253)throw new CombatDecodeException("result");
        return new(){CombatResInfo=new(){Finished=body[0]}};
    }
}
internal static class Adf
{
    internal readonly record struct Head(uint CmdId);
    internal readonly record struct Frame(Head Head,byte[] Body);
}
internal sealed class Broadcast { public bool ShowExtras=true,ShowHits=true,ShowGuard=true; public int Generation=7; }
internal sealed class BattleSnapshot { public int Round; }
internal sealed class BattleReplay
{
    public object Catalog=null!;
    public Broadcast Broadcast=new();
    public bool InBattle;
    public BattleSnapshot? Snapshot;
    public void Feed(uint cmd,byte[] body)
    {
        Probe.Hit("feed:"+cmd);
        if(body.Length>0 && body[0]==254)throw new CombatDecodeException("fixture decode");
        if(body.Length>0 && body[0]==253)throw new InvalidOperationException("fixture feed");
        if(cmd==720897)InBattle=true;
        if(cmd==720900)
        {
            Snapshot??=new();Snapshot.Round++;
            if(body.Length>0&&body[0]==1)InBattle=false;
        }
    }
}
internal sealed class BattleRecordingPanel
{
    internal bool IsDisposed;
    internal bool Disposing;
    internal string? Label="测试账号";
    internal string? Iihy5BH5Jkl()=>"selected";
    internal string? r9ly5Zg8dpB()=>Label;
    internal void RNey50yHOK5(string text)=>Probe.Hit("panel:"+text);
    internal void dSHy5H4JlWh(List<(string,string)> files,string? selected)=>Probe.Hit("files:"+files.Count+":"+selected);
    internal void oCHyrAxTYGU(bool busy)=>Probe.Hit("delete-busy:"+busy);
    internal void k1byr1RdPhA(bool playing,bool mode)=>Probe.Hit("playing:"+playing+":"+mode);
    internal void SsTy5PiNSXd(int rounds,int total)=>Probe.Hit($"progress:{rounds}/{total}");
}
internal sealed class BattleReportForm
{
    public event EventHandler<FormClosedEventArgs>? FormClosed;
    internal BattleReportForm(Broadcast b,bool a,bool c,float font)=>Probe.Hit("report-create");
    internal void Close(){Probe.Hit("report-close");FormClosed?.Invoke(this,new());}
    internal void MIHLWpJ5Ij(object? value)=>Probe.Hit("report-position");
    internal void UA0LUSE4Ae()=>Probe.Hit("report-prepare");
    internal void QF3LtAN6wQ(GameForm form)=>Probe.Hit("report-owner");
    internal void Show(GameForm form)=>Probe.Hit("report-show");
    internal void mBLLTaYEck(BattleSnapshot snapshot)=>Probe.Hit("snapshot:"+snapshot.Round);
}
internal static class ClientThemeManager { internal static void j9Ey0EZQ9HN(BattleReportForm report)=>Probe.Hit("report-theme"); }
internal sealed class Config { public int CombatModeData;public float BroadcastFontPt=12;public bool ReplayOnly;public decimal SpeedFactor=2; }
internal static class ApplicationStartup { internal static Config Config=new();internal static Config GetConfig()=>Config; }
internal sealed class FlashPlaybackResourceSession { public bool Ready=true;internal bool ROGgHmRlpN6()=>Ready; }
internal readonly record struct NativeNavigationHealth(bool World,bool Battle);
internal sealed class FlashActiveXHost
{
    internal NativeNavigationHealth? eR046edm8w()=>Probe.Case.Option switch
    {"no-health"=>null,"still-in-battle"=>new(true,true),_=>new(true,false)};
    internal bool? W1448ZK02E(bool? battle){Probe.Hit("flash-battle:"+battle);return Probe.Case.Option=="flash-unknown"?null:false;}
}
internal sealed class BattleWatcher
{
    private Action<Adf.Frame>? frames;
    private Action<uint>? client;
    private Action<uint,byte[]>? clientBody;
    internal int FrameHandlers=>frames?.GetInvocationList().Length??0;
    internal int ClientHandlers=>client?.GetInvocationList().Length??0;
    internal int BodyHandlers=>clientBody?.GetInvocationList().Length??0;
    public event Action<Adf.Frame> FrameIn{add{frames+=value;Probe.Hit("frame-add");}remove{frames-=value;Probe.Hit("frame-remove");}}
    public event Action<uint> ReplayClientFrame{add{client+=value;Probe.Hit("client-add");}remove{client-=value;Probe.Hit("client-remove");}}
    public event Action<uint,byte[]> ReplayClientFrameBody{add{clientBody+=value;Probe.Hit("body-add");}remove{clientBody-=value;Probe.Hit("body-remove");}}
    internal void Emit(Adf.Frame frame)=>frames?.Invoke(frame);
    internal void Signal(uint command)=>client?.Invoke(command);
    public bool InBattle,ReplayInGameReady,RecordFrames=true,ReplayActive;
    public long MatchRequestAt,BattleEndedAt=123;
    public object Catalog=new();public Broadcast Broadcast=new();public BattleSnapshot Model=new();
    public ushort Scene=144;public byte[]? SelfRoleRecord=new byte[4];
    public int Pending;public int ReplayPending=>Pending;public int ReplayPings=>Probe.Case.Option=="ping"?0:2;
    public bool ReplayPing(){Probe.Hit("ping");return Probe.Case.Option!="ping";}
    public bool AUYymetvZ6l(){Probe.Hit("begin-replay");return ReplayActive=Probe.Case.Option!="begin-reject";}
    public bool TryJumpNow(ushort scene,bool keepCurrentScene,ushort mode)
    {Probe.Hit("jump:"+scene);if(Probe.Case.Option=="jump-failed")return false;if(Probe.Case.Option!="jump-pending")Scene=scene;return true;}
    public bool Vtjymijj1bM(ushort scene,int generation){Probe.Hit("return-scene:"+scene);return true;}
    public int ReplayEnqueue(uint cmd,byte[] body,uint sequence)
    {
        Probe.Hit("enqueue:"+cmd);
        if(Probe.Case.Option=="enqueue-reject")return -1;
        if(Probe.Case.Option=="invite-error" && cmd==721155)throw new IOException("invite failure");
        Pending=Probe.Case.Option is "pending" or "stalled" or "ping"?1:0;
        if(cmd==720897 && Probe.Case.Option!="ready-timeout" && Probe.Case.Option!="late-ready")Signal(720898);
        if(cmd==720900)
        {
            Model.Round++;
            if(Probe.Case.Option!="animation-timeout"&&Probe.Case.Option!="late-animation")Signal(720902);
        }
        if(cmd==721155 && Probe.Case.Option!="no-invite" && Probe.Case.Option!="late-invite")
            clientBody?.Invoke(720897,new byte[4]);
        return Broadcast.Generation;
    }
    public void ForceEndBattle(string reason,int generation){Probe.Hit("end-battle:"+reason+":"+generation);InBattle=false;}
}
internal sealed class ReplayPlan
{
    internal readonly record struct Step(int At,uint Cmd,byte[] Body);
    internal List<Step> Steps=new();
    internal static ReplayPlan Load(string file)
    {Probe.Hit("load:"+file);if(Probe.Case.Option=="load-error")throw new IOException("load");return Probe.Plan;}
    internal int FirstStart()=>Steps.FindIndex(step=>step.Cmd==720897);
    internal static (ReplayPlan Plan, int Start) LoadFirstBattle(string file)
    {
        var plan = Load(file);
        return (plan, plan.FirstStart());
    }
    internal ReplayPlan WithPerspective(int start, bool mirror) =>
        mirror ? ReplayPerspectiveTransformer.vF9yTB4Cenb(this, start) : this;
    internal ReplayPlan NuoyTmkCNuN(int start){Probe.Hit("slice:"+start);return new(){Steps=Steps.Skip(start).ToList()};}
    internal int DelayBefore(int position)=>Probe.Case.Option=="delays"?250:0;
    internal int sRryTthl6Wp(Step? last){Probe.Hit("resume-index");return last.HasValue?Steps.FindIndex(s=>s.Equals(last.Value))+1:0;}
    internal int NextRound(int start)=>Steps.FindIndex(start,step=>step.Cmd==720900);
    internal static bool IsFinish(Step step,Func<byte[],bool> predicate)=>step.Cmd==720900&&predicate(step.Body);
}
internal static class ReplayPerspectiveTransformer
{
    internal static ReplayPlan vF9yTB4Cenb(ReplayPlan plan,int start)
    {Probe.Hit("mirror");if(Probe.Case.Option=="mirror-error")throw new CombatDecodeException("mirror");return plan;}
}
internal static class ReplayDisplayModeTransformer
{
    internal static ReplayPlan buJyTQdORgC(ReplayPlan plan,int start,int mode)
    {Probe.Hit("display");if(Probe.Case.Option=="display-error")throw new CombatDecodeException("display");return plan;}
}
internal static class InGameReplay
{
    internal enum ReplayWaitOutcome{}
    internal sealed class ReplayCompletionSignal
    {
        internal static ReplayCompletionSignal? Current;
        private readonly TaskCompletionSource<ReplayWaitOutcome> opening=new();
        private readonly TaskCompletionSource ready=new();
        internal ReplayCompletionSignal()=>Current=this;
        internal Task<ReplayWaitOutcome> syy0ZXO4cj3()=>opening.Task;
        internal Task jpq0ZQNtFNS()=>ready.Task;
        internal void FuL0ZCIS0Ok()=>Probe.Hit("invite-arm");
        internal void Accept(){opening.TrySetResult((ReplayWaitOutcome)(Probe.Case.Option=="decline"?2:Probe.Case.Option=="accept"?1:0));if(Probe.Case.Option!="accept")ready.TrySetResult();}
        internal void fqv0ZhiU35j(uint command,byte[] body)=>Accept();
    }
    internal sealed class ReplayRoundCounter
    {
        private readonly HashSet<uint> seen=new();
        internal void Ejn0UyX2MXe(uint command){Probe.Hit("reset-command:"+command);seen.Remove(command);}
        internal bool FCH0Ugf60Mw(uint command)=>seen.Remove(command);
        internal void kma0UbcnBWi(uint command)=>seen.Add(command);
    }
    internal sealed record Group(uint WaitFor,List<ReplayPlan.Step> Frames);
    internal static List<List<ReplayPlan.Step>> Segments(ReplayPlan plan,int start)=>new(){plan.Steps.Skip(start).ToList()};
    internal static List<Group> Script(ReplayPlan plan,int start)
    {Probe.Hit("script");return plan.Steps.Skip(start).Select(step=>new Group(step.Cmd==720898?720898u:step.Cmd==720897?720897u:0u,new(){step})).ToList();}
    internal static bool yrFyse2dNTt(ReplayPlan.Step step)=>step.Body.Length>0&&step.Body[0]!=254;
    internal static byte[] NpcRoleBody(byte[]? record)=>new byte[4];
    internal static byte[] InviteBody(uint account,int type)=>new byte[4];
    internal static byte[] NpcLeaveBody()=>new byte[4];
    internal static ReplayPlan.Step jjEys4TK3oL()=>new(0,721156,new byte[4]);
    internal static byte[]? YtXysFBl2R5(byte[] body,int round)=>Probe.Case.Option=="no-stop-body"?null:new byte[]{1};
}
internal sealed record ReplayAccount(uint Id);
internal static class RecordingStorage { internal static bool SameFolder(string a,string b)=>StringComparer.OrdinalIgnoreCase.Equals(a,b); }
internal static class BattleRecorder { internal static string RootDir="root";internal static string? CurrentPath; }
internal static class ReplayAccountStorage
{
    internal static int DeleteMany(string root, uint account, IEnumerable<string> paths, Func<string?> activeFile)
    {
        int removed = 0;
        foreach (string path in paths)
        {
            try
            {
                if (rSFyT7n5HaZ(root, account, path, activeFile(), Clock.Now)) removed++;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or Win32Exception)
            {
                continue;
            }
        }
        return removed;
    }
    internal static bool rSFyT7n5HaZ(string root,uint account,string file,string? active,DateTime now)
    {
        Probe.Hit($"delete:{root}:{account}:{file}:{active}");Probe.Deletes++;
        if(Probe.Case.Option.StartsWith("failure-")&&Probe.Deletes==2)throw Probe.Failure(Probe.Case.Option[8..]);
        return file!=active && file!="skip";
    }
}
internal static class ChoiceDialogForm
{
    internal static DialogResult aPBFsgHXZV(GameForm form,bool theme,string text,string title,MessageBoxButtons buttons)
    {Probe.Hit("confirm:"+text);Probe.Hit("confirm");return Probe.Case.Option=="no"?DialogResult.No:DialogResult.Yes;}
}

internal partial class GameForm
{
    internal bool IsDisposed,Disposing,xi0X4IlHg5,MhQXeD2NTR,MwcUZEOeLN,SnapshotMode;
    internal uint Account=11,LtfX72HkKO=11,PGwXFJKCti=11;
    internal string? R27X3MhOg3;
    internal string hnmXilSAMu="root";
    internal string[] N1nXnHd2Ms={"a","skip","c"};
    internal BattleRecordingPanel? Go2XdBhWv5=new();
    internal BattleWatcher? _battleWatcher;
    internal FlashActiveXHost _gameFlashHost=new();
    internal FlashPlaybackResourceSession? _playbackResources=new();
    internal CancellationTokenSource? RNcXlmUUJ5;
    internal BattleReportForm? JJNXYaF8EO;
    internal bool BLVXIaScrf,XtQXvddpQB,fnbmRB1gFY,Routine,Busy;
    internal bool ValidFile=true,HostAvailable=true;
    internal int q1gXWu3mOI,u9wXqR43Iv,AvIRCn5JeZ,Hx3t5IR9G1;
    internal decimal TU0mqVXT13=1.5m;
    internal long cZKtJahxHJ;
    internal object? n8MUvkLxHJ;
    internal uint CuvlOKXAfr()=>Account;
    internal void DefWBE18pU(uint account)=>Probe.Hit("ensure-account:"+account);
    internal void fT1WUqdmyx()=>Probe.Hit("refresh-folder");
    internal void LFhWwhjmj9(BattleRecordingPanel panel,ReplayAccount[] accounts,uint current,uint selected)=>Probe.Hit($"accounts:{current}:{selected}:{accounts.Length}");
    internal void jWcWWYZS8Q(uint account)=>Probe.Hit("record-account:"+account);
    internal void PYmWZ60ii4(uint account){Probe.Hit("select-current:"+account);LtfX72HkKO=account;MhQXeD2NTR=true;}
    internal static (ReplayAccount[],List<(string,string)>,string[]) ws6Whq2Qsg(string root,uint current,uint selected,string? preferred)
    {
        Probe.Hit($"scan:{root}:{current}:{selected}:{preferred}");Probe.Hit("scan");Probe.Scans++;
        if(Probe.Case.Option.StartsWith("failure-")&&Probe.Scans==1)throw Probe.Failure(Probe.Case.Option[8..]);
        return (Probe.Case.Option=="missing-account"?new[]{new ReplayAccount(current)}:new[]{new ReplayAccount(current),new ReplayAccount(selected)},new(){("recording","path")},new[]{"path"});
    }
    internal bool C6SUb93R86()=>Busy;
    internal bool hoHWtNoW6L(string file){Probe.Hit("validate:"+file);return ValidFile;}
    internal bool rN8ZeMInl1()=>false;
    internal void wAhWv8N531()=>Probe.Hit("request-refresh");
    internal void SetStatus(string text)=>Probe.Hit("status:"+text);
    internal bool L5KZPaGmrI()=>Routine;
    internal bool HpiUMc0B8j()=>HostAvailable;
    internal void Hysqqyyf9H()=>Probe.Hit("update-ui");
    internal void SetSpeed(decimal value)=>Probe.Hit("speed:"+value);
    internal static void cl5atN1WIo(string text)
    {
        int stack=text.IndexOf("\n   at ",StringComparison.Ordinal);
        Probe.Hit("log:"+(stack<0?text:text[..stack]).TrimEnd('\r'));
    }
    internal static bool R3DjWNeXsH(byte[] body)=>body.Length>0&&body[0]==1;

    internal Task Run(Scenario scenario)
    {
        switch(scenario.Kind)
        {
            case "refresh":return P1oWCxvn3k(Go2XdBhWv5!);
            case "remove":return IoXWksqoTj(scenario.Option=="selected-file"?"a":null);
            case "dispatch":RNcXlmUUJ5=null;return vDJWRw3t7x("fixture.jsonl",scenario.Option.Contains("mirror"));
            case "broadcast":return WT9WQYQTRo("fixture.jsonl",Probe.Watcher,Probe.Plan,scenario.Option=="mirror",scenario.Option=="resume"?33:0,RNcXlmUUJ5!.Token);
            case "ingame":return hEsWN7R2D5("fixture.jsonl",Probe.Watcher,Probe.Plan,0,scenario.Option=="mirror",RNcXlmUUJ5!.Token);
            case "helper":
                var state=new InGameReplaySession{Owner=this,Watcher=Probe.Watcher,Host=_gameFlashHost,Cancellation=RNcXlmUUJ5!.Token,RoundCounter=new(),File="fixture.jsonl",TotalRounds=3};
                Probe.Watcher.ReplayActive=true;
                if(scenario.Option=="wait-timeout")return state.WaitForClientCommandAsync(720898,120);
                if(scenario.Option=="wait-zero")return state.WaitForClientCommandAsync(720898,0);
                if(scenario.Option=="notification-timeout")return state.WaitForNotificationAsync(new TaskCompletionSource().Task,120);
                if(scenario.Option=="notification-fault")return state.WaitForNotificationAsync(Task.FromException(new IOException("notification")),120);
                if(scenario.Option=="animation") {state.AwaitingAnimation=true;return state.WaitForRoundAnimationAsync();}
                if(scenario.Option=="exit-health"){Probe.Hit("exited:"+state.HasExitedBattle());return Task.CompletedTask;}
                return state.DeliverFramesAsync(Probe.Plan.Steps,scenario.Option=="local-stop");
            default:throw new InvalidOperationException(scenario.Kind);
        }
    }
}

internal static class Program
{
    private static IEnumerable<Scenario> Cases()
    {
        foreach(bool deferred in new[]{false,true})
        {
            foreach(string option in new[]{"normal","other-account","missing-account","failure-io","failure-access","failure-win32","failure-other","snapshot","recording"})
            {
                yield return new($"refresh-{option}-{deferred}","refresh",deferred,option);
                foreach(string change in new[]{"dirty","account","selected","root","preferred","disposed","disposing","panel-disposed","replace-panel"})
                    yield return new($"refresh-{option}-{change}-{deferred}","refresh",deferred,option,"scan",change);
            }
            foreach(string option in new[]{"normal","selected-file","no","empty","no-panel","no-label","zero-account","zero-selected","busy","active","failure-io","failure-access","failure-win32","failure-other","failure-cancel"})
            {
                yield return new($"remove-{option}-{deferred}","remove",deferred,option);
                foreach(string change in new[]{"account","selected","root","recorder-root","disposed","panel-disposed","invalidate-file"})
                    yield return new($"remove-{option}-{change}-{deferred}","remove",deferred,option,"confirm",change);
            }
            foreach(string option in new[]{"normal","no-watcher","battle","matching","routine","load-error","no-start","mirror","mirror-error","display-error","ingame"})
                yield return new($"dispatch-{option}-{deferred}","dispatch",deferred,option);
            foreach(string change in new[]{"replace-watcher","battle","matching","routine"})
                yield return new($"dispatch-during-transform-{change}-{deferred}","dispatch",deferred,"normal","display",change);
            foreach(string option in new[]{"normal","mirror","resume","missing-finish","bad-result","bad-start","feed-error","delays","empty","pre-cancel","disposed","battle"})
            {
                yield return new($"broadcast-{option}-{deferred}","broadcast",deferred,option);
                foreach(string change in new[]{"cancel","live","short-live","failed-live","replace-watcher","disposed","close-report","skip"})
                    yield return new($"broadcast-{option}-{change}-{deferred}","broadcast",deferred,option,"feed:720900",change);
            }
            yield return new($"broadcast-pause-{deferred}","broadcast",deferred,"paused","delay:100","unpause");
            foreach(string option in new[]{"normal","mirror","begin-reject","pre-cancel","pending","stalled","ping","enqueue-reject","ready-timeout","late-ready","animation-timeout","late-animation","decline","accept","no-invite","late-invite","invite-error","jump","jump-pending","jump-failed","missing-finish","bad-result","still-in-battle","no-health","replay-only","no-stop-body"})
            {
                yield return new($"ingame-{option}-{deferred}","ingame",deferred,option);
                foreach(string change in new[]{"cancel","live","replace-watcher","replace-host","disposed","skip"})
                    yield return new($"ingame-{option}-{change}-{deferred}","ingame",deferred,option,"enqueue:720900",change);
            }
            foreach(string option in new[]{"normal","local-stop","wait-timeout","wait-zero","notification-timeout","notification-fault","animation","exit-health"})
                yield return new($"helper-{option}-{deferred}","helper",deferred,option);
        }
    }
    private static void Main(string[] args)
    {
        var results=new List<object>();
        foreach(var scenario in Cases())
        {
            Probe.Case=scenario;Probe.Events.Clear();Probe.Counts.Clear();Probe.Changed=false;
            Probe.Scans=Probe.Deletes=Probe.DelayCount=0;Clock.Ticks=0;
            BattleRecorder.RootDir="root";BattleRecorder.CurrentPath=scenario.Option=="active"?"a":null;
            ApplicationStartup.Config=new(){ReplayOnly=scenario.Option=="replay-only"};
            var form=new GameForm();var watcher=new BattleWatcher();
            Probe.Form=form;Probe.Watcher=watcher;form._battleWatcher=watcher;
            form.RNcXlmUUJ5=new();InGameReplay.ReplayCompletionSignal.Current=null;
            if(scenario.Option=="other-account"||scenario.Option=="missing-account")form.LtfX72HkKO=22;
            if(scenario.Option=="snapshot")form.SnapshotMode=true;
            if(scenario.Option=="recording")form.MwcUZEOeLN=true;
            if(scenario.Option=="empty")form.N1nXnHd2Ms=Array.Empty<string>();
            if(scenario.Option=="no-panel")form.Go2XdBhWv5=null;
            if(scenario.Option=="no-label")form.Go2XdBhWv5!.Label=null;
            if(scenario.Option=="zero-account")form.PGwXFJKCti=0;
            if(scenario.Option=="zero-selected")form.LtfX72HkKO=0;
            if(scenario.Option=="busy")form.Busy=true;
            if(scenario.Option=="no-watcher")form._battleWatcher=null;
            if(scenario.Option=="battle")watcher.InBattle=true;
            if(scenario.Option=="matching")watcher.MatchRequestAt=1;
            if(scenario.Option=="routine")form.Routine=true;
            if(scenario.Option=="ingame")watcher.ReplayInGameReady=true;
            if(scenario.Option=="pre-cancel")form.RNcXlmUUJ5.Cancel();
            if(scenario.Option=="disposed")form.IsDisposed=true;
            if(scenario.Option=="paused")form.BLVXIaScrf=true;
            if(scenario.Option.StartsWith("jump"))watcher.Scene=1;
            var steps=new List<ReplayPlan.Step>{new(0,720897,new byte[4]),new(0,720898,new byte[4]),new(0,720899,new byte[4]),new(0,720900,new byte[]{0}),new(0,720900,new byte[]{1})};
            if(scenario.Kind=="broadcast"&&scenario.Option=="resume")steps.InsertRange(3,Enumerable.Range(0,36).Select(_=>new ReplayPlan.Step(0,720899,new byte[4])));
            if(scenario.Option=="empty")steps.Clear();
            if(scenario.Option=="no-start")steps.RemoveAt(0);
            if(scenario.Option=="missing-finish")steps[^1]=new(0,720900,new byte[]{0});
            if(scenario.Option=="bad-result")steps[3]=new(0,720900,new byte[]{254});
            if(scenario.Option=="bad-start")steps[0]=new(0,720897,new byte[]{254});
            if(scenario.Option=="feed-error")steps[3]=new(0,720900,new byte[]{253});
            Probe.Plan=new(){Steps=steps};
            var pump=new Pump();SynchronizationContext.SetSynchronizationContext(pump);
            string? error=null;bool? returnValue=null;
            try{var task=form.Run(scenario);pump.Drain(task);if(task is Task<bool> valueTask)returnValue=valueTask.Result;}catch(Exception ex){error=ex.GetType().Name+":"+ex.Message;}
            var after=new {watcher.FrameHandlers,watcher.ClientHandlers,watcher.BodyHandlers,watcher.RecordFrames,watcher.ReplayActive,
                refreshRunning=form.xi0X4IlHg5,refreshPending=form.MhQXeD2NTR,selectedAccount=form.LtfX72HkKO,filePaths=form.N1nXnHd2Ms,preferredFile=form.R27X3MhOg3,
                form.AvIRCn5JeZ,fastForward=form.XtQXvddpQB,pendingSkip=form.q1gXWu3mOI,targetRound=form.u9wXqR43Iv,Probe.Scans,Probe.Deletes};
            using var laterSession=new CancellationTokenSource();form.RNcXlmUUJ5=laterSession;
            try{watcher.Emit(new Adf.Frame(new Adf.Head(720897),new byte[4]));}catch(Exception ex){error+=";late:"+ex.GetType().Name;}
            results.Add(new {scenario.Name,error,returnValue,after,laterSessionCancelled=laterSession.IsCancellationRequested,events=Probe.Events.ToArray()});
            SynchronizationContext.SetSynchronizationContext(null);
        }
        File.WriteAllText(args[0],JsonSerializer.Serialize(new {scenarios=results.Count,results},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"Recorded {results.Count} replay boundary scenarios.");
    }
}

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;

internal static class Program
{
    private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static Assembly app = null!;
    private static readonly List<object> observations = new();
    private static Type FormType => app.GetType("MxClient.UI.GameForm", true)!;
    private static object Create(Type type) => Activator.CreateInstance(type, true)!;
    private static Type Nested(string current, string previous) => FormType.GetNestedType(current, All) ?? FormType.GetNestedType(previous, All)!;
    private static FieldInfo Field(object target, string current, string previous) => target.GetType().GetField(current, All) ?? target.GetType().GetField(previous, All)!;
    private static void Set(object target,string current,string previous,object? value)=>Field(target,current,previous).SetValue(target,value);
    private static object? Call(object target,string current,string previous,params object?[] args)
    {
        try{return (target.GetType().GetMethod(current,All)??target.GetType().GetMethod(previous,All))!.Invoke(target,args);}
        catch(TargetInvocationException ex){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex.InnerException!).Throw();throw;}
    }
    private static void Check(string name,object? actual,object? expected)
    {
        if(!Equals(actual,expected))throw new InvalidOperationException($"{name}: expected {expected}, received {actual}");
        observations.Add(new{name,value=actual});
    }

    private static void CheckCanceledQueries()
    {
        var cancellation = new CancellationToken(canceled: true);
        var root = Path.Combine(Path.GetTempPath(), "Mimi-Canceled-" + Guid.NewGuid().ToString("N"));
        var missing = Path.Combine(root, "unreadable.jsonl");
        Type ReplayType(string name) => app.GetType("MxClient.Core.Replay." + name, true)!;

        void ExpectCancellation(string type, string method, params object?[] arguments)
        {
            try
            {
                ReplayType(type).GetMethod(method, All)!.Invoke(null, arguments);
                throw new InvalidOperationException(type + "." + method + " did not honor cancellation");
            }
            catch (TargetInvocationException error) when (error.InnerException is OperationCanceledException canceled)
            {
                Check(type + "." + method, canceled.CancellationToken == cancellation, true);
            }
        }

        ExpectCancellation("ReplayFeed", "LoadFile", missing, cancellation);
        ExpectCancellation("ReplayPlan", "LoadFile", missing, cancellation);
        ExpectCancellation("Recovered.ReplayAccountStorage", "MigrateForQuery", root, 11u, null, DateTime.Today, cancellation);
        var query = Enum.Parse(ReplayType("BattleHistoryQuery"), "LadderResults");
        ExpectCancellation("RecordedBattleHistory", "ReadFromDirectory", query, 11u, 11u, null, cancellation, root, null, DateTime.Today);
        Check("Canceled scan did not create the replay directory", Directory.Exists(root), false);
    }

    [STAThread]
    private static void Main(string[] args)
    {
        bool deleteManyOnly = args.Length == 2 && args[0] == "--delete-many";
        string output=Path.GetFullPath(args[deleteManyOnly || args[0] == "--cancellation" ? 1 : 0]);
        AssemblyLoadContext.Default.Resolving+=(_,name)=>
        {
            string file=Path.Combine(output,name.Name+".dll");
            return File.Exists(file)?AssemblyLoadContext.Default.LoadFromAssemblyPath(file):null;
        };
        app=Assembly.LoadFrom(Path.Combine(output,"Mimi.dll"));
        if (deleteManyOnly)
        {
            CheckBatchDeletion();
            Console.WriteLine($"Passed {observations.Count} DeleteMany checks.");
            return;
        }
        if (args[0] == "--cancellation")
        {
            CheckCanceledQueries();
            Console.WriteLine($"Passed {observations.Count} replay cancellation checks.");
            return;
        }
        string root=Path.Combine(Path.GetTempPath(),"Mimi-ReplayChecks-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            CheckStorage(root);
            CheckNotifications();
            CheckFrameHandlers();
            File.WriteAllText(args[1],JsonSerializer.Serialize(new{checks=observations.Count,observations},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine($"Passed {observations.Count} actual-assembly replay checks.");
        }
        finally
        {
            // Only the unique temporary tree created above is removed.
            foreach(string file in Directory.EnumerateFiles(root,"*",SearchOption.AllDirectories))File.SetAttributes(file,FileAttributes.Normal);
            Directory.Delete(root,true);
        }
    }

    private static void CheckBatchDeletion()
    {
        var storage = app.GetType("MxClient.Core.Replay.Recovered.ReplayAccountStorage", true)!;
        var method = storage.GetMethod("DeleteMany", All, null,
            [typeof(string), typeof(uint), typeof(IEnumerable<string>), typeof(Func<string?>)], null)
            ?? throw new MissingMethodException(storage.FullName, "DeleteMany");
        var deleteMany = method.CreateDelegate<Func<string, uint, IEnumerable<string>, Func<string?>, int>>();

        string temporary = Directory.CreateTempSubdirectory("Mimi-DeleteMany-").FullName;
        string root = Path.Combine(temporary, "library");
        try
        {
            const string content = "{\"fixture\":true}\n";
            string Make(string relative)
            {
                string path = Path.GetFullPath(Path.Combine(temporary, relative));
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, content);
                File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddMinutes(-10));
                return path;
            }

            string owned = Make("library/accounts/11/20261130/owned.jsonl");
            string imported = Make("library/accounts/11/imported/copied.JSONL");
            string foreign = Make("library/accounts/22/20261130/foreign.jsonl");
            string outside = Make("library-outside/20261130/outside.jsonl");
            string wrongExtension = Make("library/accounts/11/20261130/notes.txt");
            string unidentifiedLegacy = Make("library/20261130/unknown.jsonl");
            string locked = Make("library/accounts/11/20261130/locked.jsonl");
            string firstActive = Make("library/accounts/11/20261130/active-1.jsonl");
            string secondActive = Make("library/accounts/11/20261130/active-2.jsonl");
            string missing = Path.Combine(Path.GetDirectoryName(owned)!, "missing.jsonl");
            string[] paths =
                [firstActive, secondActive, locked, missing, foreign, outside, wrongExtension, unidentifiedLegacy, owned, owned, imported];

            Check("empty-batch", deleteMany(root, 11u, [], () => throw new InvalidOperationException("Empty batch queried active path.")), 0);
            Check("zero-account", deleteMany(root, 0u, [owned], () => null), 0);
            Check("zero-account-preserved", File.ReadAllText(owned), content);

            int activeQueries = 0;
            int removed;
            using (File.Open(locked, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                removed = deleteMany(root, 11u, paths, () => (++activeQueries) switch
                {
                    1 => firstActive.Replace(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                    _ => Path.Combine(Path.GetDirectoryName(secondActive)!, ".", Path.GetFileName(secondActive))
                });
            }

            Check("active-path-queries", activeQueries, paths.Length);
            foreach (string path in new[] { firstActive, secondActive, locked, foreign, outside, wrongExtension, unidentifiedLegacy })
                Check(Path.GetFileName(path) + ":preserved", File.Exists(path) ? File.ReadAllText(path) : null, content);
            Check("owned-deleted", File.Exists(owned), false);
            Check("imported-deleted", File.Exists(imported), false);
            Check("missing-still-absent", File.Exists(missing), false);
            Check("mixed-batch-removed", removed, 2);
        }
        finally
        {
            Directory.Delete(temporary, recursive: true);
        }
    }

    private static void CheckStorage(string root)
    {
        var sessionType=Nested("ReplayRemovalSession","CallbackScope1044_0");
        foreach(string mode in new[]{"owned","imported","foreign","outside","extension","missing","locked","mixed","zero"})
        {
            string folder=Path.Combine(root,mode);
            string Make(string relative)
            {
                string path=Path.Combine(folder,relative);Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path,"{\"fixture\":true}\n");File.SetLastWriteTime(path,DateTime.Now.AddMinutes(-10));return path;
            }
            string owned=Make("accounts/11/20261130/owned.jsonl");
            string imported=Make("accounts/11/imported/copied.jsonl");
            string foreign=Make("accounts/22/20261130/foreign.jsonl");
            string outside=Make("outside.jsonl");
            string extension=Make("accounts/11/20261130/notes.txt");
            string missing=Path.Combine(folder,"accounts/11/20261130/missing.jsonl");
            string[] paths=mode switch
            {
                "owned" or "locked" or "zero"=>[owned],"imported"=>[imported],"foreign"=>[foreign],
                "outside"=>[outside],"extension"=>[extension],"missing"=>[missing],_=>[owned,foreign,outside,missing,extension,imported]
            };
            var session=Create(sessionType);
            Set(session,"Root","eML0HKjYev9",folder);Set(session,"SelectedAccount","TF40Hu4QgiO",mode=="zero"?0u:11u);
            Set(session,"Paths","AEV0HPH89lH",paths);
            using var locked=mode=="locked"?new FileStream(owned,FileMode.Open,FileAccess.Read,FileShare.None):null;
            int removed=(int)Call(session,"DeleteFiles","LJC0Hgqu8Z4")!;
            int expected=mode is "owned" or "imported"?1:mode=="mixed"?2:0;
            Check(mode+":removed",removed,expected);
            Check(mode+":foreign-preserved",File.Exists(foreign),true);
            Check(mode+":outside-preserved",File.Exists(outside),true);
            Check(mode+":notes-preserved",File.Exists(extension),true);
            Check(mode+":owned-exists",File.Exists(owned),mode!="owned"&&mode!="mixed");
            Check(mode+":imported-exists",File.Exists(imported),mode!="imported"&&mode!="mixed");
        }
        var storage=app.GetType("MxClient.Core.Replay.Recovered.ReplayAccountStorage",true)!;
        string active=Path.Combine(root,"active","accounts","11","20261130","current.jsonl");
        Directory.CreateDirectory(Path.GetDirectoryName(active)!);File.WriteAllText(active,"{}");
        Check("active-recording-not-deleted",(storage.GetMethod("TryDelete",All)??storage.GetMethod("rSFyT7n5HaZ",All))!.Invoke(null,[Path.Combine(root,"active"),11u,active,active,DateTime.Now]),false);
        Check("active-recording-exists",File.Exists(active),true);
    }

    private static void CheckNotifications()
    {
        var sessionType=Nested("InGameReplaySession","CallbackScope1041_0");
        foreach(string mode in new[]{"complete","deferred","timeout","io","task-cancel","token-cancel","complete-token-cancel"})
        {
            using var cancellation=new CancellationTokenSource();
            if(mode.Contains("token-cancel"))cancellation.Cancel();
            var session=Create(sessionType);Set(session,"Cancellation","iw10g9AYVAP",cancellation.Token);
            Task notification=mode switch
            {
                "complete" or "complete-token-cancel"=>Task.CompletedTask,
                "deferred"=>Task.Delay(10),"io"=>Task.FromException(new IOException("fixture")),
                "task-cancel"=>Task.FromCanceled(new CancellationToken(true)),_=>new TaskCompletionSource().Task
            };
            object outcome;
            try{outcome=((Task<bool>)Call(session,"WaitForNotificationAsync","XJN0gm7QdTX",notification,mode=="timeout"?0:1000)!).GetAwaiter().GetResult();}
            catch(OperationCanceledException){outcome="cancelled";}
            catch(IOException){outcome="io";}
            Check("notification:"+mode,outcome,mode switch{"timeout"=>false,"io"=>"io","task-cancel" or "token-cancel"=>"cancelled",_=>true});
        }
        var waiting=Create(sessionType);
        Check("command-zero-timeout",((Task<bool>)Call(waiting,"WaitForClientCommandAsync","cc80gUucdkx",720898u,0)!).GetAwaiter().GetResult(),false);
        ((Task)Call(waiting,"WaitForRoundAnimationAsync","o0T0gtEP3We")!).GetAwaiter().GetResult();
        Check("no-animation-await-is-noop",Field(waiting,"AwaitingAnimation","q3a0g2Hj2Sq").GetValue(waiting),false);
    }

    private static void CheckFrameHandlers()
    {
        Type watcherType=app.GetType("MxClient.Core.Sniff.BattleWatcher",true)!;
        var frameEvent=watcherType.GetEvent("FrameIn",All)!;
        var backing=watcherType.GetField("dKlyhSvAdX2",All)!;
        foreach(bool ingame in new[]{false,true})
        {
            var state=Create(ingame?Nested("InGameReplaySession","CallbackScope1041_0"):Nested("BroadcastReplaySession","CallbackScope1040_0"));
            var watcher=RuntimeHelpers.GetUninitializedObject(watcherType);GC.SuppressFinalize(watcher);
            string previous=ingame?"WMV0gWMPYH8":"p0M0gYsOpen";
            var method=state.GetType().GetMethod("OnLiveFrame",All)??state.GetType().GetMethod(previous,All)!;
            var first=Delegate.CreateDelegate(frameEvent.EventHandlerType!,state,method);
            var second=Delegate.CreateDelegate(frameEvent.EventHandlerType!,state,method);
            frameEvent.AddEventHandler(watcher,first);
            Check(ingame+":handler-added",((Delegate?)backing.GetValue(watcher))?.GetInvocationList().Length??0,1);
            frameEvent.RemoveEventHandler(watcher,second);
            Check(ingame+":handler-removed",backing.GetValue(watcher),null);
            if(ingame)continue;
            var owner=RuntimeHelpers.GetUninitializedObject(FormType);GC.SuppressFinalize(owner);
            Set(state,"Owner","DEa0giGHt0k",owner);
            Type headType=app.GetType("MxClient.Core.Adf+Head",true)!;
            Type frameType=app.GetType("MxClient.Core.Adf+Frame",true)!;
            foreach(string mode in new[]{"short","failed","other","real"})
            {
                using var cancellation=new CancellationTokenSource();Set(owner,"_replayCancellation","RNcXlmUUJ5",cancellation);
                object head=Activator.CreateInstance(headType,[(ushort)0,mode=="other"?1u:720897u,0u,0u,(short)0,(ushort)0])!;
                byte[] body=mode=="short"?new byte[3]:mode=="failed"?new byte[]{0,0,0,1}:new byte[4];
                object frame=Activator.CreateInstance(frameType,[head,body])!;
                method.Invoke(state,[frame]);
                Check("live-frame:"+mode,cancellation.IsCancellationRequested,mode=="real");
            }
        }
    }
}

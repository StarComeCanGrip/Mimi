using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

internal static class MatchRetryChecks
{
    internal static int Run(Assembly assembly, string reportPath)
    {
        const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
        var checks = new List<object>();
        int failures = 0;
        void Check(bool passed, string name)
        {
            checks.Add(new { name, passed });
            if (!passed) failures++;
        }
        Type Type(string name) => assembly.GetType("MxClient." + name, true)!;
        object? Get(object target, string name) => target.GetType().GetProperty(name, all)!.GetValue(target);
        void Set(object target, string name, object value) => target.GetType().GetField(name, all)!.SetValue(target, value);
        void Property(object target, string name, object value) => target.GetType().GetProperty(name, all)!.SetValue(target, value);
        object Frame(uint command, byte[] body, uint serial = 1) => Activator.CreateInstance(Type("Core.Adf+Frame"),
            Activator.CreateInstance(Type("Core.Adf+Head"), (ushort)0, command, 42u, serial, (short)0, (ushort)body.Length)!, body)!;
        object? ServerFrame(object? decision) => decision == null ? null : ((IEnumerable?)Get(decision, "ToServer"))?.Cast<object>().SingleOrDefault();
        uint Command(object frame) => (uint)Get(Get(frame, "Head")!, "CmdId")!;
        byte[] message = Encoding.UTF8.GetBytes("匹配不到对手");
        byte[] status = [8, 255, 255, 255, 255, 15, 18, (byte)message.Length, .. message];
        byte[] timeout = [10, (byte)status.Length, .. status];
        byte[] rank = [10, 2, 8, 0, 24, 1, 72, 2, 160, 1, 3];
        MethodInfo handle = Type("Core.Combat.Recovered.LadderMatchRetryPolicy").GetMethod("OnFrame")!;

        foreach (uint mode in new[] { 722201u, 722514u })
        {
            int generation = 1;
            using var hold = (IDisposable)Activator.CreateInstance(Type("Core.Net.InboundHoldQueue"), (Action<byte[]>)(_ => { }), null)!;
            object policy = Activator.CreateInstance(Type("Core.Combat.Recovered.LadderMatchRetryPolicy"),
                (Func<uint, uint, int>)((_, _) => generation), hold, (Action<string>)(_ => { }))!;
            object? Handle(bool fromClient, object frame) => handle.Invoke(policy, [fromClient, frame]);
            object request = Frame(mode, mode == 722201 ? [8, 1, 16, 0] : [8, 42]);
            Handle(true, request);
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                object? next = ServerFrame(Handle(false, Frame(mode, timeout)));
                if (mode == 722201 && next != null && Command(next) == 722196)
                    next = ServerFrame(Handle(false, Frame(722196, rank, 1297633346)));
                Check(next != null && Command(next) == mode, $"{mode}: timeout {attempt} continues matching");
                if (next == null) break;
            }
            Handle(true, Frame(mode == 722201 ? 722199u : 722515u, []));
            Check(Handle(false, Frame(mode, timeout)) == null, $"{mode}: cancellation stops retries");
            Handle(true, request);
            generation = 0;
            Check(Handle(false, Frame(mode, timeout)) == null, $"{mode}: disabling stops retries");
            generation = 1;
            Handle(true, request);
            Handle(false, Frame(720897, []));
            Check(Handle(false, Frame(mode, timeout)) == null, $"{mode}: battle start stops retries");
            Handle(true, request);
            Handle(false, Frame(mode, [10, 2, 8, 0]));
            Check(Handle(false, Frame(mode, timeout)) == null, $"{mode}: success clears pending request");
            Handle(true, request);
            Check(Handle(false, Frame(mode, [10, 2, 8, 1])) == null, $"{mode}: other errors are not retried");
        }

        using (var hold = (IDisposable)Activator.CreateInstance(Type("Core.Net.InboundHoldQueue"), (Action<byte[]>)(_ => { }), null)!)
        {
            object policy = Activator.CreateInstance(Type("Core.Combat.Recovered.LadderMatchRetryPolicy"),
                (Func<uint, uint, int>)((_, _) => 1), hold, (Action<string>)(_ => { }))!;
            object? Handle(bool fromClient, uint command, byte[] body) => handle.Invoke(policy, [fromClient, Frame(command, body)]);
            Handle(true, 722201, [8, 1, 16, 0]);
            Check(ServerFrame(Handle(false, 722201, timeout)) != null, "ladder: timeout queries fresh rank");
            Handle(true, 722199, []);
            Handle(true, 722201, [8, 1, 16, 0]);
            Check(ServerFrame(Handle(false, 722201, timeout)) != null, "ladder: canceled rank query does not block a new match");
        }

        object watcher = RuntimeHelpers.GetUninitializedObject(Type("Core.Sniff.BattleWatcher"));
        object tap = RuntimeHelpers.GetUninitializedObject(Type("Core.Sniff.SocketTap"));
        object form = RuntimeHelpers.GetUninitializedObject(Type("UI.GameForm"));
        object callback = Activator.CreateInstance(Type("UI.GameForm+CallbackScope239_0"))!;
        Set(watcher, "_socketTap", tap);
        Set(watcher, "_stateLock", new object());
        Property(tap, "LastUin", 42u);
        Property(watcher, "SceneReady", true);
        Set(form, "_battleWatcher", watcher);
        Set(callback, "d3r00k5qmsb", form);
        Set(callback, "eUM002UpnRb", watcher);
        bool Allowed() => (bool)callback.GetType().GetMethod("CanRetryMatchViaRelay", all)!.Invoke(callback, [42u])!;
        Check(Allowed(), "relay permission: idle scene allows matching");
        Property(watcher, "MatchRequestAt", Environment.TickCount64);
        Check(Allowed(), "relay permission: pending match does not block its own retry");
        Property(watcher, "InBattle", true);
        Check(!Allowed(), "relay permission: battle blocks retries");
        Property(watcher, "InBattle", false);
        Set(watcher, "Ow0yCdw8Fa8", true);
        Check(!Allowed(), "relay permission: pending battle start blocks retries");
        Set(watcher, "Ow0yCdw8Fa8", false);
        Set(form, "_flashHandlesMatchRetry", true);
        Check(!Allowed(), "relay permission: Flash ownership blocks relay retries");
        GC.SuppressFinalize(form);
        GC.SuppressFinalize(tap);
        GC.SuppressFinalize(watcher);

        File.WriteAllText(reportPath, JsonSerializer.Serialize(new { failures, checks }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Match retry checks: {checks.Count - failures}/{checks.Count} passed.");
        return failures == 0 ? 0 : 1;
    }
}

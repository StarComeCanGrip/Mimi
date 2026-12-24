using System.Buffers.Binary;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;

internal static class OpponentRankChecks
{
    private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static MethodInfo Method(Type type, string name, string old) => type.GetMethod(name, All) ?? type.GetMethod(old, All)!;
    private static FieldInfo Field(Type type, string name, string old) => type.GetField(name, All) ?? type.GetField(old, All)!;
    private static object? Get(object target, string name) => target.GetType().GetProperty(name, All)!.GetValue(target);
    private static void Property(object target, string name, object value) => target.GetType().GetProperty(name, All)!.SetValue(target, value);
    private static void Set(object target, string name, object value, string? old = null) => Field(target.GetType(), name, old ?? name).SetValue(target, value);
    private static object Frame(Assembly app, uint command, uint account, uint serial, byte[] body) =>
        Activator.CreateInstance(app.GetType("MxClient.Core.Adf+Frame", true)!,
            Activator.CreateInstance(app.GetType("MxClient.Core.Adf+Head", true)!,
                (ushort)0, command, account, serial, (short)0, (ushort)body.Length)!, body)!;
    private static readonly byte[] ValidRank = [10, 2, 8, 0, 16, 1, 24, 7, 40, 2, 48, 3];

    internal static int Run(Assembly app, string reportPath)
    {
        var checks = new List<object>();
        int failures = 0;
        void Check(bool passed, string name)
        {
            checks.Add(new { name, passed });
            if (!passed) failures++;
        }
        Type Type(string name) => app.GetType("MxClient.Core." + name, true)!;
        foreach (string scenario in new[] { "success", "rejected", "timeout", "cancel", "changed-opponent", "changed-generation", "already-canceled", "send-failed" })
        {
            // 使用真实查询方法、解析器和缓存，只隔离构造函数持有的游戏钩子；网络走本机 TCP。
            object watcher = RuntimeHelpers.GetUninitializedObject(Type("Sniff.BattleWatcher"));
            object tap = RuntimeHelpers.GetUninitializedObject(Type("Sniff.SocketTap"));
            object model = Activator.CreateInstance(Type("Combat.CombatModel"))!;
            object broadcast = RuntimeHelpers.GetUninitializedObject(Type("Combat.BattleBroadcast"));
            object cache = Activator.CreateInstance(Type("Server.Recovered.SharedQueryObservationCollector"))!;
            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            using var sender = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            sender.Connect(listener.LocalEndpoint);
            using var receiver = listener.AcceptSocket();
            receiver.ReceiveTimeout = 2000;
            Set(tap, "IPKyRvQd79f", scenario == "send-failed" ? (nint)(-1) : sender.Handle);
            Property(tap, "LastUin", 123456u);
            Set(watcher, "_socketTap", tap);
            Set(watcher, "_stateLock", new object());
            Set(watcher, "_hookActive", true);
            Set(watcher, "_hasLiveRankedOpponent", true, "w4yywfDBB6K");
            Set(watcher, "_opponentRankQueryGate", Activator.CreateInstance(Type("Combat.OpponentRankQueryGate"))!, "PnZywzvKkrg");
            Set(watcher, "jSnywPdjHxo", model);
            Set(watcher, "mWqywLrgcG3", broadcast);
            Set(watcher, "vcByw6nYVXo", cache);
            Property(watcher, "SceneReady", true);
            Property(watcher, "InBattle", true);
            Property(model, "RivalUin", 654321u);
            object state = Get(model, "State")!;
            Property(state, "CombatType", (byte)17);
            Property(state, "StartedAt", new DateTime(2026, 12, 7));
            Property(broadcast, "Generation", 1);
            using var cancellation = new CancellationTokenSource();
            if (scenario == "already-canceled") cancellation.Cancel();
            MethodInfo currentKey = Method(watcher.GetType(), "GetCurrentOpponentRankKey", "ttDymUbVT65");
            MethodInfo query = Method(watcher.GetType(), "QueryCurrentOpponentRankAsync", "ppKymmCNx9w");
            FieldInfo handlers = watcher.GetType().GetField("dKlyhSvAdX2", All)!;
            Task task = (Task)query.Invoke(watcher, [currentKey.Invoke(watcher, null), cancellation.Token])!;
            bool sent = scenario is not ("already-canceled" or "send-failed");
            if (sent)
            {
                Check(!task.IsCompleted && handlers.GetValue(watcher) is Delegate, scenario + ": waits with one registered callback");
                byte[] header = new byte[20];
                void Read(byte[] buffer)
                {
                    int offset = 0;
                    while (offset < buffer.Length)
                    {
                        int count = receiver.Receive(buffer, offset, buffer.Length - offset, SocketFlags.None);
                        if (count == 0) throw new EndOfStreamException();
                        offset += count;
                    }
                }
                Read(header);
                byte[] body = new byte[BinaryPrimitives.ReadUInt16BigEndian(header.AsSpan(18))];
                Read(body);
                uint serial = BinaryPrimitives.ReadUInt32BigEndian(header.AsSpan(12));
                Check(BinaryPrimitives.ReadUInt32BigEndian(header.AsSpan(4)) == 722481 && body.SequenceEqual(new byte[] { 8, 241, 247, 39 }),
                    scenario + ": sends official command and opponent UIN");
                void Reply(uint account, uint replySerial, byte[] reply) =>
                    ((Delegate)handlers.GetValue(watcher)!).DynamicInvoke(Frame(app, 722481, account, replySerial, reply));
                if (scenario == "success")
                {
                    Reply(123457, serial, ValidRank);
                    Reply(123456, serial ^ 1, ValidRank);
                    Check(!task.IsCompleted, "success: ignores unrelated accounts and serials");
                }
                if (scenario == "changed-opponent") Property(model, "RivalUin", 777u);
                if (scenario == "changed-generation") Property(broadcast, "Generation", 2);
                if (scenario is not ("timeout" or "cancel"))
                    Reply(123456, serial, scenario == "rejected" ? [10, 2, 8, 1] : ValidRank);
                if (scenario == "cancel") cancellation.Cancel();
                if (scenario.StartsWith("changed-"))
                {
                    Check(!task.IsCompleted, scenario + ": stale reply cannot complete current request");
                    cancellation.Cancel();
                }
            }
            bool canceled = false;
            try { task.WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult(); }
            catch (OperationCanceledException) { canceled = true; }
            object? result = canceled ? null : Get(task, "Result");
            Check(scenario == "success" ? result != null && (int)Get(result, "RankLevel")! == 7 : result == null,
                scenario + ": returns expected result");
            Check(canceled == (scenario == "cancel" || scenario.StartsWith("changed-")), scenario + ": preserves cancellation behavior");
            Check(handlers.GetValue(watcher) == null, scenario + ": removes registered callback");
            Check(((IDictionary)Field(cache.GetType(), "_pendingRankRequests", "TVIyQ9HRsJK").GetValue(cache)!).Count == 0,
                scenario + ": clears request correlation");
            if (scenario == "success")
            {
                object? cached = Method(cache.GetType(), "GetCachedRank", "d8wyQnagicQ").Invoke(cache, [123456u, 654321u, Environment.TickCount64]);
                Check(cached != null && (int)Get(cached, "RankLevel")! == 7, "success: caches returned rank");
                Task duplicate = (Task)query.Invoke(watcher, [currentKey.Invoke(watcher, null), CancellationToken.None])!;
                duplicate.GetAwaiter().GetResult();
                Check(Get(duplicate, "Result") == null && receiver.Available == 0, "success: does not query same battle twice");
                Check(handlers.GetValue(watcher) == null, "success: duplicate attempt leaves no callback");
            }
            GC.SuppressFinalize(watcher);
            GC.SuppressFinalize(tap);
        }
        File.WriteAllText(reportPath, JsonSerializer.Serialize(new { failures, checks }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Opponent rank checks: {checks.Count - failures}/{checks.Count} passed.");
        return failures == 0 ? 0 : 1;
    }

    private delegate T? ParseRank<T>(uint account, ReadOnlySpan<byte> body) where T : struct;
    private delegate uint ReadTarget(ReadOnlySpan<byte> body);
    internal static int RunCodec(Assembly app, string reportPath) => (int)typeof(OpponentRankChecks)
        .GetMethod(nameof(CompareProtocol), BindingFlags.NonPublic | BindingFlags.Static)!
        .MakeGenericMethod(app.GetType("MxClient.Core.QueryRank", true)!).Invoke(null, [app, reportPath])!;

    private static int CompareProtocol<T>(Assembly app, string reportPath) where T : struct
    {
        Type directory = app.GetType("MxClient.Core.Net.Recovered.GameDirectoryClient", true)!;
        var parse = Method(directory, "ParseRankReply", "ISkyj7rB4t6").CreateDelegate<ParseRank<T>>();
        var target = Method(directory, "ReadRankQueryTarget", "QcmyjFMiQ9Z").CreateDelegate<ReadTarget>();
        var create = Method(directory, "CreateRankQueryBody", "XtwyjiGxdof").CreateDelegate<Func<uint, byte[]>>();
        var rows = new List<object>();
        void Observe(byte[] body) => rows.Add(new { input = Convert.ToHexString(body), target = target(body), rank = parse(654321, body) });
        List<byte[]> inputs = [ [], ValidRank, [10, 2, 8, 1], [.. ValidRank, 34, 6, 8, 5, 16, 0, 24, 99],
            [.. ValidRank, 34, 6, 8, 6, 16, 0, 24, 99], [.. ValidRank, 32, 0], [.. ValidRank, 10, 2, 8, 1],
            [.. ValidRank, 24, 26], [.. ValidRank, 0], [8, 255, 255, 255, 255, 15], [8, 128] ];
        foreach (byte[] input in inputs)
            for (int length = 0; length <= input.Length; length++) Observe(input[..length]);
        var random = new Random(7122026);
        for (int i = 0; i < 2000; i++)
        {
            byte[] bytes = new byte[random.Next(1, 30)];
            random.NextBytes(bytes);
            Observe(bytes);
            Observe([.. ValidRank, .. bytes]);
            uint account = (uint)random.NextInt64(1, (long)uint.MaxValue + 1);
            byte[] body = create(account);
            rows.Add(new { account, encoded = Convert.ToHexString(body), decoded = target(body) });
        }

        Type cacheType = app.GetType("MxClient.Core.Server.Recovered.SharedQueryObservationCollector", true)!;
        object cache = Activator.CreateInstance(cacheType)!;
        MethodInfo send = Method(cacheType, "ObserveClientFrame", "OA2yQV5H73p");
        MethodInfo receive = Method(cacheType, "ObserveServerFrame", "srKyQlMYyD6");
        MethodInfo cached = Method(cacheType, "GetCachedRankLevel", "GcpyQatAdUy");
        foreach (byte[] body in inputs)
        {
            send.Invoke(cache, [Frame(app, 722481, 123456, 99, create(654321))]);
            rows.Add(new { response = Convert.ToHexString(body), observed = receive.Invoke(cache, [Frame(app, 722481, 123456, 99, body)]),
                rank = cached.Invoke(cache, [123456u, 654321u, Environment.TickCount64]),
                otherAccountRank = cached.Invoke(cache, [123457u, 654321u, Environment.TickCount64]),
                expiredRank = cached.Invoke(cache, [123456u, 654321u, Environment.TickCount64 + 700_000]) });
        }
        File.WriteAllText(reportPath, JsonSerializer.Serialize(rows));
        Console.WriteLine($"Recorded {rows.Count} rank protocol/cache observations.");
        return 0;
    }
}

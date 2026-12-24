using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;

internal static class RankBackfillChecks
{
    internal static int Run(Assembly assembly, string reportPath)
    {
        const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
        Type watcherType = assembly.GetType("MxClient.Core.Sniff.BattleWatcher", true)!;
        Type tapType = assembly.GetType("MxClient.Core.Sniff.SocketTap", true)!;
        void Set(object target, string name, object value) => target.GetType().GetField(name, all)!.SetValue(target, value);
        var checks = new List<string>();
        void Check(bool condition, string name)
        {
            if (!condition) throw new Exception(name);
            checks.Add(name);
        }
        foreach (string scenario in new[] { "success", "rejected", "timeout" })
        {
            object watcher = RuntimeHelpers.GetUninitializedObject(watcherType);
            object tap = RuntimeHelpers.GetUninitializedObject(tapType);
            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            using var sender = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            sender.Connect(listener.LocalEndpoint);
            using var receiver = listener.AcceptSocket();
            receiver.ReceiveTimeout = 4000;
            Set(tap, "IPKyRvQd79f", sender.Handle);
            tapType.GetProperty("LastUin")!.SetValue(tap, 123456u);
            Set(watcher, "_socketTap", tap);
            Set(watcher, "_stateLock", new object());
            Set(watcher, "_hookActive", true);
            watcherType.GetProperty("SceneReady")!.SetValue(watcher, true);
            Set(watcher, "vcByw6nYVXo", Activator.CreateInstance(assembly.GetType("MxClient.Core.Server.Recovered.SharedQueryObservationCollector", true)!)!);
            Set(watcher, "_rivalRankQueue", new Queue<uint>(new[] { 654321u }));
            Set(watcher, "_sceneRankQueue", new Queue<(uint, long)>());
            Set(watcher, "_rankQueryAttempts", new Dictionary<uint, long>());
            var logs = new List<string>();
            Set(watcher, "Log", (Action<string>)logs.Add);
            var method = watcherType.GetMethod("BackfillRivalRanksAsync", all) ?? watcherType.GetMethod("gLIyUTWwfhU", all)!;
            Task task = (Task)method.Invoke(watcher, null)!;
            Check(!task.IsCompleted, scenario + ": backfill suspends for rank response");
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
            Read(new byte[BinaryPrimitives.ReadUInt16BigEndian(header.AsSpan(18))]);
            Check(BinaryPrimitives.ReadUInt32BigEndian(header.AsSpan(4)) == 722481, scenario + ": real rank request sent");
            FieldInfo handlers = watcherType.GetField("dKlyhSvAdX2", all)!;
            Check(handlers.GetValue(watcher) is Delegate, scenario + ": subscribed while pending");
            if (scenario != "timeout")
            {
                byte[] body = scenario == "success"
                    ? new byte[] { 10, 2, 8, 0, 16, 1, 24, 7, 40, 2, 48, 3 }
                    : new byte[] { 10, 2, 8, 1 };
                object responseHead = Activator.CreateInstance(assembly.GetType("MxClient.Core.Adf+Head", true)!,
                    (ushort)0, 722481u, 123456u, BinaryPrimitives.ReadUInt32BigEndian(header.AsSpan(12)), (short)0, (ushort)body.Length)!;
                object frame = Activator.CreateInstance(assembly.GetType("MxClient.Core.Adf+Frame", true)!, responseHead, body)!;
                ((Delegate)handlers.GetValue(watcher)!).DynamicInvoke(frame);
            }
            task.WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();
            Check(handlers.GetValue(watcher) is null, scenario + ": response handler removed");
            Check(logs.Count == 1 && logs[0].Contains(scenario == "success" ? "rankLevel=7" : "未取得有效段位"),
                scenario + ": logs actual query result");
            Check((int)watcherType.GetField("_rankQueryBudget", all)!.GetValue(watcher)! == 11, scenario + ": consumes one query budget");
            Task throttled = (Task)method.Invoke(watcher, null)!;
            throttled.GetAwaiter().GetResult();
            Check(receiver.Available == 0 && logs.Count == 1, scenario + ": immediate repeat is throttled");
        }
        string json = JsonSerializer.Serialize(new { passed = true, checks = checks.Count, details = checks }, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(reportPath, json);
        Console.WriteLine(json);
        return 0;
    }
}

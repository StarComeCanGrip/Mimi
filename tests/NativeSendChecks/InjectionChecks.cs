using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;

internal static class InjectionChecks
{
    internal static int Run(Assembly assembly, string reportPath)
    {
        var type = assembly.GetType("MxClient.Core.Sniff.SocketTap", true)!;
        // Isolate the packet sender from constructor-owned game hooks and relay services.
        object tap = RuntimeHelpers.GetUninitializedObject(type);
        const BindingFlags fields = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        void Set(string name, object value)
        {
            if (name == "LastUin") type.GetProperty(name)!.SetValue(tap, value);
            else type.GetField(name, fields)!.SetValue(tap, value);
        }
        var inject = type.GetMethod("Inject", new[] { typeof(uint), typeof(byte[]), typeof(uint), typeof(bool), typeof(string) })!;
        bool Send(uint command, byte[] body, bool sceneOnly = false) =>
            (bool)inject.Invoke(tap, new object[] { command, body, 0x12345678u, sceneOnly, "loopback_check" })!;
        var checks = new List<string>();
        var failures = new List<string>();
        void Check(bool condition, string name)
        {
            checks.Add(name);
            if (!condition) failures.Add(name);
        }

        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        using var scene = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        scene.Connect(listener.LocalEndpoint);
        using var sceneReceiver = listener.AcceptSocket();
        using var battle = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        battle.Connect(listener.LocalEndpoint);
        using var battleReceiver = listener.AcceptSocket();
        sceneReceiver.ReceiveTimeout = battleReceiver.ReceiveTimeout = 2000;
        Set("LastUin", 123456u);
        Check(!Send(196611, new byte[] { 1, 2 }), "no scene socket returns false");
        Set("IPKyRvQd79f", scene.Handle);
        Set("LastUin", 0u);
        Check(!Send(196611, new byte[] { 1, 2 }), "unknown account returns false");
        Set("LastUin", 123456u);
        Set("BonyRjsCoqP", (ushort)42);
        foreach (var scenario in new[]
        {
            (Name: "scene fallback", Command: 196611u, Battle: false, SceneOnly: false, Version: (ushort)0),
            (Name: "battle preferred", Command: 722513u, Battle: true, SceneOnly: false, Version: (ushort)42),
            (Name: "scene forced", Command: 722513u, Battle: true, SceneOnly: true, Version: (ushort)42),
            (Name: "ordinary command", Command: 720898u, Battle: true, SceneOnly: false, Version: (ushort)0)
        })
        {
            Set("JF6yRBhYSWp", scenario.Battle ? battle.Handle : IntPtr.Zero);
            byte[] body = { 1, 2, 3, 4, 5, 6 };
            bool sent = Send(scenario.Command, body, scenario.SceneOnly);
            Check(sent, scenario.Name + ": send succeeds");
            if (!sent) continue;
            Socket receiver = scenario.Battle && !scenario.SceneOnly ? battleReceiver : sceneReceiver;
            Socket unused = receiver == battleReceiver ? sceneReceiver : battleReceiver;
            byte[] frame = new byte[20 + body.Length];
            int received = 0;
            while (received < frame.Length)
            {
                int count = receiver.Receive(frame, received, frame.Length - received, SocketFlags.None);
                if (count == 0) throw new EndOfStreamException();
                received += count;
            }
            Check(frame[0] == 0x95 && frame[1] == 0x27 &&
                BinaryPrimitives.ReadUInt16BigEndian(frame.AsSpan(2)) == scenario.Version &&
                BinaryPrimitives.ReadUInt32BigEndian(frame.AsSpan(4)) == scenario.Command &&
                BinaryPrimitives.ReadUInt32BigEndian(frame.AsSpan(8)) == 123456 &&
                BinaryPrimitives.ReadUInt32BigEndian(frame.AsSpan(12)) == 0x12345678 &&
                BinaryPrimitives.ReadUInt16BigEndian(frame.AsSpan(18)) == body.Length &&
                frame.AsSpan(20).SequenceEqual(body), scenario.Name + ": exact header and payload");
            Check(unused.Available == 0, scenario.Name + ": only selected socket receives data");
        }
        Check((long)type.GetField("RewriteErrors", fields)!.GetValue(tap)! == 0, "no managed send exceptions");
        Set("JF6yRBhYSWp", IntPtr.Zero);
        Set("IPKyRvQd79f", (nint)(-1));
        Check(!Send(196611, new byte[] { 1, 2 }), "invalid socket returns false");
        string json = JsonSerializer.Serialize(new { passed = failures.Count == 0, checks = checks.Count, details = checks, failures },
            new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(reportPath, json);
        Console.WriteLine(json);
        return failures.Count == 0 ? 0 : 1;
    }
}

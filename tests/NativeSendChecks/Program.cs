using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Text.Json;

internal static class Program
{
    private const BindingFlags PrivateStatic = BindingFlags.NonPublic | BindingFlags.Static;
    private static MethodInfo sendFrame = null!;
    private static readonly List<string> failures = new();
    private static int successfulSends;
    private static int bytesReceived;
    private static int sendExceptions;
    private static string? firstException;

    private static int Main(string[] args)
    {
        string assemblyPath = Path.GetFullPath(args[0]);
        string dependencyDirectory = args.Length > 2 ? Path.GetFullPath(args[2]) : Path.GetDirectoryName(assemblyPath)!;
        AssemblyLoadContext.Default.Resolving += (_, name) =>
        {
            string path = Path.Combine(dependencyDirectory, name.Name + ".dll");
            return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
        };

        var assembly = Assembly.LoadFrom(assemblyPath);
        if (args.Length > 3 && args[3] == "opponent-rank-only")
            return OpponentRankChecks.Run(assembly, args[1]);
        if (args.Length > 3 && args[3] == "rank-codec-only")
            return OpponentRankChecks.RunCodec(assembly, args[1]);
        if (args.Length > 3 && args[3] == "match-parity-only")
            return MatchRetryParityChecks.Run(assembly, args[1]);
        if (args.Length > 3 && args[3] == "match-retry-only")
            return MatchRetryChecks.Run(assembly, args[1]);
        if (args.Length > 3 && args[3] == "backfill-only")
            return RankBackfillChecks.Run(assembly, args[1]);
        if (args.Length > 3 && args[3] == "inject-only")
            return InjectionChecks.Run(assembly, args[1]);
        var socketTap = assembly.GetType("MxClient.Core.Sniff.SocketTap", throwOnError: true)!;
        sendFrame = socketTap.GetMethod("TrySendWsaFrame", PrivateStatic)
            ?? socketTap.GetMethod("gIsyX6IcCQY", PrivateStatic)!;
        var originalSend = socketTap.GetField("originalWsaSend", PrivateStatic)
            ?? socketTap.GetField("TZ2yRKiT9o5", PrivateStatic)!;
        originalSend.SetValue(null, IntPtr.Zero);
        object?[] unavailableArguments = { (nint)(-1), new byte[16], (uint)123 };
        if ((bool)sendFrame.Invoke(null, unavailableArguments)! || (uint)unavailableArguments[2]! != 0)
            failures.Add("Unavailable WSASend must return false and zero bytes.");

        nint winsock = NativeLibrary.Load("ws2_32.dll");
        var references = new List<WeakReference>();
        const int iterations = 256;
        const int frameSize = 65536;
        try
        {
            originalSend.SetValue(null, NativeLibrary.GetExport(winsock, "WSASend"));
            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            using var sender = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            sender.SendTimeout = 3000;
            sender.Connect(listener.LocalEndpoint);
            using var receiver = listener.AcceptSocket();
            receiver.ReceiveTimeout = 3000;
            byte[] receiveBuffer = new byte[frameSize];
            for (int i = 0; i < iterations; i++)
                references.Add(SendOne(sender.Handle, receiver, receiveBuffer, i, expectSuccess: true));
            for (int i = 0; i < iterations; i++)
                references.Add(SendOne((nint)(-1), receiver, receiveBuffer, i, expectSuccess: false));
        }
        finally
        {
            originalSend.SetValue(null, IntPtr.Zero);
            NativeLibrary.Free(winsock);
        }

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        int retainedBuffers = references.Count(reference => reference.IsAlive);
        if (successfulSends != iterations)
            failures.Add($"Only {successfulSends}/{iterations} loopback sends succeeded.");
        if (sendExceptions != 0)
            failures.Add($"Send path threw {sendExceptions} exceptions; first: {firstException}");
        if (retainedBuffers != 0)
            failures.Add($"{retainedBuffers} completed send buffers remain rooted after full collection.");

        var report = new
        {
            passed = failures.Count == 0,
            assemblyPath,
            method = sendFrame.Name,
            iterations,
            frameSize,
            successfulSends,
            bytesReceived,
            sendExceptions,
            firstException,
            retainedBuffers,
            retainedPayloadBytes = (long)retainedBuffers * frameSize,
            failures
        };
        string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(Path.GetFullPath(args[1]), json);
        Console.WriteLine(json);
        return report.passed ? 0 : 1;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference SendOne(nint socket, Socket receiver, byte[] receiveBuffer, int seed, bool expectSuccess)
    {
        byte[] frame = new byte[receiveBuffer.Length];
        new Random(seed).NextBytes(frame);
        var weak = new WeakReference(frame);
        object?[] arguments = { socket, frame, (uint)0 };
        bool sent;
        try
        {
            sent = (bool)sendFrame.Invoke(null, arguments)!;
        }
        catch (TargetInvocationException exception)
        {
            sendExceptions++;
            firstException ??= exception.InnerException!.GetType().Name + ": " + exception.InnerException.Message;
            return weak;
        }
        if (sent != expectSuccess)
            failures.Add($"Unexpected send result: {sent}, expected {expectSuccess}.");
        if (!sent)
            return weak;

        int count = checked((int)(uint)arguments[2]!);
        if (count != frame.Length)
            failures.Add($"Loopback send accepted {count}/{frame.Length} bytes.");
        int received = 0;
        while (received < count)
        {
            int read = receiver.Receive(receiveBuffer, received, count - received, SocketFlags.None);
            if (read == 0)
                throw new EndOfStreamException("Loopback connection closed before the frame was received.");
            received += read;
        }
        if (!frame.AsSpan(0, count).SequenceEqual(receiveBuffer.AsSpan(0, count)))
            failures.Add("Loopback payload differs from the supplied frame.");
        successfulSends++;
        bytesReceived += received;
        return weak;
    }
}

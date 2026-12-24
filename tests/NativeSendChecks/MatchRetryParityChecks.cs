using System.Reflection;
using System.Text;
using System.Text.Json;

internal static class MatchRetryParityChecks
{
    private delegate bool ReadField(ref ReadOnlySpan<byte> body, out ulong tag, out ulong value, out ReadOnlySpan<byte> bytes);
    private delegate bool ReadVarint(ref ReadOnlySpan<byte> body, out ulong value);
    private delegate bool ReadResult(ReadOnlySpan<byte> body, out int code, out bool timeout);
    private delegate bool ReadKey(ReadOnlySpan<byte> body, uint account, out uint key);
    private delegate bool ReadTeam(ReadOnlySpan<byte> body, out bool complete);

    // 同一宿主分别加载整理前、后的实际程序集，报告应逐字节相同。
    internal static int Run(Assembly assembly, string reportPath)
    {
        const BindingFlags all = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Type policy = assembly.GetType("MxClient.Core.Combat.Recovered.LadderMatchRetryPolicy", true)!;
        MethodInfo Method(string name, string old) => policy.GetMethod(name, all) ?? policy.GetMethod(old, all)!;
        var field = Method("TryReadProtoField", "p4igE9Knfvh").CreateDelegate<ReadField>();
        var varint = Method("TryReadVarUInt64", "hGVgEk5d9cu").CreateDelegate<ReadVarint>();
        var result = Method("TryReadMatchResult", "TryReadMatchResult").CreateDelegate<ReadResult>();
        var key = Method("TryReadLadderMatchKey", "NxggEX3BvCu").CreateDelegate<ReadKey>();
        var team = Method("TryReadElementTeamComplete", "fiQgEQJsQ1F").CreateDelegate<ReadTeam>();
        var createBody = Method("CreateLadderMatchBody", "uGygERD4ZaK").CreateDelegate<Func<uint, byte[]>>();
        var serialized = Method("RequiresSerializedDispatch", "DDbgEU3wUj6").CreateDelegate<Func<uint, bool>>();
        var observations = new List<object>();
        void Observe(byte[] input)
        {
            ReadOnlySpan<byte> remaining = input;
            bool validField = field(ref remaining, out ulong tag, out ulong value, out var bytes);
            string fieldRemainder = Convert.ToHexString(remaining);
            string fieldBytes = Convert.ToHexString(bytes);
            remaining = input;
            bool validVarint = varint(ref remaining, out ulong integer);
            bool validResult = result(input, out int code, out bool timeout);
            bool validKey = key(input, uint.MaxValue, out uint matchKey);
            bool validTeam = team(input, out bool complete);
            observations.Add(new { input = Convert.ToHexString(input), validField, tag, value, fieldBytes,
                fieldRemainder, validVarint, integer, varintRemainder = Convert.ToHexString(remaining),
                validResult, code, timeout, validKey, matchKey, validTeam, complete });
        }

        List<byte[]> inputs = [ [], [0], [8, 0], [8, 128], [10, 0], [10, 2, 8, 0],
            [10, 2, 8, 1], [10, 4, 8, 0, 18, 0], [10, 2, 8, 0, 34, 2, 48, 5],
            [10, 2, 8, 0, 34, 2, 48, 2, 34, 2, 48, 2],
            [10, 2, 8, 0, 24, 1, 72, 2, 160, 1, 3],
            [128, 128, 128, 128, 128, 128, 128, 128, 128, 2],
            [255, 255, 255, 255, 255, 255, 255, 255, 255, 1] ];
        foreach (Encoding encoding in new[] { Encoding.UTF8, Encoding.GetEncoding(936) })
        {
            byte[] message = encoding.GetBytes("匹配不到对手");
            byte[] status = [8, 255, 255, 255, 255, 15, 18, (byte)message.Length, .. message];
            inputs.Add([10, (byte)status.Length, .. status]);
        }
        foreach (byte[] input in inputs)
            for (int length = 0; length <= input.Length; length++) Observe(input[..length]);

        var random = new Random(7122026);
        for (int i = 0; i < 2000; i++)
        {
            byte[] input = new byte[random.Next(1, 50)];
            random.NextBytes(input);
            Observe(input);
            uint number = (uint)random.NextInt64(0, (long)uint.MaxValue + 1);
            observations.Add(new { number, body = Convert.ToHexString(createBody(number)) });
            byte[] score = createBody(number)[1..^2];
            Observe([10, 2, 8, 0, 24, .. score, 72, 15, 160, 1, .. score]);
        }
        foreach (uint command in new uint[] { 0, 196608, 196609, 196610, 196611, 196612, 196613, 196614,
            720897, 722195, 722196, 722197, 722198, 722199, 722200, 722201, 722202, 722512, 722513, 722514, 722515, 722516, uint.MaxValue })
            observations.Add(new { command, serialized = serialized(command) });

        // 用真实 Frame 验证请求校验与拒绝回包，不依赖混淆字段名。
        Type head = assembly.GetType("MxClient.Core.Adf+Head", true)!;
        Type frame = assembly.GetType("MxClient.Core.Adf+Frame", true)!;
        MethodInfo retryable = Method("IsRetryableMatchRequest", "tRngECfpGn4");
        MethodInfo locked = Method("CreateLadderLockedReply", "aqtgENcdPvr");
        foreach (uint command in new[] { 722201u, 722514u })
        foreach (byte[] body in new byte[][] { [], [8, 42], [8, 1, 16, 0], [8, 0, 16, 0], [8, 42, 16, 1], [8, 42, 16, 0, 0] })
        {
            object request = Activator.CreateInstance(frame, Activator.CreateInstance(head,
                (ushort)0, command, 42u, 1u, (short)0, (ushort)body.Length)!, body)!;
            object lockedReply = locked.Invoke(null, [request])!;
            observations.Add(new { command, body = Convert.ToHexString(body), retryable = retryable.Invoke(null, [request]),
                locked = Convert.ToHexString((byte[])frame.GetMethod("ToBytes")!.Invoke(lockedReply, null)!) });
        }
        File.WriteAllText(reportPath, JsonSerializer.Serialize(observations));
        Console.WriteLine($"Recorded {observations.Count} match protocol observations.");
        return 0;
    }
}

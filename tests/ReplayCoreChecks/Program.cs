using System.Buffers.Binary;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Text;
using System.Text.Json;

internal static class Program
{
    private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static Assembly app = null!;
    private static readonly List<object> observations = new();
    private static int assertions;
    private static Type Plan => T("ReplayPlan");
    private static Type Step => T("ReplayPlan+Step");
    private static Type Feed => T("ReplayFeed");
    private static Type Replay => T("InGameReplay");
    private static Type Perspective => T("Recovered.ReplayPerspectiveTransformer");
    private static Type Display => T("Recovered.ReplayDisplayModeTransformer");
    private static Type T(string name) => app.GetType("MxClient.Core.Replay." + name, true)!;
    private static readonly Dictionary<string, string> Old = new()
    {
        ["SliceBattle"]="NuoyTmkCNuN", ["ResumeAfter"]="sRryTthl6Wp", ["CreateInvitationReset"]="jjEys4TK3oL",
        ["HasCompleteRoundResult"]="yrFyse2dNTt", ["IsSuccessfulFightAck"]="uelysiqrlmg", ["CreateLocalStopResult"]="YtXysFBl2R5",
        ["MirrorBattle"]="vF9yTB4Cenb", ["MirrorStart"]="kfWyTjrtum9", ["MirrorResult"]="xuSyTZkKepx", ["SwapAdjacentBlocks"]="qccyTUu5rOr",
        ["ApplyMode"]="buJyTQdORgC", ["NormalizeMode"]="o9iyTRCJ170", ["ArmInvitation"]="FuL0ZCIS0Ok", ["OnClientFrame"]="fqv0ZhiU35j",
        ["OnClientCommand"]="kma0UbcnBWi", ["MarkCurrent"]="Ejn0UyX2MXe", ["TryObserveNew"]="FCH0Ugf60Mw"
    };
    private static MethodInfo Method(Type type, string name) => type.GetMethod(name, All) ?? type.GetMethod(Old[name], All)!;
    private static object? Invoke(MethodInfo method, object? target, params object?[] args)
    {
        try { return method.Invoke(target, args); }
        catch (TargetInvocationException ex) { ExceptionDispatchInfo.Capture(ex.InnerException!).Throw(); throw; }
    }
    private static object? Call(Type type, string name, object? target, params object?[] args) => Invoke(Method(type, name), target, args);
    private static object? Get(object target, string name) => target.GetType().GetProperty(name, All)!.GetValue(target);
    private static FieldInfo Field(Type type, string name, string old) => type.GetField(name, All) ?? type.GetField(old, All)!;
    private static object NewStep(int ts, uint cmd, byte[]? body, uint uin = 0) => Activator.CreateInstance(Step, ts, cmd, body, uin)!;
    private static IList Frames(params object[] items)
    {
        var list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(Step))!;
        foreach (object item in items) list.Add(item);
        return list;
    }
    private static object NewPlan(params object[] items) => Activator.CreateInstance(Plan, Frames(items))!;
    private static object? Snapshot(object? value)
    {
        if (value == null || value is string || value.GetType().IsPrimitive) return value;
        if (value is byte[] bytes) return Convert.ToHexString(bytes);
        if (value.GetType().IsEnum) return Convert.ToInt32(value);
        if (value is IEnumerable items) return items.Cast<object?>().Select(Snapshot).ToArray();
        if (value.GetType() == Plan) return Snapshot(Get(value, "Steps"));
        return value.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetIndexParameters().Length == 0).OrderBy(p => p.Name)
            .ToDictionary(p => p.Name, p => Snapshot(p.GetValue(value)));
    }
    private static object? Observe(string name, Func<object?> action)
    {
        try
        {
            object? value = action(); observations.Add(new { name, value = Snapshot(value), error = (string?)null }); return value;
        }
        catch (Exception ex)
        {
            if (ex is TypeInitializationException) throw;
            observations.Add(new { name, value = (object?)null, error = ex.GetType().FullName }); return null;
        }
    }
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException("FAILED: " + name);
        assertions++;
    }
    private static void Same(object? actual, object? expected, string name)
        => Check(JsonSerializer.Serialize(Snapshot(actual)) == JsonSerializer.Serialize(Snapshot(expected)), name);

    [STAThread]
    private static void Main(string[] args)
    {
        string output = Path.GetFullPath(args[0]);
        AssemblyLoadContext.Default.Resolving += (_, name) =>
        {
            string file = Path.Combine(output, name.Name + ".dll");
            return File.Exists(file) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(file) : null;
        };
        app = Assembly.LoadFrom(Path.Combine(output, "Mimi.dll"));
        string temporary = Path.Combine(Path.GetTempPath(), "Mimi-ReplayCore-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temporary);
        try
        {
            CheckRecords();
            CheckProtocolBodies();
            CheckPlansAndTransforms();
            CheckSignals();
            CheckCommands();
            CheckFeeds(temporary);
            CheckDailyRetention(temporary);
            File.WriteAllText(args[1], JsonSerializer.Serialize(new { checks = observations.Count, assertions, observations }, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine($"Passed {observations.Count} replay-core observations and {assertions} independent assertions.");
        }
        catch (Exception ex)
        {
            File.WriteAllText(args[1] + ".failed.json", JsonSerializer.Serialize(new { error = ex.ToString(), assertions, recent = observations.TakeLast(10) }, new JsonSerializerOptions { WriteIndented = true }));
            Console.Error.WriteLine(ex);
            Environment.ExitCode = 1;
        }
        finally { Directory.Delete(temporary, true); }
    }

    private static void CheckDailyRetention(string temporary)
    {
        var root = Path.Combine(temporary, "daily");
        var today = new DateTime(2026, 12, 1);
        string Record(string subfolder, string name = "235959-ladder-a0b1c2.jsonl")
        {
            var path = Path.GetFullPath(Path.Combine(root, subfolder, name));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, "{}");
            return path;
        }
        var old = Record("accounts/42/20261130");
        var legacy = Record("20261130");
        var active = Record("accounts/42/20261130", "234500-ladder-123abc.jsonl");
        var locked = Record("accounts/99/20261130");
        var current = Record("accounts/42/20261201");
        var imported = Record("accounts/42/imported");
        var unrelated = Record("20261130", "notes.jsonl");
        var storage = T("Recovered.ReplayAccountStorage");
        bool Clean(string? activePath) => (bool)Invoke(storage.GetMethod("DeleteExpiredRecordings", All)!,
            null, root, today, activePath)!;
        string[] Visible(bool imports) => ((IEnumerable<FileInfo>)Invoke(storage.GetMethod("AccountFilesForDay", All)!,
            null, root, 42u, today, imports)!).Select(file => file.FullName).ToArray();
        if (!Visible(true).ToHashSet().SetEquals(new[] { current, imported }) || !Visible(false).SequenceEqual(new[] { current }))
            throw new Exception("Incorrect daily list or history.");
        using (File.OpenRead(locked))
        {
            if (Clean(active) || File.Exists(old) || File.Exists(legacy) || !File.Exists(active) || !File.Exists(locked))
                throw new Exception("Expired, locked or active replay handled incorrectly.");
        }
        if (!Clean(null) || File.Exists(locked) || File.Exists(active) ||
            !new[] { current, imported, unrelated }.All(File.Exists))
            throw new Exception("Retry or preserved recordings handled incorrectly.");
    }

    private static void CheckRecords()
    {
        foreach (byte[]? bytes in new byte[]?[] { null, [], [1, 2, 3] })
        {
            foreach (int ts in new[] { int.MinValue, 0, int.MaxValue })
            {
                object a = NewStep(ts, uint.MaxValue, bytes, 7), b = NewStep(ts, uint.MaxValue, bytes, 7);
                Check(a.Equals(b), "step shares array identity");
                if (bytes != null) Check(!a.Equals(NewStep(ts, uint.MaxValue, (byte[])bytes.Clone(), 7)), "step arrays use reference equality");
                int hash = unchecked(((ts * -1521134295 + uint.MaxValue.GetHashCode()) * -1521134295 + (bytes?.GetHashCode() ?? 0)) * -1521134295 + 7u.GetHashCode());
                Check(a.GetHashCode() == hash, "step hash property order");
                Observe("step-print", () => a.ToString());
                object?[] deconstructed = [null, null, null, null];
                Invoke(Step.GetMethod("Deconstruct", All)!, a, deconstructed);
                Same(deconstructed, new object?[] { ts, uint.MaxValue, bytes, 7u }, "step deconstruct");
                Check(!(bool)Call(Step, "op_Inequality", null, a, b)!, "step operators");
                Step.GetProperty("Body")!.SetValue(a, new byte[] { 9 });
                Same(Get(a, "Body"), new byte[] { 9 }, "step body remains mutable");
            }
            Type item = T("ReplayFeed+Item");
            object first = Activator.CreateInstance(item, 5, 7u, bytes)!;
            object second = Activator.CreateInstance(item, 5, 7u, bytes)!;
            Check(first.Equals(second) && first.GetHashCode() == second.GetHashCode(), "item equality");
            Check(first.GetHashCode() == unchecked(((item.GetHashCode() * -1521134295 + 5) * -1521134295 + 7) * -1521134295 + (bytes?.GetHashCode() ?? 0)), "item hash");
            Observe("item-print", () => first.ToString());
            if (bytes != null) Check(!first.Equals(Activator.CreateInstance(item, 5, 7u, (byte[])bytes.Clone())), "item array identity");
        }
        Type group = T("InGameReplay+Group");
        foreach (IList? frames in new IList?[] { null, Frames(), Frames(NewStep(0, 1, [])) })
        {
            object a = Activator.CreateInstance(group, 720898u, frames)!;
            object b = Activator.CreateInstance(group, 720898u, frames)!;
            Check(a.Equals(b) && !Equals(a, null), "group equality");
            Check(a.GetHashCode() == unchecked((group.GetHashCode() * -1521134295 + 720898) * -1521134295 + (frames?.GetHashCode() ?? 0)), "group hash");
            if (frames != null) Check(!a.Equals(Activator.CreateInstance(group, 720898u, Frames(frames.Cast<object>().ToArray()))), "group list identity");
            Observe("group-print", () => a.ToString());
            object?[] values = [null, null]; Invoke(group.GetMethod("Deconstruct", All)!, a, values);
            Check(Equals(values[0], 720898u) && ReferenceEquals(values[1], frames), "group deconstruct");
        }
        foreach (Type type in new[] { T("ReplayFeed+Item"), group })
        {
            Check((bool)Call(type, "op_Equality", null, null, null)!, "null record equality");
            Check(!(bool)Call(type, "op_Inequality", null, null, null)!, "null record inequality");
        }
    }

    private static byte[] Result(byte finished = 0, byte canCombat = 0, int trailing = 0, bool attack = false)
    {
        int shift = attack ? 42 : 0;
        byte[] body = new byte[63 + shift + trailing];
        BinaryPrimitives.WriteUInt32BigEndian(body, 9);
        if (attack)
        {
            body[4] = 1;
            for (int i = 0; i < 39; i++) body[5 + i] = (byte)(i + 1);
        }
        body[4 + shift] = 3; body[5 + shift] = canCombat; body[6 + shift] = finished;
        BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(7 + shift), 123456u);
        for (int i = 31 + shift; i < 63 + shift; i++) body[i] = (byte)i;
        return body;
    }

    private static byte[] Start(byte selfType = 3, byte rivalType = 9, uint self = 123, uint rival = 456, int tail = 168)
    {
        byte[] first = Encoding.ASCII.GetBytes("Alice"), second = Encoding.ASCII.GetBytes("BobXXY");
        byte[] body = new byte[8 + 20 + first.Length + 20 + second.Length + tail];
        body[6] = 1; body[7] = 1;
        int offset = 8;
        foreach (var role in new[] { (selfType, self, first, (byte)0x88), (rivalType, rival, second, (byte)0x20) })
        {
            body[offset] = role.Item1;
            BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(offset + 1), role.Item2);
            BinaryPrimitives.WriteUInt16BigEndian(body.AsSpan(offset + 5), (ushort)role.Item3.Length);
            role.Item3.CopyTo(body, offset + 7); body[offset + 7 + role.Item3.Length] = role.Item4;
            offset += 20 + role.Item3.Length;
        }
        for (int i = 0; i < tail; i++) body[offset + i] = (byte)(i % 251);
        return body;
    }

    private static void CheckProtocolBodies()
    {
        var random = new Random(7891);
        var commands = Enumerable.Range(720880, 550).Select(i => (uint)i)
            .Concat(new uint[] { 0, 1, uint.MaxValue, 196621, 196622 }).Concat(Enumerable.Range(0, 1000).Select(_ => (uint)random.NextInt64(0, 1L << 32)));
        foreach (uint cmd in commands)
            foreach (string method in new[] { "Feedable", "DropOutgoing", "IsPkFrame" })
                Observe(method + ":" + cmd, () => Call(Replay, method, null, cmd));
        foreach (byte[]? record in new byte[]?[] { null, [], new byte[180], new byte[181], Enumerable.Range(0, 240).Select(i => (byte)i).ToArray() })
            foreach (string? name in new string?[] { null, "", "NPC", "米米回放NPC", "abcdefghijklmnopq", "测试😀" })
                Observe("role", () => Call(Replay, "NpcRoleBody", null, record, 0x11223344u, name));
        foreach (short x in new short[] { short.MinValue, -100, 0, 39, 40, 800, 900, short.MaxValue })
        {
            var record = new byte[181]; BinaryPrimitives.WriteInt16BigEndian(record.AsSpan(60), x);
            var role = (byte[])Observe("role-x:" + x, () => Call(Replay, "NpcRoleBody", null, record, 77u, "NPC"))!;
            Check(BinaryPrimitives.ReadInt16BigEndian(role.AsSpan(60)) == Math.Clamp(x + 90, 40, 920), "NPC displacement bounds");
        }
        foreach (int length in new[] { 0, 1, 9, 10, 190, 191, 372, 373 })
        {
            var roles = new byte[length];
            if (length >= 10) BinaryPrimitives.WriteUInt16BigEndian(roles.AsSpan(8), 3);
            if (length >= 14) BinaryPrimitives.WriteUInt32BigEndian(roles.AsSpan(10), 77);
            if (length >= 195) BinaryPrimitives.WriteUInt32BigEndian(roles.AsSpan(191), 88);
            foreach (uint id in new[] { 0u, 77u, 88u, 99u }) Observe("self:" + length + ":" + id, () => Call(Replay, "SelfRecord", null, roles, id));
        }
        foreach (uint id in new[] { 0u, 77u, uint.MaxValue })
        {
            Observe("invite-body", () => Call(Replay, "InviteBody", null, id, (byte)6));
            Observe("leave-body", () => Call(Replay, "NpcLeaveBody", null, id));
        }
        Observe("invitation-reset", () => Call(Replay, "CreateInvitationReset", null));
        foreach (uint command in new[] { 0u, 721155u, 721156u })
            foreach (byte[]? body in new byte[]?[] { null, [], [0], [0, 0, 0, 1], [0, 0, 0, 2, 7], [255, 255, 255, 255] })
                Observe("invite-answer", () => Call(Replay, "InviteAnswer", null, command, body));
        foreach (byte[]? body in new byte[]?[] { null, [], [1, 1, 1], [1, 1, 1, 1, 1, 1, 1, 1], [0, 0, 0, 1, 0, 0, 0, 1, 0] })
            foreach ((uint from, uint to) in new[] { (0u, 1u), (1u, 0u), (1u, 1u), (1u, 2u), (0x01010101u, 0x02030405u) })
                Observe("swap", () =>
                {
                    var result = Call(Replay, "SwapUin", null, body, from, to);
                    return new { result, original = body, sameReference = ReferenceEquals(result, body) };
                });
        foreach (byte[]? body in new byte[]?[] { null, [], new byte[4], new byte[10], Result(), Result(1), Result(2), Result(3), Result(4), Result(0, 0, 2), Result(1, 1, 0, true) })
        {
            foreach (uint cmd in new[] { 0u, 720899u, 720900u })
            {
                object step = NewStep(0, cmd, body);
                Observe("round-complete", () => Call(Replay, "HasCompleteRoundResult", null, step));
                Observe("fight-ack", () => Call(Replay, "IsSuccessfulFightAck", null, step));
            }
            Observe("local-stop", () => Call(Replay, "CreateLocalStopResult", null, body, 123u));
            Observe("mirror-result", () => Call(Perspective, "MirrorResult", null, body));
        }
        for (int finished = 0; finished <= 255; finished++)
            foreach (byte canCombat in new byte[] { 0, 1, 255 })
                Observe("result-flags:" + finished + ":" + canCombat, () => Call(Perspective, "MirrorResult", null, Result((byte)finished, canCombat, 3, true)));
        var stop = (byte[])Call(Replay, "CreateLocalStopResult", null, Result(1), 123u)!;
        Check(stop.Length == 63 && stop[6] == 3 && BinaryPrimitives.ReadUInt32BigEndian(stop) == 123 && BinaryPrimitives.ReadUInt32BigEndian(stop.AsSpan(7)) == 123456, "local stop frame content");
    }

    private static void CheckPlansAndTransforms()
    {
        object start = NewStep(100, 720897, Start(), 12), round = NewStep(1000, 720900, Result()), finish = NewStep(5000, 720900, Result(1));
        object ready = NewStep(200, 720898, []), ack = NewStep(210, 720899, new byte[10]), other = NewStep(220, 1, []);
        object plan = NewPlan(start, ready, ack, other, round, NewStep(1100, 720903, []), finish, NewStep(5010, 720927, []), start, round);
        foreach (int index in new[] { int.MinValue, -1, 0, 1, 3, 4, 6, 7, 8, 9, 10, int.MaxValue })
        {
            Observe("slice:" + index, () => Call(Plan, "SliceBattle", plan, index));
            Observe("next:" + index, () => Call(Plan, "NextRound", plan, index));
            Observe("delay:" + index, () => Call(Plan, "DelayBefore", plan, index));
            Observe("segments:" + index, () => Call(Replay, "Segments", null, plan, index));
            Observe("script:" + index, () => Call(Replay, "Script", null, plan, index));
            Observe("recorder:" + index, () => Call(Replay, "RecorderUin", null, plan, index));
            Observe("mirror-plan:" + index, () => Call(Perspective, "MirrorBattle", null, plan, index));
            foreach (int mode in new[] { 0, 1, 8, 255 }) Observe("display:" + index + ":" + mode, () => Call(Display, "ApplyMode", null, plan, index, mode));
        }
        Same(Call(Plan, "FirstStart", plan), 0, "first start");
        Same(Call(Plan, "FirstStart", NewPlan()), -1, "empty plan");
        Same(Call(Plan, "ResumeAfter", plan, round), 5, "resume follows identical round");
        Same(Call(Plan, "ResumeAfter", plan, (object?)null), 0, "resume from beginning");
        Same(Call(Plan, "ResumeAfter", plan, NewStep(1000, 720900, Result())), -1, "resume keeps body identity");
        var slice = Call(Plan, "SliceBattle", plan, 0)!;
        Same(Get(slice, "Steps"), Frames(start, ready, ack, round, ((IList)Get(plan, "Steps")!)[5]!, finish), "slice filters frames and ends at finish");
        Func<byte[], bool> ended = body => body.Length >= 7 && body[6] != 0;
        object segments = Call(Replay, "Segments", null, plan, 0)!;
        Observe("finish-segment", () => Call(Replay, "FinishSegment", null, segments, ended));
        foreach (var frames in new[] { Frames(), Frames(start), Frames(round, finish), Frames(start, ready) })
        {
            Observe("has-finish", () => Call(Replay, "HasFinish", null, frames, ended));
            Observe("has-finish-null", () => Call(Replay, "HasFinish", null, frames, null));
        }
        int callbacks = 0;
        Func<byte[], bool> predicate = _ => { callbacks++; return true; };
        Check(!(bool)Call(Plan, "IsFinish", null, start, predicate)! && callbacks == 0, "non-round does not invoke callback");
        Check((bool)Call(Plan, "IsFinish", null, round, predicate)! && callbacks == 1, "round invokes callback");
        foreach (int mode in Enumerable.Range(-512, 1024).Concat(new[] { int.MinValue, int.MaxValue }))
            Observe("normalize:" + mode, () => Call(Display, "NormalizeMode", null, mode));
        foreach (byte first in new byte[] { 0, 3, 9, 17, 21, 255 })
            foreach (byte second in new byte[] { 0, 3, 9, 17, 21, 255 })
                foreach (int tail in new[] { 0, 167, 168, 169 })
                    Observe("mirror-start-types", () => Call(Perspective, "MirrorStart", null, Start(first, second, tail: tail)));
        foreach ((uint first, uint second) in new[] { (0u, 0u), (0u, 1u), (1u, 0u), (1u, 1u), (uint.MaxValue, 1u) })
            Observe("mirror-start-ids", () => Call(Perspective, "MirrorStart", null, Start(self: first, rival: second)));
        byte[] valid = Start();
        for (int length = 0; length < valid.Length; length++)
        {
            byte[] truncated = valid[..length];
            Observe("truncated-mirror:" + length, () => Call(Perspective, "MirrorStart", null, truncated));
            Observe("truncated-display:" + length, () => Call(Display, "ApplyMode", null, NewPlan(NewStep(0, 720897, truncated)), 0, 0));
        }
        var random = new Random(7891);
        for (int sample = 0; sample < 120; sample++)
        {
            var entries = Enumerable.Range(0, random.Next(1, 30)).Select(i => NewStep(random.Next(-1000, 6000), new uint[] { 1, 720897, 720898, 720899, 720900, 720903, 720904, 720927, 720994 }[random.Next(9)], i % 3 == 0 ? Result((byte)(i % 4)) : new byte[i % 12])).ToArray();
            object samplePlan = NewPlan(entries); int index = random.Next(-1, entries.Length + 1);
            Observe("random-slice:" + sample, () => Call(Plan, "SliceBattle", samplePlan, index));
            Observe("random-script:" + sample, () => Call(Replay, "Script", null, samplePlan, index));
            Observe("random-segments:" + sample, () => Call(Replay, "Segments", null, samplePlan, index));
        }
    }

    private static void CheckSignals()
    {
        Type type = Replay.GetNestedType("ReplayStartSignal", All) ?? T("InGameReplay+ReplayCompletionSignal");
        MethodInfo arm = Method(type, "ArmInvitation"), frame = Method(type, "OnClientFrame");
        Task Decision(object signal) => (Task)(type.GetProperty("Decision", All)?.GetValue(signal) ?? Invoke(type.GetMethod("syy0ZXO4cj3", All)!, signal))!;
        Task Started(object signal) => (Task)(type.GetProperty("BattleStarted", All)?.GetValue(signal) ?? Invoke(type.GetMethod("jpq0ZQNtFNS", All)!, signal))!;
        for (int sequence = 0; sequence < 2401; sequence++)
        {
            object signal = Activator.CreateInstance(type, true)!;
            Task decision = Decision(signal), started = Started(signal);
            Check((decision.CreationOptions & TaskCreationOptions.RunContinuationsAsynchronously) != 0 && (started.CreationOptions & TaskCreationOptions.RunContinuationsAsynchronously) != 0, "signal continuations remain asynchronous");
            int code = sequence; bool armed = false, sawStart = false; int? result = null;
            for (int index = 0; index < 4; index++)
            {
                int action = code % 7; code /= 7;
                if (action == 0) { Invoke(arm, signal); armed = true; }
                else
                {
                    uint cmd = action == 1 ? 720897u : action == 6 ? 1u : 721156u;
                    byte[] body = action == 5 ? [] : new byte[] { 0, 0, 0, (byte)(action - 1) };
                    Invoke(frame, signal, cmd, body);
                    if (action == 1) { result ??= 0; sawStart = true; }
                    if (armed && action is 2 or 3) result ??= action - 1;
                }
                Check(decision.IsCompleted == result.HasValue && started.IsCompleted == sawStart, "signal sequence completion");
                int? actual = decision.IsCompleted ? Convert.ToInt32(Get(decision, "Result")) : null;
                Check(actual == result, "signal first result wins");
                Observe("signal:" + sequence + ":" + index, () => new { result = actual, started = started.IsCompleted });
            }
        }
        for (int iteration = 0; iteration < 20; iteration++)
        {
            object signal = Activator.CreateInstance(type, true)!; Invoke(arm, signal);
            Parallel.For(0, 60, i => Invoke(frame, signal, i % 3 == 0 ? 720897u : 721156u, new byte[] { 0, 0, 0, (byte)(i % 2 + 1) }));
            Task decision = Decision(signal);
            Check(decision.IsCompletedSuccessfully && Started(signal).IsCompletedSuccessfully && Convert.ToInt32(Get(decision, "Result")) is >= 0 and <= 2, "concurrent signal completes once");
        }
    }

    private static void CheckCommands()
    {
        Type type = Replay.GetNestedType("ReplayCommandTracker", All) ?? T("InGameReplay+ReplayRoundCounter");
        foreach (uint command in new uint[] { 0, 720897, 720898, 720900, 720902, uint.MaxValue })
        {
            object tracker = Activator.CreateInstance(type, true)!;
            Observe("command-initial", () => Call(type, "TryObserveNew", tracker, command));
            Call(type, "OnClientCommand", tracker, command); Call(type, "OnClientCommand", tracker, command);
            Observe("command-first", () => Call(type, "TryObserveNew", tracker, command));
            Observe("command-second", () => Call(type, "TryObserveNew", tracker, command));
            Call(type, "OnClientCommand", tracker, command);
            Observe("command-mark", () => Call(type, "MarkCurrent", tracker, command));
            Observe("command-after-mark", () => Call(type, "TryObserveNew", tracker, command));
        }
        object counter = Activator.CreateInstance(type, true)!;
        MethodInfo receive = Method(type, "OnClientCommand");
        Parallel.For(0, 2000, i => Invoke(receive, counter, i % 2 == 0 ? 720898u : 720902u));
        int[] received = (int[])Field(type, "_received", "eN00UHkqJXT").GetValue(counter)!;
        Same(received, new[] { 1000, 1000 }, "concurrent commands counted atomically");
        foreach (uint command in new[] { 720898u, 720902u })
        {
            Check((bool)Call(type, "TryObserveNew", counter, command)!, "new command observed");
            Check(!(bool)Call(type, "TryObserveNew", counter, command)!, "command observation consumed");
        }
        received[0] = int.MaxValue;
        Call(type, "MarkCurrent", counter, 720898u); Invoke(receive, counter, 720898u);
        Check(received[0] == int.MinValue && (bool)Call(type, "TryObserveNew", counter, 720898u)!, "counter wrap remains observable");
    }

    private static void CheckFeeds(string root)
    {
        string file = Path.Combine(root, "fixture.jsonl");
        string Row(int ts, uint command, byte[] body) => JsonSerializer.Serialize(new { ts, cmd = "0x" + command.ToString("X"), dir = "r", hex = Convert.ToHexString(body), uin = 77, serial = 5 });
        var rows = new List<string> { "", " ", "invalid", "[]", "null", "{}", "{\"cmd\":1,\"dir\":\"r\",\"hex\":\"\"}", "{\"cmd\":\"0x1\",\"dir\":\"s\",\"hex\":\"\"}", "{\"cmd\":null,\"dir\":\"r\",\"hex\":null}", "{\"cmd\":\"0x1\",\"dir\":\"r\",\"hex\":\"G\"}", Row(-3, 720897, Start()), Row(-2, 720898, []), Row(-1, 720900, Result(1)), Row(-4, 720897, [0, 0, 0, 1]) };
        File.WriteAllLines(file, rows);
        var feed = Call(Feed, "Load", null, file)!;
        Check(Equals(Get(feed, "Path"), file), "feed keeps caller path");
        Same(Get(feed, "Count"), 5, "invalid JSONL entries skipped");
        Observe("feed-items", () => Call(Feed, "ItemsForDump", feed));
        Observe("loaded-plan", () => Call(Plan, "Load", null, file));
        foreach (double speed in new[] { -1.0, 0, 0.5, 1, 2, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            Call(Feed, "SetSpeed", feed, speed);
            Observe("speed:" + speed, () => ((double)Get(feed, "Speed")!).ToString("R", System.Globalization.CultureInfo.InvariantCulture));
        }
        foreach (int capacity in new[] { 0, 1, 20, 64, 512 })
        {
            feed = Call(Feed, "Load", null, file)!;
            nint buffer = Marshal.AllocHGlobal(512);
            try
            {
                for (int index = 0; index < 7; index++)
                {
                    int count = (int)Call(Feed, "Fill", feed, buffer, capacity)!;
                    byte[] bytes = new byte[Math.Max(0, count)]; if (count > 0) Marshal.Copy(buffer, bytes, 0, count);
                    Observe("fill:" + capacity + ":" + index, () => new { count, bytes, index = Get(feed, "Index"), position = Get(feed, "PositionMs"), duration = Get(feed, "DurationMs"), finished = Get(feed, "Finished") });
                }
            }
            finally { Marshal.FreeHGlobal(buffer); }
            Call(Feed, "Restart", feed);
            Same(Get(feed, "Index"), 0, "restart resets cursor");
            Observe("null-buffer", () => Call(Feed, "Fill", feed, IntPtr.Zero, 512));
        }
        File.WriteAllText(file, Row(int.MaxValue, 720900, Result()));
        CheckFirstBattle(file, -1, "no opening");
        feed = Call(Feed, "Load", null, file)!;
        nint pendingBuffer = Marshal.AllocHGlobal(512);
        try { Same(Call(Feed, "Fill", feed, pendingBuffer, 512), 0, "future frame waits"); }
        finally { Marshal.FreeHGlobal(pendingBuffer); }
        File.WriteAllText(file, ""); feed = Call(Feed, "Load", null, file)!;
        CheckFirstBattle(file, -1, "empty recording");
        Same(Get(feed, "DurationMs"), 0, "empty duration"); Same(Get(feed, "PositionMs"), 0, "empty position");
        Observe("missing-feed", () => Call(Feed, "Load", null, Path.Combine(root, "missing.jsonl")));

        File.WriteAllLines(file,
        [
            Row(0, 720897, [0, 0, 0, 1]),
            Row(10, 720898, []),
            Row(20, 720897, Start()),
            Row(30, 720900, Result(1))
        ]);
        CheckFirstBattle(file, 1, "opening after lead-in");
    }

    private static void CheckFirstBattle(string file, int expectedStart, string scenario)
    {
        object legacyPlan = Call(Plan, "Load", null, file)!;
        int legacyStart = (int)Call(Plan, "FirstStart", legacyPlan)!;
        MethodInfo? load = Plan.GetMethod("LoadFirstBattle", All);
        object plan = legacyPlan;
        int start = legacyStart;
        if (load != null)
        {
            Check(load.IsStatic && load.ReturnType == typeof(ValueTuple<,>).MakeGenericType(Plan, typeof(int)),
                "LoadFirstBattle returns (ReplayPlan, int)");
            var loaded = (ITuple)Invoke(load, null, [file])!;
            plan = loaded[0]!;
            start = (int)loaded[1]!;
        }
        Same(start, legacyStart, scenario + ": opening matches legacy");
        Same(start, expectedStart, scenario + ": expected opening index");
        Same(plan, legacyPlan, scenario + ": loaded frames match legacy");

        MethodInfo? perspective = Plan.GetMethod("WithPerspective", All);
        if (perspective != null)
            Check(!perspective.IsStatic && perspective.ReturnType == Plan, "WithPerspective returns ReplayPlan");

        object? original = Snapshot(plan);
        object normal = perspective == null ? plan : Invoke(perspective, plan, [start, false])!;
        Same(Snapshot(normal), original, scenario + ": normal perspective preserves frames");
        Same(Snapshot(plan), original, scenario + ": normal perspective leaves source intact");
        if (start < 0)
            return;

        object expectedMirror = Call(Perspective, "MirrorBattle", null, legacyPlan, legacyStart)!;
        object mirrored = perspective == null
            ? expectedMirror
            : Invoke(perspective, plan, [start, true])!;
        Same(mirrored, expectedMirror, scenario + ": mirrored frames match legacy");
        Check(JsonSerializer.Serialize(Snapshot(mirrored)) != JsonSerializer.Serialize(original),
            scenario + ": mirror changes the asymmetric fixture");
        Same(Snapshot(plan), original, scenario + ": mirroring leaves source frames and payloads intact");
    }
}

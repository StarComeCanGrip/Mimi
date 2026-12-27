using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using MxClient.Core.Combat;

internal static class DualAdviceChecks
{
    private static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    internal static void Run(AdviceBoard board)
    {
        var enemy = board.Rival[0] with { Slot1 = board.Mine[0].Slot1 };
        board = board with { Rival = [enemy] };
        using var callbacks = new BlockingCollection<Action>();
        using var turns = new BlockingCollection<AdviceBoard>();
        using var plans = new BlockingCollection<(CancellationToken Token, TaskCompletionSource<string?> Reply)>();
        int refreshes = 0;
        using var session = new AdviceSession((input, _) =>
        {
            turns.Add(input);
            return Task.FromResult<BattleAdvice?>(new BattleAdvice(1, "先手"));
        }, callbacks.Add, () => refreshes++, plan: (_, token) =>
        {
            var reply = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
            plans.Add((token, reply));
            return reply.Task;
        }, debounceMs: 0);
        static T Take<T>(BlockingCollection<T> q) => q.TryTake(out var x, 4000) ? x : throw new TimeoutException();
        void Turn(AdviceBoard position, string? expected)
        {
            session.Update(position);
            Check(Take(turns).OpeningPlan == expected, "实时端收到过期策略");
            while (session.WaitingForModel) Take(callbacks)();
            Check(session.Update(position)?.Slot == 1, "实时选招必须独立完成");
        }

        Turn(board, null);
        var initial = Take(plans);
        Check(session.Planning && !session.WaitingForModel, "全局请求不阻塞执行");
        session.Pause();
        initial.Reply.SetResult("留一号反制");
        Take(callbacks)();
        Check(refreshes == 1, "策略完成不得重选或重复触发操作");
        Turn(board with { Round = 2 }, "留一号反制");
        var empty = board with { Round = 3, Rival = [enemy with { Slot1 = enemy.Slot1! with { Pp = 0 } }] };
        Turn(empty, null);
        Check(!session.Planning && plans.Count == 0, "PP耗空立即失效，短时间变化合并");
        Turn(empty with { Round = 4 }, null);
        var late = Take(plans);
        late.Reply.SetResult("失效计划");
        var delayed = Take(callbacks);
        var revealed = board with { Round = 5, Rival = [enemy with { Slot2 = board.Mine[0].Slot2 }] };
        Turn(revealed, null);
        var fresh = Take(plans);
        Check(late.Token.IsCancellationRequested, "新技能使旧计划失效");
        fresh.Reply.SetResult("新技能方案");
        Take(callbacks)();
        delayed();
        Turn(revealed with { Round = 6 }, "新技能方案");
        var newBattle = revealed with { BattleStart = board.BattleStart.AddMinutes(1) };
        Turn(newBattle, null);
        var last = Take(plans);
        session.Update(null);
        Check(last.Token.IsCancellationRequested && !session.Planning, "战斗结束清空计划");
        last.Reply.SetResult("不能跨局");
        Take(callbacks)();

        var stalled = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var slow = new AdviceSession((_, _) => Task.FromResult<BattleAdvice?>(new(1, "先手")),
            callbacks.Add, () => { }, plan: (_, _) => stalled.Task, debounceMs: 0);
        slow.Update(board);
        while (slow.WaitingForModel) Take(callbacks)();
        Check(slow.Update(board)?.Slot == 1 && slow.Planning, "全局持续推理不影响已选动作");
        slow.Pause();
        Check(slow.Planning, "提交后全局端继续工作");
        slow.ObserveState(new BattleSnapshot { InBattle = false, State = new CombatModel().State });
        Take(callbacks)();
        Check(!slow.Planning, "结束对局时停止全局推理");
        CheckTerminal(board);
        Console.WriteLine("双路并发、策略更新、按状态取消、high 推理参数及两种外部终端协议通过。");
    }

    private static void CheckTerminal(AdviceBoard board)
    {
        string exe = Path.ChangeExtension(typeof(DualAdviceChecks).Assembly.Location, ".exe");
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, JsonSerializer.Serialize(new
            {
                turn = new { file = exe, args = new[] { "--terminal-test", "参数 含空格" } },
                strategy = new { file = exe, args = new[] { "--terminal-test", "prompt" }, format = "prompt" }
            }));
            var providers = AdviceProviders.Load(path);
            using var timeout = new CancellationTokenSource(8000);
            var turn = providers.DecideAsync(board, timeout.Token);
            var plan = providers.PlanAsync(board, timeout.Token);
            Task.WhenAll((Task)turn, plan).GetAwaiter().GetResult();
            Check(turn.Result is { Slot: 1, Reason: "合法选招" } && plan.Result == "先防控再进攻", "终端输入输出");
            File.WriteAllText(path, """{"turn":{"file":"relative.exe"}}""");
            try { AdviceProviders.Load(path); throw new InvalidOperationException("错误配置不可回落到其他服务"); }
            catch (AdviceFailure) { }
        }
        finally { File.Delete(path); }
    }

    internal static void Terminal(string arg)
    {
        Console.InputEncoding = Console.OutputEncoding = new UTF8Encoding(false);
        string input = Console.In.ReadToEnd();
        Check(Environment.GetEnvironmentVariable("MIMI_REASONING_EFFORT") == "high", "外部终端应收到 high");
        if (arg == "prompt")
        {
            Check(input.Contains("全局模式。只输出 plan") && input.Contains("MirrorPairs"), "全局文本模式");
            Console.WriteLine("""{"plan":"先防控再进攻"}""");
            return;
        }
        using var json = JsonDocument.Parse(input);
        var root = json.RootElement;
        Check(arg == "参数 含空格" && root.GetProperty("version").GetInt32() == 1 &&
            root.GetProperty("reasoningEffort").GetString() == "high" &&
            root.GetProperty("role").GetString() == "turn" &&
            root.GetProperty("context").GetProperty("MirrorPairs").GetArrayLength() == 1 &&
            root.GetProperty("schema").GetProperty("properties").GetProperty("slot").GetProperty("enum")[0].GetInt32() == 1,
            "实时 JSON 模式");
        Console.WriteLine("""{"slot":1,"reason":"合法选招"}""");
    }
}

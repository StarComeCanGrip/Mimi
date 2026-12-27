using System.Collections.Concurrent;
using MxClient.Core.Combat;

internal static class AdviceSessionLifecycleChecks
{
    internal static void Run(CombatCatalog catalog)
    {
        var state = new CombatModel().State;
        state.StartedAt = new DateTime(2026, 1, 1);
        state.Round = 1;
        state.Bar = CombatBar.From(17);
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        var mine = new SpiritState { Index = 1, Id = 108, Hp = 500, MaxHp = 500 };
        mine.SkillIds[0] = 19;
        mine.SkillIds[1] = 22;
        mine.SetKnownPp(0, 3);
        mine.SetKnownPp(1, 3);
        state.MySpirits.Add(mine);
        state.RivalSpirits.Add(new SpiritState { Index = 1, Id = 108, Hp = 500, MaxHp = 500 });
        var board = AdviceBoard.Capture(state, catalog, new BattleAdvice(1, "本地选招"));
        CheckLifecycle(board);
        CheckAnimation(board);
        CheckAnimationBudget(board);
        CheckSettlement(catalog);
        CheckPauseAndResume(board);
        CheckTimeout(board);
        CheckStalledRequest(board);
        DualAdviceChecks.Run(board);
    }

    private static void CheckStalledRequest(AdviceBoard board)
    {
        using var callbacks = new BlockingCollection<Action>();
        var stalled = new TaskCompletionSource<BattleAdvice?>(TaskCreationOptions.RunContinuationsAsynchronously);
        int failures = 0;
        using var session = new AdviceSession((input, _) => input.Round == board.Round ? stalled.Task :
            Task.FromResult<BattleAdvice?>(new BattleAdvice(2, "新回合")), callbacks.Add, () => { }, () => failures++, timeoutMs: 250);
        session.Update(board);
        Take(callbacks)();
        Check(failures == 1 && !session.WaitingForModel, "模型不响应取消也能结束等待");
        var next = board with { Round = board.Round + 1 };
        session.Update(next);
        Take(callbacks)();
        stalled.SetResult(new BattleAdvice(1, "过期结果"));
        Check(session.Update(next)?.Slot == 2 && failures == 1, "挂起请求不占用下一回合或覆盖新建议");
    }

    private static void CheckAnimation(AdviceBoard board)
    {
        using var callbacks = new BlockingCollection<Action>();
        using var requests = new BlockingCollection<Request>();
        int refreshes = 0;
        using var session = new AdviceSession((input, token) =>
        {
            var request = new Request(input, token);
            requests.Add(request);
            return request.Reply.Task.WaitAsync(token);
        }, callbacks.Add, () => refreshes++);

        Check(session.Update(board, preview: true) == null, "动画中只推理，不展示可点击的动作");
        var early = Take(requests);
        early.Reply.SetResult(new BattleAdvice(2, "动画期先算"));
        Take(callbacks)();
        Check(session.Update(board, preview: true) == null && refreshes == 0, "预推理完成不触发点选");
        var opened = board with { AllowedSlots = [2], Local = new BattleAdvice(2, "本地显示更新") };
        Check(session.Update(opened) is { Slot: 2, FromCodex: true } && !session.WaitingForModel && requests.Count == 0,
            "其他技能格变化不影响合法预选，直接复用建议");

        var next = board with { Round = board.Round + 1 };
        session.Update(next, preview: true);
        var pending = Take(requests);
        Check(pending.Board.OpeningPlan == null && session.Update(next) == null && !pending.Token.IsCancellationRequested,
            "开栏不打断同局面在途请求，无全局端时独立选招");
        pending.Reply.SetResult(new BattleAdvice(2, "开栏后返回"));
        Take(callbacks)();
        Check(refreshes == 1 && session.Update(next)?.Slot == 2, "推理跨过动画仍正常显示");

        var third = next with { Round = next.Round + 1 };
        session.Update(third, preview: true);
        var stale = Take(requests);
        stale.Reply.SetResult(new BattleAdvice(2, "过期判断"));
        Take(callbacks)();
        var changed = third with { Mine = [third.Mine[0] with { Hp = 10 }] };
        Check(session.Update(changed) == null && session.Update(changed) == null && !session.WaitingForModel && requests.Count == 0,
            "开栏前血量发生变化时丢弃缓存，立即用本地判断，不重发");

        var fourth = third with { Round = third.Round + 1 };
        session.Update(fourth, preview: true);
        var failed = Take(requests);
        failed.Reply.SetResult(null);
        Take(callbacks)();
        Check(session.Update(fourth) == null && !session.WaitingForModel && requests.Count == 0,
            "预推理失败时开栏不重发");

        var fifth = fourth with { Round = fourth.Round + 1 };
        session.Update(fifth, preview: true);
        var obsolete = Take(requests);
        var newWeather = fifth with { Weather = fifth.Weather + 1 };
        Check(session.Update(newWeather) == null && obsolete.Token.IsCancellationRequested && !session.WaitingForModel,
            "开栏时天气已变化，取消不再适用的在途请求，不等第二次推理");
        Take(callbacks)();
        Check(session.Update(newWeather) == null && requests.Count == 0 && refreshes == 1, "取消后回调不能覆盖本地选招");
    }

    private static void CheckAnimationBudget(AdviceBoard board)
    {
        using var callbacks = new BlockingCollection<Action>();
        using var requests = new BlockingCollection<Request>();
        using var session = new AdviceSession((input, token) =>
        {
            var request = new Request(input, token);
            requests.Add(request);
            return request.Reply.Task.WaitAsync(token);
        }, callbacks.Add, () => { }, timeoutMs: 150);
        session.Update(board, preview: true);
        var pending = Take(requests);
        Check(!pending.Token.WaitHandle.WaitOne(300), "长动画不消耗开栏后的请求超时预算");
        Check(session.Update(board) == null && !pending.Token.IsCancellationRequested && requests.Count == 0,
            "长动画后继续原请求，不重发");
        Check(pending.Token.WaitHandle.WaitOne(2000), "开栏后才启动普通请求超时保护");
        Take(callbacks)();
        Check(!session.WaitingForModel && requests.Count == 0, "跨动画的请求只超时一次");
    }

    private static void CheckLoading(CombatCatalog catalog, BattleSnapshot loading, Func<BattleSnapshot> open)
    {
        Check(loading.Phase == DecisionPhase.Loading && loading.PreviewOnly && loading.DecisionOpenedAtMs == null &&
            BattleAdvisor.CanPlan(loading) && !BattleAdvisor.CanChoose(loading), "加载时允许规划但不开放选招");
        using var callbacks = new BlockingCollection<Action>();
        using var requests = new BlockingCollection<Request>();
        using var session = new AdviceSession((input, token) =>
        {
            var request = new Request(input, token);
            requests.Add(request);
            return request.Reply.Task.WaitAsync(token);
        }, callbacks.Add, () => throw new InvalidOperationException("加载时不能发布建议"),
            plan: (_, _) => Task.FromResult<string?>("优先防控"), debounceMs: 0);
        var opening = AdviceBoard.Capture(loading.State, catalog, null);
        Check(session.Update(opening, loading.PreviewOnly) == null, "开战数据到达即请求首招");
        var early = Take(requests);
        Check(early.Board.Round == 0 && early.Board.OpeningPlan == null && early.Board.Allows(1) &&
            early.Board.Mine[0].Slot1?.Pp == 5 && early.Board.Rival[0].Hp == 420, "加载请求包含首发和真实技能PP");
        var choice = new BattleAdvice(1, "首招");
        early.Reply.SetResult(choice);
        while (session.WaitingForModel || session.Planning) Take(callbacks)();
        Check(session.Update(opening, loading.PreviewOnly) == null, "加载期重复快照不显示缓存动作");
        var gate = new AdviceActionGate();
        gate.TryClick(loading, choice, false, 10, _ => throw new InvalidOperationException("加载期禁止点击"));
        var ready = open();
        var board = AdviceBoard.Capture(ready.State, catalog, null);
        Check(BattleAdvisor.CanChoose(ready) && ready.DecisionOpenedAtMs == 100 &&
            session.Update(board, ready.PreviewOnly) is { Slot: 1, FromCodex: true } && requests.Count == 0,
            "开栏复核加载期的首招和计划，不重复调用");
        session.Update(board with { Round = 1 }, preview: true);
        var next = Take(requests);
        Check(next.Board.OpeningPlan == "优先防控", "加载期制定的计划经复核后供后续回合使用");
        next.Reply.SetResult(null);
        Take(callbacks)();
    }

    private static void CheckSettlement(CombatCatalog catalog)
    {
        var model = new CombatModel();
        var rules = new CombatRules(model);
        var broadcast = new BattleBroadcast();
        var start = new StartResponse { CombatType = 17, CanCombat = 17 };
        start.MyInfo.Id = 10001;
        start.RivalInfo.Id = 10002;
        start.MyInfo.CIndex = start.RivalInfo.CIndex = 1;
        var actor = new SpiritInfo { Index = 1, Id = 108, Level = 100, MaxHp = 500, CurHp = 400 };
        actor.Skills.Add(new SpiritSkillInfo(19, 5, 0));
        start.MyInfo.Spirits.Add(actor);
        start.RivalInfo.Spirits.Add(new SpiritInfo { Index = 1, Id = 108, Level = 100, MaxHp = 500, CurHp = 420 });
        CombatRound.Start(model, rules, broadcast, start, catalog);
        BattleSnapshot Capture() => BattleSnapshotBuilder.Capture(model, rules, broadcast, true, 1, 200);
        CheckLoading(catalog, Capture(), () =>
        {
            CombatRound.Ready(model, rules, broadcast, catalog, 100);
            return Capture();
        });
        model.NoteSkillSent(19, 1);
        Check(!BattleAdvisor.CanPlan(Capture()), "仅提交技能尚未结算时不预测下一轮");
        model.NoteActionAck(1, 1, 1, 4);
        var result = new FightResult { Round = 1, CombatResInfo = new CombatResultInfo { CanCombat = 17 } };
        result.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, new AttackResInfo
        {
            OffenseId = model.MyUin, OffenseIndex = 1, DefenseId = model.RivalUin, DefenseIndex = 1, SkillId = 19, SkillType = 1
        }));
        result.Blocks.Add(new FightBlock(0, FightBlockKind.Result, result.CombatResInfo));
        Check(CombatRound.ReceiveReport(model, rules, broadcast, result, catalog, null), "完整战报结算");
        var preview = Capture();
        Check(preview.State.Round == 1 && preview.State.MyActive?.KnownPpAt(0) == 4 && BattleAdvisor.CanPlan(preview) &&
            !BattleAdvisor.CanChoose(preview), "收到战报即按结算后的PP推理，无需等待Ready");
        var gate = new AdviceActionGate();
        using var callbacks = new BlockingCollection<Action>();
        var logs = new List<string>();
        int calls = 0;
        using var session = new AdviceSession((input, token) =>
        {
            Interlocked.Increment(ref calls);
            return Task.FromResult<BattleAdvice?>(new BattleAdvice(1, "提前返回"));
        }, callbacks.Add, () => throw new InvalidOperationException("动画期间不得触发点选"), report: logs.Add);
        session.Update(AdviceBoard.Capture(preview.State, catalog, null), preview: true);
        Take(callbacks)();
        Take(callbacks)();
        var choice = new BattleAdvice(1, "提前返回", true);
        gate.TryClick(preview, choice, false, 1000, _ => throw new InvalidOperationException("动画期间不应点选"));
        CombatRound.Ready(model, rules, broadcast, catalog, 13000);
        CombatRound.Ready(model, rules, broadcast, catalog, 13500);
        var ready = Capture();
        Check(ready.State.Round == preview.State.Round && BattleAdvisor.CanChoose(ready) &&
            preview.DecisionOpenedAtMs == null && ready.DecisionOpenedAtMs == 13000, "重复Ready不重置开栏时刻");
        var directGate = new AdviceActionGate();
        int selected = 0;
        for (int tick = 13000; tick <= 14000; tick += 250)
        {
            var cached = session.Update(AdviceBoard.Capture(ready.State, catalog, null));
            directGate.TryClick(ready, cached, session.WaitingForModel, tick, action =>
            {
                Check(tick == 13000 && action.Skill == 19, "首个可点时刻执行预选");
                selected++;
                return MxClient.Core.Behavior.Recovered.CombatBarClickResult.Clicked;
            });
        }
        Check(selected == 1 && calls == 1 && !session.WaitingForModel && logs.Count(line => line.StartsWith("正在请求")) == 1 &&
            logs.Any(line => line.Contains("直接使用预选")), "动画结算到重复开栏只请求一次、点一次");
        var fallback = new BattleAdvice(1, "本地兜底");
        gate.TryClick(ready, fallback, true, 14000, _ => throw new InvalidOperationException("动画时间不应抵扣选招预算"));
        gate.TryClick(ready, fallback, true, 25999, _ => throw new InvalidOperationException("开栏后应优先等模型"));
        int clicks = 0;
        gate.TryClick(ready, choice, false, 25999, _ => { clicks++; return MxClient.Core.Behavior.Recovered.CombatBarClickResult.Clicked; });
        Check(clicks == 1, "动画12秒加开栏近13秒，接近25秒返回的模型建议仍可执行");
        var lateGate = new AdviceActionGate();
        lateGate.TryClick(ready, fallback, true, 26000, _ => { clicks++; return MxClient.Core.Behavior.Recovered.CombatBarClickResult.Clicked; });
        Check(clicks == 2, "即便首次可点选检查延后，兜底也按实际开栏时刻计时");
        Check(CombatRound.ReceiveReport(model, rules, broadcast, new FightResult { Round = 2 }, catalog, null) &&
            !BattleAdvisor.CanPlan(Capture()), "分片未齐不得提前按旧局面推理");
    }

    private static void CheckPauseAndResume(AdviceBoard board)
    {
        using var callbacks = new BlockingCollection<Action>();
        using var requests = new BlockingCollection<Request>();
        int refreshes = 0;
        using var session = new AdviceSession((input, token) =>
        {
            var request = new Request(input, token);
            requests.Add(request);
            return request.Reply.Task.WaitAsync(token);
        }, callbacks.Add, () => refreshes++);

        session.Update(board);
        var interrupted = Take(requests);
        session.Pause();
        Check(interrupted.Token.IsCancellationRequested && !session.WaitingForModel,
            "Pausing must immediately clear the pending recommendation.");

        session.Update(board);
        var resumed = Take(requests);
        Take(callbacks)();
        Check(session.WaitingForModel && refreshes == 0,
            "The cancelled callback must leave the resumed request pending.");

        resumed.Reply.SetResult(new BattleAdvice(2, "恢复后选招"));
        Take(callbacks)();
        Check(!session.WaitingForModel && refreshes == 1 && session.Update(board) is { Slot: 2 },
            "The same turn must accept a fresh recommendation after resuming.");

        var next = board with { Round = board.Round + 1 };
        session.Update(next);
        var active = Take(requests);
        session.SuspendPresentation();
        active.Reply.SetResult(new BattleAdvice(1, "刷新中返回"));
        Take(callbacks)();
        Check(!active.Token.IsCancellationRequested && refreshes == 1 && session.Update(next) is { Slot: 1, FromCodex: true } && requests.Count == 0,
            "短暂隐藏时不刷新或取消，恢复同回合后复用通过合法性检查的建议");
    }

    private static void CheckLifecycle(AdviceBoard board)
    {
        using var callbacks = new BlockingCollection<Action>();
        using var requests = new BlockingCollection<Request>();
        int refreshes = 0;
        int failures = 0;
        using var session = new AdviceSession((input, token) =>
        {
            var request = new Request(input, token);
            requests.Add(request);
            return request.Reply.Task;
        }, callbacks.Add, () => refreshes++, () => failures++);

        session.Update(board);
        var opening = Take(requests);
        var changedRival = board.Rival.ToArray();
        changedRival[0] = changedRival[0] with { ImmuneStatus = 1 };
        var changed = board with { Rival = changedRival };
        Check(session.Update(changed) == null && !opening.Token.IsCancellationRequested && changed.Allows(2),
            "同回合对手免疫变化保留在途请求，选招格仍开放");
        opening.Reply.SetResult(new BattleAdvice(2, "旧免疫条件"));
        Take(callbacks)();
        Check(refreshes == 1 && failures == 0 && session.Update(changed) == null && requests.Count == 0,
            "回调按最新免疫条件拒绝仍在允许列表中的旧建议，并刷新本地判断");

        var next = changed with { Round = board.Round + 1 };
        session.Update(next);
        var accepted = Take(requests);
        Check(accepted.Board.OpeningPlan == null, "失效回复里的计划不能进入下一回合");
        accepted.Reply.SetResult(new BattleAdvice(2, "有效计划"));
        Take(callbacks)();

        var third = next with { Round = next.Round + 1 };
        session.Update(third);
        var queued = Take(requests);
        Check(queued.Board.OpeningPlan == null, "实时端无权改写全局计划");
        queued.Reply.SetResult(new BattleAdvice(1, "上一局排队回调"));
        var lateCallback = Take(callbacks);

        var newBattle = board with { BattleStart = board.BattleStart.AddMinutes(1) };
        session.Update(newBattle);
        var fresh = Take(requests);
        Check(fresh.Board.OpeningPlan == null, "相同阵容进入新对局时清空计划");
        fresh.Reply.SetResult(new BattleAdvice(2, "新局建议"));
        Take(callbacks)();
        lateCallback();
        Check(refreshes == 3 && failures == 0 && session.Update(newBattle) is { Slot: 2, FromCodex: true },
            "旧局回调在新局建议显示后执行，不能刷新或覆盖新建议");

        var closing = newBattle with { Round = newBattle.Round + 1 };
        session.Update(closing);
        var pending = Take(requests);
        pending.Reply.SetResult(new BattleAdvice(1, "关闭前排队"));
        var afterClose = Take(callbacks);
        session.Dispose();
        afterClose();
        Check(refreshes == 3 && failures == 0 && !session.WaitingForModel && session.Update(closing) == null,
            "关闭后排队回调不得刷新、触发回退或重新开始请求");
    }

    private static void CheckTimeout(AdviceBoard board)
    {
        using var callbacks = new BlockingCollection<Action>();
        var reports = new List<string>();
        int calls = 0;
        int refreshes = 0;
        int failures = 0;
        using var session = new AdviceSession(async (_, token) =>
        {
            Interlocked.Increment(ref calls);
            var reply = new TaskCompletionSource<BattleAdvice?>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var registration = token.Register(() => reply.SetResult(new BattleAdvice(2, "超时后才返回的合法建议")));
            return await reply.Task.ConfigureAwait(false);
        }, callbacks.Add, () => refreshes++, () => failures++, timeoutMs: 100, report: reports.Add);

        session.Update(board);
        Take(callbacks)();
        Take(callbacks)();
        var advice = session.Update(board);
        Check(advice == null && (advice ?? board.Local)?.Slot == 1 && !session.WaitingForModel &&
            Volatile.Read(ref calls) == 1 && failures == 1 && refreshes == 0 &&
            reports.Count(message => message.Contains("请求超时") && message.Contains("保留本地判断")) == 1,
            "超时后即使模拟请求返回合法格也只回退一次，并保留本地选招");
    }

    private sealed record Request(AdviceBoard Board, CancellationToken Token)
    {
        internal TaskCompletionSource<BattleAdvice?> Reply { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    private static T Take<T>(BlockingCollection<T> queue) =>
        queue.TryTake(out var item, TimeSpan.FromSeconds(5)) ? item : throw new TimeoutException("等待模拟请求或回调超时");

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}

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
        CheckAnimationState(board);
        CheckSpeedUpdates(board);
        CheckSettlement(catalog);
        CheckPauseAndResume(board);
        CheckStateCancellation(board, state);
        CheckStalledRequest(board);
        DualAdviceChecks.Run(board);
    }

    private static void CheckStalledRequest(AdviceBoard board)
    {
        using var callbacks = new BlockingCollection<Action>();
        var stalled = new TaskCompletionSource<BattleAdvice?>(TaskCreationOptions.RunContinuationsAsynchronously);
        int failures = 0;
        using var started = new BlockingCollection<CancellationToken>();
        using var session = new AdviceSession((input, token) =>
        {
            started.Add(token);
            return input.Round == board.Round ? stalled.Task : Task.FromResult<BattleAdvice?>(new BattleAdvice(2, "新回合"));
        }, callbacks.Add, () => { }, () => failures++);
        session.Update(board);
        var pending = Take(started);
        var next = board with { Round = board.Round + 1 };
        session.Update(next);
        Check(pending.IsCancellationRequested && !Take(started).IsCancellationRequested, "不响应取消的终端也不能拖住新回合");
        Take(callbacks)();
        Take(callbacks)();
        stalled.SetResult(new BattleAdvice(1, "过期结果"));
        Check(session.Update(next)?.Slot == 2 && failures == 0, "挂起请求不占用下一回合或覆盖新建议");
    }

    private static void CheckSpeedUpdates(AdviceBoard initial)
    {
        using var callbacks = new BlockingCollection<Action>();
        using var requests = new BlockingCollection<Request>();
        using var session = new AdviceSession((input, token) =>
        {
            var request = new Request(input, token);
            requests.Add(request);
            return request.Reply.Task;
        }, callbacks.Add, () => { });
        var giant = initial.Mine[0] with { Species = 3300, CrystalExcited = false };
        var loading = initial with { Mine = [giant] };
        session.Update(loading, preview: true);
        var early = Take(requests);
        giant = giant with { PanelSpeed = 295, Panel = new BattlePanelStats(402, 343, 137, 286) };
        var measured = loading with { Mine = [giant] };
        session.Update(measured, preview: true);
        var measuredRequest = Take(requests);
        session.Update(measured, preview: true);
        Check(early.Token.IsCancellationRequested && !measuredRequest.Token.IsCancellationRequested,
            "背包面板补齐撤销旧预选，相同面板沿用请求");
        var excited = measured with { Mine = [giant with { CrystalExcited = true }] };
        session.Update(excited);
        var current = Take(requests);
        Check(measuredRequest.Token.IsCancellationRequested && current.Board.Mine[0].CrystalExcited == true &&
            StrategySession.Change(measured, excited) == "水晶形态变化", "开栏新确认激发时重新比速");
        early.Reply.SetResult(new BattleAdvice(1, "面板缺失"));
        measuredRequest.Reply.SetResult(new BattleAdvice(1, "基态"));
        current.Reply.SetResult(new BattleAdvice(2, "激发抢先"));
        for (int i = 0; i < 3; i++) Take(callbacks)();
        Check(session.Update(excited)?.Slot == 2 && requests.Count == 0, "晚到旧回复不能覆盖激发态决策");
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

    private static void CheckAnimationState(AdviceBoard board)
    {
        using var callbacks = new BlockingCollection<Action>();
        using var requests = new BlockingCollection<Request>();
        using var session = new AdviceSession((input, token) =>
        {
            var request = new Request(input, token);
            requests.Add(request);
            return request.Reply.Task.WaitAsync(token);
        }, callbacks.Add, () => { });
        session.Update(board, preview: true);
        var pending = Take(requests);
        Check(session.Update(board) == null && !pending.Token.IsCancellationRequested && requests.Count == 0,
            "开栏后继续动画期间的原请求，不重发");
        pending.Reply.SetResult(new BattleAdvice(1, "继续原请求"));
        Take(callbacks)();
        Check(!session.WaitingForModel && requests.Count == 0 && session.Update(board)?.Slot == 1, "开栏后可以使用有效答复");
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
        var enemy = new SpiritInfo { Index = 1, Id = 108, Level = 100, MaxHp = 500, CurHp = 420 };
        enemy.Skills.Add(new SpiritSkillInfo(19, 5, 0));
        enemy.Skills.Add(new SpiritSkillInfo(22, 5, 0));
        start.RivalInfo.Spirits.Add(enemy);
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
        foreach (uint skill in new uint[] { 22, 19 })
            result.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, new AttackResInfo
            {
                OffenseId = model.RivalUin, OffenseIndex = 1, DefenseId = model.MyUin, DefenseIndex = 1, SkillId = skill, SkillType = 1
            }));
        result.Blocks.Add(new FightBlock(0, FightBlockKind.Result, result.CombatResInfo));
        Check(CombatRound.ReceiveReport(model, rules, broadcast, result, catalog, null), "完整战报结算");
        var preview = Capture();
        Check(preview.State.RivalHistory is { Last: 22, Previous: 0 } && preview.State.LastRivalSkillId == 19,
            "实战结算首招历史与既有最近技能各自独立");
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
        gate.TryClick(preview, choice, false, preview.DecisionRevision, _ => throw new InvalidOperationException("动画期间不应点选"));
        CombatRound.Ready(model, rules, broadcast, catalog, 13000);
        var firstReady = Capture();
        CombatRound.Ready(model, rules, broadcast, catalog, 13500);
        var ready = Capture();
        Check(ready.State.Round == preview.State.Round && BattleAdvisor.CanChoose(ready) &&
            preview.DecisionOpenedAtMs == null && ready.DecisionOpenedAtMs == 13000, "重复Ready不重置开栏时刻");
        Check(preview.DecisionRevision > 0 && firstReady.DecisionRevision > preview.DecisionRevision &&
            ready.DecisionRevision > firstReady.DecisionRevision && Capture().DecisionRevision == ready.DecisionRevision,
            "完整战报和开栏推进决策版本，重绘快照不推进");
        var directGate = new AdviceActionGate();
        int selected = 0;
        foreach (var notification in new[] { firstReady, firstReady, ready })
        {
            var cached = session.Update(AdviceBoard.Capture(ready.State, catalog, null));
            directGate.TryClick(notification, cached, session.WaitingForModel, notification.DecisionRevision, action =>
            {
                Check(notification == firstReady && action.Skill == 19, "首个可点时刻执行预选");
                selected++;
                return MxClient.Core.Behavior.Recovered.CombatBarClickResult.Clicked;
            });
        }
        Check(selected == 1 && calls == 1 && !session.WaitingForModel && logs.Count(line => line.StartsWith("正在请求")) == 1 &&
            logs.Any(line => line.Contains("直接使用预选")), "动画结算到重复开栏只请求一次、点一次");
        var fallback = new BattleAdvice(1, "本地兜底");
        gate.TryClick(ready, fallback, true, ready.DecisionRevision, _ => throw new InvalidOperationException("开栏后仍应等模型"));
        int clicks = 0;
        gate.TryClick(ready, choice, false, ready.DecisionRevision, _ => { clicks++; return MxClient.Core.Behavior.Recovered.CombatBarClickResult.Clicked; });
        Check(clicks == 1, "开栏通知先到，AI 返回时立即执行，无需再等一包");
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

    private static void CheckStateCancellation(AdviceBoard board, BattleState state)
    {
        using var callbacks = new BlockingCollection<Action>();
        using var requests = new BlockingCollection<Request>();
        int failures = 0, refreshes = 0;
        using var session = new AdviceSession((input, token) =>
        {
            var request = new Request(input, token);
            requests.Add(request);
            return request.Reply.Task;
        }, callbacks.Add, () => refreshes++, () => failures++);
        var next = state.Copy();
        next.Round++;
        var switched = state.Copy();
        switched.RivalActive!.Id++;
        var ended = state.Copy();
        ended.Finished = 1;
        foreach (var stop in new[]
        {
            new BattleSnapshot { InBattle = true, State = state, HasSubmittedSkill = true },
            new BattleSnapshot { InBattle = true, State = state, Delay = new(true, 1, 2, 0) },
            new BattleSnapshot { InBattle = true, State = state, Phase = DecisionPhase.Resolving },
            new BattleSnapshot { InBattle = true, State = next },
            new BattleSnapshot { InBattle = true, State = switched },
            new BattleSnapshot { InBattle = true, State = ended },
            new BattleSnapshot { InBattle = false, State = state }
        })
        {
            session.Update(board);
            var pending = Take(requests);
            session.SuspendPresentation();
            session.ObserveState(new BattleSnapshot { InBattle = true, State = state, CapturedAtMs = 900000, DecisionOpenedAtMs = 1 });
            Check(session.WaitingForModel && !pending.Token.IsCancellationRequested, "同一局面不因隐藏或时间变化停止");
            session.ObserveState(stop);
            Check(pending.Token.IsCancellationRequested && !session.WaitingForModel, "状态失效必须取消旧请求");
            pending.Reply.SetResult(new BattleAdvice(2, "迟到回复"));
            Take(callbacks)();
            Check(failures == 0 && refreshes == 0, "正常取消不得误报失败或显示旧回复");
        }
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

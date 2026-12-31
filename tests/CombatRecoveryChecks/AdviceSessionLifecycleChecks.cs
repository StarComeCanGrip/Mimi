using System.Collections.Concurrent;
using MxClient.Core.Combat;
using MxClient.UI.BattleAssistant;
using System.Text.Json;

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
        CheckConsole(board);
        CheckLifecycle(board);
        CheckAnimation(board);
        CheckAnimationState(board);
        CheckLinkedChoice(board, state);
        CheckMarkRefresh(state.Copy(), catalog);
        CheckSpeedUpdates(board);
        CheckSettlement(catalog);
        CheckPauseAndResume(board);
        CheckStateCancellation(board, state);
        CheckStalledRequest(board);
        CheckTurnDeadline(board, state);
        CheckTurnDeadline(board with { Simulation = new(state,catalog) }, state);
        CheckReplacementDeadline(catalog,false);
        CheckReplacementDeadline(catalog,true);
        DualAdviceChecks.Run(board);
    }

    private static void CheckMarkRefresh(BattleState state, CombatCatalog catalog)
    {
        state.MySpirits.Add(new SpiritState { Index = 2, Id = 108, Hp = 300, MaxHp = 500 });
        AdviceBoard Capture() => AdviceBoard.Capture(state, catalog, null) with { Simulation = new(state.Copy(), catalog) };
        var original = Capture();
        var marks = state.RivalActive!.TalentDisplayMarks;
        marks["display"] = new("display_only", "展示");
        Check(Capture().Rival[0].ArenaMarks == null && original.SamePosition(Capture()), "无关展示标记不能使建议失效");
        marks["light"] = new("bright_light", "明光", "2");
        marks["sea"] = new("sea_fury", "怒气", "30");
        var before = Capture();
        marks.Clear();
        marks["sea"] = new("sea_fury", "怒气", "30");
        marks["light"] = new("bright_light", "明光", "2");
        var after = Capture();
        Check(before.SamePosition(after) && before.SameBattleState(after) &&
            before.Rival[0].GetHashCode() == after.Rival[0].GetHashCode(), "标记顺序不影响局面与哈希");
        var json = JsonSerializer.Serialize(before.Rival[0]);
        Check(JsonSerializer.Deserialize<AdvicePet>(json)?.ArenaMarks?.Equals(after.Rival[0].ArenaMarks) == true &&
            JsonSerializer.Deserialize<AdvicePet>(json.Replace(JsonSerializer.Serialize(before.Rival[0].ArenaMarks), "{}"))?.ArenaMarks == null,
            "兼容战报的非空和空标记对象");
        marks["light"].Count = "3";
        Check(!before.SameBattleState(Capture()) && !Capture().SearchLegal(before, 1), "真实层数改变必须丢弃旧搜索");
        foreach (bool replacement in new[] { false, true })
        {
            int slot = replacement ? -2 : 1;
            if (replacement)
            {
                state.MyActive!.Hp = 0;
                state.Bar = CombatBar.From(1);
            }
            using var requests = new BlockingCollection<Request>();
            using var callbacks = new BlockingCollection<Action>();
            using var session = new AdviceSession((input, token) =>
            {
                var request = new Request(input, token);
                requests.Add(request);
                return request.Reply.Task;
            }, callbacks.Add, () => { });
            session.UpdateForDisplay(Capture(), true, true);
            var pending = Take(requests);
            session.UpdateForDisplay(Capture(), false, true);
            Check(!pending.Token.IsCancellationRequested, "重复取帧开栏应沿用预选搜索");
            pending.Reply.SetResult(new BattleAdvice(slot, "搜索") { Searched = true });
            Take(callbacks)();
            var result = session.UpdateForDisplay(Capture(), false, true);
            Check(result?.Slot == slot && result.FromCodex && !session.WaitingForModel &&
                AdviceActionGate.Resolve(state, slot)?.Replacement == replacement, "刷新后技能和补位均可执行");
        }
    }

    private static void CheckConsole(AdviceBoard board)
    {
        var view = new AdviceConsoleView(color: false);
        var local = board.Mine[0] with { SpeciesName = "水晶巨人", Hp = 320, Shield = 30,
            Slot1 = board.Mine[0].Slot1! with { Name = "泰山压顶" }, Slot2 = board.Mine[0].Slot2! with { Name = "磁暴" } };
        board = board with { Mine = [local, local with { Index = 3, Active = false, SpeciesName = "鸣鹤" }],
            Rival = [board.Rival[0] with { SpeciesName = "阿努" }] };
        var turn = AdviceSummary.Turn(board, true);
        var brief = view.Render(JsonSerializer.Deserialize<AdviceNotice>(JsonSerializer.Serialize(turn))!);
        Check(brief.Contains("第 2 回合") && brief.Contains("320/500 (64%)") && brief.Contains("盾 30") &&
            brief.Contains("阿努") && brief.Contains("[2]磁暴 PP 3") && !brief.Contains("我方阵容"), "精简模式保留血量和 PP，整队放进详情");
        var preview = AdviceSummary.Decision(board, new(2, "抢先压血", true), true, TimeSpan.FromMilliseconds(550));
        string result = view.Render(preview);
        Check(result.Contains("预选") && result.Contains("[2]磁暴") && result.Contains("抢先压血") && result.Contains("等待开栏") &&
            result.Contains("本地参考（未执行）") && result.Contains("[1]泰山压顶") && !result.Contains("已点选"), "预选、不同的本地参考和实际点击分开");
        Check(view.Render(new(AdviceKind.Strategy, "保留鸣鹤")) == "", "精简模式不打断实时选招");
        string expanded = view.Toggle();
        Check(expanded.Contains("我方阵容") && expanded.Contains("保留鸣鹤") && !expanded.Contains('\u001b'), "切换详情立即显示当前局面和策略，支持无色终端");
        var swap = AdviceSummary.Decision(board, new(-3, "换宠", true), false, TimeSpan.FromSeconds(1));
        Check(view.Render(swap).Contains("换入 3 号 鸣鹤"), "换宠建议应显示编号和宠物名");
        view.Render(new(AdviceKind.End, "结束"));
        view.Toggle();
        Check(!view.Toggle().Contains("鸣鹤"), "对局结束不保留旧局面或策略");
        var colored = new AdviceConsoleView(color: true);
        Check(colored.Render(new(AdviceKind.Clicked, "第 2 回合")).Contains("\u001b[92m已点选") &&
            colored.Render(new(AdviceKind.Warning, "超时")).Contains("\u001b[93m"), "点击和警告分色");
    }

    private static void CheckLinkedChoice(AdviceBoard board, BattleState state)
    {
        using var callbacks = new BlockingCollection<Action>();
        using var requests = new BlockingCollection<Request>();
        using var session = new AdviceSession((input, token) =>
        {
            var request = new Request(input, token);
            requests.Add(request);
            return request.Reply.Task;
        }, callbacks.Add, () => { });
        var ready = new BattleSnapshot { State = state, InBattle = true, DecisionRevision = 1, DecisionOpenedAtMs = 1000 };
        var gate = new AdviceActionGate();
        var clicks = new List<ushort>();
        void Paint(AdviceBoard current)
        {
            var shown = session.UpdateForDisplay(current, preview: false, linked: true);
            gate.TryClick(ready, shown, session.WaitingForModel, ready.DecisionRevision, action =>
            {
                clicks.Add(action.Skill);
                return MxClient.Core.Behavior.Recovered.CombatBarClickResult.Clicked;
            });
        }

        Check(session.UpdateForDisplay(board, true, true) == null, "预选不能交给挂机点击");
        Take(requests).Reply.SetResult(new BattleAdvice(1, "旧局面"));
        Take(callbacks)();
        var changed = board with { Rival = [board.Rival[0] with { Hp = 400 }] };
        Paint(changed);
        Paint(changed);
        Check(clicks.Count == 0 && session.WaitingForModel && session.UpdateForDisplay(changed, false, true) == null,
            "开栏局面变化不能抢点本地或继续使用过期预选");
        var retry = Take(requests);
        Check(retry.Board.Rival[0].Hp == 400 && retry.Board.Local?.Slot == 1, "重新请求应使用开栏局面");
        retry.Reply.SetResult(new BattleAdvice(2, "AI改选第二格"));
        Take(callbacks)();
        Paint(changed);
        Paint(changed);
        Check(clicks.SequenceEqual(new ushort[] { 22 }) && requests.Count == 0, "本地第一格、AI第二格时只点一次第二格");

        session.Pause();
        session.UpdateForDisplay(board, true, true);
        var obsolete = Take(requests);
        Check(session.UpdateForDisplay(changed, false, true) == null && obsolete.Token.IsCancellationRequested,
            "开栏时过期的在途请求不能触发本地出招");
        var active = Take(requests);
        Take(callbacks)();
        Check(!session.TryExpireLinkedRequest(ready, 1000 + AdviceSession.LinkedWaitMs - 1) &&
            session.TryExpireLinkedRequest(ready, 1000 + AdviceSession.LinkedWaitMs) && active.Token.IsCancellationRequested,
            "重新请求仍从首次开栏计时");
        active.Reply.SetResult(new BattleAdvice(2, "迟到"));
        Take(callbacks)();
        Check(session.UpdateForDisplay(changed, false, true) == board.Local && requests.Count == 0 &&
            session.FallbackReason == AdviceSession.Fallback.Timeout, "超时后迟到回复不能覆盖本地兜底或重发");

        session.Pause();
        Check(session.UpdateForDisplay(board, false, false) == board.Local, "只显示推荐时保留本地参考");
        Take(requests).Reply.SetResult(new BattleAdvice(4, "越界"));
        Take(callbacks)();
        Check(session.UpdateForDisplay(board, false, true) == null, "非法回复重新请求期间不抢点");
        Take(requests).Reply.SetResult(new BattleAdvice(4, "再次越界"));
        Take(callbacks)();
        Check(session.UpdateForDisplay(board, false, true) == board.Local && !session.WaitingForModel &&
            session.FallbackReason == AdviceSession.Fallback.Invalidated, "连续无效仅重选一次");
        var unsafeLocal = board with { Forecast = board.Forecast! with { UnsafeControlActions = 1 << 1 } };
        Check(session.UpdateForDisplay(unsafeLocal, false, true) == null, "本地兜底同样通过安全复核才能点击");

        session.Pause();
        session.UpdateForDisplay(board, false, true);
        Take(requests).Reply.SetException(new AdviceFailure("模拟服务不可用"));
        Take(callbacks)();
        Check(session.UpdateForDisplay(board, false, true) == board.Local && !session.WaitingForModel &&
            session.FallbackReason == AdviceSession.Fallback.Failed, "服务失败只使用安全的本地兜底，不重复调用");
    }

    private static void CheckTurnDeadline(AdviceBoard board, BattleState state)
    {
        using var callbacks = new BlockingCollection<Action>();
        using var requests = new BlockingCollection<Request>();
        using var session = new AdviceSession((input, token) =>
        {
            var request = new Request(input, token);
            requests.Add(request);
            return request.Reply.Task;
        }, callbacks.Add, () => throw new InvalidOperationException("已撤销的请求不得刷新"));
        var ready = new BattleSnapshot { State = state, InBattle = true, DecisionOpenedAtMs = 12000 };
        long deadline = 12000 + (board.Simulation == null ? 8000 : 16500);
        session.Update(board, preview: true);
        var pending = Take(requests);
        Check(!session.TryExpireLinkedRequest(ready, deadline), "预选期间不计联动超时");
        session.Update(board);
        Check(!session.TryExpireLinkedRequest(ready, deadline - 1), "普通行动等到开栏截止时间");
        session.Update(board with { Local = null });
        Check(!session.TryExpireLinkedRequest(ready, deadline), "无本地建议不能提前丢弃模型结果");
        session.Update(board);
        state.MyActive!.SetKnownPp(0, 0);
        Check(!session.TryExpireLinkedRequest(ready, deadline), "无 PP 时不能按过期建议执行");
        state.MyActive.SetKnownPp(0, 3);
        Check(session.TryExpireLinkedRequest(ready, deadline) && pending.Token.IsCancellationRequested,
            "开栏后实时端卡住时释放普通行动");
        pending.Reply.SetResult(new BattleAdvice(2, "迟到选招"));
        Take(callbacks)();
        Check(session.Update(board) == null && !session.WaitingForModel, "普通行动超时不再发起请求");
    }

    private static void CheckReplacementDeadline(CombatCatalog catalog,bool cuda)
    {
        var state = new CombatModel().State;
        state.StartedAt = new DateTime(2026, 12, 28);
        state.Round = 8;
        state.MyActiveIndex = 1;
        state.RivalActiveIndex = 5;
        state.Bar = CombatBar.From(1);
        state.MySpirits.AddRange([
            new() { Index = 1, Id = 3409, MaxHp = 683 },
            new() { Index = 5, Id = 3306, Hp = 706, MaxHp = 706 },
            new() { Index = 6, Id = 3266, Hp = 679, MaxHp = 679 }
        ]);
        state.RivalSpirits.Add(new() { Index = 5, Id = 3159, Hp = 662, MaxHp = 662 });
        var local = new BattleAdvice(-5, "本地补位");
        var board = AdviceBoard.Capture(state, catalog, local);
        if(cuda) board=board with { Simulation = new(state,catalog) };
        var ready = new BattleSnapshot { State = state, InBattle = true, DecisionOpenedAtMs = 10000 };
        var animation = new BattleSnapshot { State = state, InBattle = true, Phase = DecisionPhase.Animation };
        using var callbacks = new BlockingCollection<Action>();
        using var requests = new BlockingCollection<Request>();
        int refreshed = 0;
        using var session = new AdviceSession((input, token) =>
        {
            var request = new Request(input, token);
            requests.Add(request);
            return request.Reply.Task;
        }, callbacks.Add, () => refreshed++);
        session.Update(board);
        var slow = Take(requests);
        long deadline = 10000 + 8000;
        Check(!session.TryExpireLinkedRequest(animation, deadline) && !session.TryExpireLinkedRequest(ready, deadline - 1),
            "动画时间不占用补位等待，截止前保留 AI 请求");
        state.Round++;
        Check(!session.TryExpireLinkedRequest(ready, deadline), "旧局面的等待不能在新回合触发");
        state.Round--;
        state.MySpirits[1].Hp = 0;
        Check(!session.TryExpireLinkedRequest(ready, deadline), "本地替补失效不能抢占模型");
        state.MySpirits[1].Hp = 706;
        Check(session.TryExpireLinkedRequest(ready, deadline) && slow.Token.IsCancellationRequested &&
            !session.WaitingForModel && !session.TryExpireLinkedRequest(ready, deadline + 1), "超时只取消一次");
        slow.Reply.SetResult(new BattleAdvice(-6, "迟到鸣鹤"));
        Take(callbacks)();
        Check(session.Update(board) == null && !session.WaitingForModel && refreshed == 0,
            "超时刷新采用本地建议，迟到答复不覆盖也不重发");
        session.Pause();
        Check(session.UpdateForDisplay(board, animation.PreviewOnly, true) == null, "多个替补等待 AI 时不发布本地补位");
        var fast = Take(requests);
        fast.Reply.SetResult(new BattleAdvice(-6, "及时鸣鹤"));
        Take(callbacks)();
        Check(session.UpdateForDisplay(board, animation.PreviewOnly, true) == null && requests.Count == 0,
            "动画期保留 AI 补位，不提前提交或重复请求");
        Check(session.UpdateForDisplay(board, ready.PreviewOnly, true) is { Slot: -6, FromCodex: true } &&
            !session.TryExpireLinkedRequest(ready, deadline) && requests.Count == 0,
            "开放后复用有效 AI 补位，定时检查不能换成本地目标");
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
        var logs = new List<AdviceNotice>();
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
        Check(selected == 1 && calls == 1 && !session.WaitingForModel && logs.Count(line => line.Kind == AdviceKind.Turn) == 1 &&
            logs.Any(line => line.Kind == AdviceKind.Preview) && logs.Any(line => line.Kind == AdviceKind.Suggestion && line.Text.Contains("预选通过复核")),
            "动画结算到重复开栏只请求一次、点一次");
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

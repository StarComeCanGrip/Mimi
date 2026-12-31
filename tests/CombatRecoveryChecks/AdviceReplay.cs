using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;
using MxClient.Core.Combat;

internal static class AdviceReplay
{
    // Reconstruct from earlier steps only, including missed casts but not automatic effects.
    internal static ObservedMineSkill? NextMineSkill(ObservedMineSkill? last, ExperienceStep step)
    {
        var actor = step.Before.Mine.FirstOrDefault(p => p.Active);
        if (actor == null || step.Actions.Any(a => a.Side == "Mine" && a.Kind == "Switch") ||
            !step.After.Mine.Any(p => p.Active && p.Index == actor.Index && p.Species == actor.Species)) return null;
        if (last != null && (last.Index != actor.Index || last.Species != actor.Species)) last = null;
        if (last?.Round == step.Round) return last;
        var cast = step.Actions.FirstOrDefault(a => a.Side == "Mine" && a.Index == actor.Index &&
            a.Kind == "Skill" && a.Skill > 0 && actor.Moves().Any(m => m.Id == a.Skill));
        return cast?.Skill is uint id ? new(step.Round, actor.Index, actor.Species, (ushort)id, cast.Miss) : last;
    }

    internal static RivalHistory ObserveCommand(RivalHistory history, ExperienceStep step, SpiritState enemy, ExperienceAction cast)
    {
        int loss = 0;
        if (cast.Skill == 2398 && !cast.Miss)
            loss = VioletRules.CommonLoss(from pet in step.Before.Mine
                where !pet.Active
                join after in step.After.Mine on pet.Index equals after.Index
                where !after.Active && after.Hp > 1
                select pet.Hp - after.Hp);
        return history.Observe(step.Round, enemy, cast.Index, cast.Skill ?? 0, loss, cast.Miss);
    }

    internal static void Run(string directory, string? path)
    {
        path ??= BattleExperienceStore.Root;
        var data = Path.Combine(directory, "data");
        var catalog = CombatCatalog.Load(data);
        Codex.Load(data);
        int battles = 0, steps = 0, turns = 0, plans = 0, reused = 0, rejected = 0, matches = 0;
        int missing = 0, mirrors = 0, mirrorBattles = 0, replacements = 0, deferred = 0;
        int executed = 0, blocked = 0;
        int observed = 0, guessed = 0, correct = 0, switched = 0, ambiguous = 0, only = 0;
        int panels = 0, speeds = 0;
        var events = new Dictionary<string, int>();
        Console.WriteLine("历史对局离线回放，实时回复取本地建议，全局回复用版本标记。无模型调用，不执行操作。");
        foreach (string file in Directory.EnumerateFiles(path, "*.json").Order(StringComparer.Ordinal))
        {
            using var stream = File.OpenRead(file);
            var match = JsonSerializer.Deserialize<BattleExperience>(stream)!;
            var gate = new AdviceActionGate();
            long revision = 0;
            battles++;
            steps += match.Steps.Length;
            int startTurns = turns, startPlans = plans, startMirrors = mirrors;
            using var callbacks = new BlockingCollection<Action>();
            string? expected = null;
            AdviceBoard? previous = null;
            AdviceBoard? input = null;
            int sent = 0;
            using var session = new AdviceSession((board, _) =>
            {
                input = board;
                Interlocked.Increment(ref sent);
                var reply = board.Local == null ? null : CodexBattleAdvisor.Parse(
                    JsonSerializer.Serialize(new { slot = board.Local.Slot, reason = "离线回放" }),
                    board.AllowedSlots.Concat(board.AllowedSwitches.Select(i => -i)).ToArray());
                return Task.FromResult(reply);
            }, callbacks.Add, () => { }, plan: (board, _) =>
            {
                ValidatePrompt(board, true);
                return Task.FromResult(CodexBattleAdvisor.ParsePlan(JsonSerializer.Serialize(new { plan = $"对局{battles}版本{++plans}" })));
            }, debounceMs: 0);
            uint lastRival = 0;
            ObservedMineSkill? recent = null;
            RivalHistory history = default;
            foreach (var step in match.Steps)
            {
                // Only replay observable decisions. A forced replacement can share a round with a regular action.
                var action = step.Actions.FirstOrDefault(a => a.Side == "Mine" && a.Kind is "Skill" or "Switch");
                var state = BattleAdviceChecks.RestorePosition(step);
                state.StartedAt = DateTime.UnixEpoch.AddDays(battles);
                state.LastRivalSkillId = lastRival;
                state.RivalHistory = history;
                state.LastMineSkill = recent;
                recent = NextMineSkill(recent, step);
                // The forecast only sees the immutable pre-turn history. Update the next turn even on a skipped decision.
                var enemy = state.RivalActive!;
                var skills = step.Actions.Where(a => a.Side == "Rival" && a.Kind == "Skill" && a.Index == enemy.Index).ToArray();
                bool changed = step.Actions.Any(a => a.Side == "Rival" && a.Kind == "Switch");
                if (changed) history = default;
                else foreach (var cast in skills) history = ObserveCommand(history, step, enemy, cast);
                lastRival = skills.LastOrDefault()?.Skill ?? lastRival;
                if (action == null) continue;
                if (state.MyActive!.Died) state.Bar = CombatBar.From(1);
                if (!BattleAdvisor.CanPlan(new BattleSnapshot { InBattle = true, State = state }))
                {
                    missing++;
                    continue;
                }
                var forecast = BattleForecast.Build(state, catalog);
                var local = BattleAdvisor.Recommend(state, catalog, forecast);
                var board = AdviceBoard.Capture(state, catalog, local, forecast);
                if (!board.HasActions || local == null || !board.Allows(local.Slot))
                {
                    missing++;
                    continue;
                }
                if (state.MyActive.Died) replacements++;
                else
                {
                    if (state.MyActive.OwnPanelSpeed > 0) speeds++;
                    if (state.MyActive.OwnStats != null) panels++;
                    if (changed) switched++;
                    else if (skills.Length != 1) ambiguous++;
                    else if (enemy.SkillIds.Contains((ushort)0) || Enumerable.Range(0, 4).Count(i => enemy.KnownPpAt(i) > 0) < 2) only++;
                    else
                    {
                        observed++;
                        if (forecast.Intent?.Likely is uint pick)
                        {
                            guessed++;
                            if (pick == skills[0].Skill) correct++;
                        }
                    }
                    if (forecast.Orpheus is { } plan)
                        Console.WriteLine($"第{battles}局 R{step.Round} 俄尔对{enemy.Index}号{board.Rival[0].SpeciesName}，{forecast.Intent?.Recent}，{forecast.Intent?.Basis}。{plan.Focus} {plan.Scales} 本地{local.Slot} {local.Reason}。实出{(changed ? "换宠" : string.Join('/', skills.Select(a => a.Skill)))}");
                }
                if (board.Mine[0].Hp > 0 && board.Mine[0].Species == board.Rival[0].Species) mirrors++;
                var change = StrategySession.Change(previous, board);
                if (change != null)
                {
                    expected = null;
                    events[change] = events.GetValueOrDefault(change) + 1;
                }
                int priorCount = sent, priorPlans = plans;
                input = null;
                session.Update(board, preview: true);
                bool started = session.Planning;
                session.Update(board, preview: true);
                while (session.WaitingForModel || session.Planning)
                {
                    if (!callbacks.TryTake(out var callback, 5000)) throw new TimeoutException("等待回放回调超时");
                    callback();
                }
                if (input == null || sent != priorCount + 1 || input.OpeningPlan != expected ||
                    plans != priorPlans + (started ? 1 : 0) || started && expected != null)
                    throw new InvalidOperationException($"第{battles}局 R{step.Round} 重复请求、遗漏更新或误用计划");
                ValidatePrompt(input, false);
                if (expected != null) reused++;
                else if (!started) deferred++;
                previous = board;
                if (started) expected = $"对局{battles}版本{plans}";
                turns++;
                var selected = session.Update(board);
                if (selected == null)
                {
                    if (board.StillLegal(input, local.Slot)) throw new InvalidOperationException("丢失有效回复");
                    rejected++;
                }
                else if (selected.Slot != local.Slot || !board.StillLegal(input, selected.Slot))
                    throw new InvalidOperationException("非法回复被采纳");
                // History contains settled steps, so simulate the ready notification and duplicate UI refreshes.
                var ready = new BattleSnapshot { InBattle = true, State = state, DecisionRevision = ++revision };
                int clicks = 0;
                foreach (long signal in new[] { ready.DecisionRevision, ready.DecisionRevision, ++revision })
                    gate.TryClick(ready, selected ?? local, false, signal, _ =>
                    {
                        clicks++;
                        return MxClient.Core.Behavior.Recovered.CombatBarClickResult.Clicked;
                    });
                if (clicks > 1) throw new InvalidOperationException($"第{battles}局 R{step.Round} 重复点选");
                if (clicks == 1) executed++;
                else
                {
                    blocked++;
                    string reason = local.Slot > 0 && state.MyActive.KnownPpAt(local.Slot - 1) is not > 0
                        ? "技能 PP 未确认" : "同回合已有操作或状态不可执行";
                    Console.WriteLine($"第{battles}局 R{step.Round} 未模拟点选，{reason}，动作 {local.Slot}。");
                }
                if (local.Slot < 0 ? action.SwitchTo == -local.Slot : action.Skill == state.MyActive.SkillIds[local.Slot - 1]) matches++;
                session.Pause();
            }
            if (mirrors != startMirrors) mirrorBattles++;
            Console.WriteLine($"第{battles,2}局  步骤 {match.Steps.Length,2}  决策 {turns-startTurns,2}  全局 {plans-startPlans,2}  前台内战 {mirrors-startMirrors,2}");
        }
        if (turns == 0 || plans + reused + deferred != turns) throw new InvalidOperationException("回放无有效数据或计划计数错误");
        Console.WriteLine($"{battles} 局 {steps} 步，回放 {turns} 次我方决策（含 {replacements} 次补位），无我方主动动作 {steps-turns-missing} 步，无法还原 {missing} 步。");
        Console.WriteLine($"全局分析 {plans} 次，沿用有效计划 {reused} 次，合并等待期间独立决策 {deferred} 次。");
        Console.WriteLine($"按每步最高优先级记录事件 {events.Values.Sum()} 次，{string.Join("，", events.Select(e => e.Key + e.Value))}。");
        Console.WriteLine($"前台同种内战 {mirrorBattles} 局 {mirrors} 次。安全复核回退 {rejected} 次。本地建议与历史动作相同 {matches} 次。");
        Console.WriteLine($"模拟开栏和重复通知，点选 {executed} 次，未点选 {blocked} 步，重复点选 0 次。");
        Console.WriteLine($"有至少两招确认可用且敌方单一主动记录 {observed} 次，主猜 {guessed} 次，命中 {correct} 次。另有换宠 {switched} 次，无招或多段 {ambiguous} 次，配招或PP不足以比较 {only} 次。");
        Console.WriteLine($"非补位决策中背包速度 {speeds} 次，攻防面板 {panels} 次。旧记录不补造属性。");
        Console.WriteLine("回放按原历史继续，未模拟改招后的结果。计划假设在下一次决策前返回，以上数据不能推算模型延迟或胜率。");
    }

    internal static IEnumerable<(ExperienceStep Step, BattleState State)> Positions(BattleExperience match)
    {
        ObservedMineSkill? recent = null;
        RivalHistory history = default;
        uint lastRival = 0;
        foreach (var step in match.Steps)
        {
            var state = BattleAdviceChecks.RestorePosition(step);
            state.StartedAt = match.EndedUtc;
            state.LastMineSkill = recent;
            state.RivalHistory = history;
            state.LastRivalSkillId = lastRival;
            yield return (step, state);
            recent = NextMineSkill(recent, step);
            var enemy = state.RivalActive!;
            if (step.Actions.Any(a => a.Side == "Rival" && a.Kind == "Switch"))
            {
                history = default;
                lastRival = 0;
                continue;
            }
            foreach (var cast in step.Actions.Where(a => a.Side == "Rival" && a.Kind == "Skill" && a.Index == enemy.Index))
            {
                history = ObserveCommand(history, step, enemy, cast);
                lastRival = cast.Skill ?? lastRival;
            }
        }
    }

    internal static async Task RunCodexPositionAsync(string directory, string path, int round)
    {
        var data = Path.Combine(directory, "data");
        var catalog = CombatCatalog.Load(data);
        Codex.Load(data);
        var providers = AdviceProviders.Load(AdviceProviders.ConfigPath);
        using var stream = File.OpenRead(path);
        var match = JsonSerializer.Deserialize<BattleExperience>(stream) ?? throw new InvalidDataException("战局记录无效");
        var (step, state) = Positions(match).Last(item => item.Step.Round == round);
        if (state.MyActive!.Died) state.Bar = CombatBar.From(1);
        var forecast = BattleForecast.Build(state, catalog);
        var local = BattleAdvisor.Recommend(state, catalog, forecast);
        var board = AdviceBoard.Capture(state, catalog, local, forecast);
        if (!board.HasActions) throw new AdviceFailure("该历史帧没有合法动作");
        Console.WriteLine($"真实 AI 单帧复核 R{round} 我方 {state.MyActive.Id} vs 对方 {state.RivalActive!.Id}，可换 {string.Join(',', board.AllowedSwitches)}，不执行点选。");
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));
        var answer = await providers.DecideAsync(board, timeout.Token).ConfigureAwait(false);
        bool legal = answer != null && board.StillLegal(board, answer.Slot);
        Console.WriteLine($"本地 {local?.Slot} {local?.Reason} · AI {(legal ? $"{answer!.Slot} {answer.Reason}" : "无合法回答")}");
    }

    internal static async Task RunCliPositionAsync(string directory, string path, int round)
    {
        var data = Path.Combine(directory, "data");
        var catalog = CombatCatalog.Load(data);
        Codex.Load(data);
        using var stream = File.OpenRead(path);
        var match = JsonSerializer.Deserialize<BattleExperience>(stream) ?? throw new InvalidDataException("战局记录无效");
        var (step, state) = Positions(match).Last(item => item.Step.Round == round);
        if (state.MyActive!.Died) state.Bar = CombatBar.From(1);
        var forecast = BattleForecast.Build(state, catalog);
        var local = BattleAdvisor.Recommend(state, catalog, forecast);
        var board = AdviceBoard.Capture(state, catalog, local, forecast);
        if (!board.HasActions) throw new AdviceFailure("该历史帧没有合法动作");
        Console.WriteLine($"Codex CLI 单帧复核 R{round}，reasoning={CodexBattleAdvisor.TurnReasoningEffort}，可换 {string.Join(',', board.AllowedSwitches)}，不执行点选。");
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));
        var answer = await CodexBattleAdvisor.DecideAsync(board, timeout.Token).ConfigureAwait(false);
        bool legal = answer != null && board.StillLegal(board, answer.Slot);
        Console.WriteLine($"本地 {local?.Slot} {local?.Reason} · Codex {(legal ? $"{answer!.Slot} {answer.Reason}" : "无合法回答")}");
    }

    internal static async Task RunCodexAsync(string directory, string path, int recentBattles = 3, int intervalSeconds = 15, bool withPlan = false)
    {
        var data = Path.Combine(directory, "data");
        var catalog = CombatCatalog.Load(data);
        Codex.Load(data);
        AdviceProviders providers;
        try { providers = AdviceProviders.Load(AdviceProviders.ConfigPath); }
        catch (AdviceFailure) when (!File.Exists(AdviceProviders.ConfigPath) && File.Exists(CodexBattleAdvisor.Executable))
        {
            // Try the installed Codex CLI when no app provider file exists.
            // Its own process decides whether the current user is authenticated.
            providers = new AdviceProviders();
            Console.WriteLine("本地模型终端配置缺失，尝试 Codex CLI 回放。");
        }
        var records = (File.Exists(path) ? new[] { path } : Directory.EnumerateFiles(path, "*.json"))
            .Select(file => (File: file, Match: JsonSerializer.Deserialize<BattleExperience>(File.ReadAllText(file))))
            .Where(item => item.Match is { Version: 1 }).ToArray();
        if (records.Length == 0) throw new InvalidOperationException("没有可回放的成品对局记录");
        DateTime today = DateTime.Today;
        DateTime targetDay = records.Any(item => item.Match!.EndedUtc.ToLocalTime().Date == today)
            ? today : records.Max(item => item.Match!.EndedUtc.ToLocalTime().Date);
        var matches = records.Where(item => item.Match!.EndedUtc.ToLocalTime().Date == targetDay)
            .OrderByDescending(item => item.Match!.EndedUtc).Take(recentBattles)
            .OrderBy(item => item.Match!.EndedUtc).ToArray();
        if (matches.Length == 0) throw new InvalidOperationException("今天没有可回放的成品对局记录");
        Console.WriteLine($"AI 历史回放 {matches.Length} 场，实时模型 {providers.Turn?.GetType().Name ?? providers.DeepSeek?.TurnModel ?? "Codex"}，全局规划 {withPlan}。沿用历史局面，不会点选游戏。");
        int total = 0, succeeded = 0;
        long nextStart = 0;
        foreach (var entry in matches)
        {
            string file = Path.GetFileName(entry.File);
            int gameTurn = 0;
            using var callbacks = new BlockingCollection<Action>();
            var planner = new StrategySession(async (input, token) =>
                await providers.PlanAsync(input, token).WaitAsync(TimeSpan.FromSeconds(55), token),
                callbacks.Add, null, debounceMs: 0);
            foreach (var (step, state) in Positions(entry.Match!))
            {
                var action = step.Actions.FirstOrDefault(a => a.Side == "Mine" && a.Kind is "Skill" or "Switch");
                if (action == null) continue;
                if (state.MyActive!.Died) state.Bar = CombatBar.From(1);
                if (!BattleAdvisor.CanPlan(new BattleSnapshot { InBattle = true, State = state })) continue;
                var forecast = BattleForecast.Build(state, catalog);
                var local = BattleAdvisor.Recommend(state, catalog, forecast);
                var board = AdviceBoard.Capture(state, catalog, local, forecast);
                if (local == null || !board.Allows(local.Slot)) continue;
                if (nextStart != 0)
                {
                    long remaining = nextStart - Environment.TickCount64;
                    if (remaining > 0) await Task.Delay(TimeSpan.FromMilliseconds(remaining)).ConfigureAwait(false);
                }
                long startedAt = Environment.TickCount64;
                nextStart = startedAt + intervalSeconds * 1000L;
                gameTurn++;
                total++;
                var timer = Stopwatch.StartNew();
                string historical = action.Kind == "Switch" ? $"-{action.SwitchTo}" :
                    action.Skill is uint used ? Array.FindIndex(state.MyActive.SkillIds, id => id == used) is int moveIndex && moveIndex >= 0
                        ? (moveIndex + 1).ToString() : "技能槽未知" : "无动作";
                string decision = action.Decision is { } recorded
                    ? $"{recorded.Source}/{recorded.Recommendation?.Slot.ToString() ?? "无建议"}/{recorded.Matches}"
                    : "无联动建议记录";
                try
                {
                    // Same-turn plans are not available to the concurrent turn request.
                    if (withPlan)
                    {
                        planner.Observe(board);
                        board = board with { OpeningPlan = planner.Current };
                    }
                    var switches = board.AllowedSwitches.Where(i => board.StillLegal(board, -i));
                    Console.WriteLine($"R{step.Round} 可换 {string.Join(',', switches)}，沿用计划 {board.OpeningPlan != null}");
                    using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));
                    var answer = await providers.DecideAsync(board, timeout.Token).ConfigureAwait(false);
                    bool legal = answer != null && board.StillLegal(board, answer.Slot);
                    if (legal) succeeded++;
                    string ai = legal ? $"{answer!.Slot} {answer.Reason}" : "无有效回答";
                    Console.WriteLine($"{file} R{step.Round} · 第{gameTurn}次 · {timer.Elapsed.TotalSeconds:F1}s · 历史 {historical}（{decision}） · 本地 {local.Slot} {local.Reason} · AI {ai}");
                }
                catch (Exception error)
                {
                    Console.WriteLine($"{file} R{step.Round} · 第{gameTurn}次 · {timer.Elapsed.TotalSeconds:F1}s · 失败 {error.GetType().Name}: {error.Message}");
                    if (error is HttpRequestException || succeeded == 0) throw;
                }
                finally
                {
                    if (planner.Pending)
                    {
                        if (!callbacks.TryTake(out var complete, 60000)) throw new TimeoutException("等待全局分析超时");
                        complete();
                        Console.WriteLine($"R{step.Round} 新计划（后续可用） {planner.Current ?? "不可用"}");
                    }
                }
            }
        }
        Console.WriteLine($"回放结束，请求 {total} 次，有效回答 {succeeded} 次，失败 {total - succeeded} 次。调用间隔目标 {intervalSeconds} 秒。");
    }

    private static void ValidatePrompt(AdviceBoard input, bool strategy)
    {
        using var payload = JsonDocument.Parse(CodexBattleAdvisor.Prompt(input, strategy, envelope: true));
        var root = payload.RootElement;
        var context = root.GetProperty("context");
        var board = context.GetProperty("Battle");
        if (root.GetProperty("role").GetString() != (strategy ? "strategy" : "turn") ||
            root.GetProperty("reasoningEffort").GetString() != (strategy ? "low" : "high") ||
            board.TryGetProperty("Local", out _) || board.TryGetProperty("BattleStart", out _) ||
            (board.TryGetProperty("OpeningPlan", out var plan) ? plan.GetString() : null) != input.OpeningPlan)
            throw new InvalidOperationException("模型输入有误");
        int pairs = input.Mine.Sum(p => p.Hp == 0 || p.Species == 0 ? 0 :
            input.Rival.Count(q => q.Hp > 0 && q.Species == p.Species));
        if ((context.TryGetProperty("MirrorPairs", out var list) ? list.GetArrayLength() : 0) != pairs)
            throw new InvalidOperationException("同种对位不完整");
    }
}

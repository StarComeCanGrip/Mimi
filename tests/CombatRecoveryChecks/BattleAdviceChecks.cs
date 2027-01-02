using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using MxClient.Core.Behavior.Recovered;
using MxClient.Core.Combat;
using MxClient.Core.Sniff;
using MxClient.UI.Controls;
using MxClient.UI.Layout;

internal static class BattleAdviceChecks
{
    private static int count;

    internal static void CheckLiveSynthetic(string directory, bool followUp)
    {
        var catalog = CombatCatalog.Load(Path.Combine(directory, "data"));
        Codex.Load(Path.Combine(directory, "data"));
        var state = new CombatModel().State;
        state.Bar = CombatBar.From(17);
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        (uint Species, ushort[] Skills)[] sample = [(3446, [3993, 3995, 3994, 3996]), (3244, [3452, 3454, 3455, 3456]),
            (3338, [3744, 3746, 3747, 3748]), (3300, [3650, 3651, 3652, 1768]), (3147, [3208, 3209, 1540, 1429]), (3443, [3991, 3992, 3022, 512])];
        for (int index = 0; index < sample.Length; index++)
        {
            SpiritState Create(int position)
            {
                var pet = new SpiritState { Id = sample[position].Species, Index = index + 1, Hp = 500, MaxHp = 500, Level = 100, PpKnown = true };
                sample[position].Skills.CopyTo(pet.SkillIds, 0);
                Array.Fill(pet.Pps, (byte)5);
                return pet;
            }
            state.MySpirits.Add(Create(index));
            state.RivalSpirits.Add(Create(sample.Length - 1 - index));
        }
        var board = AdviceBoard.Capture(state, catalog, BattleAdvisor.Recommend(state, catalog));
        if (followUp) board = board with { OpeningPlan = "巨魔先保免控，能安全出手就浴火压血；对位变化再调整", Round = 3 };
        var prompt = CodexBattleAdvisor.Prompt(board);
        int auditStart = prompt.IndexOf("Reusable matchup knowledge and rules:\n", StringComparison.Ordinal) + "Reusable matchup knowledge and rules:\n".Length;
        using (var auditJson = System.Text.Json.JsonDocument.Parse(prompt[auditStart..]))
        {
            var audit = auditJson.RootElement.GetProperty("DecisionAudit");
            int count = audit.GetProperty("Candidates").GetArrayLength();
            Check(count is >= 2 and <= 4 && audit.GetProperty("Rule").GetString()!.Contains("GuaranteedFinisher=true") &&
                audit.GetProperty("Current").TryGetProperty("GuaranteedFinisherSlot", out _),
                "候选表由本地估值生成并显式区分必杀线");
        }
        Check(prompt.Contains("巨魔对柴可") && prompt.Contains("疾风回防"), "测速局面必须包含双方路线");
        using (var turnEnvelope = System.Text.Json.JsonDocument.Parse(CodexBattleAdvisor.Prompt(board, envelope: true)))
            Check(turnEnvelope.RootElement.GetProperty("reasoningEffort").GetString() == "high", "real-time turn uses high reasoning");
        using (var strategyEnvelope = System.Text.Json.JsonDocument.Parse(CodexBattleAdvisor.Prompt(board, strategy: true, envelope: true)))
            Check(strategyEnvelope.RootElement.GetProperty("reasoningEffort").GetString() == "low", "background strategy uses low reasoning");
        var times = new double[100];
        for (int index = 0; index < times.Length; index++)
        {
            long started = Stopwatch.GetTimestamp();
            CodexBattleAdvisor.Prompt(board);
            times[index] = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
        }
        Array.Sort(times);
        Console.WriteLine($"虚构6对6，请求 {prompt.Length} 字符，预热后100次组装中位数 {times[49]:F2} ms，P95 {times[94]:F2} ms。");
        var watch = Stopwatch.StartNew();
        using var timeout = new CancellationTokenSource(25000);
        try
        {
            var choice = CodexBattleAdvisor.DecideAsync(board, timeout.Token).GetAwaiter().GetResult();
            Check(choice != null && board.Allows(choice.Slot), "未收到合法的模型响应");
            Console.WriteLine($"虚构6对6，{(followUp ? "普通回合" : "开局实时")}首个合法响应耗时 {watch.Elapsed.TotalSeconds:F2} 秒。");
        }
        catch (Exception error)
        {
            Console.WriteLine($"虚构6对6调用未成功：{error.GetType().Name}（{watch.Elapsed.TotalSeconds:F2} 秒）");
            Environment.ExitCode = 1;
        }
    }

    internal static async Task CheckDeepSeekSmoke(string directory)
    {
        var catalog = CombatCatalog.Load(Path.Combine(directory, "data"));
        Codex.Load(Path.Combine(directory, "data"));
        var state = new CombatModel().State;
        state.Bar = CombatBar.From(17);
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        var mine = new SpiritState { Id = 3300, Index = 1, Hp = 620, MaxHp = 670, Level = 100, PpKnown = true, TalentId = 105, TalentLevel = 1 };
        new ushort[] { 3652, 3651, 1768, 3650 }.CopyTo(mine.SkillIds, 0);
        Array.Fill(mine.Pps, (byte)5);
        var rival = new SpiritState { Id = 3147, Index = 1, Hp = 610, MaxHp = 644, Level = 100, PpKnown = true };
        new ushort[] { 3208, 3209, 1540, 1429 }.CopyTo(rival.SkillIds, 0);
        Array.Fill(rival.Pps, (byte)5);
        state.MySpirits.Add(mine);
        state.RivalSpirits.Add(rival);
        var forecast = BattleForecast.Build(state, catalog);
        var local = BattleAdvisor.Recommend(state, catalog, forecast);
        var board = AdviceBoard.Capture(state, catalog, local, forecast);
        var providers = AdviceProviders.Load(AdviceProviders.ConfigPath);
        var provider = providers.DeepSeek ?? throw new InvalidOperationException("CC Switch 当前 DeepSeek 配置未找到");
        var timer = Stopwatch.StartNew();
        var result = await providers.DecideAsync(board, CancellationToken.None);
        if (result == null || !board.Allows(result.Slot)) throw new InvalidOperationException("DeepSeek 未返回合法选招");
        Console.WriteLine($"CC Switch {providers.Description} smoke passed in {timer.Elapsed.TotalSeconds:F2}s, slot={result.Slot}, reason={result.Reason}");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        count++;
    }

    private static void CheckAdviceActions()
    {
        var gate = new AdviceActionGate();
        var state = new CombatModel().State;
        state.StartedAt = new DateTime(2026, 12, 25);
        state.Bar = CombatBar.From(17);
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        var actor = new SpiritState { Index = 1, Id = 3447, Hp = 300, MaxHp = 500, PpKnown = true };
        actor.SkillIds[1] = 4000;
        actor.Pps[1] = 2;
        var bench = new SpiritState { Index = 3, Id = 3431, Hp = 400, MaxHp = 400 };
        state.MySpirits.AddRange([actor, bench]);
        state.RivalSpirits.Add(new SpiritState { Index = 1, Id = 3448, Hp = 450, MaxHp = 500 });
        var snapshot = new BattleSnapshot { InBattle = true, State = state, BroadcastGeneration = 9 };
        var local = new BattleAdvice(2, "本地");
        var ai = new BattleAdvice(-3, "换宠", true);
        var actions = new List<AdviceAction>();
        CombatBarClickResult? Click(AdviceAction action)
        {
            actions.Add(action);
            return CombatBarClickResult.Clicked;
        }
        CheckReservations();
        gate.TryClick(snapshot, local, false, 0, Click);
        foreach (int revision in new[] { 1, 1, 2, 3 }) gate.TryClick(snapshot, local, true, revision, Click);
        Check(actions.Count == 0, "未收到对战通知或模型尚未返回时不抢点本地建议");
        gate.TryClick(snapshot, local, false, 3, Click);
        Check(actions.SequenceEqual([new AdviceAction(1, 4000, 0, 0)]), "等待结束后按技能ID点选本地建议");
        gate.TryClick(snapshot, ai, false, 13100, Click);
        Check(actions.Count == 1, "迟到模型不能在同一回合再换宠");
        state.Round++;
        gate.TryClick(snapshot, ai, true, 13250, Click);
        Check(actions.Count == 2 && actions.Last() == new AdviceAction(1, 0, 3, 3431), "AI换宠按阵容编号和物种点选");
        state.Round++;
        bench.Hp = 0;
        gate.TryClick(snapshot, ai, false, 13000, Click);
        bench.Hp = 400;
        state.Bar = CombatBar.From(16);
        gate.TryClick(snapshot, ai, false, 13000, Click);
        state.Bar = CombatBar.From(17);
        actor.Pps[1] = 0;
        gate.TryClick(snapshot, local, false, 13000, Click);
        actor.IncreasePpEstimate(1, 1, 5);
        gate.TryClick(snapshot, local, false, 13000, Click);
        actor.PpKnown = true;
        actor.Pps[1] = 2;
        gate.TryClick(new BattleSnapshot { State = state, InBattle = true, HasSubmittedSkill = true }, local, false, 13000, Click);
        gate.TryClick(new BattleSnapshot { State = state, InBattle = false }, local, false, 13000, Click);
        gate.TryClick(snapshot, new BattleAdvice(5, "无效"), false, 13000, Click);
        Check(actions.Count == 2, "禁止阵亡目标、禁换、零PP、估算PP、已提交、非实战及越界动作");
        int tries = 0;
        foreach (int revision in new[] { 4, 4, 4, 5, 4, 5 })
            gate.TryClick(snapshot, local, false, revision, action =>
            {
                tries++;
                gate.TryClick(snapshot, local, false, revision, Click);
                return CombatBarClickResult.Waiting;
            });
        Check(tries == 2 && actions.Count == 2, "同一通知只尝试一次，阻止重入、重绘和旧通知");
        state.Round++;
        gate.TryClick(snapshot, local, false, 21000, action => CombatBarClickResult.ActionChosen);
        gate.TryClick(snapshot, local, false, 22000, Click);
        Check(actions.Count == 2, "玩家已选招后不能补点");
        state.Round--;
        gate.TryClick(snapshot, local, false, 23000, Click);
        Check(actions.Count == 2, "旧回合快照不得重新获得执行权");
        state.StartedAt = state.StartedAt.AddMinutes(5);
        state.Round = 0;
        gate.TryClick(snapshot, local, false, 24000, Click);
        Check(actions.Count == 3, "新对局首回合可以单步执行");
        foreach (var recommended in new[] { local with { FromCodex = true }, ai })
        {
            state.Round++;
            int before = actions.Count;
            foreach (int revision in new[] { 1, 1, 2, 3, 4, 5 })
                gate.TryClick(snapshot, recommended, false, revision, action => revision switch
                {
                    1 => CombatBarClickResult.SelectionBarClosed,
                    2 => CombatBarClickResult.Waiting,
                    3 => CombatBarClickResult.Unavailable,
                    _ => Click(action)
                });
            Check(actions.Count == before + 1 && (recommended.Slot > 0 ? actions.Last().Skill == 4000 : actions.Last().Target == 3),
                "技能或主动换宠在选招栏延迟开放、暂不可用后继续尝试，成功后不重复点选");
            state.Round++;
            int attempts = 0;
            foreach (int revision in new[] { 1, 1, 1, 2, 2 })
                gate.TryClick(snapshot, recommended, false, revision, action =>
                {
                    attempts++;
                    return CombatBarClickResult.Unavailable;
                });
            Check(attempts == 2, "操作栏未就绪时仅新通知能触发自动重试");
            state.Round++;
            gate.TryClick(snapshot, recommended, false, 1, action => CombatBarClickResult.Unavailable);
            gate.TryClick(snapshot, recommended, false, 250, action => CombatBarClickResult.Unknown);
            gate.TryClick(snapshot, recommended, false, 500, Click);
            Check(actions.Count == before + 1, "返回值不明不能假定点击失败并再次提交");
            state.Round++;
            gate.TryClick(snapshot, recommended, false, 1, action => CombatBarClickResult.Unavailable);
            gate.TryClick(snapshot, recommended, false, 250, action => CombatBarClickResult.ActionChosen);
            gate.TryClick(snapshot, recommended, false, 500, Click);
            Check(actions.Count == before + 1, "重试期间已手动选招不得覆盖");
        }
    }

    private static void CheckReservations()
    {
        var window = new BattleWatcher.EmergencyActionWindow();
        Check(window.ManualReservationRound(false) == 0 && window.ManualReservationRound(true) == 1,
            "开局未就绪时手动技能预约本轮，换宠预约下一轮");
        window = window with { Round = 5 };
        Check(window.ManualReservationRound(true) == 5 && window.ManualReservationRound(false) == 5,
            "战报后未开放时可手动预约当前轮");
        window = window with { Ready = true };
        Check(window.ManualReservationRound(true) == 6 && window.ManualReservationRound(false) == 6,
            "开放后手动预约下一轮");

        var gate = new AdviceActionGate();
        var state = new CombatModel().State;
        state.Bar = CombatBar.From(17);
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        var actor = new SpiritState { Index = 1, Id = 3447, Hp = 300, MaxHp = 500, PpKnown = true };
        actor.SkillIds[1] = 4000;
        actor.Pps[1] = 2;
        var target = new SpiritState { Index = 3, Id = 3431, Hp = 400, MaxHp = 400 };
        var rival = new SpiritState { Index = 1, Id = 3448, Hp = 450, MaxHp = 500 };
        state.MySpirits.AddRange([actor, target]);
        state.RivalSpirits.Add(rival);
        var snapshot = new BattleSnapshot { State = state, InBattle = true, BroadcastGeneration = 9 };
        var skill = new BattleAdvice(2, "技能", true);
        var swap = new BattleAdvice(-3, "换宠", true);
        int clicks = 0;
        CombatBarClickResult? Click(AdviceAction action)
        {
            clicks++;
            return CombatBarClickResult.Clicked;
        }
        void Reserve(BattleAdvice choice)
        {
            state.Round++;
            gate.TryClick(snapshot, choice, false, 7, _ => CombatBarClickResult.SelectionBarClosed);
            Check(gate.Reserved, "操作栏关闭时预约本回合");
        }
        void Cancelled(BattleAdvice choice, string reason)
        {
            int before = clicks;
            gate.TryClick(snapshot, choice, false, 7, Click, retryReservation: true);
            Check(!gate.Reserved && clicks == before, reason);
        }
        foreach (var choice in new[] { skill, swap })
        {
            Reserve(choice);
            int before = clicks;
            gate.TryClick(snapshot, choice, false, 7, Click);
            Check(gate.Reserved && clicks == before, "重绘不能消耗应急预约");
            gate.TryClick(snapshot, choice, false, 7, _ => CombatBarClickResult.Waiting, retryReservation: true);
            gate.TryClick(snapshot, choice, false, 7, Click, retryReservation: true);
            gate.TryClick(snapshot, choice, false, 8, Click);
            Check(!gate.Reserved && clicks == before + 1, "未收到新包时可在本轮补点一次");
            foreach (var result in new[] { CombatBarClickResult.Unknown, CombatBarClickResult.ActionChosen, CombatBarClickResult.Unavailable })
            {
                Reserve(choice);
                gate.TryClick(snapshot, choice, false, 7, _ => result, retryReservation: true);
                Cancelled(choice, $"{result} 终止补点");
                if (result != CombatBarClickResult.Unavailable)
                {
                    gate.TryClick(snapshot, choice, false, 8, Click);
                    Check(clicks == before + 1, "结果不明确或已经选择时后续通知也不能重复点选");
                }
            }
        }
        Reserve(skill);
        actor.Pps[1] = 0;
        Cancelled(skill, "零 PP 取消补点");
        actor.Pps[1] = 2;
        Reserve(skill);
        actor.SkillIds[1]++;
        Cancelled(skill, "同槽换技能取消补点");
        Reserve(swap);
        target.Id++;
        Cancelled(swap, "同位换宠物取消补点");
        Reserve(skill);
        rival.Id++;
        Cancelled(skill, "对手变化取消补点");
        Reserve(swap);
        actor.Id++;
        Cancelled(swap, "出战宠物变化取消补点");
        Reserve(skill);
        gate.ObserveRecommendation(swap);
        Cancelled(skill, "推荐改变即取消旧预约");
        Reserve(swap);
        state.Round++;
        Cancelled(swap, "AI 不跨回合补点");
        Reserve(skill);
        gate.Observe(new BattleSnapshot { InBattle = true, State = state, BroadcastGeneration = 9, HasSubmittedSkill = true });
        Cancelled(skill, "已提交取消预约");
        Reserve(skill);
        gate.CancelReservation();
        Cancelled(skill, "手动预约或停止联动后不再补点");
        state.Round++;
        gate.TryClick(snapshot, skill, false, 7, _ => { gate.CancelReservation(); return CombatBarClickResult.Waiting; });
        Cancelled(skill, "操作栏调用期间停止联动不能恢复旧预约");
    }

    internal static void CheckRecordedReplacements(string directory, string records)
    {
        var catalog = CombatCatalog.Load(Path.Combine(directory, "data"));
        int matches = 0, replacements = 0, singles = 0;
        bool singleMatch = File.Exists(records);
        IEnumerable<string> paths = singleMatch ? [records] : Directory.EnumerateFiles(records, "*.json");
        foreach (string file in paths)
        {
            using var stream = File.OpenRead(file);
            var match = System.Text.Json.JsonSerializer.Deserialize<BattleExperience>(stream)!;
            matches++;
            foreach (var step in match.Steps)
            {
                if (!step.Actions.Any(action => action is { Side: "Mine", Kind: "Switch" }) ||
                    step.Before.Mine.SingleOrDefault(pet => pet.Active) is not { Hp: 0, MaxHp: > 0 } fallen) continue;
                var state = BattleLab.RestoreTurn(match, Array.IndexOf(match.Steps, step));
                state.Bar = CombatBar.From(1);
                var preview = new BattleSnapshot { InBattle = true, State = state, Phase = DecisionPhase.Animation };
                var snapshot = new BattleSnapshot { InBattle = true, State = state, Phase = DecisionPhase.Ready, DecisionOpenedAtMs = 1000 };
                var choice = BattleAdvisor.Recommend(state, catalog);
                if (singleMatch)
                {
                    var board = AdviceBoard.Capture(state, catalog, choice) with { Simulation = new(state, catalog) };
                    if (board.AllowedSwitches.Length > 1)
                        choice = AdviceProviders.ZeroOnly.DecideAsync(board, default).GetAwaiter().GetResult();
                    Check(choice != null && board.StillLegal(board, choice), "补位搜索结果必须通过复核");
                    Console.WriteLine($"R{step.Round} 选{-choice!.Slot}号 · {choice.Reason}");
                }
                Check(BattleAdvisor.CanPlan(preview) && !BattleAdvisor.CanChoose(preview), "历史补位先预选，等待开放");
                int revisionlessClicks = 0;
                var revisionless = new AdviceActionGate().TryClick(snapshot, choice, false, 0, action =>
                {
                    if (!action.Replacement) throw new InvalidOperationException("阵亡补位被解析为主动技能");
                    revisionlessClicks++;
                    return CombatBarClickResult.Clicked;
                });
                Check(revisionless == CombatBarClickResult.Clicked && revisionlessClicks == 1,
                    "强制补位不因操作栏没有普通回合修订号而丢失建议");
                var gate = new AdviceActionGate();
                var actions = new List<AdviceAction>();
                gate.TryClick(preview, choice, false, 1, _ => throw new InvalidOperationException("动画期间误提交"));
                foreach (int revision in new[] { 1, 1, 2, 2, 3 })
                    gate.TryClick(snapshot, choice, false, revision, action =>
                    {
                        if (revision == 1) return CombatBarClickResult.SelectionBarClosed;
                        actions.Add(action);
                        return CombatBarClickResult.Clicked;
                    });
                var valid = step.Before.Mine.Where(pet => !pet.Active && pet.Hp > 0 && pet.Species != 0).ToArray();
                Check(actions.Count == 1 && actions[0].Replacement && actions[0].Actor == fallen.Index &&
                    valid.Any(pet => pet.Index == actions[0].Target && pet.Species == actions[0].Species), "历史阵亡局面必须且只能点选一次有效替补");
                replacements++;
                if (valid.Length == 1) singles++;
            }
        }
        Check(replacements > 0, "没有可验证的历史阵亡补位");
        Console.WriteLine($"{matches} 份对局，{replacements} 次阵亡补位通过，唯一替补 {singles} 次；换宠栏和点击使用模拟。");

    }

    internal static void PrintRecordedPosition(string directory, string record, int position)
    {
        var data = Path.Combine(directory, "data");
        var catalog = CombatCatalog.Load(data);
        Codex.Load(data);
        using var stream = File.OpenRead(record);
        var match = System.Text.Json.JsonSerializer.Deserialize<BattleExperience>(stream)!;
        var (step, state) = AdviceReplay.Positions(match).ElementAt(position - 1);
        var board = AdviceBoard.Capture(state, catalog, null);
        var local = BattleAdvisor.Recommend(state, catalog, board.Forecast);
        if (local != null) Console.Error.WriteLine($"R{step.Round} 本地：{AdviceSummary.Choice(board, local)}");
        Console.WriteLine(CodexBattleAdvisor.Prompt(board));
    }

    internal static BattleState RestorePosition(ExperienceStep step)
    {
        var state = new CombatModel().State;
        state.Bar = CombatBar.From(17);
        state.Round = step.Round - 1;
        state.MyGuardianStats = step.Before.Mine.FirstOrDefault()?.Guardian;
        state.RivalGuardianStats = step.Before.Rival.FirstOrDefault()?.Guardian;
        state.MyLingYa = step.Before.MyBud;
        state.RivalLingYa = step.Before.RivalBud;
        state.WeatherId = step.Before.Weather;
        state.WeatherEndRound = state.Round + (uint)Math.Max(0, step.Before.WeatherLeft);
        state.MyActiveIndex = step.Before.Mine.Single(pet => pet.Active).Index;
        state.RivalActiveIndex = step.Before.Rival.Single(pet => pet.Active).Index;
        state.MySpirits.AddRange(step.Before.Mine.Select(pet => Restore(pet, state.Round)));
        state.RivalSpirits.AddRange(step.Before.Rival.Select(pet => Restore(pet, state.Round)));
        return state;
    }

    internal static void CheckRecordedTrades(string directory, string record)
    {
        var catalog = CombatCatalog.Load(Path.Combine(directory, "data"));
        using var stream = File.OpenRead(record);
        var match = System.Text.Json.JsonSerializer.Deserialize<BattleExperience>(stream)!;
        int samples = 0;
        foreach (var step in match.Steps)
        {
            var mine = step.Before.Mine.Single(pet => pet.Active);
            var rival = step.Before.Rival.Single(pet => pet.Active);
            if (mine.Hp == 0 || rival.Hp == 0 || !mine.Moves().Any(move => move.Id == 1429) ||
                !step.Actions.Any(action => action.Kind == "Skill")) continue;
            var state = RestorePosition(step);
            var forecast = BattleForecast.Build(state, catalog);
            var choice = BattleAdvisor.Recommend(state, catalog, forecast);
            var board = AdviceBoard.Capture(state, catalog, choice, forecast);
            Check(choice == null || board.Allows(choice.Slot), "复盘不能推荐无效动作");
            Console.WriteLine($"第{step.Round}回合：{(choice == null ? "无建议" : AdviceSummary.Choice(board, choice))}；{forecast.Strategy?.Trade}");
            samples++;
        }
        Check(samples > 0, "未找到带天魔解体的选招局面");
    }

    private static SpiritState Restore(AdvicePet pet, uint round)
    {
        var spirit = new SpiritState
        {
            Index = pet.Index, Id = pet.Species, Hp = pet.Hp, MaxHp = pet.MaxHp, Shield = pet.Shield,
            Level = (byte)pet.Level, Affiliation = pet.Affiliation, Sex = pet.Sex, Closeness = pet.Closeness, TalentId = pet.TalentId, TalentLevel = pet.TalentLevel,
            ImmuneStatus = pet.ImmuneStatus, FieldStatusKnown = pet.StatusImmunityKnown || pet.ImmuneStatus != 0, OwnPanelSpeed = pet.PanelSpeed, OwnStats = pet.Panel, CrystalExcited = pet.CrystalExcited,
            PowerBonus = pet.PowerBonus, HealingRate = pet.HealingRate, ExtraPp = pet.ExtraPp,
            ImmuneDebuff = pet.ImmuneDebuff, ImmuneExpel = pet.ImmuneExpel, SealTurns = pet.SealTurns,
            StageLockTurns = pet.StageLockTurns, Chorus = pet.Chorus, Melody = pet.Melody, Charmed = pet.Charmed,
            FrostSwordQi = pet.SwordQi, FrostSwordIntent = pet.SwordIntent, FrostSwordEntrySkillId = pet.EntryMove,
            FrostPact = pet.FrostPact, FrostDragonIceFrost = pet.IceFrost, FrostDragonEntryTier = pet.EntryTier,
            XiaoyuHat = pet.Hat, XiaoyuClothes = pet.Clothes, XiaoyuShoes = pet.Shoes, LingNeng = pet.Energy,
            LingNengCount = pet.EnergyCount, LingLu = pet.Dew, DaiShanExpelUsed = pet.ExpelUsed,
            Eagle = pet.Eagle, ControlledFaintRound = pet.ControlledFaintRound
        };
        pet.Gear?.Restore(spirit);
        foreach (string mark in (pet.Growth ?? "").Split('，', StringSplitOptions.TrimEntries))
        {
            if (mark is "雾灵" or "雾灵（推算）") spirit.TalentDisplayMarks["veil_fog"]=new("veil_fog","雾灵",null,true,"雾灵");
            else if (mark is "仗剑" or "仗剑（推算）") spirit.TalentDisplayMarks["veil_blade"]=new("veil_blade","仗剑",null,true,"仗剑");
            else if (mark.StartsWith("狡黠")) spirit.TalentDisplayMarks["field-resource/sly"]=new("sly_layers","狡黠",null,true,mark);
            else if (mark.StartsWith("怒火值", StringComparison.Ordinal))
                spirit.TalentDisplayMarks["yak/self"]=new("yak_rage","怒火",null,true,mark);
            else if (mark.StartsWith("共鸣") || mark.StartsWith("狩猎") || mark.StartsWith("青蚨"))
            {
                var key=mark[..2] switch {"共鸣"=>"crane_resonance","狩猎"=>"crane_hunt",_=>"coins"};
                var value=mark[2..].TrimStart().Split('/',' ','·')[0];
                if(int.TryParse(value,out _))spirit.TalentDisplayMarks[key]=new(key,mark,value,false,mark);
            }
            else if (mark == "写生") spirit.TalentDisplayMarks["morpheus_sketch"]=new("morpheus_sketch",mark,null,false,mark);
            else if (mark == "着色") spirit.TalentDisplayMarks["morpheus_color"]=new("morpheus_color",mark,null,false,mark);
            else if (mark == "协奏（推算）") spirit.OrpheusStates = OrpheusMechanics.ConcertoState;
            else if (mark.StartsWith("电子1层", StringComparison.Ordinal))
                spirit.TalentDisplayMarks["timed-target/crystal_electron"] =
                    new TalentDisplayMark("crystal_electron", "电子", "1", false, mark);
            else if (mark.StartsWith("契约自伤", StringComparison.Ordinal) && int.TryParse(mark.AsSpan(4), out int lost) && lost > 0 && lost <= pet.MaxHp)
                spirit.ContractSelfDamage = lost;
            else if (mark == "移调（推算）") spirit.OrpheusModeStates = OrpheusMechanics.ShiftMode;
            else if (mark == "转调（推算）") spirit.OrpheusModeStates = OrpheusMechanics.TransposeMode;
            else if (mark is ['音', '阶', >= '1' and <= '7', '（', '推', '算', '）'])
                spirit.OrpheusStates = (ushort)(1 << (mark[2] - '0'));
            else if (mark is ['刻', '角', '续', '段', '预', '计', '余', >= '1' and <= '9', '回', '合'])
                spirit.OrpheusEchoEndRound = round + (uint)(mark[7] - '0');
        }
        if(pet.RuinQi is int ash)spirit.RuinQi=Math.Clamp(ash,0,10);
        if(pet.QingFu is int coins)spirit.QingFu=Math.Clamp(coins,0,4);
        spirit.Youling=pet.Youling;
        spirit.DeerMarker=pet.DeerMarker;
        if(pet.QingFuCollections is int count){spirit.BloodKey="qingfu";spirit.BloodCount=Math.Clamp(count,0,6);}
        if(pet.DouQi is int fighting)spirit.DouQi=Math.Clamp(fighting,0,100);
        spirit.Demon=Math.Clamp(pet.Demon,0,4);
        spirit.PandoraShadow=pet.PandoraShadow;
        spirit.PandoraShadowUnlocked=pet.PandoraShadowUnlocked;
        if(pet.ArenaMarks!=null)
            foreach(var (key,value) in pet.ArenaMarks)
                spirit.TalentDisplayMarks["arena/"+key]=new TalentDisplayMark(key,"",int.TryParse(value,out _)?value:null,true,value);
        foreach (string value in (pet.BuffIds ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
            if (byte.TryParse(value, out byte status)) spirit.Buffs.Add(new BuffInfo(status, 1, 0));
        var stages = pet.Stages.Split(',');
        for (int stat = 0; stat < Math.Min(stages.Length, spirit.Stages.Length); stat++)
            int.TryParse(stages[stat], out spirit.Stages[stat]);
        foreach (string entry in (pet.Guards ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] parts = entry.Split(':');
            if (parts.Length != 2 || !uint.TryParse(parts[0], out uint id)) continue;
            if (!int.TryParse(parts[1], out int turns) && parts[1] is not ("未知" or "永久")) continue;
            spirit.GuardEffects[id] = new GuardState { SkillId = id, Turns = turns, Permanent = parts[1] == "永久",
                CountdownUnknown = parts[1] == "未知", Scope = id == GuardLifecycleMechanics.SoulPassiveSource ? "ConfusionAndCurse" : RuleBook.Skill(id)?.GuardKnowledgeScope ?? "AllAbnormal" };
        }
        AdviceMove?[] moves = [pet.Slot1, pet.Slot2, pet.Slot3, pet.Slot4];
        for (int slot = 0; slot < moves.Length; slot++)
        {
            if (moves[slot] is not { } move) continue;
            spirit.SkillIds[slot] = move.Id;
            if (move.Pp is byte pp) spirit.SetKnownPp(slot, pp);
            else if (move.EstimatedPp is byte estimate)
            {
                spirit.SetKnownPp(slot, estimate);
                spirit.RetainPpEstimate(slot, false);
            }
        }
        return spirit;
    }

    private static void CheckReplacements()
    {
        var model = new CombatModel();
        var state = model.State;
        state.StartedAt = new DateTime(2026, 12, 25);
        state.Round = 5;
        state.Bar = CombatBar.From(1);
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        var fallen = new SpiritState { Index = 1, Id = 3447, MaxHp = 500, PpKnown = true };
        var reserve = new SpiritState { Index = 2, Id = 3431, Hp = 400, MaxHp = 400, PpKnown = true };
		var other = new SpiritState { Index = 4, Id = 3448, MaxHp = 600 };
        var rival = new SpiritState { Index = 1, Id = 3380, Hp = 300, MaxHp = 500 };
        state.MySpirits.AddRange([fallen, reserve, other]);
        state.RivalSpirits.Add(rival);
		var replacementState = new CombatModel().State;
		replacementState.StartedAt = state.StartedAt;
		replacementState.Round = state.Round;
		replacementState.Bar = CombatBar.From(1);
		replacementState.MyActiveIndex = replacementState.RivalActiveIndex = 1;
		replacementState.MySpirits.Add(new SpiritState { Index = 1, Id = 3447, MaxHp = 500, Hp = 0 });
		replacementState.MySpirits.Add(new SpiritState { Index = 2, Id = 3431, MaxHp = 400, Hp = 400 });
		replacementState.MySpirits.Add(new SpiritState { Index = 4, Id = 3448, MaxHp = 600, Hp = 600 });
		replacementState.RivalSpirits.Add(new SpiritState { Index = 1, Id = 3380, MaxHp = 500, Hp = 300 });
		var fallenBoard = AdviceBoard.Capture(replacementState, null, null);
		Check(fallenBoard.AllowedSwitches.SequenceEqual([2, 4]), $"阵亡补位帧发布全部合法替补，即使普通出招栏关闭 [{string.Join(',', fallenBoard.AllowedSwitches)}]");
        fallen.SkillIds[0] = 4000;
        fallen.Pps[0] = 2;
        reserve.SkillIds[0] = 3983;
        reserve.Pps[0] = 3;
        var snapshot = new BattleSnapshot { State = state, InBattle = true, BroadcastGeneration = 3 };
        var gate = new AdviceActionGate();
        var skill = new BattleAdvice(1, "技能");
        var change = BattleAdvisor.Recommend(state, null);
        Check(change?.Slot == -2 && BattleAdvisor.CanChoose(snapshot), "换宠栏开放时只建议存活的后备宠物");
        var clicks = new List<AdviceAction>();
        CombatBarClickResult? Click(AdviceAction action)
        {
            clicks.Add(action);
            return CombatBarClickResult.Clicked;
        }
        gate.TryClick(snapshot, skill, false, 1, Click);
        gate.TryClick(snapshot, new BattleAdvice(-4, "阵亡目标"), false, 1, Click);
        gate.TryClick(snapshot, new BattleAdvice(-1, "错误槽位"), false, 1, Click);
        state.Bar = CombatBar.From(16);
        gate.TryClick(snapshot, change, false, 1, Click);
        state.Bar = CombatBar.From(17);
        gate.TryClick(snapshot, skill, false, 1, Click);
		fallen.MaxHp = 0;
		gate.TryClick(snapshot, change, false, 1, Click);
		fallen.MaxHp = 500;
        gate.TryClick(new BattleSnapshot { State = state, InBattle = true, Delay = new(true, 1, 2, 0) }, change, false, 1, Click);
		Check(clicks.Count == 0, $"阵亡不能出招、禁换或已确认时不补位，不把未知血量当阵亡 [{string.Join(';', clicks)}]");
        gate.TryClick(snapshot, change, true, 10, Click);
        gate.TryClick(snapshot, change, false, 15, Click);
        Check(clicks.SequenceEqual([new AdviceAction(1, 0, 2, reserve.Id, true)]), "唯一替补无需等待模型，重复快照不二次补位");
        Check(gate.CheckReplacement(snapshot, long.MaxValue) is { Kind: AdviceKind.Warning } &&
            gate.CheckReplacement(snapshot, long.MaxValue) == null, "等待补位确认只能提醒一次");
        state.MyActiveIndex = 2;
        Check(gate.CheckReplacement(snapshot, long.MaxValue) is { Kind: AdviceKind.Info } &&
            gate.CheckReplacement(snapshot, long.MaxValue) == null, "实际换入才确认，重复回报不再提示");
        gate.TryClick(snapshot, skill, false, 20, Click);
        gate.TryClick(snapshot, skill, false, 30, Click);
        Check(clicks.Count == 2 && clicks.Last() == new AdviceAction(2, 3983, 0, 0), "补位后同回合仍能正常选招一次");
        state.MyActiveIndex = 1;
        gate.TryClick(snapshot, change, false, 35, Click);
        Check(clicks.Count == 2, "阵亡旧快照不会再次点选");
        state.Round++;
        other.Hp = 350;
        gate.TryClick(snapshot, change, true, 40, Click);
        gate.TryClick(snapshot, change, true, 60000, Click);
        Check(clicks.Count == 2, "多个替补时持续等待，不抢点本地建议");
        gate.TryClick(snapshot, change, false, 60001, Click);
        Check(clicks.Count == 3 && clicks.Last().Replacement, "模型不可用时按本地换宠建议补位");
        state.Round++;
        gate.TryClick(snapshot, change, true, 3000, Click);
        gate.TryClick(snapshot, new BattleAdvice(-4, "模型补位", true), false, 3200, Click);
        Check(clicks.Count == 4 && clicks.Last().Target == 4, "模型及时到达时换入模型指定的存活替补");
        state.MyActiveIndex = 2;
        Check(gate.CheckReplacement(snapshot, long.MaxValue) is { Kind: AdviceKind.Warning } mismatch &&
            mismatch.Text.Contains("请求 4 号，实际为 2 号"), "实际换入不同阵位必须明确告知");
        state.MyActiveIndex = 1;
        state.Round++;
        rival.Hp = 0;
        Check(!BattleAdvisor.CanChoose(snapshot), "对方全灭等待结算");
        state.RivalSpirits.Add(new SpiritState { Index = 3, Id = 3362, Hp = 500, MaxHp = 500 });
        Check(BattleAdvisor.CanChoose(snapshot) && BattleAdvisor.Recommend(state, null)?.Slot == -2, "双倒时双方有替补可独立选择");
        var closed = gate.TryClick(snapshot, change, false, 1, _ => CombatBarClickResult.SelectionBarClosed);
        gate.TryClick(snapshot, change, false, 1, Click);
        Check(closed == CombatBarClickResult.Waiting && clicks.Count == 4, "同一补位通知不能连续点击");
        gate.TryClick(snapshot, change, false, 2, Click);
        Check(clicks.Count == 5, "新通知到达后补位成功");
        var animation = new BattleSnapshot { State = state, InBattle = true, BroadcastGeneration = 3, Phase = DecisionPhase.Animation };
        state.Round++;
        gate.TryClick(animation, change, false, 1, _ => throw new InvalidOperationException("动画期间不应调用应急换宠"));
        gate.TryClick(animation, change, false, 2, Click);
        Check(clicks.Count == 5 && !gate.Reserved && BattleAdvisor.CanPlan(animation), "动画期间可预选，不能提交或预约补点");
        gate.TryClick(snapshot, change, false, 3, Click);
        Check(clicks.Count == 6 && clicks.Last().Replacement, "阵亡等到开栏后提交补位");
        state.Round++;
        gate.TryClick(animation, change, false, 1, _ => CombatBarClickResult.Unavailable);
        gate.TryClick(animation, change, false, 1, Click);
        Check(clicks.Count == 6, "补位栏暂不可用时不轮询");
        gate.TryClick(snapshot, change, false, null, Click);
        gate.TryClick(snapshot, change, false, 2, Click);
        Check(clicks.Count == 7, "确认未点选后可手动执行，后续开栏不重复提交");
        state.Round++;
        gate.TryClick(snapshot, change, false, 95000, _ => CombatBarClickResult.ActionChosen);
        gate.TryClick(snapshot, change, false, 96000, Click);
        Check(clicks.Count == 7, "玩家已选替补，开栏后不重复补位");
        var ready = new BattleSnapshot { State = state, InBattle = true, BroadcastGeneration = 3, DecisionOpenedAtMs = 1000 };
        state.Round++;
        var selected = new BattleAdvice(-4, "模型补位", true);
        gate.TryClick(ready, selected, false, 1, _ => CombatBarClickResult.Unavailable);
        Check(gate.Reserved, "开栏后换宠界面暂不可用，保留原补位目标");
        gate.TryClick(ready, selected, false, 1, Click, retryReservation: true);
        gate.TryClick(ready, selected, false, 1, Click, retryReservation: true);
        Check(clicks.Count == 8 && clicks.Last().Target == 4 && !gate.Reserved, "复核后只点一次原 AI 补位");
        state.Round++;
        int attempts = 0;
        for (int i = 0; i < 6; i++)
            gate.TryClick(ready, selected, false, 1, _ => { attempts++; return CombatBarClickResult.Unavailable; },
                retryReservation: i != 0);
        Check(attempts == 3 && !gate.Reserved, "补位持续不可用时最多额外复核两次");
        state.Round++;
        gate.TryClick(ready, selected, false, 1, _ => CombatBarClickResult.Unavailable);
        gate.TryClick(ready, change, false, 1, Click, retryReservation: true);
        Check(!gate.Reserved && clicks.Count == 8, "建议变化不能沿用旧的补位预约");
        state.Round++;
        gate.TryClick(ready, selected, false, 1, _ => CombatBarClickResult.Unknown);
        gate.TryClick(ready, selected, false, 2, Click);
        Check(!gate.Reserved && clicks.Count == 8, "结果未知不能再次补位");
        var watcher = (BattleWatcher)RuntimeHelpers.GetUninitializedObject(typeof(BattleWatcher));
        void Field(string name, object value) => typeof(BattleWatcher).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(watcher, value);
        void Observe(string name, params object[] args) =>
            typeof(BattleWatcher).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(watcher, args);
        Field("_stateLock", new object());
        Field("_socketTap", RuntimeHelpers.GetUninitializedObject(typeof(SocketTap)));
        Field("jSnywPdjHxo", model);
        Field("dKpywoERfBn", new CombatRules(model));
        Field("mWqywLrgcG3", RuntimeHelpers.GetUninitializedObject(typeof(BattleBroadcast)));
        typeof(BattleWatcher).GetProperty("SceneReady")!.SetValue(watcher, true);
        typeof(BattleWatcher).GetProperty("InBattle")!.SetValue(watcher, true);
        Check(watcher.GetActionWindow(1, 0, 2, true)?.Species == reserve.Id, "最终窗口复核允许已确认阵亡的补位");
        var early = new BattleSnapshot { State = state.Copy(), InBattle = true, Phase = DecisionPhase.Animation };
        Field("YebywDuE9PB", early);
        Check(watcher.SubmitEmergencySwitch(early, 2).Status == BattleWatcher.SwitchStatus.Unavailable,
            "应急操作也不能在动画期间抢发");
        Observe("ObserveEmergencyReady", false);
        var opened = new BattleSnapshot { State = state.Copy(), InBattle = true, Phase = DecisionPhase.Ready };
        Field("YebywDuE9PB", opened);
        Check(watcher.SubmitEmergencySwitch(early, 2).Status == BattleWatcher.SwitchStatus.Changed &&
            watcher.SubmitEmergencySwitch(opened, 2, replacement: new AdviceAction(1, 0, 2, other.Id, true)).Status ==
                BattleWatcher.SwitchStatus.Changed, "当前快照及替补身份必须一致");
        typeof(BattleWatcher).GetMethod("NoteSubmission", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(watcher, [1, 0u, 4, DecisionSource.Native]);
        Check(watcher.GetActionWindow(1, 0, 2, true)?.Submitted == true, "原生补位已提交时不得再选其他替补");
        Check(watcher.SubmitEmergencySwitch(opened, 2, replacement: new AdviceAction(1, 0, 2, reserve.Id, true)).Status ==
            BattleWatcher.SwitchStatus.AlreadySubmitted, "玩家先选时，联动不得覆盖或再次请求");
        state.Round++;
        Check(watcher.GetActionWindow(1, 0, 2, true)?.Submitted == false, "原生补位不跨回合占用");
        Check(watcher.GetActionWindow(1, 0, 2) == null && watcher.GetActionWindow(1, 4000, 2, true) == null,
            "普通预约和技能不能借补位执行");
        reserve.Hp = 0;
        Check(watcher.GetActionWindow(1, 0, 2, true) == null, "点选前替补阵亡则取消");
        reserve.Hp = 400;
        fallen.Hp = 100;
        Check(watcher.GetActionWindow(1, 0, 2, true) == null && watcher.GetActionWindow(1, 0, 2) != null,
            "原宠复活拒绝过期补位，正常换宠不受影响");

        fallen.Hp = 0;
        rival.Hp = 300;
        state.MyUin = 10001;
        state.RivalUin = 10002;
        var rules = new CombatRules(model);
        var broadcast = new BattleBroadcast();
        rules.Delay.Enabled = true;
        rules.Delay.Begin(true);
        rules.Delay.Ready(100);
        rules.DecisionOpenedAtMs = 100;
        rules.Phase = DecisionPhase.Ready;
        rules.Delay.ActionAck(200);
        Observe("ObserveEmergencyReady", false);
        Observe("MarkSwitchSubmitted", 1, 4, DecisionSource.Linked);
        Check(watcher.GetActionWindow(1, 0, 2, true) is { Submitted: true, Ready: true },
            "补位请求只占用阵亡位，等待实际上场");
        var arrived = new ReplaceSpirit { Id = state.MyUin, OldIndex = 1, NewIndex = 2, CanCombat = 17 };
        CombatRound.Switch(model, rules, broadcast, arrived, null, 300);
        Observe("ObserveEmergencySwitch", arrived);
        Check(watcher.GetActionWindow(2, 3983) is { Submitted: false, Ready: true, Allowed: true },
            "建议4号实际上2号，同回合2号首招不能被应急补位占用");
        Check(watcher.SubmitEmergencySwitch(opened, 4).Status == BattleWatcher.SwitchStatus.Changed,
            "实际换入后旧补位不能变成主动换宠");
        bool CanAct() => BattleAdvisor.CanChoose(new BattleSnapshot { State = state, InBattle = true, Delay = rules.Delay.Snapshot });
        Check(state.MyActiveIndex == 2 && CanAct() && rules.Delay.Snapshot.AckAt == null, "补位回报清除补位确认，不封锁新上场宠物");
        Check(rules.DecisionOpenedAtMs == 300, "补位后重新计算普通行动的等待时间");
        rules.Delay.ActionAck(400);
        Check(!CanAct(), "补位后正式出招已确认，不再点选");
        Observe("MarkSwitchSubmitted", 2, 4, DecisionSource.ManualEmergency);
        Check(watcher.GetActionWindow(2, 3983)?.Submitted == true, "普通应急换宠仍占用本回合行动");
        CombatRound.Switch(model, rules, broadcast, new ReplaceSpirit { Id = state.MyUin, OldIndex = 2, NewIndex = 4, CanCombat = 17 }, null, 500);
        Check(!CanAct() && rules.Delay.Snapshot.AckAt == 500, "普通主动换宠仍算本回合行动");
        Check(rules.DecisionOpenedAtMs == 300, "主动换宠不重置等待时间");
    }

    private static void CheckAdviceLink()
    {
        var session = new AdviceLinkSession();
        var idle = new BattleSnapshot { State = new CombatModel().State };
        var game = new BattleSnapshot { InBattle = true, State = new CombatModel().State, BroadcastGeneration = 1 };
        var next = new BattleSnapshot { InBattle = true, State = new CombatModel().State, BroadcastGeneration = 2 };
        session.Observe(game, true, true);
        Check(!session.Enabled && !session.Linked, "只开推荐不自动联动");
        session.Arm();
        session.Observe(idle, true, true);
        session.Observe(game, false, true);
        Check(session.Enabled && !session.Linked && !session.Matches(game), "开局前点击联动，空闲和过期快照不消耗预约");
        session.Stop();
        session.Observe(game, true, true);
        Check(!session.Linked && !session.Enabled, "取消后开局不执行");
        session.Arm();
        session.Observe(game, true, false);
        Check(!session.Enabled, "回放、自动任务或切换推荐取消联动");
        session.Arm();
        session.Observe(game, true, true);
        session.Observe(idle, false, true);
        Check(session.Matches(game) && !session.Matches(next), "只绑定本场，忽略上一场延迟刷新");
        session.Observe(next, true, true);
        Check(session.Enabled && session.Matches(next) && !session.Matches(game), "漏掉结算时只接管最新一局");
        session.Observe(idle, true, true);
        Check(session.Enabled && !session.Linked, "空闲时保留开关，解除对局绑定");
        session.Observe(game, true, true);
        game.State.Finished = 1;
        session.Observe(game, true, true);
        session.Observe(game, true, true);
        Check(session.Enabled && !session.Linked, "重复结算后保持联动但不能点选");
        session.Observe(next, true, true);
        session.Observe(game, false, true);
        Check(session.Enabled && session.Matches(next), "结算后自动联动下一场，旧结算刷新不影响新局");
        session.Stop();
        session.Observe(next, true, true);
        Check(!session.Enabled && !session.Linked, "手动停止后不再接管");
    }

    private static void CheckAutoMatch()
    {
        var run = new AutoMatchSession();
        var link = new AdviceLinkSession();
        link.Arm();
        Size size = new(960, 560);
        MatchLabel mode = new("系 别 排 位 赛", 470, 90), start = new("开 始 匹 配", 470, 440);
        MatchLabel win = new("战斗胜利", 470, 120), confirm = new("确定", 470, 400), again = new("再来一局", 580, 410);
        MatchLabel? Screen(params MatchLabel[] lines)
        {
            if (run.ReadScreen(lines, size) is not { } click) return null;
            run.Commit(click);
            return click.Button;
        }
        bool Twice(params MatchLabel[] lines) => Screen(lines) != null || Screen(lines) != null;
        BattleSnapshot Game(int generation, byte type = 21)
        {
            var game = new BattleSnapshot { State = new CombatModel().State, BroadcastGeneration = generation, InBattle = true };
            game.State.CombatType = type;
            return game;
        }
        bool Observe(BattleSnapshot snapshot)
        {
            if (!run.Observe(snapshot, link)) return false;
            link.Observe(snapshot, true, true);
            return true;
        }
        Check(!Twice(win, confirm) && !Twice(start) && !Twice(mode, start, start), "挂机不点旧结算、未知模式或多个匹配入口");
        Check(!Twice(mode, start, new("天梯赛", 100, 80)), "多种模式并列时等待手动选择");
        Check(Screen(mode, start) == null && Screen(mode, start with { X = 620 }) == null &&
            Screen(mode, start) == null && Screen(mode, start)?.Text == "开始匹配", "匹配按钮需要两次相同识别");
        Check(!Twice(mode, start) && run.Phase == MatchPhase.Waiting, "等游戏响应时不连点");
        run.TimedOut();
        Check(!Twice(new("天梯赛", 470, 90), start) && Twice(mode, start), "明确超时后只重排原模式");
        var game = Game(1);
        Check(Observe(game) && link.Matches(game) && !Twice(win, confirm) && !Twice(mode, start), "实战完全由联动控制");
        Check(!Observe(Game(2)) && !Observe(new BattleSnapshot { State = game.State, BroadcastGeneration = 1 }), "跳局或无结算的空闲刷新不能重新排队");
        var stale = Game(2);
        stale.State.Finished = 1;
        Check(!Observe(stale), "别局结束不能授权本局结算");
        game.State.Finished = 1;
        Check(Observe(game) && Observe(game) && run.Completed == 1 && link.Enabled && !link.Linked, "只结算一次并解除上一局绑定");
        Check(!Twice(confirm) && !Twice(win, confirm, new("购买", 80, 90)) && !Twice(win, confirm, new("取消", 510, 400)),
            "不点通用确认、购买和取消弹框");
        Check(Twice(win, confirm) && !Twice(win, confirm), "已确认的结算按钮不重复点击");
        Check(!Twice(new("天梯赛", 450, 90), start) && !Twice(mode, start with { X = 640 }), "不改排另一模式或另一个位置");
        Check(Twice(mode, start) && run.Phase == MatchPhase.Waiting, "回到相同匹配页再次排队");
        Check(!Observe(Game(3, 17)) && !Observe(Game(3, 3)), "跨模式和好友局不接管");
        var next = Game(3);
        Check(Observe(next) && link.Matches(next), "新一局独立联动");
        next.State.Finished = 2;
        Check(Observe(next) && run.Completed == 2 && Screen(win, confirm, again) == null &&
            Screen(win, confirm, again)?.Text == "再来一局" && !Twice(mode, start), "第二局直接再来时不重复排队");
        var watcher = (BattleWatcher)RuntimeHelpers.GetUninitializedObject(typeof(BattleWatcher));
        typeof(BattleWatcher).GetField("_stateLock", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(watcher, new object());
        void Event(string name, params object[] args) =>
            typeof(BattleWatcher).GetMethod("ObserveIntimacyMatch" + name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(watcher, args);
        Event("Request", 722514u, 123u, 1L);
        Check(watcher.MatchQueueStatus.Pending, "已发出匹配请求，等待回执期间不重复点击");
        Event("Reply", 722514u, 123u, new byte[] { 10, 2, 8, 0 });
        Event("Cancel", 722199u, 123u);
        Check(watcher.MatchQueueStatus == (true, 0, 0), "其他模式的取消不影响当前排队");
        Event("Cancel", 722515u, 123u);
        Check(watcher.MatchQueueStatus == (false, 1, 0), "手动取消匹配使本次挂机失效");
        Event("Request", 722201u, 123u, 2L);
        Event("Reply", 722201u, 123u, new byte[] { 10, 2, 8, 1 });
        Check(watcher.MatchQueueStatus == (false, 2, 0), "拒绝匹配不重复请求");
        Event("Request", 722514u, 123u, 3L);
        byte[] message = System.Text.Encoding.UTF8.GetBytes("匹配不到对手");
        byte[] status = [8, 255, 255, 255, 255, 15, 18, (byte)message.Length, .. message];
        Event("Reply", 722514u, 123u, new byte[] { 10, (byte)status.Length }.Concat(status).ToArray());
        Check(watcher.MatchQueueStatus == (false, 2, 1), "匹配超时与手动取消、拒绝匹配区分");
        using var before = new Bitmap(960, 560);
        using var after = new Bitmap(960, 560);
        Check(MatchButtonReader.SameButton(before, after, start), "相同画面允许点选");
        using (var paint = Graphics.FromImage(after)) paint.FillRectangle(Brushes.White, 435, 425, 70, 30);
        Check(!MatchButtonReader.SameButton(before, after, start), "识别后按钮被遮住则不点选");
        if (Environment.GetEnvironmentVariable("MIMI_TEST_OCR") != "1") return;
        using var reader = new MatchButtonReader();
        using var image = new Bitmap(size.Width, size.Height);
        using var graphics = Graphics.FromImage(image);
        using var font = new Font("Microsoft YaHei", 23, GraphicsUnit.Point);
        MatchLabel[] Read(string title, string button)
        {
            graphics.Clear(Color.Navy);
            graphics.DrawString(title, font, Brushes.White, 400, 100);
            graphics.DrawString(button, font, Brushes.White, 400, 430);
            return reader.ReadAsync(image).WaitAsync(TimeSpan.FromSeconds(15)).GetAwaiter().GetResult();
        }
        run = new AutoMatchSession();
        link.Arm();
        Check(Screen(Read("系别排位赛", "开始匹配")) == null &&
            Screen(Read("系别排位赛", "开始匹配")) is { Text: "开始匹配", X: > 400 and < 560, Y: > 430 and < 480 }, "Windows OCR 实测匹配按钮");
        game = Game(4);
        Check(Observe(game), "识别匹配后进入实战");
        game.State.Finished = 1;
        Check(Observe(game) && Screen(Read("战斗胜利", "确定")) == null &&
            Screen(Read("战斗胜利", "确定")) is { Text: "确定" }, "Windows OCR 实测结算按钮");
    }

    private static void CheckAiPanel()
    {
        var startup=System.Text.Json.JsonSerializer.Deserialize<MxClient.Core.AppConfig>("{}")!;
        Check(startup.UseCodexAdvice && startup.AdviceProviders is {LocalZero:true,LocalCuda:false},
            "旧配置未指定来源时默认启用灿灿号");
        startup.ShowBattleAdvice=false;
        var disabled=System.Text.Json.JsonSerializer.Deserialize<MxClient.Core.AppConfig>(
            System.Text.Json.JsonSerializer.Serialize(startup))!;
        Check(!disabled.UseCodexAdvice && !disabled.ShowBattleAdvice,"关闭推荐后重启保持关闭");
        var events = new List<string>();
        using var panel = new MxClient.UI.Recovered.AiAssistantPanel(_ => { }, () => events.Add("execute"),
            () => events.Add("link"), () => events.Add("match"), () => events.Add("duel"))
            {TrainBag=()=>events.Add("train")};
        var controls = panel.Controls.Cast<Control>().ToArray();
        var buttons = controls.OfType<Button>().ToArray();
        var source=controls.OfType<ComboBox>().Single(c=>c.AccessibleName=="推荐来源");
        var model=controls.OfType<ComboBox>().Single(c=>c.AccessibleName=="灿灿号模型");
        Check(source.Items.Count == 5, "AI助手保留五种推荐来源");
        source.SelectedIndex=3;
        Check(!model.Visible,"选择 CUDA 时隐藏灿灿号模型");
        source.SelectedIndex=4;
        Check(model.Visible && model.Items.Contains(ZeroSearch.BuiltIn) &&
              Equals(model.SelectedItem,ZeroSearch.SelectedName),"模型列表显示当前版本和内置备选");
        Check(buttons.Select(b => b.Text).SequenceEqual(["执行推荐", "AI联动", "AI挂机", "灿灿号对弈", "训练当前背包"]), "实战、练习与训练按钮");
        foreach (var button in buttons) button.PerformClick();
        Check(events.SequenceEqual(["execute", "link", "match", "duel", "train"]), "每个按钮仅执行对应回调一次");
        panel.SetAutomation(true, false);
        Check(buttons[1].Text == "停止联动" && buttons[1].Enabled, "持续联动可停止");
        panel.SetAutomation(true, true);
        Check(buttons[2].Text == "停止挂机" && !buttons[1].Enabled, "连续匹配时只保留一个停止按钮");
        panel.SetAutomation(false, false);
        Check(buttons[1].Text == "AI联动" && buttons[1].Enabled && buttons[2].Text == "AI挂机", "停止后恢复初始状态");
        foreach (float scale in new[] { 1f, 0.8f, 1.25f, 1.5f, 1f })
        {
            panel.Size = new Size((int)(959 * scale), (int)(133 * scale));
            panel.ApplyScale(scale);
            Check(controls.All(c => panel.ClientRectangle.Contains(c.Bounds)) &&
                controls.All(a=>controls.All(b=>a==b || !a.Bounds.IntersectsWith(b.Bounds))), $"AI助手缩放 {scale} 无遮挡");
        }
    }

    internal static void Run(string directory)
    {
        var buildTabs = typeof(MxClient.UI.GameForm).GetMethod("BuildAssistantTabs", BindingFlags.Static | BindingFlags.NonPublic)!;
        foreach (bool concise in new[] { false, true })
        {
            var tabs = ((IEnumerable<ToggleRegionLayout>)buildTabs.Invoke(null, [concise])!).ToArray();
            Check(tabs.Count(tab => tab.TabName == "AI助手") == 1 &&
                tabs.All(tab => tab.TabName is not ("AI推荐" or "AI联动" or "执行推荐" or "AI挂机" or "灿灿号")),
                "主栏只保留一个 AI助手 入口");
            Check(tabs[2].TabName == "对战助手" && tabs[3].TabName == "宠物助手" && tabs[4].TabName == "AI助手",
                "AI助手未改变原有的对战和宠物页序号");
            Check(tabs.All(tab => ClientControlLayoutDefaults.j3NyH470GU9.Contains(tab.qw3ygsFxW1V.R)) &&
                tabs.Zip(tabs.Skip(1)).All(pair => pair.First.qw3ygsFxW1V.R.Right <= pair.Second.qw3ygsFxW1V.R.Left),
                "主栏按钮不越界、不重叠");
        }
        CheckAiPanel();
        using var host = new PictureBox();
        using var overlay = new BattleSkillEffectOverlay(host);
        var catalog = CombatCatalog.Load(Path.Combine(directory, "data"));
        Codex.Load(Path.Combine(directory, "data"));
        CheckAdviceLink();
        CheckAutoMatch();
        CheckAdviceActions();
        CheckReplacements();
        CheckOpening(catalog);
        CheckForecast(catalog, overlay);
        CheckControl(catalog);
        CheckTradeAndGuards(catalog, overlay);
        AdviceStrategyChecks.Run(catalog);
        PetDuel.Check(catalog);
        AdviceSessionLifecycleChecks.Run(catalog);
        var model = new CombatModel();
        var state = model.State;
        state.Bar = CombatBar.From(17);
        state.StartedAt = new DateTime(2026, 12, 24);
        state.MyUin = 987654321;
        state.RivalUin = 876543210;
        state.MyName = "不要发送昵称";
        state.RivalName = "不要发送对手昵称";
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        var pet = new SpiritState { Index = 1, Id = 3447, Hp = 400, MaxHp = 500, FrostPact = 12, FrostDragonIceFrost = true };
        var rival = new SpiritState { Index = 1, Id = 3448, Hp = 480, MaxHp = 500 };
        state.MySpirits.Add(pet);
        state.RivalSpirits.Add(rival);
        for (int index = 2; index <= 7; index++)
        {
            state.MySpirits.Add(new SpiritState { Index = index, Id = 3431, Hp = 300, MaxHp = 400 });
            state.RivalSpirits.Add(new SpiritState { Index = index, Id = 3380, Hp = 300, MaxHp = 400 });
        }
        void SetMoves(params ushort[] moves)
        {
            Array.Clear(pet.SkillIds);
            moves.CopyTo(pet.SkillIds, 0);
            Array.Fill(pet.Pps, (byte)4);
            pet.PpKnown = true;
        }
        BattleAdvice? Local() => BattleAdvisor.Recommend(state, catalog);
        AdviceBoard Capture() => AdviceBoard.Capture(state, catalog, Local());
        bool Ready() => BattleAdvisor.CanChoose(new BattleSnapshot { InBattle = true, State = state, HasSubmittedSkill = model.HasSubmittedSkill });
        SetMoves(3998, 4000, 3997, 3999);
        Check(Ready() && Local()?.Slot == 1, "12层有冰霜应推荐8速");
        pet.FrostPact = 13;
        Check(Local()?.Slot == 2, "13层应推荐10速");
        pet.Pps[1] = 0;
        Check(Local()?.Slot != 2, "不能推荐耗尽的技能");
        pet.IncreasePpEstimate(1, 1, 5);
        Check(Capture().Mine[0].Slot2 is { EstimatedPp: 1, Pp: null }, "估算PP不能当实值");
        Check(AdviceSummary.Describe(Capture()).Contains("估算1"), "控制台区分估算PP");
        string[] Labels() => (string[])typeof(BattleSkillEffectOverlay).GetField("_skillLabels", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(overlay)!;
        overlay.UpdatePresentation(state, false, false, false, false, false, Local());
        Check(Labels()[1].StartsWith("★ 本地推荐·PP估算") && Labels().Count(label => label.Length > 0) == 1, "只在推荐技能上绘制，标记开关独立");
        var estimator = new ZeroSearch(catalog);
        var position = state.Copy();
        Check(estimator.EstimateLive(new BattleSnapshot { InBattle = true, State = position }) == null,
            "资料未齐时不显示胜率");
        foreach (var member in position.MySpirits.Concat(position.RivalSpirits))
            if (member.SkillIds[0] == 0) member.SkillIds[0] = 4002;
        var reading = estimator.EstimateLive(new BattleSnapshot { InBattle = true, State = position });
        Check(reading is { Probability: >= 0 and <= 1, Uncertain: true } && position.MyActive!.KnownPpAt(1)==null,
            "估算 PP 的局面标记为粗估且不修改实况");
        Check(estimator.EstimateLive(new BattleSnapshot { InBattle = true, State = position, Phase = DecisionPhase.Resolving }) == null &&
            estimator.EstimateLive(new BattleSnapshot { InBattle = false, State = position }) == null, "结算或离场时隐藏胜率");
        overlay.UpdatePresentation(state, false, false, false, false, false, null, winEstimate: reading);
        Check(overlay.WinEstimate == reading && Labels().All(string.IsNullOrEmpty), "胜率不依赖可执行建议");
        overlay.UpdatePresentation(state, false, false, false, false, false, null);
        Check(Labels().All(string.IsNullOrEmpty) && overlay.WinEstimate == null, "关闭后清除标签与胜率");
        pet.PpKnown = false;
        Check(Local() == null && Capture().AllowedSlots.Length == 0 && Capture().Mine[0].Slot1?.Pp == null, "未知PP不当0也不推荐");
        pet.Id = 3448;
        SetMoves(4002, 4004, 4003, 4005);
        Check(Local()?.Reason.Contains("剑气+1") == true, "无强化首招也加1");
        rival.Stages[0] = 2;
        Check(Local()?.Reason.Contains("剑气+3") == true && rival.FrostSwordQi == 0, "首招先算血脉，不修改实际层数");
        overlay.UpdatePresentation(state, false, false, false, true, false, Local());
        Check(Labels()[1].Contains("非必中 · 不清强") && Labels()[1].Contains("首招敌气+3"), "剑气只增加追伤，不能使12速必中");
        pet.FrostSwordIntent = 1;
        overlay.UpdatePresentation(state, false, false, false, true, false, Local());
        Check(Labels()[1].Contains("\n必中 · 强制清强"), "自身剑意使12速必中");
        pet.FrostSwordIntent = 0;
        pet.Hp = 200;
        Check(Local()?.Slot == 1, "低血防控");
        pet.Hp = 400;
        state.Round = pet.FrostSwordComboStart = 1;
        pet.FrostSwordComboLength = 2;
        Check(!Ready(), "12速连招期间不提示重新出招");
        state.Round++;
        Check(Ready(), "连招结束恢复推荐");
        pet.Id = 3431;
        SetMoves(3983, 3984, 3985, 3986);
        Check(Local()?.Slot == 2, "小玉对正强优先帽子");
        rival.XiaoyuHat = true;
        Check(Local()?.Slot == 3, "有帽子改补衣裳");
        pet.Id = 3380;
        SetMoves(3846, 3847, 3848, 3849);
        rival.LingLu = 1;
        Check(Local()?.Reason.Contains("驱逐") == true, "泷景驱逐");
        rival.ImmuneExpel = true;
        Check(Local()?.Reason.Contains("驱逐") != true, "免驱逐");
        pet.LingNeng = 2;
        pet.Pps[0] = 0;
        Check(Local()?.Slot == 4, "泷景补PP");
        var board = Capture();
        var prompt = CodexBattleAdvisor.Prompt(board);
        Check(prompt == CodexBattleAdvisor.Prompt(board with { Local = new BattleAdvice(1, "不应发送兜底建议") }) &&
            prompt.Contains("最快控制") && prompt.Contains("ControlRisk") == (board.Forecast?.ControlRisk != null),
            "模型根据技能与战况独立决策，不预填本地选招");
        Check(prompt.Contains("name: mimi-battle-turn") && prompt.Contains("逐槽结算") && prompt.Contains("AllowedSwitches"), "每次选招使用随程序打包的实时战术Skill和局面");
        string updatedPrompt = CodexBattleAdvisor.Prompt(board with
        {
            Mine = [board.Mine[0] with { Hp = (ushort)(board.Mine[0].Hp - 1) }, .. board.Mine.Skip(1)]
        });
        int liveState = prompt.IndexOf("\"Battle\":", StringComparison.Ordinal);
        Check(liveState > 0 && updatedPrompt.StartsWith(prompt[..liveState], StringComparison.Ordinal),
            "血量和PP变化位于稳定规则前缀之后，保留服务端前缀缓存");
        var plain = board.Mine[0] with { Species = 108, Slot1 = null, Slot2 = null, Slot3 = null, Slot4 = null };
        var empty = board with { Mine = [plain], Rival = [plain], Weather = 0, WeatherLeft = 0, Forecast = null };
        CheckCombos(empty, catalog);
        CheckOrpheusEcho(catalog);
        string basic = CodexBattleAdvisor.Prompt(empty);
        foreach (bool strategy in new[] { false, true })
        {
            using var payload = System.Text.Json.JsonDocument.Parse(CodexBattleAdvisor.Prompt(empty, strategy, envelope: true));
            string rules = payload.RootElement.GetProperty("context").GetProperty("TurnRules").GetString()!;
            Check(rules.Contains("本回合、下一回合、再下一回合") && rules.Contains("最优路线的第一步") &&
                rules.Contains("后手重新施控") && rules.Contains("双方都换") && rules.Contains("接场后第一招"),
                $"{(strategy ? "全局" : "实时")}无专精时也要向后看两回合，算后手重控、换宠与接招");
        }
        Check(!basic.Contains("血月（13") && !basic.Contains("天魔解体") && !basic.Contains("泰山压顶"), "常驻指令不携带无关技能或天气");
        Check(CodexBattleAdvisor.Prompt(empty with { Weather = 13, WeatherLeft = 1 }).Contains("血月（13"), "无召唤技能也按场上天气加载血月");
        foreach (ushort skill in new ushort[] { 1429, 1540, 1768, 3022 })
        {
            var carrier = plain with { Slot1 = new AdviceMove(skill, 1, null, null, null, null, null, null, null, null) };
            string marker = $"（{skill}，通用";
            string shared = CodexBattleAdvisor.Prompt(empty with { Mine = [carrier], Rival = [plain, carrier] });
            Check(shared.Split(marker).Length == 2 && !shared.Contains("# 冥铠战士") && !shared.Contains("# 微笑柴可"), "通用技能按槽去重，不捆绑宠物");
            Check(CodexBattleAdvisor.Prompt(empty with { Rival = [plain, carrier] }, strategy: true).Contains(marker), "仅对手场下携带也能匹配通用技");
        }
        (uint Species, string Heading)[] guides = [(3004, "# 阿努拉尼（3004）"), (3446, "# 幽烬巨魔（3446）"),
            (3300, "# 超强水晶巨人（3300）"), (2908, "# 史小韵（2908）"), (3244, "# 俄尔普斯（3244）"),
            (2579, "# 火云邪神（2579）"), (3338, "# 墨菲斯（3338）"), (3147, "# 冥铠战士（3147）"),
            (2661, "# 凯路斯（2661）"), (3443, "# 微笑柴可（3443）"), (3447, "# 碎镜冰龙王（3447）")];
        Check(guides.All(guide => !prompt.Contains(guide.Heading)), "阵容无对应宠物时不附详细规则");
        foreach (var guide in guides)
        {
            var opponent = board.Rival[1] with { Species = guide.Species };
            var match = board with { Rival = [board.Rival[0], opponent] };
            string details = CodexBattleAdvisor.Prompt(match, strategy: true);
            Check(guides.All(other => details.Contains(other.Heading) == (other.Species == guide.Species)), "对手场下宠物只加载对应规则");
            var turn = match with { OpeningPlan = "按对位调整" };
            Check(!CodexBattleAdvisor.Prompt(turn).Contains(guide.Heading), "普通回合省略场下长篇详解");
            Check(CodexBattleAdvisor.Prompt(turn with { Rival = [opponent with { Active = true }] }).Contains(guide.Heading), "换入前台立即恢复详细规则");
            Check(CodexBattleAdvisor.Prompt(turn with { Mine = [board.Mine[0] with { Hp = 0 }, opponent] }).Contains(guide.Heading), "阵亡补位恢复候选宠物资料");
            var mirror = match with { Mine = [board.Mine[0] with { Species = guide.Species }] };
            Check(CodexBattleAdvisor.Prompt(mirror).Split(guide.Heading).Length == 2, "双方同种只附一次规则");
            Check(CodexBattleAdvisor.Prompt(mirror with { Rival = board.Rival }).Contains(guide.Heading), "仅我方携带也附规则");
        }
        Check(!board.SameDecision(board with { BattleStart = board.BattleStart.AddSeconds(1) }), "同阵容新对局不复用旧建议");
        Check(board.Mine.Length == 6 && board.Rival.Length == 6 && board.Mine[0].Slot2?.Name?.Length > 0, "数据库按出战宠物和技能裁剪");
        Check(!new[] { "不要发送", "987654321", "876543210", "Uin", "BattleStart", "2026-12-24" }.Any(prompt.Contains), "身份信息不得进入提示");
        Check(!new[] { "不要发送", "987654321", "876543210", "Uin", "BattleStart" }.Any(AdviceSummary.Describe(board).Contains), "控制台不得展示身份信息");
        Check(board.SameDecision(Capture()), "相同快照去重");
        rival.Hp--;
        Check(!board.SameDecision(Capture()) && board.Rival[0].Hp == 480, "变化可识别，旧数据不变");
        state.RivalActiveIndex = 2;
        var switched = Capture();
        Check(!board.SameDecision(switched), "换宠重新决策");
        var ai = new BattleAdvice(2, "尝试压制", true);
        overlay.UpdatePresentation(state, false, false, false, false, false, ai);
        overlay.UpdatePresentation(state, false, false, false, false, false, ai);
        Check(Labels()[1] == "★ AI推荐\n✓ 尝试压制" && Labels().Count(label => label.Length > 0) == 1, "重复AI建议不叠加，不残留旧推荐");
        Check(CodexBattleAdvisor.Parse("""{"slot":2,"reason":"清除强化"}""", board.AllowedSlots)?.Slot == 2, "合法输出");
        foreach (string bad in new[] { "not json", """{"slot":1,"reason":"已耗尽"}""", """{"slot":2,"reason":"错误","command":"伪造"}""", """{"slot":2,"reason":"<script>"}""" })
            Check(CodexBattleAdvisor.Parse(bad, board.AllowedSlots) == null, "无效输出必须拒绝");
        model.NoteSkillSent(3847, 1);
        Check(!Ready() && model.HasSubmittedSkill, "出招后撤销");
        model.NoteActionAck(1, 1, 2, 3);
        Check(!Ready(), "出招已确认仍等待结算");
        state.Round++;
        Check(Ready(), "下一回合恢复");
        state.Finished = 1;
        Check(!Ready(), "结束停止推荐");
        CheckSession(board, switched, host);
        Console.WriteLine($"实时推荐 {count} 项检查通过；仅模拟模型回复。");
    }

    private static void CheckCombos(AdviceBoard empty, CombatCatalog catalog)
    {
        AdvicePet Lead(uint species, ushort first, ushort second) => empty.Mine[0] with
        {
            Species = species, Hp = 500, Active = true,
            Slot1 = new AdviceMove(first, 1, null, null, null, null, null, null, null, null),
            Slot2 = new AdviceMove(second, 1, null, null, null, null, null, null, null, null)
        };
        System.Text.Json.JsonDocument Context(AdviceBoard board)
        {
            var prompt = CodexBattleAdvisor.Prompt(board);
            return System.Text.Json.JsonDocument.Parse(prompt[(prompt.LastIndexOf('\n') + 1)..]);
        }
        string[] Plans(AdviceBoard board)
        {
            using var data = Context(board);
            return data.RootElement.TryGetProperty("Combos", out var combos) ? combos.EnumerateArray()
                .Select(item => item.GetProperty("Side").GetString() + ":" + item.GetProperty("Plan").GetString()).ToArray() : [];
        }
        using var source = typeof(CodexBattleAdvisor).Assembly.GetManifestResourceStream("Mimi.BattleTurnSkill.combos")!;
        using var library = System.Text.Json.JsonDocument.Parse(source);
        foreach (var combo in library.RootElement.EnumerateArray())
        {
            uint species = combo.GetProperty("Species").GetUInt32();
            var moves = combo.GetProperty("Moves").EnumerateArray().Select(move => move.GetUInt16()).ToArray();
            Check(catalog.Spirit(species) != null && moves.Length == 2 && moves.Distinct().Count() == 2 && moves.All(id => catalog.Skill(id) != null), "连招宠物和技能编号有效");
            var lead = Lead(species, moves[0], moves[1]);
            var opponent = combo.TryGetProperty("Opponent", out var target) ? target.GetUInt32() : species;
            var matched = Plans(empty with { Mine = [lead], Rival = [lead with { Species = opponent }] });
            string plan = combo.GetProperty("Plan").GetString()!;
            Check(matched.Count(text => text == (opponent == species ? "Both:" : "Mine:") + plan) == 1, "匹配连招只出现一次");
            if (combo.TryGetProperty("Opponent", out _))
                Check(!Plans(empty with { Mine = [lead] }).Any(text => text.EndsWith(plan)), "换掉对位目标立即撤下专用连招");
        }
        var mine = Lead(3244, 3455, 3456);
        var giant = Lead(3300, 3651, 1768) with { Index = 4 };
        var reserve = Lead(3244, 3452, 3455) with { Index = 2, Active = false, TalentId = 95, TalentLevel = 1 };
        var anu = Lead(3004, 2796, 2797) with { Index = 6, ExtraPp = true };
        var relay = empty with { Mine = [giant, reserve], Rival = [anu], AllowedSwitches = [2], OpeningPlan = "水晶先压场" };
        var benchAnu = Lead(3004, 2798, 2799) with { Index = 3, Active = false };
        var anuRelay = relay with { Mine = [giant, reserve, benchAnu], AllowedSwitches = [2, 3] };
        int[] Entries(AdviceBoard board)
        {
            using var data = Context(board);
            return data.RootElement.TryGetProperty("SwitchLines", out var lines)
                ? lines.EnumerateArray().Select(item => item.GetProperty("Mine").GetInt32()).Order().ToArray() : [];
        }
        (uint Species, int Mine, int Rival)[] Pairs(AdviceBoard board)
        {
            using var data = Context(board);
            return data.RootElement.TryGetProperty("MirrorPairs", out var pairs) ? pairs.EnumerateArray()
                .Select(p => (p.GetProperty("Species").GetUInt32(), p.GetProperty("Mine").GetInt32(), p.GetProperty("Rival").GetInt32()))
                .ToArray() : [];
        }
        var rose = Lead(2378, 1438, 1761) with { Index = 1, Active = false };
        var earl = Lead(2941, 2637, 2636) with
        {
            Index = 1, Slot3 = Lead(2941, 1132, 2635).Slot1, Slot4 = Lead(2941, 1132, 2635).Slot2
        };
        var receiver = Lead(3366, 3817, 3819) with { Index = 4, Active = false };
        var vsEarl = empty with { Mine = [rose with { Active = true }, receiver], Rival = [earl], AllowedSwitches = [4] };
        string? Hint(AdviceBoard position)
        {
            using var context = Context(position);
            return context.RootElement.TryGetProperty("SwitchOpportunity", out var hint) ? hint.GetString() : null;
        }
        var dryEarl = earl with { Slot1 = earl.Slot1! with { Pp = 0 }, Slot2 = earl.Slot2! with { Pp = 0 },
            Slot3 = earl.Slot3! with { Pp = 0 } };
        Check(Entries(vsEarl).SequenceEqual([4]) && Hint(vsEarl)!.Contains("slot=-4") &&
            Hint(vsEarl with { Mine = [vsEarl.Mine[0], receiver with { Index = 6 }], AllowedSwitches = [6] })!.Contains("slot=-6"),
            "毒后对伯爵可以直接转入总长，使用实际阵位");
        var trainAgainstQueen = vsEarl with
        {
            Mine = [receiver with { Active = true }, rose with { Index = 3 }],
            Rival = [rose with { Active = true, Index = 3 }],
            AllowedSwitches = [1, 3]
        };
        Check(CodexBattleAdvisor.Prompt(trainAgainstQueen).Contains("硬对位") &&
            !CodexBattleAdvisor.Prompt(vsEarl).Contains("硬对位"),
            "列车长对毒后时提示换出，毒后仍留伯爵时不误用");
        var leopard = Lead(3174, 3277, 3278) with { Index = 4 };
        var trainAgainstLeopard = empty with
        {
            Mine = [receiver with { Index = 4, Active = true }, rose with { Index = 1 }],
            Rival = [leopard],
            AllowedSwitches = [1]
        };
        Check(CodexBattleAdvisor.Prompt(trainAgainstLeopard).Contains("硬拦截") &&
            !CodexBattleAdvisor.Prompt(trainAgainstLeopard with
                { Mine = [trainAgainstLeopard.Mine[0], rose with { Slot1 = rose.Slot1! with { Pp = 0 } }] })
                .Contains("硬拦截"),
            "列车长对恶豹且毒后虚弱可用时标出换入，虚弱空PP不误用");
        Check(Hint(vsEarl with { Rival = [dryEarl] })!.Contains("没有可删PP") &&
            !Hint(vsEarl with { Rival = [dryEarl with { Slot1 = dryEarl.Slot1! with { Pp = null } }] })!.Contains("没有可删PP"),
            "伯爵剩免删槽与未知槽分开");
        Check(Hint(vsEarl with { AllowedSwitches = [] }) == null &&
            Hint(vsEarl with { Rival = [giant] }) == null &&
            Hint(vsEarl with { Mine = [vsEarl.Mine[0] with { Hp = 0 }, receiver] }) == null &&
            !Hint(vsEarl with { Mine = [vsEarl.Mine[0], receiver with { Slot1 = receiver.Slot1! with { Pp = 0 } }] })!.Contains("slot=-4"),
            "禁换、换对手、阵亡补位和囚界空槽时不指定总长换入");
        var suo = Lead(3109, 3070, 3071) with { Index = 3 };
        var waterQueen = Lead(2696, 2245, 2248) with { Index = 1 };
        var intoWater = empty with { Mine = [giant, suo with { Active = false }], Rival = [waterQueen], AllowedSwitches = [3] };
        Check(Entries(intoWater).SequenceEqual([3]) &&
            Entries(intoWater with { Mine = [giant, suo with { Active = false, Slot2 = suo.Slot2! with { Pp = 0 } }] }).Length == 0 &&
            Entries(intoWater with { AllowedSwitches = [] }).Length == 0 &&
            !Plans(empty with { Mine = [Lead(3109, 3069, 3071)], Rival = [waterQueen] }).Any(line => line.Contains("灵渊")),
            "娑儿接水王需要能换入且萌生枝与琪花可用，瘴满雾不套用萌生枝反打");
        var intoSuo = empty with { Mine = [giant, rose], Rival = [suo], AllowedSwitches = [1] };
        Check(Entries(intoSuo).SequenceEqual([1]) &&
            Entries(intoSuo with { Mine = [giant, rose with { Slot1 = rose.Slot1! with { Pp = 0 } }] }).Length == 0 &&
            Entries(intoSuo with { AllowedSwitches = [] }).Length == 0, "毒后接娑儿需要虚弱可用且能换入");
        var faceSuo = intoSuo with { Mine = [rose with { Active = true }], AllowedSwitches = [] };
        var bothLines = Plans(faceSuo);
        Check(bothLines.Any(line => line.StartsWith("Mine:") && line.Contains("琪花")) &&
            bothLines.Any(line => line.StartsWith("Rival:") && line.Contains("萌生枝")) &&
            !Plans(faceSuo with { Rival = [giant] }).Any(line => line.Contains("琪花")),
            "毒后和娑儿的双方路线分开，换人后撤掉旧路线");
        var troll = Lead(3446,3993,3995) with { Index = 4 };
        var aya = Lead(2744, 2324, 2326) with { Index = 2, Active = false };
        var train = Lead(3366, 3817, 3008) with { Index = 6 };
        var againstTrain = empty with { Mine = [giant, aya], Rival = [train], AllowedSwitches = [2] };
        Check(Entries(againstTrain).SequenceEqual([2]) &&
            Entries(againstTrain with { Mine = [giant with { Hp = 0 }, aya] }).SequenceEqual([2]) &&
            CodexBattleAdvisor.Prompt(againstTrain, strategy: true).Contains("普通补位优先看阿亚"),
            "列车长对位在实时、补位和全局三种模式都能找到阿亚");
        Check(Entries(againstTrain with { Mine = [giant, aya with { Slot1 = aya.Slot1! with { Pp = 0 } }] }).Length == 0 &&
            Entries(againstTrain with { AllowedSwitches = [] }).Length == 0 &&
            Entries(againstTrain with { Rival = [anu] }).Length == 0,
            "气功耗空、禁换或列车长离场时撤下阿亚接场提示");
        var dog = Lead(3443, 3991, 3992) with { Index = 3, Active = false };
        var againstAya = empty with { Mine = [giant, dog], Rival = [aya with { Active = true }], AllowedSwitches = [3] };
        Check(Entries(againstAya).SequenceEqual([3]) && CodexBattleAdvisor.Prompt(againstAya).Contains("控杀后有通臂续段"),
            "柴可接阿亚区分控杀和通臂续段");
        var trollRelay = empty with { Mine = [giant, troll with { Index = 2, Active = false }], Rival = [troll], AllowedSwitches = [2] };
        const string intercept = "后排巨魔拦截已经强化的巨魔";
        Check(Entries(trollRelay).Contains(2) && CodexBattleAdvisor.Prompt(trollRelay).Contains(intercept) &&
            CodexBattleAdvisor.Prompt(trollRelay, strategy: true).Contains(intercept), "高速巨魔接场提示和全局实时专精均加载");
        Check(Plans(empty with { Mine = [troll], Rival = [troll] }).Any(text => text.StartsWith("Both:") && text.Contains("敌魔攻+3")) &&
            !Entries(trollRelay with { AllowedSwitches = [] }).Contains(2), "内战拦截按配招提示，禁换撤下接手");
        var plain = empty.Mine[0] with { Species = 108, Index = 5, Active = false, Hp = 200 };
        var other = plain with { Index = 1 };
        var future = relay with { Mine = [giant, plain], Rival = [anu, other], AllowedSwitches = [] };
        Check(Pairs(future).SequenceEqual([(108u, 5, 1)]) && Entries(future).Length == 0,
            "无专精无配招且双方都在后排时仍保留内战对位，禁换时不推接场");
        var now = future with { Rival = [other with { Active = true }], AllowedSwitches = [5] };
        Check(Pairs(now).SequenceEqual([(108u, 5, 1)]) &&
            Pairs(now with { Mine = [giant with { Hp = 0 }, plain] }).SequenceEqual([(108u, 5, 1)]) &&
            Pairs(anuRelay).SequenceEqual([(3004u, 3, 6)]), "普通换入、阵亡补位、不同配招均按种族配对");
        Check(Pairs(now with { Mine = [giant, plain with { Hp = 0 }] }).Length == 0 &&
            Pairs(now with { Rival = [other with { Hp = 0 }] }).Length == 0 &&
            Pairs(now with { Mine = [plain with { Species = 0 }], Rival = [other with { Species = 0 }] }).Length == 0,
            "阵亡或种族未知不产生内战对位");
        Check(Entries(anuRelay).SequenceEqual([2, 3]) && Plans(anuRelay).SequenceEqual(Plans(relay)),
            "阿努内战和俄尔外战可同时候选，后排阿努不触发前台连招");
        Check(Entries(anuRelay with { AllowedSwitches = [2] }).SequenceEqual([2]) &&
            Entries(anuRelay with { Mine = [giant, reserve, benchAnu with { Slot2 = benchAnu.Slot2! with { Pp = 0 } }] }).SequenceEqual([2]) &&
            Entries(anuRelay with { Rival = [giant] }).Length == 0,
            "禁换、镰刀耗空或敌方离场时撤下依赖典籍和镰刀的内战路线");
        string entry = CodexBattleAdvisor.Prompt(relay);
        var otherTarget = relay with { Rival = [Lead(2661, 2206, 2207) with { Index = 5 }] };
        Check(CodexBattleAdvisor.Prompt(otherTarget).Contains("俄尔普斯在我方可换后排") &&
            !CodexBattleAdvisor.Prompt(otherTarget with { AllowedSwitches = [] }).Contains("俄尔普斯在我方可换后排") &&
            !CodexBattleAdvisor.Prompt(otherTarget with { OpeningPlan = null }, strategy: true).Contains("俄尔普斯在我方可换后排"),
            "后排俄尔对任意目标提示按原阵位判断，禁换或已展开专精时省略");
        using var relayData = System.Text.Json.JsonDocument.Parse(entry[(entry.LastIndexOf('\n') + 1)..]);
        var line = relayData.RootElement.GetProperty("SwitchLines").EnumerateArray().Single();
        Check(line.GetProperty("Mine").GetInt32() == 2 && line.GetProperty("Rival").GetInt32() == 6 &&
            line.GetProperty("Entry").GetString()!.Contains("刚换入没有刻角续段") &&
            !entry.Contains("# 俄尔普斯") && !Plans(relay).Any(plan => plan.Contains("俄尔对阿努")),
            "水晶对6号阿努时单列2号俄尔接场，不混入在场连招和后排长文");
        foreach (var unavailable in new[]
        {
            relay with { AllowedSwitches = [] }, relay with { Rival = [anu with { Hp = 0 }] },
            relay with { Rival = [Lead(2661, 2206, 2207), anu with { Active = false }] },
            relay with { Mine = [giant, reserve with { Hp = 0 }] },
            relay with { Mine = [giant, reserve with { Slot2 = reserve.Slot2! with { Pp = 0 } }] },
            relay with { Mine = [giant, reserve with { Slot1 = reserve.Slot1! with { Pp = null, EstimatedPp = 3 } }] }
        }) Check(!CodexBattleAdvisor.Prompt(unavailable).Contains("刚换入没有刻角续段"), "对位失效、不能换或关键PP未确认时不推接场路线");
        var rival = Lead(3244, 3453, 3456);
        var mirror = Plans(empty with { Mine = [mine], Rival = [rival] });
        Check(mirror.Length == 2 && mirror.Any(plan => plan.StartsWith("Mine:俄尔·刻角")) && mirror.Any(plan => plan.StartsWith("Rival:俄尔·记录")), "内战不借用对方的引商记录路线");
        Check(Plans(empty with { Mine = [mine with { Slot1 = null }, mine with { Active = false }], Rival = [rival with { Hp = 0 }] }).Length == 0,
            "不拼接残缺配招，不附场下和阵亡宠连招");
        Check(Plans(empty with { Rival = [Lead(3443, 3991, 3022) with { Slot1 = new AdviceMove(3991, 0, null, null, null, null, null, null, null, null) }] })
            .Single().StartsWith("Rival:柴可·疾风回防"), "谜画空槽仍能识别花舞回补威胁");
    }

    private static void CheckOrpheusEcho(CombatCatalog catalog)
    {
        var model = new CombatModel();
        var state = model.State;
        state.MyUin = 1;
        state.RivalUin = 2;
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        state.Bar = CombatBar.From(17);
        var actor = new SpiritState { Index = 1, Id = 3244, Hp = 476, MaxHp = 695 };
        actor.SkillIds[0] = 3452;
        actor.SkillIds[1] = 3454;
        actor.SkillIds[2] = 3455;
        for (int slot = 0; slot < 3; slot++) actor.SetKnownPp(slot, 2);
        state.MySpirits.Add(actor);
        state.RivalSpirits.Add(new SpiritState { Index = 1, Id = 3004, Hp = 280, MaxHp = 655 });
        var tracking = new OrpheusMechanics(model);
        tracking.Begin();
        AttackResInfo Cast(uint side, uint skill) => new()
        {
            OffenseId = side, OffenseIndex = 1, DefenseId = 3 - side, DefenseIndex = 1, SkillType = 1, SkillId = skill
        };
        void Settle(uint round, params AttackResInfo[] casts)
        {
            var result = new FightResult { Round = round };
            foreach (var cast in casts) result.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, cast));
            tracking.ObserveRound(result, catalog);
            state.Round = round;
        }
        Settle(25, Cast(1, 3455), Cast(2, 2798));
        Check(actor.OrpheusEchoEndRound == 0, "先手刻角且双方无异常负面不虚构续段");
        Settle(26, Cast(2, 2796), Cast(1, 3455));
        actor.Stages[2] = 6;
        actor.OrpheusModeStates = OrpheusMechanics.ShiftMode;
        state.RivalActive!.OrpheusStates = OrpheusMechanics.ConcertoState;
        var board = AdviceBoard.Capture(state, catalog, null);
        Check(actor.Copy().OrpheusEchoEndRound == 28 && board.Mine[0].Growth?.Contains("刻角续段预计余2回合") == true &&
            board.Mine[0].Growth?.Contains("移调") == true && board.Rival[0].Growth?.Contains("协奏") == true &&
            CodexBattleAdvisor.Prompt(board).Contains("14速吐羽带出刻角"), "后手刻角的续段、形态、协奏和抢杀路线传入模型");
        Settle(27, Cast(1, 3452), Cast(1, 3455));
        Check(ExperienceBoard.Capture(state).Mine[0].Growth?.Contains("刻角续段预计余1回合") == true,
            "吐羽带出刻角不算新开两回合");
        Settle(28, Cast(1, 3454), Cast(1, 3455));
        Check(AdviceBoard.Capture(state, catalog, null).Mine[0].Growth?.Contains("刻角续段") != true, "续段到期移除");
        actor.Stages[3] = -2;
        Settle(29, Cast(1, 3455));
        Check(actor.OrpheusEchoEndRound == 31, "存在负面时先手刻角也有续段");
        state.MyActiveIndex = 2;
        tracking.OnReplace();
        Check(actor.OrpheusEchoEndRound == 0, "换下清理刻角续段推算");
    }

    private static void CheckOpening(CombatCatalog catalog)
    {
        var state = new CombatModel().State;
        state.Bar = CombatBar.From(17);
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        state.Round = 1;
        var pet = new SpiritState { Id = 3362, Index = 1, Hp = 500, MaxHp = 500, TalentId = 119, TalentLevel = 1, PpKnown = true };
        var rival = new SpiritState { Id = 108, Index = 1, Hp = 500, MaxHp = 500 };
        var bench = new SpiritState { Id = 3362, Index = 2, Hp = 500, MaxHp = 500, TalentId = 118, TalentLevel = 1 };
        bench.SkillIds[0] = 3811;
        state.MySpirits.Add(pet);
        state.RivalSpirits.AddRange([rival, bench]);
        new ushort[] { 3814, 3813, 3810, 3812 }.CopyTo(pet.SkillIds, 0);
        Array.Fill(pet.Pps, (byte)4);
        BattleAdvice? Local() => BattleAdvisor.Recommend(state, catalog);
        AdviceBoard Capture() => AdviceBoard.Capture(state, catalog, Local());
        (int Score, string Reason) Evaluate(uint id) => SalemAdvice.Evaluate(state, catalog, pet, rival, catalog.Skill(id)!);
        var first = Capture();
        var prompt = CodexBattleAdvisor.Prompt(first, strategy: true);
        Check(prompt.Contains("场上天气被替换时获得1段旋律") && prompt.Contains("记录对手本回合使用技能") && prompt.Contains("MineVsRival"), "开局使用对方场下血脉、技能和双向克制");
        Check(AdviceSummary.Describe(first).Contains("咏叹调") && AdviceSummary.Describe(first).Contains("血脉未知"), "控制台区分未知血脉与确认血脉");
        bench.TalentLevel = 0;
        Check(!first.SameDecision(Capture()) && !CodexBattleAdvisor.Prompt(Capture(), strategy: true).Contains("场上天气被替换时获得1段旋律"), "未觉醒不套用对方血脉");
        Check(Local()?.Slot == 2 && Evaluate(3814).Reason.Contains("被抵抗"), "大尾鱼抵抗冰系，不盲选高威力首格");
        var neutral = Evaluate(3813);
        var resisted = Evaluate(3814);
        state.WeatherId = 3;
        state.WeatherEndRound = 4;
        Check(Evaluate(3814).Score > resisted.Score && Evaluate(3813).Score == neutral.Score, "冰雹只给冰系加分");
        Check(Capture().FieldEffect!.Contains("冰雹") && !Evaluate(3814).Reason.Contains("环境增伤"), "冰雹不等于环境");
        state.WeatherId = 5;
        Check(Evaluate(3814).Reason.Contains("环境增伤") && Evaluate(3813).Score > neutral.Score, "宣叙调环境增伤");
        state.WeatherId = 20;
        Check(Evaluate(3814).Reason.Contains("星云反克"), "星云反转抵抗");
        state.WeatherEndRound = state.Round;
        Check(Capture().Weather == 0 && Capture().FieldEffect == null && Evaluate(3814) == resisted, "天气过期不算增益");
        pet.Chorus = 3;
        Check(Evaluate(3814).Reason.Contains("三歌破抵") && Local()?.Slot == 1, "携带瑶阶且三歌后破抵");
        pet.SkillIds[2] = 3811;
        Check(Evaluate(3814).Reason.Contains("被抵抗"), "未带瑶阶不破抵");
        pet.TalentLevel = 0;
        Check(!Evaluate(3813).Reason.Contains("歌增威"), "未知血脉不算歌增威");
        pet.TalentLevel = 1;
        pet.Chorus = 1;
        pet.Melody = 4;
        Check(Local()?.Slot == 3 && pet.Chorus == 1 && pet.Melody == 4, "可叠旋律换歌且不改变实战状态");
        pet.Chorus = pet.Melody = 0;
        rival.Charmed = true;
        Check(Local()?.Reason.Contains("解魅") == true, "魅惑联动回全技能PP");
        rival.Charmed = false;
        pet.SkillIds[2] = 3810;
        rival.Stages[0] = 1;
        Check(Local()?.Reason.Contains("清强") == true, "对方有正强优先重置");
        rival.Stages[0] = 0;
        pet.Pps[0] = 0;
        Check(Local()?.Slot == 4, "首格枯竭优先回补");
        pet.Hp = 100;
        Check(Local()?.Slot == 3, "低血优先防控");
        Check(CodexBattleAdvisor.ParsePlan("""{"plan":"先清强，若换宠则保留回补技能"}""") != null, "解析合法全局策略");
        Check(CodexBattleAdvisor.ParsePlan("""{"plan":"非法\n换行"}""") == null, "拒绝控制字符");
        const string mixed = """{"slot":2,"reason":"首回必中","plan":"越权"}""";
        Check(CodexBattleAdvisor.ParsePlan(mixed) == null && CodexBattleAdvisor.Parse(mixed, first.AllowedSlots) == null, "拒绝跨角色输出");
    }

    private static void CheckForecast(CombatCatalog catalog, BattleSkillEffectOverlay overlay)
    {
        var state = new CombatModel().State;
        state.Bar = CombatBar.From(17);
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        var pet = new SpiritState { Id = 108, Level = 100, Index = 1, Hp = 10, MaxHp = 500, PpKnown = true };
        var rival = new SpiritState { Id = 3409, Level = 100, Index = 1, Hp = 10, MaxHp = 500, PpKnown = true };
        var bench = new SpiritState { Id = 3447, Level = 100, Index = 2, Hp = 665, MaxHp = 665, PpKnown = true };
        state.MySpirits.AddRange([pet, bench, new SpiritState { Id = 3431, Index = 3, Hp = 0, MaxHp = 500 }]);
        state.RivalSpirits.Add(rival);
        pet.SkillIds[0] = 3814;
        pet.SkillIds[1] = 3813;
        rival.SkillIds[0] = 3917;
        bench.SkillIds[0] = 4000;
        Array.Fill(pet.Pps, (byte)5);
        rival.Pps[0] = bench.Pps[0] = 5;
        BattleForecast Forecast() => BattleForecast.Build(state, catalog);
        AdviceBoard Capture() => AdviceBoard.Capture(state, catalog, BattleAdvisor.Recommend(state, catalog));
        var board = Capture();
        Check(board.Forecast is { InDanger: true, Finisher.Slot: 2 } && board.Forecast.Race.Contains("双方"), "双方能击倒时优先选先手高的收尾技");
        Check(board.Forecast!.Incoming.Contains("克制"), "电打水克制");
		Check(board.Allows(-2) && !board.Allows(-1) && !board.Allows(-3) && !board.Allows(-7), $"只允许换存活且不在场的宠物 [{string.Join(',', board.AllowedSwitches)}]");
        Check(AdviceSummary.Describe(board).Contains("第 1 回合") && AdviceSummary.Describe(board).Contains("电物攻 10速 PP 5"), "回合按选招时序，展示对手属性、速度和PP");
        rival.TalentDisplayMarks["computation/self"] = new TalentDisplayMark("data_computation", "不得发送原始说明", Summary: "演算 2/3");
        var updated = Capture();
        Check(!board.SameDecision(updated) && CodexBattleAdvisor.Prompt(updated).Contains("演算 2/3") && !CodexBattleAdvisor.Prompt(updated).Contains("不得发送原始说明"), "识别对手发育，不发送原始标记说明");
        pet.TalentDisplayMarks["morpheus/self"] = new TalentDisplayMark("morpheus_energy", "不得发送原始说明", Summary: "储能 5层");
        rival.TalentDisplayMarks["morpheus/color/987654321/1"] = new TalentDisplayMark("morpheus_color", "不得发送原始说明", Summary: "着色 可能");
        bench.TalentDisplayMarks["morpheus/sketch/987654321/1"] = new TalentDisplayMark("morpheus_sketch", "不得发送原始说明", Summary: "写生");
        var marked = Capture();
        var markedPrompt = CodexBattleAdvisor.Prompt(marked);
        Check(!updated.SameDecision(marked) && marked.Mine[0].Growth?.Contains("储能 5层") == true &&
            marked.Rival[0].Growth?.Contains("着色 可能") == true && marked.Mine[1].Growth?.Contains("写生") == true &&
            !markedPrompt.Contains("987654321") && !markedPrompt.Contains("不得发送原始说明"), "墨菲斯只发送储能和各目标标记摘要，保留着色不确定性");
        pet.TalentDisplayMarks.Remove("morpheus/self");
        rival.TalentDisplayMarks.Remove("morpheus/color/987654321/1");
        bench.TalentDisplayMarks.Remove("morpheus/sketch/987654321/1");
        rival.Stages[0] = 2;
        Check(Forecast().Incoming != board.Forecast.Incoming, "对手物攻强化提高物理伤害");
        rival.Stages[0] = 0;
        rival.Guard.SkillId = 3915;
        rival.Guard.Turns = 3;
        Check(Forecast().Outgoing.Contains("减伤未定") && Forecast().Finisher == null, "未知减伤不作确定击倒");
        rival.Guard.Turns = 0;
        pet.Pps[1] = 0;
        Check(Forecast().Finisher == null && Forecast().Race.Contains("同先手"), "同先手不认定必先动");
        rival.Pps[0] = 0;
        Check(!Forecast().InDanger && Forecast().Incoming.Length == 0, "对手已知零PP不作主动威胁");
        rival.Pps[0] = 4;
        pet.Shield = 3000;
        Check(!Forecast().InDanger, "护盾计入击倒线");
        pet.Hp = 0;
        Check(Capture().AllowedSlots.Length == 0 && Capture().Local?.Slot == -2, "阵亡只建议换宠");
        overlay.UpdatePresentation(state, false, false, false, false, false, Capture().Local);
        string SwitchLabel() => (string)typeof(BattleSkillEffectOverlay).GetField("_switchLabel", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(overlay)!;
        Check(SwitchLabel().Contains("阵亡补位") && SwitchLabel().Contains("2号") && SwitchLabel().Contains("碎镜冰龙王"), "补位横幅显示编号和名字");
        state.Bar = CombatBar.From(16);
        overlay.UpdatePresentation(state, false, false, false, false, false, board.Local);
        Check(!Capture().HasActions && SwitchLabel().Length == 0, "禁止换宠时清空换宠建议");
        var line = System.Text.Json.JsonSerializer.Serialize(new { type = "item.completed", item = new { type = "agent_message", text = """{"slot":-2,"reason":"规避克制"}""" } });
        Check(CodexBattleAdvisor.Parse(CodexBattleAdvisor.ReadEvent(line)!, [1, -2])?.Slot == -2, "读取实时答复");
        Check(CodexBattleAdvisor.Parse(CodexBattleAdvisor.ReadEvent(line)!, [1]) == null && CodexBattleAdvisor.ReadEvent(line.Replace("agent_message", "error")) == null, "无效换宠与非答案事件必须忽略");
        string usage = """{"type":"turn.completed","usage":{"input_tokens":12000,"cached_input_tokens":8192,"output_tokens":180,"reasoning_output_tokens":90}}""";
        Check(CodexBattleAdvisor.ReadEvent(usage) == null &&
            CodexBattleAdvisor.TryReadUsage(usage, 1.25, out var stats) &&
            stats.CachedInputTokens == 8192 && stats.OutputTokens == 180 &&
            Math.Abs(stats.CachePercent - 8192d / 120) < 0.1 && stats.ElapsedSeconds == 1.25,
            "终端完成事件记录缓存命中、推理输出和耗时");
    }

    private static void CheckTradeAndGuards(CombatCatalog catalog, BattleSkillEffectOverlay overlay)
    {
        var state = new CombatModel().State;
        state.Bar = CombatBar.From(17);
        state.MyActiveIndex = 1;
        state.RivalActiveIndex = 3;
        var mine = new SpiritState { Id = 3147, Index = 1, Level = 100, Hp = 155, MaxHp = 630, PpKnown = true };
        var rival = new SpiritState { Id = 3147, Index = 3, Level = 100, Hp = 649, MaxHp = 649, PpKnown = true };
        state.MySpirits.AddRange([mine, new SpiritState { Id = 3244, Index = 2, Hp = 666, MaxHp = 666 }]);
        state.RivalSpirits.Add(rival);
        foreach (int index in new[] { 2, 4, 5, 6 })
            state.RivalSpirits.Add(new SpiritState { Id = 3244, Index = index, Hp = 666, MaxHp = 666 });
        new ushort[] { 3209, 3208, 1540, 1429 }.CopyTo(mine.SkillIds, 0);
        new byte[] { 0, 0, 3, 6 }.CopyTo(mine.Pps, 0);
        new ushort[] { 3208, 3209, 1540, 2224 }.CopyTo(rival.SkillIds, 0);
        new byte[] { 3, 6, 12, 12 }.CopyTo(rival.Pps, 0);
        mine.Stages[0] = 2;
        mine.Stages[4] = 1;
        mine.Guard.SkillId = 3208;
        mine.Guard.Turns = 4;
        AdviceBoard Capture()
        {
            var forecast = BattleForecast.Build(state, catalog);
            return AdviceBoard.Capture(state, catalog, BattleAdvisor.Recommend(state, catalog, forecast), forecast);
        }
        var first = Capture();
        Check(first.Forecast?.Strategy?.Trade?.Contains("波及4只") == true && first.Local?.Slot == 4, "低血双攻防控枯竭时比较11速换子与9速攻击");
        mine.Hp = 409;
        mine.Stages[0] = 1;
        mine.Pps[1] = 1;
        mine.Pps[2] = 0;
        rival.Hp = 259;
        rival.Pps[1] = 5;
        rival.Stages[0] = 1;
        rival.Guard.SkillId = 3209;
        rival.Guard.Turns = 3;
        var second = Capture();
        Check(second.Local?.Slot == 4 && second.Local.Reason.Contains("非必杀") && second.StillLegal(second, 2), "本地倾向换子不否决模型选择焚血");
        Check(second.StillLegal(second, 4) && !second.StillLegal(first, 4), "同回合PP和防控改变后撤下旧判断");
        overlay.UpdatePresentation(state, false, false, false, false, false, second.Local, catalog);
        var labels = (string[])typeof(BattleSkillEffectOverlay).GetField("_skillLabels", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(overlay)!;
        Check(labels[0].Contains("小防控3回合") && labels[0].Contains("威力伤害") && labels[0].Contains("PP耗尽"), "战斗技能上方显示小防控、伤害及耗尽状态");
        rival.Shield = 100;
        Check(Capture().Local?.Slot != 4, "有盾不默认天魔解体换掉对手");
        rival.Shield = 0;
        mine.Pps[3] = 0;
        Check(Capture().Local?.Slot != 4, "没有PP不建议自爆");
        mine.Pps[3] = 6;
        state.MySpirits[1].Hp = 0;
        Check(Capture().Local?.Slot != 4 && !Capture().StillLegal(Capture(), 4), "最后一只不接受模型自爆");
        state.WeatherId = 13;
        state.WeatherEndRound = state.Round + 2;
        var moon = Capture();
        Check(moon.Forecast!.Strategy!.Trade!.Contains("回80复活") && moon.StillLegal(moon, 4) && moon.Local?.Slot != 4,
            "血月副恶魔可由模型评估复活，末宠兜底不主动赌命");
        Check(moon.Forecast.Incoming.Contains("血月×1.3") && !moon.Forecast.Incoming.Contains("天气增伤未计"), "血月恶魔系威力段计入倍率");
        rival.SkillIds[0] = 3650;
        var replace = Capture();
        Check(!replace.StillLegal(replace, 4) && replace.Forecast!.Strategy!.Trade!.Contains("先手改掉血月"), "对方电荷可抢先改天气，末宠不能赌复活");
        state.MySpirits[1].Hp = 666;
        mine.Hp = 43;
        rival.Hp = 649;
        var recover = Capture();
        Check(recover.Local?.Slot == 2 && recover.StillLegal(recover, 4), "对手满血可改天气，本地优先回血但不替模型排除主动换子");
        state.MySpirits[1].Hp = 0;
        mine.Hp = 409;
        rival.Hp = 259;
        rival.SkillIds[0] = 3208;
        mine.Id = 108;
        Check(!Capture().StillLegal(Capture(), 4), "非恶魔系携带天魔不获得血月复活");
        mine.Id = 3147;
        state.WeatherEndRound = state.Round;
        Check(!Capture().StillLegal(moon, 4) && !Capture().StillLegal(Capture(), 4), "血月过期撤销旧天魔建议");
        rival.Id = 3443;
        rival.MaxHp = 701;
        rival.Hp = 269;
        rival.Guard.SkillId = 3991;
        rival.SkillIds[2] = 3022;
        rival.TalentId = 90;
        rival.TalentLevel = 1;
        state.MySpirits[1].Hp = 666;
        var limited = Capture();
        Check(limited.Forecast!.Strategy!.Trade!.Contains("单段上限245") && limited.Local?.Slot != 4 && limited.Forecast.Incoming.Contains("翼系血脉×1.25"),
            "柴可701血的35%限伤下天魔不能收掉269血，翼系威力计入血脉");
        rival.Id = 2661;
        rival.MaxHp = 635;
        rival.Hp = 255;
        rival.Guard.SkillId = 2208;
        rival.Guard.Turns = 1;
        rival.TalentId = rival.TalentLevel = 0;
        mine.Hp = 148;
        var cloud = Capture();
        Check(cloud.Forecast!.Strategy!.Trade!.Contains("180限伤可能仍在") && cloud.Local?.Slot != 4 && cloud.StillLegal(cloud, 4),
            "青天旧限伤分支未知时不默认天魔收掉，允许模型结合上下文判断");
        mine.Hp = 409;
        rival.Id = 3147;
        rival.MaxHp = 649;
        rival.Hp = 259;
        rival.Guard.SkillId = 3209;
        rival.SkillIds[2] = 1540;
        rival.Guard.Turns = 3;
        state.MySpirits[1].Hp = 0;
        mine.SkillIds[0] = 2397;
        mine.Pps[0] = 4;
        Check(Capture().Forecast!.Outgoing.Contains("受威力伤害反击"), "对方有后手威力时识别铠甲反击");
        Array.Clear(rival.Pps);
        Check(!Capture().Forecast!.Outgoing.Contains("受威力伤害反击"), "无可用威力时不把反伤算进本回合伤害");
    }

    private static void CheckControl(CombatCatalog catalog)
    {
        var state = new CombatModel().State;
        state.Bar = CombatBar.From(17);
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        var pet = new SpiritState { Id = 3447, Level = 100, Index = 1, Hp = 665, MaxHp = 665, FrostPact = 6, FrostDragonEntryTier = 6, PpKnown = true };
        var rival = new SpiritState { Id = 3409, Level = 100, Index = 1, Hp = 681, MaxHp = 681, TalentId = 128, TalentLevel = 1, PpKnown = true };
        state.MySpirits.Add(pet);
        state.RivalSpirits.Add(rival);
        new ushort[] { 3998, 3999, 4000, 3997 }.CopyTo(pet.SkillIds, 0);
        new ushort[] { 3916, 3917, 3919, 3915 }.CopyTo(rival.SkillIds, 0);
        Array.Fill(pet.Pps, (byte)5);
        Array.Fill(rival.Pps, (byte)5);
        BattleAdvice? Local() => BattleAdvisor.Recommend(state, catalog);
        var risk = AdviceControl.Evaluate(state, catalog)!;
        Check(risk.Summary.Contains("算力负载9速恐惧") && risk.AtRisk.Contains(1), "9速恐惧先于8速冰霜");
        Check(Local()?.Slot == 4 && risk.GuardSlot == 4, "无防控先用15速，不贪8速叠层");
        rival.Pps[0] = 0;
        Check(Local()?.Slot == 1, "对方控制技耗尽时可继续发育");
        rival.Pps[0] = 5;
        pet.FieldStatusKnown = true;
        pet.ImmuneStatus = 1 << 7;
        Check(Local()?.Slot == 1, "已免疫恐惧不重复防控");
        pet.ImmuneStatus = 1 << 3;
        Check(Local()?.Slot == 4, "只免疫冰冻不能挡恐惧");
        pet.FieldStatusKnown = false;
        pet.Guard.Turns = 1;
        pet.Guard.Scope = "PureShield";
        Check(Local()?.Slot == 4, "纯净护盾不覆盖恐惧");
        pet.Guard.Scope = "SleepFreezeFear";
        Check(Local()?.Slot == 1, "剩余一回合免疫恐惧时可发育");
        pet.Guard.Turns = 0;
        pet.Pps[3] = 0;
        Check(Local()?.Slot != 4 && Local()?.Reason.Contains("先被控") == true, "防控枯竭不推荐空PP，提示控制风险");
        pet.Pps[3] = 5;
        rival.SkillIds[0] = 2208;
        Check(AdviceControl.Evaluate(state, catalog)!.Summary.Contains("青天绝云11速恐惧") && Local()?.Slot == 4, "凯路斯无天气也能抢先恐惧");
        Check(AdviceGuard.For(rival, catalog.Skill(2208)!, 21) == null && AdviceGuard.For(rival, catalog.Skill(2208)!, 100) == null &&
            AdviceGuard.For(rival, catalog.Skill(2208)!, 6)?.Turns == 2 && AdviceGuard.For(rival, catalog.Skill(2206)!, 6)?.Turns == 5,
            "无天气锁不触发青天免疫，疾风下青天2回合、扶摇5回合");
    }

    private static void CheckSession(AdviceBoard board, AdviceBoard switched, Control host)
    {
        host.CreateControl();
        void Post(Action callback) => host.BeginInvoke(callback);
        int calls = 0, refreshes = 0;
        var delayed = new TaskCompletionSource<BattleAdvice?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var uiThread = Environment.CurrentManagedThreadId;
        int refreshThread = -1;
        var messages = new List<AdviceNotice>();
        CancellationToken firstToken = default;
        using var session = new AdviceSession((input, token) =>
        {
            if (Interlocked.Increment(ref calls) == 1) { firstToken = token; return delayed.Task; }
            return Task.FromResult<BattleAdvice?>(new BattleAdvice(3, "新对局建议"));
        }, Post, () => { refreshThread = Environment.CurrentManagedThreadId; refreshes++; }, report: messages.Add);
        session.Update(board);
        WaitUntil(() => Volatile.Read(ref calls) == 1);
        WaitUntil(() => messages.Any(message => message.Kind == AdviceKind.Turn));
        for (int iteration = 0; iteration < 50; iteration++)
        {
            var latest = board.Mine.ToArray();
            latest[0] = latest[0] with { Hp = (ushort)(300 + iteration), Growth = $"追踪{iteration}" };
            session.Update(board with { Mine = latest });
            session.SuspendPresentation();
        }
        session.Update(board);
        Check(calls == 1 && !firstToken.IsCancellationRequested && !messages.Any(message => message.Text.Contains("取消")), "同回合刷新、短暂暂停不打断模型");
        session.Update(switched);
        Check(firstToken.IsCancellationRequested, "换宠必须终止失效的旧请求");
        delayed.SetResult(new BattleAdvice(2, "已过期"));
        WaitUntil(() => refreshes > 0);
        Check(refreshThread == uiThread, $"刷新线程{refreshThread}应为UI线程{uiThread}");
        Check(refreshes == 1 && calls == 2, $"应调用2次只刷新1次，实际调用{calls}刷新{refreshes}");
        Check(session.Update(switched) is { Slot: 3, FromCodex: true }, "应丢弃旧回复，显示新推荐");
        Check(messages.Count(message => message.Kind == AdviceKind.Turn) == 2 && !messages.Any(message => message.Text.Contains("取消")), "同回合重复刷新不刷屏，实际换宠重新决策");
        Check(session.Update(switched with { AllowedSlots = [2] }) == null && calls == 2, "PP耗尽立即撤下旧建议，不重复请求");
        Check(messages.Any(message => message.Text.Contains("新对局建议")) && !messages.Any(message => message.Text.Contains("已过期")), "控制台不显示过期建议");
        Check(session.Update(switched with { Round = switched.Round + 1 }) == null, "新回合立即清空旧建议");
        session.Update(null);
        int failures = 0;
        using var unavailable = new AdviceSession((_, _) => Task.FromException<BattleAdvice?>(new AdviceFailure("终端退出")),
            Post, () => refreshes++, () => failures++, report: messages.Add);
        unavailable.Update(board);
        WaitUntil(() => failures == 1);
        Check(refreshes == 1 && unavailable.Update(board) == null, "终端失败时不覆盖本地推荐");
        Check(messages.Any(message => message.Kind == AdviceKind.Warning && message.Text.Contains("终端退出")), "终端失败提示");
        var plans = new List<string?>();
        int completed = 0;
        using var planner = new AdviceSession((input, token) =>
        {
            plans.Add(input.OpeningPlan);
            return Task.FromResult<BattleAdvice?>(new BattleAdvice(2, "控场"));
        }, Post, () => completed++, plan: (_, _) => Task.FromResult<string?>("先清强再续航"), debounceMs: 0);
        planner.Update(board);
        WaitUntil(() => completed == 1 && !planner.Planning);
        planner.Pause();
        planner.Update(board with { Round = board.Round + 1 });
        WaitUntil(() => completed == 2);
        planner.Update(board with { BattleStart = board.BattleStart.AddMinutes(1) });
        WaitUntil(() => completed == 3);
        Check(plans.SequenceEqual(new string?[] { null, "先清强再续航", null }), "开局计划跨回合保留，下一局清空");
    }

    private static void WaitUntil(Func<bool> done)
    {
        var watch = Stopwatch.StartNew();
        while (!done())
        {
            if (watch.ElapsedMilliseconds > 3000) throw new TimeoutException();
            Application.DoEvents();
            Thread.Sleep(3);
        }
    }
}

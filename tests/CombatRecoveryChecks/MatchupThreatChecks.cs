using System.Text.Json;
using MxClient.Core.Combat;

internal static class MatchupThreatChecks
{
    private static int checks;
    private static readonly uint[] Species = [2542,2579,2661,2792,2908,3004,3147,3244,3250,3300,3338,3362,3366,3406,3443,3446,3447,3448];

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException("通用对位检查失败 " + message);
        checks++;
    }

    private static SpiritState Pet(int index, uint species, ushort hp, params ushort[] moves)
    {
        var pet = new SpiritState { Index = index, Id = species, Hp = hp, MaxHp = hp, Level = 100 };
        for (int slot = 0; slot < moves.Length; slot++)
        {
            pet.SkillIds[slot] = moves[slot];
            pet.SetKnownPp(slot, 8);
        }
        return pet;
    }

    private static BattleState State(SpiritState mine, SpiritState rival)
    {
        var state = new CombatModel().State;
        state.StartedAt = new DateTime(2026, 12, 28);
        state.Bar = CombatBar.From(17);
        state.MyActiveIndex = mine.Index;
        state.RivalActiveIndex = rival.Index;
        state.MySpirits.Add(mine);
        state.RivalSpirits.Add(rival);
        return state;
    }

    internal static void Run(CombatCatalog catalog)
    {
        PoetTrollDuel.Check(catalog);
        CheckUniversalPoem(catalog);
        CheckGenericControlAudit(catalog);
        CheckOpening(catalog);
        CheckFireCloud(catalog);
        CheckMirrorEntry(catalog);
        CheckViolet(catalog);
        CheckWeather(catalog);
        CheckFieldEffects(catalog);
        CheckControlImmunityProjection();
        CheckReferences(catalog);
        CheckForum(catalog);
        Console.WriteLine($"通用威胁、双控边界、两回合退出与专精路由 {checks} 项通过。");
    }

    private static void CheckControlImmunityProjection()
    {
        var lead = Pet(1, 108, 500, 19);
        lead.FieldStatusKnown = true;
        lead.ImmuneStatus = (ushort)(0x8000 | (1 << 7));
        lead.ImmuneDebuff = true;
        lead.ImmuneExpel = true;
        var knownNone = Pet(2, 109, 500, 19);
        knownNone.FieldStatusKnown = true;
        var unknown = Pet(3, 110, 500, 19);
        var state = State(lead, Pet(1, 111, 500, 19));
        state.MySpirits.Add(knownNone);
        state.MySpirits.Add(unknown);
        var board = AdviceBoard.Capture(state, null, null);
        using var payload = JsonDocument.Parse(CodexBattleAdvisor.Prompt(board, envelope: true));
        var pets = payload.RootElement.GetProperty("context").GetProperty("Battle").GetProperty("Mine");
        var projectedLead = pets[0];
        Check(projectedLead.GetProperty("StatusImmunityKnown").GetBoolean() &&
            projectedLead.GetProperty("ImmuneAllAbnormal").GetBoolean() &&
            projectedLead.GetProperty("ImmuneStatusIds").GetString() == "8" &&
            projectedLead.GetProperty("ImmuneDebuff").GetBoolean() && projectedLead.GetProperty("ImmuneExpel").GetBoolean(),
            "AI 直接收到前台宠物已确认的逐项免疫、全异常免疫、免负面和免驱逐");
        Check(pets[1].GetProperty("StatusImmunityKnown").GetBoolean() &&
            pets[1].GetProperty("ImmuneStatusIds").GetString() == "",
            "已确认无逐项免疫与未知免疫状态可区分");
        Check(!pets[2].GetProperty("StatusImmunityKnown").GetBoolean() &&
            !pets[2].TryGetProperty("ImmuneStatusIds", out _),
            "场下宠物免疫未采集时不会误报为已确认不免疫");
    }

    private static void CheckUniversalPoem(CombatCatalog catalog)
    {
        foreach (uint species in Species)
        {
            // The target intentionally has no passive skill or immunity in this rule-level fixture.
            var target = Pet(1, species, 700, 19);
            var poet = Pet(1, 2908, 650, 2591);
            var state = State(target, poet);
            bool Execution() => FixedDamageForecast.Estimate(state, catalog, poet, target, catalog.Skill(2591)!,
                default, false).Details.Contains("双控斩杀");
            Check(Execution(), $"{species} 无免疫时都暴露双控斩杀");
            foreach (byte status in new byte[] { 1, 13 })
            {
                target.FieldStatusKnown = true;
                target.ImmuneStatus = (ushort)(1 << (status - 1));
                Check(!Execution(), $"{species} 免掉{status}就不按999估伤");
            }
            target.FieldStatusKnown = false;
            target.ImmuneStatus = 0;
            if (species == 3300)
            {
                target.TalentId = 105;
                target.TalentLevel = 1;
                target.CrystalExcited = true;
                Check(Execution(), "激发零盾仍受双控");
                target.Shield = 1;
                Check(!Execution(), "有盾免异常后没有双控999");
            }
        }
    }

    private static void CheckGenericControlAudit(CombatCatalog catalog)
    {
        foreach (var fixture in new (uint Species, ushort[] Moves, int Guard, int Attack)[]
        {
            (3300,[1768,3652,3651,3650],4,3),
            (3446,[3994,3995,3996,3993],4,2),
            (3147,[3208,3209,1540,1429],1,3),
            (3244,[3455,3456,3454,3452],4,1),
            (3338,[3744,3746,3747,3748],1,3),
            (3250,[3463,3465,3466,3464],1,2),
            (2661,[2206,2207,2208,2209],1,2),
            (3443,[3991,3992,3022,512],1,2),
            (2579,[2343,2344,2345,2346],1,4),
            (3447,[3997,3998,3999,4000],1,4)
        })
        {
            var mine = Pet(1, fixture.Species, 700, fixture.Moves);
            var poet = Pet(1, 2908, 650, 2591);
            var state = State(mine, poet);
            var forecast = BattleForecast.Build(state, catalog);
            var board = AdviceBoard.Capture(state, catalog, null, forecast);
            bool sleepImmune = AdviceControl.Immune(mine, 1, 0);
            Check(sleepImmune || forecast.Control?.GuardSlot > 0, $"{fixture.Species} 已免睡或能及时开保护");
            Check(board.StillLegal(board, fixture.Guard), $"{fixture.Species} 保留防控选项");
            Check(sleepImmune ? forecast.UnsafeControlActions == 0 : !board.StillLegal(board, fixture.Attack),
                $"{fixture.Species} 依实际免疫决定是否防后手硬控");
            var violet = Pet(1,2792,704,2399);
            var delayed = State(mine, violet);
            var projected = AdviceBoard.Capture(delayed, catalog, null);
            Check(projected.Forecast?.Control?.AtRisk.Length == 0 &&
                projected.StillLegal(projected,fixture.Guard) &&
                !projected.StillLegal(projected, fixture.Attack), $"{fixture.Species} 禁锢防护不限制当轮出手顺序");
            var guardedChoice = BattleAdvisor.Recommend(delayed,catalog);
            Check(guardedChoice is { Slot: > 0 } && projected.StillLegal(projected, guardedChoice.Slot) &&
                catalog.Skill(mine.SkillIds[guardedChoice.Slot - 1]) is { Speed: > 10 } guard &&
                AdviceGuard.For(mine,guard,0) is { Conditional: false } shield &&
                new byte[] { 1,4,8 }.All(status => AdviceControl.Immune(mine,status,0) || AdviceControl.Covers(shield.Scope,status)),
                $"{fixture.Species} 延迟控制同样要防，不能只看先手 {guardedChoice} {projected.Forecast?.ControlRisk}");
            violet.SetKnownPp(0,0);
            Check(BattleForecast.Build(delayed, catalog).UnsafeControlActions == 0, "禁锢无PP释放强攻选项");
            poet.SetKnownPp(0, 0);
            Check(BattleForecast.Build(state, catalog).UnsafeControlActions == 0, "已空鸿篇不套用当前威胁");
        }
        var crystal = Pet(1, 3300, 654, 1768,3652,3651,3650);
        crystal.TalentId = 105;
        crystal.TalentLevel = 1;
        crystal.CrystalExcited = true;
        var enemy = Pet(1, 2908, 650, 2593,2592,2591,2590);
        var opening = State(crystal, enemy);
        Check(BattleAdvisor.Recommend(opening,catalog)?.Slot == 4, "历史零盾开局先14电荷");
        Check(BattleForecast.Build(opening,catalog).ControlRisk!.Contains("命中时精力"), "提示动态血量条件");
        crystal.Shield = 300;
        Check(BattleForecast.Build(opening,catalog).UnsafeControlActions == 0, "已确认有盾免疫不硬锁保护");
        crystal.Shield = 0;
        enemy.SetKnownPp(2,0);
        Check(BattleForecast.Build(opening,catalog).UnsafeControlActions == 0, "对手空槽不拦极矩");
    }

    private static void CheckOpening(CombatCatalog catalog)
    {
        var troll = Pet(1,3446,515,3994,3995,3996,3993);
        troll.TalentId = 126;
        troll.TalentLevel = 1;
        troll.OwnPanelSpeed = 322;
        troll.OwnStats = new(126,296,439,305);
        troll.GuardEffects[GuardLifecycleMechanics.SoulPassiveSource] =
            new GuardState { SkillId = GuardLifecycleMechanics.SoulPassiveSource, Permanent = true, Scope = "ConfusionAndCurse" };
        var crystal = Pet(1,3300,656,1768,3652,3651,3650);
        crystal.TalentId = 105;
        crystal.TalentLevel = 1;
        crystal.CrystalExcited = true;
        var poet = Pet(3,2908,659,2591,2590,2592,1401);
        poet.TalentId = 28;
        poet.TalentLevel = 1;
        poet.OwnStats = new(179,338,467,311);
        poet.OwnPanelSpeed = 308;
        var state = State(troll,crystal);
        state.MySpirits.Add(poet);
        var original = troll.Copy();
        var forecast = BattleForecast.Build(state,catalog);
        Check(forecast.NextTurn?.Contains("下轮强化泰山") == true, "提前暴露下轮威力和波及");
        Check(forecast.PreferRelay && forecast.Switch?.Slot == -3, "极矩成型前比较接手");
        Check(BattleAdvisor.Recommend(state,catalog)?.Slot == -3, "首轮保住退出窗口");
        Check(original.Stages.SequenceEqual(troll.Stages) && troll.TalentDisplayMarks.Count == 0 &&
            crystal.Stages.All(x => x == 0), "推演不写回真实强化或电子");
        var board = AdviceBoard.Capture(state,catalog,null,forecast);
        Check(JsonSerializer.Serialize(board).Contains("NextTurn"), "两路AI看到条件推演");
        state.Round=5;
        Check(BattleForecast.Build(state,catalog).NextTurn?.Contains("下轮强化泰山")==true,"中途无电子也提示极矩强化");
        troll.TalentDisplayMarks["timed-target/crystal_electron"] =
            new TalentDisplayMark("crystal_electron","电子","1",false,"电子1层");
        Check(BattleForecast.Build(state,catalog).NextTurn==null,"已有电子不预支重复双防");
        troll.TalentDisplayMarks.Clear();
        state.Round=0;
        crystal.SetKnownPp(2,0);
        Check(BattleForecast.Build(state,catalog).NextTurn == null, "极矩空槽不预设成型");
        crystal.SetKnownPp(2,8);
        crystal.CrystalExcited = false;
        Check(BattleForecast.Build(state,catalog).NextTurn == null, "基态不套激发电子分支");
        crystal.CrystalExcited = true;
        var bare = FixedDamageForecast.Estimate(state,catalog,crystal,troll,catalog.Skill(1768)!,new(100,100),false);
        troll.TalentDisplayMarks["timed-target/crystal_electron"] =
            new TalentDisplayMark("crystal_electron","电子","1",false,"电子1层");
        var marked = FixedDamageForecast.Estimate(state,catalog,crystal,troll,catalog.Skill(1768)!,new(100,100),false);
        Check(bare.Total.Max == 130 && marked.Total.Max == 162, "电子只放大威力一次，泰山固伤按放大后威力派生");
        var mirror=crystal.Copy();
        mirror.TalentDisplayMarks["timed-target/crystal_electron"]=troll.TalentDisplayMarks["timed-target/crystal_electron"];
        var capped=FixedDamageForecast.Estimate(state,catalog,crystal,mirror,catalog.Skill(1768)!,new(400,400),false);
        Check(capped.Total.Max==270 && capped.Details.Contains("120～120"),
            "激发态泰山威力段限120，固伤按限伤前的500派生，后排不继承电子");
    }

    private static void CheckViolet(CombatCatalog catalog)
    {
        var crystal = Pet(1,3300,654,3652,3651,1768,3650);
        crystal.Stages[0] = crystal.Stages[1] = crystal.Stages[3] = 1;
        var rival = Pet(1,2792,704,2398,2399,2397,1284);
        rival.Hp = 324;
        var state = State(crystal,rival);
        state.Round = 2;
        state.RivalHistory = default(RivalHistory).Observe(2,rival,1,2398);
        var poet = Pet(3,2908,659,2591,2590,2592,1401);
        state.MySpirits.Add(poet);
        state.MySpirits.Add(Pet(4,3338,709,3748));
        state.MySpirits.Add(Pet(6,3004,641,2796));
        foreach (var pet in state.MySpirits.Skip(1)) pet.Hp = 50;
        var forecast = BattleForecast.Build(state,catalog);
        Check(forecast.Incoming.Contains("寒音全队伤害") && forecast.Outgoing.Contains("泰山压顶(10速)0～") &&
            forecast.Intent?.Likely == 2398, "先手寒音伤全队，泰山不保命中");
        Check(forecast.Matchup?.Contains("提前找群疗换点") == true && BattleAdvisor.Recommend(state,catalog)?.Slot != 3,
            "后排残血时提前看绝境，避免连点泰山");
        rival.SetKnownPp(0,0);
        Check(AdviceMatchup.HitRisk(state,catalog.Skill(1768)!)?.Contains("上轮") == true, "最后寒音命中仍检查旧闪避");
        state.RivalHistory = default(RivalHistory).Observe(2,rival,1,2398,missed:true);
        Check(AdviceMatchup.HitRisk(state,catalog.Skill(1768)!) == null, "寒音未中且空槽不再预测新闪避");
        Check(VioletRules.CommonLoss([119,119,38]) == 119 && VioletRules.CommonLoss([119,38]) == 0,
            "后排同额损失才作下轮依据");
        rival.SetKnownPp(0,6);
        rival.OwnStats = new(0,0,486,0);
        rival.Stages[2] = 6;
        var song = FixedDamageForecast.Estimate(state,catalog,rival,crystal,catalog.Skill(2398)!,default,false);
        Check(song.Total.Max == 119 && song.Details.Contains("倒置后手治疗"), "寒音按裸魔攻计算，不吃魔攻强化");
        state.RivalHistory = default(RivalHistory).Observe(2,rival,1,2398,119);
        rival.OwnStats = null;
        Check(FixedDamageForecast.Estimate(state,catalog,rival,crystal,catalog.Skill(2398)!,default,false,17)
            is { Total.Max:119 } mist && mist.Details.Contains("必中额耗1"), "迷雾改判额耗，敌方用观测量");
        rival.Guard.SkillId = 2397;
        rival.Guard.Turns = 4;
        rival.SetKnownPp(2,3);
        var armor = FixedDamageForecast.Estimate(state,catalog,crystal,rival,catalog.Skill(1768)!,new(100,100),true);
        Check(armor.Total.Max == 112 && armor.Details.Contains("反伤约136"), "铠甲威力不变、固伤六成减免，实时耗2PP");
        rival.SetKnownPp(2,4);
        Check(FixedDamageForecast.Estimate(state,catalog,crystal,rival,catalog.Skill(1768)!,new(100,100),true)
            .Details.Contains("反伤约116"), "铠甲PP恢复后反伤下降");
        Check(AdviceField.BeforeEffects(state,catalog,rival,crystal,catalog.Skill(2397)!,false).Single().Field == 17 &&
            AdviceGuard.HealsOnUse(catalog.Skill(2397)!), "铠甲先开迷雾，识别回半血");
        rival.SetKnownPp(0,4);
        Check(VioletRules.RecoverSlot(rival) == 0 && VioletRules.Delete(11,false) == 2 &&
            VioletRules.Delete(11,true) == 3, "恶灵同PP回左槽，删量向上取整");
        crystal.FieldStatusKnown = true;
        crystal.ImmuneStatus = 9;
        Check(VioletRules.Howl(rival,crystal,catalog,0).Contains("下回合起禁锢"), "只免睡冰仍禁锢");
        Check(BattleAdvisor.Recommend(state,catalog)?.Slot == 4, "缺恐惧免疫可先电荷防禁锢");
        crystal.ImmuneStatus = 137;
        Check(VioletRules.Howl(rival,crystal,catalog,0).Contains("非强制清正强"), "三免走清强");
        var opening = Pet(1,3300,654,3652,3651,1768,3650);
        opening.TalentId = 105;
        opening.TalentLevel = 1;
        opening.CrystalExcited = true;
        opening.OwnPanelSpeed = 295;
        var full = Pet(1,2792,704,2398,2399,2397,1284);
        var start = State(opening,full);
        var board = AdviceBoard.Capture(start,catalog,null);
        Check(BattleAdvisor.Recommend(start,catalog)?.Slot == 4 && board.StillLegal(board,4) &&
            !board.StillLegal(board,1) && !board.StillLegal(board,2) && !board.StillLegal(board,3),
            "零盾激发水晶同10更快也要先保三免，麻醉与先打都不能代替防控");
        Check(board.Forecast?.Control?.AtRisk.Length == 0 && board.Forecast.Control.RiskBeforeSwitch,
            "禁锢不抹掉本轮后手行动，仍查换前禁锢");
        opening.FieldStatusKnown = true;
        opening.ImmuneStatus = 32768;
        Check(BattleAdvisor.Recommend(start,catalog)?.Slot == 2 && BattleForecast.Build(start,catalog).UnsafeControlActions == 0,
            "保护生效后极矩连续施压");
        var troll = Pet(5,3446,515,3994,3995,3996,3993);
        var flank = State(troll,full);
        Check(BattleAdvisor.Recommend(flank,catalog)?.Slot == 4, "巨魔对禁锢也用威力防控");
        troll.FieldStatusKnown = true;
        troll.ImmuneStatus = 32768;
        Check(BattleAdvisor.Recommend(flank,catalog)?.Slot == 1, "有三免再用克制威力压血");
        var violet = Pet(1,2792,704,2398,2399,2397,1284);
        var target = Pet(1,108,700,19);
        var own = State(violet,target);
        Check(BattleAdvisor.Recommend(own,catalog)?.Slot == 2, "无三免可用恶灵逼防控");
        own.RivalSpirits.Add(Pet(2,108,700,19));
        own.RivalSpirits.Add(Pet(3,108,700,19));
        Check(BattleAdvisor.Recommend(own,catalog)?.Slot == 1, "多人可压血时主动寒音");
        violet.Hp = 200;
        Check(BattleAdvisor.Recommend(own,catalog)?.Slot == 3, "低血先开铠甲");
    }

    private static void CheckMirrorEntry(CombatCatalog catalog)
    {
        var crystal = Pet(1,3300,654,3652,3651,1768,3650);
        crystal.TalentId = 105;
        crystal.TalentLevel = 1;
        crystal.CrystalExcited = true;
        crystal.Shield = 150;
        crystal.OwnPanelSpeed = 295;
        crystal.Stages[0] = crystal.Stages[1] = crystal.Stages[3] = 1;
        var enemy = Pet(2,3004,655,2796,2797,2798,2799);
        var reserve = Pet(4,3004,704,2797,2796,2798,2799);
        reserve.OwnPanelSpeed = 386;
        var state = State(crystal,enemy);
        state.MySpirits.Add(reserve);
        BattleForecast Forecast() => BattleForecast.Build(state,catalog);
        var forecast = Forecast();
        Check(forecast.PreferRelay && BattleAdvisor.Recommend(state,catalog,forecast)?.Slot == -4 &&
            forecast.NextTurn?.Contains("同10仍可能拼速") == true, "有盾水晶优先比较满速内战，按实际阵位 " + forecast.NextTurn);
        reserve.SetKnownPp(3,0);
        Check(!Forecast().PreferRelay, "镰刀空不默认换入互耗");
        reserve.SetKnownPp(3,8);
        reserve.OwnPanelSpeed = null;
        Check(!Forecast().PreferRelay, "未知速度不虚构满速");
        reserve.OwnPanelSpeed = 386;
        enemy.Stages[4] = 1;
        Check(!Forecast().PreferRelay, "对手提速后重算");
        enemy.Stages[4] = 0;
        crystal.Shield = 0;
        Check(!Forecast().PreferRelay, "典籍可在换前恐惧");
        crystal.Shield = 1;
        crystal.Hp = 10;
        Check(!Forecast().PreferRelay, "续曲可在换前击倒");
        crystal.Hp = 654;
        crystal.Shield = 150;
        enemy.Hp = 1;
        Check(Forecast().Finisher == null, "幽冥可抢先回满时不按当前血线稳杀");
        enemy.SetKnownPp(0,0);
        Check(!Forecast().PreferRelay && Forecast().Finisher != null, "幽冥空时保留可靠收头");
    }

    private static void CheckWeather(CombatCatalog catalog)
    {
        var poet = Pet(1,2908,659,2591,2590,2592,1401);
        var troll = Pet(1,3446,563,3993,3994,3995,3996);
        troll.Guard.SkillId = 3993;
        troll.Guard.Turns = 4;
        var state = State(poet,troll);
        state.Round = 3;
        state.WeatherId = 16;
        state.WeatherEndRound = 4;
        Check(AdviceMatchup.FragranceLine(state,false)?.Slot == 1, "芬芳余1先比较续场");
        state.WeatherEndRound = 5;
        Check(AdviceMatchup.FragranceLine(state,false)?.Slot == 2, "芬芳余2才开增强防控");
        state.WeatherId = 18;
        state.WeatherEndRound = 8;
        Check(AdviceMatchup.FragranceLine(state,false) == null, "陨石不预设鸿篇能铺芬芳");
        poet.Hp = 403;
        poet.Guard.SkillId = 2590;
        poet.Guard.Turns = 3;
        state.WeatherId = 1;
        Check(AdviceMatchup.FragranceLine(state,false)?.Slot == 2, "暴晒血危仍可重开千古抢救");
        state.WeatherId = 7;
        Check(AdviceMatchup.FragranceLine(state,false) == null, "反序不套正常先手抢救");
    }


    private static void CheckFieldEffects(CombatCatalog catalog)
    {
        int[] weather = [1,2,3,4,6,12,13,17,18,20,22];
        int[] environment = [5,7,8,9,10,11,14,15,16,19,23,24];
        foreach (int a in weather)
            foreach (int b in weather) Check(AdviceField.CanSummon(a,b,catalog), "天气同类覆盖");
        foreach (int a in environment)
            foreach (int b in environment) Check(AdviceField.CanSummon(a,b,catalog), "环境同类覆盖");
        foreach (int a in weather)
            foreach (int b in environment)
                Check(!AdviceField.CanSummon(a,b,catalog) && !AdviceField.CanSummon(b,a,catalog), "天气环境双向不能互顶");
        foreach (int field in weather.Concat(environment))
            Check(!AdviceField.CanSummon(21,field,catalog) && AdviceField.CanSummon(0,field,catalog), "锁场禁开且无场可开");
        var poet = Pet(1,2908,659,2591,2590,2592,1401);
        var troll = Pet(1,3446,563,3995);
        var state = State(poet,troll);
        var fire = catalog.Skill(3995)!;
        state.Round = 1;
        state.RivalSpirits.Add(new SpiritState {Index=6,Id=108,Hp=0,MaxHp=500,ControlledFaintRound=1});
        var sunny = AdviceField.BeforeEffects(state,catalog,troll,poet,fire,false);
        Check(sunny is [{ Field: 1, Conditional: false }], "确认后手浴火先召暴晒");
        var fromNoField = BattleForecast.Build(state,catalog).Incoming;
        state.WeatherId = 1;
        state.WeatherEndRound = 5;
        var existingSun = BattleForecast.Build(state,catalog).Incoming;
        Check(fromNoField[(fromNoField.IndexOf("速)")+3)..].Contains("暴晒×1.4") &&
            existingSun.Contains("暴晒×1.4"), "当招新开的暴晒立即计入");
        state.WeatherId = 16;
        var blocked = AdviceField.BeforeEffects(state,catalog,troll,poet,fire,false);
        Check(blocked is [{Field:16}], "芬芳阻浴火暴晒");
        Check(BattleForecast.Build(state,catalog).Incoming.Contains("芬芳草系威力减50%") &&
            !BattleForecast.Build(state,catalog).Incoming.Contains("暴晒×1.4"), "保留环境只减威力且不预支天气");
        var orpheus = Pet(1,3244,650,3455,3452);
        state = State(orpheus,troll);
        state.WeatherId = 1;
        state.WeatherEndRound = 5;
        Check(AdviceField.BeforeEffects(state,catalog,orpheus,troll,catalog.Skill(3455)!,true) is [{Field:1}],
            "刻角不顶暴晒");
        Check(AdviceField.BeforeEffects(state,catalog,orpheus,troll,catalog.Skill(3452)!,true) is [{Field:0}],
            "吐羽先清非迷雾天气");
        state.WeatherId = 17;
        Check(AdviceField.BeforeEffects(state,catalog,orpheus,troll,catalog.Skill(3452)!,true) is [{Field:17}],
            "吐羽不能清迷雾");
        state.WeatherId = 16;
        Check(AdviceField.BeforeEffects(state,catalog,orpheus,troll,catalog.Skill(3455)!,true) is [{Field:15}],
            "刻角同类环境可覆盖");
        Check(AdviceField.BeforeEffects(state,catalog,orpheus,troll,catalog.Skill(3452)!,true) is [{Field:16}],
            "吐羽不清环境");
        var crystal = Pet(1,3300,654,1768);
        state = State(crystal,poet);
        foreach (int field in new[] {0,16,18,21})
        {
            foreach (byte damageType in new byte[] {1,2})
            {
                var skill = new CombatSkill {Id=19,Property=2,DamageType=damageType};
                var estimate = FixedDamageForecast.Estimate(state,catalog,crystal,poet,skill,new(200,200),true,field);
                int expected = field == 16 || field == 18 && damageType == 1 ? 100 : 200;
                Check(estimate.Total.Min == expected && estimate.Total.Max == expected,
                    $"石草目标场地{field}攻型{damageType}按属性减伤");
            }
        }
        poet.TalentId = 28;
        poet.TalentLevel = 1;
        poet.Guard.SkillId = 2590;
        poet.Guard.Turns = 4;
        var combined = FixedDamageForecast.Estimate(state,catalog,crystal,poet,
            new CombatSkill{Id=19,Property=2,DamageType=1},new(200,200),true,18);
        Check(combined.Total.Min == 1 && combined.Total.Max == 95, "陨石比例接血脉再千古逐段，避免直接相加");
        var unprotected = Pet(1,3446,563,3995);
        Check(AdviceField.PowerReduction(18,catalog.Spirit(unprotected.Id),1) == 1 &&
            AdviceField.PowerReduction(16,catalog.Spirit(unprotected.Id),2) == 1, "不符属性不能套减伤");
    }

    private static void CheckFireCloud(CombatCatalog catalog)
    {
        var crystal = Pet(1,3300,654,3651,3652,1768,3650);
        crystal.TalentId = 105;
        crystal.TalentLevel = 1;
        crystal.CrystalExcited = true;
        crystal.Stages[0] = crystal.Stages[1] = crystal.Stages[3] = 1;
        crystal.Guard.SkillId = 3650;
        crystal.Guard.Turns = 5;
        var cloud = Pet(1,2579,689,2343,2344,2345,2346);
        cloud.Hp = 100;
        var state = State(crystal,cloud);
        state.Round = 5;
        var troll = Pet(5,3446,515,3994,3995,3996,3993);
        state.MySpirits.Add(troll);
        var stages = crystal.Stages.ToArray();
        var forecast = BattleForecast.Build(state,catalog);
        Check(forecast.Finisher == null && forecast.Outgoing.Contains("15丹成"),
            "低血火云可先15取闪避，不因泰山高估伤承诺收头");
        Check(forecast.Outgoing.Contains("泰山压顶(10速)0～"), "闪避可能时泰山保底为零");
        Check(BattleAdvisor.Recommend(state,catalog,forecast)?.Slot == -5,
            "已得物攻双防，能安全换时比较巨魔威力防控接手");
        Check(crystal.Stages.SequenceEqual(stages) && forecast.Survival.Contains("保留") &&
            !forecast.Survival.Contains("损失强化"), "分析不修改强化，也不预设下场清强");
        state.RivalHistory = default(RivalHistory).Observe(5,cloud,1,2345);
        Check(AdviceCloud.HitRisk(state,catalog.Skill(1768)!) == null,
            "上轮主动赤云，本轮丹成不新给闪避");
        Check(BattleForecast.Build(state,catalog).Finisher?.Slot == 3,
            "无已知旧闪避时重新比较可兑现的泰山");
        state.RivalHistory = default;
        cloud.SetKnownPp(0,0);
        Check(!AdviceCloud.CanDodgeNext(state,10), "已确认丹成空PP不套用新闪避");
        cloud.Guard.SkillId = 2343;
        cloud.Guard.Turns = 5;
        state.LastRivalSkillId = 2343;
        Check(AdviceCloud.ExistingDodge(state), "刚用丹成后保留旧闪避分支");
        Check(AdviceMatchup.HitRisk(state,catalog.Skill(3651)!,catalog)==null &&
            AdviceMatchup.HitRisk(state,catalog.Skill(3993)!,catalog)==null &&
            AdviceMatchup.HitRisk(state,catalog.Skill(3996)!,catalog)!=null,"丹成挡不住极矩和招魂，仍可挡斫骨");
        Check(BattleForecast.Build(state,catalog).Finisher == null, "丹成空PP仍不抹掉已有闪避");
        state.RivalHistory = default(RivalHistory).Observe(4,cloud,1,2345).Observe(5,cloud,1,2343);
        Check(!AdviceCloud.ExistingDodge(state), "主动赤云接丹成不能由五回合免控反推新闪避");
        Check(AdviceBoard.Project(cloud,true,catalog,state.Round) is {Element:0,SecondaryElement:null},
            "发给模型的属性与丹成无属性状态一致");
        Check(AdviceCloud.NoElements(cloud) && !BattleForecast.Build(state,catalog).Outgoing.Contains("克制"),
            "丹成保护期间按无属性算克制");
        var estimate = FixedDamageForecast.Estimate(state,catalog,crystal,cloud,
            new CombatSkill{Id=19,Property=2,DamageType=1},new(200,200),true,18);
        Check(estimate.Total.Min == 200 && estimate.Total.Max == 200,
            "丹成失去石系时不预支陨石物理减伤");
        cloud.SetKnownPp(0,4);
        state.RivalHistory = default;
        state.LastRivalSkillId = 0;
        cloud.Guard.Turns = 4;
        Check(!AdviceCloud.ExistingDodge(state) && AdviceCloud.CanDodgeNext(state,10),
            "免控仍在不证明旧闪避，分别评估可再开丹成");
        crystal.Hp = 1;
        crystal.Guard.Turns = 0;
        Check(BattleAdvisor.Recommend(state,catalog)?.Slot != -5, "原宠换点前会倒，不硬套转场");
        Check(catalog.Skill(3993) is {DamageType:2, Speed:13,PowerValue:60},
            "巨魔招魂按13速魔法威力防控分类");
    }

    private static void CheckForum(CombatCatalog catalog)
    {
        const string prefix = "Mimi.BattleTurnSkill.forum-";
        var ids = typeof(CodexBattleAdvisor).Assembly.GetManifestResourceNames()
            .Where(key => key.StartsWith(prefix)).Select(key => uint.Parse(key[prefix.Length..])).ToArray();
        Check(ids.Length == 958, "全部论坛种族已内嵌，去重且排除目录");
        var pages = ids.Select(ForumBattleRules.For).ToArray();
        Check(pages.Sum(x => x.Moves.Count) == 3137 && pages.Count(x => x.Traits != null) == 251,
            "手写覆盖后其余技能和特性可读取");
        Check(pages.All(x => x.Moves.All(m => catalog.Skill(m.Key) != null && m.Value.Contains('\n'))),
            "所有技能均可按编号在本地查到且含正文");
        Check(ForumBattleRules.For(2241).Moves.Count == 3 && ForumBattleRules.For(3395).Moves[3879].Contains("神圣庇护"),
            "重复楼层合并，技能参照保留");
        var state = State(Pet(1,3430,600,3977), Pet(1,3430,620,3979));
        var reserve = Pet(2,3439,570,3972);
        state.MySpirits.Add(reserve);
        var board = AdviceBoard.Capture(state,catalog,null);
        static JsonElement Context(AdviceBoard b, bool strategy = false)
        {
            using var doc = JsonDocument.Parse(CodexBattleAdvisor.Prompt(b,strategy,envelope:true));
            return doc.RootElement.GetProperty("context").Clone();
        }
        var live = Context(board).GetProperty("ForumRules");
        var moves = live.GetProperty("3430").GetProperty("Moves");
        Check(live.EnumerateObject().Count() == 1 && moves.EnumerateObject().Count() == 2 &&
            moves.GetProperty("3977").GetString()!.Contains("耐心") && moves.GetProperty("3979").GetString()!.Contains("恐惧"),
            "内战两边实带技能合并，不带场下或未配技能");
        var plan = Context(board,true).GetProperty("ForumRules").GetProperty("3439");
        Check(plan.GetProperty("Moves").GetProperty("3972").GetString()!.Contains("蒲公英伞") &&
            plan.GetProperty("Traits").GetString()!.Contains("免疫睡眠") && !plan.GetProperty("Traits").GetString()!.Contains("种子之链"),
            "全局加载后排，未觉醒仅保留被动");
        reserve.TalentId = 1;
        reserve.TalentLevel = 1;
        state.MyActive!.Hp = 0;
        var replacement = Context(AdviceBoard.Capture(state,catalog,null)).GetProperty("ForumRules");
        Check(replacement.GetProperty("3439").GetProperty("Traits").GetString()!.Contains("种子之链"),"补位展开全队特性");
        var hand = AdviceBoard.Capture(State(Pet(1,2542,438,1952,1953,1955,1429),
            Pet(1,3406,554,3907,3908,2399,1112)),catalog,null);
        Check(!Context(hand).TryGetProperty("ForumRules",out _), "刀妹和迪斯实测四招不混用旧论坛数据");
        var alt = AdviceBoard.Capture(State(Pet(1,3366,526,3817,3818,3819,3008),Pet(1,3406,554,3907,3909)),catalog,null);
        var extra = Context(alt).GetProperty("ForumRules");
        Check(extra.EnumerateObject().Count()==1 && extra.GetProperty("3406").GetProperty("Moves")
            .EnumerateObject().Single().Name=="3909","手写宠物只补已带的备选招");
        Check(BattleAccuracy.Rule(catalog.Skill(1513)!,Pet(1,2241,500,1513),reserve,0)==HitRule.Normal &&
            BattleAccuracy.Rule(catalog.Skill(1954)!,Pet(1,2542,500,1954),reserve,0)==HitRule.GuaranteedEffects,
            "论坛区分未命中无效与仅附效必中");
    }

    private static void CheckReferences(CombatCatalog catalog)
    {
        foreach (uint species in Species)
        {
            var board = AdviceBoard.Capture(State(Pet(1,108,700,19),Pet(1,species,650,19)),catalog,null);
            foreach (bool strategy in new[] {false,true})
            {
                string prompt = CodexBattleAdvisor.Prompt(board,strategy);
                Check(prompt.Contains("## 对位速查") && new[]{"主要威胁","对手是它时","我方使用时","内战取舍","命中判定","默认必中"}
                    .All(prompt.Contains), $"{species} 双路敌宠专精含四类规则，missing {string.Join(",", new[]{"## 对位速查","主要威胁","对手是它时","我方使用时","内战取舍","命中判定","默认必中"}.Where(value => !prompt.Contains(value)))}");
            }
        }
    }
}

using MxClient.Core.Combat;
using MxClient.Core.Replay;

internal static class AdviceStrategyChecks
{
    internal static void Run(CombatCatalog catalog)
    {
        MatchupThreatChecks.Run(catalog);
        CheckPreservationAndPp(catalog);
        CheckGuardOptions(catalog);
        CheckExpiredGuard(catalog);
        CheckFastControl(catalog);
        CheckControlledFaint(catalog);
        CheckSupport(catalog);
        CheckMatchups(catalog);
        CheckFragrance(catalog);
        CheckRequiem(catalog);
        CheckBagPanels(catalog);
        CheckCrystalSpeed(catalog);
        CheckEagle(catalog);
        CheckIntent(catalog);
        CheckOrpheusTiming(catalog);
        CheckMirrorPp(catalog);
        CheckFixedDamage(catalog);
        CheckTeamCost(catalog);
        CheckSwitchTiming(catalog);
    }

    private static void CheckOrpheusTiming(CombatCatalog catalog)
    {
        var state = NewBattle();
        var mine = Pet(1, 3244, 666, 3452, 3454, 3455, 3456);
        var giant = Pet(1, 3300, 646, 1768, 3650, 3651, 3652);
        var enemy = Pet(4, 3244, 666, 3453, 3455, 3452, 3454);
        enemy.TalentId = OrpheusMechanics.Talent;
        enemy.TalentLevel = 1;
        state.MySpirits.Add(mine);
        state.RivalSpirits.AddRange([giant, enemy]);
        var opening = BattleForecast.Build(state, catalog);
        Check(opening.Strategy!.Preserve(1) && opening.Matchup!.Contains("趁能扛到8速先撤"), "留俄尔内战并提前识别泰山窗口");
        enemy.SetKnownPp(3, 0);
        giant.SetKnownPp(0, 0);
        var depleted = BattleForecast.Build(state, catalog);
        Check(!depleted.Strategy!.Teams.Contains("互废") && depleted.Matchup == null, "空泰山与无删回俄尔不套用保留路线");
        var anu = Pet(6, 3004, 650, 2796, 2797, 2798, 2799);
        state.MySpirits.Add(anu);
        state.MyActiveIndex = 6;
        state.RivalActiveIndex = 4;
        anu.OrpheusStates = 1 << 6;
        Check(AdviceMatchup.Describe(state, catalog)!.Contains("典籍撞引商"), "六层预警同速进协奏");
        anu.Guard.SkillId = 2796;
        anu.Guard.Turns = 5;
        Check(BattleAdvisor.Recommend(state, catalog)?.Slot == 4, "六层且无稳杀时避免典籍撞引商");
        anu.OrpheusStates |= OrpheusMechanics.ConcertoState;
        Check(AdviceMatchup.Describe(state, catalog) == null, "不把待定音阶视为协奏");
        anu.OrpheusStates = OrpheusMechanics.ConcertoState;
        Check(AdviceMatchup.Describe(state, catalog)!.Contains("阿努已被协奏"), "已协奏比较转场，换下不重置");
        enemy.SetKnownPp(3, 2);
        var withChord = BattleForecast.Build(state, catalog);
        Check(withChord.Incoming.Contains("引商记录未定，增威0～80"), "流徵纳入引商可能增威，不按零增威保命");
        var poet = Pet(3, 2908, 500, 2590, 2592, 2591, 1401);
        state.MySpirits.Add(poet);
        Check(BattleAdvisor.Recommend(state, catalog)?.Slot == -3, "阿努已被协奏，转可接流徵且有千古的低位史妹");
        poet.Hp = 1;
        Check(!BattleForecast.Build(state, catalog).PreferRelay, "不能让流徵抓死残血接手者");
        poet.Hp = 500;
        poet.OrpheusStates = OrpheusMechanics.ConcertoState;
        Check(!BattleForecast.Build(state, catalog).PreferRelay, "史妹也被协奏时不套用换位解法");
        enemy.SkillIds[0] = 3456;
        Check(!BattleForecast.Build(state, catalog).Incoming.Contains("引商记录未定"), "没带引商的流徵不借用记录");
    }

    private static void CheckRequiem(CombatCatalog catalog)
    {
        var state = NewBattle();
        var mine = Pet(1, 3004, 500, 2797, 2798);
        var rival = Pet(1, 2908, 396, 2590);
        rival.MaxHp = 654;
        rival.FieldStatusKnown = true;
        Check(AdviceControl.Immune(rival, 7, 0) && !AdviceControl.Immune(rival, 8, 0), "千古被动免混乱，不免恐惧");
        state.MySpirits.Add(mine);
        state.RivalSpirits.AddRange([rival, Pet(2, 3446, 122), Pet(3, 2661, 500), Pet(4, 2579, 1)]);
        Check(AdviceMatchup.Describe(state, catalog) == null, "未控不预支安全波及");
        rival.Buffs.Add(new BuffInfo(8, 1, 1));
        Check(AdviceMatchup.Describe(state, catalog) is { } preview && preview.Contains("2号122→44，3号500→422") &&
            !preview.Contains("4号") && FixedDamageForecast.Requiem(rival, 16) == 98, "按前台已损算波及，1血不重复计收益");
        mine.SetKnownPp(0, 0);
        Check(AdviceMatchup.Describe(state, catalog) == null, "续曲空槽不提示主动使用");
    }

    private static void CheckFragrance(CombatCatalog catalog)
    {
        var state = NewBattle();
        var poet = Pet(1, 2908, 659, 2591, 2590, 2592, 1401);
        poet.MaxHp = 659;
        poet.TalentId = 28;
        poet.TalentLevel = 1;
        var troll = Pet(1, 3446, 431, 3993, 3994, 3995, 3996);
        troll.Guard.SkillId = 3993;
        troll.Guard.Turns = 4;
        troll.SetKnownPp(0, 0);
        troll.Stages[2] = 1;
        state.MySpirits.Add(poet);
        state.RivalSpirits.Add(troll);
        BattleAdvice? Local() => BattleAdvisor.Recommend(state, catalog);
        Check(Local() is { Slot: 1 } open && open.Reason.Contains("芬芳"), "能扛巨魔浴火时优先鸿篇铺芬芳");
        state.WeatherId = 16;
        state.WeatherEndRound = state.Round + 2;
        poet.Hp = 558;
        troll.Stages[2] = 0;
        Check(Local()?.Slot == 2 && BattleForecast.Build(state, catalog).Matchup!.Contains("优先13千古"),
            "芬芳还剩两回合时开千古，不连点鸿篇");
        poet.Guard.SkillId = 2590;
        poet.Guard.Turns = 5;
        Check(AdviceMatchup.FragranceLine(state, false) == null, "已有千古与足够芬芳，不为铺场重复用招");
        state.Round++;
        Check(Local()?.Slot == 1, "芬芳最后一轮能扛再鸿篇续场");
        state.LastRivalSkillId = 3994;
        Check(AdviceMatchup.FragranceLine(state, false) == null, "对手刚吞光不盲续鸿篇");
        state.LastRivalSkillId = 3995;
        state.Round++;
        Check(!BattleForecast.Build(state, catalog).Matchup!.Contains("芬芳余"), "过期芬芳不挡暴晒");
        poet.Hp = 5;
        Check(Local()?.Slot != 1, "扛不住时不贪后手铺芬芳");
    }

    private static void CheckMirrorPp(CombatCatalog catalog)
    {
        Check(MirrorPp.Balance(0, 5, true, 0, 1, 2) == 0 && MirrorPp.Balance(0, 5, false, 0, 1, 2) == 1 &&
            MirrorPp.Balance(5, 5, true, 0, 1, 1) == 4 && MirrorPp.Balance(5, 5, false, 0, 1, 1) == 5,
            "先回可能被删或溢出，后回能救空槽");
        var mine = Pet(1, 2661, 500, 2206, 2209);
        mine.SetKnownPp(0, 0);
        var rival = Pet(1, 2661, 500, 2209, 2206);
        Check(MirrorPp.Describe(mine, rival, catalog, 0).Contains("[1]0或1") &&
            MirrorPp.Describe(mine, rival, catalog, 6).Contains("[1]1或1"), "凯路斯内战后回和疾风无盾不删");
        mine = Pet(1, 3244, 500, 3456, 3452, 3454, 3455);
        rival = Pet(1, 3244, 500, 3454, 3456, 3452, 3455);
        mine.Guard.SkillId = rival.Guard.SkillId = 3452;
        mine.Guard.Turns = rival.Guard.Turns = 3;
        mine.OrpheusStates = rival.OrpheusStates = OrpheusMechanics.ConcertoState;
        Check(!OrpheusMirror.CanBreak(mine, rival) && MirrorPp.Describe(mine, rival, catalog, 0).Contains("我8敌9→我0/2敌3/0"),
            "敌含宫能回流徵，压空单槽不算断循环");
        rival.SetKnownPp(0, 0);
        Check(OrpheusMirror.CanBreak(mine, rival), "仅剩含宫时可比较后手流徵");
        mine.ExtraPp = true;
        Check(!OrpheusMirror.CanBreak(mine, rival), "额耗下不能按无额耗硬交流徵");
    }

    private static void CheckFixedDamage(CombatCatalog catalog)
    {
        var state = NewBattle();
        var mine = Pet(1, 3446, 250, 3996, 3995);
        var rival = Pet(1, 108, 155, 19);
        state.MySpirits.Add(mine);
        state.RivalSpirits.Add(rival);
        mine.SetKnownPp(1, 0);
        Check(BattleForecast.Build(state, catalog).Finisher?.Slot == 1, "斫骨变化技固伤进击倒线");
        rival.Shield = 10;
        Check(BattleForecast.Build(state, catalog).Finisher == null, "额外护盾使固伤不能收尾");
        mine.SetKnownPp(1, 3);
        state.WeatherId = 1;
        state.WeatherEndRound = state.Round + 1;
        rival.Stages[0] = rival.Stages[2] = 1;
        var sunny = BattleForecast.Build(state, catalog).Outgoing;
        Check(sunny.Contains("暴晒×1.4") && sunny.Contains("斫骨驱魔(8速)160～160") && !sunny.Contains("清强固"),
            "暴晒只增火系威力，两项+1不触发清强追伤");
        rival.Stages[0] = rival.Stages[2] = 2;
        state.Round++;
        var expired = BattleForecast.Build(state, catalog).Outgoing;
        Check(!expired.Contains("暴晒×1.4") && expired.Contains("清强固") && expired.Contains("多项固"), "暴晒到期与两项+2分段");
        rival.Guard.SkillId = 3991;
        rival.Guard.Turns = 2;
        var hit = FixedDamageForecast.Estimate(state, catalog, mine, rival, catalog.Skill(1768)!, new(300, 400), true);
        Check(hit.Total.Min == 240 && hit.Total.Max == 240, "谜画先扣10盾再限伤175，按185追加55固伤");
        rival.Shield = 0;
        hit = FixedDamageForecast.Estimate(state, catalog, mine, rival, catalog.Skill(1768)!, new(300, 400), true);
        Check(hit.Total.Min == 227 && hit.Total.Max == 227, "谜画无盾逐段计算：泰山175再加52固伤");
        Check(AdviceStrategy.IsSupport(Pet(2, 108, 500, 3850, 3852), catalog) &&
            !AdviceStrategy.IsSupport(Pet(2, 3004, 500, 2797), catalog), "非墨菲斯奶妈和单招附带群疗分开");
    }

    private static void CheckTeamCost(CombatCatalog catalog)
    {
        var state = NewBattle();
        var giant = Pet(1, 3300, 646, 1768, 3650, 3651, 3652);
        giant.MaxHp = 646;
        var singer = Pet(1, 3244, 666, 3452, 3454, 3455, 3456);
        singer.MaxHp = 666;
        var poet = Pet(3, 2908, 622, 2591, 2590, 2592, 1401);
        poet.MaxHp = 659;
        state.MySpirits.AddRange([singer, poet, Pet(4, 3338, 21), Pet(5, 3300, 1), Pet(6, 3004, 0)]);
        state.RivalSpirits.AddRange([giant, Pet(4, 3244, 666, 3453, 3455, 3452, 3454)]);
        var attack = catalog.Skill(1768)!;
        var damage = FixedDamageForecast.Estimate(state, catalog, giant, singer, attack, new(300, 400), false);
        Check(damage.Total.Min == 390 && damage.Total.Max == 520 && damage.Details.Contains("后排2只合计约110～140"),
            "泰山波及按威力段计，扣至1血，不重复加进前台估伤");
        state.WeatherId = 9;
        state.WeatherEndRound = state.Round + 2;
        Check(!BattleForecast.Build(state, catalog).Incoming.Contains("另波及"), "沃土下泰山不计后排损失");
        state.WeatherId = 0;
        singer.Guard.SkillId = 3452;
        singer.Guard.Turns = 3;
        Check(BattleAdvisor.Recommend(state, catalog)?.Slot == -3, "无抢杀且能扛当前泰山，留内战俄尔换健康史妹");
        poet.SetKnownPp(1, 0);
        Check(BattleAdvisor.Recommend(state, catalog)?.Slot > 0, "史妹千古空槽不套接场路线");
        poet.SetKnownPp(1, 3);
        giant.Hp = 1;
        Check(BattleForecast.Build(state, catalog).Finisher == null && BattleForecast.Build(state, catalog).Race.Contains("14电荷"),
            "14电荷能在慢招前回到击倒线外，不报稳杀");
        giant.SetKnownPp(1, 0);
        Check(BattleForecast.Build(state, catalog).Finisher != null, "电荷已空，允许抢杀");
        giant.Hp = 181;
        giant.Stages[0] = giant.Stages[1] = giant.Stages[2] = giant.Stages[3] = 1;
        singer.Hp = 0;
        poet.Hp = 186;
        Check(BattleAdvisor.Recommend(state, catalog)?.Slot == -3, "阵亡补位先比较11速绝境救队");
        state.MyActiveIndex = 3;
        Check(BattleAdvisor.Recommend(state, catalog)?.Slot == 4, "上场后在10速泰山前释放中档绝境");
        state.MyActiveIndex = 1;
        string Reply() => AdviceMatchup.Describe(state, catalog) ?? "";
        Check(Reply().Contains("补位比较：3号") && Reply().Contains("绝境群删2") && Reply().Contains("合计约393"),
            "补位显示绝境中档和存活队友有效回复");
        poet.MaxHp = 660;
        poet.Hp = 165;
        Check(Reply().Contains("绝境群删3"), "四分之一血进入绝境最高档");
        poet.Hp = 330;
        Check(!Reply().Contains("绝境"), "半血不算绝境救队");
        poet.Hp = 1;
        poet.SetKnownPp(3, 0);
        Check(!Reply().Contains("绝境"), "空PP不预支绝境补给");
    }

    private static void CheckControlledFaint(CombatCatalog catalog)
    {
        var state = NewBattle();
        var mine = Pet(1, 3004, 500, 2799, 2796);
        var rival = Pet(1, 2579, 500, 2344);
        var fallen = Pet(2, 2908, 0);
        state.MySpirits.Add(mine);
        state.RivalSpirits.AddRange([rival, fallen]);
        foreach (byte status in new byte[] { 1, 2, 8, 11, 3, 5, 6, 9, 10, 13 })
        {
            fallen.Buffs.Clear();
            fallen.Buffs.Add(new BuffInfo(status, 1, 0));
            fallen.RecordFaint(state.Round, 1);
            Check(state.ForcedMineFirst == null, "后排掉血不夺先手");
            fallen.RecordFaint(state.Round, 2);
            Check((state.Copy().ForcedMineFirst == true) == (status is 1 or 2 or 8 or 11), "只识别确定的控杀状态");
        }
        fallen.Buffs.Add(new BuffInfo(8, 1, 0));
        fallen.RecordFaint(state.Round, 2);
        fallen.Buffs.Clear();
        var forecast = BattleForecast.Build(state.Copy(), catalog);
        Check(forecast.Race.Contains("强制先手") && forecast.Control?.AtRisk.Length == 0, "补位后慢招也不先吃恐惧");
        var ally = fallen.Copy();
        state.MySpirits.Add(ally);
        Check(state.ForcedMineFirst == null, "双方带控阵亡不编造顺序");
        fallen.Hp = 80;
        forecast = BattleForecast.Build(state, catalog);
        Check(state.ForcedMineFirst == false && forecast.Control is { GuardSlot: 0, TiedGuardSlot: 0 } &&
            forecast.Control.AtRisk.Contains(2), "复活取消该方惩罚，我方被控死后高速防控也后手");
        state.Round++;
        Check(state.ForcedMineFirst == null && AdviceControl.Evaluate(state, catalog)?.GuardSlot == 2, "只影响补位后第一次对招");
        rival.SkillIds[0] = 3652;
        Check(AdviceControl.Evaluate(state, catalog) is { PriorityThreat: null } soft && soft.Summary.Contains("50%"),
            "麻醉标概率，不按必停锁防控");
    }

    private static void CheckFastControl(CombatCatalog catalog)
    {
        var state = NewBattle();
        var rival = Pet(1, 2579, 500, 2344);
        rival.Shield = 3000;
        state.RivalSpirits.Add(rival);
        foreach (var mine in new[]
        {
            Pet(1, 3300, 500, 1768, 3651, 3652, 3650), Pet(1, 3244, 500, 3454, 3455, 3456, 3452),
            Pet(1, 3338, 500, 3746, 3747, 3748, 3744), Pet(1, 2908, 500, 2592, 2593, 2591, 2590),
            Pet(1, 3446, 500, 3995, 3994, 3996, 3993), Pet(1, 3004, 500, 2798, 2799, 2797, 2796),
            Pet(1, 2579, 500, 2344, 2345, 2346, 2343)
        })
        {
            state.MySpirits.Clear();
            state.MySpirits.Add(mine);
            var forecast = BattleForecast.Build(state, catalog);
            Check(forecast.Control?.Summary.Contains("丹能初现11速恐惧") == true &&
                BattleAdvisor.Recommend(state, catalog, forecast) is { Slot: 4 } advice && advice.Reason.Contains("防11速恐惧"),
                $"{mine.Id} 满血无免疫也先防丹能，不赌同先手大招");
        }

        var actor = Pet(1, 3244, 500, 3455, 3456, 3454, 3452);
        state.MySpirits[0] = actor;
        rival.SkillIds[0] = 2798;
        BattleAdvice? Local() => BattleAdvisor.Recommend(state, catalog);
        var exposed = BattleForecast.Build(state, catalog);
        Check(exposed.Control?.Summary.Contains("8速换宠前原宠可能先被恐惧") == true &&
            exposed.Control.AtRisk.SequenceEqual([2, 3]), "典籍先控慢招，换宠也不是直接免控");
        Check(Local()?.Slot == 4, "11速刻角不能击倒时先防10速典籍，不能只比较行动先后");
        actor.Guard.Turns = 2;
        var guarded = BattleForecast.Build(state, catalog);
        Check(guarded.Control?.TomeMissRisk == 1 << 2 && guarded.Outgoing.Contains("可能落空"), "免恐后慢速含宫仍有落空风险");
        actor.Stages[2] = 1;
        Check(AdviceControl.Evaluate(state, catalog)?.TomeMissRisk == 0, "有强化时含宫必中");
        actor.Stages[2] = 0;
        actor.Guard.Turns = 1;
        Check(AdviceControl.Evaluate(state, catalog)!.Summary.Contains("末次防控"), "末次防控按行动顺序判断");
        actor.Guard.Turns = 2;
        Check(Local()?.Slot != 4, "已有防控不浪费吐羽");
        actor.Guard.Turns = 0;
        actor.SetKnownPp(3, 0);
        Check(Local()?.Slot == 1, "无吐羽时优先能赶在恐惧前出手的刻角");
        actor.SetKnownPp(3, 1);
        rival.Shield = 0;
        rival.Hp = 1;
        Check(Local()?.Slot == 1, "抢在控制前可低值击倒时不浪费最后一发防控");

        actor = Pet(1, 3004, 500, 2798, 2797, 2799, 2796);
        rival = Pet(1, 3300, 500, 1768);
        rival.Shield = 3000;
        rival.Stages[0] = 2;
        state = NewBattle();
        state.MySpirits.Add(actor);
        state.RivalSpirits.Add(rival);
        Check(BattleAdvisor.Recommend(state, catalog)?.Slot == 1,
            "敌方正强化且阿努未有正强化时优先10速典籍拿抗性，不先续12速");
        actor.Stages[0] = 1;
        Check(BattleAdvisor.Recommend(state, catalog)?.Reason.Contains("抗性") == true,
            "阿努仅物攻为正时仍先取抗性，不跳过典籍第一分支");
        actor.Stages[2] = 1;
        Check(BattleAdvisor.Recommend(state, catalog) is { Slot: 1 } clear && clear.Reason.Contains("重置"),
            "已有正强化时第二次10速典籍优先清双方正强化");
        rival.Shield = 3000;
        rival.Hp = 500;
        rival.SkillIds[0] = 2591;
        actor.FieldStatusKnown = true;
        actor.ImmuneStatus = 1 << 12;
        Check(Local()?.Slot == 4, "免束缚仍需防鸿篇睡眠");
        rival.SkillIds[0] = 3994;
        Check(Local()?.Slot == 4, "无防控不冒险让巨魔先混乱并回满");
        actor.SetKnownPp(1, 0);
        actor.SetKnownPp(2, 0);
        Check(Local()?.Slot == 4, "只剩比吞光更快但不能击杀的攻击，也要阻止混乱回血");
        actor.SkillIds[3] = 3209;
        rival.SkillIds[0] = 2344;
        Check(Local() is { Slot: 4 } tied && tied.Reason.Contains("同先手"), "同速开防控不能宣称必定先手");
        actor.SkillIds[3] = 3452;
        actor.SetKnownPp(3, 0);
        actor.SkillIds[1] = 2344;
        actor.SetKnownPp(1, 3);
        rival.SkillIds[0] = 2798;
        Check(Local() is { Slot: 2 } counter && counter.Reason.Contains("反控"), "防控耗尽时优先用更快的硬控抢断");
        actor.SetKnownPp(3, 1);
        rival.SkillIds[0] = 3810;
        Check(AdviceControl.Evaluate(state, catalog) == null, "被动免疫恐惧不是对手施加恐惧");
        rival.SkillIds[0] = 2344;
        rival.SetKnownPp(0, 0);
        Check(Local()?.Slot != 4, "已确认为零的高速控制不触发防控");
        rival.SetKnownPp(0, 1);
        state.MySpirits[0] = Pet(1, 3300, 500, 1768, 3650);
        state.MyActive!.TalentId = 105;
        state.MyActive.TalentLevel = 1;
        state.MyActive.Shield = 300;
        Check(Local()?.Slot == 1, "觉醒巨人有盾免异常，不重复开电荷");
        state.MyActive.Shield = 0;
        Check(Local()?.Slot == 2, "巨人盾破后恢复防控优先级");
    }

    private static void CheckSupport(CombatCatalog catalog)
    {
        var state = NewBattle();
        var artist = Pet(1, 3338, 496, 3746, 3747, 3748, 3744);
        artist.MaxHp = 709;
        artist.ExtraPp = true;
        artist.SetKnownPp(2, 6);
        var sketch = Pet(2, 2908, 400, 2590, 2591, 2592, 1401);
        for (int slot = 0; slot < 4; slot++) sketch.SetKnownPp(slot, 0);
        sketch.TalentDisplayMarks["morpheus/sketch/1/2"] = new TalentDisplayMark("morpheus_sketch", "写生", Summary: "写生");
        var rival = Pet(1, 3300, 133, 3650, 3651, 1768);
        rival.SetKnownPp(0, 0);
        rival.Shield = 400;
        state.MySpirits.AddRange([artist, sketch]);
        state.RivalSpirits.Add(rival);
        BattleAdvice? Local() => BattleAdvisor.Recommend(state, catalog);
        Check(Local() is { Slot: 3 } release && release.Reason.Contains("两档"), "雕龙6减1仍可为同一队友叠加两档回补");
        var smaller = Pet(3, 108, 200, 19);
        smaller.MaxHp = 300;
        state.MySpirits.Add(smaller);
        artist.SetKnownPp(2, 5);
        var before = AdviceBoard.Capture(state, catalog, Local());
        Check(before.Local?.Slot != 3, "雕龙5减1不能把五档补给误算给写生队友");
        artist.ExtraPp = false;
        var after = AdviceBoard.Capture(state, catalog, Local());
        Check(after.Local?.Slot == 3 && !after.StillLegal(before, 3), "额外损耗改变后重判雕龙档位");
        rival.SkillIds[1] = 2344;
        Check(Local()?.Slot == 4, "无免疫面对同速恐惧时先防控，不贪雕龙");
    }

    private static void CheckMatchups(CombatCatalog catalog)
    {
        var sketchAttacker = Pet(2, 2908, 500, 3995);
        sketchAttacker.TalentDisplayMarks["morpheus/sketch/1/2"] = new TalentDisplayMark("morpheus_sketch", "写生");
        var coloredTarget = Pet(1, 3446, 500, 3995);
        coloredTarget.TalentDisplayMarks["morpheus/color/1/1"] = new TalentDisplayMark("morpheus_color", "着色", "1");
        var ordinaryAttacker = Pet(2, 2908, 500, 3995);
        var coloredBattle = NewBattle();
        coloredBattle.MyActiveIndex = 2;
        coloredBattle.MySpirits.Add(sketchAttacker);
        coloredBattle.RivalSpirits.Add(coloredTarget);
        var boosted = BattleForecast.Build(coloredBattle, catalog).Outgoing;
        coloredBattle.MySpirits[0] = ordinaryAttacker;
        var unboosted = BattleForecast.Build(coloredBattle, catalog).Outgoing;
        Check(boosted.Contains("墨菲斯写生×1.2") && unboosted.Length > 0 && boosted != unboosted,
            "写生队友打明确着色目标时估伤计20%，未写生时不加成");
        coloredTarget.TalentDisplayMarks["morpheus/color/1/1"].Count = "?";
        Check(!BattleForecast.Build(coloredBattle, catalog).Outgoing.Contains("墨菲斯写生×1.2"),
            "着色仍不确定时不预支写生增伤");

        var state = NewBattle();
        var knight = Pet(1, 3147, 646, 1540, 3209, 1429, 3208);
        knight.TalentId = 66;
        knight.TalentLevel = 1;
        var demon = Pet(1, 3004, 657, 2796, 2797, 2798, 2799);
        demon.Guard.SkillId = 2796;
        demon.Guard.Turns = 6;
        demon.SetKnownPp(1, 0);
        state.MySpirits.AddRange([knight, Pet(3, 2908, 659, 2591, 2590, 2592, 1401)]);
        state.RivalSpirits.Add(demon);
        knight.ContractSelfDamage = 378;
        knight.Hp = 252;
        var closing = BattleForecast.Build(state, catalog);
        Check(AdviceMatchup.ContractLine(state, closing)?.Slot == 1 && closing.Outgoing.Contains("契约增威+100"),
            "阿努幽冥前契约闪避后直接用血脉满增威苍龙，不浪费焚血");

        state.RivalSpirits[0] = Pet(1, 3446, 495, 3993, 3994, 3995, 3996);
        Check(CodexBattleAdvisor.Prompt(AdviceBoard.Capture(state, catalog, null)).Contains("史妹携千古免混乱"),
            "冥铠面对巨魔时给模型史妹接场候选，不强制切入");

        var artist = Pet(1, 3338, 500, 3746, 3747, 3748, 3744);
        artist.SetKnownPp(2, 5);
        artist.ExtraPp = true;
        var recipient = Pet(2, 2908, 500, 2591, 2590, 2592, 1401);
        recipient.SetKnownPp(0, 0);
        recipient.SetKnownPp(1, 2);
        recipient.TalentDisplayMarks["morpheus/sketch/1/2"] = new TalentDisplayMark("morpheus_sketch", "写生");
        var rival = Pet(1, 2908, 500, 2590, 2591, 2592, 1401);
        rival.SetKnownPp(0, 1);
        rival.SetKnownPp(1, 0);
        rival.Guard.SkillId = 2590;
        rival.Guard.Turns = 1;
        state = NewBattle();
        state.MySpirits.AddRange([artist, recipient]);
        state.RivalSpirits.Add(rival);
        var supply = BattleForecast.Build(state, catalog);
        Check(supply.Matchup?.Contains("实放4层") == true && supply.Matchup.Contains("[1]0→3") &&
            supply.Matchup.Contains("[2]2→4") && supply.Matchup.Contains("千古") && supply.Matchup.Contains("鸿篇细作0→3"),
            "雕龙额外损耗从5档掉4档并算出实际受益槽及史妹换宠PP变化");
        recipient.MaxHp = 0;
        Check(AdviceMatchup.SupplyTargets(state, 2).Smallest == null,
            "未知精力上限不臆测雕龙三档受益者");
    }

    private static void CheckSwitchTiming(CombatCatalog catalog)
    {
        var state = NewBattle();
        state.MySpirits.AddRange([Pet(1, 108, 1, 19), Pet(2, 108, 1, 19)]);
        var rival = Pet(1, 3300, 500, 1768);
        state.RivalSpirits.Add(rival);
        var early = BattleForecast.Build(state, catalog);
        Check(early.SwitchRisk.Contains("原宠可能先被击倒") && early.SwitchRisk.Contains("对手估算攻击先动"), "10速威力先打原宠");
        rival.SkillIds[0] = 19;
        var tied = BattleForecast.Build(state, catalog);
        Check(tied.Switch == null && tied.SwitchRisk.Contains("可能阵亡"), "8速同先手不排除打到换入宠");
        rival.SkillIds[0] = 3652;
        var fast = BattleForecast.Build(state, catalog).Control!;
        Check(fast.RiskBeforeSwitch && fast.ExposedOnEntry == 0, "9速麻醉威胁原宠而非新宠");
        state.WeatherId = 7;
        state.WeatherEndRound = state.Round + 2;
        var reversed = BattleForecast.Build(state, catalog).Control!;
        Check(!reversed.RiskBeforeSwitch && reversed.ExposedOnEntry == 1 << 2, "反序后9速麻醉威胁换入者");
    }

    private static void CheckPreservationAndPp(CombatCatalog catalog)
    {
        var state = NewBattle();
        var mine = Pet(1, 108, 1, 3917);
        var rival = Pet(1, 3409, 500, 3916);
        var reserve = Pet(2, 108, 500, 19);
        reserve.Shield = 3000;
        state.MySpirits.AddRange([mine, reserve]);
        state.RivalSpirits.AddRange([rival, Pet(2, 108, 500, 19)]);

        BattleForecast Forecast() => BattleForecast.Build(state, catalog);
        BattleAdvice? Local(BattleForecast forecast) => BattleAdvisor.Recommend(state, catalog, forecast);

        var exposed = Forecast();
        Check(exposed.InDanger && exposed.Strategy is { } strategy && strategy.Preserve(1) && !strategy.Preserve(2),
            "濒危在场宠是对敌方后备的唯一已知克制点");
        Check(exposed.Switch == null && (exposed.UnsafeSwitches & (1 << 2)) != 0 && Local(exposed)?.Slot is > 0,
            "后备能承伤但会被控时不推荐换入");

        reserve.FieldStatusKnown = true;
        reserve.ImmuneStatus = 1 << 3;
        Check(Forecast().Switch == null, "换入者仅免冰冻时仍挡不住恐惧");
        reserve.ImmuneStatus = 1 << 7;
        var safe = Forecast();
        Check(safe.Control?.ImmuneSwitches.SequenceEqual([2]) == true && safe.Switch?.Slot == -2 && Local(safe)?.Slot == -2,
            "换入者免疫恐惧且能承伤时换宠保留唯一克制点");

        rival.SetKnownPp(0, 0);
        var exhausted = Forecast();
        Check(!exhausted.InDanger && exhausted.Incoming.Length == 0 && exhausted.Control == null &&
            exhausted.Strategy?.OpponentPp.Contains("PP耗尽") == true && Local(exhausted)?.Slot == 1,
            "确认0PP的对手技能退出伤害和控制预判，留场出招");

        rival.RetainPpEstimate(0, includePreview: false);
        var estimated = Forecast();
        Check(rival.KnownPpAt(0) == null && rival.DisplayPpAt(0) == 0 && estimated.InDanger &&
            estimated.Control?.Summary.Contains("估0PP，PP未确认") == true && Local(estimated)?.Slot == -2,
            "估0仍保留对手的伤害和控制威胁");

        rival.SetKnownPp(0, 0);
        rival.IncreasePpEstimate(0, 2, 5);
        var refunded = Forecast();
        Check(rival.KnownPpAt(0) == null && rival.DisplayPpAt(0) == 2 && refunded.InDanger &&
            refunded.Incoming.Contains("估2PP，PP未确认") && refunded.Control?.ImmuneSwitches.Contains(2) == true && Local(refunded)?.Slot == -2,
            "确认耗尽后发生估算回补时恢复威胁预判与免控换入建议");
    }

    private static void CheckGuardOptions(CombatCatalog catalog)
    {
        var state = NewBattle();
        var mine = Pet(1, 108, 500, 3209, 3846, 3551, 19);
        var rival = Pet(1, 3409, 500, 3916);
        mine.Shield = rival.Shield = 3000;
        state.MySpirits.Add(mine);
        state.RivalSpirits.Add(rival);

        BattleForecast Forecast() => BattleForecast.Build(state, catalog);
        BattleAdvice? Local(BattleForecast forecast) => BattleAdvisor.Recommend(state, catalog, forecast);

        var both = Forecast();
        Check(both.Strategy?.Guards.Contains("[1]恶魔契约·小防控3回合·威力伤害") == true &&
            both.Outgoing.Contains("威力伤害") && both.Control?.GuardSlot == 2 &&
            Local(both) is { Slot: 2 } cloud && cloud.Reason.Contains("附带固伤") &&
            both.Outgoing.Contains("防控6回合·附带固伤数值未定"),
            "恶魔契约保留威力伤害，云腴显露保留未定固伤并可抢先防控");

        mine.SetKnownPp(1, 0);
        var contract = Forecast();
        Check(contract.Control?.GuardSlot == 1 && Local(contract)?.Slot == 1,
            "云腴显露耗尽时改用恶魔契约抢先防控");

        mine.SetKnownPp(0, 0);
        var cleanse = Forecast();
        Check(cleanse.Control?.GuardSlot == 0 && cleanse.Strategy?.Guards.Contains("[3]") == false &&
            Local(cleanse)?.Slot == 4,
            "仅净化的技能即使先手更高也不算可用防控");
    }

    private static void CheckExpiredGuard(CombatCatalog catalog)
    {
        var state = NewBattle();
        var mine = Pet(1, 3409, 500, 3916);
        var rival = Pet(1, 3380, 500, 10, 3846);
        mine.Shield = rival.Shield = 3000;
        state.MySpirits.Add(mine);
        state.RivalSpirits.Add(rival);
        rival.Guard.SkillId = 3846;
        rival.Guard.Scope = "AllAbnormal";
        rival.Guard.Turns = 1;

        var lastTurn = BattleForecast.Build(state, catalog);
        Check(lastTurn.Control?.CounterSlot == 0 && lastTurn.Outgoing.Contains("防控减伤未定") &&
            lastTurn.Strategy?.Guards.Contains("对方防控末回合") == true,
            "对手防控末回合仍阻止反控并保留减伤提示");

        state.Round++;
        rival.Guard.Turns = 0;
        var expired = BattleForecast.Build(state, catalog);
        Check(expired.Control?.CounterSlot == 1 && !expired.Outgoing.Contains("防控减伤未定") &&
            expired.Strategy?.Guards.Contains("对方无已知防控") == true,
            "对手防控到期后恢复反控判定并移除减伤提示");
    }

    private static void CheckBagPanels(CombatCatalog catalog)
    {
        var model = new CombatModel();
        var state = model.State;
        state.MyUin = 101;
        state.Bar = CombatBar.From(17);
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        var mine = Pet(1, 3004, 500, 2796, 2797, 2798, 2799);
        var reserve = Pet(2, 3300, 500, 3650, 3651, 3652, 1768);
        var rival = Pet(1, 3004, 500, 2796, 2797, 2798, 2799);
        state.MySpirits.AddRange([mine, reserve]);
        state.RivalSpirits.Add(rival);
        TeamPet Entry(SpiritState pet, ushort speed) => new(pet.Index, (int)pet.Id, 100,
            pet.SkillIds.Select(id => new TeamSkill(id, 4)).ToArray(), (uint)(88880000 + pet.Index))
            { PanelAttack = 425, PanelDefense = 366, PanelMagic = 214, PanelMagicDefense = 307, PanelSpeed = speed };
        TeamPet[] bag = [Entry(reserve, 295), Entry(mine, 386)];
        var before = AdviceBoard.Capture(state, catalog, null);
        OwnBattlePanelEvidence.Capture(model, 101, bag, 1, 310001);
        Check(mine.OwnStats == null && reserve.OwnPanelSpeed == null, "过期背包不带入");
        OwnBattlePanelEvidence.Capture(model, 102, bag, 1, 2);
        Check(mine.OwnPanelSpeed == null, "不同账号不带入");
        OwnBattlePanelEvidence.Capture(model, 101, bag, 1, 2);
        var after = AdviceBoard.Capture(state.Copy(), catalog, null);
        Check(after.Mine[0] is { PanelSpeed: 386, MaxSpeedEstimate: 386, Panel: (425, 366, 214, 307) } &&
            after.Mine[1] is { PanelSpeed: 295, MaxSpeedEstimate: 295 } && after.Rival[0].Panel == null &&
            after.Forecast?.SpeedOrder?.Contains("同速") == true, "战前按阵位同步面板和满速估值，镜像保留同速分支");
        Check(StrategySession.Change(before, after) == "背包面板更新" && !after.StillLegal(before, 1) &&
            !OwnBattlePanelEvidence.UpdatePanels(model, bag), "面板更新使旧计划失效，重复包无重算");
        foreach (bool global in new[] { false, true })
        {
            string json = CodexBattleAdvisor.Prompt(after, global, envelope: true);
            Check(json.Contains("\"MagicDefense\":307") && json.Contains("\"PanelSpeed\":295") && !json.Contains("88880001") &&
                !json.Contains("CatchTime"), "两路终端仅给面板数值");
        }
        mine.Stages[4] = 1;
        Check(BattlePetSpeeds.Compare(state, catalog)?.Contains("抢先优势") == true, "同先手另算速度强化");
        state.WeatherId = 7;
        state.WeatherEndRound = 2;
        Check(BattlePetSpeeds.Compare(state, catalog)?.Contains("反序") == true, "反序不套满速结论");
        bag[1].Skills = bag[1].Skills.Reverse().ToArray();
        Check(OwnBattlePanelEvidence.UpdatePanels(model, bag) && mine.OwnStats == null && mine.OwnPanelSpeed == null &&
            mine.OwnPanelEvidence == null && reserve.OwnPanelSpeed == 295, "配招顺序不匹配只撤下对应宠物属性");
        bag[1] = Entry(mine, 386);
        Check(OwnBattlePanelEvidence.UpdatePanels(model, bag) && mine.OwnStats?.Attack == 425 &&
            ExperienceBoard.Capture(state).Mine[0].Panel == mine.OwnStats, "晚到面板同步并进入脱敏记录");
        state.MyGuardianStats = new(20, 30, 40, 50, 60);
        mine.Equips.Add(new EquipInfo(0, 1, 90, 0, 0));
        var panels = RecordedPanels.Capture(state, catalog);
        var line = panels.Line(5);
        Check(!line.Contains("CatchTime") && !line.Contains("88880001") &&
            panels.Mine[0].EstimatedTotal.Attack == 545 && panels.Rival[0].Panel == null &&
            panels.Rival[0].PanelSpeed == null, "记录实测裸值和估算总值，敌方无实测值");
        string path = Path.GetTempFileName();
        try
        {
            const string start = "{\"cmd\":\"0x0B0001\",\"dir\":\"r\",\"hex\":\"00000000\",\"ts\":1}";
            var missing = state.Copy();
            missing.MySpirits[0].OwnStats = null;
            missing.MySpirits[0].OwnPanelSpeed = null;
            missing.MySpirits[0].OwnPanelEvidence = null;
            var saved=RecordedPanels.Capture(missing,catalog,bag,480);
            var filled=BattleExperienceSession.FillPanels(ExperienceBoard.Capture(missing),saved);
            Check(saved.Mine[0].FromTeamSnapshot && filled.Mine[0].PanelSpeed==386 &&
                filled.Mine[0].Panel?.Attack==425 && missing.MySpirits[0].OwnStats==null &&
                !saved.Line(0).Contains("88880001") && saved.Rival[0].Panel==null,
                "录像用同队背包补缺，不改变实战状态或记录个体标识");
            Check(RecordedPanels.Capture(missing,catalog,bag,1801).Mine[0].Panel==null &&
                RecordedPanels.Capture(missing,catalog,[bag[1]],480).Mine[0].Panel==null,
                "过期或阵容不全不能用于录像补缺");
            File.WriteAllLines(path, [start, RecordedPanels.Capture(missing,catalog).Line(2), line,
                "{\"t\":\"panels\",\"v\":1,\"pets\":{}}", start.Replace(":1}",":10}")]);
            var plan = ReplayPlan.Load(path);
            var replay = plan.SliceBattle(0).CreateReplay(0,catalog);
            Check(plan.Steps.Count==2 && replay.OpeningPanels?.Count==2 &&
                plan.CreateReplay(1,catalog).OpeningPanels==null, "本地面板不生成游戏帧，不串入下一场旧格式开局");
            missing.MySpirits[1].OwnPanelSpeed = null;
            missing.MySpirits[1].SkillIds[0] = 1;
            foreach(var panel in replay.OpeningPanels!)panel.Restore(missing);
            var restored = missing.MySpirits[0];
            Check(restored.OwnStats == mine.OwnStats && restored.OwnPanelSpeed == 386 &&
                restored.MaxHp == panels.Mine[0].MaxHp && missing.MySpirits[1].OwnPanelSpeed == null &&
                BattlePanelEstimate.From(restored,catalog.Spirit(mine.Id),missing.MyGuardianStats).Attack == 545 &&
                missing.RivalSpirits[0].OwnStats == null, "回读晚到的面板，装备守护只计一次，跳过错位与对方");
        }
        finally { File.Delete(path); }
    }

    private static void CheckCrystalSpeed(CombatCatalog catalog)
    {
        var model = new CombatModel();
        var state = model.State;
        state.MyUin = 1;
        state.RivalUin = 2;
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        state.Bar = CombatBar.From(17);
        var crystal = Pet(1, 3300, 500, 3650, 3651, 3652, 1768);
        crystal.TalentId = 105;
        crystal.TalentLevel = 1;
        crystal.OwnPanelSpeed = 295;
        state.MySpirits.Add(crystal);
        state.RivalSpirits.Add(Pet(1, 3004, 500, 2796, 2797, 2798, 2799));
        var tracker = new TimedTargetMechanics(model);
        tracker.Begin(catalog);
        Check(crystal.CrystalExcited == false && BattlePetSpeeds.Effective(crystal, 295) == new BattlePetSpeeds.SpeedRange(295, 295), "水晶基态不加速");
        state.WeatherId = 4;
        state.WeatherEndRound = 5;
        tracker.BeginDecision(1, catalog);
        state.WeatherId = 0;
        var board = AdviceBoard.Capture(state.Copy(), catalog, null);
        Check(board.Mine[0] is { CrystalExcited: true, PanelSpeed: 295 } && board.Forecast?.SpeedOrder?.Contains("445") == true &&
            board.Forecast.SpeedOrder.Contains("抢先优势"), "雷暴激发水晶445，同先手快于阿努满速386");
        Check(BattlePetSpeeds.HasSpeedEdge(state, catalog) && board.Forecast?.Control?.AtRisk.Contains(2) == false &&
            board.Forecast.Control.AtRisk.Contains(3), "激发态10速能争典籍前行动，9速仍有先被控风险");
        crystal.Stages[4] = 1;
        Check(BattlePetSpeeds.Effective(crystal, 295) == new BattlePetSpeeds.SpeedRange(667, 667), "激发态先加基础150再乘一级强化");
        crystal.Stages[4] = -1;
        Check(BattlePetSpeeds.Effective(crystal, 295) == new BattlePetSpeeds.SpeedRange(296, 296) &&
            !BattlePetSpeeds.HasSpeedEdge(state, catalog), "激发态减速一级按445乘2/3，不能按295乘2/3后加150");
        crystal.Stages[4] = 0;
        for (uint round = 1; round <= 2; round++)
        {
            var result = new FightResult { Round = round };
            result.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, new AttackResInfo
            {
                OffenseId = 1, OffenseIndex = 1, DefenseId = 2, DefenseIndex = 1, SkillType = 1, SkillId = 3652,
                AttackAffects = { new AttackAffect { Id = 2, Index = 1, HpVar = new HpVar(1, -50, 400) } }
            }));
            tracker.ObserveRound(result, catalog);
            state.Round = round;
            tracker.BeginDecision(round + 1, catalog);
            Check(crystal.CrystalExcited == (round == 1), $"水晶第{round}次荷旋后的形态");
        }
        crystal.ExtraPp = true;
        Check(BattlePetSpeeds.Effective(crystal, 295).High == 295, "退态时额耗不算自身激发");
        state.WeatherId = 15;
        state.WeatherEndRound = 7;
        tracker.BeginDecision(4, catalog);
        Check(crystal.CrystalExcited == true, "铁壁自然回合重新激发");
        crystal.TalentLevel = 0;
        Check(BattlePetSpeeds.Effective(crystal, 295).High == 295, "血脉未觉醒不加速");
        crystal.TalentId = 0;
        Check(BattlePetSpeeds.Effective(crystal, 295) == new BattlePetSpeeds.SpeedRange(295, 445), "未知血脉保留两档");
    }

    private static void CheckIntent(CombatCatalog catalog)
    {
        var state = NewBattle();
        var mine = Pet(1, 3244, 500, 3452, 3454, 3455, 3456);
        mine.TalentId = 95;
        mine.TalentLevel = 1;
        mine.Guard.SkillId = 3452;
        mine.Guard.Turns = 5;
        var rival = Pet(6, 3004, 500, 2796, 2797, 2798, 2799);
        state.MySpirits.Add(mine);
        state.RivalSpirits.Add(rival);
        state.RivalActiveIndex = 6;
        rival.Shield = 1000;
        var history = new RivalHistory().Observe(1, rival, 6, 2798).Observe(1, rival, 6, 2796);
        Check(history.Last == 2798 && history.Observe(2, rival, 5, 2797) == history && history.Observe(2, rival, 6, 3455) == history,
            "同轮后段不覆盖首招，错位和未带招不记入");
        state.RivalHistory = history.Observe(2, rival, 6, 2797).Observe(3, rival, 6, 2798).Observe(4, rival, 6, 2797);
        var opening = BattleForecast.Build(state.Copy(), catalog);
        Check(opening.Intent?.Likely == 2798 && opening.Orpheus?.Focus.Contains("起6层") == true && opening.Orpheus.Focus.Contains("7层"), "按最近四轮交替预测，首轮按原位起层");
        rival.OrpheusStates = 64;
        var forecast = BattleForecast.Build(state, catalog);
        Check(forecast.Orpheus?.Scales?.Contains("刻角明怀11→7") == true && forecast.Orpheus.Scales.Contains("流徵揄袂8→6(7)") &&
            BattleAdvisor.Recommend(state, catalog, forecast)?.Slot == 3, "六层对典籍或续曲都可刻角叠七，避开后手含宫封招，流徵条件另算");
        rival.SetKnownPp(2, 0);
        Check(BattleForecast.Build(state, catalog).Intent?.Likely != 2798, "已空的交替招不猜");
        rival.SetKnownPp(2, 3);
        rival.RetainPpEstimate(2, false);
        Check(BattleForecast.Build(state, catalog).Intent is { Likely: null } unknown && unknown.Alternatives.Contains("PP?"), "未知PP保留备选");
        rival.SetKnownPp(2, 3);
        state.Round++;
        Check(BattleForecast.Build(state, catalog).Intent?.Recent == "", "断轮不再套旧习惯");
        rival.OrpheusStates = 256;
        Check(BattleForecast.Build(state, catalog).Orpheus?.Scales == null, "协奏后不再追层");
        rival.OrpheusStates = 96;
        Check(BattleForecast.Build(state, catalog).Orpheus?.Scales == null, "歧义音阶不输出确定进度");
        rival.OrpheusStates = 64;
        mine.TalentLevel = 0;
        Check(BattleForecast.Build(state, catalog).Orpheus == null, "未觉醒不套血脉");
        mine.TalentLevel = 1;
        var poem = Pet(3, 2908, 500, 2591, 1401, 344, 2590);
        state.RivalSpirits.Add(poem);
        state.RivalActiveIndex = 3;
        poem.Stages[6] = -1;
        poem.OrpheusStates = 8;
        state.RivalHistory = new RivalHistory().Observe(4, poem, 3, 2591).Observe(5, poem, 3, 2591);
        var kill = BattleForecast.Build(state, catalog);
        Check(kill.Intent?.Likely == 2591 && kill.Orpheus?.Scales == null && BattleAdvisor.Recommend(state, catalog, kill)?.Slot == 3,
            "小韵负强化时即便猜到9速也先算刻角强杀");
    }

    private static void CheckEagle(CombatCatalog catalog)
    {
        var model = new CombatModel();
        var state = model.State;
        state.MyUin = 1;
        state.RivalUin = 2;
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        state.Bar = CombatBar.From(17);
        var eagle = Pet(1, 3250, 270, 3463, 3464, 3465, 3466);
        var rival = Pet(1, 3004, 130, 2797);
        state.MySpirits.Add(eagle);
        state.RivalSpirits.Add(rival);
        Check(HarpyEagleRules.Heal(eagle) == 242, "蔽日按已损计算");
        eagle.Stages[5] = 3;
        var guard = new HarpyEagleRules.GuardPath(eagle);
        Check(guard.Hit(100) == 70 && guard.Hp == 200 && guard.Shield == 90 && guard.LastReset == 5, "200血清命中生盾");
        Check(guard.Hit(100) == 10 && guard.Hp == 190 && guard.Shield == 0 && eagle.Stages[5] == 3, "最后一项清掉后不再减伤且不改原状态");
        eagle.Stages[6] = 1;
        eagle.Stages[1] = 2;
        var shielded = eagle.Copy();
        shielded.MaxHp = 1300;
        var path = new HarpyEagleRules.GuardPath(shielded);
        path.Hit(100);
        Check(path.Shield == 300 && path.LastReset == 5, "命中优先于闪避且盾上限300");
        path.Hit(450);
        Check(path.LastReset == 6 && path.Hp == 185 && path.Shield == 300, "连续受击清闪避");
        var lethal = new HarpyEagleRules.GuardPath(eagle);
        lethal.Hit(500);
        Check(lethal.Shield == 0 && lethal.Hp == 0, "致死段不预支护盾");
        Check(HarpyEagleRules.Cry(eagle, rival) == (2, 100, 1, 0), "鹰啸留物防，清两项后压PP");
        var first = FixedDamageForecast.Estimate(state, catalog, eagle, rival, catalog.Skill(3465)!, new(80, 80), true);
        Check(first.Total.Min == 180 && first.Total.Max == 180, "波及与后续60不算到前排");
        eagle.Stages[1] = 0;
        Check(HarpyEagleRules.Cry(eagle, rival) == (2, 100, 2, 100), "鹰啸清空后群删2吸20%");
        var second = FixedDamageForecast.Estimate(state, catalog, eagle, rival, catalog.Skill(3465)!, new(80, 80), true);
        Check(second.Total.Min == 280, "清强固与吸血可同轮");
        var mirror = Pet(1, 3250, 270, 3463);
        mirror.Guard.SkillId = 3463;
        mirror.Guard.Turns = 4;
        mirror.Stages[4] = 1;
        var mixed = FixedDamageForecast.Estimate(state, catalog, eagle, mirror, catalog.Skill(3465)!, new(80, 80), true);
        Check(mixed.Total.Min == 160 && mixed.Uncertain, "鹰啸先清强固触发低血盾再结算威力与吸血");
        Check(HarpyEagleRules.Theft(eagle) == 1, "无空PP");
        eagle.SetKnownPp(0, 0);
        Check(HarpyEagleRules.Theft(eagle) == 2, "偷云取回补前空PP");
        var hidden = Pet(1, 3250, 270, 3466);
        hidden.SkillIds[1] = 3463;
        Check(HarpyEagleRules.Theft(hidden) == null, "未知PP不得认定双倍");
        state.WeatherId = 6;
        state.WeatherEndRound = 6;
        Check(BattlePetSpeeds.HasSpeedEdge(state, catalog), "疾风同先手翼系优先");
        eagle.Stages[1] = -3;
        eagle.Stages[2] = -2;
        void Cast(uint round, uint id, bool miss = false)
        {
            var result = new FightResult { Round = round };
            result.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, new AttackResInfo
            {
                OffenseId = 1, OffenseIndex = 1, DefenseId = 2, DefenseIndex = 1, SkillType = 1, SkillId = id, IsMiss = miss
            }));
            model.ApplyRound(result, catalog);
        }
        Cast(1, 3464);
        var memory = eagle.Copy().Eagle!;
        Check(memory.Count == 4 && memory.Threshold == 130 && memory.Bonus == 60 && memory.Boosts == 2, "首轮按项数锁定阈值和增威");
        Check(memory.Follow(130, false, true) == (120, 0, "") && memory.Follow(129, false, true) == (999, 2, ""), "严格低于阈值，普通固伤上限120");
        Check(memory.Follow(129, true, false) == (0, 0, "") && memory.Follow(129, true, true).Returned.Contains("物防+3"), "末段命中才返还并倒置负面");
        Array.Clear(eagle.Stages);
        eagle.SetKnownPp(1, 0);
        Check(!BattleAdvisor.CanPlan(new BattleSnapshot { State = state, InBattle = true }), "我方连续技不重复出招");
        var forecast = BattleForecast.Build(state, catalog);
        Check(forecast.Outgoing.Contains("困兽固120") && !forecast.Outgoing.Contains("鹰啸"), "零PP续段仅算固伤");
        var board = AdviceBoard.Capture(state, catalog, null, forecast);
        Check(board.Mine[0].Eagle == memory && new[]{true, false}.All(global => CodexBattleAdvisor.Prompt(board, global).Contains("变化招也额耗")), "两路均带专精并保留首轮记忆");
        Cast(2, 3464, true);
        rival.Hp = 129;
        Check(BattleForecast.Build(state, catalog).Outgoing.Contains("困兽固999"), "中段落空后末段按新血线判斩杀");
        Cast(3, 3464);
        Check(eagle.Eagle!.Boosts == 2 && !eagle.Eagle.Continuing(3), "续段不耗增威");
        Cast(4, 3463);
        Cast(5, 3466);
        Check(eagle.Eagle!.Boosts == 1, "变化技能不耗增威");
        Cast(6, 3465);
        Check(eagle.Eagle!.Bonus == 0, "仅计两次威力");
        eagle.Stages[0] = 4;
        Cast(7, 3464, true);
        Check(eagle.Eagle!.Threshold == 50 && eagle.Eagle.Bonus == 0 && eagle.Eagle.Follow(49, true, true) == (999, 2, ""), "首轮落空不重置，续段独立判断");
        HarpyEagleRules.EndMatchup(eagle, rival);
        Check(eagle.Eagle == null, "退场清除连招");
    }

    private static BattleState NewBattle()
    {
        var state = new CombatModel().State;
        state.Bar = CombatBar.From(17);
        state.Round = 4;
        state.MyActiveIndex = state.RivalActiveIndex = 1;
        return state;
    }

    private static SpiritState Pet(int index, uint species, ushort hp, params ushort[] skills)
    {
        var pet = new SpiritState { Index = index, Id = species, Hp = hp, MaxHp = 500, Level = 100 };
        for (int slot = 0; slot < skills.Length; slot++)
        {
            pet.SkillIds[slot] = skills[slot];
            pet.SetKnownPp(slot, 3);
        }
        return pet;
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}

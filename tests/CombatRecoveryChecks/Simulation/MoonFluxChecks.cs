using MxClient.Core.Combat;

internal static class MoonFluxChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool,string> check)
    {
        SimPet isis = new(3219, 100, [3378, 3379, 3380, 3382], 320, 800, 91,
            Panel: new(300, 350, 450, 350), Pp: [3, 5, 5, 5]);
        SimPet idle = new(3229, 3000, [1097, 551], 250, 3000,
            Panel: new(320, 320, 320, 320));
        SimPet iceTarget = idle with { Species = 2368 };

        BattleSimulation Game(SimPet[] mine, SimPet[] rival, Action<BattleState>? setup = null,
            int field = 0, bool first = true, int[]? misses = null)
        {
            var board = BattleLab.Load(new([], mine, rival, Weather: field, WeatherLeft: 6), catalog);
            setup?.Invoke(board);
            return new BattleSimulation(catalog, board,
                new SimLine("伊西希斯规则", [], MissMine: misses) { ReplayFirst = first });
        }

        var clean = Game([isis], [idle]).Play(3378, 551);
        check(clean.Mine.Hp[0] == 500 && clean.Mine.Pp.SequenceEqual([2, 5, 5, 5]),
            "雪域誓约没有异常负面时仅回复50%最大精力，不回PP");
        var oath = Game([isis], [iceTarget], setup: state =>
        {
            var pet = state.MyActive!;
            pet.Buffs.Add(new BuffInfo(5, 1, 0));
            pet.Stages[2] = -1;
        });
        var purified = oath.Play(3378, 551);
        check(purified.Mine.Hp[0] == 600 && purified.Mine.Pp.SequenceEqual([4, 7, 7, 7]) &&
            purified.Mine.Stages[2] == 0 && oath.State.MyActive!.Buffs.Count == 0 &&
            purified.Field == 3 && oath.State.WeatherLeft == 7,
            "雪域誓约先按异常和负面各一项回血与回PP，再净化并召唤七回合冰雹");

        var snow = oath.Play(3379, 1097);
        // The selected move already paid one PP before the faster freeze and group drain.
        check(snow.Mine.Hp[0] == 604 && snow.Rival.Pp[0] == 3 && snow.Rival.Pp[1] == 38 &&
            oath.State.WeatherLeft == 4, "五层望月消耗至四层，提示回血四点并召唤四回合冰雹");

        var snowyExit = Game([isis, idle], [iceTarget]);
        snowyExit.Play(3378, 551);
        snowyExit.Play(-2, 551);
        snowyExit.Play(-1, 551);
        var lowMoon = snowyExit.Play(3379, 1097);
        check(lowMoon.Mine.Hp[0] == 501 && snowyExit.State.WeatherLeft == 1 &&
            lowMoon.Rival.Pp[0] == 2,
            "冰雹中退场后重置为两层望月，重新施放擎琼引雪消耗至一层并额外群删");
        var clearExit = Game([isis, idle], [iceTarget]);
        clearExit.Play(3378, 551);
        clearExit.State.WeatherId = 0;
        clearExit.State.WeatherEndRound = 0;
        clearExit.Play(-2, 551);
        clearExit.Play(-1, 551);
        var noMoon = clearExit.Play(3379, 1097);
        check(noMoon.Mine.Hp[0] == 500 && noMoon.Field == 0 && noMoon.Rival.Pp[0] == 3,
            "无冰雹退场后望月清空，擎琼引雪不召天气且仅删一次PP");

        var toxic = Game([isis with { Hp = 400, Skills = [551], Pp = [3] }], [idle], setup: state =>
        {
            state.MyActive!.Buffs.Add(new BuffInfo(5, 1, 0));
        });
        check(toxic.Play(551, 551).Mine.Hp[0] == 500, "血脉将中毒的八分之一精力损失转为等量回复");
        var dormant = Game([isis with { Hp = 400, Skills = [551], Pp = [3], Talent = 0 }], [idle], setup: state =>
        {
            state.MyActive!.Buffs.Add(new BuffInfo(5, 1, 0));
        });
        check(dormant.Play(551, 551).Mine.Hp[0] == 300, "未觉醒血脉时中毒仍扣除精力");

        var missed = Game([isis], [idle], misses: [1]).Play(3380, 551);
        check(missed.Rival.Hp[0] == 3000 && missed.Rival.Pp[1] == 39 &&
            missed.Mine.Pp[0] == 3, "云行月涌未命中时不前置固伤、不删回PP");
        var guaranteed = Game([isis], [idle], misses: [1], setup: state =>
        {
            state.MyActive!.Buffs.Add(new BuffInfo(5, 1, 0));
        }).Play(3380, 551);
        check(guaranteed.Rival.Hp[0] < 2935 && guaranteed.Rival.Pp[1] == 36 &&
            guaranteed.Mine.Pp[0] == 4, "自身有异常时云行月涌必中，前置固伤计入异常并删三回一");

        var blossom = Game([isis with { Hp = 400 }, idle with { Hp = 2000 }], [idle]);
        int basePriority = blossom.Initiative(true, 3379);
        var spreadHeal = blossom.Play(3382, 551);
        check(spreadHeal.Mine.Hp.SequenceEqual([460, 2060]) &&
            blossom.Initiative(true, 3379) == basePriority + 1,
            "霜华绽放按当前精力的15%群疗，并使下次主动威力技能先手加一");
        blossom.Play(3379, 551);
        check(blossom.Initiative(true, 3379) == basePriority,
            "霜华绽放的先手加成只生效一次");

        SimPet executioner = idle with { Hp = 100, Skills = [1666] };
        var rebirth = Game([isis with { Skills = [551], Pp = [3] }, idle], [executioner], first: false);
        var rescued = rebirth.Play(551, 1666);
        check(rescued.Mine.Hp[0] >= 200 && rebirth.State.MyActive!.Buffs.Any(b => b.Id == 10),
            "血脉首次受致命伤害至少回复200并诅咒自身");
        check(rebirth.Play(551, 1666).Mine.Hp[0] == 0,
            "盈亏流转的复活全局只触发一次");
    }
}

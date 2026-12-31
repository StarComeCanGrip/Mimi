using MxClient.Core.Combat;

internal static class DragonflyChaiChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool, string> check)
    {
        var chai = new SimPet(3443, 300, [3992, 512, 3991, 3022], 334, 637, 90,
            Panel: new(264, 370, 559, 460), Pp: [3, 3, 3, 3]);
        var par = new SimPet(2528, 2000, [1992, 437, 1993, 1097], 258, 2000,
            Panel: new(273, 584, 444, 428));
        BattleSimulation Build(ChaiKeExpression expression, bool talent = true, bool miss = false,
            ushort hp = 2000, bool guard = true, Action<bool, uint, int>? measure = null)
        {
            var state = BattleLab.Load(new([], [chai with { Talent = (ushort)(talent ? 90 : 0) }],
                [par with { Hp = hp }, par with { Hp = 342 }, par with { Hp = 57 }]), catalog);
            state.MyActive!.Stages[2] = 2;
            if (guard) state.MyActive.GetOrCreateGuard(3991).SetDuration(5);
            return new(catalog, state, new("谜画表情", [], MissMine: miss ? [1] : null)
            {
                ReplayFirst = true,
                ChaiKeRolls = [new(1, true, expression)],
                ObservePower = measure
            });
        }

        int power = 0, noTalentPower = 0;
        var neutral = Build(ChaiKeExpression.Neutral, measure: (_, _, amount) => power = amount);
        var neutralTurn = neutral.Play(3992, 1097);
        var neutralWithNoTalent = Build(ChaiKeExpression.Neutral, talent: false,
            measure: (_, _, amount) => noTalentPower = amount).Play(3992, 1097);
        check(neutral.ChaiKeRolls == (int)ChaiKeExpression.Neutral &&
            neutralTurn.Mine.Stages[4] == 1 && neutralTurn.Mine.Stages[6] == 1 &&
            neutralTurn.Rival.Hp.SequenceEqual([2000 - power - 220, 242, 1]),
            "平淡笑而不拆按150威力、先置100固伤、另段120固伤和后排100结算");
        check(Math.Abs(power - 1.25 * noTalentPower) <= 2 &&
            neutralWithNoTalent.Rival.Hp.SequenceEqual([2000 - noTalentPower - 220, 242, 1]),
            "翱翔只提升翼系威力伤害，平淡固伤和波及维持原值");

        var lethal = Build(ChaiKeExpression.Neutral, hp: 463).Play(3992, 1992);
        check(lethal.Rival.Hp.SequenceEqual([0, 242, 1]) &&
            lethal.Actions.All(action => !action.Contains("敌猎血诅咒")),
            "第40回合血线下平淡笑而不拆击倒帕尔，后排同时掉血");

        var angry = Build(ChaiKeExpression.Angry).Play(3992, 1097);
        check(angry.Mine.Stages[4] == 1 && angry.Rival.Hp[0] < neutralTurn.Rival.Hp[0] &&
            angry.Rival.Hp[1] == 342 && angry.Rival.Pp[1] == neutralTurn.Rival.Pp[1] - 2 &&
            angry.Rival.Pp[2] == neutralTurn.Rival.Pp[2] - 2,
            "生气笑而不拆必暴并群删2，速度只提高一级且没有平淡波及");

        var smile = Build(ChaiKeExpression.Smile).Play(512, 1097);
        check(smile.Mine.Pp.SequenceEqual([4, 2, 4, 4]) && smile.Mine.Stages[5] == 1 &&
            smile.Mine.Hp[0] == 480 && smile.Rival.Hp[1] == 342,
            "谜画的微笑表情对风之打击也生效，除本槽回1PP且疗伤上限180");

        var miss = Build(ChaiKeExpression.Angry, miss: true);
        var missTurn = miss.Play(3992, 1097);
        check(miss.ChaiKeRolls == 0 && missTurn.Mine.Stages[4] == 0 &&
            missTurn.Rival.Hp.SequenceEqual([2000, 342, 57]) &&
            missTurn.Rival.Pp[1] == catalog.Skill(437)!.PpMax,
            "笑而不拆未中只自耗，表情与伤害和删招均不生效");

        var expired = Build(ChaiKeExpression.Angry, guard: false);
        var expiredTurn = expired.Play(3992, 1097);
        check(expired.ChaiKeRolls == 0 && expiredTurn.Mine.Stages[4] == 1 &&
            expiredTurn.Rival.Hp[1] == 342 && expiredTurn.Rival.Hp[0] > neutralTurn.Rival.Hp[0],
            "谜画保护退场后笑而不拆结算基础效果");
    }
}

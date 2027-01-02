using MxClient.Core.Combat;

internal static class OverthrowFaithChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool, string> check)
    {
        const int faith = 1786;
        SimPet troll = new(3297, 652, [faith], 357, Talent: 104,
            Panel: new(155, 322, 474, 304));
        SimPet target = new(2368, 713, [1097], 250, Panel: new(300, 300, 300, 400));

        (BattleSimulation.Turn Turn, int Power, bool Missed) Cast(SimPet opponent, int field,
            bool forceMiss = false, bool boss = false, bool bloodline = false,
            SimPet? loadout = null, int magicStage = 0)
        {
            var pet = loadout ?? troll;
            var caster = bloodline ? pet : pet with { Talent = 0 };
            var state = BattleLab.Load(new([], [caster], [opponent], Weather: field, WeatherLeft: 6), catalog);
            state.MyActive!.Stages[2] = magicStage;
            if (boss) state.CombatType = 2;
            int power = 0;
            var line = new SimLine("颠覆信仰", [], MissMine: forceMiss ? [1] : null)
            {
                RecordedAccuracy = true,
                ReplayFirst = true,
                ObservePower = (mine, id, amount) => { if (mine && id == faith) power += amount; }
            };
            var simulation = new BattleSimulation(catalog, state, line);
            var result = simulation.Play(faith, opponent.Skills[0]);
            return (result, power, result.Actions.Contains("我颠覆信仰未中"));
        }

        // Precision immediately before the skill in R43, R56 and R57.
        // Isolate the move from the photographer's healing and per-hit mitigation.
        foreach (var (round, hp, fixedDamage) in new[] { (43, 672, 12), (56, 713, 0), (57, 524, 56) })
        {
            var (result, power, missed) = Cast(target with { Hp = (ushort)hp, MaxHp = 713 }, 21);
            check(!missed && result.Field == 21 && result.Mine.Stages[2] == 1 &&
                power > 0 && hp - result.Rival.Hp[0] - power == fixedDamage,
                $"颠覆信仰 R{round} 锁场保留，魔攻强化并按受击前已损精力附加固伤");
        }
        var replayLoadout = troll with { Skills = [3642, 3640, faith, 399] };
        var belowCap = Cast(target, 21, bloodline: true, loadout: replayLoadout, magicStage: 2);
        var atCap = Cast(target, 21, bloodline: true, loadout: replayLoadout, magicStage: 3);
        check(belowCap.Turn.Mine.Stages[2] == 3 && atCap.Turn.Mine.Stages[2] == 3 &&
            belowCap.Power == atCap.Power && belowCap.Power > 0,
            "颠覆信仰在四威力招配招中先强化魔攻再算威力，遵守游灵三层上限");

        var locked = Cast(target, 21);
        var summoned = Cast(target, 0);
        var existing = Cast(target, 17);
        var environment = Cast(target, 24);
        check(summoned.Turn.Field == 17 && summoned.Turn.FieldLeft == 5 &&
            summoned.Power > locked.Power && existing.Power == summoned.Power &&
            environment.Turn.Field == 24 && environment.Power == locked.Power,
            "颠覆信仰召唤迷雾五回合，成功才增加本次威力");

        var ghost = Cast(troll with { Skills = [1097] }, 0, bloodline: true);
        var miss = Cast(target, 0, forceMiss: true);
        check(ghost.Missed && ghost.Turn.Rival.Hp[0] == troll.Hp &&
            ghost.Turn.Field == 17 && ghost.Turn.Mine.Stages[2] == 1,
            $"颠覆信仰对幽灵必定未中，保留天气与强化 {ghost.Turn}");
        check(miss.Missed && miss.Turn.Rival.Hp[0] == target.Hp &&
            miss.Turn.Field == 17 && miss.Turn.Mine.Stages[2] == 1,
            $"颠覆信仰普通未中时保留天气与强化 {miss.Turn}");

        var boss = Cast(target, 21, boss: true);
        var faint = Cast(target with { Hp = 30, MaxHp = 713 }, 21);
        check(target.Hp - boss.Turn.Rival.Hp[0] - boss.Power == 200 &&
            faint.Turn.Rival.Hp[0] == 0 && faint.Power == 0,
            "颠覆信仰对首领固定200，固伤击倒时不再结算威力");
    }
}

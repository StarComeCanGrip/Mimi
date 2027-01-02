using MxClient.Core.Combat;

internal static class Stone2456Checks
{
    internal static void Run(CombatCatalog catalog, Action<bool, string> check)
    {
        const int wall = 1838, attackGuard = 1839, cloud = 1841, ravine = 1842, idle = 551;
        SimPet stone = new(2456, 800, [wall, attackGuard, cloud, ravine], 200, 1000,
            Panel: new(650, 350, 200, 200), Pp: [1, 0, 5, 4]);
        SimPet target = new(3229, 2000, [idle, ravine], 300, Panel: new(300, 250, 300, 300));
        SimPet reserve = target with { Hp = 600, MaxHp = 1600, Skills = [idle] };
        BattleState Board(int field = 0, SimPet? user = null, SimPet[]? foes = null) =>
            BattleLab.Load(new([], [user ?? stone, reserve], foes ?? [target, reserve], Weather: field, WeatherLeft: 7), catalog);
        BattleSimulation Game(BattleState board, bool first = true, Action<bool, uint, int>? power = null) =>
            new(catalog, board, new("混沌石王", []) { ReplayFirst = first, ObservePower = power });

        check(catalog.Skill(wall) is { Speed: 15, PpMax: 2 } &&
            catalog.Skill(cloud)?.PpMax == 12 && catalog.Skill(ravine)?.PpMax == 12,
            "混沌石王磐岩坚壁先手+15且上限2PP，破云和孤壑上限12PP");

        var dry = Board();
        dry.Round = 1;
        dry.SimHistory = new(null, false, 1, 1, idle, false) { Round = 1 };
        int earlyPower = 0, latePower = 0;
        var early = Game(dry, power: (own, id, hit) => { if (own && id == cloud) earlyPower = hit; })
            .Play(cloud, idle);
        var late = Game(Board(), false, (own, id, hit) => { if (own && id == cloud) latePower = hit; })
            .Play(cloud, idle);
        check(earlyPower > latePower && early.Mine.Stages[0] == 1 && early.Mine.Stages[4] == -1 &&
            early.Rival.Pp[0] == 37 && early.Mine.Pp.Take(4).SequenceEqual([1, 0, 4, 4]),
            $"破云先手强化物攻再打威力，防御姿态降速，删除最近使用招式，不回PP {early}");
        check(latePower > 0 && target.Hp - late.Rival.Hp[0] - latePower == 100 &&
            late.Mine.Stages[0] == 0 && late.Rival.Pp[0] == 37 &&
            late.Mine.Pp.Take(4).SequenceEqual([1, 0, 5, 5]),
            $"破云后手追加已损精力一半的固伤 {late}");
        var empty = Game(Board(user: stone with { Pp = [1, 0, 1, 4] }),false).Play(cloud, idle);
        check(empty.Mine.Pp.Take(4).SequenceEqual([1, 0, 0, 4]), "破云本次使用后耗尽时跳过整组回PP");

        var meteor = Board(18, foes: [target, reserve, reserve with { Hp = 800, MaxHp = 1000 }]);
        meteor.MyActive!.GetOrCreateGuard(attackGuard).Turns = 5;
        int meteorPower = 0;
        var splash = Game(meteor, power: (own, id, hit) => { if (own && id == cloud) meteorPower = hit; })
            .Play(cloud, idle);
        check(meteorPower > 240 && splash.Rival.Hp[1] == 600 && splash.Rival.Hp[2] == 560 &&
            splash.Rival.Pp[0] == 39 && splash.Mine.Stages[4] == 0,
            $"攻击姿态破云不降速，陨石只波及当前精力最高的场下宠物且上限240 {splash}");

        var defense = Board();
        defense.RivalActive!.Stages[4] = 1;
        defense.RivalActive.Stages[2] = 5;
        defense.RivalActive.Stages[3] = -2;
        defense.RivalActive.StageLockTurns = 3;
        defense.RivalActive.ImmuneDebuff = true;
        var cleared = Game(defense).Play(ravine, idle);
        check(cleared.Rival.Hp[0] == 1775 && cleared.Rival.Stages[4] == 0 &&
            cleared.Rival.Stages[2] == 0 && cleared.Rival.Stages[3] == -2 &&
            cleared.Rival.Pp.Take(2).SequenceEqual([35, 9]),
            $"孤壑按清除前强化速度计固伤，防御姿态强制清正强化并按上限3删PP {cleared}");

        var attacking = Board();
        attacking.MyActive!.GetOrCreateGuard(attackGuard).Turns = 5;
        attacking.MyActive.Stages[0] = 3;
        attacking.MyActive.Stages[2] = -4;
        attacking.RivalActive!.Stages[2] = 2;
        var additional = Game(attacking).Play(ravine, idle);
        check(additional.Rival.Hp[0] == 1670 && additional.Rival.Stages[2] == 2 &&
            additional.Rival.Pp.Take(2).SequenceEqual([38, 12]),
            $"攻击姿态孤壑按自身正负强化绝对值追加固伤并封顶180 {additional}");
        var boss = Board();
        boss.CombatType = 2;
        var bossHit = Game(boss).Play(ravine, idle);
        check(bossHit.Rival.Hp[0] == 1800, $"孤壑对首领固定200，跳过慢速追加60 {bossHit}");

        var timed = Game(Board(user: stone with { Skills = [idle, attackGuard, cloud, ravine], Pp = [40, 0, 5, 4] }));
        var first = timed.Play(ravine, idle);
        var second = timed.Play(idle, idle);
        var third = timed.Play(idle, idle);
        var fourth = timed.Play(idle, idle);
        check(first.Rival.Pp[0] == 38 && second.Rival.Pp[0] == 36 &&
            third.Rival.Pp[0] == 34 && fourth.Rival.Pp[0] == 33,
            "碎岩按自然回合覆盖施放当回合和之后两回合");
        var stoneSkill = Game(Board()).Play(ravine, ravine);
        check(stoneSkill.Rival.Pp[1] == 11, "碎岩对石系技能不追加PP消耗");

        var restored = Board();
        restored.Round = 4;
        restored.MyActiveIndex = 2;
        restored.SimHistory = new(new(null, true, 1, 1, ravine, false) { Round = 1 }, true, 1, 1, -2, false) { Round = 2 };
        var extended = Game(restored);
        var persisted = extended.Play(idle, idle);
        var transferred = extended.Play(idle, -2);
        var clearedOnReturn = extended.Play(idle, -1);
        var normal = extended.Play(idle, idle);
        check(persisted.Rival.Pp[0] == 38 && normal.Rival.Pp[0] == 37,
            $"碎岩历史恢复识别石王提前离场，目标离场再上场时取消标记 {transferred} {clearedOnReturn}");
        var expired = Board();
        expired.Round = 4;
        expired.SimHistory = new(null, true, 1, 1, ravine, false) { Round = 1 };
        var past = Game(expired).Play(-2, idle);
        check(past.Rival.Pp[0] == 39, "碎岩历史过期后，石王离场不会重新激活标记");
    }
}

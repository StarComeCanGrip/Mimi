using MxClient.Core.Combat;

internal static class BattleMarkChecks
{
    internal static void Run()
    {
        CheckTimeout("加鲁鲁导弹", CheckMissiles);
        (uint Species, ushort Talent, ushort[] Skills)[] cases =
        [
            (3116, 50, [3112, 3113, 3114, 3115]), (3409, 128, [3915, 3916, 3917, 3918, 3919]),
            (3316, 0, [3694, 3695, 3696, 3697, 3698]), (3266, 98, [3494, 3495, 3496, 3497, 3498]),
            (3220, 92, [3383, 3384, 3385, 3386, 3387]), (3338, 114, [3744, 3745, 3746, 3747, 3748]),
            (3226, 88, [3402, 3403, 3404, 3405, 3410]), (2930, 0, [2622]), (2585, 0, [2103, 2104]),
            (3448, 0, [4004, 4004, 4004, 4002, 4003]), (3447, 0, [3998, 3998, 4000, 3997, 3999]),
            (3431, 0, [3984, 3985, 3986]), (3380, 123, [3846, 3847, 3848, 3849]),
            (2768, 23, [2412, 2415]), (3039, 44, [2939, 2940, 2941]), (2829, 0, [2509]),
            (3345, 0, [3761, 3762]), (2665, 0, [2379, 2380, 2381]), (2030, 27, [2564, 2565]),
            (3219, 91, [3378, 3379, 3380, 3381, 3382]), (2980, 35, [2710, 2711, 2712, 2713]),
            (3244, 95, [3452, 3453, 3454]), (3432, 131, [3968, 3969, 3970, 3971]),
            (3422, 132, [3938, 3939, 3940, 3941]), (3423, 132, [3938, 3939, 3940, 3941]),
            (3406, 0, [3907, 3908, 3909, 1112]), (3092, 46, [3045, 3016, 3046, 3047]),
            (3309, 110, [3678]), (3355, 117, [3790, 3791, 3792, 3793]), (3308, 107, [3673]),
            (3277, 101, [3598, 3599, 3600, 3601, 3602]), (2900, 115, [3768, 3769, 3770, 3771]),
            (3238, 94, [3438, 3439, 3440, 3441]), (3297, 104, [3639, 3640, 3641, 3642]),
            (3306, 0, [3665, 3666, 3667, 3668]), (2675, 0, [2150, 2151, 2152]), (3141, 0, [3188, 3189])
        ];
        foreach (var pet in cases)
            CheckTimeout($"宠物 {pet.Species}", () => CheckRounds(pet.Species, pet.Talent, pet.Skills));
        Console.WriteLine($"{cases.Length} 种宠物，{cases.Sum(pet => pet.Skills.Length) * 2} 个回合及重复回包结算通过");
    }

    private static void CheckTimeout(string name, Action check)
    {
        if (!Task.Run(check).Wait(TimeSpan.FromSeconds(5)))
            throw new TimeoutException($"{name} 结算超时");
    }

    private static FightResult Frame(CombatModel model, uint round, uint skill, bool miss = false)
    {
        var frame = new FightResult { Round = round, Spirit0Uid = model.MyUin, Spirit1Uid = model.RivalUin,
            CombatResInfo = new CombatResultInfo { CanCombat = 1 } };
        var attack = new AttackResInfo { OffenseId = model.RivalUin, OffenseIndex = 1, DefenseId = model.MyUin,
            DefenseIndex = 1, SkillType = 1, SkillId = skill, IsMiss = miss };
        if (!miss) attack.AttackAffects.Add(new AttackAffect { Id = model.MyUin, Index = 1, HpVar = new HpVar(1, -10, 390) });
        frame.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, attack));
        return frame;
    }

    private static void CheckMissiles()
    {
        var model = new CombatModel();
        model.State.MyUin = 1001;
        model.State.RivalUin = 2002;
        model.State.MyActiveIndex = model.State.RivalActiveIndex = 1;
        model.MySpirits.Add(new SpiritState { Id = 3380, Index = 1, Hp = 400, MaxHp = 500 });
        model.RivalSpirits.Add(new SpiritState { Id = GaruruMissileMechanics.Species, Index = 1, Hp = 400,
            MaxHp = 500, TalentId = GaruruMissileMechanics.Talent, TalentLevel = 1 });
        var missiles = new GaruruMissileMechanics(model);
        missiles.Begin();
        uint round = 0;
        void Observe(uint skill, int ammo, int axes, int spent, int phase, int? maxPhase = null, bool miss = false)
        {
            var frame = Frame(model, ++round, skill, miss);
            var expected = new GaruruMissileMechanics.Readout(ammo, ammo, axes, axes, spent, spent, true, phase, maxPhase ?? phase);
            for (int repeat = 0; repeat < 2; repeat++)
            {
                missiles.ObserveRound(frame, null);
                var actual = missiles.Read(model.RivalUin, 1);
                if (actual != expected) throw new InvalidOperationException($"加鲁鲁第{round}回合预期 {expected}，实际 {actual}");
            }
        }
        Observe(GaruruMissileMechanics.Guard, 30, 1, 0, 0);
        Observe(GaruruMissileMechanics.Axe, 30, 1, 0, 0, miss: true);
        Observe(GaruruMissileMechanics.Axe, 28, 0, 2, 0);
        Observe(GaruruMissileMechanics.Freeze, 28, 0, 2, 0);
        Observe(GaruruMissileMechanics.ColdStore, 24, 0, 6, 1);
        Observe(GaruruMissileMechanics.ColdStore, 18, 1, 5, 2);
        Observe(GaruruMissileMechanics.ColdStore, 10, 2, 6, 0);
        Observe(GaruruMissileMechanics.ColdStore, 6, 3, 3, 1);
        Observe(GaruruMissileMechanics.ColdStore, 0, 3, 2, 2);
        Observe(GaruruMissileMechanics.ColdStore, 0, 3, 2, 0, 2);
        Observe(101, 0, 3, 2, 0, 2);
        Console.WriteLine("加鲁鲁战斧命中与未命中、耗弹兑换、冷库循环和零弹候选通过");
    }

    private static void CheckRounds(uint species, ushort talent, ushort[] skills)
    {
        var model = new CombatModel();
        var rules = new CombatRules(model);
        var broadcast = new BattleBroadcast();
        var start = new StartResponse { CombatType = 17, CanCombat = 1 };
        start.MyInfo.Id = 10000001;
        start.RivalInfo.Id = 10000002;
        start.MyInfo.CIndex = start.RivalInfo.CIndex = 1;
        start.MyInfo.Spirits.Add(new SpiritInfo { Id = 3380, Index = 1, Level = 100, CurHp = 400, MaxHp = 500 });
        start.MyInfo.Talents.Add(new TalentInfo(123, 1));
        var rival = new SpiritInfo { Id = species, Index = 1, Level = 100, CurHp = 400, MaxHp = 500 };
        foreach (ushort skill in skills.Distinct().Take(4)) rival.Skills.Add(new SpiritSkillInfo(skill, 10, 0));
        start.RivalInfo.Spirits.Add(rival);
        start.RivalInfo.Talents.Add(new TalentInfo(talent, 1));
        CombatRound.Start(model, rules, broadcast, start);
        foreach (bool miss in new[] { false, true })
        foreach (ushort skill in skills)
        {
            CombatRound.Ready(model, rules, broadcast, null, Environment.TickCount64);
            var frame = Frame(model, model.Round + 1, skill, miss);
            if (!CombatRound.Settle(model, rules, broadcast, frame, null, null) || model.Round != frame.Round)
                throw new InvalidOperationException($"宠物 {species} 技能 {skill} 未完成结算");
            CombatRound.Settle(model, rules, broadcast, frame, null, null);
        }
    }
}

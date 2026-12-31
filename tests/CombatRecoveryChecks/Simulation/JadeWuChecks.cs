using MxClient.Core.Combat;

internal static class JadeWuChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool, string> check)
    {
        SimPet queen = new(3152, 2000, [3309, 3310, 3298, 1768], 350, Talent: 81);
        SimPet wu = new(3316, 2000, [3694, 3695, 3696, 551], 350, Talent: 108);
        SimPet neutral = new(2941, 3000, [551, 1097], 250);
        SimPet lethal = neutral with { Skills = [1768, 1097], Speed = 400 };

        BattleSimulation Game(SimPet[] mine, SimPet[] rival, Action<BattleState>? setup = null)
        {
            var state = BattleLab.Load(new([], mine, rival), catalog);
            setup?.Invoke(state);
            return new(catalog, state, new("翡翠皇后与乾坤武圣", []));
        }

        var immunity = Game([queen], [wu]);
        foreach (byte status in new byte[] { 1, 2, 4, 7, 8, 11, 13 })
            check(AdviceControl.Immune(immunity.State.MyActive!, status, 0), $"翡翠皇后常驻免疫异常 {status}");
        check(AdviceControl.Immune(immunity.State.RivalActive!, 8, 0) &&
            !AdviceControl.Immune(immunity.State.RivalActive!, 4, 0), "乾坤武圣常驻免疫恐惧，仍可被冰冻");

        var queenGuard = Game([queen with { Hp = 300, MaxHp = 2000 }], [neutral],
            state => state.MyActive!.Stages[3] = -2);
        int queenPriority = queenGuard.Initiative(true, 3310);
        var guard = queenGuard.Play(3309, 551);
        check(guard.Mine.Hp[0] == 1500 && guard.Mine.Stages[1] == 1 && guard.Mine.Stages[3] == 1 &&
            queenGuard.State.MyActive!.ImmuneDebuff && queenGuard.Initiative(true, 3310) == queenPriority + 1,
            "举棋若定净化、恢复六成精力、提升双防及变化技能先手");
        check(guard.Rival.Pp[0] == catalog.Skill(551)!.PpMax - 3 &&
            guard.Rival.Pp[1] == catalog.Skill(1097)!.PpMax - 2,
            "举棋若定起手删除对手所有变化技能各两点PP");

        var checkered = queenGuard.Play(3310, 551);
        check(checkered.Mine.Shield == 50 && checkered.RivalLoss == 40 &&
            checkered.FieldLeft == guard.FieldLeft, "沃土中棋布错峙首回合造成一段固伤、刷新护盾、延长环境一回合");
        var follow = queenGuard.Play(3309, 551);
        check(follow.RivalLoss > 0 && follow.Mine.Pp[1] == checkered.Mine.Pp[1],
            "棋布错峙在后续主动选择变化技能时继续结算固伤，无额外棋布错峙PP消耗");

        var exits = Game([queen, neutral], [neutral, neutral]);
        var leave = exits.Play(-2, 551);
        check(leave.Mine.Active == 2 && leave.Rival.Active == 2 && leave.Mine.Shield == 100,
            "翡翠皇后主动换下时驱逐对手并为接替队友提供护盾");
        for (int attempt = 2; attempt <= 4; attempt++)
        {
            int previous = exits.Play(-1, 551).Rival.Active;
            int current = exits.Play(-2, 551).Rival.Active;
            check((current != previous) == (attempt <= 3), $"血脉全局最多驱逐三次，验证第{attempt}次换下");
        }

        var fallen = Game([queen with { Hp = 1, MaxHp = 2000 }, neutral], [lethal,neutral]);
        var knockout = fallen.Play(1768,1768);
        check(knockout.Mine.Hp[0]==0 && knockout.Rival.Active==2 &&
            fallen.Play(-2,0).Mine.Shield==100, "引离战术阵亡时驱逐，补位时仅给接替者一次护盾");

        var forced = Game([queen,neutral],[neutral with { Skills=[1457] },neutral], state=>{
            var pet=state.MyActive!;
            pet.FieldStatusKnown=pet.ImmuneDebuff=true;
            pet.ImmuneStatus=32768;
        });
        var displaced=forced.Play(1768,1457);
        check(displaced.Mine.Active==2 && displaced.Rival.Active==1 && displaced.Mine.Shield==0,
            "翡翠皇后被迫换下不触发引离战术，不反踢或赠盾");
        var noBlood=Game([wu with { Hp=1,MaxHp=2000,Talent=0 }],[lethal]);
        check(noBlood.Play(551,1768).Mine.Hp[0]==0,"未觉醒诸武空相时不触发保命");

        var scent=Game([queen with {Skills=[1948]}],[neutral],
            state=>state.RivalActive!.Stages[0]=2).Play(1948,551);
        check(scent.Mine.Stages[1]==1 && scent.Mine.Stages[3]==1 && scent.Rival.Stages[0]==0 &&
            scent.Rival.ControlLeft>0 && scent.RivalLoss>0,"香气弥漫先控、强化双防并重置对手正强化");

        var candle = Game([queen with { Pp = [2, 5, 5, 5] }, neutral with { Hp = 800, MaxHp = 3000 }],
            [neutral]).Play(3298, 551);
        check(candle.Mine.Hp[1] == 900 && candle.RivalLoss > 100 &&
            candle.Mine.Pp.SequenceEqual([3, 6, 4, 6]),
            "玉烛调和无可净化项目时造成额外固伤、治疗存活队友并回复其他技能PP");

        var block = Game([wu with { Hp = 500, MaxHp = 2000 }, neutral], [queen, neutral],
            state => state.MyActive!.Stages[0] = -2);
        var blocked = block.Play(3694, -2);
        check(blocked.Mine.Active == 1 && blocked.Rival.Active == 2 && blocked.Mine.Hp[0] == 1500 &&
            blocked.Mine.Stages[0] == 0 && blocked.Mine.Guards.Length > 0,
            "涤尘净心净化、回复一半精力并与当回合翡翠皇后的驱逐交互");

        var clutch = Game([wu with { Hp = 2, MaxHp = 2000 }], [lethal]);
        check(clutch.Play(551, 1768).Mine.Hp[0] == 1, "乾坤武圣全局首次受到致命伤保留一点精力");
        check(clutch.Play(551, 1768).Mine.Hp[0] == 0, "乾坤武圣第二次受到致命伤时正常阵亡");

        var demon = Game([wu, neutral], [neutral, neutral]);
        int basePriority = demon.Initiative(true, 3695);
        demon.Play(551, -2);
        check(demon.Initiative(true, 3695) == basePriority, "魔障附在换下的对手身上");
        var returnTurn = demon.Play(551, -1);
        check(returnTurn.Rival.Stages[1] == -1 && demon.Initiative(true, 3695) == basePriority + 3,
            "魔障目标重新登场降低物防，威光赫奕累计获得三点先手");
        var consume = demon.Play(3696, 1097);
        check(consume.RivalLoss > 0 && demon.Initiative(true, 3695) == basePriority &&
            consume.Rival.Pp[0] == returnTurn.Rival.Pp[0] - 2,
            "主动威力技能命中魔障目标后删除全技能PP并清除魔障");

        var zhan = Game([wu with { Hp = 500, MaxHp = 2000 }], [neutral]);
        zhan.Play(551, 551);
        zhan.Play(551, 551);
        check(zhan.Play(3694, 551).Mine.Hp[0] > 1500,
            "主动行动两次累积斩业之力，并提升涤尘净心的精力回复");

        SimPet clear = wu with { Skills = [3694, 3697], Hp = 500, MaxHp = 2000,
            Panel = new(400, 320, 320, 320) };
        SimPet idle = neutral with { Skills = [] };
        var pry = Game([clear], [idle], state => state.RivalActive!.Stages[0] = 3).Play(3697, 0);
        check(pry.RivalLoss == 60 && pry.Mine.Hp[0] == 560 && pry.Rival.Stages[0] == 0,
            "般若澄明按基础物攻造成固伤、等量回复并清除达标的正面强化");

        var skin = Game([clear], [queen with { Talent = 52, Skills = [] }]).Play(3697, 0);
        check(skin.RivalLoss * 2 == pry.RivalLoss, "翡翠皇后的坚硬皮肤将受到的固伤减半");

        SimPet thunder = wu with { Skills = [3694, 3698], Pp = [2, 5] };
        var clap = Game([thunder], [neutral with { Pp = [5, 5] }]).Play(3698, 551);
        check(clap.RivalLoss > 0 && clap.Mine.Pp.Take(2).SequenceEqual([3, 4]) &&
            clap.Rival.Pp.Take(2).SequenceEqual([3, 4]),
            "双方已携带技能均有PP时，一默如雷删除对手各技能一PP并回复自身其他技能一PP");
    }
}

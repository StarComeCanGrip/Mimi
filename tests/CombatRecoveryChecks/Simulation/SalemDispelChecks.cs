using MxClient.Core.Combat;

internal static class SalemDispelChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool,string> check)
    {
        SimPet salem = new(3362,400,[3811,3814,3812,3810],310,MaxHp:1000,Talent:118,
            Pp:[4,1,3,4],Panel:new(160,300,400,350));
        SimPet dispel = new(3406,550,[3909,3907,3908,101],310,MaxHp:1000,
            Panel:new(600,300,600,350));
        SimPet rival = new(3159,700,[101,591,1343,437],250,MaxHp:700,
            Panel:new(300,100,350,100));
        BattleState Board(SimPet mine,SimPet foe) => BattleLab.Load(new([],[mine],[foe]),catalog);
        BattleSimulation Game(BattleState board,bool first=true) =>
            new(catalog,board,new("璇花打嗝",[]) {ReplayFirst=first});

        check(BattleSimulation.HasDedicatedRule(3811) && BattleSimulation.HasDedicatedRule(3909),
            "璇花点韶与打嗝震均有专用结算");

        var salemBoard=Board(salem,rival);
        salemBoard.RivalActive!.Charmed=true;
        var flower=Game(salemBoard);
        var sung=flower.Play(3811,101);
        check(sung.Mine.Hp[0]==827 && sung.RivalLoss==120 && sung.Mine.Pp is [5,3,5,6] &&
            flower.State.MyActive is {Chorus:1,Melody:1} && !flower.State.RivalActive!.Charmed &&
            sung.Mine.Guards.Contains(5), $"璇花先歌解除魅惑，回全槽 PP，叠旋律，造成 120 固伤并开启五回合防控 ({sung.Mine}, 敌掉{sung.RivalLoss}, 歌{flower.State.MyActive!.Chorus}旋律{flower.State.MyActive.Melody}, 敌魅惑{flower.State.RivalActive!.Charmed}, 防控{string.Join(',',sung.Mine.Guards)})");
        check(flower.Initiative(false,101)==(catalog.Skill(101)!.Speed+1)/2 &&
            flower.Initiative(false,591)==catalog.Skill(591)!.Speed,"璇花仅将记录技能的先手值减半并向上取整");

        var boosted=Board(salem,rival);
        boosted.MyActive!.Chorus=2;
        boosted.RivalActive!.Charmed=true;
        boosted.MyActive.GetOrCreateGuard(3811).SetDuration(4);
        check(Game(boosted).Play(3811,101).RivalLoss==200,"璇花防控内先手攻击魅惑目标，提升本次固伤四分之一");
        var slowFlower=Game(boosted,first:false).Play(3811,101);
        check(slowFlower.RivalLoss==160 && slowFlower.Mine.Pp[0]==4,
            "璇花防控内后手攻击魅惑目标，返还所用技能一 PP");

        var restored=Board(salem,rival);
        restored.Round=2;
        var before=ExperienceBoard.Capture(restored);
        restored.SimHistory=BattleSimulation.RecordedEvents([new(2,before,
            [new("Mine",1,"Skill",1,3811),new("Rival",1,"Skill",1,101)],before)]);
        check(Game(restored).Initiative(false,101)==(catalog.Skill(101)!.Speed+1)/2,
            "璇花从回放恢复后手施放的记录技能");

        var opening=Game(Board(dispel,rival));
        var belch=opening.Play(3909,437);
        check(belch.RivalLoss==300 && belch.Mine.Hp[0]==750 && belch.Mine.ControlLeft==0 &&
            belch.Rival.Pp[0]==catalog.Skill(101)!.PpMax-1,
            "打嗝震独立结算 150 物理和 150 魔法固伤，先回 20% 再按血线群删，免疫后手睡眠");

        var atThreshold=Board(dispel,rival);
        atThreshold.MyActive!.Hp=500;
        var exactly=Game(atThreshold).Play(3909,101);
        check(exactly.Mine.Hp[0]==700 && exactly.Rival.Pp[1]==catalog.Skill(591)!.PpMax,
            "打嗝震回复至恰好 70% 时无群删");

        var corrected=Game(Board(dispel,rival)).Play(3909,1343);
        check(corrected.Mine.Hp[0]==900 && corrected.Mine.Stages[3]==3 && corrected.Mine.Stages[2]==1,
            "打嗝震反转后手的实际降强，补回复并提升一级魔攻");

        var greedy=Board(dispel,rival);
        greedy.MyActive!.Stages[6]=-1;
        var locked=Game(greedy).Play(3907,101);
        check(locked.Mine.Stages[6]==1 && locked.Field==13 && locked.FieldLeft==6 &&
            locked.Mine.Guards.Contains(6), $"贪吃先净化负闪避再锁定并加一级，首回合显示完整六回合血月和防控 ({locked})");

        var execute=Board(dispel,rival);
        execute.RivalActive!.Hp=400;
        var chain=Game(execute);
        check(chain.Play(3909,101).Rival.Hp[0]==100,"打嗝震首段只结算常规伤害");
        var execution=chain.Play(101,101);
        check(execution.Rival.Hp[0]==0 && execution.Actions.Contains("打嗝震续段"),
            "变化招解锁打嗝震，下一轮可同时使用其他主动招并斩杀 100 血目标");

        var replay=Board(dispel,rival);
        replay.Round=5;
        replay.RivalActive!.Hp=100;
        var observed=ExperienceBoard.Capture(replay);
        replay.SimHistory=BattleSimulation.RecordedEvents([new(5,observed,
            [new("Mine",1,"Skill",1,3909),new("Rival",1,"Skill",1,101)],observed)]);
        check(Game(replay).Play(101,101).Rival.Hp[0]==0,"打嗝震从回放恢复已解锁的续段");
    }
}

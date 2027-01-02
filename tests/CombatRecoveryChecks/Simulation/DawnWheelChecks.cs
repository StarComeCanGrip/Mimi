using MxClient.Core.Combat;

internal static class DawnWheelChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool, string> check)
    {
        SimPet rabbit = new(3317, 2000, [3699, 3700, 3701, 551], 350, Talent: 109);
        SimPet neutral = new(2368, 3000, [232, 1097], 250);
        SimPet reserve = neutral with { Hp = 1800, MaxHp = 3000 };
        BattleSimulation Game(SimPet[] mine, SimPet[] rival, SimLine? line = null,
            int field = 0, Action<BattleState>? setup = null)
        {
            var state = BattleLab.Load(new([], mine, rival, Weather: field, WeatherLeft: 7), catalog);
            setup?.Invoke(state);
            return new(catalog, state, line ?? new("时轮机制", []) { RecordedAccuracy = true });
        }

        int cheerPp = catalog.Skill(551)!.PpMax;
        var leading = Game([rabbit], [neutral]).Play(551, 1097);
        check(leading.Mine.Pp[3] == cheerPp - 1 && leading.Rival.Pp[1] == 4,
            "流光转瞬首发不额外消耗主动技能PP");

        var switching = Game([reserve, rabbit], [neutral], new("流光换入", [])
        { ReplayFirst = true, RecordedAccuracy = true }, setup: state => state.RivalActive!.Stages[2] = 2);
        var entered = switching.Play(-2, 1097);
        check(entered.Mine.Active == 2 && entered.Rival.Pp[1] == 3 && entered.Rival.Stages[2] == 0,
            "流光转瞬换入当回合使对手变化技能额外耗1PP并重置唯一正面强化");
        var sharedCost = switching.Play(551, 1097);
        check(sharedCost.Mine.Pp[3] == cheerPp - 2 && sharedCost.Rival.Pp[1] == 1,
            "流光转瞬在场时双方主动技能额外消耗1PP");

        var handingOff = Game([rabbit, reserve], [neutral], setup: state =>
        {
            state.MyActive!.Stages[0] = 3;
            state.MyActive.Stages[3] = 2;
            state.MyActive.Stages[4] = -1;
        });
        var departure = handingOff.Play(-2, 1097);
        check(departure.Mine.Active == 2 && departure.Mine.Stages[0] == 1 &&
            departure.Mine.Stages[3] == 1 && departure.Mine.Stages[4] == 0 &&
            handingOff.State.MySpirits[0].Stages[0] == 0 && handingOff.State.MySpirits[0].Stages[3] == 0,
            "流光转瞬退场清除自身正面强化并交给接替宠物对应的各1级");

        var protectedGame = Game([rabbit with { Hp = 400, MaxHp = 2000 }], [neutral],
            setup: state => state.MyActive!.Stages[3] = -2);
        var guard = protectedGame.Play(3699, 1097);
        check(guard.Mine.Hp[0] == 1400 && guard.Mine.Stages[3] == 0 && guard.Field == 14 &&
            guard.Mine.Guards.Length > 0 && protectedGame.State.MyActive!.ImmuneDebuff,
            "蹁若棄云净化并回复50%最大精力，召唤迷宫并免疫负面");

        int direct = 0;
        var opening = Game([rabbit], [neutral], new("迷境首回合", [])
        {
            RecordedAccuracy = true,
            ObservePower = (mine, id, amount) => { if (mine && id == 3700) direct += amount; }
        }).Play(3700, 1097);
        check(direct > 0 && 3000 - opening.Rival.Hp[0] == direct + 75 && opening.Mine.Pp[1] == 19,
            "迷境离合首回合按双方携带的3个威力技能额外造成75固伤");

        var obscured = Game([rabbit], [neutral, reserve], new("裁光落空", [], MissMine: [1])
        { RecordedAccuracy = true }, field: 3).Play(3701, 1097);
        check(obscured.Mine.Stages[6] == 0 && obscured.Rival.Hp[0] == 3000 &&
            obscured.Rival.Hp[1] == 1800 && obscured.Rival.Pp[1] == 4,
            "裁光匿影低时轮记录时落空，不强化闪避、波及或删除对方技能PP");

        var cut = Game([rabbit], [neutral, reserve], new("裁光命中", [])
        { RecordedAccuracy = true, ReplayFirst = false }, field: 3).Play(3701, 1097);
        check(cut.Mine.Stages[6] == 1 && cut.Rival.Hp[0] < 3000 &&
            cut.Rival.Hp[1] == 1770 && cut.Rival.Pp.Take(2).SequenceEqual([catalog.Skill(232)!.PpMax - 1, 1]),
            "裁光匿影在天气下命中免控对手，获得1级闪避、波及30并额外删本回合技能2PP");

        SimPet falcon = new(1916, 2000, [1354, 1355], 400);
        var dodge = Game([falcon], [rabbit], new("炫目同时落空", [], MissMine: [1])
        { RecordedAccuracy = true }).Play(1354, 3701);
        check(dodge.Mine.Hp[0] == 2000 && dodge.Rival.Hp[0] == 2000 && dodge.Rival.Stages[6] == 0,
            "炫目突袭自身落空时仍可闪避后手的裁光匿影");

        SimPet dawn = new(2585, 500, [2103, 2104, 2105, 2106], 300, 2000, Pp: [3, 1, 2, 3]);
        var mist = Game([dawn], [neutral], new("云涛落空", [], MissMine: [1])
        { RecordedAccuracy = true }).Play(2103, 1097);
        check(mist.Mine.Hp[0] == 1300 && mist.Mine.Shield == 120 && mist.Field == 22,
            "云涛晓雾落空仍回复40%最大精力、获得120护盾并召唤曙光");
        var shieldFirst=Game([dawn],[neutral with {Skills=[551,2365]}],
            new("云涛续段时点",[]){ReplayFirst=true,RecordedAccuracy=true});
        shieldFirst.Play(2103,551);
        shieldFirst.State.MyActive!.Shield=0;
        var covered=shieldFirst.Play(2106,2365);
        check(covered.Mine.Shield<120 && covered.Actions.Any(x=>x.Contains("盾-")),
            "凯瑞尔先手后刷新云涛护盾，后手掠魂先扣盾，回合末不重复刷新");

        var awakening = Game([dawn], [neutral], field: 3, setup: state =>
        {
            state.MyActive!.Stages[0] = 2;
            state.MyActive.Stages[3] = -2;
        });
        int baseFlarePriority = awakening.Initiative(true, 2106);
        var awake = awakening.Play(2104, 232);
        check(awake.Mine.Hp[0] == 2000 && awake.Mine.Pp.SequenceEqual([5, 0, 12, 8]) &&
            awake.Mine.Stages.Take(7).All(stage => stage == 0) && awake.Field == 0 &&
            awakening.Initiative(true, 2106) == baseFlarePriority + 3,
            "曦光霁曙清场、重置自身强化和PP、回满精力并挡住后手威力伤害，觉醒提高灼霞先手");

        int brilliancePower = 0;
        var brilliance = Game([dawn], [neutral], new("流辉固伤", [])
        {
            RecordedAccuracy = true,
            ObservePower = (mine, id, amount) => { if (mine && id == 2105) brilliancePower += amount; }
        }).Play(2105, 1097);
        check(brilliancePower > 0 && 3000 - brilliance.Rival.Hp[0] == brilliancePower + 360 &&
            brilliance.Mine.Stages[0] == 1,
            "非觉醒流辉强化物攻，对无强化的目标追加12%最大精力固伤");

        var flare = Game([dawn], [neutral], new("灼霞落空", [], MissMine: [1])
        { RecordedAccuracy = true }).Play(2106, 1097);
        check(flare.Rival.Pp.Take(2).SequenceEqual([catalog.Skill(232)!.PpMax - 2, 2]) &&
            flare.Mine.Pp.SequenceEqual([4, 1, 3, 2]),
            "非觉醒灼霞落空仍全删2PP，诅咒被免疫则回复自身其他可回复技能1PP");

        var returnGame = Game([dawn, reserve], [neutral with { Skills = [551] }]);
        returnGame.Play(2104, 551);
        returnGame.Play(-2, 551);
        returnGame.Play(-1, 551);
        check(returnGame.Initiative(true, 2106) == baseFlarePriority + 3 &&
            returnGame.State.MyActive!.ImmuneDebuff, "破晓凯瑞尔换回时保留觉醒和免负面");
        returnGame.Play(2103, 551);
        check(returnGame.Initiative(true, 2106) == baseFlarePriority &&
            !returnGame.State.MyActive!.ImmuneDebuff, "主动使用云涛晓雾退出觉醒");
        var secondMist = returnGame.Play(2106, 551);
        check(secondMist.Mine.Pp[1] == 0 && secondMist.Mine.Shield == 120 &&
            secondMist.Rival.Hp[0] <= 2700, "后续云涛晓雾刷新盾并产生固伤，曦光霁曙不回复PP");

        int chainHits = 0;
        var chain = Game([rabbit], [neutral with { Skills = [551] }], new("迷境连续回合", [])
        {
            RecordedAccuracy = true,
            ObservePower = (mine,id,_) => { if(mine && id==3700)chainHits++; }
        });
        chain.Play(3700,551);
        for(int step=0;step<3;step++)chain.Play(551,551);
        check(chainHits==3, "迷境离合带出两次，第四回合停止");
        foreach(bool restore in new[]{false,true})
        {
            int hits=0;
            var restart=Game([rabbit],[neutral with {Skills=[551],Hp=6000}],new("迷境重开",[]){
                ObservePower=(mine,id,_)=>{if(mine && id==3700)hits++;}
            },setup:state=>{
                if(!restore)return;
                state.Round=2;
                var one=new SimEvent(null,true,1,1,3700,false){Round=1};
                state.SimHistory=new(one,true,1,1,3700,false){Round=2};
            });
            if(!restore)
            {
                restart.Play(3700,551);
                restart.Play(3700,551);
                check(hits==2,"重放迷境当回合不带出旧的第二段");
                hits=0;
            }
            for(int step=1;step<=3;step++)
            {
                restart.Play(551,551);
                check(hits==Math.Min(2,step),$"重放迷境后带出次数 还原={restore} 步数={step}");
            }
        }

        BattleSimulation AimThreshold(int damage) => Game([rabbit], [neutral],
            new("时轮阈值", [], MissMine: [1]) { RecordedAccuracy=true, ReplayFirst=false },
            setup: state =>
            {
                state.Round=1;
                state.SimHistory=new(null,false,1,1,232,false){Round=1,TargetLoss=damage};
            });
        var near=AimThreshold(1300).Play(3701,1097);
        var above=AimThreshold(1301).Play(3701,1097);
        check(near.Rival.Hp[0]==3000 && above.Rival.Hp[0]<3000,
            "时轮记录等于65%仍可落空，超过65%后裁光匿影必中");
    }
}

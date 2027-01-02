using MxClient.Core.Combat;

internal static class RockRuinChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool, string> check)
    {
        SimPet idle = new(3229, 2000, [551, 1097], 250);
        SimPet fire = new(2949, 500, [2690, 1102, 1097], 350, 1000, Pp: [4, 1, 0]);
        SimPet rock = new(3361, 200, [3808, 2810, 258, 1097], 300, 1000, Pp: [10, 6, 5, 5]);
        BattleSimulation Game(SimPet[] mine, SimPet[] enemy, Action<BattleState>? setup = null,
            int field = 0, bool first = true, bool miss = false)
        {
            var board = BattleLab.Load(new([], mine, enemy, Weather: field, WeatherLeft: 7), catalog);
            setup?.Invoke(board);
            return new(catalog, board, new("玄龟与煌明火王", [], MissMine: miss ? [1] : null) { ReplayFirst = first });
        }

        var fireTarget = idle with { Species = 2949 };
        var noShield = Game([fire], [fireTarget]).Play(2690, 551);
        check(noShield.Mine.Hp[0] == 813 && noShield.Mine.Shield == 150 &&
            noShield.Rival.Hp[0] == 1950 && noShield.Rival.Pp[0] == 36 && noShield.Mine.Pp[0] == 0,
            "煌明天照用起手4PP计回血、删3PP、50固伤和150盾，烧伤失败后清空本技");

        var shielded = Game([fire with { Shield = 120 }], [fireTarget]).Play(2690, 551);
        check(shielded.Mine.Shield == 120 && shielded.Rival.Hp[0] == 1914 &&
            shielded.Mine.Pp.Take(3).SequenceEqual([0, 3, 2]), "煌明天照用剩余盾算固伤并回复其他技能2PP");
        var empty = Game([fire with { Shield = 120, Pp = [4, 0, 0] }], [fireTarget]).Play(2690, 551);
        check(empty.Mine.Pp.Take(3).SequenceEqual([0, 0, 0]), "其他技能全空时煌明天照不会回复PP");
        var burn = Game([fire], [idle]).Play(2690, 551);
        check(burn.Mine.Pp[0] == 1 && burn.Rival.Hp[0] < 1950, "煌明天照成功烧伤，清空本技能后回复1PP");

        void PositiveStages(BattleState state)
        {
            var stages = state.RivalActive!.Stages;
            for (int i = 0; i < 7; i++) stages[i] = 1;
        }
        var assault = Game([fire], [idle], PositiveStages).Play(1102, 1097);
        check(assault.Rival.Stages.Take(7).SequenceEqual([0, 0, 0, 0, 0, 1, 1]) &&
            assault.Rival.Pp.Take(2).SequenceEqual([38, 2]) && assault.Rival.Hp[0] < 2000,
            "焚天强袭命中清指定五项，保留命中闪避，造成伤害并全删2PP");
        var missed = Game([fire], [idle], PositiveStages, miss: true).Play(1102, 1097);
        check(missed.Rival.Stages.Take(7).All(x => x == 1) && missed.Rival.Hp[0] == 2000 &&
            missed.Rival.Pp.Take(2).SequenceEqual([40, 4]), "焚天强袭落空没有清强化、伤害或删PP");
        var locked = Game([fire], [idle], s => { PositiveStages(s); s.RivalActive!.StageLockTurns = 2; })
            .Play(1102, 1097);
        check(locked.Rival.Stages.Take(7).All(x => x == 1) && locked.Rival.Hp[0] < 2000,
            "焚天强袭的非强制清强化无法穿透锁强，仍造成伤害");

        SimPet updated = new(2949, 500, [2690,2674,2675,1102],350,1000,33,Panel:new(300,300,300,300));
        check(catalog.Skill(2675)!.Speed==9 && catalog.Skill(2674)!.Speed==10,
            "折锐摧矜先手9，庸惟虚灭先手10");
        var expire=Game([updated,idle],[idle],s=>s.WeatherEndRound=4,field:1);
        var spent=expire.Play(2674,551);
        check(spent.Field==0 && spent.Rival.Pp[0]==36 && spent.Rival.Pp[1]==3,
            "庸惟先手清掉剩余三回合后群删2，非火技能当回合额耗1");
        check(expire.Play(-2,551).Rival.Pp[0]==35,"庸惟额耗随施放者换下解除");
        var last=Game([updated with {Hp=1000}],[idle],field:1,first:false).Play(2674,551);
        check(last.Mine.Stages[0]==-1 && last.Mine.Shield==80 && last.Rival.Pp[0]==36 &&
              last.Rival.Pp[1]==5 && last.Rival.Hp[0]<1600,
            "庸惟后手先降攻，两段各按2000上限的10%结算，读取最近技能速度");
        var ashMiss=Game([updated],[fireTarget],s=>s.MyActive!.RuinQi=8,miss:true).Play(2675,551);
        check(ashMiss.Mine.Stages[2]==1 && ashMiss.Mine.Stages[0]==-1 &&
              ashMiss.Rival.Pp[0]==38 && ashMiss.Rival.Hp[0]==2000,
            "八层墟之气折锐落空仅丢威力，删PP、强化及烧伤失败分支仍生效");
        var six=Game([updated],[fireTarget],miss:true).Play(2675,551);
        var debuffed=Game([updated],[fireTarget],s=>s.MyActive!.Stages[1]=-2,miss:true).Play(2675,551);
        check(six.Rival.Hp[0]<2000 && debuffed.Rival.Hp[0]<six.Rival.Hp[0] && debuffed.Mine.Stages[1]==0,
            "六层折锐必中，负面按等级提高威力并净化");
        var refill=Game([updated with {Pp=[0,12,10,1]}],[fireTarget]).Play(2675,551);
        check(refill.Mine.Pp[0]==1,"墟血脉未打出克制时允许回复煌明天照");
        var striker=idle with {Skills=[1540],Panel=new(1500,350,350,350)};
        var depleted=Game([updated with {Hp=1000,Skills=[551,2690,2675,1102]}],
            [striker],s=>{s.Round=4;s.MyActive!.RuinQi=0;},first:false).Play(551,1540);
        check(depleted.Mine.Hp[0]<750,"快照明确记录墟之气耗尽，不再按首发六层限伤");
        var shieldBreak=Game([updated with {Hp=1000,Shield=10,Skills=[551,2690,2675,1102]}],
            [striker,idle],first:false).Play(551,1540);
        check(shieldBreak.Mine.Shield==0 && shieldBreak.Mine.Hp[0]==754 &&
            shieldBreak.Rival.Hp[0]==1920 && shieldBreak.Rival.Hp[1]==1920,
            $"首发6层火王先扣盾再限伤，掉250回4，破盾反击场上和场下各80 {shieldBreak.Mine.Hp[0]} {string.Join(',',shieldBreak.Rival.Hp)}");
        check(BattleMatchup.WeatherMultiplier(1,2)==1.4 && BattleMatchup.WeatherMultiplier(1,19)==1.2 &&
            BattleMatchup.WeatherMultiplier(1,3)==.6 && BattleMatchup.WeatherMultiplier(1,21)==.8 &&
            BattleMatchup.FieldAccuracy(1,4,90)==85,"暴晒火水及神系威力倍率、电系命中率");

        var clean = Game([rock], [idle], s => s.MyActive!.Stages[2] = -1).Play(2810, 551);
        check(clean.Mine.Hp[0] == 800 && clean.Mine.Stages[2] == 0 && clean.Field == 18,
            "敲金击石净化成功并召陨石后回复60%最大精力");
        var full = Game([rock], [idle]).Play(2810, 551);
        check(full.Mine.Hp[0] == 1000 && full.Field == 18, "敲金击石没有可净化状态时回复100%");
        var blocked = Game([rock], [idle], s => s.MyActive!.Stages[2] = -1, field: 24).Play(2810, 551);
        check(blocked.Mine.Hp[0] == 1000 && blocked.Mine.Stages[2] == 0 && blocked.Field == 24,
            "敲金击石召唤失败也回复100%并净化负面");

        void RecentMove(BattleState state, int coins)
        {
            state.Round = 1;
            state.SimHistory = new(null, false, 1, 1, 551, false) { Round = 1 };
            state.RivalActive!.QingFu = coins;
        }
        var stack = Game([rock with { Shield = 220 }, idle with { Hp = 1200, MaxHp = 2000 }], [idle],
            s => RecentMove(s, 4)).Play(3808, 1097);
        check(stack.Mine.Shield == 300 && stack.Rival.Hp[0] == 1720 && stack.Mine.Hp[1] == 1280 &&
            stack.Mine.Pp[2] == 6 && stack.Rival.Pp.Take(2).SequenceEqual([38, 4]) &&
            stack.Rival.Stages[4] == 1,
            "结桂伫芳四层青蚨两段140固伤、回威力技和场下队友，先手给对方速度");
        var shrink = Game([rock], [idle], field: 24, first: false);
        var before = shrink.State.WeatherLeft;
        var after = shrink.Play(3808, 551);
        check(after.Field == 24 && after.FieldLeft == before - 4 && after.Mine.Shield == 150,
            "后手结桂伫芳额外缩短3回合环境，按已损精力获得上限150护盾");
        var weather = Game([rock], [idle], field: 3, first: false).Play(3808, 551);
        check(weather.Field == 18 && weather.FieldLeft == 3, "后手结桂伫芳在天气下改召陨石3回合");
    }
}

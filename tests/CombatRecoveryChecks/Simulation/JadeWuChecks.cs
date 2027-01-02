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
        check(!AdviceControl.Immune(Game([wu with { Skills=[3697,3698] }],[neutral]).State.MyActive!,8,0),
            "不带涤尘净心的武圣没有被动恐惧免疫");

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
        var chained = Game([queen], [wu]);
        chained.Play(3310, 551);
        chained.State.RivalActive!.Hp = 2;
        check(chained.Play(1768,551).Rival.Hp[0]==0,
            "同一回合主动招触发保命，独立的棋布错峙续段仍能击倒武圣");
        var multi = Game([wu with { Hp=2,MaxHp=2000 }], [neutral with { Skills=[2858] }]);
        check(multi.Play(551,2858).Mine.Hp[0]==1, "极横四海固伤触发保命后同招威力伤害无效");

        var demon = Game([wu, neutral], [neutral, neutral]);
        int basePriority = demon.Initiative(true, 3695);
        demon.Play(551, -2);
        demon.State.RivalSpirits[0].ImmuneDebuff = true;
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
        var replace = Game([idle], [neutral, clear], s => s.RivalActive!.Hp = 0);
        replace.Play(0,-2);
        var firstGuard = replace.Play(0,3694);
        check(firstGuard.Rival.Hp[1]==1500 &&
            replace.WuFeatures(replace.State.RivalActive!,replace.State.MyActive!).Item1==.25f,
            "光雪阵亡后武圣补位记一次，15速先按零层回复，结算后获得首层斩业");
        var restored = Game([idle],[clear,neutral],s=>{
            s.Round=2;
            s.SimHistory=new(null,false,2,1,-1,false){Round=3,EntryRound=2};
        });
        restored.Play(0,3694);
        check(restored.WuFeatures(restored.State.RivalActive!,restored.State.MyActive!).Item1==.25f,
            "历史回放保留阵亡补位的行动进度");
        CheckLiveEntry(catalog,check);
        var purePower = lethal with { Skills=[232] };
        int defended = Game([wu],[purePower]).Play(551,232).MineLoss;
        int exposed = Game([wu with { Skills=[551] }],[purePower]).Play(551,232).MineLoss;
        check(defended>0 && defended==exposed*75/100, "携带涤尘时零层斩业也按公式减免25%威力伤害");
        for(int layers=1;layers<=4;layers++)
        {
            var reduced=Game([wu],[purePower],s=>s.MyActive!.ZhanYe=layers).Play(551,232);
            check(reduced.MineLoss==exposed*(75-5*Math.Min(layers,3))/100,
                $"斩业{layers}层按受击前层数减伤，最高40% {reduced}");
        }
        var fog=Game([wu with {Hp=401,MaxHp=642}],[idle],s=>{
            s.Round=27;
            s.WeatherId=17;
            s.WeatherEndRound=29;
            s.MyActive!.ZhanActionProgressStates=2;
            s.MyActive.ZhanYeStates=1;
        });
        var underMist=fog.Play(3694,0);
        check(underMist.Field==17 && underMist.Mine.Hp[0]==642 &&
            fog.WuFeatures(fog.State.MyActive!,fog.State.RivalActive!).Item1==.25f,
            $"203905 R28 迷雾阻挡化境，涤尘仍回血并结算第二次行动的斩业 {underMist}");
        fog.Play(551,0);
        check(fog.Play(3694,0).Field==11,"203905 R30 迷雾结束后可召化境");
        var reduce = Game([wu], [clear with { Hp=2000, Panel=new(800,320,320,320) },idle],
            s=>s.RivalSpirits[1].WuShengMarked=true);
        check(reduce.Play(3694,3697).MineLoss==50, "涤尘每段固伤减60，敌方场下一只魔障再减10");
        var maze=Game([wu],[idle]);
        maze.Play(3694,0);
        maze.State.WeatherId=14;
        maze.State.WeatherEndRound=5;
        check(maze.Play(551,0).MineLoss==80,"涤尘不抵扣迷宫的环境固伤");
        var pry = Game([clear], [idle], state => state.RivalActive!.Stages[0] = 3).Play(3697, 0);
        check(pry.RivalLoss == 60 && pry.Mine.Hp[0] == 560 && pry.Rival.Stages[0] == 0,
            "般若澄明按基础物攻造成固伤、等量回复并清除达标的正面强化");

        var skin = Game([clear], [queen with { Talent = 52, Skills = [] }]).Play(3697, 0);
        check(skin.RivalLoss * 2 == pry.RivalLoss, "翡翠皇后的坚硬皮肤将受到的固伤减半");

        SimPet thunder = wu with { Skills = [3694, 3698], Pp = [2, 5] };
        var emptyFoe=Game([thunder],[neutral with { Pp=[0,5] }]).Play(3698,1097);
        check(emptyFoe.Rival.Pp[1]==3, "只有对手存在空格时一默如雷仍只群删1PP");
        var emptySelf=Game([thunder with { Pp=[0,5] }],[neutral with { Pp=[5,5] }]).Play(3698,551);
        check(emptySelf.Rival.Pp[1]==3 && emptySelf.Mine.Pp[0]==1, "一默如雷先按自身空PP群删2再回复其他技能");
        var lastPp=Game([thunder with { Pp=[2,1] }],[neutral with { Pp=[5,5] }]).Play(3698,551);
        check(lastPp.Rival.Pp[1]==3, "主动扣除一默如雷最后1PP后按空格处理");
        var marked=Game([thunder],[neutral with { Pp=[5,5] }],s=>{
            s.MyActive!.ZhanYe=2;
            s.RivalActive!.WuShengMarked=true;
        });
        check(marked.Initiative(true,3698)==11 && marked.Initiative(true,3694)==15,
            "魔障先手加2，最高15");
        var charged=marked.Play(3698,551);
        check(charged.Mine.Pp.Take(2).SequenceEqual([4,5]) && charged.Rival.Pp.Take(2).SequenceEqual([1,2])
            && marked.WuFeatures(marked.State.MyActive!,marked.State.RivalActive!).Item2==0,
            "叠加魔障群删2与自身全技能回复1，包含本次使用的一默如雷，最后解除魔障");
        var critState=BattleLab.Load(new([], [thunder], [neutral]),catalog);
        critState.MyActive!.ZhanYe=2;
        var baseline=new BattleSimulation(catalog,critState,new("两层暴击",[],CriticalMine:[1])).Play(3698,551);
        check(Math.Abs(charged.RivalLoss-baseline.RivalLoss*1.30)<4, "两层魔障增伤30%与必暴同时生效");
        var four=Game([thunder],[neutral with { Pp=[2,5] }],s=>s.MyActive!.ZhanYe=4);
        check(four.Play(3698,551).Rival.Shield==30, "满斩业但删后空格不足两项给对手30护盾");
        SimPet insight = clear with { Skills=[3694,3697,3698,3696],Hp=800 };
        var insightState = BattleLab.Load(new([], [insight with { Skills=[551,3697,3696], Hp=2000 }],
            [lethal with {Hp=1500,MaxHp=3000}]), catalog);
        var foresight = new BattleSimulation(catalog,insightState,
            new("般若延后使用",[],MissMine:[3,4]) { ReplayFirst=false });
        foresight.Play(3697,1768);
        foresight.Play(551,1097);
        var nextPower=foresight.Play(3696,1097);
        var spent=foresight.Play(3696,1097);
        check(nextPower.Rival.Hp[0]<1000 && spent.Rival.Hp[0]==nextPower.Rival.Hp[0],
            "后手般若遇威力技能，跨过变化招保留必中且只消耗一次");
        var recovery=Game([insight with {Panel=new(150,320,320,320)}],[idle]);
        var beforeHit=recovery.Play(3697,0);
        var healed=recovery.Play(3698,0);
        int recoveryPower=healed.RivalLoss-beforeHit.RivalLoss;
        check(recoveryPower is >0 and <320 && healed.Mine.Hp[0]-beforeHit.Mine.Hp[0]==40+recoveryPower/4,
            "般若后续主动一默如雷按威力伤害25%加40回复");
        var clap = Game([thunder], [neutral with { Pp = [5, 5] }]).Play(3698, 551);
        check(clap.RivalLoss > 0 && clap.Mine.Pp.Take(2).SequenceEqual([3, 4]) &&
            clap.Rival.Pp.Take(2).SequenceEqual([3, 4]),
            "双方已携带技能均有PP时，一默如雷删除对手各技能一PP并回复自身其他技能一PP");

        int powerDamage = 0;
        var noElement = new BattleSimulation(catalog, BattleLab.Load(new([], [thunder], [idle]), catalog),
            new("未记录属性", []) { ObservePower = (_, _, damage) => powerDamage = damage });
        check(noElement.Play(3698, 0).RivalLoss == powerDamage && powerDamage > 0,
            "未记录般若澄明属性时，一默如雷没有对应的额外固伤");

        var withRecord=BattleLab.Load(new([], [insight], [idle]),catalog);
        withRecord.Round=1;
        withRecord.SimHistory=new(new(null,true,1,1,3697,false) { Round=1 },
            false,1,1,2858,false) { Round=1 };
        int mainHit=0;
        var recorded=new BattleSimulation(catalog,withRecord,new("先手般若记录后手翼系",[])
            { ObservePower=(_,_,hit)=>mainHit=hit });
        int extra=recorded.Play(3698,0).RivalLoss-mainHit;
        check(extra is >0 and <=200,"先手般若也能记录后手翼系技能，下一默如雷追加单独的属性固伤");

        var traps=neutral with { Skills=[551,1097,1604,232],Pp=[8,3,1,0] };
        var expelState=BattleLab.Load(new([], [insight], [traps,traps]),catalog);
        expelState.MyActive!.ZhanYe=2;
        var expel=new BattleSimulation(catalog,expelState,new("般若后手驱逐",[]) { ReplayFirst=false });
        var pushed=expel.Play(3697,551);
        var original=expel.State.RivalSpirits[0];
        check(pushed.Rival.Active==2 && original.KnownPpAt(1)==1 && original.KnownPpAt(2)==1 &&
            expel.WuFeatures(expel.State.MyActive!,expel.State.RivalActive!).Item1==.25f,
            "般若后手遇变化消耗1层，排除空PP和免删，删除剩余PP最少技能2PP并驱逐");
        var second=expel.Play(3697,551);
        check(second.Rival.Active==2 && second.Rival.Pp[1]==1, "般若再次后手仍删PP，每次在场仅驱逐一次");

        var lockBoost=Game([insight],[neutral],s=>s.RivalActive!.Stages[0]=2);
        check(lockBoost.Play(3697,551).Rival.Stages[0]==0 &&
            lockBoost.Play(3694,551).Rival.Stages[0]==1,"般若强制清强且当回合锁强，下回合恢复强化");

        SimPet deer = new(3018, 655, [2855, 2856, 2857, 2858], Pp: [0, 5, 5, 0]);
        var lockedDeer=Game([insight],[deer with {Pp=null,Hp=2000,MaxHp=2000}],
            state=>state.RivalActive!.Stages[2]=1);
        var lockedHit=lockedDeer.Play(3697,2858);
        check(lockedDeer.FirstSide=="Mine" && lockedHit.Rival.Stages[2]==0 &&
            lockedDeer.Play(3694,2858).Rival.Stages[2]==1,
            $"般若先手清强并锁强，极横不能当回合升魔攻，锁强结束后恢复 {lockedHit}");
        var deerBoard=BattleLab.Load(new([], [insight with {Panel=new(467,320,320,320)}],
            [deer with {Talent=36,Shield=6}]),catalog);
        deerBoard.Round=1;
        deerBoard.SimHistory=new(null,true,1,1,232,false){Round=1,DeerRestored=true};
        var shieldRead=new BattleSimulation(catalog,deerBoard,new("般若读取灵气标记",[]) {
            RecordedAccuracy=true,RivalFollowOnly=true });
        var insightTurn=shieldRead.Play(3697,0);
        check(insightTurn.Mine.Hp[0]==871 && insightTurn.RivalLoss==32 && insightTurn.Rival.Shield==0,
            $"般若按六点灵气标记计入盾值，固伤原额71，鹿首段减免后扣32 {insightTurn}");
        deerBoard.MyActive!.GetOrCreateGuard(3694).SetDuration(5);
        int Strike(int attackStage)
        {
            deerBoard.MyActive!.Stages[0]=attackStage;
            return new BattleSimulation(catalog,deerBoard,new("涤尘对标记目标",[]) {
                RecordedAccuracy=true,RivalFollowOnly=true }).Play(3698,0).RivalLoss;
        }
        int markedLoss=Strike(0);
        check(markedLoss>0 && markedLoss==Strike(1) && markedLoss==Strike(3),
            "涤尘攻击带灵气标记的鹿时物攻视为一级");
        deerBoard.RivalActive!.Shield=0;
        check(Strike(0)<Strike(1), "没有灵气标记且无盾时按真实物攻等级结算");
        var injured=wu with { Hp=200, MaxHp=2000 };
        var unchanged=Game([deer with {Pp=null}], [injured]);
        unchanged.Play(2855,551);
        var switched=Game([deer with {Pp=null}], [neutral,injured]);
        switched.Play(2855,-2);
        check(unchanged.Play(2857,3694).Rival.Hp[0]<switched.Play(2857,3694).Rival.Hp[1],
            "日月齐光先手降疗只延续到同一对手，不随切换转给武圣");
        var automatic=BattleLab.Load(new([], [thunder], [deer]),catalog);
        automatic.Round=2;
        automatic.SimHistory=new(new(null,false,1,1,2858,false,true) { Round=1,TargetLoss=50 },
            false,1,1,2858,false,true) { Round=2,TargetLoss=50 };
        var observed=new BattleSimulation(catalog,automatic,new("非主动克制",[]));
        check(observed.WuFeatures(observed.State.MyActive!,observed.State.RivalActive!).Item1==0,
            "两次非主动带出克制伤害不累计斩业");
        var replay = BattleLab.Load(new([], [thunder with { Hp = 318, MaxHp = 642 }, neutral], [deer]), catalog);
        replay.Round = 32;
        SimEvent? history = null;
        void Cast(uint round, bool mine, int skill, bool save = false)
        {
            history = new(history, mine, 1, 1, skill, false)
            {
                Round = round,
                TargetLoss = skill is 2857 or 2858 or 3698 ? 100 : 0,
                WuSurvivalObserved = save
            };
        }
        history = new(null, true, 2, 1, -1, false) { Round = 27 };
        Cast(28, true, 3694);
        Cast(28, false, 2858);
        Cast(29, false, 2857);
        Cast(29, true, 3697);
        Cast(30, true, 3694);
        Cast(30, false, 2858);
        var savedState=BattleLab.Load(new([], [
            wu with { Hp=139,MaxHp=642,Skills=[3698,3696,3694,3697],Pp=[10,10,2,4] },neutral
        ], [deer with { Pp=[3,8,8,5], Talent=36 }]),catalog);
        savedState.Round=30;
        savedState.SimHistory=history;
        var comeback=new BattleSimulation(catalog,savedState,new("20:39 R31 鹿先动",[]) { ReplayFirst=false });
        var answered=comeback.Play(3698,2858);
        check(answered.Mine.Pp.SequenceEqual([10,12,2,6]) && answered.Rival.Pp.SequenceEqual([0,5,5,0]) &&
            answered.Mine.Hp[0]>1 && comeback.WuFeatures(comeback.State.MyActive!,comeback.State.RivalActive!).Item2==0,
            $"R31 保命立即赋予魔障，同回合后手一默如雷消耗魔障并回复本技能PP {answered}");
        Cast(31, false, 2858, save: true);
        Cast(31, true, 3698);
        Cast(32, true, 3694);
        Cast(32, false, 2857);
        replay.SimHistory = history;
        var execution = new BattleSimulation(catalog, replay, new("回放斩业", []) { ReplayFirst=true });
        check(execution.WuFeatures(execution.State.MyActive!, execution.State.RivalActive!) == (1f, 0f),
            "根据已结算回合重建主动、受克制和被抵抗进度及已解除的魔障");
        var executed = execution.Play(3698, 2857);
        check(executed.Rival.Hp[0] == 0 && executed.Mine.Hp[0] == 494 && executed.Mine.Pp[1] == 5 &&
            execution.WuFeatures(execution.State.MyActive!, execution.State.RivalActive!).Item1 == .75f,
            "一默如雷四层时斩杀并在扣除两层后按110%回血，最后结算本次伤害的被抵抗进度");
    }

    private static void CheckLiveEntry(CombatCatalog catalog,Action<bool,string> check)
    {
        var model=new CombatModel();
        var rules=new CombatRules(model);
        var broadcast=new BattleBroadcast();
        var start=new StartResponse {CombatType=17,CanCombat=1};
        start.MyInfo.Id=111;
        start.RivalInfo.Id=222;
        start.MyInfo.CIndex=start.RivalInfo.CIndex=1;
        foreach(var team in new[]{start.MyInfo,start.RivalInfo})
            team.Spirits.Add(new SpiritInfo{Index=1,Id=2941,Level=100,MaxHp=700,CurHp=700});
        var wu=new SpiritInfo{Index=2,Id=3316,Level=100,MaxHp=661,CurHp=661};
        wu.Skills.Add(new SpiritSkillInfo(3694,4,0));
        start.RivalInfo.Spirits.Add(wu);
        CombatRound.Start(model,rules,broadcast,start);
        model.RivalActive!.Hp=0;
        var change=new ReplaceSpirit{Id=222,OldIndex=1,NewIndex=2,CanCombat=1};
        CombatRound.Switch(model,rules,broadcast,change,null);
        CombatRound.Switch(model,rules,broadcast,change,null);
        check(model.RivalActive!.ZhanActionProgressStates==2 && model.RivalActive.ZhanYe==0,
            "重复补位通知只记一次登场");
        var report=new FightResult{Round=3,CombatResInfo=new CombatResultInfo{CanCombat=1}};
        report.Blocks.Add(new FightBlock(0,FightBlockKind.Attack,new AttackResInfo{
            OffenseId=222,OffenseIndex=2,DefenseId=111,DefenseIndex=1,SkillType=1,SkillId=3694}));
        CombatRound.Settle(model,rules,broadcast,report,catalog,null);
        check(model.RivalActive.ZhanYeStates==2 && model.RivalActive.ZhanActionProgressStates==1,
            $"实时武圣补位接涤尘应为一层，层掩码 {model.RivalActive.ZhanYeStates} 进度 {model.RivalActive.ZhanActionProgressStates}");
    }
}

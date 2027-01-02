using MxClient.Core.Combat;

internal static class JanuaryReplayChecks
{
    private static void CheckLiveElectronCost(CombatCatalog catalog,Action<bool,string> check)
    {
        var model=new CombatModel();
        var rules=new CombatRules(model);
        var broadcast=new BattleBroadcast();
        var start=new StartResponse{CombatType=21,CanCombat=1};
        start.MyInfo.Id=111;
        start.RivalInfo.Id=222;
        foreach(var side in new[]{start.MyInfo,start.RivalInfo})
        {
            side.CIndex=1;
            var pet=new SpiritInfo{Index=1,Id=3300,Level=100,MaxHp=700,CurHp=700};
            pet.Skills.Add(new SpiritSkillInfo(3651,12,0));
            pet.Skills.Add(new SpiritSkillInfo(1768,12,0));
            side.Spirits.Add(pet);
        }
        CombatRound.Start(model,rules,broadcast,start);
        model.MyActive!.CrystalExcited=true;
        model.RivalActive!.SetKnownPp(1,12);
        for(uint round=1;round<=2;round++)
        {
            var result=new FightResult{Round=round,CombatResInfo=new CombatResultInfo{CanCombat=1}};
            result.Blocks.Add(new FightBlock(0,FightBlockKind.Attack,new AttackResInfo{
                OffenseId=111,OffenseIndex=1,DefenseId=222,DefenseIndex=1,
                SkillId=3651,SkillType=1,OtherUsePp=1}));
            result.Blocks.Add(new FightBlock(0,FightBlockKind.Attack,new AttackResInfo{
                OffenseId=222,OffenseIndex=1,DefenseId=111,DefenseIndex=1,
                SkillId=1768,SkillType=1,MyUsePp=1}));
            CombatRound.Settle(model,rules,broadcast,result,catalog,null);
            var pp=model.RivalActive!.KnownPpAt(1);
            check(pp==(round==1?11:9),$"极矩先手挂电子，实战后手泰山从下一回合额耗，R{round}剩{pp}");
        }
    }

    private static void CheckLiveInference(CombatCatalog catalog,Action<bool,string> check)
    {
        var model=new CombatModel();
        var rules=new CombatRules(model);
        var broadcast=new BattleBroadcast();
        var start=new StartResponse{CombatType=21,CanCombat=1};
        start.MyInfo.Id=111;
        start.RivalInfo.Id=222;
        foreach(var side in new[]{start.MyInfo,start.RivalInfo})
        {
            side.CIndex=1;
            var pet=new SpiritInfo{Index=1,Id=3229,Level=100,MaxHp=3000,CurHp=3000};
            foreach(ushort id in new ushort[]{1525,1097,1207,437})pet.Skills.Add(new SpiritSkillInfo(id,5,0));
            side.Spirits.Add(pet);
        }
        CombatRound.Start(model,rules,broadcast,start);
        model.MyActive!.OwnStats=new(450,410,440,400);
        var clock=new System.Diagnostics.Stopwatch();
        for(uint round=1;round<=2;round++)
        {
            var result=new FightResult{Round=round,CombatResInfo=new CombatResultInfo{CanCombat=1}};
            var sim=new BattleSimulation(catalog,model.State,new("实战回执",[]){ReplayFirst=true,
                RecordedAccuracy=true,ObservePower=(mine,id,amount)=>{
                    var cast=new AttackResInfo{OffenseId=mine?111u:222u,OffenseIndex=1,SkillType=1,
                        SkillId=id,DefenseId=mine?222u:111u,DefenseIndex=1,IsHurt=true};
                    int hp=(mine?model.RivalActive:model.MyActive)!.Hp;
                    cast.AttackAffects.Add(new AttackAffect{Id=cast.DefenseId,Index=1,
                        HpVar=new HpVar(1,(short)-amount,(ushort)(hp-amount))});
                    result.Blocks.Add(new FightBlock(0,FightBlockKind.Attack,cast));
                }});
            sim.FillUnknownPp();
            sim.Play(1525,1525);
            clock.Start();
            CombatRound.Settle(model,rules,broadcast,result,catalog,null);
            clock.Stop();
            var state=model.State.Copy();
            string text=RivalPanelEvidence.Describe(state.RivalActive!,state.RivalEvidence);
            check(text.Contains(round==1?"物防待确认":"物防约") && text.Contains(round==1?"物攻待确认":"物攻约"),
                $"实战结算第{round}回合自动反推攻防 {text}，回执数{result.Blocks.Count}");
        }
        Console.WriteLine($"合成实战两次结算合计 {clock.Elapsed.TotalMilliseconds:F1} ms（含首次初始化）");
        CombatRound.Start(model,rules,broadcast,start);
        check(model.State.RivalEvidence==null,"新对局清空面板反推");
    }

    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        CheckLiveInference(catalog,check);
        CheckLiveElectronCost(catalog,check);
        JanuaryLadderChecks.Run(catalog,check);
        SimPet dragon=new(2862,649,[2640,2639,2195,2638],372,Talent:31,Panel:new(564,448,231,360));
        SimPet death=new(2390,633,[1714,1715,1321,1208],287);
        SimPet fire=new(2579,649,[2344,2343,2345,2346],253,Talent:21,Panel:new(297,357,536,447));
        SimPet frog=new(2433,2000,[1850,1851,1849,1402],310);
        SimPet wing=new(2331,2000,[1493,1522,1571,1645],310);
        SimPet priest=new(2745,2000,[195,2452,2453,2454],310);
        SimPet idle=new(3229,3000,[1097,1207,551,437],180);
        foreach(ushort move in new ushort[]{1525,1539})
        {
            var plain=idle with {Skills=[move,1097,1207,437]};
            var board=BattleLab.Load(new([], [plain with {Panel=new(450,410,440,400)}],[plain,plain]),catalog);
            var rival=board.RivalActive!;
            int outgoing=0,incoming=0;
            var sim=new BattleSimulation(catalog,board,new("反推校验",[]){ReplayFirst=true,RecordedAccuracy=true,
                ObservePower=(mine,id,n)=>{if(mine)outgoing=n;else incoming=n;}});
            sim.Play(move,move);
            SimEvent Pair(uint round,bool critical=false)=>new(new(null,true,1,1,move,false)
                {Round=round,DirectHit=outgoing,Critical=critical},false,1,1,move,false)
                {Round=round,DirectHit=incoming,Critical=critical};
            int stat=move==1525?0:2;
            check(BattleSimulation.LearnRivalPanel(catalog,board,Pair(1,true),1)==null,"反推排除暴击");
            board.RivalEvidence=BattleSimulation.LearnRivalPanel(catalog,board,Pair(1),1);
            var old=board.Copy();
            check(board.RivalEvidence?.Estimate(rival,stat) is {Count:1,Ready:false} &&
                BattleSimulation.LearnRivalPanel(catalog,board,Pair(1),1)==board.RivalEvidence,
                $"反推去重与单次待确认 {move} {outgoing}/{incoming}");
            board.Round=1;
            board.RivalEvidence=BattleSimulation.LearnRivalPanel(catalog,board,Pair(2),2);
            var fitted=new BattleSimulation(catalog,board,new("下一回合",[]));
            foreach(int k in new[]{stat,stat+1})
            {
                var fit=board.RivalEvidence?.Estimate(rival,k)??default;
                int expected=sim.PanelOf(sim.State.RivalActive!)[k];
                check(fit.Ready && fit.Low<=expected && fit.High>=expected &&
                    fitted.PanelOf(fitted.State.RivalActive!)[k]==fit.Value &&
                    old.RivalEvidence?.Estimate(rival,k).Count==1 &&
                    board.RivalEvidence?.Estimate(board.RivalSpirits[1],k).Count==0,
                    $"按阵位反推攻防并传入下一回合 {move}/{k} {expected} {fit}");
            }
            rival.OwnStats=new(321,322,323,324);
            var measured=new BattleSimulation(catalog,board,new("实测优先",[]));
            board.RivalEvidence=null;
            var raw=new BattleSimulation(catalog,board,new("实测",[]));
            check(measured.PanelOf(measured.State.RivalActive!)==raw.PanelOf(raw.State.RivalActive!),"实测覆盖反推");
        }
        BattleSimulation Game(SimPet actor,SimPet? foe=null,bool first=true,bool miss=false,
            Action<BattleState>? setup=null,SimPet? back=null,int field=0)
        {
            var board=BattleLab.Load(new([],back==null?[actor]:[actor,back],[foe??idle],
                Weather:field,WeatherLeft:field>0?6:0),catalog);
            setup?.Invoke(board);
            return new(catalog,board,new("一月系别",[],MissMine:miss?[1]:null){ReplayFirst=first});
        }
        foreach(var pet in new[]{death,fire,frog,wing,priest})
            check(pet.Skills.All(id=>BattleSimulation.HasDedicatedRule(id)),$"完整配招 {pet.Species}");

        var blade=dragon with {Hp=6000,Pp=[2,5,2,2]};
        // 奇数登场且超过五次受击，铦钢刃接上回合电浆雨尾段。血脉记录和技能取值分别验证。
        int[] ChargeHits(int received)
        {
            var startBoard=BattleLab.Load(new([], [dragon with {Hp=6000}],[idle with {Hp=6000}]),catalog);
            startBoard.Round=3;
            startBoard.SimHistory=new(new(null,false,1,1,1207,false){Round=2,TargetDamageHits=received},
                true,1,1,2638,false){Round=3};
            var amounts=new List<int>();
            var sim=new BattleSimulation(catalog,startBoard,new("充能机甲增威",[]){RecordedAccuracy=true,ReplayFirst=true,
                ObservePower=(own,move,n)=>{if(own && move is 2639 or 2638)amounts.Add(n);}});
            sim.Play(2639,1097);
            return amounts.ToArray();
        }
        int[] fourHits=ChargeHits(4),fiveHits=ChargeHits(5),eightHits=ChargeHits(8);
        check(fiveHits.Length==2 && fiveHits.SequenceEqual(eightHits) && fourHits.Length==2 &&
            fourHits[0]<fiveHits[0] && fourHits[1]<fiveHits[1],"铦钢刃和电浆雨尾段按五次受击封顶");
        var striker=dragon with {Hp=6000,Skills=[1207,2640,2195,2638]};
        var wounded=dragon with {Hp=200,MaxHp=4000};
        var plasma=Game(wounded,idle,setup:s=>s.MyActive!.Buffs.Add(new BuffInfo(13,1,0))).Play(2638,1097);
        var cleanPlasma=Game(wounded,idle).Play(2638,1097);
        check(plasma.Mine.Hp[0]==1900 && cleanPlasma.Mine.Hp[0]==400 &&
            plasma.Rival.Pp[1]==cleanPlasma.Rival.Pp[1]-1 && plasma.Rival.Stages[1]==-1,
            $"电浆雨净化束缚，先吸当前精力一半再回200并额外群删1，实际 {plasma.Mine.Hp[0]}");
        var latePlasma=Game(wounded,idle,field:15,setup:s=>{
            s.Round=1;
            SimEvent.Append(s,true,1,2638,target:1,round:1);
            s.MyActive!.Buffs.Add(new BuffInfo(13,1,0));
        }).Play(2195,1097);
        check(latePlasma.Mine.Hp[0]>1100 && latePlasma.Mine.Hp[0]<=1700,
            $"电浆雨续段再次净化吸血 {latePlasma.Mine.Hp[0]} {string.Join(',',latePlasma.Actions)}");
        check(latePlasma.Mine.Stages[0]==1 && latePlasma.Field==0,
            $"无强化时加攻并清铁壁 攻{latePlasma.Mine.Stages[0]} 场{latePlasma.Field} {string.Join(',',latePlasma.Actions)}");
        var missed=Game(blade,striker,miss:true,field:2,setup:s=>s.MyActive!.Stages[2]=-2);
        var start=missed.Play(2639,1207);
        check(start.Rival.Hp[0]==6000 && start.Mine.Stages[0]==1 && start.Mine.Stages[2]==2 &&
            start.Mine.Stages[4]==1 && start.Mine.Pp is [3,4,3,3],
            $"铦钢刃未中仍倒置、加攻速、回其他 PP {string.Join(',',start.Mine.Stages)} {string.Join(',',start.Mine.Pp)}");
        var carried=missed.Play(2195,1207);
        check(carried.Rival.Stages[0]==2 && carried.Mine.Stages.All(x=>x==0) && carried.Rival.Hp[0]<6000,
            "铦钢刃未中不封招，尾段可以独立命中并清强");
        var pair=BattleLab.Load(new([],[blade with {Pp=null},idle],[striker,idle],Weather:2,WeatherLeft:5),catalog);
        var attacks=new List<uint>();
        var seal=new BattleSimulation(catalog,pair,new("铦钢刃独立命中",[]){
            ReplayFirst=true,FollowRolls=[new(2,true,2639,false,true)],
            ObservePower=(mine,id,_)=>{if(mine)attacks.Add(id);}});
        var firstBlade=seal.Play(2639,1207);
        check(firstBlade.Rival.Stages[0]==0 && attacks is [2639],"先手铦钢刃命中，当回合后手招即为第一次");
        attacks.Clear();
        var failedTail=seal.Play(2195,1207);
        check(failedTail.Rival.Stages[0]==0 && !attacks.Contains(2639) && failedTail.Mine.Stages.All(x=>x==0),
            "首回封招，下一次使用落空，铦钢刃尾段未中仍清强");
        seal.Play(-2,-2);
        int initial=seal.Play(-1,-1).Rival.Stages[0];
        int[] uses=Enumerable.Range(0,3).Select(_=>seal.Play(2195,1207).Rival.Stages[0]).ToArray();
        check(uses.SequenceEqual([initial,initial+1,initial+2]),$"双方换下后继续封招，第四次命中 {string.Join(',',uses)}");
        // 12:42 R2、R3 无场地两次主动融毁光，R4 电浆雨带出融毁光。R5 铁壁下应已解封。
        var mirrorDragon=dragon with {Hp=6000};
        var bladeReplay=Game(mirrorDragon,mirrorDragon,first:false,field:15,setup:s=>{
            s.Round=4;
            SimEvent.Append(s,false,1,2639,target:1,round:2);
            SimEvent.Append(s,true,1,2640,target:1,round:2);
            SimEvent.Append(s,true,1,2640,target:1,round:3);
            SimEvent.Append(s,true,1,2638,target:1,round:4);
            SimEvent.Append(s,true,1,2640,target:1,round:4,follow:true);
            SimEvent.Append(s,false,1,2195,target:1,round:4);
        });
        var unsealed=bladeReplay.Play(2640,2638);
        check(unsealed.Actions.Contains("我融毁光") && unsealed.Field==15 && unsealed.Mine.Stages[0]==1,
            $"两次必中和一次带出用尽封招，融毁光已加攻，电浆尾段保留铁壁 {string.Join(',',unsealed.Actions)}");
        var counted=Game(mirrorDragon,mirrorDragon);
        counted.Play(2639,2640);
        counted.Play(2638,2640);
        counted.Play(2195,2638);
        var fourth=counted.Play(2195,2640);
        check(fourth.Actions.Contains("敌融毁光"),"连续推演中带出未命中也消耗封招，第四次主动出招命中");
        var history=Game(blade with {Pp=null},striker,setup:s=>{
            s.Round=2;
            SimEvent.Append(s,false,1,1207,target:1,round:1);
            SimEvent.Append(s,false,1,2638,target:1,round:1,follow:true);
            SimEvent.Append(s,true,1,2639,target:1,round:1);
            SimEvent.Append(s,false,1,1207,target:1,round:2,miss:true);
            SimEvent.Append(s,true,1,2639,target:1,round:2,follow:true);
        });
        check(Enumerable.Range(0,3).Select(_=>history.Play(2195,1207).Rival.Stages[0]).SequenceEqual([0,0,1]),
            "从历史恢复后手铦钢刃，忽略夹在两次主动之间的带出技");
        var recast=Game(blade,striker,miss:true);
        check(recast.Play(2639,1207).Rival.Hp[0]<6000 && recast.Play(2639,1207).Mine.Stages[0]==2,
            "无天气必中，重放铦钢刃取消上一段清强");

        // R2 对手倒下前没有出手记录。用一种合法的后手选择、同一假设物防复核三段范围。
        int[] OpeningHits(double roll)
        {
            var state=BattleLab.Load(new([],[dragon],[death with {Panel=new(277,410,502,357)}]),catalog);
            var amounts=new List<int>();
            var sim=new BattleSimulation(catalog,state,new("塔那托斯起手",[],Roll:roll,CriticalMine:[2]){
                ObservePower=(mine,_,damage)=>{if(mine)amounts.Add(damage);}});
            sim.Play(2640,1714);
            sim.Play(2639,1715);
            return amounts.ToArray();
        }
        int[] low=OpeningHits(0),high=OpeningHits(1),actual=[168,204,288];
        check(low.Length==3 && high.Length==3 && Enumerable.Range(0,3).All(i=>low[i]<=actual[i] && actual[i]<=high[i]),
            $"塔那托斯首两回合三段可共用相同物防 {string.Join(',',low)} / {string.Join(',',high)}");

        int Tail(bool miss,double roll)
        {
            var state=BattleLab.Load(new([],[dragon],[fire]),catalog);
            state.Round=5;
            state.MyActive!.Stages[0]=1;
            SimEvent.Append(state,true,1,2640,miss,target:1,round:5);
            SimEvent.Append(state,false,1,2345,target:1,round:5);
            int amount=0;
            var sim=new BattleSimulation(catalog,state,new("融毁光首段目标记录",[],Roll:roll,CriticalMine:[1]){
                ReplayFirst=false,ObservePower=(mine,id,n)=>{if(mine && id==2640)amount=n;}});
            sim.Play(2638,2343);
            return amount;
        }
        int min=Tail(true,0),max=Tail(true,1),unchanged=Tail(false,1);
        check(min>0 && min<=392 && max>=392 && unchanged>0 && unchanged<392,
            $"R6 融毁光首段未中时尾段范围 {min}–{max}，首段命中同目标上限 {unchanged}");

        // R2 铦钢刃击倒塔那托斯，R3 补位后的快照没有显式的异常免疫标记。
        var previous=BattleLab.Load(new([],[dragon],[death with {Hp=0,MaxHp=633},fire]),catalog);
        previous.Round=2;
        SimEvent.Append(previous,false,1,1714,target:1,round:1);
        SimEvent.Append(previous,true,1,2639,target:1,round:2);
        SimEvent.Append(previous,true,1,2640,target:1,round:2,follow:true);
        SimEvent.Append(previous,false,1,-2,target:1,round:3);
        previous.RivalActiveIndex=2;
        var hits=new List<int>();
        var restored=new BattleSimulation(catalog,previous,new("火云补位",[]){
            ReplayFirst=true,ObservePower=(mine,_,amount)=>{if(mine)hits.Add(amount);}});
        var third=restored.Play(2640,2346);
        check(hits is [>=160 and <=201,>=265 and <=335] && third.Rival.Hp[1] is >120 and <220,
            $"补位免迷惑，后排血量变化令铦钢刃尾段强化物攻 {string.Join(',',hits)}");
        check(third.Mine.Hp[0] is >390 and <490 && third.Field==1 && third.Mine.Pp[0]==6,
            "死亡标记来源已阵亡，朱红烈焰按先固伤后威力、暴晒成功删最近技能");
        check(restored.Play(2640,2346).Rival.Hp[1]==0,"火云用过专属招后失去入场免疫");

        var stacked = BattleLab.Load(new([], [dragon with {Pp=[6,9,8,12]}], [death with { Hp = 0, MaxHp = 633 }, striker]), catalog);
        stacked.Round = 7;
        stacked.RivalActiveIndex = 2;
        SimEvent.Append(stacked, true, 1, 2640, target: 1, round: 6);
        SimEvent.Append(stacked, true, 1, 2639, target: 1, round: 7, facts: SimEvent.HitFacts.Knockout);
        SimEvent.Append(stacked, false, 1, -2, target: 1, round: 8);
        List<(uint Skill, int Damage)> stackedHits = [];
        var stackedReplay = new BattleSimulation(catalog, stacked, new("械龙双续段", [])
        {
            ReplayFirst = true,
            FollowRolls = [new(1, true, 2640, true, false)],
            ObservePower = (mine, id, damage) => { if (mine) stackedHits.Add((id, damage)); }
        });
        var stackedTurn = stackedReplay.Play(2638, 1207);
        check(stackedTurn.Mine.Pp is [6,10,8,12],"延迟的融毁光按实际相邻两回合主动招回PP");
        check(stackedHits.Select(hit => hit.Skill).SequenceEqual([2638u, 2640u, 2639u]) &&
            stackedTurn.Mine.Stages.All(stage => stage == 0),
            $"击倒后补位按原招式顺序恢复两个待结算的续段 {string.Join(',', stackedHits)}");
        stackedHits.Clear();
        stackedReplay.Play(2195, 1207);
        check(stackedHits.Select(hit => hit.Skill).SequenceEqual([2195u, 2638u]),
            "双续段各只结算一次并保留下一回合电浆雨");

        var openingBoard = BattleLab.Load(new([], [dragon], [idle, striker], Weather: 24, WeatherLeft: 6), catalog);
        var openingChain = new BattleSimulation(catalog, openingBoard, new("械龙击倒保留续段", [])
        {
            ReplayFirst = true,
            ObservePower = (mine, id, damage) => { if (mine) stackedHits.Add((id, damage)); }
        });
        openingChain.Play(2640, 1097);
        openingChain.State.RivalActive!.Hp = 1;
        openingChain.Play(2639, 1097);
        openingChain.Play(0, -2);
        stackedHits.Clear();
        openingChain.Play(2638, 1207);
        check(stackedHits.Select(hit => hit.Skill).SequenceEqual([2638u, 2640u, 2639u]),
            "连续推演主动击倒并补位时也保留两招延迟尾段");

        var tower=death with {Skills=[1714,1097]};
        var doomed=Game(tower);
        doomed.Play(1714,1097);
        check(doomed.Play(1097,1097).Rival.Hp[0]==3000 && doomed.Play(1097,1207).Rival.Hp[0]==0 &&
            doomed.State.MyActive!.Hp==633,"死亡绝境先手带出标记，击倒对手后无后手攻击");
        var offField=Game(tower,back:idle);
        offField.Play(1714,1097);
        offField.Play(-2,1097);
        check(offField.Play(1097,1097).Rival.Hp[0]==3000,"塔龙存活但已换下，替补不能带出死亡标记");
        var broken=Game(tower);
        broken.Play(1714,1097);
        broken.Play(1097,1097);
        broken.State.MyActive!.GetOrCreateGuard(1714).Turns=0;
        check(broken.Play(1097,1097).Rival.Hp[0]==3000,"塔龙仍在场但防控已失效，不能带出标记");
        var escaped=Game(idle,tower,back:idle);
        escaped.Play(1097,1714);
        escaped.Play(-2,1097);
        check(escaped.Play(1097,1097).Mine.Hp[1]==3000,"被标记者换下，死亡绝境不伤害替补");
        var fromGuard=Game(tower,setup:s=>{
            s.Round=2;
            s.MyActive!.GetOrCreateGuard(1714).SetDuration(3);
            SimEvent.Append(s,true,1,1714,target:1,round:1);
        });
        check(fromGuard.Play(1097,1097).Rival.Hp[0]==0,"恢复防控与首回合施放记录后能按时带出标记");

        SimPet beast=new(2474,567,[1864,1863,1862,1861],327,MaxHp:644,Panel:new(545,460,322,370));
        var ward=Game(dragon,beast,setup:s=>{
            s.Round=4;
            s.RivalActive!.ImmuneDebuff=true;
            SimEvent.Append(s,false,1,1861,target:1,round:3);
            SimEvent.Append(s,false,1,1862,target:1,round:4);
        });
        var fifth=ward.Play(2638,1863);
        var sixth=ward.Play(2638,1863);
        var seventh=ward.Play(2638,1863);
        check(fifth.Rival.Hp[0]==566 && sixth.Rival.Hp[0]==565 && seventh.Rival.Hp[0]==564,
            "五灵神兽从战报恢复虚空遁隐，连续三个回合电浆雨均只扣一点");
        check(ward.Play(2638,1863).Rival.Hp[0]<530,"虚空遁隐未续开则减伤按期结束");
        var purified=Game(beast,back:idle,setup:s=>{
            s.MySpirits[1].Stages[4]=-2;
            s.MySpirits[1].Buffs.Add(new(3,1,0));
        });
        purified.Play(1862,1097);
        check(purified.State.MySpirits[1].Stages[4]==-2 && purified.State.MySpirits[1].Buffs.Count==0,
            "虚空遁隐净化场下异常但保留实战中的速度负面");
        check(Game(dragon).Play(2195,1097).FieldLeft==5,"电磁涡轮施放后铁壁剩五回合");

        SimPet archer=new(2252,500,[1522,1464,1524,1516],300,MaxHp:2000);
        var light=Game(archer,dragon,setup:s=>s.RivalActive!.Stages[0]=4).Play(1524,2639);
        check(light.Mine.Hp[0]==1000,$"苍穹之光按现面板回复30%并逐段限伤100 {string.Join(',',light.Actions)}，剩 {light.Mine.Hp[0]}");
        var bow=Game(archer,miss:true);
        var shot=bow.Play(1516,1097);
        check(shot.Mine.Stages[0]==1 && shot.Rival.Hp[0]==3000 && bow.Play(1522,1097).Mine.Hp[0]>500,
            "落日弓首回未中仍强化，后续暴击回血");
        var bowTail=Game(archer, idle with {Hp=6000},setup:s=>{
            s.Round=1;
            SimEvent.Append(s,true,1,1516,target:1,round:1);
        }).Play(1522,1097);
        var missedBow=Game(archer, idle with {Hp=6000},setup:s=>s.Round=1).Play(1522,1097);
        check(bowTail.Mine.Hp[0]-500==(missedBow.Rival.Hp[0]-bowTail.Rival.Hp[0])*3/10 && bowTail.Mine.Hp[0]>500,
            "落日弓带出只回复暴击伤害的30%");
        check(Game(archer,idle with {Hp=2000,MaxHp=3000},miss:true).Play(1464,1097).Rival.Hp[0]==1700,
            "黄金冲击落空仍追加已损精力三成固伤");
        check(Game(death with {Skills=[958]}).Play(958,1097).Mine.Stages[2]==2,"升龙咆哮伤害后提升两级魔攻");
        var blessed=Game(new(2717,100,[1379],300,MaxHp:1000)).Play(1379,1097);
        check(blessed.Mine.Hp[0]==600 && blessed.Mine.Stages.Take(5).Count(x=>x==2)==2,"神圣庇护随机强化两项");
        var warm=Game(new(3233,672,[1834],300),miss:true,field:2,setup:s=>s.MyActive!.Stages[1]=-3).Play(1834,1097);
        check(warm.Mine.Stages[1]==3 && warm.Field==21 && warm.Rival.Hp[0]==2880,"炎日温风未中仍倒置、固伤并锁场");
        var ore=Game(new(3008,587,[2811],300)).Play(2811,1097);
        check(ore.Rival.Stages[1]==-1 && ore.Rival.Stages[3]==-1,"流金铄石未受伤时降低对手双防");

        // 15:08 败局，验证同一局面从实战历史和连续模拟进入时都能正确结算。
        var bell=new SimPet(3400,708,[3893,3890,3892,3891],214,Talent:125,Panel:new(549,460,186,370));
        var echo=Game(bell with {Hp=300,MaxHp=708},idle);
        var asleep=echo.Play(3890,1097);
        check(asleep.Field==24 && asleep.Mine.Hp[0]==654 && asleep.Mine.Guards.Contains(6),
            "梦呓回响先回半血，再开乐园与六回合防控");
        var foe=idle with {Skills=[2639,1097,1768,3892],Speed=180};
        var fades=Game(bell with {Hp=591,MaxHp=708},foe);
        var smile=fades.Play(3891,1097);
        check(smile.Mine.Hp[0]==637 && smile.Rival.Hp[0]==2893,
            "半血以上褪色笑颜也回复已损四成，固定伤害读取基础速度");
        var silence=Game(bell,foe,setup:s=>s.RivalActive!.Stages[0]=2);
        var play=silence.Play(3892,3892);
        check(play.Rival.Stages[0]==0 && play.Rival.Stages[1]==-2 && play.Rival.Pp[3]==8,
            "嬉戏零落双攻达标清强、两次降防，12PP删3再计对手主动消耗");
        var missedBell=Game(bell with {Hp=626,MaxHp=708},foe,miss:true,field:24,setup:s=>{
            s.Round=3;s.WeatherEndRound=8;
            for(uint r=1;r<=3;r++)
                s.SimHistory=new(s.SimHistory,false,1,1,1207,false){Round=r,RaisedOffense=true};
        });
        var noPlay=missedBell.Play(3892,1097);
        check(noPlay.Mine.Hp[0]==682 && noPlay.Rival.Hp[0]==3000 && noPlay.Rival.Stages[1]==0,
            $"嬉戏零落未中只结算守誓者，三层零落乐园回56，实得{noPlay.Mine.Hp[0]-626}");
        var ring=Game(bell,foe);
        var fired=ring.Play(3893,1097);
        check(fired.Rival.Pp[3]==11 && fired.Rival.Pp[0]==9,"空铃守誓先手各格固定删1PP");
        var nextRing=ring.Play(3890,1768);
        check(nextRing.Rival.Hp[0]<fired.Rival.Hp[0]-30 && nextRing.Mine.Stages[0]==1,
            "空铃守誓记录对手变化招，次回合改用威力招带出续段");
        var held=Game(bell,foe);
        var same=held.Play(3893,1097);
        check(held.Play(3890,1097).Rival.Hp[0]==same.Rival.Hp[0],"对手连续变化技能不触发空铃续段");
        var recastBell=Game(bell,foe);
        recastBell.Play(3891,1097);
        var gifted=recastBell.Play(3891,1097);
        check(gifted.Mine.Stages[0]==1 && gifted.Mine.Stages[2]==1,"重用褪色笑颜不吞前一次先手双攻");
        var rage=Game(bell,foe,setup:s=>{
            s.Round=3;
            s.SimHistory=new(null,false,1,1,1207,false){Round=1,RaisedOffense=true,HitReserve=true};
            SimEvent.Append(s,true,1,-2,target:1,round:2);
            SimEvent.Append(s,true,2,-1,target:1,round:3);
        },back:idle);
        check(rage.Play(3892,1097).Field==24,"队友受波及触发狂暴，换下重返后嬉戏仍召乐园");
        var dagger=Game(bell with {Hp=500,MaxHp=708},foe,miss:true,setup:s=>{
            s.Round=3;
            s.SimHistory=new(null,false,1,1,1207,false){Round=1,RaisedOffense=true};
            SimEvent.Append(s,true,1,-2,target:1,round:2,forced:true);
            SimEvent.Append(s,true,2,-1,target:1,round:3);
        },back:idle);
        check(dagger.Play(3892,1097).Mine.Hp[0]==500 && dagger.Play(3892,1097).Field==24,
            "被驱逐清空零落但保留狂暴，嬉戏未中不召乐园");
        var ink=idle with {Species=3338,Hp=467,MaxHp=708,Skills=[3744,3748]};
        var star=Game(new(3114,430,[3133,3135],300,MaxHp:702,Pp:[1,10]),ink,
            setup:s=>s.RivalActive!.GetOrCreateGuard(3744).SetDuration(5),back:idle with {Hp=100,MaxHp=1000});
        var drain=star.Play(3133,3748);
        check(drain.Mine.Hp[0]==523 && drain.Mine.Hp[1]==193,
            "星河动合无形按减免前93吸取并回复队友，墨菲斯减伤单独结算");
        var king=Game(dragon,new(2374,684,[1410,1640,1639,1442],337,Panel:new(292,503,454,370)));
        var firstKing=king.Play(2640,1410);
        check(firstKing.Rival.Hp[0]>500 && firstKing.Mine.Pp[0]==3,"先锋君主免迷惑，融毁光不能斩杀，后手吸风饮露正常删除PP");
        var giant=new SimPet(3300,653,[1305,1768,3650,3651],254,Talent:105,Excited:true,Panel:new(529,460,216,370));
        var quiet=giant with {Hp=308,MaxHp=640,Skills=[1768,3651,1795,3650]};
        var safe=Game(quiet,first:false).Play(1795,1097);
        check(safe.Mine.Hp[0]==519 && safe.Mine.Stages[0]==0 && safe.Mine.Stages[5]==0,
            $"12:27 R27 静默后手未受伤，激发态回复211，实际剩{safe.Mine.Hp[0]}");
        var quick=Game(quiet).Play(1795,1097);
        check(quick.Mine.Hp[0]==519 && quick.Mine.Stages[0]==1 && quick.Mine.Stages[5]==1 &&
            quick.Rival.Hp[0]<safe.Rival.Hp[0],"静默先回血再提物攻和命中，强化计入本次威力");
        foreach(var (remaining,recovery) in new[]{(200,500),(201,300),(500,300),(501,150),(800,150),(801,0)})
        {
            var counter=Game(idle with {Hp=(ushort)(remaining+100),MaxHp=1000,Skills=[1795]},
                idle with {Hp=5000,MaxHp=8000,Skills=[1313]},first:false,setup:s=>{
                    s.MyActive!.ImmuneStatus=32768;
                    s.MyActive.FieldStatusKnown=true;
                }).Play(1795,1313);
            check(counter.Mine.Hp[0]==remaining+recovery && counter.Actions.Last()=="扣120",
                $"静默受击后剩{remaining}回{recovery}并追加120，实际剩{counter.Mine.Hp[0]} {string.Join(',',counter.Actions)}");
        }
        var revisit=Game(giant,setup:s=>{
            s.Round=16;
            s.MyActive!.Stages[1]=s.MyActive.Stages[3]=1;
            SimEvent.Append(s,true,1,3651,target:1,round:2);
            SimEvent.Append(s,true,1,-2,target:1,round:3);
            SimEvent.Append(s,true,2,-1,target:1,round:16);
        },back:dragon).Play(3651,1097);
        check(revisit.Mine.Stages[1]==2 && revisit.Mine.Stages[3]==2,"12:35 R17 水晶巨人返场重新挂电子，双防再升一级");
        var meter=Game(giant with {Hp=3000},idle with {Hp=6000,Skills=[23]});
        int startPp=catalog.Skill(23)!.PpMax;
        check(meter.Play(3651,23).Rival.Pp[0]==startPp-1,"极矩当回合仅扣已提交的普通PP");
        for(int i=1;i<=3;i++)
        {
            var charged=meter.Play(3651,23);
            check(charged.Mine.Stages[1]==1 && charged.Mine.Stages[3]==1 &&
                charged.Rival.Pp[0]==startPp-1-2*i && meter.State.RivalActive!.ExtraPp==(i<3),
                $"极矩后第{i}次额耗覆盖完整自然回合");
        }
        var reapplied=meter.Play(3651,23);
        check(reapplied.Rival.Pp[0]==startPp-8 && reapplied.Mine.Stages[1]==2 && reapplied.Mine.Stages[3]==2 &&
            meter.State.RivalActive!.ExtraPp,"同一次在场电子到期后再赋予，双防再升，已提交的技能仍按普通消耗");
        var recovered=Game(giant,setup:s=>{
            s.Round=5;
            s.MyActive!.Stages[1]=s.MyActive.Stages[3]=1;
            SimEvent.Append(s,true,1,3651,target:1,round:1);
        }).Play(3651,1097);
        check(recovered.Mine.Stages[1]==2 && recovered.Mine.Stages[3]==2,"恢复实战历史时旧极矩和已有双防不阻止再次强化");
        var swordBoard=BattleLab.Load(new([],[dragon with {Hp=3000},new SimPet(3338,500,[3744],300)],
            [new SimPet(3333,5000,[3730,3731,3732],310,Talent:111),
             idle with {Hp=267,MaxHp=800},fire with {Hp=265,MaxHp=800}]),catalog);
        swordBoard.Round=1;
        swordBoard.SimHistory=new(null,false,2,2,-1,false){Round=1};
        var sword=new BattleSimulation(catalog,swordBoard,new("剑心克制",[]){ReplayFirst=true});
        var struck=sword.Play(2639,3730);
        check(struck.Rival.Hp[1]==267 && struck.Rival.Hp[2]==465,
            $"剑心受克制只治疗最低精力存活队友 {string.Join(',',struck.Rival.Hp)}");
        var capped=Game(giant,giant with {Hp=360,MaxHp=654,Skills=[3652,3651,1768,3650]},setup:s=>{
            s.MyActive!.Stages[0]=s.MyActive.Stages[1]=s.MyActive.Stages[3]=1;
        });
        check(capped.Play(1768,3652).Rival.Hp[0]==0,"泰山压顶固伤取限伤前威力伤害，激发态120限伤不能令巨人存活");
        // R35 同为先手值10时由速度决定顺序，不用实战中点9速时的先后手覆盖推演。
        var fastGiant=giant with {Hp=360,MaxHp=654,Speed=295,Skills=[3652,3651,1768,3650],Panel=new(542,483,187,336)};
        BattleSimulation.Turn Mirror(int move,ushort rivalSpeed,double roll)
        {
            var state=BattleLab.Load(new([],[fastGiant,dragon],[giant with {Hp=503,MaxHp=653,Speed=rivalSpeed},dragon],
                Weather:4,WeatherLeft:6),catalog);
            state.MyActive!.GetOrCreateGuard(3650).SetDuration(6);
            state.RivalActive!.Stages[0]=state.RivalActive.Stages[1]=state.RivalActive.Stages[3]=1;
            return new BattleSimulation(catalog,state,new("水晶巨人同先手",[],Roll:roll)).Play(move,1768);
        }
        foreach(double roll in new[]{0.0,0.5,1.0})
        {
            var matrix=Mirror(3651,254,roll);
            check(matrix.Field==18 && matrix.Mine.Stages[1]==1 && matrix.Mine.Stages[3]==1 &&
                matrix.Mine.Hp[0]>0 && matrix.Rival.Hp[0]<503,"极矩耦合抢先换陨石、加双防后接泰山压顶存活");
        }
        check(Mirror(3651,296,0.5).Mine.Hp[0]==0 && Mirror(3652,254,0.5).Mine.Hp[0]==0,
            "同先手慢一速或选择荷旋互生时，泰山压顶先击倒水晶巨人");
        check(BattleMatchup.DamageMultiplier(BattleMatchup.Relation(9,catalog.Spirit(3300),0,false))==3 &&
            BattleMatchup.DamageMultiplier(1)==2 && BattleMatchup.DamageMultiplier(0)==1 &&
            BattleMatchup.DamageMultiplier(-1)==.5 && BattleMatchup.DamageMultiplier(-2)==.25,
            "土打水晶双重克制为三倍，单克与抵抗档位不变");
        foreach(bool marked in new[]{false,true})
        {
            var board=BattleLab.Load(new([], [giant],[giant with {Hp=6000,Skills=[23]}]),catalog);
            if(marked)board.RivalActive!.TalentDisplayMarks["timed-target/crystal_electron"]=
                new("crystal_electron","电子","1",false,"电子1层·剩2回合");
            var battle=new BattleSimulation(catalog,board,new("双重克制与电子",[],Roll:.5){RecordedAccuracy=true,ReplayFirst=true});
            var range=BattleDamageCalculator.Power(100,catalog.Skill(1768)!.PowerValue,529,460,0,0,marked?3.75:3)!.Value;
            int raw=BattleDamageCalculator.ResolvePower(range,.5,false,100);
            var outcome=battle.Play(1768,23);
            check(outcome.Rival.Hp[0]==6000-Math.Min(raw,120)-raw*30/100,
                $"泰山双克三倍，电子仅乘一次，威力限伤前派生固伤 {marked} {raw} {string.Join(',',outcome.Actions)}");
        }
        // 双克改为三倍后提高测试攻击面板，保证追加段仍能触及360的限伤阈值。
        var shell=Game(dragon,giant with {Panel=new(800,460,216,370)},back:idle with {Hp=0,MaxHp=3000},first:false,setup:s=>{
            s.Round=25;
            s.RivalActive!.Stages[0]=s.RivalActive.Stages[1]=s.RivalActive.Stages[3]=1;
            s.SimHistory=new(null,true,2,1,-1,false){Round=17,EntryRound=16};
            SimEvent.Append(s,false,1,2640,target:1,round:17,targetLoss:90,targetDamageHits:1);
            SimEvent.Append(s,false,1,2640,target:1,round:18,targetLoss:180,targetDamageHits:1);
        });
        check(shell.Play(2195,1768).Mine.Hp[0]==19,"补位归属偶数回合，两次限伤后依次限270和360");
        foreach(bool detailed in new[]{true,false})
        {
            var coldReplay=Game(dragon with {Hp=375,MaxHp=662},idle,back:idle with {Hp=0,MaxHp=3000},setup:s=>{
                s.Round=32;
                s.SimHistory=new(null,true,2,1,-1,false){Round=31,EntryRound=30};
                SimEvent.Append(s,false,1,3115,target:1,round:31,targetLoss:189,targetDamageHits:16,
                    machineTargetChanges:detailed?[new(8,-90,572),new(8,-99,473)]:null);
                SimEvent.Append(s,false,1,3113,target:1,round:32,targetLoss:98,targetDamageHits:1);
            });
            int actualHp=coldReplay.Play(2638,1097).Mine.Hp[0];
            check(actualHp==(detailed?615:575),$"12:27 R33 电浆雨按冷库分段恢复限伤，缺分段不猜 {detailed} {actualHp}");
        }
        var wolf=new SimPet(3116,719,[3114,3115,3113,3112],298,Talent:50,Panel:new(607,460,216,350));
        var protectedWolf=Game(wolf,quiet with {Hp=640},setup:s=>{
            s.Round=26;
            s.RivalActive!.Stages[0]=s.RivalActive.Stages[1]=s.RivalActive.Stages[3]=1;
            SimEvent.Append(s,true,1,3112,target:1,round:24);
            SimEvent.Append(s,true,1,3115,target:1,round:25);
            SimEvent.Append(s,true,1,3113,target:1,round:26);
        }).Play(3112,1795);
        check(protectedWolf.Mine.Hp[0]==589,$"12:27 R27 冷库耗4再战斧耗2，剩24枚令静默限伤130 {string.Join(',',protectedWolf.Actions)}");
        var axe=Game(wolf,giant,setup:s=>{
            s.Round=38;
            SimEvent.Append(s,true,1,3113,target:1,round:38);
            SimEvent.Append(s,false,1,1768,target:1,round:38);
        });
        var repeatAxe=axe.Play(3113,1768);
        check(repeatAxe.Rival.Pp[1]==catalog.Skill(1768)!.PpMax-1,"战斧弹药已消耗，恢复历史后不能重复删4PP");
        var storm=Game(giant,idle,setup:s=>{
            s.Round=36;
            SimEvent.Append(s,true,1,1305,target:1,round:36);
        });
        check(storm.Play(3650,1097).Rival.Hp[0]<3000,"恢复电磁风暴后仍会在电荷跃迁时带出固伤");
        var songGuard=Game(new(3233,202,[3423],300,MaxHp:718),setup:s=>{
            s.Round=28;
            s.SimHistory=new(null,true,1,1,3423,false){Round=28,OpeningFieldLeft=3};
        });
        check(songGuard.Play(3423,1097).Mine.Hp[0]==591,"砚断曲终无场重施保留上次清场的30回血");
        var force=Game(death,first:false);
        force.Play(1321,1207);
        check(force.LegalActions(false) is [1207],"物盛则衰后手删 PP 后诱导");
        int Struck(byte pp)=>Game(death,idle with {Pp=[1,pp,1,1]},false).Play(1321,1207).Rival.Hp[0];
        check(Struck(4)-Struck(3)==200,"物盛则衰删空后追加200固伤");
        var dan=Game(fire with {Hp=110,MaxHp=649,Pp=[8,2,8,6]},setup:s=>{
            s.Round=5;
            SimEvent.Append(s,true,1,2345,target:1,round:5);
        }).Play(2343,1097);
        check(dan.Mine.Hp[0]==564 && dan.Mine.Shield==180,"赤云绯雾尾段回血一次，丹成体筑按已损2PP起盾");

        var song=Game(frog with {Hp=900,MaxHp=2000},setup:s=>s.MyActive!.Shield=20);
        var cap=song.Play(1849,1207);
        check(cap.Mine.Hp[0]>=1800 && song.State.MyActive!.ImmuneDebuff,"乐以道合回血、免负面及限伤");
        var shift=Game(frog with {Pp=[5,6,5,4]},setup:s=>{
            s.RivalActive!.Stages[2]=2;s.RivalActive.StageLockTurns=4;
        }).Play(1851,1097);
        check(shift.Mine.Stages[2]==2 && shift.Rival.Stages[2]==0 && shift.Mine.Pp[1]==7,
            "变调演奏扣费后奇数分支穿锁转强并回 PP");
        var wander=Game(frog with {Hp=500,MaxHp=2000},setup:s=>{
            s.MyActive!.Stages[1]=-2;s.MyActive.Buffs.Add(new(3,1,0));
        }).Play(1402,1097);
        check(wander.Mine.Hp[0]==1500 && wander.Mine.Stages[1]==0 && wander.Mine.Stages[6]==4,
            "逍遥游读取净化前项数");
        var wings=Game(wing with {Hp=500,MaxHp=2000}).Play(1493,1097);
        check(wings.Mine.Hp[0]==1500 && wings.Mine.Stages[1]==1 && wings.Mine.Stages[3]==1,"列王守护双防回复");
        check(Game(wing,dragon).Play(1522,2195).Mine.Stages[0]==2,"圣裁恐惧被免疫时物攻+2");
        var ritual=Game(priest with {Hp=100,MaxHp=2000},field:1);
        check(ritual.Play(2452,1097).Mine.Hp[0]==1100 && ritual.Play(2454,1097).Mine.Hp[0]==2000,
            "巫祀典仪召唤失败下回合额外回血");
        var stone=Game(priest with {Pp=[0,1,0,3]},back:idle with {Hp=100,MaxHp=3000}).Play(2454,1097);
        check(stone.Mine.Stages[2]==1 && stone.Mine.Pp is [2,2,2,2] && stone.Mine.Hp[1]>100,
            "御石之法强化魔攻，空槽多回复1PP并治疗后排");
        var sand=Game(priest,miss:true).Play(195,1097);
        check(sand.Field==18 && sand.Rival.Hp[0]==3000,"沙石暴未命中只起陨石");
        var grass=Game(priest,miss:true);
        var opening=grass.Play(2453,1097);
        var next=grass.Play(2452,1097);
        check(opening.Rival.Hp[0]==3000 && next.Rival.Hp[0]<3000,"灵草汇聚首段未命中仍可带出");
        var both=Game(priest,idle with {Hp=9000});
        int hp=both.Play(195,1097).Rival.Hp[0];
        int afterGrass=both.Play(2453,1097).Rival.Hp[0];
        check(hp<9000 && hp-afterGrass>400 && afterGrass-both.Play(2452,1097).Rival.Hp[0]>400,
            "沙石暴持续期间发动灵草汇聚，两招续段分别结算");
    }
}

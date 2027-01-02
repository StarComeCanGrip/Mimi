using MxClient.Core.Combat;

internal static class PhotographyChecks
{
    private sealed class Probe(CombatCatalog catalog):ZeroSearch(catalog)
    {
        internal float[] Read(BattleSimulation sim,bool upgraded)
        {
            int[] keys=[int.MinValue,0,-2368,-3432,1097,1750,3970,BattleContextKey];
            Vocabulary(upgraded?[..keys,TeamEffectKey]:keys,true);
            var x=new float[Width];
            Encode(sim.State,true,x,simulation:sim);
            return x;
        }
    }

    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet photo=new(3432,713,[3971,3969,3970,3968],355,Talent:131,Panel:new(190,370,550,460));
        SimPet idle=new(2368,5000,[1097,1748,1749,1750],250,Panel:new(250,350,350,350));
        BattleSimulation Game(SimPet pet,SimPet enemy,int field=0,SimLine? line=null)
        {
            var board=BattleLab.Load(new([],[pet,idle],[enemy],Weather:field,WeatherLeft:5),catalog);
            board.MyActive!.Closeness=100;
            return new(catalog,board,line??new("相册",[]){RecordedAccuracy=true});
        }
        var album=Game(photo,idle);
        (float,float) Marks(BattleSimulation sim)=>sim.LadderMarks(sim.State.MyActive!,sim.State.RivalActive!);
        check(album.PartialMoves.Length==0,"姝绒四招专属结算");
        album.Play(3968,1097);
        var fork=album.Fork();
        album.Play(3968,1097);
        check(Marks(fork)==(.25f,0f) && Marks(album)==(.25f,1/6f),"同招重拍只加残影，搜索分支各自保存相册");
        album.Play(3968,1748);
        album.Play(3968,1749);
        album.Play(3968,1750);
        check(Marks(album)==(1f,.5f) && album.State.MyActive!.ImmuneDebuff,"满幅立即加两张残影并免疫负面");
        album.Play(3970,1097);
        check(Marks(album)==(1f,2/6f) && album.State.MyActive!.Stages[2]==1,"抓拍消耗满幅残影并强化魔攻");
        album.Play(-2,1749);
        album.Play(-1,1748);
        check(Marks(album)==(1f,2/6f) && album.State.MyActive!.ImmuneDebuff,"换下保留相册与满幅");
        var focus=Game(photo with {Hp=100,MaxHp=713},idle,1);
        var focused=focus.Play(3969,1097);
        check(focused.Field==21 && focused.FieldLeft==4 && focused.Mine.Hp[0]==322 &&
            focused.Rival.Pp[1]==catalog.Skill(1748)!.PpMax-1,"对焦锁场四回合、群删、三成回血加九张相纸");
        var miss=Game(photo with {Hp=100,MaxHp=713},idle,1,new("未中",[],MissMine:[1]){RecordedAccuracy=true});
        var missed=miss.Play(3969,1097);
        check(missed.Field==1 && missed.Mine.Hp[0]==109 && missed.Rival.Pp[1]==catalog.Skill(1748)!.PpMax &&
              Marks(miss)==(.25f,0f),"对焦未中仍拍照，免疫外不执行技能主动效果");
        int hits=0;
        var chain=Game(photo,idle,0,new("茄子",[]){RecordedAccuracy=true,
            ObservePower=(mine,id,_)=>{if(mine && id==3971)hits++;}});
        chain.Play(3971,1097);
        chain.Play(3971,1749);
        for(int i=0;i<3;i++)chain.Play(3968,1750);
        check(hits==4 && Marks(chain)==(.25f,2/6f),"重复点击茄子重置续段，额外段不拍照");
        var big=photo with {Talent=0,Panel=new(300,350,2400,350)};
        var defend=Game(photo with {Shield=100},big,0,new("盾后限伤",[]){ReplayFirst=false});
        var capped=defend.Play(3970,3970);
        check(capped.Mine.Shield==0 && capped.Mine.Hp[0]==523,"构图先扣盾再限二百，主动后十张相纸回复");

        var snow=idle with {Hp=175,MaxHp=700};
        var exact=Game(snow,idle);
        exact.Play(1750,1097);
        check(exact.TeamBlessing(exact.State.MyActive!)==(1f,.8f,0f),"正好四分之一精力不触发圣光锁强");
        var low=Game(snow with {Hp=174},idle);
        low.State.RivalActive!.Stages[0]=2;
        low.Play(1750,1097);
        for(int i=0;i<5;i++)low.Play(i%2==0?1748:1097,i%2==0?1749:1748);
        check(low.TeamBlessing(low.State.MyActive!)==(0f,0f,1f) && low.State.RivalActive!.Stages[0]==0 &&
            low.State.MySpirits.Concat(low.State.RivalSpirits).All(q=>q.StageLockTurns>0),
            "低血触发即永久锁强，留场超过五回合时增伤独立到期");
        exact.Play(-2,1097);
        exact.Play(-1,1097);
        for(int i=0;i<5;i++)exact.Play(i%2==0?1748:1097,i%2==0?1749:1748);
        check(exact.TeamBlessing(exact.State.MySpirits[1])==(1f,1f,0f),"提前下场再登场，全队永久保留祝福");
        var history=BattleLab.Load(new([],[snow,idle],[idle]),catalog);
        history.MySpirits[0].Closeness=100;
        history.Round=10;
        history.SimHistory=new(new(new(null,true,1,1,1750,false){Round=1},true,1,1,-2,false){Round=2},
            true,2,1,-1,false){Round=3};
        var restored=new BattleSimulation(catalog,history,new("历史祝福",[]));
        check(restored.TeamBlessing(restored.State.MySpirits[1])==(1f,1f,0f),"历史重放保留换下时已永久的增伤");
        var probe=new Probe(catalog);
        var old=probe.Read(restored,false);
        var updated=probe.Read(restored,true);
        history.SimHistory=null;
        var clean=new BattleSimulation(catalog,history,new("无祝福",[]));
        check(old.SequenceEqual(probe.Read(clean,false)) &&
            updated.Zip(probe.Read(clean,true)).Count(v=>v.First!=v.Second)==2,
            "旧词表输出保持不变，新词表可区分同面板下的祝福强度和期限");
        int WithBlessing(bool use)
        {
            int hit=0;
            var board=BattleLab.Load(new([],[snow,photo],[idle]),catalog);
            board.MyActive!.Closeness=100;
            var sim=new BattleSimulation(catalog,board,new("增伤",[]){RecordedAccuracy=true,
                ObservePower=(mine,id,n)=>{if(mine && id==3970)hit=n;}});
            sim.Play(use?1750:1097,1097);
            sim.Play(-2,1748);
            sim.Play(3970,1097);
            return hit;
        }
        int normal=WithBlessing(false),boosted=WithBlessing(true);
        check(normal>0 && Math.Abs(boosted-normal*1.2)<2,$"满亲密祝福换下后队友实测增加两成威力伤害 {normal}→{boosted}");
        SimPet soul=new(3297,652,[3640,3642,1786,399],357,Talent:104,Panel:new(155,322,474,304));
        var dream=Game(soul,idle);
        dream.Play(3640,1097);
        check(dream.State.MyActive!.ImmuneDebuff,"织梦迷魂免负保留至下次行动前");
        dream.Play(3642,1097);
        check(!dream.State.MyActive!.ImmuneDebuff,"游灵惊魂后不再享受织梦迷魂免负");
        var albumHistory=BattleLab.Load(new([],[photo],[soul]),catalog);
        albumHistory.Round=1;
        albumHistory.SimHistory=new(new(null,true,1,1,3968,false){Round=1},false,1,1,399,false){Round=1};
        var replay=new BattleSimulation(catalog,albumHistory,new("知己知彼续段",[]){RecordedAccuracy=true});
        check(replay.LegalActions(false) is [399] && Marks(replay)==(.25f,0f),"相册从同回合后手动作恢复");
        replay.Play(3968,399);
        check(replay.FirstSide=="Mine" && Marks(replay)==(.25f,0f),"知己知彼被动续段后发且不拍作新指令");
        int Shot(int chosen)
        {
            int actual=0;
            var shot=Game(photo,idle,0,new("抓拍",[]){RecordedAccuracy=true,ReplayFirst=true,
                ObservePower=(mine,id,n)=>{if(mine && id==3970)actual=n;}});
            shot.Play(3968,1097);
            var before=shot.State.RivalActive!.Hp;
            var result=shot.Play(3970,chosen);
            check(before-result.Rival.Hp[0]==actual+Math.Min(200,actual*2/5),"有任意匹配照片则追加四成固伤");
            return actual;
        }
        int crit=Shot(1097),ordinary=Shot(1750);
        check(ordinary>0 && Math.Abs(crit-ordinary*2)<=2,"仅本回合选中已拍技能时抓拍必暴击");
        var early=Game(photo,idle,0,new("先手抓拍",[]){RecordedAccuracy=true,ReplayFirst=true});
        var last=early.Play(3968,1097);
        var snapped=early.Play(3970,1750);
        check(snapped.Rival.Pp[0]==last.Rival.Pp[0]-3 && snapped.Rival.Pp[3]==last.Rival.Pp[3]-1,
            "先手抓拍扣对手最近已出过的技能3PP，未出手招只扣自然消耗");
        var swapBoard=BattleLab.Load(new([],[photo],[idle,idle]),catalog);
        var swap=new BattleSimulation(catalog,swapBoard,new("抓拍对换宠",[]){ReplayFirst=true});
        var used=swap.Play(3968,1097);
        swap.Play(3970,-2);
        check(swap.State.RivalSpirits[0].KnownPpAt(0)==used.Rival.Pp[0],
            "R23 先手抓拍面对换宠不回删旧技能");
        var park=Game(photo,idle,24);
        park.Play(3968,1097);
        park.Play(3968,1097);
        park.State.MyActive!.Hp=100;
        var withGhost=park.Play(3969,1097);
        check(withGhost.Mine.Hp[0]==100+217+7,"对焦先清乐园再按一张残影增疗，另回7点相纸精力");
        int RepeatLoss(bool first)
        {
            var sim=Game(photo,idle,0,new("重复招",[]){RecordedAccuracy=true,ReplayFirst=first});
            var old=sim.Play(3968,1097);
            return old.Rival.Pp[3]-sim.Play(3971,1097).Rival.Pp[3];
        }
        check(RepeatLoss(true)==1 && RepeatLoss(false)==2,"茄子在重复动作已执行时才追加群删");
        var camera=BattleLab.Load(new([],[photo],[idle]),catalog).MyActive!;
        camera.OwnStats=null;
        camera.OwnPanelSpeed=null;
        camera.Affiliation=4;
        new BattleGear(0,0,90,90,0,120).Restore(camera);
        BattlePanelEstimate Estimate()=>BattlePanelEstimate.From(camera,catalog.Spirit(3432),new(50,50,50,50,50));
        check(Estimate() is {HpEffort:252,Speed:<349,Magic:>=600},"高精力魔攻姝绒保留速度投入上限");
        camera.OwnStats=new(140,300,410,320);
        camera.OwnPanelSpeed=355;
        check(Estimate() is {Speed:355,Magic:550},"实测面板覆盖姝绒的未知配点估计");
        var locked=Game(soul,photo,21,new("织梦锁场",[]){RecordedAccuracy=true,ReplayFirst=false});
        locked.Play(3640,3968);
        check(locked.State.RivalActive!.ExtraPp,"乐园召唤失败后立即可见额耗状态");
        var cost=locked.Play(1786,3968);
        check(cost.Rival.Pp[3]==catalog.Skill(3968)!.PpMax-3 && locked.State.RivalActive!.ExtraPp,
            "织梦的额耗在下次对手出招时执行并延续");
        locked.Play(-2,3968);
        check(!locked.State.RivalActive!.ExtraPp,"R44 萌少换下后清除织梦额耗");
        var rescueBoard=BattleLab.Load(new([],[photo],[soul]),catalog);
        var snap=ExperienceBoard.Capture(rescueBoard);
        var evidence=new ExperienceAction("Mine",1,"Skill",1,3971,TargetLoss:219,
            TargetHpChanges:[new(1,-219,1),new(1,195,196)]);
        var events=BattleSimulation.RecordedEvents([new(44,snap,[evidence],snap)]);
        check(events!=null && (events.Facts&SimEvent.HitFacts.Rebirth)!=0,"萌少保留一点后受减疗回复仍记录已复生");
    }
}

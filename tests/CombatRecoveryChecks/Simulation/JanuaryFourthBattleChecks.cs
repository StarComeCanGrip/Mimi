using MxClient.Core.Combat;
using MxClient.Core.Replay.Recovered;

internal static class JanuaryFourthBattleChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool,string> check)
    {
        var idle=new SimPet(3171,1000,[551],300);
        var snow=new SimPet(2368,700,[1748,1749,1750,1097],450);
        var snowStart=BattleLab.Load(new([], [snow,idle],[idle,snow with {Hp=701}]),catalog);
        check(snowStart.MyActive!.Hp==700 && snowStart.RivalSpirits[1].Hp==701,"普通开局不压光雪");
        ZeroTrial.ApplyLightSnowOpening(snowStart);
        check(snowStart.MyActive.Hp==139 && snowStart.RivalSpirits[1].Hp==140 &&
            snowStart.MySpirits[1].Hp==1000 && snowStart.RivalActive!.Hp==1000,"光雪按最终面板取严格低于20%的最大整数，双方前后排一致");
        var lowSnow=new BattleSimulation(catalog,snowStart,new("光雪低血锁强",[]));
        lowSnow.Play(1750,551);
        check(lowSnow.State.MySpirits.Concat(lowSnow.State.RivalSpirits).All(q=>q.StageLockTurns==255),
            "光雪低血开圣光祝福后双方场上和场下均锁强");
        foreach(uint species in new uint[]{2302,3095})
        {
            var preset=BagLeague.Defaults().Single(q=>q.Id==species);
            check(preset.Moves.SequenceEqual(new ushort[]{1584,101,1445,1181}),$"{species} 飞儿配招槽序");
            var fei=new SimPet(species,2000,preset.Moves,400);
            var foe=new SimPet(3171,2000,[241,247,1181,1445],300);
            BattleSimulation Wind(bool miss=false,bool fast=false)=>new(catalog,
                BattleLab.Load(new([], [fei],[foe with {Speed=(ushort)(fast?500:300)}]),catalog),
                new("混乱龙息",[],MissMine:miss?[1]:[]));
            var hit=Wind();
            hit.Play(1445,241);
            var passive=Wind();
            passive.Play(1445,247);
            check(hit.State.MyActive!.Hp==2000 && hit.State.RivalActive!.Hp<passive.State.RivalActive!.Hp &&
                hit.State.RivalActive.Stages[0]==1 && passive.State.RivalActive.Stages[4]==2,
                $"{species} 龙息命中反弹后手攻击，风之保护仍强化自身");
            hit.Play(101,241);
            check(hit.State.MyActive.Hp<2000,$"{species} 反弹不延续到下一轮");
            var dodge=Wind(true);
            dodge.Play(1445,241);
            check(dodge.State.MyActive!.Hp<2000 && dodge.State.RivalActive!.Hp==2000 &&
                dodge.State.RivalActive.Stages[0]==0,$"{species} 龙息未命中无强化且不反弹");
            var late=Wind(fast:true);
            late.Play(1445,1445);
            check(late.State.RivalActive!.Hp==2000 && late.State.MyActive!.Hp<2000,
                $"{species} 同速技能只由先手龙息反弹后手龙息");
            var protectedTeam=Wind();
            protectedTeam.Play(1584,247);
            check(protectedTeam.TeamPowerRetained(protectedTeam.State.MyActive!)==7500,
                $"{species} 真龙水晶施放后减伤25%");
        }
        foreach(uint species in new uint[]{2060,2297,2717})
        {
            var carrier=new SimPet(species,123,[1369],400,600);
            var board=BattleLab.Load(new([], [idle,idle,carrier,idle],[idle]),catalog);
            board.MyActiveIndex=3;
            board.MySpirits[1].Hp=board.MySpirits[3].Hp=0;
            var game=new BattleSimulation(catalog,board,new("怪我咯",[]));
            var revival=game.SkillEffects(true,true);
            check(revival[15]==1 && revival[17]==0 && Math.Abs(revival[20]*800-246)<.01 && revival[22]>0,
                "复活目标、精力、可用 PP 逐招编码");
            var revived=game.Play(1369,551);
            check(revived.Mine.Hp.SequenceEqual([1000,246,0,0]),
                $"{species} 怪我咯按原阵位复活首个阵亡队友，用自伤前精力的两倍回复，再自伤");
            check(game.LegalActions(true).Contains(-2) && game.Play(-2,0).Mine.Active==2,
                $"{species} 怪我咯复活后允许立即补位");
            var cap=BattleLab.Load(new([], [carrier with {Hp=600},idle],[idle]),catalog);
            cap.MySpirits[1].Hp=0;
            var capped=new BattleSimulation(catalog,cap,new("怪我咯回复上限",[]));
            check(capped.Play(1369,551).Mine.Hp.SequenceEqual([0,1000]),
                $"{species} 怪我咯不能超过目标精力上限");
        }
        check(BattleMatchup.Relation(catalog.Skill(3496)!.Property,catalog.Spirit(3262),16,false)==-1,
            "第四局 R37 芬芳下辛西娅抵抗平波鹤唳，鹤鸣九皋应获得抵抗共鸣");
        check(BattleMatchup.Relation(2,21,null,0,false)==-1 &&
            BattleMatchup.Relation(5,19,null,0,false)==-1 &&
            BattleMatchup.Relation(3,20,null,20,true)==1,
            "神水抵抗火、神火抵抗草，咏叹调星云克制仍优先");
        var grass=new SimPet(2449,1000,[1877],360);
        var crystal=new SimPet(2302,1000,[1584,551],420);
        var ice=new SimPet(2315,1000,[1604,551],400);
        var shields=BattleLab.Load(new([], [crystal,grass,grass,grass,grass,ice],[idle]),catalog);
        var active=new BattleSimulation(catalog,shields,new("队减伤",[]));
        active.Play(1584,551);
        check(active.TeamPowerRetained(active.State.MyActive!)==7500 && active.State.MyActive!.Hp==800,
            "真龙水晶扣20%精力，威力伤害保留75%");
        active.Play(-2,551);
        active.Play(1877,551);
        check(active.TeamPowerRetained(active.State.MyActive!)==7500,"真龙和自然之友同档不叠加");
        active.Play(-6,551);
        active.Play(1604,551);
        active.Play(-3,551);
        check(active.TeamPowerRetained(active.State.MyActive!)==6375,"双鱼与真龙、自然共同乘算只保留63.75%");
        Span<float> effects=stackalloc float[12];
        active.TeamWindow(active.State.MyActive!,effects);
        check(effects[1]==.3625f && effects[6]==1,"网络读取永久36.25%队减伤");
        var recorded=BattleLab.Load(new([], [crystal,grass,grass,grass,grass,ice],[idle]),catalog);
        SimEvent.Append(recorded,true,6,1604,round:1);
        SimEvent.Append(recorded,true,6,-2,round:2);
        SimEvent.Append(recorded,true,2,1877,round:3);
        SimEvent.Append(recorded,true,2,-1,round:4);
        recorded.Round=14;
        var restored=new BattleSimulation(catalog,recorded,new("回放中双鱼与自然",[]));
        check(restored.TeamPowerRetained(restored.State.MyActive!)==6375,"回放还原双鱼与自然两档永久减伤");
        float Cover(bool alive,uint exit)
        {
            var state=BattleLab.Load(new([], [grass,idle,idle,idle],[idle]),catalog);
            state.Round=43;
            if(!alive)state.MySpirits[3].Hp=0;
            SimEvent.Append(state,true,1,1877,round:1);
            SimEvent.Append(state,true,1,-2,round:exit);
            state.MyActiveIndex=2;
            state.MySpirits[3].Hp=(ushort)(alive?0:1000);
            var simulation=new BattleSimulation(catalog,state,new("自然之友",[]));
            return simulation.TeamProtection(simulation.State.MyActive!).Cover;
        }
        check(Cover(true,2)==1,"自然之友提前换下后，后来阵亡的草系队友仍计入开招人数");
        check(Cover(false,2)==0,"自然之友施放后复活队友不会补发永久减伤");
        check(Cover(true,6)==0,"自然之友五回合结束后才换下不续期");
        var qi=BattleLab.Load(new([], [new(3172,559,[3267,3268],350,673,Talent:79)],[idle]),catalog);
        qi.Round=3;
        SimEvent.Append(qi,true,1,3268,round:3,qiRecovery:new HpVar(1,52,673));
        var chain=new BattleSimulation(catalog,qi,new("气蕴续段",[]){ReplayFirst=true,RecordedAccuracy=true});
        check(chain.Play(3267,551).Rival.Hp[0]==948,"气蕴沧溟换用山止川行后仍带出首段52点回复对应固伤");

        var panda=new SimPet(3407,3000,[3913,551],280);
        foreach(ushort hp in new ushort[]{100,19,1})
        {
            var cost=BattleLab.Load(new([], [idle,panda,idle,idle],[idle]),catalog);
            cost.MyActiveIndex=2;
            cost.MySpirits[2].Hp=hp;
            var sim=new BattleSimulation(catalog,cost,new("相邻消耗",[]));
            var outcomes=sim.SkillEffects(true,true);
            int right=Math.Min(40,hp-1);
            check(Math.Abs(outcomes[24]*100-40)<.01 && Math.Abs(outcomes[26]*100-right)<.01 &&
                outcomes[27]==0 && Math.Abs(outcomes[32]*800+right)<.01 &&
                outcomes[BattleSimulation.OutcomesPerMove+24]==0 && sim.State.MySpirits[2].Hp==hp,
                $"逐槽记录欢愉藏锋消耗与净变化，右侧队友 {hp} HP");
        }
        var light=BattleLab.Load(new([], [new(11650,700,[1750],450),idle],[idle]),catalog);
        light.MyActive!.Closeness=100;
        var trial=new BattleSimulation(catalog,light,new("增伤转永久",[]));
        var gain=trial.SkillEffects(true,true);
        check(Math.Abs(gain[12]-.2f)<.001 && gain[7]==1 && gain[5]==0,"施放祝福后可退场延续");
        trial.Play(1750,551);
        trial.Play(-2,551);
        Span<float> current=stackalloc float[12];
        trial.TeamWindow(trial.State.MyActive!,current);
        check(current[5]==1 && current[2]==0 && current[7]==0,"永久增伤与临时增伤分开编码");
        var flower=new SimPet(3262,3000,[3491,551],360);
        var pair=BattleLab.Load(new([], [panda,idle,idle],[flower,idle]),catalog);
        pair.MyActiveIndex=1;
        var move=catalog.Skill(3913)!;
        check(BattleAccuracy.Rule(move,pair.MyActive!,pair.RivalActive!,0)==HitRule.Guaranteed &&
            BattleAccuracy.Rule(move,pair.MyActive!,pair.RivalActive!,0,continuation:true)==HitRule.Guaranteed,
            "欢愉藏锋首段和续段均必中，不依赖乐园环境");
        int hits=0;
        var pandaGame=new BattleSimulation(catalog,pair,new("翠芽闪避",[],MissMine:[1]){
            ReplayFirst=false,RecordedAccuracy=true,FollowRolls=[new(2,true,3913,false,true)],
            ObservePower=(own,id,_)=>{if(own && id==3913)hits++;}});
        var opening=pandaGame.Play(3913,3491);
        check(hits==1 && opening.Rival.Hp[1]==960,"欢愉藏锋穿过先手翠芽的闪避，单邻波及40");
        pandaGame.Play(551,3491);
        check(hits==2,"欢愉藏锋续段同样穿过翠芽闪避");

        var collector=new HuiyingProfileCollector();
        collector.Whsyp3cqMBt(1);
        var plain=new CombatWriter().U32(0).U16(0).U16(504).U16(2000).U16(0).U16(500);
        for(uint i=1;i<=500;i++)plain.U32(3171).U32(i).U32(0).U8(100).U8(1).U16(0);
        byte[] body=plain.ToArray();
        check(collector.pIHypln1WtY(1,out long cycle),"仓库请求建立");
        collector.qErypWUiIvf(1,720999,body,null);
        check(collector.OrdinaryReserves(1,cycle) is {Length:500} pets && pets[^1].Instance==500 &&
            collector.fEKypmi3xLG(1).Length==0,"完整普通列表可选替补，但不冒充完整档案");
        check(collector.OrdinaryReserves(2,cycle)==null,"其他账号不能借用这份仓库列表");
        collector.qErypWUiIvf(1,722194,[0x80],null);
        check(collector.OrdinaryReserves(1,cycle)?.Length==500,"扩展列表解析失败不抹掉已校验的普通列表");
        collector.EndReserveRead(1,cycle,null);
        check(collector.OrdinaryReserves(1,cycle)==null && collector.lQTypti3YPL(1),"释放借宠请求并隔离旧列表");
        check(collector.pIHypln1WtY(1,out cycle),"下一次可立即重新读取仓库");
        collector.qErypWUiIvf(1,720999,body[..^1],null);
        check(collector.OrdinaryReserves(1,cycle)==null,"截断的普通列表禁止选取替补");
        collector.qErypWUiIvf(1,722194,[32,1],null);
        check(collector.pIHypln1WtY(1,out cycle),"截断后等结束标志再开启新周期");
        collector.qErypWUiIvf(1,722194,[32,1],null);
        collector.qErypWUiIvf(1,720999,body,null);
        check(collector.fEKypmi3xLG(1) is [{Complete:true,Kind:"warehouse"}],"扩展先返回仍能发布完整档案");
    }
}

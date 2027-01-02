using MxClient.Core.Combat;

internal static class JanuaryLadderChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SecondLadder(catalog,check);
        SimPet dragon=new(2862,532,[2640,2639,2638,2195],372,652,31,Panel:new(609,458,234,352));
        SimPet salem=new(3362,576,[3814,3812,3813,3810],310,666,119,Panel:new(286,354,549,460));
        SimPet leopard=new(3174,688,[3276,3277,3278,3279],351,Talent:74,Panel:new(674,377,296,438));
        SimPet crane=new(3266,650,[3495,3497,3496,3498],300,Talent:57,Panel:new(286,460,545,350));
        var maze=BattleLab.Load(new([],[dragon],[salem],Weather:14,WeatherLeft:6),catalog);
        maze.Round=2;
        // 用单段技能提供一次受击，避免平波鹤唳自动续段干扰迷宫计数。
        maze.SimHistory=new(new(null,false,1,1,1207,false){Round=2,TargetDamageHits=1},
            true,1,1,2640,false){Round=2,FieldBefore=14,ActorDamageHits=1};
        var mazeSim=new BattleSimulation(catalog,maze,new("迷宫受击",[]){ReplayFirst=false});
        var first=mazeSim.Play(2640,3810);
        var second=mazeSim.Play(2640,3810);
        check(first.Mine.Hp[0]==492 && second.Mine.Hp[0]==452,
            $"迷宫扣血享受减伤且不增加机甲受击次数 {first} {second}");
        SimEvent History(bool charmed,bool missed) => new(
            new(new(null,false,1,1,3810,false){Round=7},true,1,1,2639,missed,true)
            {Round=7,SalemActorCharmed=charmed,DirectHit=missed?0:204},false,1,1,3810,false){Round=8};

        foreach(var (charmed,missed) in new[]{(false,false),(true,false),(false,true)})
        {
            var board=BattleLab.Load(new([],[dragon,leopard],[salem]),catalog);
            board.Round=8;
            board.MyActive!.Charmed=true;
            board.RivalActive!.Chorus=1;
            board.RivalActive.GetOrCreateGuard(3810).SetDuration(6);
            board.SimHistory=History(charmed,missed);
            var sim=new BattleSimulation(catalog,board,new("铦钢刃续段",[],CriticalRival:[1]){
                RecordedAccuracy=true,ReplayFirst=false});
            var turn=sim.Play(-2,3814);
            check(!charmed && !missed
                ? turn.Field==20 && turn.FieldLeft==4 && turn.Mine.Hp[0]==0 && turn.Rival.Guards.Contains(6)
                : turn.Field!=20 && turn.Mine.Hp[0]>0,
                $"续段按当时魅惑与命中触发星云，击倒保留瑶阶 {charmed}/{missed} {turn}");
        }

        var next=BattleLab.Load(new([],[dragon with {Hp=0},leopard],[salem],Weather:20,WeatherLeft:4),catalog);
        next.MyActiveIndex=2;
        next.Round=9;
        next.WeatherEndRound=13;
        next.MySpirits[0].Charmed=true;
        next.RivalActive!.Chorus=1;
        next.RivalActive.GetOrCreateGuard(3810).SetDuration(6);
        next.SimHistory=new(new(History(false,false),false,1,1,3814,false){Round=9,TargetLoss=1017},
            true,1,1,-2,false){Round=10,EntryRound=9};
        var after=new BattleSimulation(catalog,next,new("星云消耗",[]){ReplayFirst=true,RecordedAccuracy=true});
        var r10=after.Play(3276,3814);
        check(r10.Field==20 && r10.FieldLeft==3,$"星云中宣叙凝华不再次挂星云 {r10}");

        var dream=BattleLab.Load(new([],[leopard with {Pp=[4,8,3,11]}],
            [new SimPet(3297,0,[1786,3641,3640,3642],300,683,104),salem]),catalog);
        dream.RivalActiveIndex=2;
        dream.Round=13;
        dream.MyActive!.ExtraPp=true;
        dream.SimHistory=new(new(null,false,1,1,3640,false){Round=12,FieldBefore=13},
            false,1,1,-2,false){Round=14,EntryRound=13};
        var r14=new BattleSimulation(catalog,dream,new("织梦额耗",[]){ReplayFirst=false}).Play(3277,3810);
        check(r14.Mine.Pp[1]==7,$"萌少阵亡后补位不再收取织梦额耗 {r14}");

        var claw=BattleLab.Load(new([],[leopard],[salem with {Hp=1},crane]),catalog);
        claw.MyActive!.GetOrCreateGuard(3276).SetDuration(3);
        var finish=new BattleSimulation(catalog,claw,new("孤爪击倒",[]){ReplayFirst=true}).Play(3277,3810);
        check(finish.Rival.Hp[0]==0 && finish.Mine.Guards.Contains(3),"击倒对手时孤爪一闪不倒计时");

        var swap=BattleLab.Load(new([],[leopard],[salem with {Hp=0},crane]),catalog);
        swap.Round=15;
        swap.RivalSpirits[1].Stages[1]=-1;
        var hunter=new BattleSimulation(catalog,swap,new("猎手补位",[]){ReplayFirst=false});
        var entry=hunter.Play(0,-2);
        var action=hunter.Play(3278,3497);
        check(entry.Rival.Stages[1]==-1 && action.Rival.Stages[1]==0 && action.Rival.Stages[2]==1 &&
            action.Rival.Stages[4]==1,$"猎手在补位后的行动回合重置再强化 {entry} {action}");
    }

    private static void SecondLadder(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet idle=new(3229,3000,[551,1094],300,Pp:[8,4],Panel:new(300,350,300,350));
        SimPet mage=new(3297,1000,[3641,551],357,Panel:new(300,350,1000,350));
        SimPet mist=new(3294,1000,[3633,551],322,Panel:new(300,350,500,350));
        var line=new SimLine("天梯第二场",[]){ReplayFirst=true,RecordedAccuracy=true};
        BattleState Board(SimPet actor,SimPet target)=>BattleLab.Load(new([],[actor],[target,idle]),catalog);
        var attack=Board(mage,idle);
        attack.MyActive!.Stages[0]=3;
        var chain=new BattleSimulation(catalog,attack,line with {FollowRolls=[new(2,true,3641,false,true)]});
        var hit=chain.Play(3641,551);
        check(hit.Mine.Stages[0]==0 && hit.Rival.Hp[1]==2900 && hit.Rival.Pp[1]==2,
            $"华光重置非魔攻强化，首段达标后追加全队固伤并额外群删 {hit}");
        int hp=hit.Rival.Hp[0];
        for(int i=1;i<=4;i++)
        {
            var next=chain.Play(551,551);
            check(next.Rival.Hp[0]==hp-80*Math.Min(i,3),$"华光续段即使未命中也扣80，仅三次 {i} {next}");
        }
        var shielded=Board(mage,idle with {Shield=800});
        shielded.MyActive!.Stages[2]=1;
        var low=new BattleSimulation(catalog,shielded,line).Play(3641,551);
        check(low.Rival.Shield<800 && low.Rival.Hp[1]==3000 && low.Rival.Pp[1]==3 &&
            low.Mine.Stages[2]==2 && low.Mine.Stages[3]==1,$"华光盾吸收后走强化分支，保留魔攻 {low}");

        var clear=Board(mist,idle);
        clear.RivalActive!.ImmuneDebuff=true;
        clear.RivalActive.Stages[2]=2;
        clear.RivalActive.Stages[4]=-1;
        var rain=new BattleSimulation(catalog,clear,line).Play(3633,551);
        check(rain.Field==2 && rain.FieldLeft==4 && rain.Rival.Pp[1]==2 &&
            rain.Rival.Stages[2]==0 && rain.Rival.Stages[4]==0 && rain.Rival.Stages[3]==-1,
            $"无盾浪涌强制清正负及降魔防，阴雨四回合、全删二 {rain}");
        var wave=Board(mist with {Shield=500},idle);
        wave.RivalActive!.Stages[2]=2;
        wave.RivalActive.Stages[1]=2;
        wave.RivalActive.Stages[4]=-1;
        var powers=new List<int>();
        var sim=new BattleSimulation(catalog,wave,line with {ObservePower=(mine,id,n)=>{
            if(mine && id==3633)powers.Add(n);
        }});
        var open=sim.Play(3633,551);
        sim.Play(551,551);
        sim.Play(551,551);
        check(open.Rival.Stages[2]==2 && open.Rival.Stages[1]==0 && open.Rival.Stages[3]==-1 &&
            open.Rival.Stages[4]==0 && open.Rival.Pp[1]==3 && powers.Count==2 &&
            open.Mine.Shield==500-Math.Min(200,powers[0]*35/100),$"有盾浪涌只清双防正面和所有负面，留盾续一次 {open}");
        wave=Board(mist with {Shield=200},idle);
        wave.Round=2;
        wave.SimHistory=new(null,true,1,1,3633,false){Round=2,PanelHit=210};
        powers.Clear();
        new BattleSimulation(catalog,wave,line with {ObservePower=(mine,id,n)=>{
            if(mine && id==3633)powers.Add(n);
        }}).Play(551,551);
        check(powers.Count==1,"从有盾浪涌两段实测恢复续段");
        check(SimEvent.PowerSegment(3633,[new(1,-107,274),new(1,-1,273)])==107 &&
            SimEvent.PowerSegment(3814,[new(1,-13,531),new(1,-294,237)])==294 &&
            SimEvent.PowerSegment(3814,[new(1,-13,100),new(1,-294,0)])==0 &&
            SimEvent.PowerSegment(3812,[new(1,-169,431),new(1,-169,262)])==0,
            "只用顺序明确的威力段反推面板，排除击倒和疑似限伤");
        var rival=wave.RivalActive!;
        var bound=new RivalPanelEvidence(null,2,rival.Index,rival.Id,4,1,349,349);
        var conflict=new RivalPanelEvidence(bound,3,rival.Index,rival.Id,4,357,int.MaxValue,357);
        check(bound.SpeedBounds(rival) is (1,349) && conflict.SpeedBounds(rival)==null,
            "同先手速度只设上下界，冲突时放弃推断");

        var song=Board(new(3362,666,[3814,3812,3813,3810],310,666,119,Pp:[0,1,0,3],
            Panel:new(286,354,549,460)),idle);
        song.MyActive!.Chorus=3;
        song.MyActive.Melody=4;
        var cloud=new BattleSimulation(catalog,song,line);
        var cast=cloud.Play(3812,551);
        check(cast.Mine.Pp.Take(3).SequenceEqual([1,1,1]),$"流云先回首格再回空格 {cast}");

        var full=new BattleSimulation(catalog,song,line);
        full.Play(3810,551);
        check(full.State.MyActive is {Chorus:3,Melody:1} && full.State.MyActive.Stages[4]==1,
            "满三歌仍结算旋律转歌，速度置一");
        var panda=new SimPet(3407,10,[3910,3913,551],349,667,127,Panel:new(200,350,621,481));
        var singer=new SimPet(3362,300,[3814,3812,3813,3810],310,666,119,Panel:new(286,354,549,460));
        var rescue=Board(singer,panda);
        rescue.RivalActive!.Charmed=true;
        rescue.RivalSpirits[1].PandoraShadow=true;
        // 先手打变化技能时先追加固伤触发代死，随后的威力伤害继续扣血。
        var late=new BattleSimulation(catalog,rescue,line with {ReplayFirst=false}).Play(3814,551);
        check(late.Rival.Hp.SequenceEqual([510,0]),$"宣叙降疗后厄影代死只回500，保留原10点精力 {late}");
        var spared=new BattleSimulation(catalog,rescue,line).Play(3814,551);
        check(spared.Rival.Hp.SequenceEqual([368,0]),$"代死后本招后续威力伤害正常结算 {spared}");
        var cloudDrain=Board(singer,panda with {Hp=600});
        cloudDrain.MyActive!.Stages[0]=1;
        cloudDrain.RivalActive!.GetOrCreateGuard(3910).SetDuration(4);
        var drained=new BattleSimulation(catalog,cloudDrain,line).Play(3812,551);
        check(drained.Mine.Hp[0]==301,$"魔能初现将流云追加固伤减至1，塞勒姆也只回1 {drained}");
        var consecutive=Board(mist,idle);
        var sequence=new BattleSimulation(catalog,consecutive,line);
        var opening=sequence.Play(3633,551);
        var again=sequence.Play(3633,551);
        check(opening.Rival.Hp[0]-again.Rival.Hp[0]>3000-opening.Rival.Hp[0],
            "连续主动浪涌第二次威力提升");
    }
}

using MxClient.Core.Combat;

internal static class DragonJanChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet dragon=new(2862,3500,[2640,2639,2195,2638],372,Talent:31,Panel:new(564,448,231,360));
        SimPet sword=new(3114,3500,[3132,3135,3133,3134],337,Talent:54,Panel:new(535,460,302,370));
        BattleState Board()=>BattleLab.Load(new([], [dragon], [sword]),catalog);

        // 16:10 R3–4，乘物游心与电浆雨同先手，星河先动。用已知速度隔离性格估计。
        var encounter=BattleLab.Load(new([], [dragon with {Hp=649},new(2941,719,[1097],120)],
            [sword with {Hp=611,Speed=383,Pp=[4,10,2,12],Panel=new(525,460,302,370)}],
            Weather:20,WeatherLeft:6),catalog);
        var parried=new BattleSimulation(catalog,encounter,new("天机洞破全盾反弹",[]));
        var strike=parried.Play(2638,3135);
        check(parried.FirstSide=="Rival" && strike.Rival.Hp[0]==611 && strike.Rival.Shield is >0 and <150 &&
            strike.Rival.Pp.SequenceEqual(new[]{3,8,1,11}),
            "电浆雨穿过天机洞破闪避仍群删1PP，不能触发寒音萦绕回补");
        var counter=parried.Play(-2,3133);
        check(counter.Mine.Hp[0] is >=240 and <=298,
            $"全盾反弹后动合无形与乘物游心续段，械龙退场剩{counter.Mine.Hp[0]}");
        var cold=BattleLab.Load(new([], [dragon], [new(2792,1600,[2398,2397],390,
            Panel:new(null,null,486,null),Pp:[8,2])]),catalog);
        var coldHit=new BattleSimulation(catalog,cold,new("寒音萦绕回补",[]){ReplayFirst=false});
        check(coldHit.Play(2638,2398).Rival.Pp[1]==2,"寒音萦绕被电浆雨命中仍能回补其他技能");

        // 14:09 replay. Use one plausible uninvested defence for all six hits.
        // R4 Ruby never acted, so use one legal slower attack for the test.
        int[] RubyHits(double roll)
        {
            SimPet dog=new(2108,604,[437,1405,1140,1406],300,Talent:11);
            SimPet ruby=new(3170,655,[3261,3260,1448,3259],336,Talent:69,Panel:new(549,436,258,370));
            var state=BattleLab.Load(new([], [dragon], [dog,ruby]),catalog);
            var hits=new List<int>();
            var replay=new BattleSimulation(catalog,state,new("小北换路比",[],Roll:roll){
                RecordedAccuracy=true,RivalPlannerRecoil=true,
                FollowRolls=[new(2,true,2640,true,false)],
                ObservePower=(mine,move,amount)=>{if(mine)hits.Add(amount);}});
            replay.Play(2640,1405);
            replay.Play(0,-2);
            hits.Clear();
            replay.Play(2638,3259);
            replay.Play(2640,3259);
            replay.Play(2638,3261);
            return hits.ToArray();
        }
        int[] low=RubyHits(0),high=RubyHits(1),observed=[92,392,69,176,184,236];
        check(low.Length==6 && high.Length==6 &&
            Enumerable.Range(0,6).All(i=>low[i]<=observed[i] && observed[i]<=high[i]),
            $"械龙换目标先强化再读取融毁光尾段威力，续段独立暴击，六段区间 {string.Join(',',low)} / {string.Join(',',high)}");

        var ownHits=new List<uint>();
        int SwordDamage(bool parry)
        {
            var board=Board();
            board.Round=1;
            if(parry)
            {
                SimEvent previous=new(null,false,1,1,3134,false){Round=1};
                board.SimHistory=new(previous,true,1,1,2640,false){Round=1};
            }
            int result=0;
            var fight=new BattleSimulation(catalog,board,new("天机洞破B",[]){
                ReplayFirst=false,ObservePower=(mine,id,amount)=>{if(!mine && id==3134)result=amount;}});
            fight.Play(2195,3134);
            return result;
        }
        int unmarked=SwordDamage(false);
        check(unmarked>0 && Math.Abs(SwordDamage(true)-unmarked*1.35)<3,
            "星河根据上一回合双方先手差1获得B，下一次主动威力伤害提升35%");
        var cloudy=BattleLab.Load(new([], [dragon], [sword with {Skills=[1097]}],Weather:2,WeatherLeft:5),catalog);
        var missed=new BattleSimulation(catalog,cloudy,new("融毁光首段落空",[],MissMine:[1]){
            ObservePower=(mine,id,_)=>{if(mine)ownHits.Add(id);}});
        missed.Play(2640,1097);
        check(ownHits.Count==0 && missed.State.MyActive!.Stages[0]==0,"融毁光首段未中不强化、不结算伤害");
        missed.Play(2195,1097);
        check(ownHits.Contains(2640),"首段未中不阻止融毁光次回合独立命中");
        ownHits.Clear();
        var game=new BattleSimulation(catalog,Board(),new("械龙续段",[]){
            ObservePower=(mine,move,_)=>{if(mine)ownHits.Add(move);}});
        game.Play(2640,3133);
        ownHits.Clear();
        var repeated=game.Play(2640,3134);
        check(ownHits.SequenceEqual(new uint[]{2640}) && repeated.Mine.Stages[0]>0,
            "融毁光重施只结算新首段并保留强化");
        ownHits.Clear();
        var plasma=game.Play(2638,3134);
        check(ownHits.SequenceEqual(new uint[]{2638,2640}) && plasma.Mine.Stages.All(x=>x==0),
            "电浆雨首段后结算旧融毁光尾段并清除强化");
        check(plasma.Mine.Pp[3]==repeated.Mine.Pp[3]-1 && plasma.Rival.Pp[3]==repeated.Rival.Pp[3]-3 &&
              game.State.MyActive!.ImmuneDebuff,
            "融毁光尾段回补电浆雨，追加追删且先手免负面跨回合保留");
        ownHits.Clear();
        game.Play(2639,3134);
        check(ownHits.SequenceEqual(new uint[]{2639,2638}),"旧融毁光尾段不能覆盖新电浆雨尾段");

        BattleSimulation FromRecordedHits(int count)
        {
            var board=Board();
            board.Round=1;
            board.SimHistory=new(null,false,1,1,3133,false){Round=1,TargetDamageHits=count};
            return new(catalog,board,new("械龙受击计数",[]));
        }

        var fresh=FromRecordedHits(0);
        var spent=FromRecordedHits(3);
        int freshHp=fresh.Play(2195,3134).Mine.Hp[0];
        int spentHp=spent.Play(2195,3134).Mine.Hp[0];
        check(spentHp<freshHp && 3500-spentHp>=7*(3500-freshHp)/4-1,
            "已观察三段受伤使首发充能机甲从承伤40%降至承伤70%");

        var iron=dragon with {Hp=1000,MaxHp=3500,Skills=[1571,2639,2195,2638]};
        var idle=sword with {Skills=[1097,3133,3134]};
        var ironBoard=BattleLab.Load(new([], [iron], [idle]),catalog);
        ironBoard.MyActive!.Stages[1]=-2;
        ironBoard.MyActive.Buffs.Add(new(3,1,0));
        var ironGame=new BattleSimulation(catalog,ironBoard,new("黑炎铁壁",[]));
        check(ironGame.State.MyActive!.Stages[4]==1 && ironGame.State.MyActive.ImmuneStatus==0,
            "带一招变化的械龙奇数登场提一级速度且不会常驻免疫异常");
        var blackFlame=ironGame.Play(1571,1097);
        check(blackFlame.Mine.Hp[0]==2081 && blackFlame.Mine.Stages[1]==2 && blackFlame.Mine.Shield>0 &&
              ironGame.State.MyActive!.Buffs.Count==0 && ironGame.State.MyActive.ImmuneStatus!=0 &&
              !ironGame.State.MyActive.ImmuneDebuff,
            "铁壁回30%精力及三段威力技先手值，倒置负面并净化防控");

        BattleSimulation Armor(SimPet pet,bool even)
        {
            var board=BattleLab.Load(new([], [new(2941,3500,[1097],120),pet], [sword]),catalog);
            board.MyActiveIndex=2;
            if(even)
            {
                board.Round=2;
                board.SimHistory=new(null,true,1,1,-2,false){Round=2};
            }
            return new(catalog,board,new("械龙不同入场回合",[]));
        }

        var ironFull=iron with {Hp=3500};
        int percent=Armor(dragon,false).Play(2638,3134).Mine.Hp[1];
        int flat=Armor(ironFull,false).Play(2638,3134).Mine.Hp[1];
        check(percent>flat,"奇数登场有铁壁减75点，无铁壁减首段伤害60%");
        int shellWithout=Armor(dragon,true).Play(2638,3134).Mine.Hp[1];
        int shellWith=Armor(ironFull,true).Play(2638,3134).Mine.Hp[1];
        check(shellWithout==3410 && shellWith==3380,"偶数换入历史恢复后，铁壁首段限120点，无铁壁限90点");

        var shieldedIdle=idle with {Hp=400,MaxHp=3500,Talent=0};
        var plasmaBoard=BattleLab.Load(new([], [iron], [shieldedIdle,idle]),catalog);
        plasmaBoard.MyActive!.Buffs.Add(new(3,1,0));
        plasmaBoard.RivalActive!.Shield=100;
        plasmaBoard.RivalActive.ImmuneDebuff=true;
        var drain=new BattleSimulation(catalog,plasmaBoard,new("电浆雨吸血",[]));
        drain.State.MyActive!.Stages[3]=1;
        int startingPp=drain.State.RivalActive!.KnownPpAt(0)!.Value;
        var cleaned=drain.Play(2638,1097);
        check(cleaned.Mine.Hp[0]==1200 && cleaned.Rival.Pp[0]==startingPp-3 && cleaned.Rival.Hp[1]==3500,
            "异常触发按对方当前精力吸取实际扣血，盾抵扣吸血，额外删PP且累计两级正强不触发波及");

        var fieldBoard=BattleLab.Load(new([], [ironFull], [idle],Weather:2,WeatherLeft:4),catalog);
        var field=new BattleSimulation(catalog,fieldBoard,new("电浆雨尾段清场条件",[]));
        field.Play(2638,1097);
        var changed=field.Fork().Play(2639,3134);
        var same=field.Play(2639,1097);
        check(changed.Field==2 && same.Field==0,"自身有强化时，电浆雨尾段只在对手重复用技时清除非雷暴场地");
    }
}

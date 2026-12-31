using MxClient.Core.Combat;

internal static class NewMoonChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet caster=new(2542,200,[1952,1953,1954,1429],350,1000,Panel:new(390,300,280,300));
        SimPet dummy=new(2368,2000,[551],200,2000,Panel:new(310,320,300,320));
        var leopard=new SimPet(3174,654,[3276,3277],340,Panel:new(677,378,202,445));
        foreach(var (count,splash) in new[]{(0,50),(1,75),(2,100),(3,0)})
        {
            var field=BattleLab.Load(new([], [leopard,dummy,dummy with {Hp=40},dummy with {Hp=0}],[caster]),catalog);
            field.MyActive!.FieldStatusKnown=true;
            field.MyActive.ImmuneStatus=32768;
            if(count%2==1)field.MyActive.Stages[0]=2;
            if(count>=2)field.RivalActive!.Stages[5]=field.RivalActive.Stages[6]=-1;
            var resultHalf=new BattleSimulation(catalog,field,new("半月黯波及",[]){ReplayFirst=false}).Play(3277,1953);
            check(resultHalf.Mine.Hp[1]==2000-splash && resultHalf.Mine.Hp[2]==(splash>0?1:40) &&
                resultHalf.Mine.Hp[3]==0,$"半月免恐抢强后{count}项负面，后排各扣{splash}且不致死");
        }
        var restored=BattleLab.Load(new([], [leopard],[caster with {Hp=340}]),catalog);
        restored.Round=5;
        restored.RivalActive!.SetKnownPp(0,0);
        restored.SimHistory=new(null,false,1,1,1952,false){Round=3};
        for(uint round=4;round<=5;round++)
        {
            restored.SimHistory=new(restored.SimHistory,false,1,1,1953,false){Round=round};
            restored.SimHistory=new(restored.SimHistory,false,1,1,1952,false,true){Round=round};
        }
        var recharge=new BattleSimulation(catalog,restored,new("圆月回补",[]){ReplayFirst=false});
        check(recharge.Play(3277,1953).Rival.Pp[0]==1,"圆月佑空槽回放恢复两动，忽略防控带出，第三动回1PP");
        BattleState Board(bool boss=false)
        {
            var fallen=dummy with {Hp=0};
            var state=BattleLab.Load(new([], [caster,fallen,fallen,dummy], [dummy,fallen]),catalog);
            state.CombatType=(byte)(boss?2:21);
            var stages=state.MyActive!.Stages;
            stages[0]=-3;
            stages[3]=2;
            stages[6]=-1;
            return state;
        }
        var board=Board();
        var skill=catalog.Skill(1954)!;
        check(BattleAccuracy.Rule(skill,board.MyActive!,board.RivalActive!,0)==HitRule.GuaranteedEffects,
            "新月升只有威力段检查命中");
        var estimate=FixedDamageForecast.Estimate(board,catalog,board.MyActive!,board.RivalActive!,skill,default,true);
        check(estimate.Total is {Min:560,Max:560} && !estimate.MissingDamage,
            "新月升落空预测只计己方两只阵亡和两项负面，合计160+400");
        var miss=new SimLine("新月落空",[],MissMine:[1]){ReplayFirst=true};
        var result=new BattleSimulation(catalog,board,miss).Play(1954,551);
        check(result.Rival.Hp[0]==1440 && result.Mine.Hp[0]==600 &&
            result.Mine.Stages[0]==0 && result.Mine.Stages[6]==0 && result.Mine.Stages[3]==2,
            "新月升落空仍结算两段固伤、等量回复且只清负面");
        var clean=BattleLab.Load(new([], [caster],[dummy]),catalog);
        var baseHit=new BattleSimulation(catalog,clean,miss).Play(1954,551);
        check(baseHit.Rival.Hp[0]==1900 && baseHit.Mine.Hp[0]==200,"无阵亡无负面只造成100点前置固伤");
        int power=0,hpAtHit=0,stageAtHit=0;
        BattleSimulation? game=null;
        game=new BattleSimulation(catalog,Board(),new("新月顺序",[],CriticalMine:[1])
        {
            ReplayFirst=true,
            ObservePower=(mine,id,hit)=>
            {
                if(!mine || id!=1954)return;
                power=hit;
                hpAtHit=game!.State.RivalActive!.Hp;
                stageAtHit=game.State.MyActive!.Stages[0];
            }
        });
        var landed=game.Play(1954,551);
        check(power>0 && hpAtHit==2000-160-power && stageAtHit==-3 &&
            landed.Rival.Hp[0]==hpAtHit-400 && landed.Mine.Hp[0]==600,
            "新月升先固定扣160，再带负面打暴击威力，最后固定扣400并回复");
        var bossMiss=new BattleSimulation(catalog,Board(true),miss).Play(1954,551);
        check(bossMiss.Rival.Hp[0]==2000 && bossMiss.Mine.Stages[0]==0 && bossMiss.Mine.Stages[6]==0,
            "对Boss落空不造成固伤，仍重置负面");
        int bossPower=0;
        var bossHit=new BattleSimulation(catalog,Board(true),new("新月Boss",[])
        {
            ReplayFirst=true,
            ObservePower=(mine,id,hit)=>{if(mine && id==1954)bossPower=hit;}
        }).Play(1954,551);
        check(bossPower>0 && bossHit.Rival.Hp[0]==2000-bossPower,"对Boss命中只造成威力伤害");
    }
}

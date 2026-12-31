using MxClient.Core.Combat;

internal static class SunRegressionChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        var fire=new SimPet(2962,672,[2682,2683,2684,2685],317,Talent:34,Panel:new(531,362,368,452));
        var foe=new SimPet(1,4000,[1097],250,Panel:new(250,350,250,350));
        var strike=BattleLab.Load(new([], [fire], [foe]),catalog);
        strike.MyActive!.Hp=300;
        strike.MyActive.SetKnownPp(0,0);
        var strikeGame=new BattleSimulation(catalog,strike,new("绛明天墟威力结算",[]){ReplayFirst=true});
        var ready=strikeGame.Fork();
        ready.State.MyActive!.SetKnownPp(0,1);
        check(!strikeGame.LegalActions(true).Contains(2682) && ready.LegalActions(true).Contains(2682)
            && strikeGame.SearchAvailability(true)!=ready.SearchAvailability(true),
            "乾明四至消耗最后一点 PP 后不可复用有 PP 的搜索分支");
        var struck=strikeGame.Play(2685,1097);
        int hit=4000-struck.Rival.Hp[0];
        var range=BattleDamageCalculator.Power(100,125,531,350,defenseStage:-1,restraint:2)!.Value;
        check(struck.Rival.Stages[1]==-1 && hit>=range.Min && hit<=range.Max &&
            struck.Mine.Hp[0]==300+Math.Min(180,hit*35/100),"绛明天墟先降物防，再按神火物攻结算，狂暴吸取35%");

        var live=BattleLab.Load(new([], [fire], [foe]),catalog);
        live.MyActive!.Hp=300;
        live.RivalActive!.Stages[0]=1;
        live.RivalActive.Stages[1]=1;
        var game=new BattleSimulation(catalog,live,new("羲庭伏波首段未命中",[],MissMine:[1])
        {
            ReplayFirst=true,
            RecordedAccuracy=true
        });
        var first=game.Play(2683,1097);
        check(first.Rival.Hp[0]==4000 && first.Rival.Stages[0]==0 && first.Rival.Stages[1]==1 &&
            first.Mine.Hp[0]>300,"羲庭伏波首段未命中仍清双攻、回复并启动续段");
        var second=game.Play(2682,1097);
        check(second.Rival.Hp[0]<4000 && second.Rival.Stages[1]==0,"羲庭伏波第二段清除其他正面强化");

        var resume=BattleLab.Load(new([], [fire], [foe], Weather:1,WeatherLeft:4),catalog);
        resume.Round=2;
        var opening=new SimEvent(null,true,1,1,2683,true){Round=1,FieldBefore=1};
        var selected=new SimEvent(opening,true,1,1,2682,false){Round=2,FieldBefore=1};
        resume.SimHistory=new SimEvent(selected,true,1,1,2683,false,follow:true){Round=2};
        resume.RivalActive!.Stages[1]=-2;
        var restored=new BattleSimulation(catalog,resume,new("从未命中记录恢复第三段",[]){ReplayFirst=true});
        var third=restored.Play(2682,1097);
        check(third.Rival.Hp[0]<4000 && third.Rival.Stages[1]==0,"羲庭伏波第三段从历史恢复并清除负面强化");
        check(restored.Play(2682,1097).Rival.Hp[0]==third.Rival.Hp[0],"羲庭伏波第三段后停止");
    }
}

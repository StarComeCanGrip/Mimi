using MxClient.Core.Combat;

internal static class SnowRegressionChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        var snow=new SimPet(2665,3000,[614,551],400,Panel:new(300,300,300,300));
        var target=new SimPet(2378,2000,[551],250,Panel:new(300,300,300,300));
        BattleState Board()=>BattleLab.Load(new([],[snow,target],[target,snow]),catalog);
        var chain=new BattleSimulation(catalog,Board(),new("雪地",[],Roll:0));
        var first=chain.Play(614,551);
        check(first.Rival.Hp[0]==1680,"冰天雪地首段按最大精力16%下限");
        chain.Play(551,-2);
        chain.Play(551,-1);
        for(int i=0;i<4;i++)chain.Play(551,551);
        check(chain.State.RivalActive!.Hp==80 && chain.Play(551,551).Rival.Hp[0]==80,
            "冰天雪地跳过冰系目标，换回后累计六次命中即止");
        var miss=new BattleSimulation(catalog,Board(),new("重开未命中",[],Roll:1,MissMine:[2]));
        miss.Play(614,551);miss.Play(614,551);
        check(miss.Play(551,551).Rival.Hp[0]==1500,"重开未命中取消旧雪地，不再续段");
        var state=Board();
        state.Round=5;
        state.MyActive!.SetKnownPp(0,0);
        state.SimHistory=new(null,true,1,1,614,false){Round=1};
        for(uint r=2;r<=5;r++)state.SimHistory=new(state.SimHistory,true,1,1,614,false,true){Round=r};
        var resume=new BattleSimulation(catalog,state,new("还原雪地",[],Roll:1){RecordedAccuracy=true,MineFollowOnly=true});
        var end=resume.Play(0,551);
        check(end.Mine.Pp[0]==0 && end.Rival.Hp[0]==1500 && resume.Play(551,551).Rival.Hp[0]==1500,
            "历史还原后空 PP 停动仍有最后一段，不扣 PP 也不重开");
    }
}

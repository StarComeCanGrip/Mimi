using MxClient.Core.Combat;

internal static class NightKingChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet king=new(2980,700,[2710,2711,2712,2713],300,1000,Panel:new(250,400,200,400));
        SimPet idle=new(3229,4000,[551,1355,1132],240,4000,Panel:new(240,350,240,350));
        BattleSimulation Game(bool first=true,int[]? misses=null,Action<BattleState>? setup=null)
        {
            var state=BattleLab.Load(new([],[king,idle],[idle,idle]),catalog);
            setup?.Invoke(state);
            return new(catalog,state,new("寂夜魔王",[],MissMine:misses){ReplayFirst=first});
        }

        var guard=Game(setup:s=>
        {
            s.MyActive!.Hp=200;
            s.MyActive.Stages[0]=-2;
        });
        var guarded=guard.Play(2710,551);
        check(guarded.Field==5 && guard.State.MyActive!.Hp==800 && guard.State.MyActive.Stages[0]==0 &&
            guard.State.MyActive.ImmuneDebuff && AdviceControl.Immune(guard.State.MyActive,8,5),
            "寂愁不寐净化、回复、免疫并召唤暗黑城");

        var flame=Game(setup:s=>
        {
            s.MyActive!.Stages[0]=3;
            s.RivalActive!.ImmuneStatus=32768;
            s.RivalActive.FieldStatusKnown=true;
        });
        var flamed=flame.Play(2711,551);
        check(flamed.Rival.Pp[0]==catalog.Skill(551)!.PpMax-4 &&
            flamed.Rival.Hp[0] is >=3800 and <=3830,
            "堕魂恐惧和重置均失败群删3，己方正强与空PP合计上限2");

        var miss=Game(misses:[1]);
        var missed=miss.Play(2712,551);
        check(missed.Field==0 && missed.Rival.Hp[0]==4000 && miss.BloodInheritance(miss.State.MyActive!)==0,
            "漆骨未命中时全部效果不结算");

        var fresh=Game(misses:[1],setup:s=>s.MyActive!.SetKnownPp(0,2));
        var stars=fresh.Play(2713,551);
        check(stars.Mine.Stages[0]==1 && stars.Mine.Shield==150 && stars.Mine.Pp[0]==3 &&
            stars.Rival.Pp[0]==catalog.Skill(551)!.PpMax-3 && stars.Rival.Hp[1]==3880 &&
            fresh.BloodInheritance(fresh.State.MyActive!)==2,
            "呼星新目标必中，先强化、波及、刷新盾并补删PP，再结算血脉叠层");
        var bone=fresh.Play(2712,551);
        check(bone.Field==13 && fresh.BloodInheritance(fresh.State.MyActive!)==4,
            "漆骨独立记录新目标并先召唤血月");
        fresh.Play(-2,551);
        check(fresh.BloodInheritance(fresh.State.MySpirits[0])==2,"换下损失一半血之传承");
        fresh.Play(-1,551);
        check(fresh.BloodInheritance(fresh.State.MyActive!)==2,"再次登场置2层");

        var history=Game(setup:s=>
        {
            s.Round=3;
            var first=new SimEvent(null,true,1,1,2713,false){Round=1,DirectHit=150,NightPowerHpLeft=2500};
            s.SimHistory=new SimEvent(first,true,1,1,2712,false){Round=2,DirectHit=150,NightPowerHpLeft=650};
        });
        check(history.BloodInheritance(history.State.MyActive!)==2 && history.State.RivalActive!.Hp==4000,
            "历史按威力段后血线判定斩杀和折半，保留快照精力");
    }
}

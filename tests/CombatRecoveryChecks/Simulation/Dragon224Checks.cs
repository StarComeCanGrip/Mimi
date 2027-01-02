using MxClient.Core.Combat;

internal static class Dragon224Checks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet dragon=new(3039,1000,[1586,551,2942,2965],293,MaxHp:1000,Talent:44,
            Panel:new(464,347,270,510),Pp:[4,10,8,8]);
        SimPet flower=new(3262,2000,[3491,3493,3489,551],351,Talent:99,
            Panel:new(306,360,539,450));
        BattleSimulation Game(SimPet mine,SimPet rival,SimEvent? history=null,bool first=true,
            int field=0,Action<BattleState>? setup=null,Action<bool,uint,int>? power=null)
        {
            var board=BattleLab.Load(new([],[mine],[rival],Weather:field,WeatherLeft:6),catalog);
            if(history!=null){board.Round=history.Round;board.SimHistory=history;}
            setup?.Invoke(board);
            return new(catalog,board,new("22:46 圣裁战龙王",[]){ReplayFirst=first,ObservePower=power});
        }

        var armor=new SimEvent(null,true,1,1,1586,false){Round=1};
        var woes=new SimEvent(armor,false,1,1,3493,false)
        {
            Round=1,TargetDragonSoul=SimEvent.DragonSoulFromHp(3493,[new(1,2,1000),new(1,1,1000),new(1,-138,862)],false)
        };
        var repeatArmor=new SimEvent(woes,true,1,1,1586,false){Round=3};
        var repeatedWoes=new SimEvent(repeatArmor,false,1,1,3493,false)
        {
            Round=4,TargetDragonSoul=SimEvent.DragonSoulFromHp(3493,[new(1,3,865),new(1,2,867)],false)
        };
        var restored=Game(dragon,flower,repeatedWoes);
        float Souls(BattleSimulation game)=>game.LadderMarks(game.State.MyActive!,game.State.RivalActive!).Item1;
        check(Souls(restored)==2/5f,"皓彩两次免异常的实战小额回血可恢复到两层龙魂");
        var exit=new SimEvent(repeatedWoes,true,1,1,-2,false){Round=5};
        var returned=new SimEvent(exit,true,2,1,-1,false){Round=6};
        check(Souls(Game(dragon,flower,returned,setup:s=>s.MySpirits.Add(new(){Index=2,Id=3229,Hp=100,MaxHp=100})))==0,
            "龙魂随自身离场清零，换回后不带回历史层数");

        // 狂暴毒毒是变化技，会额外积攒龙魂；用普通威力招隔离到期窗口。
        var expired=new SimEvent(armor,true,1,1,232,false){Round=2};
        var attack=flower with{Talent=0,Skills=[3491,3489]};
        int received=0;
        var before=Game(dragon,attack,expired,first:false,
            setup:s=>s.RivalActive!.GetOrCreateGuard(3489).SetDuration(6),
            power:(mine,id,damage)=>{if(!mine && id==3491)received=damage;})
            .Play(551,3491);
        check(received>0 && 2000-before.Rival.Hp[0]==received+85,
            $"战甲在到期轮出手前反弹威力，神草来招按神草属性结算反伤 {before}");
        var after=Game(dragon,attack,expired).Play(551,3491);
        check(after.Rival.Hp[0]==2000,"到期轮龙王先行动时结束反伤");

        var sprout=new SimEvent(armor,false,1,1,3491,false){Round=1};
        var waiting=new SimEvent(sprout,false,1,1,551,false){Round=2};
        var carried=Game(dragon,flower,waiting,first:false).Play(551,551);
        check(carried.Rival.Hp[0]<2000 && carried.Mine.Hp[0]<1000,
            $"到期轮出手前的翠芽续段同样触发战甲反伤 {carried}");

        var noSoul=Game(dragon,attack,first:false).Play(551,3491);
        var noTalent=Game(dragon with{Talent=0},attack,first:false).Play(551,3491);
        check(noSoul.Mine.Hp[0]==noTalent.Mine.Hp[0]+40,"零层龙魂仍减40点伤害");

        int hit=0;
        var low=Game(dragon with{Hp=450,Shield=125},flower,field:16,
            power:(mine,id,damage)=>{if(mine && id==2942)hit=damage;}).Play(2942,551);
        var damage=low.Actions.Where(a=>a.StartsWith("扣")).ToArray();
        check(low.Field==10 && low.FieldLeft==5 && low.Mine.Shield==150 &&
            hit>0 && damage.Length>=2 && damage[1]==$"扣{hit}",
            $"半血龙行先改龙阵并落下追加固伤，随后结算威力，总盾封顶150 {low}");
    }
}

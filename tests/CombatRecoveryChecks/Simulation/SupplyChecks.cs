using MxClient.Core.Combat;

internal static class SupplyChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check,SimPet plain,SimPet crystal)
    {
        var artist=new SimPet(3338,507,[3748,3746,3747,3744],270,709,114,Pp:[6,12,12,7]);
        var musician=new SimPet(3244,660,[3452,3454,3455,3456],317,695,95,Pp:[0,4,0,0]);
        var giant=crystal with {Hp=400,MaxHp=654,Pp=[6,7,8,2]};
        BattleSimulation Start(SimPet[] own,SimPet[] enemy,bool sketch=false,bool extra=false)
        {
            var board=BattleLab.Load(new([],own,enemy),catalog);
            if(sketch) board.MySpirits[1].TalentDisplayMarks["sketch"]=new("morpheus_sketch","写生");
            if(extra) board.MyActive!.ExtraPp=true;
            var sim=new BattleSimulation(catalog,board,new("回补检查",[]));
            sim.PrepareOutlook();
            return sim;
        }
        static int[] Stock(SpiritState p)=>Enumerable.Range(0,4).Select(i=>(int)(p.KnownPpAt(i)??0)).ToArray();
        foreach(int pp in new[]{1,2})
        {
            var game=Start([artist],[plain]);
            game.State.RivalActive!.SetKnownPp(0,(byte)pp);
            var turn=game.Play(3747,247);
            check(game.FirstSide=="Mine" && (turn.Field==18)==(pp==1) && turn.Rival.Pp[0]==pp-1,
                "毫素先手能读取对方已选中并扣空的末PP，后手出招不再重复扣费");
        }
        var sea=Start([artist],[plain with {Hp=3000,MaxHp=3000}]);
        sea.Play(3746,247);
        sea.Play(3746,247);
        check(sea.State.MyActive!.Guards.Any(g=>g.SkillId==3746 && g.Turns==2),
            "砚海重复攻击旧目标不能刷新防控或暂停倒数");
        var marked=BattleLab.Load(new([],[artist with {Pp=[3,12,12,7]},musician],[plain]),catalog);
        marked.MyActive!.TalentDisplayMarks["timed-target/crystal_electron"]=new("crystal_electron","电子","1",false,"电子1层·剩1回合");
        var charged=new BattleSimulation(catalog,marked,new("电子额耗",[]));
        charged.Play(3748,247);
        check(charged.State.MySpirits[1].KnownPpAt(0)==0,"电子额耗在出招前已扣，雕龙三层降到两层");
        var correct=Start([artist,musician,giant],[plain],true);
        var original=correct.Fork();
        correct.Play(3748,247);
        check(Stock(correct.State.MySpirits[1]).SequenceEqual([2,6,2,2]) &&
            Stock(correct.State.MySpirits[2]).SequenceEqual([9,10,11,4]) &&
            correct.State.MySpirits[2].Hp==621,"双目标雕龙补空槽，血脉另回后排80");
        var wrong=Start([artist,musician,crystal],[plain]);
        wrong.Play(3748,247);
        check(Stock(wrong.State.MySpirits[1]).SequenceEqual([0,4,0,0]) &&
            original.State.MySpirits[1].KnownPpAt(0)==0,"未覆盖的空槽仍为空，分支互不污染");
        var exhausted=Start([artist with {Pp=[5,12,12,7]},musician,crystal],[plain],true,true);
        exhausted.Play(3748,247);
        check(exhausted.State.MySpirits[1].KnownPpAt(0)==0,
            "额耗跌档不会补写生");
        var same=Start([artist,musician],[plain],true);
        same.Play(3748,247);
        check(Stock(same.State.MySpirits[1]).SequenceEqual([4,9,5,5]),
            "两档同人分别取整");
        var full=Start([artist,crystal],[plain]);
        var stock=Stock(full.State.MySpirits[1]);
        full.Play(3748,247);
        check(Stock(full.State.MySpirits[1]).SequenceEqual(stock),"满槽补给没有额外PP");
        var enter=Start([musician,artist,crystal],[plain]);
        enter.Play(-2,247);
        check(enter.State.MyActiveIndex==2,"主动换宠成功");
        var free=Start([plain,plain],[plain with {Pp=[0,0,0,0]}]);
        double beforeSwitch=free.Score();
        free.Play(-2,0);
        check(free.State.MyActiveIndex==2 && Math.Abs(free.Score()-beforeSwitch)<.001,"相同资源和对位下无固定换宠扣分");
        enter.Play(3748,247);
        check(Stock(enter.State.MySpirits[0]).SequenceEqual([2,6,2,2]),"换入绑定存活写生");
        var replace=Start([musician with {Hp=0},artist,crystal],[plain]);
        replace.Play(-2,0);
        check(replace.State.MyActiveIndex==2 && replace.State.Round==0,"阵亡补位无换宠成本");
        var ko=Start([plain,crystal],[plain with {Hp=1,MaxHp=700},plain]);
        ko.Play(-2,247);
        var late=ko.Fork();
        ko.Play(3651,247);
        check(ko.State.RivalActive!.Died && ko.Score()>late.Score(),"换入击杀有实际收益");
        late.Play(3650,247);late.Play(3650,247);late.Play(3650,247);
        var sixth=late.Fork();
        check(!late.State.RivalActive!.Died,"防控期间目标仍在场");
        double beforeKill=late.Score();
        late.Play(3651,247);
        check(late.State.RivalActive!.Died && !late.State.MyActive!.Died &&
            late.Score()>beforeKill,"第五回合存活击杀获得实际击杀收益");
        sixth.Play(3650,247);
        double beforeSixth=sixth.Score();
        sixth.Play(3651,247);
        check(sixth.State.RivalActive!.Died && sixth.Score()>beforeSixth,"第六回合击杀同样有收益");
        // Both sides must retain PP. A team with zero PP has already lost.
        var stable=Start([plain,plain],[plain,plain]);
        stable.Play(-2,-2);
        double stableScore=stable.Score();
        for(int round=2;round<=6;round++) stable.Play(round%2==0?-1:-2,round%2==0?-1:-2);
        check(stable.Score()==stableScore,"连续六回合等价换位不累积额外扣分");
        var mirror=Start([plain with {Hp=1,MaxHp=700},plain],[plain,crystal]);
        mirror.Play(247,-2);
        for(int i=0;i<3;i++) mirror.Play(247,3650);
        mirror.Play(247,3651);
        check(mirror.State.MyActive!.Died && !mirror.State.RivalActive!.Died,
            "敌方换入也可存活击杀");
        var trade=Start([plain,plain with {Hp=40,MaxHp=40,Skills=[247,2857]}],
            [plain with {Hp=1,MaxHp=700},plain]);
        trade.Play(-2,247);
        for(int i=0;i<3;i++) trade.Play(247,247);
        trade.Play(2857,247);
        check(trade.State.MyActive!.Died && trade.State.RivalActive!.Died,
            "第五回合双方同归于尽");
        var idle=Start([plain,crystal],[plain,plain]);
        idle.Play(-2,247);
        var press=idle.Fork();
        idle.Play(3650,-2);
        check(idle.State.RivalActiveIndex==2,"无压时可主动换走");
        press.Play(3651,247);
        check(!press.State.RivalActive!.Died,"逼退测试目标仍在场");
        var pivot=press.Fork();
        pivot.Play(3650,247);
        pivot.Play(3650,247);
        pivot.Play(3650,-2);
        check(pivot.State.RivalActiveIndex==2,"第五回合可以主动换走");
        press.Play(3650,-2);
        check(press.State.RivalActiveIndex==2 && press.State.RivalSpirits[0].Hp<plain.Hp,"逼退后保留已造成的伤害");
        var slow=plain with {Hp=1,MaxHp=700,Speed=100};
        var quick=plain with {Speed=500,Skills=[247,3651],Panel=new(90,320,300,320)};
        var rescue=Start([artist,slow],[quick]);
        rescue.Play(3748,247);
        var ordinary=rescue.Fork();
        ordinary.Play(3747,247);
        ordinary.Play(-2,3651);
        check(!ordinary.State.MyActive!.Died,"普通换入可用后排回复的血量承伤");
        rescue.State.MyActive!.Hp=1;
        rescue.Play(3747,3651);
        check(rescue.State.MyActive!.Died,"准备连续先手击杀局面");
        rescue.Play(-2,0);
        rescue.Play(247,3651);
        check(!rescue.State.MyActive!.Died,"群疗使补位宠物扛住连续收割");
        var unhealed=Start([artist,slow],[quick]);
        unhealed.State.MyActive!.Hp=0;
        unhealed.Play(-2,0);
        unhealed.Play(247,3651);
        check(unhealed.State.MyActive!.Died && unhealed.Score()<rescue.Score(),"缺少实际治疗时补位被击倒并输掉对局");
    }
}

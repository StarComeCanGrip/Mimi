using MxClient.Core.Combat;

internal static class JanuarySwordChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet star=new(3114,400,[3135,3134,1097,3133],340,MaxHp:1000,Talent:54,
            Panel:new(590,460,300,370));
        SimPet idle=new(3229,3000,[1097,1207,3747,1768],180,Panel:new(300,350,300,350));
        BattleState Board(SimPet p)=>BattleLab.Load(new([],[p],[idle]),catalog);
        BattleSimulation Mark(int other,bool miss=false,int attackStage=0)
        {
            var board=Board(star);
            board.Round=1;
            board.MyActive!.Stages[0]=attackStage;
            SimEvent.Append(board,true,1,3134,target:1,round:1);
            SimEvent.Append(board,false,1,other,target:1,round:1);
            return new(catalog,board,new("标记倍率",[],MissMine:miss?[1]:null){ReplayFirst=true});
        }
        // 上回合 10 速与对手 10/11/12/15 速对比。本回合 11 对 15 不会额外回血。
        foreach(var (other,damage,heal) in new[]{(1768,147,110),(3748,118,88),(3133,88,66),(1097,59,0)})
        {
            var result=Mark(other).Play(3135,1097);
            check(result.Rival.Hp[0]==3000-damage && result.Mine.Hp[0]==400+heal,
                $"乘物游心对照招{other}，造成{3000-result.Rival.Hp[0]}回复{result.Mine.Hp[0]-400}");
        }
        check(Mark(1768,true).Play(3135,1097).Rival.Hp[0]==2853 &&
            Mark(3748,true).Play(3135,1097).Rival.Hp[0]==3000,"仅 A 标记令乘物游心必中");
        var capped=Mark(1768,attackStage:2).Play(3135,1097);
        check(capped.Rival.Hp[0]==2800 && capped.Mine.Hp[0]==600,"乘物游心计入物攻强化，伤害和回复独立封顶");

        var chain=new BattleSimulation(catalog,Board(star with {Talent=0}),new("逐段命中",[],MissMine:[1])
            {ReplayFirst=true,FollowRolls=[new(2,true,3135,false,true)]});
        check(chain.Play(3135,1097).Rival.Hp[0]==3000 && chain.Play(1097,1097).Rival.Hp[0]==3000 &&
            chain.Play(1097,1097).Rival.Hp[0]==2941 && chain.Play(1097,1097).Rival.Hp[0]==2941,
            "乘物游心首段未中、次段未中、第三段独立命中后终止");
        var perfect=new BattleSimulation(catalog,Board(star),new("续段标记A",[],MissMine:[1])
            {ReplayFirst=true,FollowRolls=[new(2,true,3135,false,true)]});
        perfect.Play(3135,1097);
        check(perfect.Play(1097,1097).Rival.Hp[0]==2853,"同速主动招触发 A 后当回合带出段必中");

        int Hit(bool kill,bool critical)
        {
            var board=BattleLab.Load(new([],[star,idle],[idle,idle]),catalog);
            board.Round=3;
            SimEvent.Append(board,true,1,3135,target:2,follow:true,round:1,
                facts:kill ? SimEvent.HitFacts.Observed|SimEvent.HitFacts.Knockout : SimEvent.HitFacts.Observed);
            SimEvent.Append(board,true,1,-2,target:1,round:2);
            SimEvent.Append(board,true,2,-1,target:1,round:3);
            var game=new BattleSimulation(catalog,board,new("续段击杀后换宠",[],CriticalMine:critical?[1]:null)
                {ReplayFirst=true});
            return 3000-game.Play(3134,1097).Rival.Hp[0];
        }
        int plain=Hit(false,false);
        check(plain>0 && Hit(false,true)==2*plain && Hit(true,false)==plain &&
            Hit(true,true)==plain*5/2,"仅乘物游心击倒后永久提升暴击倍率至250%，换下保留");

        SimPet bell=new(3400,1800,[3890,3891,3892,3893],214,Talent:125,Panel:new(549,460,186,370));
        int Repeat(int recorded,int current)
        {
            var board=Board(bell);
            board.Round=1;
            SimEvent.Append(board,true,1,3893,target:1,round:1);
            SimEvent.Append(board,false,1,recorded,target:1,round:1);
            int hits=0;
            var sim=new BattleSimulation(catalog,board,new("空铃三类",[]){
                ReplayFirst=true,ObservePower=(mine,id,_)=>{if(mine && id==3893)hits++;}});
            sim.Play(3890,current);
            // 毫素展松风会清掉刚获得的物攻，直接检查续段次数。
            return hits;
        }
        check(Repeat(1207,3747)==1 && Repeat(3747,1207)==1 && Repeat(1207,1768)==0,
            "空铃守誓区分物理与魔法，同一类型换招不追加");
        var gift=Board(bell);
        gift.MyActive!.Stages[0]=4;
        gift.Round=1;
        SimEvent.Append(gift,true,1,3891,target:1,round:1);
        var quick=new BattleSimulation(catalog,gift,new("褪色笑颜先手值",[]));
        var rush=quick.Play(3892,1768);
        check(quick.FirstSide=="Mine" && rush.Mine.Stages[0]==5 && rush.Mine.Stages[2]==1,
            "褪色笑颜非乐园下速度9加2先于10，先手方双攻各强化一级");
        quick.Play(3892,1768);
        check(quick.FirstSide=="Rival","褪色笑颜只提升一次威力技能先手值");
    }
}

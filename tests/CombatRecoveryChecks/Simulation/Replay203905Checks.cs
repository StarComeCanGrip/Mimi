using MxClient.Core.Combat;

internal static class Replay203905Checks
{
    internal static void Run(CombatCatalog catalog, Action<bool,string> check)
    {
        const ushort idle=551, blizzard=1665, frost=1094, soul=2365;
        SimPet ice=new(2383,608,[blizzard,frost,idle],300,Panel:new(300,350,512,350));
        SimPet fish=new(2315,699,[1604,1605,1608,idle],310,Panel:new(250,350,400,350));
        SimPet stone=new(2456,732,[1838,1839,1840,1841],190,Panel:new(541,332,310,432));
        SimPet dummy=new(3229,3000,[idle,frost],300,Panel:new(300,350,350,350));
        SimLine line=new("20:39 天梯",[]){ReplayFirst=true,RecordedAccuracy=true};
        BattleState Board(SimPet left,SimPet right)=>BattleLab.Load(new([],[left,fish],[right,dummy]),catalog);
        var board=Board(ice,stone with { Shield=732 });
        board.RivalActive!.Stages[4]=-3;
        var snow=new BattleSimulation(catalog,board,line).Play(blizzard,1840);
        check(snow.Rival.Shield==552 && snow.Mine.Stages[2]==1 && snow.Rival.Pp[2]==8 && snow.Rival.Pp[3]==11,
            $"R44 冰川暴雪扣盾180，首次命中强化和冰队友删PP {snow}");
        var delayed=new BattleSimulation(catalog,Board(ice,dummy),line with {MissMine=[1]});
        var miss=delayed.Play(blizzard,idle);
        var second=delayed.Play(idle,idle);
        var third=delayed.Play(idle,idle);
        var end=delayed.Play(idle,idle);
        check(miss.Mine.Stages[2]==0 && second.Mine.Stages[2]==1 && third.Mine.Stages[2]==1 &&
              second.Rival.Hp[0]==3000-76 && third.Rival.Hp[0]==3000-76-152 && end.Rival.Hp[0]==third.Rival.Hp[0],
              $"冰川首段未中，二段首次命中仅加一次魔攻，三段按两级物攻结算后结束 {miss} {second} {third} {end}");
        var boss=Board(ice,dummy);
        boss.CombatType=2;
        var shortCast=new BattleSimulation(catalog,boss,line);
        shortCast.Play(blizzard,idle);
        check(shortCast.Play(idle,idle).Rival.Hp[0]==2800,"冰川对首领只有一段200固伤");
        board=Board(ice with {Hp=200,MaxHp=900},dummy);
        board.RivalActive!.Stages[3]=board.RivalActive.Stages[5]=board.RivalActive.Stages[6]=2;
        board.RivalActive.Stages[1]=-1;
        var bite=new BattleSimulation(catalog,board,line).Play(frost,idle);
        check(bite.Rival.Stages[3]==0 && bite.Rival.Stages[1]==-1 && bite.Rival.Stages[5]==2 &&
            bite.Rival.Stages[6]==2 && bite.Mine.Hp[0]==200+(3000-bite.Rival.Hp[0])/2,"霜寒刺骨只清五项正强化并吸取一半伤害");
        SimPet ghost=new(3297,320,[soul,idle,3640,3641],310,1200,Panel:new(200,300,450,350),Pp:[6,2,2,6]);
        board=Board(ghost,dummy);
        board.MyActive!.Stages[2]=2;
        board.MyActive.Stages[4]=-1;
        var steal=new BattleSimulation(catalog,board,line with {MissMine=[1]}).Play(soul,idle);
        check(steal.Mine.Stages.All(x=>x==0) && steal.Rival.Marked && steal.Mine.Confused &&
            steal.Mine.Pp[1]==3 && steal.Mine.Pp[2]==2 && steal.Mine.Hp[0]==320+(3000-steal.Rival.Hp[0])/2,
            $"掠魂必中并清自身强化、左优先回PP，迷失反施混乱 {steal}");
        var hurt=new BattleSimulation(catalog,Board(ghost,dummy),line with {ReplayFirst=false}).Play(soul,frost);
        check(!hurt.Rival.Marked && hurt.Mine.Pp[0]==6,"掠魂出手前受伤，返还本技能PP且不赋迷失");
        // 同一套三威力一变化配招。隔离生息限伤，检查暴击、增伤与回复取整的顺序。
        var mage=new SimPet(3297,573,[3642,3641,3640,soul],323,678,104,
            Panel:new(183,339,598,443),Pp:[3,8,8,6]);
        var flower=new SimPet(3262,394,[3489,idle],262,660,Panel:new(306,360,600,450));
        var sample=Board(mage,flower);
        sample.MyActive!.Youling=new(1,0,1,false,true);
        sample.RivalActive!.GetOrCreateGuard(3489).SetDuration(5);
        int strike=0;
        var low=line with {Roll=0,ObservePower=(own,id,amount)=>{if(own && id==soul)strike=amount;}};
        var result=new BattleSimulation(catalog,sample,low).Play(soul,idle);
        check(strike==223 && result.Mine.Hp[0]==660 && result.Mine.Pp.SequenceEqual(new[]{3,9,8,5}),
            $"掠魂对方损266加39威力，172增伤到223，先回86再回1，排除游灵惊魂并靠左补PP {strike} {result.Mine.Hp[0]}");
        int SoulHit(int lost,bool second=false)
        {
            var test=Board(ghost,dummy with {Hp=(ushort)(3000-lost),MaxHp=3000});
            strike=0;
            new BattleSimulation(catalog,test,low with {ReplayFirst=!second}).Play(soul,second?frost:idle);
            return strike;
        }
        int cappedHit=SoulHit(500),aboveCap=SoulHit(1000),belowCap=SoulHit(480),retort=SoulHit(0,true);
        check(cappedHit==aboveCap && belowCap<cappedHit && retort==cappedHit,
            $"掠魂先手看对方已损、受先手伤害看自身，两支均按15%封顶75 {cappedHit}/{aboveCap}/{belowCap}/{retort}");
        var clear=Board(mage,dummy);
        clear.MyActive!.Stages[2]=clear.MyActive.Stages[3]=2;
        clear.MyActive.Stages[4]=-1;
        clear.MyActive.ImmuneDebuff=true;
        var spent=new BattleSimulation(catalog,clear,low).Play(soul,idle);
        check(spent.Mine.Stages.All(x=>x==0) && spent.Rival.Stages[3]==-1,
            "掠魂出招强制清正负强化，游灵本回合只反降一次魔防");
        var normalSoul=Board(mage,dummy);
        var ordinary=new BattleSimulation(catalog,normalSoul,line).Play(3642,idle);
        var blocked=new BattleSimulation(catalog,normalSoul,line with {CriticalMine=[1],MissMine=[1]}).Play(3642,idle);
        check(ordinary.Rival.Hp[0]==blocked.Rival.Hp[0] && ordinary.Rival.Hp[0]<3000,
            "游灵首招为威力时必中，掠魂外的主动威力技不能暴击");
        float RemainingSouls(ushort mask,bool reentry)
        {
            var prior=Board(mage,dummy);
            prior.MyActive!.Youling=new(2,0,1,false,true);
            prior.MyActive.FieldStatusKnown=true;
            prior.MyActive.ImmuneStatus=mask;
            if(reentry)
            {
                prior.Round=2;
                SimEvent.Append(prior,true,1,-2,round:1);
                SimEvent.Append(prior,true,2,-1,round:2);
            }
            var sim=new BattleSimulation(catalog,prior,line);
            return sim.LadderMarks(sim.State.MyActive!,sim.State.RivalActive!).Item1;
        }
        check(RemainingSouls(5824,false)==1/3f && RemainingSouls(5824,true)==2/3f &&
            RemainingSouls(32768,false)==2/3f,"游灵首登新增诅咒和恐惧抗性，补算后手消耗，重新登场和全免不倒推");
        var empowered=Board(mage,dummy with {Skills=[1097,idle]});
        empowered.MyActive!.Youling=new(2,0,0,true,false);
        var doubled=new BattleSimulation(catalog,empowered,line).Play(3641,1097);
        check(doubled.Mine.Stages[2]==2 && doubled.Mine.Stages[3]==2,
            $"游灵准备后的变化技能强化翻倍 {string.Join(',',doubled.Mine.Stages)}");
        var passive=new BattleSimulation(catalog,empowered,line).Play(3641,idle);
        check(passive.Mine.Stages[2]==3 && passive.Mine.Stages[3]==2,
            $"对手升物攻时游灵被动魔攻额外加一级，不受游灵惊魂上限限制 {string.Join(',',passive.Mine.Stages)}");
        empowered.MyActive.Stages[4]=-2;
        var boosted=new BattleSimulation(catalog,empowered,line).Play(3642,idle);
        check(boosted.Mine.Stages[4]==0 && boosted.Mine.Stages[2]==1,"游灵准备后的威力技能结算后净化负面并提升魔攻");
        var wall=new BattleSimulation(catalog,Board(stone,dummy),line);
        check(wall.Play(1838,idle).Mine.Shield==732 && wall.Play(1841,idle).Mine.Shield==732 &&
            wall.Play(1841,idle).Mine.Shield==0,"磐岩坚壁在两次后续结算后清盾");
        int TeamHit(int switchRound)
        {
            var b=BattleLab.Load(new([],[fish,dummy],[dummy]),catalog);
            b.MyActiveIndex=2;
            b.Round=10;
            if(switchRound>0)b.SimHistory=new(new(null,true,1,1,1604,false){Round=1},true,1,1,-2,false){Round=(uint)switchRound};
            int hit=0;
            new BattleSimulation(catalog,b,line with {ObservePower=(mine,id,n)=>{if(!mine)hit=n;}}).Play(idle,frost);
            return hit;
        }
        int normal=TeamHit(0);
        check(normal>0 && TeamHit(2)==normal*85/100 && TeamHit(7)==normal,"太初觉醒提前换下，全队保留15%威力减伤，期满换下不延续");
        var awakening=new BattleSimulation(catalog,Board(fish,dummy),line);
        awakening.Play(1604,idle);
        awakening.Play(1605,idle);
        check(awakening.State.MyActive!.ImmuneDebuff,"时光倒流不覆盖太初觉醒免负");
        var battle=BattleLab.Load(new([],[fish,dummy],[dummy]),catalog);
        int observed=0;
        var swapped=new BattleSimulation(catalog,battle,line with {ObservePower=(mine,id,n)=>{if(!mine)observed=n;}});
        swapped.Play(1604,idle);
        swapped.Play(-2,frost);
        check(observed==normal*85/100,"太初觉醒实走换宠后，非双鱼队友承受85%威力伤害");
        var wu=new SimPet(3316,1000,[3694,idle],260,Talent:108);
        var protectedSide=new BattleSimulation(catalog,Board(wu,dummy),line);
        protectedSide.Play(3694,idle);
        check(protectedSide.State.MyActive!.ImmuneExpel && !protectedSide.State.MySpirits[1].ImmuneExpel,
            "涤尘净心提供自身防驱逐");
        protectedSide.Play(-2,idle);
        check(!protectedSide.State.MySpirits[0].ImmuneExpel,"武圣换下解除自身防驱逐");
        var lockField=Board(ghost with {Skills=[3640,3642,soul,idle],Pp=null},dummy);
        lockField.WeatherId=21;
        lockField.WeatherEndRound=8;
        var dream=new BattleSimulation(catalog,lockField,line);
        var selected=dream.Play(3640,idle);
        var following=dream.Play(idle,idle);
        check(selected.Rival.Pp[0]==39 && following.Rival.Pp[0]==37,"织梦迷魂额耗从下次选招开始");
    }
}

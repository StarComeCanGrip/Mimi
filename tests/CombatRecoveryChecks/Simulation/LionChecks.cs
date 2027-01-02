using MxClient.Core.Combat;

internal static class LionChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet lion=new(3159,600,[3225,3229,3228,1978],337,1000,76,Panel:new(356,370,549,460));
        SimPet idle=new(3229,3000,[551,1097],250,Panel:new(350,370,350,460));
        BattleState Board()=>BattleLab.Load(new([], [idle,lion,idle],[idle,idle]),catalog);
        var state=Board();
        state.MyActiveIndex=2;
        state.Round=11;
        state.MySpirits[0].Hp=state.MySpirits[2].Hp=0;
        var first=new SimEvent(null,true,2,2,3225,false){Round=9,ObservedWhite=1};
        var second=new SimEvent(first,true,2,1,3229,false){Round=10,ObservedWhite=2};
        var incoming=new SimEvent(second,false,1,2,3914,false){Round=11,LionFallenMask=(1<<1)|(1<<3)};
        state.SimHistory=new SimEvent(incoming,true,2,1,3228,false){Round=11,ObservedWhite=3};
        BattleSimulation Game()=>new(catalog,state,new("鏖斗与禁锢",[]));
        var sim=Game();
        check(sim.LegalActions(false) is [0],"鏖斗两名相邻队友阵亡叠满后，胁天禁锢下一回合");
        state.Round=12;
        check(Game().LegalActions(false) is [0],"禁锢第二回合仍生效");
        state.Round=13;
        check(Game().LegalActions(false).Contains(551),"禁锢过两回合解除");
        state.SimHistory=new SimEvent(null,true,2,2,3225,false){Round=13,ObservedWhite=5};
        var fast=Game();
        fast.Play(3228,551);
        check(fast.LegalActions(false) is [0],"先手胁天从下回合禁锢");
        fast.Play(1978,0);
        fast.Play(1978,0);
        check(fast.LegalActions(false).Contains(551),"先手胁天不额外禁锢第三回合");
        var cancel=Game();
        cancel.Play(3228,551);
        cancel.Play(3228,0);
        check(cancel.LegalActions(false).Contains(551),"未重新叠满时重放胁天立即解除禁锢");

        BattleSimulation Duel(SimPet me,SimPet other,bool fast=true,bool boss=false)
        {
            var board=BattleLab.Load(new([], [me],[other]),catalog);
            if(boss)board.CombatType=2;
            return new(catalog,board,new("胁天",[]){ReplayFirst=fast});
        }
        var low=lion with {Pp=[1,1,5,5]};
        var empty=idle with {Pp=[40,0]};
        var failed=Duel(low,empty).Play(3228,551);
        check(failed.Mine.Pp[0]==3 && failed.Mine.Pp[1]==1 && failed.Actions.Contains("扣100"),
            "先手诱导失败，按空格数追加固伤并优先回复靠左最低PP");
        var late=Duel(low,idle,false);
        var healed=late.Play(3228,551);
        check(healed.Mine.Hp[0]==651 && healed.Mine.Pp[0]==1 && late.LegalActions(false) is [551],
            "后手命中变化招，给自己回复50并诱导，无失败补偿");
        var exhausted=Duel(low,idle with {Pp=[4,5]},false);
        var deleted=exhausted.Play(3228,551);
        check(deleted.Mine.Pp[0]==3 && deleted.Rival.Pp[0]==0 && deleted.Actions.Contains("扣100"),
            "对手先用再删3PP，耗尽时判诱导失败");
        var immune=Duel(low,idle,false,true).Play(3228,551);
        check(immune.Rival.Pp[0]==39 && immune.Rival.Hp[0]==3000 && immune.Mine.Pp[0]==1,
            "胁天对boss不生效");
        var change=lion with {Skills=[1442,3229,3228,1978],Pp=[5,0,0,7]};
        var mixed=Duel(change,idle);
        int prior=mixed.Initiative(false,551);
        var result=mixed.Play(1442,551);
        check(result.Field==13 && result.Mine.Pp[1]==1 && result.Mine.Pp[2]==1 &&
            result.Mine.Hp[0]==742,$"鏖斗变化招按已损回复、回空格威力PP、白堕提示与血月 {result.Field} {result.Mine.Hp[0]} {string.Join(',',result.Mine.Pp)}");
        var slow=Duel(change,idle,false);
        slow.Play(1442,551);
        check(slow.Initiative(false,551)==prior-1,"敌方目标的变化技能降低其下次先手");
        slow.Play(1978,551);
        check(slow.Initiative(false,551)==prior,"一次先手降低不会持续到再下一招");
        var sacrifice=Board();
        sacrifice.MyActiveIndex=2;
        sacrifice.MySpirits[0].Hp=sacrifice.MySpirits[2].Hp=0;
        sacrifice.Round=11;
        sacrifice.SimHistory=incoming;
        sacrifice.MyActive!.SetKnownPp(2,1);
        var revive=new BattleSimulation(catalog,sacrifice,new("胁天末PP",[]){ReplayFirst=true});
        var last=revive.Play(3228,551);
        check(last.Mine.Hp is [150,0,150],"胁天末PP自损，禁锢消耗后按三层复活两名游魂");
        revive.Play(-1,0);
        check(revive.LegalActions(false) is [0],"禁锢源阵亡补位后仍停一回合");
        revive.Play(551,0);
        check(revive.LegalActions(false).Contains(551),"禁锢源阵亡换人后不再停第二回合");
        var fatal=BattleLab.Load(new([], [idle,lion with {Hp=1},idle],
            [idle with {Skills=[1978],Panel=new(350,370,1500,460)}]),catalog);
        fatal.MyActiveIndex=2;
        var killed=new BattleSimulation(catalog,fatal,new("致命伤不触发鏖斗",[]){ReplayFirst=false}).Play(3228,1978);
        check(killed.Mine.Hp is [3000,0,3000],"狂狮被威力段击倒后相邻队友不再扣50");
        var combo=BattleLab.Load(new([], [idle with {Hp=50},lion with {Hp=1},idle,idle],
            [new SimPet(3266,800,[3496,3497],380,Panel:new(500,350,200,350))]),catalog);
        combo.MyActiveIndex=2;
        combo.Round=1;
        SimEvent.Append(combo,false,1,3496,target:2,round:1);
        var tail=new BattleSimulation(catalog,combo,new("204024 R4 平波续段",[]){ReplayFirst=false});
        var finish=tail.Play(3228,3497);
        check(finish.Mine.Hp is [0,0,2950,3000],
            $"平波续段击倒狂狮仍触发鏖斗，邻位可以阵亡，非邻位不受影响 {finish}");
    }
}

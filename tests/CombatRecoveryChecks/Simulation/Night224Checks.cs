using MxClient.Core.Combat;

internal static class Night224Checks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet king=new(2980,400,[2710,2711,2712,2713],300,1000,Panel:new(250,400,200,400));
        SimPet target=new(3229,1000,[1097,1355,1132],240,1000,Panel:new(240,350,240,350));
        BattleSimulation Game(int weather=0,int[]? misses=null,Action<bool,uint,int>? observePower=null)
        {
            var state=BattleLab.Load(new([],[king],[target],Weather:weather,WeatherLeft:weather==0?0:4),catalog);
            return new(catalog,state,new("224629 寂夜魔王",[],MissMine:misses)
                {ReplayFirst=true,ObservePower=observePower});
        }

        int power=0;
        var bone=Game(observePower:(_,_,hit)=>power=hit);
        var first=bone.Play(2712,1097);
        check(first.Field==13 && first.Mine.Hp[0]==482 && first.Rival.Hp[0]==1000-power-35-250 &&
            first.Actions.Contains("诅咒扣250") &&
            bone.BloodInheritance(bone.State.MyActive!)==2,
            $"224629 漆骨按主动血脉叠层前的1层结算35固伤，叠层后回2，再回80血月 {first.Mine.Hp[0]} {first.Rival.Hp[0]} {power} {string.Join(',',first.Actions)}");

        var execute=Game();
        execute.State.RivalActive!.Hp=(ushort)(power+180);
        var executed=execute.Play(2712,1097);
        check(executed.Actions.Contains("扣35") && executed.Rival.Hp[0]==0 && executed.Mine.Hp[0]==480 &&
            executed.Mine.Pp[2]==catalog.Skill(2712)!.PpMax &&
            executed.Rival.Pp[1]==catalog.Skill(1355)!.PpMax-1 && execute.BloodInheritance(execute.State.MyActive!)==1,
            "漆骨威力后180，固伤后145才低于16%斩杀线，删回PP但不回传承精力");
        var boundary=Game();
        boundary.State.RivalActive!.Hp=(ushort)(power+195);
        boundary.Play(2712,1097);
        check(boundary.BloodInheritance(boundary.State.MyActive!)==2 &&
            NightKingMechanics.ThresholdHp(2712,[new(1,-248,135),new(1,-80,55),new(1,-9999,0)])==55 &&
            NightKingMechanics.ThresholdHp(2712,[new(1,0,732),new(1,0,732)])==732,
            "漆骨固伤后正好16%不斩杀，回放取第二段，不误用9999或漏算护盾");

        var flame=Game(weather:13);
        check(flame.Play(2711,1097).Mine.Hp[0]==480,"224629 R33 堕魂结束时结算血月80回复");

        var blocked=BattleLab.Load(new([],[king],[target]),catalog);
        blocked.Round=1;
        blocked.SimHistory=new SimEvent(null,true,1,1,2712,false)
            {Round=1,TargetDamageHits=2,NightPowerHpLeft=1000};
        var restored=new BattleSimulation(catalog,blocked,new("漆骨全盾",[]));
        check(restored.BloodInheritance(restored.State.MyActive!)==2,
            "漆骨新目标全盾承伤仍叠层，不以实际扣血代替受击");

        var missed=Game(weather:13,misses:[1]);
        var miss=missed.Play(2712,1097);
        check(miss.Field==13 && miss.FieldLeft<4 && miss.Mine.Hp[0]==480 && miss.Rival.Hp[0]==1000 &&
            missed.BloodInheritance(missed.State.MyActive!)==0,"既有血月仍回复80，漆骨未命中不刷新场地和传承");
    }
}

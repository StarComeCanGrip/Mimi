using MxClient.Core.Combat;

internal static partial class SkillMechanicsChecks
{
    private static void CheckDarkSkills(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet yi=new(2628,500,[2321,2322,2323,1442],400,1000,Panel:new(250,300,400,300));
        SimPet bird=new(2825,1000,[2481,2482,2483,2484],400,1000,Talent:26,Panel:new(250,300,400,300));
        SimPet safe=new(2378,3000,[551,258,1438,1763],200,3000,Panel:new(300,300,300,300));
        SimPet wing=new(3229,1000,[551],200,1000);
        SimPet devil=new(3174,1000,[551],200,1000);
        BattleSimulation Make(SimPet[] me,SimPet[] foe,int field=0,int[]? misses=null)
        {
            var s=BattleLab.Load(new([],me,foe,Weather:field,WeatherLeft:10),catalog);
            return new(catalog,s,new("暗黑技能",[],MissMine:misses));
        }
        var drain=Make([yi],[safe,wing,devil,wing with{Hp=3}]);
        var r=drain.Play(2321,551);
        check(drain.PartialMoves.Length==0 && r.Mine.Hp[0]==752 && r.Rival.Hp.SequenceEqual([3000,900,850,1]),
            "黑暗权能区分恶魔和非恶魔，吸取留一血且只回实际损失");
        var blade=Make([yi],[safe,wing],misses:[1]);
        var x=blade.Play(2322,551);
        check(x.Field==5 && x.Rival.Hp.SequenceEqual([2940,940]),"冥刃落空仍召暗黑城并全队固伤");
        blade.State.RivalSpirits[1].Stages[2]=-2;
        var y=blade.Play(2321,551);
        check(y.Rival.Hp[1]==745,"冥刃带出按负面一项两级重算，叠加黑暗权能吸取");
        blade.State.RivalActive!.Stages[0]=-6;
        check(blade.Play(2321,551).Rival.Hp[1]==525 && blade.Play(2321,551).Rival.Hp[1]==425,
            "冥刃伤害封顶120，第三段后停止");
        var bats=Make([yi],[safe],misses:[1]);
        var whiff=bats.Play(2323,551);
        check(whiff.Rival.Hp[0]==3000 && whiff.Mine.Hp[0]==500,"暗蝠无场且恰好半血可落空，无附效");
        var hit=Make([yi with{Hp=499}],[safe],misses:[1]).Play(2323,551);
        check(hit.Rival.Hp[0]<3000 && hit.Mine.Hp[0]==999,"暗蝠低于半血必中，未受伤回复一半最大精力");
        var eyes=Make([bird],[safe],5);
        var eye=eyes.Play(2482,551);
        check(eye.Rival.Hp[0]==2800 && eye.Mine.Stages[0]==-1 && eye.Field==5,
            "暗黑之眼固伤封顶，暗黑之源主动后自降物攻");
        check(BattleSimulation.DarkSourcePercent(eyes.State.MyActive!)==70,"暗黑之源负一级物攻减伤30%");
        var miss=Make([bird],[safe],misses:[1]);
        check(miss.Play(2482,551).Rival.Hp[0]==3000 && miss.Play(2481,551).Rival.Hp[0]==3000,
            "暗黑之眼首段落空不挂续段");
        var wind=Make([bird],[safe,wing],misses:[1,2,3,4,5]);
        var gust=wind.Play(2483,551);
        check(gust.Mine.Stages[2]==1 && gust.Rival.Hp[0]==3000,"层岚风切落空仍强魔攻并计层");
        wind.Play(2483,551);
        wind.Play(2481,-2);
        wind.Play(2481,-1);
        var capped=wind.Play(2483,551);
        check(capped.Rival.Pp[1]==catalog.Skill(258)!.PpMax-1,"层岚标记跨换宠保留，第三层落空仍删全技能");
    }
}

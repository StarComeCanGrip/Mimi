using MxClient.Core.Combat;

internal static partial class SkillMechanicsChecks
{
    private static void CheckLucifer(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet lucifer=new(3307,700,[3669,3670,3671,3672],370,Talent:70,Panel:new(195,330,440,340));
        SimPet dummy=new(3229,3000,[551,258],250,Panel:new(300,320,300,320));
        BattleSimulation Sim(SimPet left,SimPet right,int? marks=null,SimLine? line=null,int field=0)
        {
            var state=BattleLab.Load(new([], [left,dummy],[right,dummy],Weather:field,WeatherLeft:6),catalog);
            if(marks is int n) state.MyActive!.TalentDisplayMarks["field-resource/sly"]=new("sly_layers","狡黠",null,true,$"狡黠{n}/3");
            return new(catalog,state,line??new("路西法",[]));
        }
        var initial=Sim(lucifer,dummy);
        var unknown=initial.State.MyActive!.Copy();
        unknown.OwnPanelSpeed=null;
        check(BattlePanelEstimate.From(unknown,catalog.Spirit(3307),null).Speed==397 &&
            initial.PanelOf(initial.State.MyActive!).Speed==370,"路西法缺面板按满速，已知速度优先");
        check(AdviceField.PowerReduction(5,catalog.Spirit(3307),2)==.75 &&
            AdviceField.PowerReduction(5,catalog.Spirit(2378),2)==1,"暗黑城只减恶魔系威力伤害");
        var caster=Sim(lucifer with {Hp=614,MaxHp=654},dummy,2);
        var applied=caster.Play(3672,551);
        check(applied.Mine.Hp[0]==538 && applied.Actions.Contains("施咒消耗76") &&
            applied.Actions.Contains("诅咒扣750"),"诅咒按施术者当前精力收取一次代价，目标按最大精力扣血");
        caster.Play(3669,-2);
        check(!caster.State.RivalSpirits[0].Buffs.Any(b=>b.Id==10),"被诅咒者换下清空诅咒");
        var atRisk=new SimPet(2378,274,[1763,1438,1761,1762],383,710,Panel:new(248,458,427,342));
        var race=Sim(lucifer with {Speed=397,Panel=new(248,370,549,460)},atRisk,3,field:5);
        race.State.MyActive!.Stages[2]=-2;
        race.State.RivalActive!.Buffs.Add(new BuffInfo(10,1,0));
        var lethal=race.Play(3671,1762);
        check(race.FirstSide=="Mine" && lethal.Rival.Hp[0]==0 && lethal.Rival.Pp[3]==4 && !lethal.Actions.Any(a=>a.Contains("幻魅")) &&
            !race.State.RivalActive.Buffs.Any(b=>b.Id==10),"满速路西法同先手先动，追加固伤和诅咒使毒王无法出手");
        check(initial.State.MyActive!.Shield==700 && initial.LuciferOf(initial.State.MyActive)==(false,0,false) &&
            AdviceControl.Immune(initial.State.MyActive,10,0) && !AdviceControl.Immune(initial.State.MyActive,8,0),
            "晨星初登以三印换等血盾，免诅咒不免恐");
        initial.Play(-2,551);
        check(initial.Play(-1,551).Mine.Shield==0,"晨星离场再入不补盾");
        var morning=Sim(lucifer with {Hp=200,MaxHp=700},dummy);
        morning.State.MyActive!.Stages[0]=1;
        morning.State.RivalActive!.Stages[2]=2;
        morning.State.RivalActive.Stages[4]=-1;
        var guard=morning.Play(3669,551);
        check(guard.Mine.Stages[0]==1 && guard.Rival.Stages[2]==0 && guard.Rival.Stages[4]==0,
            "晨星新召曙光对同回合行动的非光系生效，双属性含光系保留强化");
        check(guard.Field==22 && guard.Mine.Hp[0]==550 && guard.Mine.Guards is [6] &&
            morning.State.MyActive!.ImmuneDebuff,"晨星净化、回血、曙光和六回合保护");
        var blaze=morning.Play(3671,551);
        check(blaze.Field==13 && morning.LuciferOf(morning.State.MyActive!) is (true,>=1,false) &&
            blaze.Rival.ControlLeft>0 && blaze.Mine.Stages[2]==1,"曙光炼狱即时转堕落并触发血月、强化及恐惧");
        var fallen=Sim(lucifer,dummy,2);
        check(fallen.Play(3669,551).Field==5 && fallen.State.MyActive!.Shield==0,"堕落形态召唤暗黑城");
        fallen.Play(-2,551);
        fallen.Play(-1,551);
        check(fallen.LuciferOf(fallen.State.MyActive!) is (true,2,false) && fallen.State.MyActive!.Shield==0,
            "换下保留堕落和印记，返场不再开盾");
        var miss=new SimLine("强制未中",[],MissMine:[1]);
        var dawnLight=Sim(lucifer,dummy,line:miss).Play(3672,551);
        var darkLight=Sim(lucifer,dummy,2,miss).Play(3672,551);
        check(dawnLight.RivalLoss>0 && darkLight.RivalLoss==0 && darkLight.Rival.Pp[1]==catalog.Skill(258)!.PpMax,
            "破魔仅晨星必中，堕落落空不群删");
        check(Sim(lucifer,dummy,line:miss).Play(3671,551).RivalLoss==0 &&
            Sim(lucifer,dummy,1,miss).Play(3671,551).RivalLoss>0,"炼狱仅堕落必中");
        var darkEnemy=dummy with {Species=3174};
        var weak=lucifer with {Panel=new(195,330,80,340)};
        var doublePower=Sim(weak,dummy,2,new("暴击派生固伤",[],CriticalMine:[1])).Play(3671,551);
        var segments=doublePower.Actions.Where(x=>x.StartsWith("扣")).Select(x=>int.Parse(x[1..])).ToArray();
        check(segments.Length==2 && segments[0] is >0 and <300 && segments[1]==segments[0]/2,
            "两印炼狱按暴击后威力追加一半固伤，不重复翻倍");
        var purge=Sim(lucifer,darkEnemy,field:5).Play(3672,551);
        check(purge.Mine.Stages[2]==2 && purge.Field==0 && purge.Rival.Pp[1]==catalog.Skill(258)!.PpMax-2,
            "晨星破魔清暗黑城、打恶魔双删、魔攻共加二");
        var lure=Sim(lucifer with {Hp=300,MaxHp=700},dummy);
        var seed=lure.Play(3670,551);
        check(seed.Mine.Hp[0]==400 && seed.Rival.Hp[0]==2900,"腐化首轮按损失精力回复并造成等额固伤");
        var switched=lure.Fork();
        switched.Play(3669,-2);
        switched.Play(3669,-1);
        switched.Play(3669,551);
        check(!switched.LuciferOf(switched.State.RivalActive!).Lured,"原目标换出后返回不再触发腐化");
        var same=lure.Fork();
        var tripped=same.Play(3672,551);
        check(same.LuciferOf(same.State.RivalActive!).Lured && tripped.Field==5 &&
            tripped.Mine.Pp[3]==catalog.Skill(3672)!.PpMax && tripped.Rival.Pp[1]==catalog.Skill(258)!.PpMax-3,
            "复读触发蛊惑、返还其他PP并群删");
        same.Play(3669,-2);
        check(!same.LuciferOf(same.State.RivalSpirits[0]).Lured,"蛊惑目标换下清标记");
        var noRepeat=lure.Play(3669,258);
        check(noRepeat.Mine.Stages[2]==1 && noRepeat.Rival.Hp[0]==2840,"不复读时按恶魔与光系宠物数追固伤并升魔攻");
        var noLure=Sim(lucifer,dummy,line:miss);
        noLure.Play(3670,551);
        noLure.Play(3669,551);
        check(!noLure.LuciferOf(noLure.State.RivalActive!).Lured,"腐化落空不留追踪");
        SimPet immune=new(2378,3000,[1761,1762,1763,1438],300,Panel:new(250,320,370,320));
        var slow=Sim(lucifer,immune,field:22);
        var reduced=slow.Play(3671,1763);
        check(reduced.Rival.Pp[2]==0 && slow.Initiative(false,1761)==9 && slow.Initiative(false,-2)==8,
            "炼狱曙光免恐删四，延迟下次技能不影响换宠");
        slow.Play(3671,1762);
        check(slow.Initiative(false,1761)==9,"连续炼狱只减一级先手");
        var exit=slow.Fork();
        exit.Play(-2,-2);
        check(exit.Initiative(false,551)==catalog.Skill(551)!.Speed,"双方离场不继承惩罚");
        var leave=Sim(lucifer,immune,1);
        leave.Play(3671,1762);
        leave.Play(-2,1438);
        check(leave.Initiative(false,1761)==10,"施术方离开后不再延迟");
        var noHit=Sim(lucifer,immune,line:miss,field:22);
        var fail=noHit.Play(3671,1763);
        check(noHit.Initiative(false,1761)==10 && fail.Rival.Pp[2]==4 && fail.Field==22 &&
            noHit.LuciferOf(noHit.State.MyActive!) is (false,0,false),"晨星炼狱未中无任何效果");
        var delayed=Sim(lucifer,immune,1);
        delayed.Play(3671,1762);
        delayed.Play(3669,1761);
        check(delayed.Initiative(false,1761)==10,"成功主动出招消耗先手惩罚");
        SimPet flower=new(3109,92,[3071,3072,3069,3070],257,645,Shield:120);
        var curse=Sim(dummy,flower);
        var victim=curse.State.RivalActive!;
        victim.Buffs.Add(new BuffInfo(10,1,0));
        victim.GetOrCreateGuard(3069).SetDuration(4);
        var late=curse.Fork().Play(551,3070);
        check(late.Rival.Hp[0]==479+105 && late.Rival.Shield==120,
            $"先手萌生枝净化诅咒，草系额外回复芬芳96×1.1，后手结束无扣血 {late}");
        var stay=Sim(dummy,flower with {Skills=[551]});
        stay.State.RivalActive!.Buffs.Add(new BuffInfo(10,1,0));
        stay.State.RivalActive.GetOrCreateGuard(3069).SetDuration(4);
        var tick=stay.Play(551,551);
        check(tick.Rival.Hp[0]==1 && tick.Rival.Shield==120,"瘴满雾下诅咒保一血");
        var raw=Sim(dummy,flower with{Hp=600,Skills=[551]});
        raw.State.RivalActive!.Buffs.Add(new BuffInfo(10,1,0));
        raw.State.RivalActive.GetOrCreateGuard(3069).SetDuration(4);
        raw.State.MyActive!.Stages[0]=5;
        var damage=raw.Play(551,551);
        check(damage.Rival.Hp[0]==439 && damage.Actions.Count(x=>x.Contains("诅咒扣161"))==1,"对手出招结束后诅咒不吃减伤，只扣一次");
    }
}

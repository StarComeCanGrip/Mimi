using MxClient.Core.Combat;

internal static partial class SkillMechanicsChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check,SimPet train,SimPet plain,SimPet leo,SimPet rose)
    {
        SimPet healthy=plain with {Hp=3000};
        SimPet suo=new(3109,200,[3069,3070,3071,3072],257,1000,Panel:new(150,340,450,346),Pp:[4,5,9,9]);
        BattleSimulation Sim(SimPet[] mine,SimPet[] enemy,SimLine? line=null,int field=0,uint round=0,
            bool? mineFirst=null,SimEvent? history=null,bool boss=false)
        {
            var state=BattleLab.Load(new([],mine,enemy,Weather:field,WeatherLeft:5),catalog);
            state.Round=round;
            if(mineFirst.HasValue)
                (mineFirst.Value?state.RivalSpirits:state.MySpirits).Add(new SpiritState
                    {Id=2941,Index=6,Hp=0,MaxHp=700,ControlledFaintRound=round});
            state.SimHistory=history;
            if(boss) state.CombatType=2;
            return new(catalog,state,line??new("技能核对",[]));
        }
        SimPet tiger=new(2604,655,[1733,1448,1734,1732],301,Panel:new(500,320,210,320));
        SimPet dummy=new(3229,3000,[],250,Panel:new(320,320,320,320));
        CheckDarkSkills(catalog,check);
        CheckLucifer(catalog,check);
        int critBasis=BattleDamageCalculator.ResolvePower(new(100,100),.5,true,100);
        check(critBasis==200 && BattleDamageCalculator.FixedFromPower(critBasis,50)==100 &&
            BattleDamageCalculator.FixedFromPower(critBasis,100,150)==150,"威力暴击后派生固伤，再按固伤上限结算");
        check(BattleDamageCalculator.ResolvePower(new(101,101),.5,true,60)==121,
            "威力先暴击后虚弱，取整顺序一致");
        {
            SimPet boxer=new(2744,3000,[2026,258,551],320,Panel:new(500,320,320,320));
            var missPunch=new SimLine("重拳落空",[],MissMine:[1]);
            var targetPunch=dummy with{Skills=[551]};
            var even=Sim([boxer],[targetPunch,dummy,dummy],missPunch);
            var equal=even.Play(2026,551);
            check(even.PartialMoves.Length==0 && equal.Rival.Hp.SequenceEqual([2850,2955,2955]),
                "毁灭重拳同血落空仍按物攻造成150固伤和后排各45波及");
            var punchCap=Sim([boxer],[targetPunch with{Hp=2100},dummy],missPunch).Play(2026,551);
            check(punchCap.Rival.Hp.SequenceEqual([1800,2910]),"重拳300固伤封顶后按90波及");
            var injured=boxer with{Hp=2999,MaxHp=3000};
            var dodgePunch=Sim([injured with {Hp=1500}],[new SimPet(2941,3000,[2636],402,Panel:new(200,320,200,320))]);
            dodgePunch.State.MyActive!.FieldStatusKnown=true;
            dodgePunch.State.MyActive.ImmuneStatus=128;
            var evaded=dodgePunch.Play(2026,2636);
            check(evaded.Actions.Any(x=>x.Contains("毁灭重拳未中")) && evaded.RivalLoss==0,
                "低血重拳命中必暴但不必中，遇双龙闪避无伤害");
            check(Sim([injured],[targetPunch,dummy],missPunch).Play(2026,551).Rival.Hp.SequenceEqual([3000,3000]),
                "低血重拳威力落空没有固伤或波及");
            int normal=2850-Sim([boxer],[targetPunch]).Play(2026,551).Rival.Hp[0];
            int critical=3000-Sim([injured],[targetPunch]).Play(2026,551).Rival.Hp[0];
            check(normal>0 && Math.Abs(critical-2*normal)<=3,"重拳低血威力必暴");
            var replayCrit=new SimLine("暴击回放",[],CriticalMine:[1]);
            var critPunch=Sim([boxer],[targetPunch,dummy],replayCrit).Play(2026,551);
            check(critPunch.Rival.Hp.SequenceEqual([2850-2*normal,2955]),"暴击只翻倍威力段，150固伤和45波及不变");
            check(Sim([injured],[targetPunch],replayCrit).Play(2026,551).Rival.Hp[0]==3000-critical,
                "回放暴击与技能必暴只算一次");
            var foe=dummy with{Skills=[258]};
            var clean=Sim([boxer],[foe]).Play(258,258);
            int dealt=3000-clean.Rival.Hp[0],taken=3000-clean.Mine.Hp[0];
            var buff=Sim([boxer],[foe],missPunch);
            var punchOne=buff.Play(2026,258);
            var punchTwo=buff.Play(258,258);
            var three=buff.Play(258,258);
            check(taken>0 && dealt>0 && Math.Abs(3000-punchOne.Mine.Hp[0]-.7*taken)<=2 &&
                Math.Abs(punchOne.Mine.Hp[0]-punchTwo.Mine.Hp[0]-.7*taken)<=2 &&
                Math.Abs(punchOne.Rival.Hp[0]-punchTwo.Rival.Hp[0]-1.3*dealt)<=2 &&
                punchTwo.Mine.Hp[0]-three.Mine.Hp[0]==taken && punchTwo.Rival.Hp[0]-three.Rival.Hp[0]==dealt,
                "重拳落空仍有当回合和下回合威力增减伤，第三回合失效");
            var prior=new SimEvent(null,true,1,1,2026,true){Round=1};
            var restored=Sim([boxer],[foe],round:1,history:prior).Play(258,258);
            check(3000-restored.Mine.Hp[0]==punchOne.Mine.Hp[0]-punchTwo.Mine.Hp[0] &&
                3000-restored.Rival.Hp[0]==punchOne.Rival.Hp[0]-punchTwo.Rival.Hp[0],"重拳历史落空恢复剩余一回合");
            var leave=new SimEvent(prior,true,1,1,-2,false){Round=1};
            var returned=Sim([boxer,dummy],[foe],round:1,history:leave).Play(258,258);
            check(returned.Mine.Hp[0]==clean.Mine.Hp[0] && returned.Rival.Hp[0]==clean.Rival.Hp[0],
                "重拳增减伤离场失效");
            var fixedOnly=Sim([boxer],[boxer],new("固伤",[],MissRival:[1]),round:1,history:prior).Play(551,2026);
            check(fixedOnly.Mine.Hp[0]==2850,"重拳减伤不影响固伤");
        }
        {
            SimPet jiu=new(2731,100,[2355,1674,2357,2356],320,1000,Pp:[2,4,3,4]);
            int[] draws=new int[3];
            for(int i=0;i<20;i++)
            {
                var game=Sim([jiu],[dummy]);
                game.SkillRoll=i;
                var r=game.Play(2355,0);
                draws[(r.Mine.Hp[0]-400)/100]++;
            }
            check(draws.SequenceEqual([9,7,4]),"四翼守护按45/35/20划分20个等概率结果");
            var four=Sim([jiu],[dummy]);
            four.State.MyActive!.Stages[1]=-2;
            four.SkillRoll=9;
            var cast=four.Play(2355,0);
            check(cast.Mine.Hp[0]==500 && cast.Mine.Pp[0]==3 && cast.Mine.Stages[2]==1 &&
                cast.Mine.Stages[1]==0 && cast.Mine.Guards.Contains(4) && four.State.MyActive.ImmuneDebuff,
                "四翼守护净化、免负、首格回2并加魔攻");
            var next=four.Play(2356,0);
            check(next.Mine.Hp[0]==500 && next.Mine.Pp[0]==3 && next.Mine.Stages[2]==1 &&
                next.Mine.Guards.Contains(3),"四翼防控期间不重复抽取");
            check(four.Play(2355,0).Mine is {} refreshed && refreshed.Guards.Contains(4) &&
                refreshed.Stages[2]==2 && refreshed.Pp[0]==4,"重新施放刷新4回合并重抽一次");
            var enemy=dummy with {Skills=[512,258,551,247],Pp=[6,6,6,6]};
            foreach(int last in new[]{512,551,0})
            {
                var previous=last==0?null:new SimEvent(null,false,1,1,last,false){Round=1};
                var erase=Sim([jiu],[enemy],round:1,history:previous);
                erase.SkillRoll=0;
                var result=erase.Play(2355,247);
                check(result.Mine.Pp.SequenceEqual([1,5,4,5]) && result.Rival.Pp.SequenceEqual(
                    last==512?new[]{4,4,6,5}:last==551?new[]{6,6,4,3}:new[]{6,6,6,5}),
                    "四翼读取已用招式，按威力或变化删PP，无最近招不预读");
            }
            var wingBlock=Sim([jiu],[enemy]);
            wingBlock.SkillRoll=16;
            check(wingBlock.Play(2355,512).Mine.Hp[0]==600 && wingBlock.Play(2356,512).Mine.Hp[0]<600,
                "四翼仅当回合免疫威力伤害");
            var solid=Sim([jiu],[tiger]);
            solid.SkillRoll=16;
            check(solid.Play(2355,1448).Mine.Hp[0]<600,"四翼不挡固伤");
            var tease=Sim([jiu with{Pp=[3,4,1,4]}],[dummy],new("必中",[],MissMine:[1]));
            tease.SkillRoll=400*10;
            var start=tease.Play(2357,0);
            var pulse=tease.Play(2355,0);
            var lastPulse=tease.Play(2356,0);
            var end=tease.Play(2356,0);
            check(start.Field==13 && start.FieldLeft==6 && start.RivalLoss==70 && start.Mine.Stages[2]==1 &&
                pulse.FieldLeft==5 && pulse.RivalLoss==100 && pulse.Mine.Stages[2]==1 &&
                lastPulse.Actions.Count(x=>x.StartsWith("扣"))==2 && end.Actions.Count(x=>x.StartsWith("扣"))==1,
                "捉弄含首回合共三段，四翼回PP后动态重算空格和强化率");
            var dark=Sim([jiu,dummy],[dummy],field:8);
            check(dark.Play(2357,0).Field==5,"捉弄血月召唤失败时改暗黑城");
            dark.Play(-2,0);dark.Play(-1,0);
            check(dark.Play(2355,0).RivalLoss==30,"换下清除捉弄");
            var recovered=Sim([jiu],[dummy],round:2,history:new SimEvent(null,true,1,1,2357,false){Round=1});
            check(recovered.Play(2355,0).RivalLoss==30 && recovered.Play(2355,0).RivalLoss==30,
                "实战快照只续剩余一段，不重开天气或重放前两段");
            var jiuMiss=Sim([jiu],[dummy],new("未中",[],MissMine:[1,2]));
            check(jiuMiss.Play(2356,0).Rival.Stages[3]==0 && jiuMiss.Play(1674,0).Rival.ControlLeft==0,
                "啾来啾去、新月乱舞未中无效");
            var dance=Sim([jiu],[dummy],field:13);
            dance.State.RivalActive!.Stages[3]=4;
            check(dance.Play(1674,0).Rival is {} target && target.ControlLeft>0 && target.Stages[3]==0,
                "新月乱舞先恐惧清强");
        }
        {
            var aya=dummy with{Species=2744,Skills=[432,499,591,1140]};
            int hits=0;
            for(int i=0;i<20;i++)
            {
                var hammer=Sim([aya],[dummy]);
                hammer.SkillRoll=i;
                if(hammer.Play(591,0).RivalLoss>0)hits++;
            }
            int Hammer(byte level)
            {
                var sim=Sim([aya],[dummy]);
                sim.SkillRoll=0;
                sim.State.RivalActive!.Level=level;
                return sim.Play(591,0).RivalLoss;
            }
            check(hits==16 && Hammer(90)==Hammer(100) && Hammer(89)==Hammer(90)+30,
                "愤怒捶打80%命中，等级差严格超过10才追加30固伤");
            var def=Sim([aya],[dummy]);
            def.State.RivalActive!.Stages[1]=2;
            check(def.Play(499,0).RivalLoss>Sim([aya],[dummy]).Play(499,0).RivalLoss,
                "防御破除以物防等级提高物理威力");
            var snake=Sim([dummy with{Skills=[551,545,258,261]}],[dummy]);
            check(snake.Play(551,0).Mine.Stages[0]==1 && snake.Play(545,0).Mine is {} boosted &&
                boosted.Stages[1]==1 && boosted.Stages[3]==1,"狂暴毒毒加一级物攻，尾随术加一级双防");
            snake.Play(258,0);snake.Play(261,0);
            check(snake.State.RivalActive!.Buffs.Count==0,"剧毒尾与毒爆弹不额外抽中毒");
            check(Sim([dummy with{Skills=[468]}],[dummy with{Hp=1}]).Play(468,0).Rival.Hp[0]==1,
                "宽恕不会击杀目标");
            var winter=Sim([dummy with{Skills=[1343,1290]}],[dummy,dummy]);
            check(winter.Play(1343,-2).Rival.Stages[3]==-1 && winter.State.RivalSpirits[0].Stages[3]==-3,
                "夜幕降临场上先降二，全体再降一");
            check(winter.Play(1290,-1).Mine.Hp[0]==0,"绝情蛊命中后自损最大精力");
        }
        {
            SimPet argos=new(2544,100,[2022,2023,2024,1355],350,600,14,Panel:new(450,310,210,320));
            var shields=Sim([argos,dummy],[dummy]);
            var fresh=shields.Play(2022,0);
            check(fresh.Mine.Hp[0]==460 && fresh.Mine.Shield==150 && fresh.Field==6 && fresh.FieldLeft==6 &&
                fresh.Mine.Guards.Contains(4),"阿尔戈斯先按旧盾治疗，主动施放后再加盾");
            shields.State.MyActive!.Hp=100;
            check(shields.Play(2022,0).Mine.Hp[0]==310 && shields.Play(1355,0).Mine.Shield==300,
                "阿尔戈斯旧盾扣减治疗，血脉叠盾上限50%");
            shields.State.MyActive!.Hp=100;
            check(shields.Play(2022,0).Mine.Hp[0]==220,"拏云翻霄抬血保底20%");
            shields.Play(-2,0);
            check(shields.Play(-1,0).Mine.Shield==0,"换下失去血脉护盾");
            var noTalent=Sim([argos with{Talent=0}],[dummy]);
            check(noTalent.Play(2023,0).Mine is {Shield:0} blank && blank.Stages[0]==0,
                "未觉醒无盾，对面没有强化时不可白得物攻");
            var steal=Sim([argos],[dummy],new("先手必中",[],MissMine:[1]));
            steal.State.RivalActive!.Stages[2]=4;
            var stolen=steal.Play(2023,0);
            var plainHit=Sim([argos],[dummy]).Play(2023,0);
            check(stolen.Mine.Stages[2]==1 && stolen.Rival.Stages[2]==0 && stolen.RivalLoss==plainHit.RivalLoss &&
                stolen.RivalLoss>0,"秉甲按出招前项数计威力，四级魔攻只夺一项一级");
            var partial=Sim([argos],[dummy],new("后手miss",[],MissMine:[1]),mineFirst:false);
            partial.State.RivalActive!.Stages[2]=3;partial.State.RivalActive.Stages[4]=-2;
            partial.State.RivalActive.ImmuneDebuff=true;
            var resisted=partial.Play(2023,0);
            check(resisted.RivalLoss==0 && resisted.Rival.Stages[2]==3 && resisted.Rival.Stages[4]==0 &&
                resisted.Mine.Stages[4]==1 && resisted.Mine.Stages[0]==1,"秉甲后手未中仍转移负面，免负阻止清正时物攻补偿");
            var purge=Sim([argos with{Pp=[3,10,8,3]}],[dummy with{Skills=[512,500],Pp=[4,5]}],field:5);
            purge.State.MyActive!.Stages[2]=-1;
            purge.State.RivalActive!.Stages[1]=-1;
            var wingPurge=purge.Play(2024,500);
            check(wingPurge.Mine.Guards.Contains(2) && wingPurge.Mine.Pp[0]==4 && wingPurge.Rival.Pp[0]==2 &&
                wingPurge.Rival.Stages.All(x=>x==0),"覆翼按净化前负面群删2，清双向强化，环境下免疫且无承伤回其他PP");
        }
        {
            var big=dummy with{Hp=12000};
            SimPet white=new(3030,200,[1447,2910,1448,1648],320,700,41,Panel:new(500,320,210,320));
            var earth=dummy with{Species=3007,Panel=new(240,320,510,320)};
            var fight=Sim([white],[earth],field:6);
            fight.State.RivalActive!.ImmuneDebuff=true;
            var guard=fight.Play(2910,0);
            check(guard.Field==6 && guard.Mine.Hp[0]==620 && guard.Mine.Guards.Contains(5) &&
                guard.Rival.Stages[2]==-1,"斗转按基础优势攻击强降，首发不触发血脉改场");
            var earthLock=Sim([white],[earth]);
            earthLock.State.RivalActive!.StageLockTurns=2;
            check(earthLock.Play(2910,0).Rival.Stages[2]==0,"斗转不能穿锁强");
            var entering=Sim([dummy,white],[earth],field:6);
            check(entering.Play(-2,0).Field==6 && entering.Play(2910,0).Field==1,
                "非首发白虎首次主动施放改场");
            var critical=Sim([white,dummy with{Hp=20,MaxHp=1000}],[big]);
            critical.Play(2910,0);
            int h1=critical.Play(1447,0).RivalLoss;
            int h2=critical.Play(1447,0).RivalLoss;
            var third=critical.Play(1447,0);
            check(h2==h1*2 && Math.Abs(third.RivalLoss-4*h1)<=3 && third.Mine.Hp[1]==20+(third.RivalLoss-h2)/2,
                "第三次暴动必暴，斗转只回复最低血场下队友");
            var misses=Sim([white],[big],new("miss",[],MissMine:[1]));
            check(misses.Play(1447,0).RivalLoss==0,"暴动未命中不造成伤害");

            SimPet flight=new(2998,100,[2829,2830,2831,2828],323,676);
            SimPet[] full=[dummy with{Skills=[500]},dummy with{Species=2825,Hp=733},dummy with{Species=2542,Hp=696},
                dummy with{Species=2349,Hp=654},dummy with{Species=2544,Hp=585},dummy with{Species=2370,Hp=572}];
            check(Sim([flight],full).Play(2829,500).Mine.Hp[0]==321 &&
                Sim([flight],[full[0],full[3],full[5]]).Play(2829,500).Mine.Hp[0]==193,
                "倍道按场下存活个体取整，战报回221与93");
            check(Sim([flight],[big],field:6).Play(2828,0).Mine.Stages[0]==1 &&
                Sim([flight],[big],field:5).Play(2828,0).RivalLoss>Sim([flight],[big]).Play(2828,0).RivalLoss,
                "逆风反击天气先加攻，环境必暴");
            SimPet spi=new(2839,641,[2315,2314,2311,2317],296);
            var nature=Sim([spi],[big],new("续段miss",[],MissMine:[2]));
            int natureHit=nature.Play(2314,0).RivalLoss;
            check(natureHit>0 && nature.Play(2315,0).RivalLoss==natureHit && nature.Play(2315,0).RivalLoss>natureHit,
                "自然感应带出未命中不占段");
            var last=nature.Play(2315,0);
            check(nature.Play(2315,0).RivalLoss==last.RivalLoss && last.Mine.Pp[1]==catalog.Skill(2314)!.PpMax-1,
                "自然感应命中三次停止且续段不耗PP");
            var noStart=Sim([spi],[big],new("首段miss",[],MissMine:[1]));
            check(noStart.Play(2314,0).RivalLoss==0 && noStart.Play(2315,0).RivalLoss==0,"首段未中不能带出");
            var natureRecast=Sim([spi],[big],new("重放落空",[],MissMine:[2]));
            int opening=natureRecast.Play(2314,0).RivalLoss;
            check(opening>0 && natureRecast.Play(2314,0).RivalLoss==opening && natureRecast.Play(2315,0).RivalLoss==opening,
                "主动重放自然感应未中，旧连段消失且新连段没有启动");
            var refreshed=Sim([spi],[big]);
            foreach(int skill in new[]{2314,2314,2315,2315,2315})
            {
                int round=(int)refreshed.State.Round+1;
                check(refreshed.Play(skill,0).RivalLoss==Math.Min(4,round)*opening,
                    $"自然感应重放只算一次首段，之后两回合各带出一段 R{round}");
            }
            check(Sim([spi],[big],boss:true).Play(2314,0).RivalLoss>
                Sim([spi],[big with{Skills=[512],Pp=[0]}]).Play(2314,0).RivalLoss,"自然感应Boss按四个空槽");

            SimPet angel=new(2399,250,[1812,1813,1814,1330],300,700);
            var masks=new HashSet<int>();
            for(int roll=0;roll<16;roll++)
            {
                var chance=Sim([angel],[big],new("不屈",[],MineDraws:[0]));
                chance.RefundCase=roll;
                var first=chance.Play(1330,0).Mine;
                masks.Add(first.Stages[2]+2*first.Stages[3]+(first.Hp[0]==390?4:0));
                check(first.Shield==245 && first.Guards.Contains(2),"不屈首段刷新35%护盾及两回合免疫");
            }
            check(masks.SetEquals([1,2,3,4,5,6,7]),"不屈三种随机收益的七个非空组合");
            var current=BattleLab.Load(new([],[angel],[big]),catalog);
            current.Round=1;
            current.SimHistory=new SimEvent(null,true,1,1,1330,false){Round=1};
            var actor=current.MyActive!;
            actor.GetOrCreateGuard(1330).SetDuration(2);
            actor.Shield=38;actor.Hp=262;actor.Stages[2]=0;actor.Stages[3]=1;
            var resume=new BattleSimulation(catalog,current,new("按实况校准",[]));
            check(resume.State.MyActive!.Shield==38 && resume.State.MyActive.Hp==262 &&
                resume.State.MyActive.Stages[2]==0 && resume.State.MyActive.Stages[3]==1,"不屈实况恢复禁止重复结算增益");
            var refresh=resume.Play(1812,0);
            check(refresh.Mine.Shield==245 && refresh.Mine.Hp[0]==262 && refresh.Mine.Stages[2]==0 &&
                refresh.Mine.Stages[3]==1 && actor.Shield==38,"不屈第二回合只刷新盾，模拟不修改微端原始快照");
            actor.GetOrCreateGuard(1330).SetDuration(1);
            var expired=new BattleSimulation(catalog,current,new("校准余一",[]));
            check(expired.Play(1812,0).Mine.Shield==38,"不屈已更新余量后不能再多刷一面盾");
        }
        var frenzy=Sim([tiger],[dummy],new("狂乱下限",[],Roll:0));
        check(frenzy.PartialMoves.Length==0 && frenzy.LegalActions(true).Length==4,"元夕白鄂实战四槽均可完整搜索");
        var f0=frenzy.Play(1448,0);
        var frenzyRange=FixedDamageForecast.Estimate(frenzy.State,catalog,frenzy.State.MyActive!,
            frenzy.State.RivalActive!,catalog.Skill(1448)!,default,true);
        check(frenzyRange.Total.Min==110 && frenzyRange.Total.Max==125 && !frenzyRange.MissingDamage,
            "狂乱预测仅计当前一段，使用与搜索一致的物攻和浮动区间");
        var f1=frenzy.Play(1732,0);
        var f2=frenzy.Play(1732,0);
        var f3=frenzy.Play(1732,0);
        check(f0.RivalLoss==110 && f1.RivalLoss==320 && f2.RivalLoss==630 && f3.RivalLoss==630 &&
            f3.Mine.Pp[1]==4 && f3.Mine.Stages[0]==6 && f3.Mine.Guards.Contains(6) && f3.Field==8,
            "狂乱三段按当次物攻结算，白羽虎啸先强化再续段，续段不耗PP");
        var recast=Sim([tiger],[dummy],new("狂乱上限",[],Roll:1),round:21,
            history:new SimEvent(new SimEvent(null,true,1,1,1448,false){Round=20},true,1,1,1732,false){Round=21});
        recast.State.MyActive!.Stages[0]=2;
        check(recast.Play(1732,0).RivalLoss==325 && recast.Play(1732,0).RivalLoss==325,
            "从上一回合记录恢复狂乱末段，换入和重新决策不会重开三段");
        var armor=Sim([tiger with {Hp=300,MaxHp=655},dummy with {Hp=401},dummy with {Hp=401}],[dummy]);
        var plated=armor.Play(1734,0);
        check(plated.Mine.Hp.SequenceEqual([655,1,401]) && plated.Mine.Shield==600,
            "金铠按精力最高、同血靠左吸至1，护盾基于实际吸取量而非有效回复");
        var armorCopy=armor.Fork();
        var blockedClear=armor.Fork();
        blockedClear.State.RivalActive!.Stages[1]=4;
        blockedClear.State.RivalActive.ImmuneDebuff=true;
        check(blockedClear.Play(1733,0).Rival.Stages[1]==4,"金铠战伐清强不能穿透免疫负面");
        var reloaded=Sim([tiger with {Shield=100}],[dummy],round:4,
            history:new SimEvent(null,true,1,1,1734,false){Round=4});
        var lastPlate=reloaded.Play(1732,0);
        check(lastPlate.Mine.Shield==0 && lastPlate.Rival.Stages[1]==-1 &&
            reloaded.Play(1732,0).Rival.Stages[1]==-1,"实时恢复金铠剩余一回合，不重复扣场下精力或延时");
        var weatherBlock=Sim([tiger],[dummy],field:13);
        var protectedInMoon=weatherBlock.Play(1732,0);
        check(protectedInMoon.Field==13 && protectedInMoon.Mine.Stages[0]==2 && protectedInMoon.Mine.Guards.Contains(6),
            "血月挡瘴气，白羽虎啸防控和物攻仍正常生效");
        var roar=armor.Play(1732,0);
        check(roar.Rival.Stages[1]==-1 && roar.Mine.Shield==0 && armor.State.MyActive!.ImmuneDebuff,
            "金铠下一回合仍能触发虎啸降防，期满撤盾");
        armorCopy.State.RivalActive!.Stages[1]=4;
        var cleared=armorCopy.Play(1733,0);
        var withoutStage=Sim([tiger],[dummy]).Play(1733,0);
        check(cleared.Rival.Stages[1]==0 && cleared.RivalLoss==withoutStage.RivalLoss &&
            armorCopy.State.RivalActive.Buffs.Exists(b=>b.Id==6),"战伐在威力前清正强，能中剧毒不走免疫分支");
        var immune=Sim([tiger],[tiger with {Hp=2500},dummy]);
        immune.State.MyActive!.Stages[0]=2;
        var drained=immune.Play(1733,1732);
        check(drained.Rival.Pp.SequenceEqual([8,3,4,1]) && drained.Rival.Hp[1]==2875 &&
            !immune.State.RivalActive!.Buffs.Exists(b=>b.Id==6),"免剧毒时战伐群删2并按基础物攻及正强化波及");
        var punch=dummy with {Skills=[456]};
        var retaliation=Sim([tiger,dummy with {Hp=501}],[punch]);
        var burned=retaliation.Play(1734,456);
        check(burned.Mine.Shield>0 && burned.Mine.Shield<750 && retaliation.State.RivalActive!.Buffs.Exists(b=>b.Id==3),
            "金铠受主动威力伤害，盾吸收仍触发烧伤");
        var mirrored=Sim([tiger with {Pp=[4,2,5,1]},dummy with {Hp=501}],[punch]);
        mirrored.State.RivalActive!.FieldStatusKnown=true;
        mirrored.State.RivalActive.ImmuneStatus=32768;
        int punchPp=mirrored.State.RivalActive.KnownPpAt(0)!.Value;
        var refund=mirrored.Play(1734,456);
        check(refund.Mine.Pp.SequenceEqual([5,3,4,2]) && refund.Rival.Pp[0]==punchPp-2,
            "烧伤被免疫，金铠删对方全体1PP，仅回自身其他槽");
        var tank=train with {Hp=1800,MaxHp=2400};
        foreach(bool first in new[]{true,false})
        {
            var duel=Sim([tank],[tank],new("独妙验序",[],MineDraws:[3,0,0],RivalDraws:[3,0,0],
                MineDrops:[112],RivalDrops:[112]),round:1,mineFirst:first);
            var exchange=duel.Play(3008,3008);
            var fast=first?exchange.Mine:exchange.Rival;
            var lateBranch=first?exchange.Rival:exchange.Mine;
            check(fast.Stages[1]==0 && lateBranch.Stages[1]==1,"仅后手承伤独妙增加物防");
            var poisoned=duel.Play(3817,3817);
            int low=(first?poisoned.Mine:poisoned.Rival).Hp[0];
            check(low<fast.Hp[0] && (first?poisoned.Rival:poisoned.Mine).Hp[0]>lateBranch.Hp[0],
                "先手独妙不挂毒奶，后手承伤独妙只转化对方下轮回复");
            var expired=duel.Play(3817,3817);
            check((first?expired.Mine:expired.Rival).Hp[0]>low,"毒奶只持续一个自然回合");
        }
        var absorbed=Sim([tank with {Shield=2000}],[tank],round:1,mineFirst:false);
        var block=absorbed.Play(3008,3008);
        check(block.Mine.Stages[1]==0 && absorbed.Play(3817,3817).Rival.Hp[0]>block.Rival.Hp[0],
            "独妙后手但先手伤害全被盾吸收，不挂毒奶");
        var dry=Sim([tank],[tank],round:1,mineFirst:false);
        var opened=dry.Play(3008,3817);
        check(opened.Mine.Stages[1]==0 && dry.Play(3817,3817).Rival.Hp[0]>opened.Rival.Hp[0],
            "对手先开防控未造成伤害，独妙不能挂毒奶");
        var before=ExperienceBoard.Capture(dry.State);
        var active=new ExperienceAction("Mine",1,"Skill",1,3008,TookPriorDamage:true);
        var other=new ExperienceAction("Rival",1,"Skill",1,3818);
        SimEvent? Counter(params ExperienceAction[] actions)=>BattleSimulation.RecordedEvents([new(1,before,actions,before)]);
        check(Counter(active,other)?.Previous is {CounterAfterDamage:false} &&
            Counter(other,active) is {CounterAfterDamage:true,CounterUncertain:false} &&
            Counter(other,active with {TookPriorDamage=false}) is {CounterAfterDamage:false},
            "回放独妙必须后手且有实伤，缺失的逐段伤害与确认无伤分开处理");
        var stock=Sim([tank,plain],[tank]).State;
        var saved=new VeilOpening(stock);
        byte? original=stock.MyActive!.KnownPpAt(0);
        stock.MyActive.SetKnownPp(0,0);
        stock.MyActive.Stages[1]=4;
        check(original>0 && saved.Pp(true,stock.MyActive,0)==original && saved.Mine?.Stages[1]==0 &&
            saved.Pp(true,stock.MySpirits[1],0)==stock.MySpirits[1].KnownPpAt(0),
            "微端结算快照保留前后排原始PP与前台强化，不受当前帧回写影响");
        var branchReply=new AttackResInfo {SkillType=1,OffenseId=1,OffenseIndex=1,SkillId=3008};
        var attack=new AttackResInfo {SkillType=1,OffenseId=2,OffenseIndex=1,SkillId=3818,IsShaut=true};
        attack.AttackAffects.Add(new AttackAffect {Id=1,Index=1,HpVar=new(1,-50,700)});
        attack.AttackAffects.Add(new AttackAffect {Id=1,Index=1,HpVar=new(1,-30,670)});
        check(DuelReading.TookDamage([attack],branchReply,2) && !DuelReading.TookDamage([],branchReply,2) &&
            !DuelReading.TookDamage([attack],branchReply,1),"微端按出手前对手造成的实际扣血认定，暴击和多段都算");
        attack.IsMiss=true;
        check(!DuelReading.TookDamage([attack],branchReply,2),"未命中的先手技能不能触发后手毒奶");
        var guardState=Sim([tank],[tank]).State;
        var entry=new VeilOpening(guardState);
        var guardCast=new AttackResInfo{SkillType=1,OffenseId=1,OffenseIndex=1,SkillId=3817};
        var pierce=new AttackResInfo{SkillType=1,OffenseId=2,OffenseIndex=1,DefenseId=1,DefenseIndex=1,SkillId=3819};
        pierce.AttackAffects.Add(new AttackAffect{Id=1,Index=1,HpVar=new(1,-66,1200)});
        check(GuardImpact.Live(entry,false,pierce,[guardCast,pierce],1) is {Damage:66} &&
            GuardImpact.Live(entry,false,pierce,[pierce,guardCast],0)==null,
            "先防控后骸灵才读取压伤，不能读取后续出招");
        pierce.IsShaut=true;
        check(GuardImpact.Live(entry,false,pierce,[guardCast,pierce],1)==null,
            "随机暴击不得用作标记压伤证据");
        SimEvent used=new(null,true,1,1,3278,false){Round=2};
        check(Sim([leo],[healthy],round:2,mineFirst:true,history:used).Play(3279,247).Mine.Pp is [4,8,8,10],
            "锁敌奇数先手回自身");
        check(Sim([leo],[healthy],round:2,mineFirst:false,history:used).Play(3279,247).Mine.Pp is [4,8,9,9],
            "锁敌奇数后手回上回合主动技能");
        check(Sim([leo],[healthy],round:4,mineFirst:false,history:used).Play(3279,247).Mine.Pp is [4,8,8,9],
            "锁敌上轮停动不能找更早一招");
        foreach(bool first in new[]{false,true})
            check(Sim([leo],[healthy],round:1,mineFirst:first).Play(3279,247).Mine.Pp is [5,9,9,9],
                "锁敌偶数其他技能各回1");
        var spent=leo with {Pp=[0,0,0,0]};
        var half=leo with {Hp=340};
        var lockSim=Sim([half,spent,spent,rose],[healthy,plain]);
        var lockTurn=lockSim.Play(3279,247);
        check(lockTurn.Mine.Hp is [340,0,0,250] && lockSim.State.Claws is {BlocksHealing:true}
            && lockSim.State.Claws.Protects(true),"半血锁敌一次清空所有枯竭队友");
        var lockCopy=lockSim.Fork();
        lockCopy.Play(-4,247);
        check(lockCopy.State.Claws.BlocksHealing && !lockCopy.State.Claws.Protects(true)
            && lockCopy.Play(1763,247).Mine.Hp[3]==250,"施法者离场只消除减50，接替者仍禁疗");
        lockCopy.Play(1763,-2);
        check(!lockCopy.State.Claws.BlocksHealing && lockCopy.Play(1763,247).Mine.Hp[3]>250,
            "目标离场解除双方禁疗");
        var boss=Sim([half,spent],[healthy],boss:true);
        boss.Play(3279,247);
        check(!boss.State.Claws.BlocksHealing && boss.State.Claws.Protects(true),"Boss免禁疗");
        var noCost=Sim([half,rose],[healthy]);
        noCost.Play(3279,247);
        check(noCost.State.Claws==default,"队友有PP不触发锁敌濒死效果");
        var shield=Sim([half,spent,spent],[healthy with {Hp=200,MaxHp=3000,Shield=1500}]);
        check(shield.Play(3279,247).Mine is {Hp:[200,0,0],Shield:140} && !shield.State.Claws.Protects(true),
            "锁敌高血分支按一次血差扣血立盾，不再加减50");
        var cap=Sim([spent],[leo]);
        check(FixedDamageForecast.ClawReduction(cap.State.RivalActive!,cap.State.MyActive!,catalog)==100,
            "孤爪减伤上限100");
        var fragile=leo with {Hp=100,MaxHp=1000};
        var wounded=plain with {Hp=100,MaxHp=700};
        var triple=Sim([fragile,wounded],[healthy,wounded],field:11);
        var landed=triple.Play(3278,247);
        check(landed.Mine.Hp is [350,200] && landed.Rival.Hp[1]==1 && landed.Rival.ControlLeft>0 &&
            landed.Rival.Pp[0]==catalog.Skill(247)!.PpMax-2 && landed.Rival.Pp[1]==catalog.Skill(19)!.PpMax-1,
            "三重命中环境给自己和后排回血、波及、恐惧群删，所选槽另扣基础PP");
        check(Sim([fragile,wounded],[healthy,wounded],field:8).Play(3278,247).Mine.Hp is [350,150],
            "瘴气下按每个受疗者的属性判断减疗，恶豹不减，伯爵减半");
        var miss=Sim([fragile,wounded],[healthy,wounded],new("未中",[],MissMine:[1]),8).Play(3278,247);
        check(miss.Mine.Hp is [100,100] && miss.Rival.Hp is [3000,100] && miss.Rival.ControlLeft==0 &&
            miss.Rival.Pp[1]==catalog.Skill(19)!.PpMax,"三重未中无任何招式效果");
        var poison=Sim([suo with {Hp=1}],[healthy]);
        poison.State.MyActive!.GetOrCreateGuard(3069).SetDuration(4);
        poison.State.MyActive.Buffs.Add(new BuffInfo(3,1,0));
        poison.State.MyActive.Buffs.Add(new BuffInfo(10,1,0));
        poison.State.MyActive.SetKnownPp(0,0);
        poison.State.MyActive.SetKnownPp(1,0);
        poison.State.MyActive.SetKnownPp(2,0);
        poison.State.MyActive.SetKnownPp(3,0);
        check(poison.Play(0,247).Mine.Hp[0]==1,"瘴雾持续时烧伤诅咒不能造成阵亡");
        var weather=Sim([fragile],[healthy],field:1,mineFirst:false).Play(3278,247);
        check(weather.Rival.Pp[0]==catalog.Skill(247)!.PpMax-3 && weather.Mine.Hp[0]==250,"三重天气额外删最新技能");
        var mist=Sim([suo],[rose]);
        mist.State.MyActive!.Stages[2]=-1;
        var t1=mist.Play(3069,1762);
        check(t1.Field==8 && t1.Mine.Hp[0]==675 && t1.Mine.Stages[2]==-1 &&
            !mist.State.MyActive.ImmuneDebuff && mist.State.MyActive.Buffs.Any(b=>b.Id==3),"瘴雾接迷惑转烧伤，保留负面");
        mist.Play(3069,1761);
        check(mist.State.MyActive.Buffs.Any(b=>b.Id==10) && !BindRules.Active(mist.State.MyActive),
            "续瘴雾保留烧伤，束缚触发诅咒");
        var green=mist.Play(3070,1762);
        check(green.Field==16 && green.Mine.Stages[2]<=-2 && mist.State.MyActive.Buffs.Count==0 &&
            !FixedDamageForecast.Protected(mist.State.MyActive,3069),"萌生枝仅清异常，接控降魔攻，防控互斥");
        check(SuoRules.BranchReduction(mist.State.MyActive,catalog)==80,"萌生枝负面按等级加非草技能封顶");
        var reserveFlower=healthy with {Hp=100,MaxHp=1000};
        var forcedFlower=Sim([suo,reserveFlower],[healthy],new("琪花必中",[],MissMine:[1]));
        forcedFlower.State.MyActive!.Stages[2]=-3;
        var bloom=forcedFlower.Play(3071,247);
        check(bloom.Field==16 && bloom.RivalLoss>0 && bloom.Mine.Hp[1]==145 &&
            bloom.Mine.Pp[0]==5 && bloom.Mine.Stages[2]==0 && bloom.Rival.Pp[1]==catalog.Skill(19)!.PpMax-2,
            "琪花必中，伤害、按负面群删、群疗、净化、回其他PP");
        var dodger=new SimPet(2941,3000,[2636],402,Panel:new(200,320,200,320));
        var protectedFlower=Sim([suo with {Hp=1000}],[dodger]);
        protectedFlower.State.MyActive!.GetOrCreateGuard(3070).SetDuration(4);
        var landedFlower=protectedFlower.Play(3071,2636);
        check(landedFlower.Actions.Contains("必中穿闪") && landedFlower.RivalLoss>0,"琪花穿双龙闪避");
        var meteor=Sim([dummy with {Skills=[456]}],[dodger],new("流星群",[],MissMine:[1]));
        meteor.State.MyActive!.FieldStatusKnown=true;
        meteor.State.MyActive.ImmuneStatus=128;
        var meteorHit=meteor.Play(456,2636);
        check(meteorHit.Actions.Contains("必中穿闪") && meteorHit.RivalLoss>0 && meteorHit.Mine.Stages[2]==-2,
            "流星群穿闪并降自身魔攻");
        var bladeUser=new SimPet(3366,1200,[3819,3817,3818,3008],300,Talent:120);
        foreach(int shieldMove in new[]{3069,3070})
        {
            var reaction=Sim([suo],[bladeUser]);
            var response=reaction.Play(shieldMove,3819);
            check(response.Mine.ControlLeft==0 && (shieldMove==3069 ?
                reaction.State.MyActive!.Buffs.Any(x=>x.Id==3):response.Mine.Stages[2]==-1),
                $"娑儿 {shieldMove} 接骸灵恐惧后仍触发受控反应");
        }
        foreach(ushort hp in new ushort[]{500,501})
        {
            var edge=Sim([suo with {Hp=hp,Shield=40}],[dummy with {Skills=[551]},dummy]);
            edge.State.MyActive!.Stages[2]=6;
            var vine=edge.Play(3072,551);
            check(vine.Mine.Shield==(hp==500?120:40) && vine.Rival.Hp[1]==2955,
                $"毒草灵苗 {hp}/1000 旧盾刷新，波及不吃强化");
        }
        var sap=Sim([suo],[healthy,healthy],round:2,history:new(null,false,1,1,19,false){Round=2});
        sap.State.MyActive!.Stages[2]=-3;
        sap.State.RivalActive!.Stages[0]=6;
        var cleanse=sap.Fork();
        cleanse.State.MyActive!.Buffs.Add(new BuffInfo(3,1,0));
        cleanse.State.RivalActive!.ImmuneDebuff=true;
        var locked=cleanse.Fork();
        locked.State.RivalActive!.StageLockTurns=1;
        var fail=Sim([suo],[healthy,healthy],new("毒草未中",[],MissMine:[1]));
        fail.State.MyActive!.Buffs.Add(new BuffInfo(3,1,0));
        var missed=fail.Play(3072,247);
        check(missed.Mine.Shield==0 && missed.RivalLoss==0 && fail.State.MyActive.Buffs.Count==1 &&
            missed.Mine.Pp[0]==4 && !BindRules.Active(fail.State.RivalActive!),"毒草未中不清异常不回PP不挂盾");
        var negativeOnly=sap.Play(3072,247);
        var purged=cleanse.Play(3072,247);
        check(negativeOnly.Rival.Stages[0]==6 && negativeOnly.Mine.Stages[2]==0 &&
            purged.Rival.Stages[0]==0 && locked.Play(3072,247).Rival.Stages[0]==6,"毒草仅净化异常触发强清，穿免负不穿锁强");
        check(purged.Mine.Shield==120 && purged.Rival.Hp[1]==2955 && purged.Mine.Pp is [5,5,9,8] &&
            purged.Rival.Pp[1]==catalog.Skill(19)!.PpMax-2 && BindRules.Active(cleanse.State.RivalActive!),
            "毒草盾、裸魔攻波及、只回其他毒系、删上轮与束缚");
        check(negativeOnly.Rival.Hp[0]==purged.Rival.Hp[0] && SuoRules.VineStage(sap.State.RivalActive!)==3,
            "毒草借清强前的最高强化且封顶三级");
        var reflect=Sim([rose with {Hp=10,MaxHp=3000}],[leo with {Hp=3000,MaxHp=3000}]).Play(1763,3279);
        check(reflect.Actions.Count(x=>x.StartsWith("转疗或反弹"))==4 && reflect.RivalLoss>0 && reflect.Mine.Hp[0]>910,
            "娑罗对四段锁敌逐段转疗反伤");
        check(BattleDamageCalculator.WeakenPower(100*2,60)==120 && BattleDamageCalculator.WeakenPower(100*2,34)==68,
            "先暴击再乘虚弱，无力与幻魅分别计算");
        var duration=new SimEvent(null,false,1,1,1438,false){Round=1};
        duration=new(duration,false,1,1,-2,false){Round=2};
        for(uint n=3;n<=6;n++) duration=new(duration,false,2,1,247,false){Round=n};
        var weakLive=Sim([leo],[plain,rose],round:6,history:duration);
        check(SimEvent.PowerPercent(weakLive.State,true,weakLive.State.MyActive!)==60 &&
            BattleForecast.Build(weakLive.State,catalog).Outgoing.Contains("虚弱后威力剩60%"),
            "天机与模拟一致，施法者离场后保留原目标的威力虚弱");
        var seal=Sim([rose with {Hp=10,MaxHp=2000}],[plain with {Hp=5}]);
        seal.State.RivalActive!.Buffs.Add(new BuffInfo(13,1,0));
        check(new BattleSimulation(catalog,seal.State,new("斩杀",[])).Play(1761,247).Mine.Hp[0]==1009,"斩杀999回999");
        foreach(int marks in new[]{0,1,2,3})
        {
            var duel=Sim([train],[healthy],new("标记",[],MissMine:[1],MineDraws:[0]),mineFirst:false);
            var p=duel.State.MyActive!;
            if((marks&1)!=0) p.TalentDisplayMarks["veil_fog"]=new("veil_fog","雾灵",null,true,"雾灵");
            if((marks&2)!=0) p.TalentDisplayMarks["veil_blade"]=new("veil_blade","仗剑",null,true,"仗剑");
            int priority=VeilRules.Priority(p,catalog.Skill(3818)!,true,0);
            var turn=duel.Play(3818,247);
            check(priority==((marks&2)!=0?7:8) && (turn.RivalLoss>0)==((marks&2)!=0)
                && VeilRules.Marks(p)==(marks==3?1:marks) &&
                turn.Rival.Pp[1]==catalog.Skill(19)!.PpMax-(marks==3?1:0),$"标记{marks}烙轨命中、先手、群删和清剑");
        }
        var resumed=Sim([leo,plain],[plain,rose],history:new(null,true,1,1,3279,false,claw:ClawTrigger.Ward));
        check(resumed.State.Claws.BlocksHealing && resumed.State.Claws.Protects(true) &&
            !new SimEvent(resumed.State.SimHistory,false,1,1,-2,false).Claws.BlocksHealing,
            "实战历史恢复锁敌禁疗和威力减伤，目标离场同时结束");
        var br=Sim([train with {Hp=100,MaxHp=1000}],[healthy],mineFirst:true,boss:true);
        check(br.Play(3008,247).Mine.Hp[0]==300,"独妙对Boss补差至多200");
        var hurt=Sim([train with {Hp=200,MaxHp=1500}],[healthy],mineFirst:false);
        var hit=hurt.Play(3008,19);
        check(hit.Mine.Stages[1]==1 && hit.Mine.Hp[0]==1500 && hit.Actions.Any(x=>x.Contains("固伤120")),
            "独妙后手承伤加物防，补差按当前血，固伤封顶120");
        var doubleGuard=Sim([train with {Hp=100,MaxHp=2000}],[healthy],
            new("两次防控",[],MineDraws:[0,1]));
        var firstGuard=doubleGuard.Play(3817,247);
        var secondGuard=doubleGuard.Play(3817,247);
        check(firstGuard.Mine.Hp[0]==446 && secondGuard.Mine.Hp[0]==firstGuard.Mine.Hp[0]+379+101 &&
            VeilRules.Marks(doubleGuard.State.MyActive!)==3,"囚界按在场次数、被动增疗和新仗剑计算");
        check(VeilRules.GuardDraws(2,105,362,true)==(VeilRules.Blade,VeilRules.Blade) &&
            VeilRules.GuardDraws(5,105,462,true)==(VeilRules.Blade,VeilRules.Fog) &&
            VeilRules.GuardDraws(5,110,568,false)==(VeilRules.Blade,0),"囚界反推同轮双方标记并兼容逐层取整");
        check(VeilRules.MergeDraws(default,(2,1))==(1,2) &&
            VeilRules.MergeDraws((1,2),(2,1))==(1,2) &&
            VeilRules.MergeDraws((1,2),(2,2))==(0,2) &&
            VeilRules.GuardDraws(1,1,2,true)==(0,0),"双方回血交叉核对，矛盾和多解保持未知");
        check(VeilRules.GuardDraws(1,105,301,false)==(VeilRules.Blade,0) &&
            VeilRules.GuardDraws(1,105,262,false)==(VeilRules.Fog,0) &&
            VeilRules.GuardDraws(1,105,256,true)==(VeilRules.Blade,VeilRules.Fog) &&
            VeilRules.GuardDraws(1,105,223,true)==(VeilRules.Fog,VeilRules.Fog) &&
            VeilRules.GuardDraws(1,105,223,false)==(0,0) && VeilRules.GuardDraws(1,105,80,true)==(0,0),
            "囚界回复量区分单独和双方触发，不用不匹配的数值定标");
        var veilTrial=Sim([train with {Hp=100,MaxHp=2000}],[healthy],
            new("仗剑不跨回合",[],MineDraws:[1,0]));
        var bladeStart=veilTrial.Play(3817,247);
        var bladeNext=veilTrial.Play(3818,247);
        check(bladeStart.Mine.Hp[0]==100+301+96 && bladeNext.Mine.Hp[0]==bladeStart.Mine.Hp[0]+126+84,
            $"仗剑当回合增疗，机械招仅保留每标5%增疗 {bladeNext}");
        var dualDraw=Sim([train with {Hp=100,MaxHp=2000}],[train with {Hp=100,MaxHp=2000}],
            new("同轮乘算",[],MineDraws:[1],RivalDraws:[0])).Play(3817,3817);
        check(dualDraw.Mine.Hp[0]==100+256+82 && dualDraw.Rival.Hp[0]==100+262+84,
            $"雾灵和仗剑在同一自然回合相乘 {dualDraw}");
        var fogDamage=Sim([train],[plain with {Skills=[1442],Hp=940,MaxHp=1000}],
            new("雾灵削弱固伤",[],MineDraws:[0])).Play(3817,1442);
        check(fogDamage.Mine.Hp[0]==train.Hp-76,$"雾灵先将100固伤降到85，再结算囚界减伤 {fogDamage}");
        var guardRepeat=Sim([train,plain],[healthy],new("在场计次",[],MineDraws:[1,0,0,1]));
        guardRepeat.Play(3817,247);
        guardRepeat.Play(-2,247);
        var off=guardRepeat.State.MySpirits[0];
        check(VeilRules.Marks(off)==0 && !FixedDamageForecast.Protected(off,3817),"恶灵离场清空双标和囚界");
        guardRepeat.Play(-1,247);
        off.Hp=10;
        check(guardRepeat.Play(3817,247).Mine.Hp[0]==10+301+96,"重新上场按第一次囚界治疗");
        var halfHeal=Sim([leo],[train with {Hp=500,MaxHp=2000}],new("后手减疗",[],RivalDraws:[0]),
            mineFirst:true).Play(3276,3817);
        int beforeHeal=500-int.Parse(halfHeal.Actions.First(x=>x.StartsWith("扣"))[1..]);
        check(halfHeal.Rival.Hp[0]==beforeHeal+131+42,"孤爪先手减疗同时作用于后手囚界与血月");
        var firstRoll=new SimEvent(null,true,1,1,3817,false){Round=1};
        var nextRoll=new SimEvent(firstRoll,true,1,1,3819,false){Round=2};
        var live=Sim([train],[healthy]).State;
        live.Round=3;
        live.MyActive!.HealingRate=110;
        live.MyActive.TalentDisplayMarks["veil_fog"]=new("veil_fog","雾灵",null,true,"雾灵");
        live.SimHistory=firstRoll;
        check(VeilEvidence.Read(live,catalog,true)==new VeilEvidence(1,2),"单次随机无法获得双标，保留单标分歧");
        live.SimHistory=nextRoll;
        var calibrated=new BattleSimulation(catalog,live,new("在场双标",[]));
        var alternative=calibrated.Fork();
        alternative.RefundCase=16;
        check(VeilRules.Marks(live.MyActive)==1 && VeilRules.Marks(calibrated.State.MyActive!)==3 &&
            calibrated.Play(3818,247).RivalLoss>alternative.Play(3818,247).RivalLoss &&
            calibrated.RefundMask==19,"两次获得标记与增疗互证，同时保留原图标分支，不改实况");
        var reply=new SimEvent(nextRoll,false,1,1,247,false){Round=3};
        live.SimHistory=new(reply,true,1,1,3818,false){Round=3,Critical=true,GroupDrain=true};
        check(VeilEvidence.Read(live,catalog,true)==new VeilEvidence(1,0),"确认群删后只留雾灵，旧增疗不补回仗剑");
        live.SimHistory=new(reply,true,1,1,3818,false){Round=3,Critical=true,GroupDrain=false};
        check(VeilEvidence.Read(live,catalog,true)==new VeilEvidence(2,1),"后手暴击且未群删，优先仗剑并保留显示分支");
        live.SimHistory=new(live.SimHistory,true,1,1,-2,false){Round=3};
        live.MyActive.TalentDisplayMarks.Clear();
        check(VeilEvidence.Read(live,catalog,true)==default,"换下后历史证据失效");
        var afterTie=Sim([train],[healthy],round:1);
        afterTie.State.SimHistory=new(new(null,false,1,1,1761,false){Round=1},true,1,1,3819,false)
            {Round=1,Reading=DuelReading.Capture(afterTie.State)};
        check(VeilEvidence.Read(afterTie.State,catalog,true)==new VeilEvidence(2,0),
            "无速度干扰时骸灵晚于十速排除加速雾灵");
        var exhausted=train with {Pp=[1,0,5,5]};
        var twice=Sim([exhausted,plain],[healthy,plain],new("两次上限",[],ExpelChoice:0));
        for(int activation=1;activation<=2;activation++)
        {
            var kicked=twice.Play(3817,247);
            check(kicked.Mine.Active==2 && kicked.Rival.Active==2 && kicked.Actions.Count(s=>s.Contains("驱逐换"))==2,
                $"第{activation}次双踢");
            twice.Play(-1,-1);
            check(twice.VeilNote().Contains($"已用{activation}/2"),"离场重上不重置次数");
            twice.State.MyActive!.SetKnownPp(0,1);
            twice.State.MyActive.SetKnownPp(1,0);
        }
        check(twice.Fork().Play(3817,247) is {Mine.Active:1,Rival.Active:1,Mine.Pp:[0,0,_,_]},
            "第三次两空不回全PP，不再踢任一方");
        var one=new SimEvent(null,true,1,1,3817,false){Round=1,VeilRefill=true};
        var otherCast=new SimEvent(one,false,1,1,247,false){Round=1};
        var firstSwap=new SimEvent(otherCast,false,1,1,-2,false){Round=1,ForcedExit=true};
        var doubleSwap=new SimEvent(firstSwap,true,1,2,-2,false){Round=1,ForcedExit=true};
        var back=new SimEvent(doubleSwap,true,2,2,-1,false){Round=2};
        var two=new SimEvent(back,true,1,2,3817,false){Round=3};
        var slow=new SimEvent(two,false,2,1,247,false){Round=3};
        var secondSwap=new SimEvent(slow,false,2,1,-1,false){Round=3,ForcedExit=true};
        var replay=Sim([exhausted,plain],[healthy,plain],round:3,history:secondSwap);
        check(replay.VeilNote().Contains("已用2/2") && replay.Play(3817,247).Mine.Active==1,
            "实战双踢不重复计数，后手行动不遮挡先手的回合末单踢");
        var protectedBoth=Sim([exhausted,plain],[healthy,plain]);
        protectedBoth.State.MyActive!.ImmuneExpel=protectedBoth.State.RivalActive!.ImmuneExpel=true;
        check(protectedBoth.Play(3817,247) is {Mine.Active:1,Rival.Active:1,Mine.Pp:[1,1,_,_]} &&
            protectedBoth.VeilNote().Contains("已用1/2"),"双方免踢时全体回补仍计一次");
        var sub=Sim([train],[healthy],new("强降",[],MineDraws:[2],MineDrops:[85]));
        sub.State.MyActive!.ImmuneDebuff=true;
        var stageLock=sub.Fork();
        stageLock.State.MyActive!.StageLockTurns=1;
        check(sub.Play(3818,247).Mine.Stages.Count(x=>x<0)==4 &&
            stageLock.Play(3818,247).Mine.Stages.All(x=>x==0),"回烙轨强降四项，穿免负不穿锁强");
        check(VeilRules.GuardHeal(1)==250 && VeilRules.GuardHeal(9)==550 && VeilRules.Reduction(4)==20 &&
            Math.Abs(VeilRules.TurnRate(2,1)-.9775)<.00001,"囚界累计上限与隐性倍率乘算");
    }
}

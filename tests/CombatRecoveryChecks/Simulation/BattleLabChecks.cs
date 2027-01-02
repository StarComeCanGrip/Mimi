using MxClient.Core.Combat;

internal static class BattleLabChecks
{
    internal static void Run(CombatCatalog catalog)
    {
        int count = 0;
        void Check(bool ok,string why)
        {
            if (!ok) throw new InvalidOperationException("模拟检查失败 "+why);
            count++;
        }
        BattleResultChecks.Run(catalog,Check);
        JanuaryFourthBattleChecks.Run(catalog,Check);
        OverthrowFaithChecks.Run(catalog,Check);
        CraneMistChecks.Run(catalog,Check);
        ControlRecoveryChecks.Run(catalog,Check);
        PhotographyChecks.Run(catalog,Check);
        ZeroTrial.CheckReview(Check);
        MedeaChecks.Run(catalog,Check);
        NightKingChecks.Run(catalog,Check);
        Night224Checks.Run(catalog,Check);
        DianaChecks.Run(catalog,Check);
        Dragon224Checks.Run(catalog,Check);
        LadderChecks.Run(catalog,Check);
        DragonJanChecks.Run(catalog,Check);
        PlannerChecks.Run(catalog,Check);
        JanuaryReplayChecks.Run(catalog,Check);
        JanuarySwordChecks.Run(catalog,Check);
        Salem14Checks.Run(catalog,Check);
        var receipt=new AttackResInfo {OffenseId=1,OffenseIndex=1,DefenseId=2,DefenseIndex=1,IsHurt=true};
        receipt.AttackAffects.Add(new AttackAffect{Id=2,Index=1,HpVar=new(2,-50,500)});
        receipt.AttackAffects.Add(new AttackAffect{Id=2,Index=1,HpVar=new(1,0,500)});
        receipt.AttackAffects.Add(new AttackAffect{Id=2,Index=1,HpVar=new(1,20,520)});
        receipt.AttackAffects.Add(new AttackAffect{Id=2,Index=2,HpVar=new(1,-10,700)});
        receipt.AttackAffects.Add(new AttackAffect{Id=1,Index=1,HpVar=new(0,-15,500)});
        Check(SimEvent.DamageHits(receipt,2,1)==3 && SimEvent.DamageHits(receipt,1,1)==1 &&
            SimEvent.TargetHpLoss(receipt,2,1)==50,"合并多段和受击零伤分开计次，不重复扣血，不串后排、反伤和回血");
        Check(ExperienceAction.HpChanges(receipt,2,1) is [{HitTimes:2,HpV:-50},{HpV:0},{HpV:20,HpLeft:520}] &&
            ExperienceAction.HpChanges(receipt,1,1) is [{HpV:-15}] && ExperienceAction.HpChanges(receipt,2,0)==null,
            "保留同一槽位各段精力变化的顺序，不拆分合并伤害，不混入反伤或后排");
        JadeWuChecks.Run(catalog,Check);
        JanNormalChecks.Run(catalog);
        JanStoneChecks.Run(catalog,Check);
        JanLeagueChecks.Run(catalog,Check);
        UnicornChecks.Run(catalog,Check);
        SimPet crystal = new(3300,654,[3652,3651,1768,3650],295,Talent:105,Excited:true,Panel:new(402,343,137,286));
        SimPet violet = new(2792,704,[2398,2399,2397],390,Panel:new(null,null,486,null));
        SimPet troll = new(3446,515,[3994,3995,3996,3993],322,Talent:126,Panel:new(126,296,439,305));
        SimPlan plan = new([], [crystal,troll], [violet]);
        var seed = BattleLab.Load(plan,catalog);
        BattleSimulation Sim(SimLine? line=null) => new(catalog,seed,line ?? new("测试",[]));
        var direct = Sim();
        var skipped = direct.Play(3651,2399);
        Check(skipped.Mine.Lock==2 && skipped.Mine.Stages[0]==1,"抢先伤害不能免除禁锢");
        Check(direct.Play(3650,2398).Mine.Lock==1 && direct.Play(3650,2398).Mine.Lock==0,
            "后续两轮失去行动");
        Check(seed.MyActive!.Hp==654 && seed.MyActive.Stages[0]==0 && seed.RivalActive!.KnownPpAt(0)==10,"分支不能污染种子");
        var protectedLine = Sim();
        Check(protectedLine.Play(0,2399) is { Mine.Lock:0, Mine.Guards:[6] }, "本地策略先开防控");
        var song = protectedLine.Play(3651,2398);
        Check(song.Rival.Dodge && song.Mine.Hp[1]==396,"寒音按面板打后排");
        Check(song.Actions.Contains("必中穿闪") && song.RivalLoss>0 && song.Rival.Pp[1]==8 &&
            song.Mine.Stages[1]==1 && song.Mine.Stages[3]==1, "两次主动出招各扣雷暴1PP，极矩穿闪挂电子，寒音回补恶灵1PP");
        var blocked = Sim(new("已知非必中",[],ThroughDodge:[3652])).Play(3652,2398);
        Check(blocked.RivalLoss==0 && blocked.Rival.Pp[0]==9, "荷旋被闪，不群删，不能被试验开关改成必中");
        var miss = protectedLine.Play(1768,2398);
        Check(miss.Rival.Hp[0]==song.Rival.Hp[0] && miss.Actions.Any(x=>x.Contains("未中")), "续闪挡泰山");
        var next = protectedLine.Play(1768,2397);
        Check(!next.Rival.Dodge && next.Actions.Any(x=>x.Contains("反伤")) && next.Field==17,
            "高速铠甲消耗旧闪避并触发反伤");
        var missed = Sim(new("miss",[],MissRival:[1]));
        var step = missed.Play(3650,2398);
        Check(!step.Rival.Dodge && step.MineLoss==0 && !step.Actions.Any(x=>x.Contains("混乱")) &&
            missed.Play(3650,2398).Actions.Any(x=>x.Contains("混乱")),
            "寒音未中仍施加非迷雾标记");
        var swapped = Sim().Play(-2,2398);
        Check(swapped.Mine.Active==2 && swapped.Mine.Hp.SequenceEqual([535,396]) && swapped.Mine.Shield==159,
            "8速换之前旧前台和后排先承伤，按入场血线算盾");
        var low = BattleLab.Load(plan with { Rival=[violet with {Hp=1,MaxHp=704}] },catalog);
        var ko = new BattleSimulation(catalog,low,new("ko",[])).Play(3651,2399);
        Check(ko.Finished && ko.Mine.Lock==0,"击倒阻断后手");
        bool rejected = false;
        try { Sim().Play(9999,2398); } catch (ArgumentException) { rejected=true; }
        Check(rejected,"未携带技能不可用");
        var delayed = BattleLab.Load(plan with {Mine=[crystal with {Speed=190,Excited=false}]},catalog);
        Check(new BattleSimulation(catalog,delayed,new("慢",[])).Play(1768,2399) is { Mine.Lock:2,RivalLoss:>0 },
            "禁锢当轮后手仍能行动");
        var replay = Sim();
        var protectedOpening=replay.Play(0,2398);
        Check(protectedOpening.Mine.Hp[0]==654 && protectedOpening.Mine.Shield==31 &&
            replay.Play(0,2398).Mine.Stages[0]==1,
            $"电荷首回合先加150盾，寒音扣119后策略按新状态重算，实际精力{protectedOpening.Mine.Hp[0]}，盾{protectedOpening.Mine.Shield}");
        var poet = new SimPet(2908,140,[2592,1401],308,659,Panel:new(179,338,467,311));
        var poetry = plan with {Mine=[poet,troll with {Hp=1,MaxHp=515}]};
        var guaranteed = new BattleSimulation(catalog,BattleLab.Load(poetry,catalog),new("必中",[])).Play(2592,2398);
        Check(guaranteed.RivalLoss>0 && guaranteed.Actions.Contains("必中穿闪"), "非陨石墨笔必中高于寒音必闪");
        var stone = new BattleSimulation(catalog,BattleLab.Load(poetry with {Weather=18,WeatherLeft=4},catalog),
            new("陨石",[])).Play(2592,2398);
        Check(stone.RivalLoss==0 && stone.Rival.Pp[0]==7,"陨石墨笔伤害被闪，必中删PP仍结算");
        var prayer = new BattleSimulation(catalog,BattleLab.Load(poetry with {Weather=17,WeatherLeft=4},catalog),
            new("绝境",[])).Play(1401,2398);
        Check(prayer.RivalLoss==0 && prayer.Mine.Hp[1]==264 && prayer.Rival.Pp[0]==6,"绝境威力被闪，群删群疗生效");
        var a = seed.MyActive!;
        var b = seed.RivalActive!;
        Check(BattleAccuracy.Rule(catalog.Skill(2591)!,a,b,0)==HitRule.Guaranteed && BattleAccuracy.Rule(catalog.Skill(2591)!,b,a,0)==HitRule.Normal,
            "鸿篇按命中时精力判断");
        a.Stages[0]=1;
        Check(BattleAccuracy.Rule(catalog.Skill(3456)!,a,b,0)==HitRule.Guaranteed,"含宫有强化必中");
        a.Stages[0]=0;
        Check(BattleAccuracy.Rule(catalog.Skill(3456)!,a,b,0)==HitRule.Normal,"先清强后失去必中");
        HitRule Rule(uint id) => BattleAccuracy.Rule(catalog.Skill(id)!,a,b,0,seed,catalog);
        uint[] queenForms=[2376,2377,2378];
        foreach(uint form in queenForms)
        foreach(bool known in new[]{false,true})
        {
            var queen = new SpiritState { Id=form, FieldStatusKnown=known, ImmuneStatus=0 };
            for(byte status=0;status<=13;status++)
                Check(AdviceControl.Immune(queen,status,0)==(status is 1 or 2 or 4 or 7 or 8 or 11),
                    $"{form} 常驻六免 {status}，场上状态已知={known}");
            Check(VioletRules.TripleImmune(queen,0),$"{form} 六免挡禁锢");
        }
        Check(queenForms.Select(id=>catalog.Spirit(id)!.Stats.Spd).SequenceEqual([112,118,125]),
            "三个形态使用独立速度种族值");
        Check(AdviceControl.Controls(catalog.Skill(1761)!).Single().Status==13 &&
            AdviceControl.Controls(catalog.Skill(1762)!).Single().Status==11,"寂灭束缚、幻魅迷惑分开判断");
        var rose = new SimPet(2378,452,[1763,1761,1762,1438],383);
        var roses = BattleLab.Load(new([], [rose,crystal], [rose]),catalog);
        Check(AdviceControl.Evaluate(roses,catalog) is {RiskBeforeSwitch:false, NeedsProtection:false},
            "毒后内战束缚不拦换，六免不需要再防迷惑");
        roses.RivalActive!.SetKnownPp(1,0);
        Check(AdviceControl.Evaluate(roses,catalog) is {RiskBeforeSwitch:false}, "寂灭空槽后迷惑不拦毒后换出");
        var duelRose = new SimPet(2378,452,[1763,1761,1762,1438],383,680);
        var duelState = BattleLab.Load(new([], [duelRose], [duelRose with {Hp=460,Speed=382}]),catalog);
        var twoPly = TwoPlyBattleSearch.Search(new BattleSimulation(catalog,duelState,new("tree search",[])),catalog);
        Check(twoPly.EvaluatedLeaves==256 && twoPly.MineActions.Length==4 && twoPly.RivalActions.Length==4,
            "Poison mirror expands all 4x4 first and second-turn branches");
        var switchState = BattleLab.Load(new([], [duelRose,crystal], [duelRose with {Hp=460,Speed=382},troll]),catalog);
        var blockedSwap=new BattleSimulation(catalog,switchState,new("block",[]));
        Check(blockedSwap.Play(-2,1761).Mine.Active==2,"后手换宠不会被束缚取消");
        foreach(var front in new[]{switchState.MyActive!,switchState.RivalActive!}) front.ImmuneStatus=32768;
        switchState.MyActive!.FieldStatusKnown=switchState.RivalActive!.FieldStatusKnown=true;
        var switchSearch = TwoPlyBattleSearch.Search(new BattleSimulation(catalog,switchState,new("switch search",[])),catalog);
        Check(switchSearch.MineActions.Any(x=>x.StartsWith("换到#")) && switchSearch.EvaluatedLeaves==625,
            "Two-ply search includes switching and the following action");
        BattleSimulation Pair(SimPet left,SimPet right) => new(catalog,BattleLab.Load(new([], [left],[right]),catalog),new("pair",[]));
        var countPet=new SimPet(2941,710,[2635,2636,2637,1132],300);
        var parr=new SimPet(2811,720,[2447,2448,1992,1994],390,Panel:new(300,320,400,320));
        var plain=new SimPet(2941,700,[247,19,101,1147],250);
        var darkKing=new SimPet(2179,200,[1460,1459,1442,101],350,700,Talent:1);
        var kingGuard=Pair(darkKing,plain).Play(1460,247);
        Check(kingGuard is {Field:5,FieldLeft:9,Mine.Guards:[4]} && kingGuard.Mine.Hp[0]==550,$"护国魔王血脉 {kingGuard}");
        var fireTest=Pair(darkKing,plain);
        fireTest.State.RivalActive!.Stages[0]=1;
        fireTest.State.RivalActive!.SetKnownPp(0,1);
        var fireTurn=fireTest.Play(1459,247);
        Check(fireTurn.Rival.Hp[0]==490,$"涤罪预扣末PP后取空槽，群删不增加本次固伤 {fireTurn}");
        var mutual=Pair(darkKing with {Hp=600},plain);
        mutual.State.MyActive!.Stages[0]=-2;
        var mutualTurn=mutual.Play(1442,247);
        Check(mutualTurn.Mine.Stages[0]==0 && mutualTurn.Rival.Hp[0]==490,$"互相伤害负面项数 {mutualTurn}");
        var ironPunch=Pair(plain with {Skills=[1207,19,101,1147]},plain).Play(1207,247);
        Check(ironPunch.Mine.Stages[0]==1 && ironPunch.Rival.Hp[0]<700,"铁拳强化物攻并造成伤害");
        EagleChecks.Run(catalog,Check,plain);
        JanMachineChecks.Run(catalog,Check,plain);
        var intimidation=BattleLab.Load(new([], [parr],[plain,rose]),catalog);
        var fear=new BattleSimulation(catalog,intimidation,new("威压",[])).Play(1994,247);
        Check(fear.Rival.ControlLeft==3 && fear.Rival.Stages[4]==0 && fear.Rival.Hp[1]==rose.Hp-60,
            "威压先手阻止当轮行动，计算魔攻波及后排");
        var fearMiss=new BattleSimulation(catalog,intimidation,new("威压未中",[],MissMine:[1])).Play(1994,247);
        Check(fearMiss.Rival.ControlLeft==0 && fearMiss.Rival.Stages[4]==2 && fearMiss.Rival.Hp[1]==rose.Hp &&
            fearMiss.Mine.Stages[2]==0,"未中不控、不强化、不波及，通用强化正常结算");
        var resistant=BattleLab.Load(new([], [parr],[rose,plain]),catalog);
        var immuneFear=new BattleSimulation(catalog,resistant,new("免恐",[])).Play(1994,1438);
        Check(immuneFear.Rival.ControlLeft==0 && immuneFear.Mine.Stages[2]==1 && immuneFear.Rival.Hp[1]<640,
            "威压免恐强化后波及");
        var talent=Pair(parr with {Hp=200,MaxHp=720},plain).Play(2447,247);
        Check(talent.Mine.Hp[0]==532 && talent.Mine.Shield==150 && talent.Mine.Guards is [6] &&
            talent.Field==13 && talent.FieldLeft==6,"才华回血护盾和天气分别计时");
        var hunt=Pair(parr with {Hp=250,MaxHp=720},plain with {Hp=3000});
        var scorpion=new SimPet(2150,700,[1434,1435,1436,1437],390,Panel:new(300,320,400,320));
        var scorpionTarget=plain with {Hp=3000};
        var venom=Pair(scorpion,scorpionTarget);
        var burst=venom.Play(1435,247);
        Check(burst.Rival.Hp[0]==2960 && burst.Mine.Pp[1]==10 && burst.Rival.Pp[1]==39,
            $"突变基础固伤与回补 {burst}");
        var awaken=venom.Play(1434,247);
        Check(awaken.Mine.Pp[0]==0 && awaken.Field==8 && awaken.FieldLeft==6 && awaken.Mine.Guards.Contains(5)
            && awaken.Rival.Hp[0]==2900,$"觉醒后带出突变提升50% {awaken}");
        var virus=venom.Play(1437,247);
        Check(virus.Mine.Shield==300 && virus.Rival.Hp[0]==2840 && virus.Mine.Pp[0]==0,$"突变第三段与天花 {virus}");
        var scorpionEnd=venom.Play(1437,247);
        Check(scorpionEnd.Mine.Shield==300 && scorpionEnd.Rival.Hp[0]==2840,"护盾刷新不叠加，突变不出现第四段");
        var missState=BattleLab.Load(new([], [scorpion],[scorpionTarget,plain]),catalog);
        var scorpionMiss=new BattleSimulation(catalog,missState,new("未中",[],MissMine:[2]));
        scorpionMiss.Play(1437,247);
        var splash=scorpionMiss.Play(1435,247);
        Check(splash.Rival.Hp[0]==3000 && splash.Rival.Hp[1]==670 && splash.Mine.Pp[1]==9,
            $"突变未中仅保留天花波及 {splash}");
        var stingState=BattleLab.Load(new([], [scorpion],[scorpionTarget]),catalog);
        var sting=new BattleSimulation(catalog,stingState,new("蝎刺",[],MissMine:[1,3]));
        Check(sting.Play(1436,247).Rival.Hp[0]==3000 && !sting.State.RivalActive!.Buffs.Any(x=>x.Id==6),
            "非觉醒蝎刺未命中无效果");
        sting.Play(1434,247);
        var enhancedSting=sting.Play(1436,247);
        Check(enhancedSting.Rival.Hp[0]<3000 && enhancedSting.Mine.Stages[0]==1 && sting.State.RivalActive!.Buffs.Any(x=>x.Id==6),
            $"觉醒蝎刺必中并提升物攻、施加剧毒 {enhancedSting}");
        var immuneSting=Pair(scorpion,rose with {Hp=3000}).Play(1436,1438);
        Check(immuneSting.Rival.Stages[1]==-1,"蝎刺遇免疫剧毒的目标先降防");
        var depleted=Pair(scorpion with {Hp=100,MaxHp=700},scorpionTarget);
        var healed=depleted.Play(1434,247);
        Check(healed.Mine.Hp[0]==700 && healed.Mine.Pp[0]==0 && healed.Field==8,"天蝎觉醒回复满血、瘴气与PP消耗");
        var firstHunt=hunt.Play(1992,247);
        var orchid=new SimPet(3087,300,[1737,3002,1438,3001],380,700,Panel:new(300,320,400,320));
        var orchidState=BattleLab.Load(new([], [orchid,plain with {Hp=50,MaxHp=2000}],[plain,plain]),catalog);
        orchidState.MyActive!.Stages[0]=-2;
        var orchidSim=new BattleSimulation(catalog,orchidState,new("兰花",[]));
        var orchidSim1=orchidSim.Play(3001,247);
        Check(orchidSim1.Mine.Hp[1]==120 && orchidSim1.Rival.Hp[0]==655 && orchidSim1.Mine.Stages[0]==0 && orchidSim1.Field==8,
            $"紫萝群疗与负面净化 {orchidSim1}");
        for(int i=0;i<4;i++)orchidSim.Play(1737,247);
        Check(orchidSim.Play(1737,247).Mine.Hp[1]==400,"紫萝持续五回合，非毒队友瘴气减疗");
        var bloom=Pair(orchid,scorpion).Play(3001,1435);
        Check(bloom.Mine.Hp[0]==416,$"紫萝减免四成固伤 {bloom}");
        Check(Pair(orchid,scorpion).Play(1737,1435).Mine.Hp[0]==300,"隐匿先手免疫后手固伤");
        var briar=new BattleSimulation(catalog,BattleLab.Load(new([], [orchid],[plain]),catalog),new("薇刺",[],MissMine:[1]));
        Check(briar.Play(3002,247).Rival.Hp[0]<700,"先手薇刺必中");
        var eclipse=new SimPet(2378,900,[1762,1763,1761,1764],300);
        var lateBriar=new BattleSimulation(catalog,BattleLab.Load(new([], [orchid],[eclipse]),catalog),new("后手",[],MissMine:[1]));
        Check(lateBriar.Play(3002,1764).Mine.Hp[0]==700,"后手薇刺未中仅回满自身");
        var claw=new SimPet(3174,678,[3276,3277,3278,3279],394,678,Talent:75,Pp:[6,10,10,12]);
        var drain=new BattleSimulation(catalog,BattleLab.Load(new([], [claw],[plain,eclipse]),catalog),new("暗天",[],MissRival:[2]));
        var guardClaw=drain.Play(3276,-2);
        var drained=drain.Play(3278,1764);
        Check(guardClaw.Mine.Pp[0]==5 && drained.Mine.Pp[0]==0 && drained.Mine.Pp[2]==9,
            $"毒后上场先手暗天未命中仍删光上回合孤爪，三重照常出手 {drained}");
        Check(firstHunt.Mine.Hp[0]==550 && firstHunt.Rival.Pp[0]==26 && firstHunt.Rival.Pp[2]==22,
            "猎血首层吸血和向上取整群删");
        hunt.Play(1992,247);
        var thirdHunt=hunt.Play(1992,247);
        Check(thirdHunt.Mine.Pp[2]==18,"猎血三层回补");
        var generic=Pair(plain,plain with {Speed=310});
        var table=TwoPlyBattleSearch.Search(generic,catalog);
        Check(table.MineActions.Length==4 && table.RivalActions.Length==4 && table.EvaluatedLeaves>0 &&
            table.Opening.Cast<double>().All(double.IsFinite),"双方通用技能均进入首轮矩阵");
        var guardedSimple=Pair(plain,parr).Play(101,1994);
        Check(guardedSimple.Mine.Guards is [4] && guardedSimple.Mine.ControlLeft==0,"通用防控实际拦截威压");
        var genericAttack=Pair(plain,plain).Play(1147,247);
        Check(genericAttack.Rival.Hp[0]<700 && genericAttack.Rival.Pp[0]==27,"通用威力和群删共同结算");
        var opaque=plain with {Skills=[2,247,19,101]};
        var unseen=Pair(plain,opaque);
        var withOpaque=TwoPlyBattleSearch.Search(unseen,catalog);
        Check(withOpaque.RivalActions.Length==4 && withOpaque.ContinuationPlans.Any(x=>x.Contains("效果未定")) &&
            withOpaque.Opening.Cast<double>().All(double.IsFinite),"无公式的技能占独立矩阵格，其他格继续计算");
        BattleAdvice Decide(BattleState state,bool zero=false)
        {
            var board=AdviceBoard.Capture(state,catalog,null) with {Simulation=new(state,catalog)};
            var result=board.Simulation.Decide(board,default,zero:zero);
            Check(board.StillLegal(board,result) && AdviceActionGate.Resolve(state,result.Slot)!=null,"实战入口复核");
            return result;
        }
        var unknownPp=Pair(rose with {Hp=710},plain with {Species=10165,Hp=2675}).State;
        unknownPp.RivalActive!.PpKnown=false;
        unknownPp.RivalActive.SetKnownPp(1,0);
        var estimateDecision=Decide(unknownPp);
        Check(estimateDecision.SearchDepth>=4 && estimateDecision.Reason.Contains("敌方未知 PP") &&
            unknownPp.RivalActive.KnownPpAt(0)==null && unknownPp.RivalActive.KnownPpAt(1)==0,
            "乐维情景未知PP不抛错，不覆盖零PP，不改快照");
        var dragonflyScene=BattleLab.Load(new([], [rose,plain],[new(3305,599,[3653,3654,3655,1457],350,649),parr,opaque]),catalog);
        dragonflyScene.MyActive!.Hp=545;dragonflyScene.MyActive.MaxHp=710;dragonflyScene.Round=9;
        var dragonflySceneChoice=Decide(dragonflyScene);
        Check(dragonflySceneChoice.Searched && !dragonflySceneChoice.LocalFallback && dragonflySceneChoice.PartialMoves.Any(x=>x.Contains("(2)")),
            "蜻蜓对位后排帕尔与未知技能仍参与搜索");
        var zeroBench=Decide(dragonflyScene,true);
        int expectedVisits=ZeroSearch.FastEnabled?ZeroSearch.FastVisits:ZeroSearch.DefaultVisits;
        Check(zeroBench is {Searched:true,LocalFallback:false} && zeroBench.SearchNodes==expectedVisits &&
            zeroBench.PartialMoves.Any(x=>x.Contains("(2)")),"灿灿号后排未定技能保留提示并完成搜索");
        dragonflyScene.MyActive.Hp=0;dragonflyScene.MySpirits[1].PpKnown=false;
        Check(Decide(dragonflyScene).Slot==-2 && dragonflyScene.MySpirits[1].KnownPpAt(0)==null,
            "阵亡补位不受后排PP尚未上报影响");
        Check(Decide(dragonflyScene,true) is {Slot:-2,Searched:true,LocalFallback:false},
            "唯一阵亡补位也能由灿灿号处理");
        var incompleteBoard=dragonflyScene.Copy();
        incompleteBoard.RivalActive!.MaxHp=0;
        bool declined=false;
        try { Decide(incompleteBoard,true); }
        catch(AdviceFailure e) { declined=e.Message.Contains("灿灿号未出招"); }
        Check(declined,"关键信息缺失时灿灿号不转用规则推荐");
        var missingId=Pair(plain,plain).State;
        missingId.RivalActive!.SkillIds[0]=65534;
        Check(Decide(missingId).PartialMoves.Any(x=>x.Contains("65534")),"目录外新编号仍有明确提示和合法建议");
        var zeroUnknown=Decide(missingId,true);
        Check(zeroUnknown is {Searched:true,LocalFallback:false} && zeroUnknown.SearchNodes==expectedVisits &&
            zeroUnknown.Reason.Contains("65534") && zeroUnknown.Reason.Contains("停止展开"),
            "灿灿号仅终止缺失技能分支，前排目录外编号也不触发整队回退");
        var spells=plain with {Skills=[1305,2345,3453,2590]};
        var electric=Pair(spells,plain);
        Check(electric.Play(1305,247).Rival.Hp[0]==625 && electric.Play(2590,247).Rival.Hp[0]==550,
            "电磁风暴逐轮按对方主属性重新结算");
        var book=Pair(plain with {Skills=[2798]},rose);
        var tomeHit=book.Play(2798,1438);
        Check(tomeHit.Rival.Pp[0]==catalog.Skill(1763)!.PpMax-2 && tomeHit.Mine.Pp[0]==9,
            "典籍免恐与无强化两次删PP且封后手非必中");
        var mist=Pair(spells with {Hp=300,MaxHp=700},plain);
        Check(mist.Play(2345,247).Mine.Hp[0]==300 && mist.Play(1305,247).Mine.Hp[0]==545,
            "赤云回血仅在下一回合到账");
        var incomplete=Pair(plain with {Skills=[270,543]},plain);
        var extremeHit=incomplete.Fork();
        extremeHit.ProbeMaximum=true;
        Check(incomplete.NeedsProbe && incomplete.Play(270,247).Rival.Hp[0]==699 &&
            extremeHit.Play(270,247).Rival.Hp[0]==0,"无量值固伤分别验证最小与致死情景");
        Check(Decide(Pair(plain,plain with {Skills=[270,543]}).State).Reason.Contains("最小变化"),
            "无量值技能明确给出敏感性提示");
        foreach(var (normal,halved) in new[]{(8,4),(9,5),(10,5),(11,6),(12,6),(13,7),(14,7),(15,8)})
            Check(BindRules.Priority(normal,true)==halved && BindRules.Priority(normal,false)==normal,
                $"束缚技能先手减半向上取整 {normal}→{halved}");
        var caught=new SimPet(3174,550,[3276,3277,3278,3279],394,680,Talent:75,Pp:[4,8,8,10]);
        var lowRose=rose with {Hp=250,MaxHp=710,Pp=[5,9,8,6]};
        var catchState=Pair(lowRose,caught).State;
        catchState.Round=1;
        catchState.RivalActive!.Buffs.Add(new BuffInfo(13,1,0));
        var followSeal=new BattleSimulation(catalog,catchState,new("束缚追击",[]));
        foreach(int response in followSeal.LegalActions(false))
        {
            var kill=followSeal.Fork().Play(1761,response);
            Check(kill.Finished && kill.Rival.Hp[0]==0 && kill.Mine.Hp[0]==710 &&
                kill.Actions[0].StartsWith("我寂灭"),$"束缚后寂灭先于 {response}，斩杀吸血");
        }
        var lowBoth=catchState.Copy();
        lowBoth.MyActive!.Hp=100;
        lowBoth.RivalActive!.Hp=150;
        Check(new BattleSimulation(catalog,lowBoth,new("溢出吸血",[])).Play(1761,3276)
            is {Mine.Hp:[710],Rival.Hp:[0]},"寂灭按减伤后伤害吸血，不按目标残血截断");
        var shielded=lowBoth.Copy();
        shielded.RivalActive!.Shield=900;
        shielded.RivalActive.Buffs.Add(new BuffInfo(4,1,0));
        Check(new BattleSimulation(catalog,shielded,new("有盾",[])).Play(1761,0).Rival is {Hp:[51],Shield:0},
            "寂灭999先扣盾，未过斩杀线不直接清零");
        var convertSeal=Pair(lowRose,lowRose);
        Check(convertSeal.Play(1761,1763).Mine.Hp[0]<=250,"寂灭被转疗不吸血");
        var previewSeal=BattleForecast.Build(catchState,catalog);
        Check(previewSeal.Finisher?.Slot==2 && previewSeal.Outgoing.Contains("束缚斩杀固") &&
            previewSeal.Incoming.Contains("孤爪一闪(6速)"),"天机同步先手减半与束缚斩杀固伤");
        Check(Decide(catchState).Slot==2,"本地搜索选可兑现斩杀，14 排第一格也不会抢走");
        var tempoState=BattleLab.Load(new([], [lowRose with {Hp=100},plain],
            [caught with {Hp=150,Pp=[0,8,8,10]},plain]),catalog);
        tempoState.Round=1;
        tempoState.RivalActive!.Buffs.Add(new BuffInfo(13,1,0));
        Check(Decide(tempoState).Slot==2,"孤爪为空、队友满血时低血毒后不用14拖延可兑现的斩杀");
        var invertedOrder=catchState.Copy();
        invertedOrder.WeatherId=7;invertedOrder.WeatherEndRound=6;
        Check(new BattleSimulation(catalog,invertedOrder,new("反序",[])).Play(1761,3276).Rival.Hp[0]>0,
            "梦境反序允许孤爪6先解缚");
        var bothBound=catchState.Copy();
        bothBound.MyActive!.Buffs.Add(new BuffInfo(13,1,0));
        Check(new BattleSimulation(catalog,bothBound,new("双方束缚",[])).Play(1761,3276).Rival.Hp[0]>0,
            "双方束缚时先手分别减半，孤爪6先于寂灭5");
        var durationState=BattleLab.Load(new([], [rose,plain],[plain with {Hp=1500},rose]),catalog);
        var durationSim=new BattleSimulation(catalog,durationState,new("计时",[]));
        durationSim.Play(1761,247);
        for(int elapsed=1;elapsed<4;elapsed++)
        {
            Check(BindRules.Active(durationSim.State.RivalActive!) && durationSim.LegalActions(false).Contains(-2) && durationSim.Initiative(false,-2)==4 &&
                durationSim.LegalActions(false).Contains(247),$"束缚经过{elapsed}回合，可用技能且换宠4速");
            durationSim.Play(1763,247);
        }
        Check(!BindRules.Active(durationSim.State.RivalActive!) && durationSim.LegalActions(false).Contains(-2),
            "束缚第四回合结束解除");
        var observed=SimEvent.ObserveControl(null,false,1,13,1,true);
        observed=SimEvent.ObserveControl(observed,false,1,1,1,false);
        observed=SimEvent.ObserveControl(observed,false,1,13,2,true);
        observed=SimEvent.ObserveControl(observed,false,1,13,2,true);
        observed=SimEvent.ObserveControl(observed,false,1,13,3,true);
        durationState.Round=3;durationState.SimHistory=observed;
        durationState.RivalActive!.Buffs.Add(new BuffInfo(13,1,0));
        var resumedBind=new BattleSimulation(catalog,durationState,new("恢复束缚",[]));
        Check(resumedBind.Initiative(false,-2)==4 && resumedBind.LegalActions(false).Contains(-2) && resumedBind.LegalActions(false).Contains(247),
            "束缚时长观察独立于硬控");
        resumedBind.Play(1763,247);
        Check(resumedBind.Initiative(false,-2)==8,"同轮重复快照不重置束缚时长");
        foreach(byte mode in new byte[]{21,17})
        {
            var earlStart=BattleLab.Load(new([], [countPet,plain with{Skills=[1097]}],
                [plain with{Skills=[1097,1761,1457]}]),catalog);
            earlStart.CombatType=mode;
            var switchBind=new BattleSimulation(catalog,earlStart,new("伯爵被寂灭束缚后换下",[]));
            switchBind.Play(-2,1761);
            for(int j=0;j<4;j++)switchBind.Play(1097,1097);
            Check(BindRules.Active(switchBind.State.MySpirits[0]) && !BindRules.Active(switchBind.State.MyActive!),
                $"模式{mode} 束缚留在伯爵身上，不传给新上场宠物且场下不计时");
            switchBind.Play(-1,1097);
            Check(switchBind.Initiative(true,2635)==7 && switchBind.Initiative(true,-2)==4 &&
                switchBind.Play(2635,1457).Mine.ControlLeft>0,$"模式{mode} 伯爵换回仍慢于迷之旅途");
            var safe=new BattleSimulation(catalog,earlStart,new("提前防踢",[]));
            safe.Play(2635,1761);
            safe.Play(-2,1097);
            Check(safe.State.MySpirits.All(x=>x.ImmuneExpel) && !BindRules.Active(safe.State.MySpirits[0]),
                $"模式{mode} 伯爵开防控后换下，全队保留免驱逐");
        }
        var bindHistory=SimEvent.ObserveControl(null,true,1,13,1,true);
        bindHistory=SimEvent.ObserveControl(bindHistory,true,1,13,2,true);
        bindHistory=new SimEvent(bindHistory,true,1,1,-2,false){Round=3};
        bindHistory=SimEvent.ObserveControl(bindHistory,true,2,13,6,true);
        bindHistory=new SimEvent(bindHistory,true,2,1,-1,false){Round=9,ForcedExit=true};
        bindHistory=SimEvent.ObserveControl(bindHistory,true,1,13,9,false);
        Check(bindHistory?.Left==1,"回放中被驱逐换回时沿用束缚余量，不因后排等待或其他宠物被束缚重置");
        var guards=Pair(rose,countPet);
        Check(BattleSearch.OpeningGuard(guards.State,catalog,2635) &&
            !BattleSearch.OpeningGuard(guards.State,catalog,2636) &&
            !BattleSearch.OpeningGuard(guards.State,catalog,-2),"首发防控只识别实际保护技能");
        Check(BattleSearch.Combine(100,-100)==-50 && BattleSearch.Combine(-100,100)==50 &&
            BattleSearch.Combine(-50,null)==-50 && BattleSearch.Combine(null,30)==30,
            "开防与不开防互斥分组，无防控时保持原分");
        var limited=new BattleSearch(guards,catalog,default).Run(null,[1761,1438],5,0);
        Check(limited.Depth==2 && limited.Limited && limited.GuardValue!=null,"预算耗尽保留完整第二层");
        var deeper=new BattleSearch(guards,catalog,default).Run(null,[1761,1438],3);
        var singles=new[]{1761,1438}.Select(m=>new BattleSearch(guards,catalog,default).Run(null,[m],3)).ToArray();
        Check(deeper.Depth==3 && Math.Abs(deeper.Value-singles.Max(x=>x.Value))<.001,"剪枝与逐招独立搜索一致");
        var four=new BattleSearch(guards,catalog,default).Run(null,[1761,1438],4);
        Check(four.Depth==4 && !four.Limited && !guards.State.MyActive!.Died && guards.State.Round==0,
            "指定四回合，搜索不改动微端快照");
        var fullCopy=new BattleSearch(guards,catalog,default){Reference=true}.Run(null,[1761,1438],4);
        Check(fullCopy.Depth==4 && fullCopy.Move==four.Move && fullCopy.Value==four.Value &&
            fullCopy.Floor==four.Floor && fullCopy.GuardValue==four.GuardValue && fullCopy.OtherValue==four.OtherValue,
            "复用状态与独立复制的开防、其他回应及最坏分数一致");
        Check(BattleSearch.CanDeepen(100,500,100,3000,1000) &&
            !BattleSearch.CanDeepen(100,500,100,2000,1000) &&
            !BattleSearch.CanDeepen(100,500,100,3000,400),"额外层同时受时间和节点预算约束");
        Check(BattleSearch.CanDeepen(100,800,100,14000,600,firstParallelLayer:true) &&
            !BattleSearch.CanDeepen(100,800,100,14000,600) &&
            !BattleSearch.CanDeepen(100,800,100,8000,600,firstParallelLayer:true) &&
            !BattleSearch.CanDeepen(100,800,100,6000,600,firstParallelLayer:true),
            "仅在节点充裕时降低首次并行耗时对加深预测的影响");
        var simple=Pair(plain with {Skills=[247]},plain with {Skills=[247]});
        var eight=new BattleSearch(simple,catalog,default).Run(null,[247]);
        Check(eight.Depth==8 && !eight.Limited && simple.State.Round==0,"小局面默认完整推演八回合");
        var seven=new BattleSearch(simple,catalog,default).Run(null,[247],7);
        var lastComplete=new BattleSearch(simple,catalog,default).Run(null,[247],8,
            seven.Nodes-TwoPlyBattleSearch.Search(simple,catalog,allowed:[247]).EvaluatedLeaves);
        Check(seven.Depth==7 && lastComplete.Limited && lastComplete.Depth==7 &&
            lastComplete.Move==seven.Move && lastComplete.Value==seven.Value,
            "第八层预算不足时退回已完成的第七层");
        var capped=new BattleSearch(guards,catalog,default).Run(null,[1761,1438],nodeBudget:four.Nodes-
            TwoPlyBattleSearch.Search(guards,catalog,allowed:[1761,1438]).EvaluatedLeaves);
        Check(capped.Limited && capped.Depth==4 && capped.Move==four.Move && capped.Value==four.Value,
            "预算只够四回合时保留完整层的首选和分数");
        var guardedBranch=guards.Fork();
        guardedBranch.Play(1763,2635);
        Check(!BattleSearch.OpeningGuard(guardedBranch.State,catalog,2635),"正常回合不重复加开场分");
        var guardUser=guardedBranch.State.RivalActive!;
        double singleGuard=guardedBranch.Score();
        guardUser.GetOrCreateGuard(3411).SetDuration(3);
        Check(guardedBranch.Score()==singleGuard,"重叠保护不重复计分");
        var standby=Pair(rose,countPet);
        standby.State.RivalActive!.GetOrCreateGuard(2635).SetDuration(2);
        Check(!BattleSearch.OpeningGuard(standby.State,catalog,2635),"已有完整防控不套开防权重");
        standby.Play(1763,2635);
        Check(standby.State.RivalActive.Guards.Single().Turns==6,"后开防控刷新六回合");
        var estimated=guards.State.RivalActive!.Copy();
        estimated.Id=2368; estimated.Affiliation=3; estimated.MaxHp=704; estimated.Hp=17;
        estimated.OwnPanelSpeed=null;
        estimated.Equips.Add(new EquipInfo(987654321,1,20,2,8));
        estimated.Equips.Add(new EquipInfo(987654322,6,140,4,9));
        var guardian=new GuardianPetStats(50,2,3,4,5);
        BattlePanelEstimate Stats() => BattlePanelEstimate.From(estimated,catalog.Spirit(estimated.Id),guardian);
        Check(Stats() is {Attack:335, Defense:331, Resist:334, HpEffort:252, SpeedEffort:4, Speed:301},
            "形影按物攻252，守护装备分开，精力按最大血反推");
        estimated.Hp=estimated.MaxHp;
        estimated.Affiliation=1;
        Check(Stats() is {Defense:386, HpEffort:252},"亲密按物防252，残血和满血的努力相同");
        estimated.Affiliation=2;
        Check(Stats().Resist==393,"不弃按魔抗252");
        estimated.Affiliation=4;
        Check(Stats().Magic==389,"灵犀按魔攻252");
        {
            var general=new SpiritState{Id=3366,Level=100,Affiliation=3};
            BattlePanelEstimate GeneralPanel(ushort bonus)=>BattlePanelEstimate.From(general,
                catalog.Spirit(general.Id),new GuardianPetStats(bonus,bonus,bonus,bonus,bonus));
            Check(GeneralPanel(0).Attack==470,"未知面板的百级恶灵总长按满物攻估算，不重复加形影");
            new BattleGear(90,0,0,90,0,120).Restore(general);
            Check(GeneralPanel(50).Attack==610 && GeneralPanel(46).Attack==606 &&
                GeneralPanel(50).Attack*BattleDamageCalculator.StageMultiplier(1)==915,
                "满攻恶灵先加装备和实际守护，再算物攻强化");
            general.OwnStats=new(449,307,238,282);
            Check(GeneralPanel(50).Attack==589,"恶灵实测与自对弈抽取的面板优先于满攻估算");
        }
        {
            var phoenix=new SpiritState{Id=2030,Level=100,MaxHp=639,Hp=480};
            new BattleGear(0,0,90,90,0,120).Restore(phoenix);
            BattlePanelEstimate PhoenixPanel(ushort bonus) => BattlePanelEstimate.From(phoenix,
                catalog.Spirit(2030),new GuardianPetStats(bonus,bonus,bonus,bonus,bonus));
            Check(PhoenixPanel(46) is {Magic:456,Main:-1} && PhoenixPanel(50).Magic==460,
                "双凤无加点证据按320魔攻，魔攻装备不能推定满努力，守护读取实际值");
            phoenix.Affiliation=4;
            Check(PhoenixPanel(50) is {Magic:470,Main:-1},"双凤灵犀只计亲密加成，不推断魔攻努力");
            phoenix.Affiliation=0;
            phoenix.OwnStats=new(220,330,361,334);
            Check(PhoenixPanel(46).Magic==497,"双凤实测和训练面板优先于工具人估计");
        }
        estimated.OwnStats=new(401,311,479,329);
        Check(Stats() is { Attack:423,Defense:322,Magic:483,Resist:343 },"实测面板优先，加成只计一次");
        estimated.OwnStats=null;
        estimated.MaxHp=999;
        Check(Stats().HpEffort==null,"最大精力不相容时不硬算满血努力");
        var oldBoard=ExperienceBoard.Capture(guards.State);
        Check(oldBoard.Rival.Single().Gear==null,"缺失装备不伪造");
        var gearState=guards.State.Copy();
        gearState.RivalGuardianStats=guardian;
        gearState.RivalSpirits.Clear();
        gearState.RivalSpirits.Add(estimated);
        var evidence=ExperienceBoard.Capture(gearState);
        string saved=System.Text.Json.JsonSerializer.Serialize(evidence);
        var restoredGear=BattleAdviceChecks.RestorePosition(new(1,evidence,[],evidence));
        Check(!saved.Contains("98765432") && !saved.Contains("ServerId") &&
            restoredGear.RivalGuardianStats==guardian && restoredGear.RivalActive?.Affiliation==4 &&
            BattleGear.From(restoredGear.RivalActive!)==BattleGear.From(estimated),"战报只保存亲密类型、装备加成和守护数值");
        Check(AdviceProviders.CudaOnly.PlanAsync(AdviceBoard.Capture(guards.State,catalog,null),default).Result==null,
            "本地模式不请求云端全局规划");
        using(var cancel=new CancellationTokenSource())
        {
            cancel.Cancel();
            bool cancelled=false;
            try { new BattleSearch(guards,catalog,cancel.Token).Run(null,[1761]); }
            catch(OperationCanceledException) { cancelled=true; }
            Check(cancelled,"旧局面可终止搜索");
        }
        var delora=new SimPet(3229,668,[3411,3412,3413,1033],401,Talent:90,Panel:new(171,277,430,299));
        var stormTest=Pair(delora,plain with {Hp=4000,MaxHp=4000});
        Check(stormTest.Play(3413,247).Mine.Shield==150 && stormTest.Play(3413,247).Mine.Shield==150,"钻石风暴首回合给盾且不叠加");
        stormTest.State.MyActive!.Shield=0;
        Check(stormTest.Play(3411,247).Mine.Shield==0,"带出钻石风暴不再给盾");
        var moonTest=Pair(delora with {Hp=30},darkKing with {Hp=10});
        moonTest.State.MyActive!.GetOrCreateGuard(3411).SetDuration(4);
        moonTest.State.WeatherId=13;
        moonTest.State.WeatherEndRound=6;
        var counterTurn=moonTest.Play(3412,1459);
        Check(counterTurn.Mine.Hp[0]==0 && counterTurn.Rival.Hp[0]==80,$"反伤归零后结算本次血月 {counterTurn}");
        var controlSeed=BattleLab.Load(new([], [delora,rose], [countPet,rose]),catalog);
        var freezeBoard=BattleLab.Load(new([], [delora with {Skills=[3412,551]}], [countPet,rose]),catalog);
        var frozen=new BattleSimulation(catalog,freezeBoard,new("freeze",[])){SkillRoll=159999};
        var frozenTurn=frozen.Play(3412,-2);
        Check(frozen.ControlReading(frozen.State.RivalActive!)==(4,0,false),"冰冻无四回合上限");
        var fixedFreeze=new BattleSimulation(catalog,freezeBoard,new("对照",[])){SkillRoll=0,AuditFourStops=true};
        Check(fixedFreeze.Play(3412,-2).Rival.ControlLeft==3 && fixedFreeze.Fork().AuditFourStops,"离线固定四次停动对照");
        for(int n=2;n>=0;n--)Check(fixedFreeze.Play(551,0).Rival.ControlLeft==n,"仅对照组冰冻按停动次数解除");
        Check(frozenTurn.Rival is {Active:1,ControlLeft:1} && frozen.LegalActions(false) is [0],
            "冰冻未解时拦截本轮换宠");
        var thawed=new BattleSimulation(catalog,controlSeed,new("回放冰冻秒解",[])
            {RecordedAccuracy=true,AuditInstantThaw=true});
        Check(thawed.Play(3412,-2).Rival.Active==2 && !HardControl.Active(thawed.State.RivalSpirits[0]),
            "回放可单独复算冰冻秒解后换宠");
        var frozenPp=frozenTurn.Rival.Pp;
        for(int left=3;left>=0;left--)
        {
            var skippedTurn=frozen.Play(551,left==1?-2:2635);
            Check(skippedTurn.Rival.ControlLeft==1 && skippedTurn.Rival.Active==1 &&
                skippedTurn.Rival.Pp.SequenceEqual(frozenPp),$"硬控期间不能换宠也不耗主动PP {skippedTurn}");
        }
        frozen.SkillRoll=0;
        frozen.Play(551,0);
        Check(frozen.LegalActions(false).Contains(-2) && frozen.LegalActions(false).Contains(2635) &&
            !HardControl.Active(frozen.State.RivalActive!),"冰冻超过四回合也能继续，抽中解冻后恢复技能和换宠");
        var late=new BattleSimulation(catalog,controlSeed,new("late",[]));
        var lateTurn=late.Play(3413,2637);
        Check(lateTurn.Mine.ControlLeft==0,"非控制伤害不能阻止选招");
        var backControl=new BattleSimulation(catalog,BattleLab.Load(new([], [countPet with {Skills=[2635,2636,2637,1132]},rose],
            [delora with {Skills=[3411,3412,3413,1762]}]),catalog),new("late fear",[]));
        var backTurn=backControl.Play(2636,1762);
        Check(backControl.ControlReading(backControl.State.RivalActive!)==(1,4,false),"后手恐惧上限四次");
        Check(backTurn.Rival.ControlLeft==4 && backTurn.Rival.Pp[3]==catalog.Skill(1762)!.PpMax-1 &&
            backControl.LegalActions(false) is [0],"后手恐惧保留对面已经打出的动作，下轮起最多停四次");
        var rear=Pair(delora with {Speed=550},countPet with {Speed=180});
        rear.SkillRoll=159999;
        var after=rear.Play(3412,2636);
        Check(after.Rival.ControlLeft==1 && after.Mine.ControlLeft==0,"抢在对手前施控时仅一方停动");
        var beforeLate=BattleLab.Load(new([], [delora,rose], [countPet]),catalog);
        beforeLate.MyActive!.Buffs.Add(new BuffInfo(1,1,0));
        var sleep=new BattleSimulation(catalog,beforeLate,new("sleep",[]));
        Check(sleep.ControlReading(sleep.State.MyActive!)==(2,4,false),"普通催眠与沉睡输入分开");
        Check(!AdviceBoard.Capture(beforeLate,catalog,null).HasActions && sleep.LegalActions(true) is [0],
            "实读睡眠挡住技能栏和换宠栏");
        beforeLate.Round=3;
        var memo=SimEvent.ObserveControl(null,true,1,1,1,true);
        Check(memo!.Left==4,"后手控从下回合起最多停四次");
        memo=SimEvent.ObserveControl(memo,true,1,1,2,false);
        memo=SimEvent.ObserveControl(memo,true,1,1,2,false);
        beforeLate.SimHistory=SimEvent.ObserveControl(memo,true,1,1,3,false);
        Check(new BattleSimulation(catalog,beforeLate,new("snapshot",[])){SkillRoll=159999}.Play(-2,2635).Mine.ControlLeft==1,
            "从快照恢复硬控剩余次数，同轮只扣一次");
        beforeLate.MyActive.Hp=0;
        Check(AdviceBoard.Capture(beforeLate,catalog,null).AllowedSwitches is [2] &&
            new BattleSimulation(catalog,beforeLate,new("ko",[])).Play(-2,0).Mine.ControlLeft==0,
            "带控阵亡正常补位且不继承停动");
        var tailTest=Pair(delora with {Hp=299,MaxHp=668},countPet).Play(3413,2637);
        Check(tailTest.Mine.Hp[0]==0 && Pair(delora with {Hp=300,MaxHp=668},countPet).Play(3413,2637).Mine.Hp[0]>0,
            "月龙轮尾的999固伤严格低于300血才生效");
        var exposed=Pair(delora,countPet);
        exposed.Play(3411,2635);
        exposed.Play(3413,2636);
        var afterStorm=exposed.State.MyActive!;
        var options=exposed.LegalActions(true);
        Check(afterStorm.Stages[2]==1 && options.Contains(1033) && options.Contains(3412) && options.Contains(3411),
            "钻石风暴后保留全部候选");
        var howl=exposed.Fork().Play(1033,2636);
        Check(Rule(1033)==HitRule.Normal && Rule(3413)==HitRule.Guaranteed,"冰咆哮无必中附效，风暴必中");
        Check(howl.Mine.Stages[2]==1 && howl.Mine.Stages[4]==0 &&
            howl.Actions.Any(x=>x.Contains("冰咆哮未中")) && !howl.Actions.Contains("必中附效仍结算") &&
            howl.Rival.Hp[0]<exposed.State.RivalActive!.Hp,"冰咆哮被闪不强化，独立风暴续段仍造成伤害");
        var bare=new BattleSimulation(catalog,Pair(delora,countPet).State,new("空招",[],MissMine:[1])).Play(1033,2635);
        Check(bare.RivalLoss==0 && bare.Mine.Stages.All(x=>x==0) && bare.Mine.Pp[3]==catalog.Skill(1033)!.PpMax-1,
            "冰咆哮单独落空只消耗PP");
        var landed=exposed.Fork().Play(1033,2635);
        Check(landed.Mine.Stages[2]==2 && landed.Mine.Stages[4]==1,"冰咆哮命中才加魔攻和速度");
        var weaker=exposed.Fork();
        weaker.State.MyActive!.Stages[2]--;
        Check(weaker.Play(1033,2636).Rival.Hp[0]>howl.Rival.Hp[0],"风暴续段取当回合已更新的魔攻");
        var dodgeWeak=Pair(rose,countPet).Play(1438,2636);
        Check(dodgeWeak.Actions.Any(x=>x.Contains("虚弱无力未中")) && dodgeWeak.Rival.Pp[0]==catalog.Skill(2635)!.PpMax
            && dodgeWeak.Rival.Pp[2]==catalog.Skill(2637)!.PpMax,"双龙闪虚弱，无群删");
        var cleanse=Pair(rose,rose).Play(1762,1763);
        Check(cleanse.Mine.Pp[2]==catalog.Skill(1762)!.PpMax-1,"幻魅免疫不回复自身槽");
        var mirror=Pair(rose,rose);
        mirror.Play(1761,1761);
        var bound=mirror.Fork().Play(1438,1761);
        Check(bound.Mine.Hp[0]==0 && bound.Finished && mirror.State.MyActive!.Hp>0,"束缚后寂灭斩杀，分支隔离");
        var mirrorResult=TwoPlyBattleSearch.Search(mirror,catalog);
        Check(mirrorResult.Opening[mirrorResult.RootMinIndex,mirrorResult.RootReplyIndex]==mirrorResult.Value,"最坏回应对应所选行");
        var leo=new SimPet(3174,738,[3276,3277,3278,3279],305);
        foreach(uint form in queenForms)
        {
            var flower=duelRose with {Species=form,Speed=300,Hp=680};
            var flowerHit=Pair(leo,flower).Play(3278,1438);
            Check(flowerHit.RivalLoss>0 && flowerHit.Rival.Pp[0]==catalog.Skill(1763)!.PpMax-1 &&
                flowerHit.Rival.Pp[3]==catalog.Skill(1438)!.PpMax-2 && flowerHit.Mine.Pp[0]<catalog.Skill(3276)!.PpMax,
                $"{form} 三重命中伤害、群删仍在，免恐后虚弱正常出手");
            ushort limit=form switch {2376=>355,2377=>368,_=>383};
            var queenState=BattleLab.Load(new([], [duelRose],[flower with {Speed=0,Panel=null}]),catalog);
            var opponent=queenState.RivalActive!;
            opponent.Affiliation=4;
            var estimatedRace=new BattleSimulation(catalog,queenState,new("毒后血速",[]));
            var assumed=estimatedRace.PanelOf(estimatedRace.State.RivalActive!);
            Check(assumed is {HpEffort:252,SpeedEffort:252,Main:-1} && assumed.Speed==limit &&
                assumed.Magic==(form switch {2376=>326,2377=>336,_=>346}) &&
                estimatedRace.State.RivalActive!.MaxHp==680,$"{form} 缺面板按血速252和加速性格，保留真实血上限");
            estimatedRace.Play(1761,1761);
            Check(estimatedRace.Tied==(form==2378) && (form==2378 || estimatedRace.FirstSide=="Mine"),
                $"{form} 缺速度时同先手按各自种族极限速度比较");
            opponent.OwnPanelSpeed=300;
            opponent.OwnStats=new(201,301,401,302);
            Check(BattlePanelEstimate.From(opponent,catalog.Spirit(form),null) is
                {Speed:300,Attack:201,Defense:301,Magic:401,Resist:302},$"{form} 实测速度和攻防优先");
            var sealRace=Pair(duelRose,flower with {Speed=limit});
            Check(BattlePetSpeeds.Maximum(sealRace.State.RivalActive!,catalog)==limit &&
                BattlePetSpeeds.HasSpeedEdge(sealRace.State,catalog)==(form!=2378),$"{form} 满速上限与同先手比较");
            if(form==2378)sealRace=Pair(duelRose,flower with {Speed=382});
            sealRace.WinTie=false;
            sealRace.Play(1761,1761);
            Check(ZeroTrial.CheckForkDraw(catalog,sealRace,1761,1761),$"{form} 续推随机分支按模拟回合取样");
            var rebind=new BattleSimulation(catalog,BattleLab.Load(
                new([], [duelRose,crystal],[flower,leo]),catalog),new("幻魅后重挂",[]));
            Check(rebind.LegalActions(false).Contains(-2),$"{form} 未束缚时可换宠");
            rebind.Play(1761,1761);
            var evade=rebind.Play(1761,1762);
            Check(evade.Rival.Hp[0] is >0 and <680 && BindRules.Active(rebind.State.RivalActive!) &&
                rebind.Initiative(false,-2)==4 && rebind.Initiative(true,-2)==4,
                $"{form} 幻魅先解旧束缚，寂灭走普通威力重新束缚，双方换宠均为4速");
            Check(rebind.Fork().Play(1761,1761).Rival.Hp[0]==0,
                $"{form} 重新束缚后双方同点寂灭，快的一方可先斩杀");
            for(int i=1;i<BindRules.Duration;i++)
            {
                rebind.Play(1763,i==BindRules.Duration-1?1438:1763);
                Check(rebind.Initiative(false,-2)==(i==BindRules.Duration-1?8:4),
                    $"{form} 束缚从重挂回合重新计时，第 {i} 个后续回合结束");
            }
            Check(sealRace.Fork().Play(1761,1763).Actions.Any(x=>x.Contains("转疗或反弹 999")),
                $"{form} 双束缚时娑罗先转疗，速度优势只用于同先手");
            Check(!sealRace.Tied && sealRace.Play(1761,1761) is {Finished:true,Mine.Hp:[>0],Rival.Hp:[0]} && !sealRace.Tied,
                $"{form} 双方能被束缚，同先手值时更快的一方先斩杀");
            var enhanced=Pair(flower with {Hp=400},duelRose);
            enhanced.State.RivalActive!.Stages[0]=2;
            var seal=enhanced.Play(1761,1438);
            Check(seal.Rival.Stages[0]==-2 && seal.Mine.Hp[0]>400,
                $"{form} 寂灭能倒置并回血");
            var reverse=Pair(flower,leo).Play(1763,3278);
            Check(reverse.Mine.Hp[0]==680 && reverse.Actions.Count(x=>x.StartsWith("转疗或反弹"))==3,$"{form} 娑罗转疗并反伤");
            var charm=Pair(flower,leo).Play(1762,3278);
            Check(charm.MineLoss<flowerHit.RivalLoss,$"{form} 幻魅削弱威力");
            var equal=flower with {Panel=new(300,340,450,350)};
            foreach(int ownMove in equal.Skills)
            foreach(int reply in duelRose.Skills)
            {
                var reference=Pair(equal with {Species=2378},duelRose).Play(ownMove,reply);
                var actual=Pair(equal,duelRose).Play(ownMove,reply);
                Check(actual.Mine.Hp.SequenceEqual(reference.Mine.Hp) && actual.Rival.Hp.SequenceEqual(reference.Rival.Hp) &&
                    actual.Mine.Pp.SequenceEqual(reference.Mine.Pp) && actual.Rival.Pp.SequenceEqual(reference.Rival.Pp) &&
                    actual.Mine.Stages.SequenceEqual(reference.Mine.Stages) && actual.Rival.Stages.SequenceEqual(reference.Rival.Stages) &&
                    actual.Mine.ControlLeft==reference.Mine.ControlLeft && actual.Rival.ControlLeft==reference.Rival.ControlLeft,
                    $"{form} 同面板对照三阶 {ownMove}/{reply}");
            }
        }
        var resources=new BattleSimulation(catalog,BattleLab.Load(new([], [rose,leo],[countPet,rose]),catalog),new("换防后撤",[]));
        resources.PrepareOutlook();
        double baseScore=resources.Score();
        var spent=resources.Fork();
        spent.State.RivalActive!.Hp=0;
        Check(spent.Score()>baseScore,"辅助仍然占用可行动席位，击倒有实际价值");
        double afterKo=spent.Score();
        spent.State.MyActive!.SetKnownPp(1,9);
        Check(spent.Score()<afterKo,"击倒对方后仍需计入消耗的PP");
        var lastSupport=Pair(rose,countPet);
        lastSupport.PrepareOutlook();
        lastSupport.State.RivalActive!.Hp=0;
        Check(lastSupport.Score()==100000,"最后一只辅助被击倒仍按胜局");
        var quickKill=new BattleSimulation(catalog,BattleLab.Load(new([], [rose with {Hp=280},leo],[countPet,rose]),catalog),new("轮尾威胁",[]));
        quickKill.PrepareOutlook();
        double danger=quickKill.Score();
        quickKill.State.RivalActive!.Hp=0;
        Check(quickKill.Score()>danger,"消除轮尾威胁有收益");
        var actualKill=quickKill.Fork();
        actualKill.State.RivalActive!.Hp=710;
        Check(actualKill.Play(1438,2637).Mine.Hp[0]==0,"轮尾仍可斩杀低血宠物");
        BattleSimulation AntiExpel(bool reversed)
        {
            var setup=BattleLab.Load(new([], [plain],[countPet with {Hp=1,MaxHp=710},rose],
                Weather:reversed?7:0,WeatherLeft:reversed?3:0),catalog);
            var probe=new BattleSimulation(catalog,setup,new("首回合防踢",[]));
            probe.PrepareOutlook();
            return probe;
        }
        var denied=AntiExpel(true);
        denied.Play(19,2635);
        Check(denied.State.RivalActive!.Died && !denied.State.RivalActive.Guards.Any(g=>g.Active) &&
            Math.Abs(denied.Score())<5000 && denied.Score()==denied.Fork().Score(),
            "抢先击倒阻止厄镜，非终局仍按实际局面估值");
        var choseOther=AntiExpel(true);
        choseOther.Play(19,2636);
        Check(choseOther.State.RivalActive!.Died && choseOther.Score()==denied.Score(),
            "同一击倒局面不因未执行的防踢指令额外得分");
        var granted=AntiExpel(false);
        granted.Play(19,2635);
        Check(granted.State.RivalActive!.Guards.Any(g=>g.Active),"先开出防踢保留实际保护");
        var lateDeny=AntiExpel(true);
        lateDeny.State.Round=1;
        lateDeny.Play(19,2635);
        Check(lateDeny.State.RivalActive!.Died && lateDeny.Score()==denied.Score(),"防踢阻断不依赖首回合特奖");
        var recovery=resources.Fork();
        recovery.State.MyActive!.Hp=130;
        recovery.Play(1763,2635);
        Check(recovery.State.MyActive.Hp>130,"对辅助使用回复技能按实际抬血结算");
        (double Delta,int Hp) HealingCredit(ushort hp,byte remaining,bool outlook=true)
        {
            var ally=new SimPet(3109,hp,[3069,3070,3071,3072],257,645,Pp:[remaining,0,4,4]);
            var board=BattleLab.Load(new([], [rose with {Hp=710},ally],[plain]),catalog);
            var trial=new BattleSimulation(catalog,board,new("后排回血",[]));
            if(outlook) trial.PrepareOutlook();
            var control=trial.Fork();
            control.State.MySpirits[1].Hp=645;
            control.Play(1763,247);
            control.State.MySpirits[1].Hp=hp;
            trial.Play(1763,247);
            int after=trial.State.MySpirits[1].Hp;
            double delta=trial.Score()-control.Score();
            trial.State.MySpirits[1].Hp=hp;
            Check(trial.Score()==control.Score(),"群疗被消耗后同状态同分");
            return (delta,after);
        }
        var easyHeal=HealingCredit(501,2);
        var noGuardHeal=HealingCredit(501,0);
        var lowHeal=HealingCredit(90,2);
        Check(easyHeal.Hp==643 && noGuardHeal.Hp==643 && lowHeal.Hp==232,"群疗照常结算血量");
        Check(easyHeal.Delta>0 && noGuardHeal.Delta>0 && lowHeal.Delta>0,"后排实收治疗保留价值");
        Check(HealingCredit(501,2,false).Delta==142 && HealingCredit(644,2,false).Delta==1 &&
            HealingCredit(645,2,false).Delta==0,"Zero 只计算实收血量，溢出无收益");
        SupplyChecks.Run(catalog,Check,plain,crystal);
        var weakBoard=Pair(rose with {Skills=[247,1762]},plain with {Speed=490}).State;
        weakBoard.Round=1;
        var unweakened=new BattleSimulation(catalog,weakBoard,new("无虚弱",[]));
        weakBoard.SimHistory=new(null,true,1,1,1762,false){Round=1};
        var weakened=new BattleSimulation(catalog,weakBoard,new("已挂虚弱",[]));
        Check(Math.Abs(weakened.Score()-unweakened.Score())<.001,"挂上虚弱不直接加分");
        Check(weakened.Play(247,19).MineLoss<unweakened.Play(247,19).MineLoss,"对手威力攻击直接兑现虚弱收益");
        var refundTrade=resources.Fork();
        refundTrade.Play(1761,2635);
        var stripped=refundTrade.Play(1762,2636);
        Check(stripped.Mine.Pp[2]<=5 && stripped.Mine.Pp[2]==refundTrade.State.MyActive!.KnownPpAt(2),
            "对面免控，幻魅只回一格又被追删，按结算后资源评估");
        var exchange=resources.Fork();
        exchange.Play(-2,2635);
        exchange.Play(3276,-2);
        exchange.Play(-1,1438);
        var reserve=exchange.State.MySpirits[1];
        Check(Enumerable.Range(0,4).Select(i=>reserve.KnownPpAt(i)).SequenceEqual(new byte?[]{4,8,8,9}) &&
            !reserve.Guards.Any(g=>g.Active) && exchange.Score()<baseScore,"开防后被换位虚弱，离场后丢续航不得分");
        var price=resources.Fork();
        double cost=price.Score();
        price.State.MySpirits[1].SetKnownPp(0,5);
        double guardCost=cost-price.Score();
        price.State.MySpirits[1].SetKnownPp(0,6);
        price.State.MySpirits[1].SetKnownPp(1,9);
        Check(guardCost>cost-price.Score() && Math.Abs(resources.Score()-cost)<.001,"防控回血单次成本比可替代攻击高，分支互不污染");
        var reset=Pair(leo,rose);
        var defender=reset.State.RivalActive!;
        defender.ImmuneDebuff=true; defender.Stages[0]=1; defender.Stages[1]=2; defender.Stages[2]=-2;
        Check(reset.Play(3277,1438).Rival.Stages.All(x=>x==0),"正等级和大于负等级和强制重置");
        var guarded=Pair(rose,countPet).Play(1761,2635);
        Check(guarded.Rival.Pp[0]==catalog.Skill(2635)!.PpMax-1,"免删槽仍扣主动耗费");
        var protection=new BattleSimulation(catalog,BattleLab.Load(new([], [leo,rose],[rose]),catalog),new("guard",[]));
        protection.Play(3276,1438);
        protection.State.MyActive!.Stages[1]=2;
        protection.Play(-2,1438);
        Check(protection.State.MySpirits[0].Stages[1]==2,"普通下场保留强化");
        Check(!protection.State.MySpirits[0].Guards.Any(g=>g.Active),"离场清防");
        var replacement=BattleLab.Load(new([], [rose,leo],[rose]),catalog);
        replacement.MyActive!.Hp=0;
        var replaceResult=TwoPlyBattleSearch.Search(new(catalog,replacement,new("replacement",[])),catalog);
        Check(replaceResult.Commands is [-2] && replaceResult.EvaluatedLeaves>16,"阵亡免费补位后再搜两轮");
        var choice=new BattleSearch(new(catalog,replacement,new("replacement-live",[])),catalog,default).Run(null,[-2],3);
        Check(choice.Move==-2 && choice.Depth==3,"补位后完整搜索三回合");
        var embedded = typeof(AdviceControl).Assembly.GetManifestResourceNames();
        foreach (uint species in new uint[] {3174,3366,2744,3109,3250,3443,2378,3305,3307,3229})
            Check(embedded.Contains($"Mimi.BattleTurnSkill.{species}") && embedded.Contains($"Mimi.BattleTurnSkill.reserve-{species}"),
                $"{species} 专精和可换入提示已嵌入微端");
        foreach (var (species, move) in new (uint, uint)[] {(3174,3278),(2744,2325),(3109,3072),(3305,3655),(3307,3671),
            (3229,3411),(3229,3412),(3229,3413),(3229,1033),(3229,614)})
            Check(ForumBattleRules.For(species).Moves.ContainsKey(move), $"{species} 专精保留技能 {move} 的论坛命中条件");
        foreach (uint id in new uint[] {1429,1762,1763,2206,2207,2208,2343,2345,2346,2397,2399,2590,2593,2796,2797,
            3022,3208,3209,3452,3453,3454,3455,3463,3465,3466,3650,3651,3744,3745,3746,3748,3810,3811,
            3812,3813,3814,1112,3008,3817,3907,3991,3993,3994,3995,3997,3998,3999,4000,4002,4003,4005})
            Check(BattleAccuracy.Lands(Rule(id),false,true,true),$"{id} 必中高于必闪");
        Check(Rule(456)==HitRule.Guaranteed && Rule(3071)==HitRule.Guaranteed,"流星群与琪花瑶草明确必中");
        foreach (uint id in new uint[] {1218,1438,1540,1768,2798,3072,3278,3464,3652,3670,3992,3996})
            Check(!BattleAccuracy.Lands(Rule(id),true,true,false),$"{id} 未中无效");
        foreach (uint id in new uint[] {1401,1761,2209,2344,2398,2799})
            Check(!BattleAccuracy.Lands(Rule(id),false,true,false) && BattleAccuracy.Lands(Rule(id),true,true,false),
                $"{id} 仅指定效果穿闪");
        Check(Rule(3747)==HitRule.Normal,"未装技能不算耗尽");
        b.SetKnownPp(1,0);
        Check(Rule(3747)==HitRule.Guaranteed,"对方实带槽耗尽，毫素必中");
        Check(BattleAccuracy.Rule(catalog.Skill(3813)!,a,b,0,continuation:true)==HitRule.Normal,"咏叹续段不沿用首段必中");
        a.FrostSwordQi=1;
        Check(Rule(4004)==HitRule.Normal,"剑气不能替代剑意");
        a.FrostSwordIntent=1;
        Check(Rule(4004)==HitRule.Guaranteed,"剑意使镇煞必中");
        Check(Rule(4001)==HitRule.Normal,"场下冰系不足");
        var ice = catalog.AllSpirits.Where(p=>p.Features.Contains(6)).Take(3).ToArray();
        for (int i=0;i<ice.Length;i++) seed.MySpirits.Add(new SpiritState {Id=ice[i].Id,Index=i+3,Hp=1});
        Check(Rule(4001)==HitRule.Guaranteed &&
            BattleAccuracy.Rule(catalog.Skill(4001)!,b,a,0,seed,catalog)==HitRule.Normal,"衔溟只数己方场下冰系");
        foreach(string text in new[]{"以下效果均在命中后生效。","若命中则追加伤害","命中率80%；","本技能MISS无任何效果。","命中条件：需命中对方"})
            Check(BattleAccuracy.FromDescription(text)==HitRule.Normal,text);
        Check(BattleAccuracy.FromDescription("威力非必中，效果必中。")==HitRule.GuaranteedEffects &&
            BattleAccuracy.FromDescription("先手时必中，命中后恐惧敌人。")==HitRule.Conditional,"必中附效和条件必中分开");
        Check(BattleAccuracy.FromDescription("删除对手全技能1PP。")==HitRule.Guaranteed &&
            BattleAccuracy.FromDescription("提升自身命中等级，闪避后手非必中技能。")==HitRule.Guaranteed &&
            BattleAccuracy.FromDescription("本技能命中后提升自身速度。")==HitRule.Normal &&
            BattleAccuracy.FromDescription("先手时必中。")==HitRule.Conditional,"无专精的技能依据自身命中条件判定");
        var trollState = BattleLab.Load(plan with {Mine=[troll]},catalog);
        TrollMirror.Check(catalog);
        VeilMirror.Check(catalog);
        DisMirror.Check(catalog);
        LunaMirror.Check(catalog);
        SimPet blade=new(2542,438,[1952,1955,1429,1953],355,Panel:new(391,310,190,288));
        var tradeState=BattleLab.Load(new([], [blade with {Skills=[1429,1952]},rose],
            [countPet with {Hp=250,Skills=[2637]}]),catalog);
        var tradeSim=new BattleSimulation(catalog,tradeState,new("exchange",[]));
        var rawBoard=AdviceBoard.Capture(tradeState,catalog,null);
        var riskBoard=rawBoard with {Simulation=new(tradeState,catalog),
            Forecast=rawBoard.Forecast! with {LethalBeforeMove=1<<1,SafeRecovery=1<<2}};
        Check(!riskBoard.StillLegal(riskBoard,1) && riskBoard.SearchLegal(riskBoard,1),
            "深搜可评估危险换子，普通建议仍使用原复核");
        Check(!riskBoard.SearchLegal(riskBoard with {Round=1},1) &&
            !riskBoard.SearchLegal(riskBoard with {AllowedSlots=[2]},1),"换子不能绕过回合和行动栏校验");
        var tradeEnd=tradeSim.Fork();
        var tradeTurn=tradeEnd.Play(1429,2637);
        Check(tradeEnd.State.MyActive!.Died && tradeEnd.State.RivalActive!.Died && tradeEnd.Score()==100000,
            "牺牲前台换掉敌方最后一宠按胜局计 "+tradeTurn);
        var winningTrade=new BattleSearch(tradeSim,catalog,default).Run(null,[1429,1952,-2],2);
        Check(winningTrade.Move==1429 && winningTrade.Floor>90000,"必胜换子优于保命");
        var lose=Pair(blade,countPet);
        var counter=Pair(blade,countPet with {Hp=250});
        counter.Play(1429,1132);
        Check(!counter.State.RivalActive!.Died && counter.Score()==-100000,"堕落治疗先出时反制换子");
        Check(lose.Fork().Play(1429,2635).Mine.Hp[0]==80,"血月复活不能算成自灭");
        lose.Play(1429,2637);
        Check(lose.Score()==-100000,"最后一宠无收益自灭按负局计");
        var mirrorCoverage=new BattleSimulation(catalog,BattleLab.Load(new([], [rose,countPet],[rose,countPet]),catalog),new("symmetry",[]));
        mirrorCoverage.PrepareOutlook();
        Check(Math.Abs(mirrorCoverage.Score())<.001 && mirrorCoverage.State.Round==0,"阵容评估镜像对称，不污染实战快照");
        var specialist=blade with {Skills=[1429],Pp=[2]};
        var spareBlade=blade with {Skills=[1097],Pp=[2]};
        var answerState=BattleLab.Load(new([], [specialist,spareBlade],[countPet with {Hp=250,Skills=[2637]}]),catalog);
        var answers=new BattleSimulation(catalog,answerState,new("coverage",[]));
        answers.PrepareOutlook();
        double Without(int index,bool exhausted)
        {
            var branch=answers.Fork();
            var member=branch.State.MySpirits[index];
            if(exhausted) member.SetKnownPp(0,0);
            else member.Hp=0;
            return branch.Score();
        }
        Check(Without(0,false)<Without(1,false) && Without(0,true)<Without(1,true),
            "相同血量和PP下，失去唯一能收掉对方的宠物或其最后一槽代价更高");
        Check(AdviceActionGate.Resolve(sleep.State,1)==null && AdviceActionGate.Resolve(sleep.State,-2)==null,
            "已硬控时联动不能提交技能或换宠");
        var bladeState=BattleLab.Load(new([], [blade],[blade with {Speed=323,Panel=new(430,310,190,288)}]),catalog);
        foreach (int reply in new[]{1955,1429,1953})
        {
            var duel=new BattleSimulation(catalog,bladeState,new("刀妹",[]));
            Check(duel.Play(1953,1952) is {Rival.Pp:[0,4,8,8],Rival.Shield:78},"开朗半月起手");
            Check(duel.Play(1952,1953) is {Mine.Pp:[0,4,8,8],Rival.Pp:[0,4,8,7]},"保住14出招");
            var turn=duel.Play(1955,reply);
            Check(turn.Rival.Pp[3]==(reply==1953?2:3) && turn.Actions.Any(x=>x.Contains("定删1953")),"12删最近半月");
            if(reply==1429) Check(turn is {Mine.Hp:[262],Rival.Hp:[230]},"天魔自伤扣盾与血月");
            if(reply==1955) Check(turn.Mine.Pp[1]==0,"慢方12反删快方刚用的12");
        }
        var repeat=new BattleSimulation(catalog,bladeState,new("三动",[]));
        repeat.Play(1952,1952);repeat.Play(1953,1953);repeat.Play(1953,1953);
        Check(repeat.Play(1953,1953) is {Mine.Pp:[0,0,4,1],Rival.Pp:[1,0,4,1]},"快方刚回圆月被后手再删");
        Check(BattleAccuracy.Rule(catalog.Skill(1953)!,bladeState.MyActive!,bladeState.RivalActive!,0)==HitRule.Guaranteed,
            "半月默认必中");
        NewMoonChecks.Run(catalog,Check);
        DragonflyStorageChecks.Run(catalog,Check);
        DragonflyShieldChecks.Run(catalog,Check);
        FallenTreatmentChecks.Run(catalog,Check);
        DragonflyChaiChecks.Run(catalog,Check);
        DragonflyTurnChecks.Run(catalog,Check);
        SherRegressionChecks.Run(catalog,Check);
        LiesRegressionChecks.Run(catalog,Check);
        SunRegressionChecks.Run(catalog,Check);
        SnowRegressionChecks.Run(catalog,Check);

        SimPet dis=new(3406,554,[3907,3908,2399,1112],204,Talent:75,Panel:new(421,301,292,266));
        SimPet train=new(3366,526,[3817,3819,3818,3008],247,Talent:120,Panel:new(449,307,238,282));
        var flyer=new SimPet(3305,599,[3653,3654,3655,1457],350,649);
        BattleState ExpelBoard(bool own=true)
        {
            SimPet[] attacker=[flyer,rose];
            SimPet[] defender=[plain,parr,rose];
            var board=BattleLab.Load(new([],own?attacker:defender,own?defender:attacker),catalog);
            var target=(own?board.RivalActive:board.MyActive)!;
            target.FieldStatusKnown=target.ImmuneDebuff=true;
            target.ImmuneStatus=32768;
            return board;
        }
        var expulsion=ExpelBoard();
        var dice=new BattleSimulation(catalog,expulsion,new("随机驱逐",[]));
        var firstRoll=dice.Fork();
        firstRoll.ExpelRoll=0;
        var secondRoll=dice.Fork();
        secondRoll.ExpelRoll=BattleSimulation.ExpelRange;
        Check(firstRoll.Play(1457,247).Rival.Active==2 && secondRoll.Play(1457,247).Rival.Active==3,
            "同一局面随机驱逐覆盖不同替补");
        var savedGuard=ExpelBoard();
        savedGuard.RivalSpirits.Add(BattleLab.Load(new([], [plain,parr,rose,countPet],[flyer]),catalog).MySpirits[3]);
        var guardCast=new SimEvent(null,false,4,1,2635,false){Round=1};
        savedGuard.SimHistory=new(guardCast,false,4,1,-1,false){Round=2};
        var restoredGuard=new BattleSimulation(catalog,savedGuard,new("防踢换下",[]));
        Check(restoredGuard.State.RivalSpirits.All(p=>p.ImmuneExpel) &&
            savedGuard.RivalSpirits.All(p=>!p.ImmuneExpel) && restoredGuard.Play(1457,247).Rival.Active==1,
            "换下后免驱逐图标延迟，按本局厄镜历史恢复，不改原快照");
        var expiredGuard=guardCast;
        for(int round=2;round<=7;round++)expiredGuard=new(expiredGuard,false,4,1,2636,false){Round=(uint)round};
        savedGuard.SimHistory=new(expiredGuard,false,4,1,-1,false){Round=8};
        Check(new BattleSimulation(catalog,savedGuard,new("厄镜到期",[])).Play(1457,247).Rival.Active!=1,
            "完整六次行动后离场不补发免驱逐");
        var covered=new BattleSimulation(catalog,BattleLab.Load(new([], [countPet,plain,rose],[flyer,parr]),catalog),new("厄镜转场",[]));
        covered.Play(2635,3653);
        covered.Play(-2,-2);
        var vulnerable=covered.Fork();
        foreach(var pet in vulnerable.State.MySpirits)pet.ImmuneExpel=false;
        Check(covered.State.MySpirits.All(p=>p.ImmuneExpel) && covered.Score()-vulnerable.Score()==80,
            "无需 CUDA 对位表即可计入后排驱逐威胁下的一次全队防踢价值");
        covered.State.RivalSpirits[0].SetKnownPp(3,0);
        vulnerable.State.RivalSpirits[0].SetKnownPp(3,0);
        Check(covered.Score()==vulnerable.Score(),"旅途耗尽后不虚计防踢收益");
        expulsion.MyActive!.GetOrCreateGuard(3653).SetDuration(4);
        var journey=new BattleSimulation(catalog,expulsion,new("单向驱逐",[],ExpelChoice:1));
        var expelled=journey.Play(1457,247);
        Check(expelled is {Mine.Active:1,Rival.Active:3,Mine.Guards:[3],Rival.Hp:[575,720,452]} &&
            expelled.Mine.Pp[3]==4 && expelled.Rival.Skills[1]==1761 && expelled.Rival.Pp[1]==10 &&
            journey.State.RivalSpirits[0].KnownPpAt(0)==catalog.Skill(247)!.PpMax-1,
            "迷之旅途只驱逐目标，施法者保留防控，双方独立扣PP");
        Check(expelled.Mine.Hp[0]==flyer.Hp && !expelled.Actions.Any(x=>x.StartsWith("敌"+catalog.Skill(247)!.Name)),
            "迷之旅途驱逐成功后不再执行被驱逐宠物的后手技能");
        Check(journey.Play(3653,1762) is {Mine.Active:1,Rival.Active:3} &&
            journey.State.RivalSpirits[0].KnownPpAt(0)==catalog.Skill(247)!.PpMax-1,
            "驱逐后按新前台技能结算，不重复换宠或串PP");
        Check(new BattleSimulation(catalog,ExpelBoard(false),new("反向",[])).Play(247,1457)
            is {Mine.Active:2,Rival.Active:1}, "我方被驱逐不带走对方");
        var immuneBoard=ExpelBoard();
        immuneBoard.RivalActive!.ImmuneExpel=true;
        var immuneJourney=new BattleSimulation(catalog,immuneBoard,new("免驱",[])).Play(1457,247);
        Check(immuneJourney is {Mine.Active:1,Rival.Active:1} &&
            immuneJourney.Actions.Any(x=>x.StartsWith("敌"+catalog.Skill(247)!.Name)),
            "免驱不换任一方且保留后手出招，另判命中");
        var earlGuard=ExpelBoard();
        earlGuard.RivalActive!.GetOrCreateGuard(2635).SetDuration(3);
        var noKick=new BattleSimulation(catalog,earlGuard,new("厄镜免驱",[])).Play(1457,247);
        Check(noKick.Rival.Active==1 && noKick.Actions.Any(x=>x.StartsWith("敌"+catalog.Skill(247)!.Name)),
            "厄镜生效时免驱逐标志尚未更新也保留后手出招");
        var lastBoard=ExpelBoard();
        lastBoard.RivalSpirits.RemoveRange(1,2);
        Check(new BattleSimulation(catalog,lastBoard,new("独宠",[])).Play(1457,247)
            is {Mine.Active:1,Rival.Active:1},"无替补不能驱逐");
        var fatalBoard=ExpelBoard();
        fatalBoard.RivalActive!.Hp=125;
        var fatalJourney=new BattleSimulation(catalog,fatalBoard,new("固伤致死",[]));
        Check(fatalJourney.Play(1457,247) is {Mine.Active:1,Rival.Active:1,Rival.Hp:[0,720,452]} &&
            fatalJourney.Play(0,-3) is {Mine.Active:1,Rival.Active:3},"固伤击杀按阵亡补位");
        var leftJourney=new BattleSimulation(catalog,ExpelBoard(),new("原目标离场",[]));
        Check(leftJourney.Play(1457,-3) is {Mine.Active:1,Rival.Active:3} &&
            leftJourney.Play(3653,-1) is {Mine.Active:1,Rival.Active:1},"驱逐标记不跟随替补或留到返场");
        var veilBoard=BattleLab.Load(new([], [train with {Pp=[1,0,5,5]},plain,rose],
            [plain,parr,rose,delora with {Hp=452}]),catalog);
        var blockedVeil=new BattleSimulation(catalog,BattleLab.Load(new([], [train with {Pp=[1,0,5,5]},plain,rose],
            [countPet,parr,rose]),catalog),new("厄镜挡避匿",[],ExpelChoice:1));
        Check(blockedVeil.Play(3817,2635) is {Mine.Active:3,Rival.Active:1} &&
            blockedVeil.State.MySpirits[0].KnownPpAt(0)==1,"厄镜只挡受保护一侧，避匿仍回补");
        blockedVeil.Play(-1,-2);
        Check(blockedVeil.VeilNote().Contains("已用1/2") && blockedVeil.State.RivalSpirits.All(p=>p.ImmuneExpel),
            "避匿返场仍计一次，伯爵换下后全队免驱");
        Check(new BattleSimulation(catalog,veilBoard,new("避匿",[],ExpelChoice:1)).Play(3817,247)
            is {Mine.Active:3,Rival.Active:3},"避匿仍双向驱逐，己方随机，对方最残并列靠左");
        veilBoard.RivalActive!.ImmuneExpel=true;
        Check(new BattleSimulation(catalog,veilBoard,new("避匿单免",[])).Play(3817,247)
            is {Mine.Active:2,Rival.Active:1},"避匿逐侧检查免驱");
        var boundTeam=BattleLab.Load(new([], [lowRose with {Hp=100},delora with {Hp=200}],
            [caught,train]),catalog);
        boundTeam.Round=2;
        boundTeam.RivalActive!.Buffs.Add(new BuffInfo(13,1,0));
        Check(Decide(boundTeam) is {Searched:true,Slot:2},"双方有后排且毒后低血仍能先手寂灭击杀束缚目标");
        var counterBoard=BattleLab.Load(new([], [train],[train]),catalog);
        counterBoard.Round=4;
        counterBoard.RivalActive!.Hp=350;
        counterBoard.SimHistory=new(null,true,1,1,3008,false){Round=4,CounterAfterDamage=true};
        var counterHeal=new BattleSimulation(catalog,counterBoard,new("倒疗",[])).Play(3817,3817);
        counterBoard.SimHistory=null;
        var normalHeal=new BattleSimulation(catalog,counterBoard,new("无倒疗",[])).Play(3817,3817);
        Check(counterHeal.Rival.Hp[0]<350 && normalHeal.Rival.Hp[0]>350,"独妙后手承伤倒疗跨回合恢复");
        var lateState=BattleLab.Load(new([], [plain,rose],[train with {Pp=[1,0,3,5]},plain]),catalog);
        lateState.RivalActive!.ImmuneExpel=true;
        var castOne=new SimEvent(null,false,1,1,3008,false){Round=56};
        var kickOne=new SimEvent(castOne,true,1,1,-2,false){Round=56,ForcedExit=true};
        lateState.SimHistory=new(kickOne,true,1,1,-2,false){Round=56,ForcedExit=true};
        Check(new BattleSimulation(catalog,lateState,new("一次退场",[])).Play(247,3817)
            is {Mine.Active:2,Rival.Active:1},"同轮重复退场只消耗一次避匿");
        var endExit=new BattleSimulation(catalog,lateState,new("回合结束驱逐",[]));
        var lateCast=endExit.Play(247,3817);
        Check(lateCast.Mine.Active==2 && lateCast.Actions.Any(x=>x.Contains("风之保护")) &&
            endExit.State.MySpirits[0].KnownPpAt(0)==catalog.Skill(247)!.PpMax-1 &&
            endExit.State.MySpirits[0].Stages[4]>0,"避匿先手仍要结算后手技能，再驱逐");
        var castTwo=new SimEvent(lateState.SimHistory,false,1,2,3817,false){Round=61};
        lateState.SimHistory=new(castTwo,true,2,1,-1,false){Round=61,ForcedExit=true};
        Check(new BattleSimulation(catalog,lateState,new("两次退场",[])).Play(247,3817)
            is {Mine.Active:1,Rival.Active:1,Rival.Pp:[0,0,3,5]},"两次避匿后不再错误回PP和驱逐");
        var rollBoard=BattleLab.Load(new([], [plain,rose],[train with {Skills=[247,3819,3818,19],Pp=[3,0,1,5]},plain]),catalog);
        rollBoard.RivalActive!.ImmuneExpel=true;
        var cases=new BattleSimulation(catalog,rollBoard,new("随机补槽",[]));
        var kickRoll=cases.Fork();
        var stayRoll=cases.Fork();
        stayRoll.RefundCase=8;
        Check(kickRoll.Play(247,3818).Mine.Active==2 && kickRoll.RefundMask==12 &&
            stayRoll.Play(247,3818).Mine.Active==1,"补空与未补空两类结果均纳入当前回合");
        foreach(int depth in new[]{2,3})
        {
            double worst=Enumerable.Range(0,4).Select(k=>new BattleSearch(new(catalog,rollBoard,
                new("指定回补",[],RivalDraws:[k])),catalog,default).Run(null,[247],depth).Value).Min();
            double actual=new BattleSearch(cases,catalog,default).Run(null,[247],depth).Value;
            Check(Math.Abs(actual-worst)<.01,
                $"避匿回补四槽逐项复核深度{depth} {actual}/{worst}");
        }
        var wand=flyer with {Skills=[3653,2132,3655,1457]};
        var wandDuel=Pair(wand,plain);
        wandDuel.State.RivalActive!.Stages[3]=4;
        var wandHit=wandDuel.Play(2132,247);
        Check(wandHit.Mine.Stages[2]==1 && wandHit.Rival.Stages[3]==4 &&
            wandHit.Rival.Hp[0]==Pair(wand,plain).Play(2132,247).Rival.Hp[0],"异象巫杖先手忽略魔抗等级，保留原强化");
        var dualMark=Pair(train,plain).State;
        dualMark.MyActive!.HealingRate=110;
        dualMark.MyActive.TalentDisplayMarks["veil_fog"]=new("veil_fog","雾灵",null,true,"雾灵");
        var markSim=new BattleSimulation(catalog,dualMark,new("按微端标记",[]));
        Check(VeilRules.Marks(markSim.State.MyActive!)==1 && VeilRules.Marks(dualMark.MyActive)==1,
            "增疗110不能给单雾补仗剑");
        var hitPacket=new AttackResInfo {OffenseId=1,DefenseId=2,DefenseIndex=1,SkillType=1,SkillId=19};
        hitPacket.AttackAffects.Add(new AttackAffect { Id=2,Index=1,HpVar=new(1,-60,340) });
        Check(DuelReading.CleanHit(hitPacket)==60,"实战读单次扣血");
        hitPacket.IsShaut=true;
        Check(DuelReading.CleanHit(hitPacket)==0,"随机暴击不能写成普通伤害");
        hitPacket.IsShaut=false;
        hitPacket.AttackAffects.Add(new AttackAffect { Id=2,Index=1,HpVar=new(1,-20,320) });
        Check(DuelReading.CleanHit(hitPacket)==0,"固伤与多段不能写成单次威力");
        var evidenceState=Pair(plain with {Speed=450},plain).State;
        evidenceState.Round=2;
        evidenceState.RivalActive!.OwnPanelSpeed=null;
        BattleSimulation WithHistory(SimEvent? e)
        {
            evidenceState.SimHistory=e;
            return new(catalog,evidenceState,new("实战校正",[]));
        }
        var baseHit=WithHistory(null).Play(19,247).RivalLoss;
        var sample=new SimEvent(null,true,1,1,19,false){Round=2,Reading=DuelReading.Capture(evidenceState),DirectHit=baseHit+6};
        var priorHit=new SimEvent(sample,false,1,1,247,false){Round=2};
        Check(WithHistory(priorHit).Fork().Play(19,247).RivalLoss==baseHit+3,"同对位同招普通伤害用上轮干净实测收窄");
        Check(WithHistory(new(priorHit,true,1,1,-2,false){Round=2}).Play(19,247).RivalLoss==baseHit,
            "离场使旧对位伤害样本失效");
        var fastEnemy=new SimEvent(null,false,1,1,247,false){Round=2,Reading=DuelReading.Capture(evidenceState)};
        var race=WithHistory(new(fastEnemy,true,1,1,19,false){Round=2});
        race.Play(19,247);
        Check(race.Tied,"实战先后手与估速矛盾时两种顺序都要算");
        var fogState=Pair(rose with {Hp=710},train).State;
        fogState.Round=3;
        fogState.RivalActive!.HealingRate=50;
        fogState.RivalActive.TalentDisplayMarks["veil_fog"]=new("veil_fog","雾灵",null,true,"雾灵");
        int LateRisk(bool last)
        {
            SimEvent? history=null;
            for(uint n=1;n<=3;n++)
            {
                var cast=new SimEvent(history,true,1,1,1438,false){Round=n};
                history=new(cast,false,1,1,3818,false){Round=n,Critical=n<3 || last};
            }
            fogState.SimHistory=history;
            return new BattleSimulation(catalog,fogState,new("校正暴击",[])).Play(1438,3818).MineLoss;
        }
        Check(LateRisk(true)==LateRisk(false),"实暴次数不替代仗剑标记");
        var chainCast=Pair(train,plain).Play(3818,247);
        var noRefund=train with {Talent=0};
        var prisonRun=Pair(noRefund,plain with {Hp=3000,MaxHp=3000});
        var noPrisonRun=Pair(noRefund,plain with {Hp=3000,MaxHp=3000});
        prisonRun.State.MyActive!.GetOrCreateGuard(3817).SetDuration(2);
        var boostedChain=prisonRun.Play(3818,247);
        var ordinaryChain=noPrisonRun.Play(3818,247);
        Check(boostedChain.Mine.Pp[2]==ordinaryChain.Mine.Pp[2]-1 &&
            boostedChain.Rival.Hp[0]<ordinaryChain.Rival.Hp[0],"囚界下主动机械威力技能加威力且额外扣一PP");
        Check(VeilRules.PrisonRelation(-1,3,true)==0 && VeilRules.PrisonRelation(1,3,true)==1 &&
            VeilRules.PrisonRelation(-1,2,true)==-1 && VeilRules.PrisonRelation(-1,3,false)==-1,
            "双标囚界只消除抵抗，单标或防控结束后保留抵抗");
        var prisonDamage=new DuelAction{Id=3818,Slot=0,Level=100,First=true,Offense=400,Defense=400,
            Prison=true,ExternalVeil=true,Power=120,Rate=1,Relation=.75,Roll=1,MaxHp=1000,EnemyMax=1000};
        var prisoner=new DuelPet{Hp=1000,Guard=2,Marks=3};
        var guardedVictim=new DuelPet{Hp=1000};
        int noField=0;
        prisonDamage.Resolve(ref prisoner,ref guardedVictim,ref noField);
        Check(prisonDamage.Damage==BattleDamageCalculator.Power(100,150,400,400,0,0,.75*1.43)!.Value.Max,
            "囚界双标消除抵抗后保留场地减伤");
        Check(prisonDamage.Fixed==VeilRules.ChainFixed(prisonDamage.Damage) &&
            VeilRules.ChainPowerRate(3818,false)==1 && VeilRules.ChainPowerRate(3008,true)==1 &&
            VeilRules.ChainPowerRate(3819,true)==1,"烙轨链仅囚界内校准威力，不直接放大固伤或其他技能");
        foreach(var (defense,chainHit) in new[]{(458,700),(467,588)})
        {
            int ChainAt(double roll)
            {
                var hit=new DuelAction{Id=3818,Level=100,Offense=610,Defense=defense,Power=120,
                    Prison=true,ExternalVeil=true,Rate=1,Relation=1,Roll=roll,Crit=2,MaxHp=1000,EnemyMax=1000};
                var attacker=new DuelPet{Hp=1000,Attack=1,Guard=2,Marks=VeilRules.Blade};
                var victim=new DuelPet{Hp=1000};
                int field=0;
                hit.Resolve(ref attacker,ref victim,ref field);
                return hit.Damage;
            }
            Check(ChainAt(0)<=chainHit && ChainAt(1)>=chainHit,$"满攻恶灵后手暴击覆盖物防{defense}的实测威力段{chainHit}");
        }
        int physicalHit=int.Parse(chainCast.Actions.First(s=>s.StartsWith("扣"))[1..]);
        Check(chainCast.Rival.Hp[0]==plain.Hp-physicalHit-VeilRules.ChainFixed(physicalHit),"烙轨链追固按威力扣血后的已损计算");
        var bladeSeed=BattleLab.Load(new([], [train,plain],[plain]),catalog);
        VeilRules.SetMarks(bladeSeed.MyActive!,VeilRules.Blade|VeilRules.Fog);
        var bladeSim=new BattleSimulation(catalog,bladeSeed,new SimLine("双标",[],MissMine:[1]){ReplayFirst=false});
        Check(bladeSim.Initiative(true,3818)==7,"烙轨链有仗剑降先手");
        var bladeTurn=bladeSim.Play(3818,247);
        Check(bladeTurn.Actions.Contains($"扣{2*physicalHit}") && VeilRules.Marks(bladeSim.State.MyActive!)==VeilRules.Fog &&
            bladeTurn.Rival.Pp[1]==chainCast.Rival.Pp[1]-1,$"仗剑必中后手暴击再结算雾灵群删 {bladeTurn}");
        bladeSim.Play(-2,247);
        Check(VeilRules.Marks(bladeSim.State.MySpirits[0])==0,"换下清除恶灵标记");
        BattleSimulation.Turn ChainAgainstDefense(bool immune)
        {
            var sim=Pair(train,plain);
            var target=sim.State.RivalActive!;
            target.ImmuneDebuff=immune;
            target.Stages[1]=2;
            return sim.Play(3818,247);
        }
        var resisted=ChainAgainstDefense(true);
        var chainReset=ChainAgainstDefense(false);
        Check(resisted.Rival.Stages[1]==2 && resisted.Rival.Hp[0]>chainReset.Rival.Hp[0] &&
            resisted.Rival.Pp[0]==chainReset.Rival.Pp[0]-2,"烙轨链普通重置受免疫负面阻挡，保留物防并改删当回合技能");
        Check(chainReset.Rival.Stages[1]==0 && chainReset.Rival.Hp[0]==chainCast.Rival.Hp[0],
            "无免疫时烙轨链先重置物防再算威力与固伤");
        var mirrorClaw=Pair(caught,leo);
        mirrorClaw.State.RivalActive!.GetOrCreateGuard(3276).SetDuration(3);
        var claws=mirrorClaw.Play(3279,3277).Actions.Where(s=>s.StartsWith("扣")).Take(4).ToArray();
        Check(claws.Length==4 && claws.Skip(1).Distinct().Count()==1 && int.Parse(claws[1][1..])>int.Parse(claws[0][1..]),
            "孤爪只减第一段威力，后续三段固伤各自结算");
        BattleSimulation Duel(SimPet p,ushort faster,SimLine? line=null) =>
            new(catalog,BattleLab.Load(new([], [p],[p with {Speed=faster}]),catalog),line??new("互点",[]));
        var d=Duel(dis,232,new("锁定穿闪",[],MissMine:[2]));
        var start=d.Play(3907,3907);
        Check(start is {Field:13,FieldLeft:6,Mine.Hp:[554],Rival.Hp:[500]},"互贪后手补满并刷新六回合血月");
        Check(d.Play(3908,3908) is {Mine.Hp:[411],Rival.Hp:[328],Mine.Pp:[8,6,10,5],Rival.Pp:[8,6,10,5]},
            "锁定巨口穿闪与双方定删");
        Check(d.Play(2399,3908) is {Mine.Pp:[8,6,5,5],Rival.Pp:[6,2,8,4]},"迪斯慢呼啸保巨口");
        Check(AdviceBoard.Project(d.State.MyActive!,true,catalog,d.State.Round).Growth?.Contains("饱食度")==true,"迪斯饱食度送入建议");
        var delayedMoon=Duel(dis,232);
        delayedMoon.Play(3907,3907);
        Check(delayedMoon.Play(1112,3908) is {Field:0,Mine.Pp:[7,11,10,0]},"吞月清场且被删空");
        Check(delayedMoon.Play(3907,3907) is {Field:13,Mine.Pp:[7,11,10,0]},"吞月续段不再清场耗PP");
        var v=Duel(train,275,new("我剑敌雾",[],MineDraws:[1],RivalDraws:[0]));
        Check(v.Play(3817,3817) is {Field:13,FieldLeft:7,Mine.Guards:[7],Rival.Guards:[4]},"列车长囚界先后与血月");
        Check(v.Play(3008,3008) is {Mine.Hp:[526], Rival.Hp:[324],Mine.Pp:[6,10,15,8]},"慢独妙补差");
        Check(v.Play(3008,3008) is {Mine.Hp:[416],Rival.Hp:[0]},"倒疗压回复后独妙收尾");
        BattleSimulation DoubleMarkCounter(SimPet general)
        {
            var sim=Duel(general,275,new("双标反制",[],MineDraws:[1],RivalDraws:[0,1,0,1],RivalDrops:[0,0,112,0]));
            sim.Play(3817,3817);
            sim.Play(3008,3817);
            return sim;
        }
        var chainKnockout=DoubleMarkCounter(train).Play(3008,3818);
        Check(chainKnockout.Mine.Hp[0]==0 && chainKnockout.Actions.Contains("威力430 固伤135"),"双标囚界烙轨链击败526精力目标");
        var bad=DoubleMarkCounter(train with {Hp=656,MaxHp=656});
        var afterChain=bad.Play(3008,3818);
        Check(afterChain.Mine.Hp[0]==91 && bad.Play(3008,3819).Mine.Hp[0]==0,
            $"双标烙轨转骸灵反例 {afterChain}");
        SkillMechanicsChecks.Run(catalog,Check,train,plain,caught,lowRose);
        var speedRisk=BattleLab.Load(new([], [dis],[train]),catalog);
        Check(AdviceControl.Evaluate(speedRisk,catalog) is {GuardSlot:1, PriorityThreat:"11速恐惧"} &&
            BattleForecast.Build(speedRisk,catalog).Incoming.Contains("9或11速"),"骸灵按最快分支防控");
        foreach (bool strategy in new[]{false,true})
        {
            string rules=CodexBattleAdvisor.Prompt(AdviceBoard.Capture(speedRisk,catalog,null),strategy);
            Check(rules.Contains("拦截消耗") && rules.Contains("列车长勇敢零速") && rules.Contains("通用幽灵魔法") &&
                rules.Contains("首回合先升物攻"),"双路加载两只专精与通用技");
        }

        var intercept = BattleLab.Load(plan with {Rival=[troll]},catalog);
        bool HasIntercept() => AdviceMatchup.Describe(intercept,catalog)?.Contains("11拦截")==true;
        intercept.RivalActive!.Stages[2]=1;
        Check(!HasIntercept(),"单项一级不能清强拦截");
        intercept.RivalActive.Stages[2]=3;
        Check(HasIntercept() && AdviceMatchup.Describe(intercept,catalog)!.Contains("8速前"),"后排巨魔拦截先查换前风险");
        intercept.MyActive!.Hp=0;
        Check(AdviceMatchup.Describe(intercept,catalog)!.Contains("补位后"),"阵亡补位与主动换入分开");
        intercept.MyActiveIndex=2;
        Check(HasIntercept(),"巨魔上场后继续核对先手清强");
        intercept.MyActive!.SetKnownPp(1,0);
        Check(!HasIntercept(),"浴火已空不提示拦截");
        var passive = trollState.MyActive!;
        Check(AdviceControl.Immune(passive,7,0) && AdviceControl.Immune(passive,10,0) &&
            !AdviceControl.Immune(passive,1,0),"携招魂被动免混乱和诅咒，不免睡眠");
        var twin = passive.Copy();
        twin.FieldStatusKnown = true;
        twin.ImmuneStatus = 0;
        Check(AdviceControl.Immune(twin,7,0) && AdviceControl.Immune(twin,10,0) &&
            MirrorPp.Describe(passive,twin,catalog,16).Contains("挡暴晒") &&
            MirrorPp.Describe(passive,twin,catalog,1).Contains("先动也吃增伤"),"内战招魂被动与场地");
        foreach (int id in new[] {3993,3994,3995,3996})
        {
            var trial = new BattleSimulation(catalog,trollState,new("旧闪避",[]),priorColdHit:true).Play(id,2398);
            Check((trial.RivalLoss>0)==(id!=3996),$"巨魔技能 {id} 与寒音闪避");
        }
        Check(AdviceMatchup.HitRisk(trollState,catalog.Skill(3996)!,catalog)!=null &&
            AdviceMatchup.HitRisk(trollState,catalog.Skill(3994)!,catalog)==null,"巨魔与水晶共用闪避风险判定");
        Console.WriteLine($"对战模拟框架 {count} 项通过");
    }
}

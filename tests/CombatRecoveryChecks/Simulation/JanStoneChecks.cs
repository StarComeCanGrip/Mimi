using MxClient.Core.Combat;

internal static class JanStoneChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool,string> check)
    {
        SimPet idle=new(3229,2500,[551,1097],180);
        BattleSimulation Game(SimPet pet, Action<BattleState>? setup=null,
            SimPet? back=null, SimPet? opponent=null)
        {
            var board=BattleLab.Load(new([],back==null?[pet]:[pet,back],[opponent??idle]),catalog);
            setup?.Invoke(board);
            return new(catalog,board,new("January stone mechanics",[]) { ReplayFirst=true });
        }

        var medicine=Game(new(2579,400,[2343,2344,2345,2346],300,1000,21),
            s=>s.MyActive!.Stages[2]=2).Play(2343,1097);
        check(medicine.Mine.Stages[2]==0 && medicine.Mine.Hp[0]>400,"Fire Fiend talent clears its stages after using the guard");

        var jade=Game(new(3149,800,[3216,3217,3218,1400],300,1000,65)).Play(3217,1097);
        check(jade.Mine.Stages[2]>0 && jade.Mine.Pp[1]==catalog.Skill(3217)!.PpMax-2 &&
            jade.Rival.Hp[0]<2500,"Jade elder gains magic attack on a new target and spends double PP going first");

        var entryBoard=BattleLab.Load(new([],[idle with {Hp=0,MaxHp=2500},idle],
            [new(3149,1,[3216,3217,3218,1400],300,1000,65),idle]),catalog);
        var entry=new BattleSimulation(catalog,entryBoard,new("补位引起二次阵亡",[]));
        check(!entry.Advance(-2,0) && entry.LegalActions(false) is [-2] &&
            entry.LegalActions(true) is [0] && !entry.Advance(0,-2) && entry.SimulatedTurns==0,
            "紫玉长老在对手补位时阵亡，下一步单独补位且不消耗自然回合");

        var ruby=Game(new(3170,500,[3259,3260,3261,1448],300,1000,69));
        var sun=ruby.Play(3261,1097);
        var meteor=ruby.Play(3260,1097);
        check(sun.Field==1 && meteor.Field==18,"Ruby's baton and score convert sunlight into meteor weather");

        var rubyGuard=Game(new(3170,2000,[3259,3260,3261,1448],300,2000,69),
            back:idle,opponent:new(2862,2000,[2638,2640,2195,2639],372,Talent:31));
        var reduced=rubyGuard.Play(3259,2638);
        check(reduced.Mine.Stages[1]==-1 && reduced.Mine.Hp[1]==2500 && !rubyGuard.State.MyActive!.ImmuneDebuff,
            "号令回响后电浆雨能降防，后排不受波及");
        var renewed=rubyGuard.Play(3259,2640);
        check(renewed.Mine.Stages[1]==0 && renewed.Mine.Stages[0]==0,"再次开号令回响先净化负面");

        var armor=Game(new(3205,180,[3363,3143,3364,3365],300,1000,57));
        var guard=armor.Play(3363,1097);
        check(guard.Field==18 && guard.Mine.Shield>0 && guard.Mine.Hp[0]>180,
            "Armadillo's armor raises a shield and restores HP at the low-health threshold");

        SimPet lizard=new(3299,400,[3647,3648,3649,3297],300,1000,52);
        var lowShot=Game(lizard);
        var highShot=lowShot.Fork();
        lowShot.SkillRoll=400*15;
        highShot.SkillRoll=15;
        check(highShot.Play(3649,551).RivalLoss-lowShot.Play(3649,551).RivalLoss==15,
            "射石饮羽取己方独立的10至25点随机值，双方不共用同一掷值");
        var hunter=Game(lizard,opponent:idle with {Shield=120});
        hunter.Play(3647,1097);
        var strike=hunter.Play(3649,1097);
        check(strike.Rival.Shield==0 && strike.Mine.Stages[0]>0,
            "Hard Skin hunting guard enables status moves to break opposing shields");

        SimPet arrowUser = lizard with { Skills=[3647,3648,3649,1916], Panel=new(360,350,350,350) };
        SimPet dummy = new(2378,5000,[23,1442,247,1305],200,5127,Panel:new(350,350,350,350));
        var empty = Game(arrowUser,opponent:dummy);
        empty.Play(3647,23);
        check(empty.Play(3649,23).Mine.Shield==80,"狩猎本能没有承伤时仍有80点记录下限");
        var absorbed = Game(arrowUser with {Shield=100},opponent:dummy with {Shield=500});
        var blocked = absorbed.Play(3647,1442);
        check(blocked.Mine.Shield==0 && blocked.Mine.Stages[4]==-1 && blocked.Mine.Hp[0]>400,
            "坚硬皮肤将200固伤减到100，扣盾也触发降速");
        var snapshot=absorbed.State.Copy();
        SimEvent.Append(snapshot,true,1,3647,target:1,round:1,huntShieldLoss:100);
        var restored=new BattleSimulation(catalog,snapshot,new("恢复",[]){ReplayFirst=true});
        check(restored.Play(3649,23).Mine.Shield==100,"从狩猎本能快照还原100盾损");
        SimEvent.Append(snapshot,false,1,1442,target:1,round:1,targetLoss:30);
        var capped=new BattleSimulation(catalog,snapshot,new("恢复上限",[]){ReplayFirst=true});
        check(capped.Play(3649,23).Mine.Shield==120,"还原同回合盾损和掉血合计并限制在120");
        var stored = absorbed.Play(3649,23);
        check(stored.Mine.Shield==100,$"首回合盾损记录为100，实际{stored.Mine.Shield}");
        var limit = Game(arrowUser,opponent:dummy with {MaxHp=5400});
        limit.Play(3647,1442);
        check(limit.Play(3649,23).Mine.Shield==120,"带血脉的射石饮羽最多获得120盾");
        var noSkin = Game(arrowUser with {Talent=0,Panel=new(1450,350,350,350)},opponent:dummy);
        noSkin.Play(3647,23);
        int noSkinShield=noSkin.Play(3649,23).Mine.Shield;
        check(noSkinShield==144 && noSkin.State.MyActive!.ImmuneDebuff,
            $"无坚硬皮肤时记录威力伤害，上限144且免疫负面 {noSkinShield} {noSkin.State.MyActive!.ImmuneDebuff}");
        var bare=Game(arrowUser with {Talent=0,Shield=100},opponent:dummy with {Shield=500});
        var unprotected=bare.Play(3647,1442);
        check(unprotected.Mine.Shield==0 && unprotected.Mine.Stages[4]==0 &&
            blocked.Mine.Hp[0]-unprotected.Mine.Hp[0]==100,"无血脉承受完整固伤，不触发坚硬皮肤降速");
        var remaining=bare.State.RivalActive!.Shield;
        check(bare.Play(3649,23).Rival.Shield>0 && remaining>0,"无血脉防控后使用变化技能不强制破盾");
        var noSkinCast=Game(arrowUser with {Talent=0},opponent:dummy);
        noSkinCast.Play(3647,23);
        var observed=noSkinCast.State.Copy();
        observed.MyActive!.ImmuneDebuff=false;
        SimEvent.Append(observed,true,1,3647,target:1,round:1,targetLoss:50,huntShieldLoss:40);
        var noSkinRestore=new BattleSimulation(catalog,observed,new("无血脉恢复",[]){ReplayFirst=true});
        check(noSkinRestore.State.MyActive!.ImmuneDebuff && noSkinRestore.Play(3649,23).Mine.Shield==90,"无血脉按本次造成的伤害恢复记录");

        var expiry = Game(arrowUser,opponent:dummy);
        expiry.Play(3647,1442);
        for(int i=0;i<6;i++)expiry.Play(1916,23);
        expiry.State.RivalActive!.Shield=500;
        var afterGuard = expiry.Play(3649,23);
        check(afterGuard.Mine.Shield==120 && afterGuard.Rival.Shield==0 &&
            !expiry.State.MyActive!.Guards.Any(g=>g.SkillId==3647 && g.Active),
            "防控结束保留狩猎本能记录和坚硬皮肤解锁的破盾");

        var mirror = Game(arrowUser,opponent:arrowUser with {Hp=1000,Skills=[3647,3648,3649,23]});
        check(mirror.Play(3649,23).Mine.Shield==40,
            "没有用过狩猎本能时，射石饮羽的基础汲取受对方坚硬皮肤减半");
        var reflectedBoard=BattleLab.Load(new([],[arrowUser],[arrowUser with {Hp=1000}]),catalog);
        var reflectedShot=new BattleSimulation(catalog,reflectedBoard,new("穿林箭反弹",[]){ReplayFirst=false});
        var reflectedTurn=reflectedShot.Play(3649,3648);
        check(reflectedTurn.Mine.Shield==0 && reflectedTurn.Rival.Hp[0]==1000,
            "射石饮羽被先手穿林箭反弹时无法汲取护盾");

        var resist = Game(arrowUser,s=>{
            s.MyActive!.Stages[3]=-2;
            s.RivalActive!.ImmuneDebuff=true;
            s.RivalActive.FieldStatusKnown=true;
            s.RivalActive.ImmuneStatus=32768;
        },opponent:dummy);
        var shot = resist.Play(3649,1305);
        check(shot.Mine.Stages[3]==0 && shot.Rival.Stages[0]==-2 && shot.Rival.Stages[2]==-2 &&
            shot.Rival.Pp[3]==4 && shot.Rival.Pp[0]==39 && shot.Mine.Dodge,
            "射石饮羽免负面分支净化自身负面，免恐和高先手叠加删PP");
        var missed = new BattleSimulation(catalog,BattleLab.Load(new([],[arrowUser],[dummy]),catalog),
            new("miss",[],MissMine:[1]){ReplayFirst=true});
        var none = missed.Play(3649,23);
        check(none.Mine.Stages[0]==0 && none.Rival.Hp[0]==5000,"射石饮羽未命中不触发效果");

        var arrow = Game(arrowUser,opponent:dummy);
        var opening = arrow.Play(3648,1442);
        check(opening.Field==18 && opening.Mine.Hp[0]==550 && opening.Rival.Hp[0]<=4650,
            "穿林箭回复150并免疫反弹后手固伤");
        arrow.Play(1916,23);
        var finale=arrow.Play(1916,23);
        check(finale.Mine.Stages[1]==1 && finale.Mine.Stages[3]==1,"穿林箭末回合无负面提升双防");
        var empowered=Game(arrowUser with {Talent=0},opponent:dummy);
        empowered.Play(3647,23);
        var guarded=Game(arrowUser,opponent:dummy);
        guarded.Play(3647,23);
        int meteorExtra=guarded.Play(3648,23).Rival.Hp[0]-empowered.Play(3648,23).Rival.Hp[0];
        check(meteorExtra==30,$"陨石下无血脉主动穿林箭150提升至180，差值{meteorExtra}");
        var guardFollow=guarded.Play(3647,23);
        var bareFollow=empowered.Play(3647,23);
        check(guardFollow.Rival.Hp[0]-bareFollow.Rival.Hp[0]==30,"穿林箭自动续段不重复享受主动变化技能加成");

        var drainBoard=BattleLab.Load(new([],[arrowUser],[dummy,dummy]),catalog);
        var drain=new BattleSimulation(catalog,drainBoard,new("穿林箭PP",[]){ReplayFirst=true});
        drain.Play(3648,23);
        var active=drain.State.MyActive!;
        active.SetKnownPp(2,checked((byte)(active.KnownPpAt(2)!.Value-3)));
        var refund=drain.Play(1916,23);
        check(refund.Mine.Pp[3]==catalog.Skill(1916)!.PpMax && refund.Rival.Hp[1]==4910,
            "穿林箭续段合计损失4PP时回主动技能1PP并波及90");
        check(refund.Field==0 && refund.Mine.Stages[0]==1 && refund.Rival.Pp[1]==catalog.Skill(1442)!.PpMax-2,
            "因势而动清天气提升物攻并群删2PP");
        var neutral=Game(arrowUser,opponent:dummy).Play(1916,23);
        check(neutral.Mine.Stages[0]==0 && neutral.Rival.Pp[1]==catalog.Skill(1442)!.PpMax,
            "因势而动无场地不加攻不群删");
        var fieldBoard=BattleLab.Load(new([],[arrowUser],[dummy],Weather:15,WeatherLeft:5),catalog);
        var fieldGame=new BattleSimulation(catalog,fieldBoard,new("因势而动",[]){ReplayFirst=true});
        var clear=fieldGame.Play(1916,23);
        var control=Game(arrowUser,s=>s.MyActive!.Stages[0]=1,opponent:dummy).Play(1916,23);
        check(clear.Field==0 && clear.Rival.Pp[1]==catalog.Skill(1442)!.PpMax &&
            clear.Rival.Hp[0]==control.Rival.Hp[0]-control.Rival.Hp[0]/5,"因势而动清环境按威力后剩余精力追加20%固伤");

        var recast=Game(arrowUser,opponent:dummy);
        recast.Play(3648,23);
        recast.Play(3648,23);
        check(recast.Play(1916,23).Mine.Stages[1]==0 && recast.Play(1916,23).Mine.Stages[1]==1,
            "主动重放穿林箭取消旧续段并重新计时");

        var board=BattleLab.Load(new([],[lizard,new(2378,0,[23],200,700),new(2378,0,[23],200,700)],
            [dummy with {Hp=220,MaxHp=220},dummy]),catalog);
        var kill=new BattleSimulation(catalog,board,new("生杀",[]){ReplayFirst=false});
        var execute=kill.Play(3297,247);
        check(execute.Rival.Hp[0]==0 && execute.Rival.Pp[2]==29 && kill.State.MySpirits[1].KnownPpAt(0)==0 &&
            kill.State.MySpirits[2].KnownPpAt(0)==40,"生杀首次斩杀仅清靠前阵亡队友的PP");
        kill.Play(0,-2);
        var otherMove=kill.Play(3647,247);
        check(otherMove.Rival.Stages.Any(stage=>stage>0) && otherMove.Rival.Pp[2]==29,"生杀强化不外溢到狩猎本能");
        var nextKill=kill.Play(3297,247);
        check(nextKill.Rival.Stages.All(stage=>stage<=0) && nextKill.Rival.Pp[2]==26,"生杀下次命中才强清并定删2PP");

        var crystal=Game(new(3300,400,[3650,3651,3652,1768],300,1000,105)).Play(3650,1097);
        check(crystal.Field is 4 or 18 && crystal.Mine.Hp[0]>400,"Crystal Giant retains the existing charge rule");

        foreach(int attr in Enumerable.Range(1,AttrChart.Names.Length))
        {
            var expected=Enumerable.Range(1,AttrChart.Names.Length).Where(d=>AttrChart.Of(attr,d)==1);
            check(AttrChart.Restrains(attr).Take(AttrChart.Names.Length+1).SequenceEqual(expected),
                $"克制属性枚举必须有序、无重复并结束 {attr}");
        }
        var paint=Game(new(3338,700,[3744,3745,3746,3748],300,1000,114,Pp:[7,10,12,0]))
            .Play(3745,1097);
        check(paint.Mine.Pp[3]>0,"Morpheus adds a reserve layer when the opponent's attributes are unpainted");
    }
}

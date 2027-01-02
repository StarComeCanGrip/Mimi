using MxClient.Core.Combat;

internal static class LadderChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        CheckCraneAndTurtle(catalog,check);
        CheckFlowers(catalog,check);
        CheckMist(catalog,check);
        CheckFieldAndChains(catalog,check);
        DragonArmorChecks.Run(catalog,check);
        MilkAndTorrentChecks.Run(catalog,check);
        MoonFluxChecks.Run(catalog,check);
        RockRuinChecks.Run(catalog,check);
        HickoryChecks.Run(catalog,check);
        YakChecks.Run(catalog,check);
        SalemDispelChecks.Run(catalog,check);
        LionChecks.Run(catalog,check);
        Stone2456Checks.Run(catalog,check);
        Replay203905Checks.Run(catalog,check);
        DawnWheelChecks.Run(catalog,check);
        CheckRecoveryPotion(catalog,check);
        var snow=new SimPet(2368,100,[1748,1749,1750,1097],310,700);
        var idle=snow with {Hp=700};
        BattleSimulation Game(SimPet pet,SimPet? enemy=null)
        {
            var board=BattleLab.Load(new([], [pet,snow],[enemy??idle]),catalog);
            board.MyActive!.Closeness=100;
            return new(catalog,board,new("天梯复核",[]));
        }
        var wing=new SimPet(2889,350,[2570,2571,2572,1097],310,700);
        var attacker=new SimPet(3366,526,[3817,3819,3818,3008],247,Talent:120,Panel:new(449,307,238,282));
        var board=BattleLab.Load(new([], [attacker],[wing]),catalog);
        board.Round=4;
        board.SimHistory=new(null,true,1,1,3008,false){Round=4,CounterAfterDamage=true};
        var reversed=new BattleSimulation(catalog,board,new("倒疗",[])).Play(3817,2570);
        check(reversed.Rival.Hp[0]<350,"首段受伤回血遇倒疗只触发一次");
        var switching=BattleLab.Load(new([],
            [new(3172,1800,[3270,3268,3269,3267],250,3000),idle],
            [new(2544,3000,[2022,2023,2024,1097],400)]),catalog);
        switching.MySpirits[1].Closeness=100;
        var reverseExit=new BattleSimulation(catalog,switching,new("倒疗后换下",[])
            {RecordedAccuracy=true,ReplayFirst=false});
        var leave=reverseExit.Play(-2,2023);
        var healed=reverseExit.Play(1748,1097);
        check(leave.Mine.Active==2 && healed.Mine.Hp[0]>leave.Mine.Hp[0],
            "先手倒疗只持续当回合，换下后次回合的场下治疗正常生效");
        var hope=Game(snow).Play(1748,1097);
        var haze=BattleLab.Load(new([], [snow],[idle],Weather:8,WeatherLeft:4),catalog);
        haze.MyActive!.Closeness=100;
        check(new BattleSimulation(catalog,haze,new("瘴气",[])).Play(1748,1097).Mine.Hp[0]==380,
            "瘴气环境将非毒系普通治疗减半");
        check(AdviceField.PowerReduction(16,catalog.Spirit(3262),2)==.7 &&
            AdviceField.PowerReduction(16,catalog.Spirit(3262),1)==.7 &&
            AdviceField.PowerReduction(16,catalog.Spirit(3109),2)==.5 &&
            AdviceField.PowerReduction(16,catalog.Spirit(3109),1)==.5 &&
            AdviceField.PowerReduction(16,catalog.Spirit(3262),3)==1,
            "芬芳对草系减免50%威力、神草系30%，不减固定伤害");
        check(hope.Mine.Hp.SequenceEqual([660,240]),"希望之光按实际亲密值分开计算前排与后排");
        foreach(var (pet,guard,turns) in new (SimPet,int,int)[]
        {
            (new(3220,656,[3383,3384,3385,3387],350,Talent:92),3383,5),
            (new(2315,700,[1604,1605,1606,1608],280),1604,6)
        })
        {
            var game=Game(pet);
            game.Play(guard,1097);
            var fork=game.Fork();
            fork.Play(-2,1097);
            check(fork.State.MyActive!.ImmuneStatus==0,"特殊防控留在原宠");
            var back=fork.Play(-1,1097);
            check(back.Mine.Guards.Contains(turns) && fork.State.MyActive!.ImmuneStatus!=0,"换回后继续特殊防控");
            check(game.State.MyActive!.Index==1,"换位分支独立");
        }
        var bound=Game(idle);
        bound.State.MyActive!.Buffs.Add(new(13,1,0));
        var loaded=new BattleSimulation(catalog,bound.State,new("束缚",[]));
        check(loaded.LegalActions(true).Contains(-2) && loaded.Initiative(true,-2)==4 &&
            loaded.Play(-2,1097).Mine.Active==2,"束缚换宠为4速");
        var range=BattleDamageCalculator.Power(100,100,400,400)!.Value;
        check(BattleMatchup.Relation(20,catalog.Spirit(3220),4,false)==1 &&
            BattleMatchup.Relation(21,catalog.Spirit(3159),0,false)==1 &&
            BattleMatchup.Relation(20,20,null,0,false)==0 && BattleMatchup.Relation(20,19,null,0,false)==-1,
            "神草打电与神水打土恶魔都只克制一次，神系内战按属性表");
        check(range.Min==68 && range.Max==86 && BattleDamageCalculator.ResolvePower(range,1,true,50)==86 &&
            BattleDamageCalculator.FixedFromPower(172,50)==86,"威力浮动、暴击虚弱及追加固伤");
        var plain=new SimPet(2368,700,[232,1097],310,700);
        {
            var phoenix=new SimPet(2030,554,[2564,2565,2567,2566],341,639,27,
                Panel:new(246,200,537,456),Pp:[3,3,3,3]);
            var claw=new SimPet(3174,299,[3276,3277,3278,3279],359,753,Panel:new(617,460,226,370));
            var spent=claw with {Hp=194,Pp=[0,0,0,0]};
            BattleSimulation ClawGame(string pool,int lives)
            {
                var state=BattleLab.Load(new([], [claw,spent],[phoenix]),catalog);
                state.RivalActive!.Buffs.Add(new(8,1,0));
                state.RivalActive!.TalentDisplayMarks["mirror-phoenix/self"]=new("mirror_phoenix","镜影",null,true,
                    $"镜影{pool}/639·复活{lives}/3");
                return new(catalog,state,new("锁敌复活",[],Roll:1){ReplayFirst=true});
            }
            var revive=ClawGame("30",1);
            var hit=revive.Play(3279,0);
            check(hit.Mine.Hp is [31,0] && hit.Mine.Shield==268 && hit.Rival.Hp[0]==31 &&
                hit.Rival.Pp is [4,4,4,4] && revive.State.RivalActive!.Buffs.Count==0 &&
                revive.State.Claws.BlocksHealing && !revive.State.Claws.Protects(true),
                "锁敌四段后双凤第二次复起至31，随后献祭禁疗，299血恶豹自扣268并立盾");
            check(ClawGame("0",2).Play(3279,0).Rival.Hp[0]==0,"镜影为零即使还有复活次数也会阵亡");
            check(ClawGame("30",3).Play(3279,0).Rival.Hp[0]==0,"复活次数用尽后有镜影仍然阵亡");
            check(ClawGame("449–639",0).Play(3279,0).Rival.Hp[0]==450,
                "镜影区间保留已确认的下限");
            var packet=new AttackResInfo{OffenseId=1,OffenseIndex=1,SkillId=3279};
            packet.AttackAffects.Add(new(){Id=2,Index=1,HpVar=new(1,-82,1)});
            packet.AttackAffects.Add(new(){Id=2,Index=1,HpVar=new(1,30,31)});
            packet.AttackAffects.Add(new(){Id=1,Index=1,HpVar=new(1,-268,31)});
            check(ClawEffects.Observed([],packet,299,2,1,554)==ClawTrigger.Shield &&
                ClawEffects.Observed([],packet,30,2,1,554)==ClawTrigger.Ward,
                "微端按复起后目标精力判定，忽略恶豹随后自伤");
            var testTarget=plain with {Hp=3000,MaxHp=3000,Skills=[232,258,1097,551]};
            int damage=0;
            var line=new SimLine("麟出",[],MissMine:[1]){ReplayFirst=false,
                ObservePower=(mine,id,n)=>{if(mine && id==2566)damage=n;}};
            var low=BattleLab.Load(new([], [phoenix with {Hp=180}],[testTarget],Weather:1,WeatherLeft:4),catalog);
            var late=new BattleSimulation(catalog,low,line).Play(2566,1097);
            check(damage>0 && late.Mine.Hp[0]==180+damage/2,"麟出凤鸣后手必中，天气下低于三成回一半");
            low.Round=1;
            low.SimHistory=new(null,false,1,1,232,false){Round=1};
            var miss=new BattleSimulation(catalog,low,line with {ReplayFirst=true}).Play(2566,258);
            check(miss.Mine.Stages[2]==1 && miss.Rival.Hp[0]==3000 &&
                miss.Rival.Pp[2]==catalog.Skill(1097)!.PpMax && miss.Rival.Pp[3]==catalog.Skill(551)!.PpMax &&
                miss.Rival.Pp[0]==catalog.Skill(232)!.PpMax-Math.Min(4,(catalog.Skill(232)!.PpMax+4)/5),
                "麟出未命中仍强化删PP，不同威力技能不能触发重复出招群删");
        }
        var duel=Game(plain,plain);
        duel.PowerDraw=new(0,1);
        var a=duel.Fork().Play(232,232);
        duel.PowerDraw=new(1,0);
        var b=duel.Play(232,232);
        check(a.Mine.Hp[0]<b.Mine.Hp[0] && a.Rival.Hp[0]>b.Rival.Hp[0] && duel.PowerSides==3,"双方伤害抽样独立且分支可复现");
        var board1=ExperienceBoard.Capture(loaded.State);
        var current=board1.Mine.Single(x=>x.Active);
        var queued=current with {Slot1=current.Slot1! with {Pp=0}};
        var changed=BattleExperienceSession.BeforeQueuedCost(board1 with {Mine=[queued]},current with {Slot1=current.Slot1! with {Pp=2}});
        check(changed.Mine[0].Slot1!.Pp==2 && queued.Slot1.Pp==0,"补位预扣PP只恢复到出招前快照");
        check(Enumerable.Range(1,4).Select(n=>BattleSimulation.DeerReduction(false,n)).SequenceEqual([20,40,50,50])
            && Enumerable.Range(1,4).Select(n=>BattleSimulation.DeerReduction(true,n)).SequenceEqual([50,30,20,20]),
            "瑶鹿每段计入本次受击，通灵后反向递减");
        check(30+10*BattleSimulation.DeerReduction(false,1)/100+345*BattleSimulation.DeerReduction(false,2)/100==170,
            "主动加30，自伤10、受击345后应有170灵气");
        CheckDeerMarker(catalog,check);
        CheckDeerPower(catalog,check);
        var angel=new SimPet(3220,328,[3383,3384,3385,3387],355,656,Talent:92);
        var thunder=Game(angel with {Hp=500});
        var caster=thunder.State.MyActive!;
        caster.Stages[2]=-2;
        caster.Buffs.Add(new(13,1,0));
        var opening=thunder.Play(3383,1097);
        check(opening.Mine.Hp.SequenceEqual([656,272]) && caster.KnownPpAt(0)==1 &&
            opening.Mine.Guards.Contains(5) && caster.Stages[2]==0 && caster.Buffs.Count==0 &&
            !caster.ImmuneDebuff && thunder.State.WeatherId==4,"震引明光按回复前精力奶后排并净化，免异常五回合");
        caster.SetKnownPp(1,0);
        caster.SetKnownPp(2,1);
        caster.SetKnownPp(3,1);
        caster.Stages[0]=3;
        var last=thunder.Play(3383,1097);
        check(last.Mine.Hp[1]==272 && caster.KnownPpAt(0)==0 && caster.KnownPpAt(1)==4 &&
            caster.KnownPpAt(2)==5 && caster.KnownPpAt(3)==1 && caster.Stages[0]==1 &&
            last.Mine.Guards.Contains(9) && thunder.State.WeatherEndRound==thunder.State.Round+9,
            "震引明光耗尽进入力天使，其他可回技能加四，雷暴与免疫延长至九回合");
        check(PpImmunity.Contains(3383) && PpImmunity.Contains(3387),"两项不可回复技能同时免疫删除");
        var grass=new SimPet(2419,720,[1755,1756,1757,1758],349,720);
        var marks=Game(angel,grass with {Skills=[1755,1097,1757,1758]});
        marks.Play(3387,1097);
        check(marks.State.MyActive!.Guards.Any(g=>g.SkillId==3387 && g.Turns==4 && g.Scope=="ControlOnly")
            && !AdviceControl.Immune(marks.State.MyActive,3,4),"星河逐电独立四回合免控，不免烧伤");
        marks.Play(3387,1097);
        int beforeHit=marks.State.RivalActive!.Hp;
        var third=marks.Play(3387,1757);
        check(beforeHit-third.Rival.Hp[0]==132,"星河逐电第三次使用，按当前328精力的115点固伤结算神系增幅");
        check(marks.LegalActions(true).SequenceEqual([3387]),"御临天征诱导重复当回合技能");
        var follow=Game(angel with {Hp=656},grass);
        follow.Play(3383,1755);
        var priorHp=follow.State.MyActive!.Hp;
        var combo=follow.Play(3387,1757);
        check(combo.Mine.Hp[0]<priorHp && combo.Rival.Stages[2]==2,"御临天征先强化，再带出针刺爆斩");
        var slotTest=Game(angel with {Hp=656},idle with {Hp=3000,MaxHp=3000});
        int pp0=slotTest.State.RivalActive!.KnownPpAt(3)!.Value;
        slotTest.Play(3385,1097);
        check(slotTest.State.RivalActive!.KnownPpAt(3)==Math.Max(0,pp0-4),"踆乌晰耀删除3PP，另计施法开销");
        var mist=new SimPet(3294,669,[3634,3633,1743,3631],369,719,Talent:71);
        var fog=Game(angel,mist).State;
        fog.RivalActive!.Buffs.Add(new(1,1,0));
        check(new BattleSimulation(catalog,fog,new("普通睡眠",[])).LegalActions(false).SequenceEqual([0]),"普通睡眠仍禁止操作");
        fog.WeatherId=19;fog.WeatherEndRound=1;
        var fast=new BattleSimulation(catalog,fog,new("海市蜃楼",[]));
        check(fast.LegalActions(false).Contains(3634) && fast.Play(3387,3634).Rival.Shield==100 &&
            !HardControl.Active(fast.State.RivalActive!),"海市蜃楼剩一回合时可先开防控解睡");
        var slow=new BattleSimulation(catalog,fog,new("海市蜃楼",[]));
        slow.Play(3383,3634);
        check(slow.State.RivalActive!.Shield==0,"对方抢先出招触发催眠，后手防控无法发动");

        check(new[]{2,19,3,21}.Select(x=>BattleMatchup.WeatherMultiplier(1,x)).SequenceEqual([1.4,1.2,.6,.8])
            && new[]{3,21,2,19}.Select(x=>BattleMatchup.WeatherMultiplier(2,x)).SequenceEqual([1.4,1.2,.6,.8])
            && BattleMatchup.FieldAccuracy(1,4,80)==75 && BattleMatchup.FieldAccuracy(2,4,80)==85
            && BattleMatchup.FieldAccuracy(2,4,100)==100,"暴晒阴雨区分普通与神系，并校正电系命中率");
        check(AdviceField.PowerReduction(11,catalog.Spirit(3019),2)==.75 &&
            AdviceField.PowerReduction(9,catalog.Spirit(3159),1)==.8 &&
            BattleMatchup.Relation(11,catalog.Spirit(3297),24,false)==0,"化境和沃土减威力，乐园萌系不受抵抗");

        var gods=BattleLab.Load(new([], [angel], [grass with {Hp=1,Skills=[1097]},grass with {Skills=[1097]}]),catalog);
        var godFight=new BattleSimulation(catalog,gods,new("神霄苍雷",[]));
        for(int i=0;i<3;i++)godFight.Play(3387,1097);
        check(godFight.State.RivalActive!.Died,"变化技能星河逐电可以击杀神系");
        godFight.Play(0,-2);
        godFight.State.MyActive!.SetKnownPp(3,4);
        for(int i=0;i<3;i++)godFight.Play(3387,1097);
        check(godFight.State.RivalActive!.Hp==720-158,"击败神系后跨补位保留20%增伤，并叠加15%对神增伤");

        var fire=new SimPet(2962,1,[2682,2683,2684,2685],250,667,Talent:34);
        var rebirth=Game(plain with {Panel=new(900,400,900,400)},fire);
        rebirth.State.RivalActive!.Buffs.Add(new(13,1,0));
        rebirth.State.RivalActive.SetKnownPp(0,0);
        rebirth=new BattleSimulation(catalog,rebirth.State,new("先手分支",[]){ReplayFirst=true});
        var revived=rebirth.Play(232,2685);
        check(revived.Rival.Hp[0]==667 && !BindRules.Active(rebirth.State.RivalActive!) &&
            rebirth.State.RivalActive!.KnownPpAt(0)==3,"诺格复生解控，尾数7封顶4，主动攻击另耗1点理智");
        rebirth.State.RivalActive!.Hp=1;
        check(rebirth.Play(232,2685).Rival.Hp[0]==0,"诺格复生全局一次");
        var strikes=Game(fire with {Hp=667,Panel=new(420,300,220,300)},plain with {Hp=4000,MaxHp=4000});
        strikes.State.MyActive!.Stages[2]=1;
        strikes.State.RivalActive!.Stages[0]=3;
        strikes=new BattleSimulation(catalog,strikes.State,new("先手分支",[]){ReplayFirst=true});
        var impact=strikes.Play(2685,232);
        check(impact.Rival.Stages[1]==-3 && impact.Mine.Stages[2]==0,"绛明天墟取对手正面与自身净化权重的较大值");

        var dragon=new SimPet(3019,200,[2970,2971,2969],500,700,Talent:45);
        var hunt=Game(dragon,idle with {Hp=500,MaxHp=500});
        hunt=new BattleSimulation(catalog,hunt.State,new("先手分支",[]){ReplayFirst=true});
        var initial=hunt.Play(2970,1097);
        check(initial.Mine.Hp[0]==410 && initial.Rival.Hp[0]==425,"杀戮律动首次治疗30%，对手血高时造成75固伤");
        var again=hunt.Play(2970,1097);
        check(again.Mine.Hp[0]==550 && again.Rival.Hp[0]==362,"同次出场再次攻击回复20%，对手血低时按45加已损四分之一");
        var potion=new SimPet(3144,3000,[3197],500,3000);
        int[] chances=[0,3,2,1];
        int[] potionSeeds=[399,0,19,380];
        for(int i=0;i<4;i++)
        {
            var test=Game(potion,idle with {Hp=3500,MaxHp=3500});
            test.SkillRoll=potionSeeds[i];
            var outcome=test.Play(3197,1097);
            check((test.ArenaChance&3)==chances[i] && (outcome.Mine.Hp[0]<3000)==((chances[i]&2)!=0),
                "伤害药剂独立抽取追加与自伤 "+i);
        }
        var panda=new SimPet(3407,1200,[3910,3911,3912,3914],300,1200,Talent:127);
        int PandaHp(bool critical)
        {
            var board=BattleLab.Load(new([], [plain],[panda]),catalog);
            var game=new BattleSimulation(catalog,board,new("潘多拉暴击减半",[],CriticalMine:critical?[1]:null){ReplayFirst=true});
            return game.Play(232,3912).Rival.Hp[0];
        }
        check(PandaHp(false)<1200 && PandaHp(true)==PandaHp(false),"魔能初现被动减半两倍暴击威力，不需要先开防控");
        var neighbor=new SimPet(3171,170,[551],320,700);
        var torrentBoard=BattleLab.Load(new([], [neighbor,panda,neighbor with {Hp=700}],[plain]),catalog);
        torrentBoard.MyActiveIndex=2;
        torrentBoard.RivalActive!.Stages[2]=1;
        var openingWhirlpool=new BattleSimulation(catalog,torrentBoard,new("首次缚影",[]){ReplayFirst=true});
        var afterWhirlpool=openingWhirlpool.Play(3912,1097);
        check(afterWhirlpool.Mine.Hp[0]==620 && afterWhirlpool.Mine.Hp[2]==620,
            "首次缚影漩涡先回满相邻队友，再各消耗血脉与技能两笔40精力");
        var wet=Game(new SimPet(1,500,[1097],400));
        check(BattlePetSpeeds.FieldPanel(wet.State.MyActive!,400,9,catalog)==280 &&
            BattlePetSpeeds.FieldPanel(wet.State.RivalActive!,400,9,catalog)==400,"沃土只降低草水冰系速度");
        var locked=Game(fire with {Hp=667},idle with {Hp=4000,MaxHp=4000});
        locked.State.MyActive!.Stages[2]=-2;
        locked.State.MyActive.StageLockTurns=2;
        var noReset=locked.Play(2685,1097);
        check(noReset.Mine.Stages[2]==-2 && noReset.Rival.Stages[1]==-1,"绛明天墟不穿透锁强，未重置的等级不计入降防");
        var shaded=BattleLab.Load(new([], [plain],[panda with {Hp=1},idle]),catalog);
        shaded.RivalSpirits[1].PandoraShadow=true;
        var shielded=new BattleSimulation(catalog,shaded,new("厄影代死",[]){ReplayFirst=true});
        var saved=shielded.Play(232,3912);
        check(saved.Rival.Hp.SequenceEqual([1200,0]),"厄影队友牺牲时回满，不能复活已阵亡队友");
    }

    private static void CheckMist(CombatCatalog catalog,Action<bool,string> check)
    {
        var ordinary=new SimPet(2368,700,[1097,232],310,700);
        var soul=new SimPet(3297,660,[1451,3642,3641,3640],345,660,104);
        BattleSimulation Game(SimPet pet,int seed)
        {
            var state=BattleLab.Load(new([],[pet,ordinary],[ordinary]),catalog);
            state.WeatherId=17;state.WeatherEndRound=5;
            return new BattleSimulation(catalog,state,new("迷雾",[]){ReplayFirst=true}){SkillRoll=seed};
        }
        var game=Game(soul,0);
        check(catalog.Skill(3642)!.Property==14 && game.Initiative(true,3642)==catalog.Skill(3642)!.Speed+1 &&
            game.Initiative(false,1097)==catalog.Skill(1097)!.Speed,"迷雾只给幽灵技能加1先手");
        int mine=0,rival=0,both=0;
        for(int seed=0;seed<400;seed++)
        {
            var turn=Game(ordinary,seed).Play(232,232);
            if(turn.Mine.Confused)mine++;
            if(turn.Rival.Confused)rival++;
            if(turn.Mine.Confused && turn.Rival.Confused)both++;
        }
        check(mine==320 && rival==320 && both==256,"迷雾双方主动各80%混乱，独立抽样");
        var immune=game.Play(3642,232);
        check(!immune.Mine.Confused && immune.Rival.Confused,"迷雾下游灵免疫，另一方独立判定");
        var switched=Game(ordinary,0).Play(-2,1097);
        check(switched.Mine.Active==2 && switched.Mine.Confused && !Game(ordinary,19).Play(-2,1097).Mine.Confused,
            "迷雾下主动换入者参与混乱抽样，仍有未触发分支");
    }

    private static void CheckDeerMarker(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet deer=new(3018,676,[1097],310,676,36,Shield:3);
        SimPet flower=new(3262,646,[3492,3493,232],360,646,99,Panel:new(300,300,320,300));
        var board=BattleLab.Load(new([],[flower],[deer]),catalog);
        var raw=board.RivalActive!;
        var recorded=ExperienceBoard.Capture(board).Rival[0];
        check(recorded.Shield==0 && recorded.DeerMarker==3 && raw.Shield==3,
            "实战灵气标记与护盾分开保存，原始协议数据不变");
        var first=new SimLine("瑶鹿标记",[]){ReplayFirst=true};
        var sim=new BattleSimulation(catalog,board,first);
        var marked=sim.Play(232,1097);
        raw.Shield=0;
        var unmarked=new BattleSimulation(catalog,board,first).Play(232,1097);
        check(marked.Rival.Hp[0]-unmarked.Rival.Hp[0] is 2 or 3 && marked.Rival.Shield==0 &&
            sim.Fork().State.RivalActive!.DeerMarker>=3,"三点灵气标记先于首段20%减伤，不再次当普通盾吸伤");
        foreach(var (rawHit,hitIndex,expected) in new[]{
            (10,1,2),(93,1,43),(103,1,48),(115,1,54),(117,1,55),(120,1,57),
            (90,1,42),(90,2,58),(24,2,12),(24,3,14),(9999,3,7994)})
        {
            int loss=BattleSimulation.DeerHit(rawHit,6,true,hitIndex,out int saved);
            var range=BattleSimulation.DeerSavedRange(loss,BattleSimulation.DeerReduction(true,hitIndex));
            check(loss==expected && saved>=range.Min && saved<=range.Max,
                $"203905 通灵后第{hitIndex}段，原额{rawHit}扣6点标记后实扣{expected}，反推灵气范围一致");
        }
        check(BattleSimulation.DeerHit(2,6,true,1,out int tiny)==1 && tiny==0,
            "原额小于标记时至少受1点伤害，灵气不倒扣");
        raw.Shield=100;
        var shield=new BattleSimulation(catalog,board,first).Play(232,1097);
        check(shield.Rival.Hp[0]+shield.Rival.Shield==unmarked.Rival.Hp[0]+100,
            "独立真实护盾仍能抵挡伤害，灵气刷新不会覆盖剩余护盾");
        var packet=new AttackResInfo{OffenseId=1,OffenseIndex=1,SkillId=3491};
        packet.AttackAffects.Add(new(){Id=2,Index=1,HpVar=new(1,0,24)});
        packet.AttackAffects.Add(new(){Id=2,Index=1,HpVar=new(1,399,423)});
        check(SimEvent.DeerRecovery(packet,raw,2,board.MyActive) && !SimEvent.DeerRecovery(packet,raw,2),
            "通灵保命受到采撷减疗时，24加399回复到423也算触发");
        packet.AttackAffects.RemoveAt(0);
        check(!SimEvent.DeerRecovery(packet,raw,2,board.MyActive),"普通回血到423不误认成通灵");
        var recitative=new AttackResInfo{OffenseId=1,OffenseIndex=1,SkillId=3814};
        recitative.AttackAffects.Add(new(){Id=2,Index=1,HpVar=new(1,0,392)});
        recitative.AttackAffects.Add(new(){Id=2,Index=1,HpVar=new(1,49,441)});
        raw.MaxHp=655;
        check(SimEvent.DeerRecovery(recitative,raw,2),"223359 R26 宣叙减疗后通灵只回49");
        recitative.AttackAffects.RemoveAt(0);
        check(!SimEvent.DeerRecovery(recitative,raw,2),"没有保命段时不将49回复误判为通灵");
    }

    private static void CheckRecoveryPotion(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet pet=new(3144,500,[3195,3196,3197,3204],350,650,Pp:[1,2,1,1],Shield:10);
        SimPet bench=new(2941,100,[],200,500);
        BattleSimulation.Turn Cast(int draw,bool lucky=false,SimPet? user=null)
        {
            var s=BattleLab.Load(new([], [user??pet,bench,bench with {Hp=0}], [bench]),catalog);
            s.MyActive!.Stages[0]=-1;
            s.MyActive.Buffs.Add(new BuffInfo(3,1,0));
            if(lucky)s.MyActive.GetOrCreateGuard(3195).SetDuration(4);
            var sim=new BattleSimulation(catalog,s,new("回复药剂",[])){SkillRoll=draw};
            return sim.Play(3196,0);
        }
        var normal=Cast(159999);
        check(normal.Mine.Hp is [650,200,0] && normal.Mine.Shield==130 && normal.Mine.Stages[0]==0 &&
            normal.Mine.Guards.Contains(6) && normal.Field==4 && normal.FieldLeft==6,$"药剂净化回血，溢出一半叠盾，存活队友回100，六回合雷暴与防控 {normal}");
        check(Cast(159999,user:pet with {Hp=100}).Mine.Shield==10 &&
            Cast(159999,user:pet with {Shield=600}).Mine.Shield==650,"药剂不溢出保留旧盾，叠加不超过精力上限");
        int full=catalog.Skill(3196)!.PpMax;
        foreach(bool lucky in new[]{false,true})
        {
            var turns=Enumerable.Range(0,20).Select(i=>Cast(i*421,lucky)).ToArray();
            int scale=lucky?2:1;
            check(turns.Count(q=>q.Mine.Pp[0]==3)==7*scale && turns.Count(q=>q.Mine.Pp[1]==full)==4*scale &&
                turns.Count(q=>q.Mine.Hp[0]==0)==2*scale,$"药剂35/20/10独立概率与幸运翻倍 {lucky}");
        }
        for(int mask=0;mask<8;mask++)
        {
            var q=Cast(((mask&1)==0?19:0)+((mask&2)==0?380:0)+((mask&4)==0?7600:0));
            check(q.Mine.Pp[0]==((mask&1)==0?1:3) && q.Mine.Pp[1]==((mask&2)!=0?full:q.Mine.Pp[0]) &&
                q.Mine.Hp[0]==((mask&4)==0?650:0),$"药剂三个事件可独立或同时生效 {mask} {q}");
        }
    }

    private static void CheckDeerPower(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet deer=new(3018,320,[2855,2856,2857,2858],262,655,36,Panel:new(300,300,480,300),Pp:[3,3,8,3]);
        SimPet crane=new(3266,669,[3497],310,669,Panel:new(300,300,300,250));
        SimPet reserve=new(2368,700,[1097],300);
        var first=new SimLine("云举瑶鹿",[],Roll:.5){ReplayFirst=true,RecordedAccuracy=true,RivalFollowOnly=true};
        BattleSimulation Start(SimPet user,SimPet target,bool spirit=false,bool guarded=false,int field=0,int clears=0)
        {
            var state=BattleLab.Load(new([],[user],[target,reserve],Weather:field,WeatherLeft:5),catalog);
            state.MyActive!.TalentDisplayMarks["field-resource/deer"]=new("jade_deer","灵气",null,true,"灵气650");
            if(guarded)state.RivalActive!.GetOrCreateGuard(3497).SetDuration(6);
            if(spirit)
            {
                state.Round=(uint)(1+clears);
                state.WeatherEndRound+=state.Round;
                state.SimHistory=new(null,false,1,1,232,false){Round=1,DeerRestored=true};
                for(uint round=2;round<=state.Round;round++)
                    state.SimHistory=new(state.SimHistory,true,1,1,2857,false){Round=round,FieldBefore=8};
            }
            return new(catalog,state,first);
        }
        var open=Start(deer,crane).Play(2857,0);
        var capped=Start(deer,crane,guarded:true).Play(2857,0);
        check(capped.Rival.Hp[0]>open.Rival.Hp[0] && capped.Rival.Hp[1]==open.Rival.Hp[1] &&
            capped.Rival.Hp[1]<reserve.Hp-(crane.Hp-capped.Rival.Hp[0])/5,
            "华采若英的波及按前台限伤前的威力结算");
        var spiritual=Start(deer,crane,spirit:true,guarded:true).Play(2857,0);
        check(capped.Mine.Hp[0]==deer.Hp+(crane.Hp-capped.Rival.Hp[0])*650/1000 &&
            spiritual.Mine.Hp[0]==open.Mine.Hp[0] && spiritual.Mine.Hp[0]>capped.Mine.Hp[0],
            "灵珏御光通灵后按减免前威力回血，通灵前按结算威力回血");
        check(Start(deer,crane,spirit:true,field:22).Play(2857,0).Field==22 &&
            Start(deer,crane,spirit:true,field:8).Play(2857,0).Field==0 &&
            Start(deer,crane,spirit:true,field:8,clears:3).Play(2857,0).Field==8,
            "通灵华采若英只清环境，且重建盘面保留已用次数");

        SimPet dummy=reserve with {Hp=3000,MaxHp=3000,Skills=[247]};
        var seas=Start(deer with {Hp=655},dummy,spirit:true);
        seas.State.MyActive!.GetOrCreateGuard(2855).SetDuration(2);
        seas.State.MyActive.ImmuneDebuff=true;
        var cast=seas.Play(2858,247);
        bool keptDebuffProtection=seas.State.MyActive.ImmuneDebuff;
        var recast=seas.Play(2858,247);
        check(cast.Mine.Stages[2]==1 && cast.Mine.Guards.Contains(3) && recast.Mine.Guards.Contains(2) &&
            keptDebuffProtection && !seas.State.MyActive.ImmuneDebuff &&
            cast.Mine.Pp is [4,4,9,3] && recast.Mine.Pp is [5,5,10,3],
            "高血极横四海保留一级魔攻，连续使用按原防控倒计时并回全槽");
        check(Start(deer with {Hp=655},dummy).Play(2857,0).Mine.Stages[2]==0,
            "高血华采若英只压过高魔攻，不升零级魔攻");
        BattleSimulation.Turn CrossSea(ushort hp,int stage,bool miss,bool locked=false)
        {
            var state=BattleLab.Load(new([], [deer with {Hp=hp,MaxHp=1000,Talent=0}],
                [dummy with {Skills=[]}]),catalog);
            state.MyActive!.Stages[2]=stage;
            if(locked)state.MyActive.StageLockTurns=1;
            state.RivalActive!.FieldStatusKnown=true;
            state.RivalActive.ImmuneStatus=32768;
            return new BattleSimulation(catalog,state,new("极横结算顺序",[],MissMine:miss?[1]:null)
                {ReplayFirst=true}).Play(2858,0);
        }
        var boundary=CrossSea(750,-2,true);
        var lockedSea=CrossSea(750,0,false,true);
        check(lockedSea.Mine.Stages[2]==0 && lockedSea.Mine.Hp[0]==700 &&
            lockedSea.RivalLoss>50 && lockedSea.RivalLoss<CrossSea(750,0,false).RivalLoss,
            "极横受锁强时仍结算自伤与固伤，威力按原魔攻，不能升至一级");
        check(CrossSea(749,-1,false,true).Mine.Stages[2]==-1 &&
            CrossSea(750,2,true,true).Mine.Stages[2]==2,
            "锁强期间高血和低血极横都不能改写原有魔攻等级");
        check(boundary.Mine.Hp[0]==700 && boundary.Mine.Stages[2]==1 && boundary.RivalLoss==50 &&
            boundary.Mine.Pp is [4,4,9,2],"极横恰好75%，威力未命中仍自伤、固伤和回复其他PP，自伤后强制置+1");
        check(CrossSea(750,4,false).RivalLoss==CrossSea(750,-2,false).RivalLoss &&
            CrossSea(750,4,false).RivalLoss>50,"高血极横先按同一等级结算威力，原魔攻不参与");
        var below=CrossSea(749,4,true);
        check(below.Mine.Hp[0]==749 && below.Mine.Stages[2]==0 && below.RivalLoss==0 &&
            CrossSea(400,-2,false).RivalLoss>CrossSea(749,4,false).RivalLoss,
            "低血极横强制归零魔攻，按已损比例增伤，不追加双方固伤");
        check(Start(deer,dummy).Play(2856,0).Field==6 && Start(deer,dummy,field:21).Play(2856,0).Field==21,
            "远举云中无场可召疾风，锁场阻止召唤");
    }

    private static void CheckFieldAndChains(CombatCatalog catalog,Action<bool,string> check)
    {
        var first=new SimLine("场地与连续招",[]){ReplayFirst=true};
        SimPet dummy=new(2368,5000,[1097,232],300,5000,Panel:new(320,320,320,320));
        SimPet crane=new(3266,400,[3495,3497,232],360,500,Panel:new(320,320,320,320));
        check(BattleMatchup.WeatherMultiplier(4,4)==1.35 && BattleMatchup.WeatherMultiplier(4,3)==1,
            "雷暴只加成电系威力35%");
        check(AdviceField.PowerReduction(14,catalog.Spirit(3266),2)==.5 &&
            AdviceField.PowerReduction(14,catalog.Spirit(3266),1)==1,"迷宫只减虫系所受魔法伤害");
        BattleSimulation Duel(SimPet user,SimPet foe,int field=0)=>
            new(catalog,BattleLab.Load(new([],[user],[foe],Weather:field,WeatherLeft:5),catalog),first);
        var maze=Duel(crane,dummy).Play(3497,1097);
        check(maze.Field==14 && maze.Rival.Hp[0]==4920 && maze.Mine.Hp[0]==500,"迷宫非虫主动一次扣80，虫系免扣");
        var slow=Duel(dummy,crane);
        check(slow.Play(1097,3497).Mine.Hp[0]==5000,"迷宫召唤前已行动不追扣");
        var giant=dummy with {Panel=new(20000,320,20000,320)};
        check(Duel(crane,giant).Play(3497,232).Mine.Hp[0]==350,"浮影撷秀限伤下限150");
        SimPet angel=new(3220,328,[1097],350,656,92);
        check(Duel(giant,angel).Play(232,1097).Rival.Hp[0]==263 &&
            Duel(giant,angel with {Hp=329}).Play(232,1097).Rival.Hp[0]==0,
            "奥德诺328血限伤65，329血无限伤，单段致死不触发保命");
        var flower=dummy with {Species=3262,Skills=[3493],Panel=new(320,320,250,320)};
        int direct=0;
        int Bloom(SimPet target)
        {
            var board=BattleLab.Load(new([],[flower],[target]),catalog);
            return new BattleSimulation(catalog,board,first with {ObservePower=(mine,id,hit)=>direct=hit})
                .Play(3493,1097).Rival.Hp[0];
        }
        int left=Bloom(angel with {Hp=379,Talent=0});
        check(direct is >51 and <379 && left==379-direct-(656-379+direct)/5,
            "皓彩泽芳按威力伤害后的已损精力追加20%固伤");
        check(Bloom(angel with {Hp=379})==379-direct,"首次跌破半血的奥德诺免疫同回合后续固伤");
        var dancer=new SimPet(2392,753,[1730],380,753);
        var danceBoard=BattleLab.Load(new([],[dancer,dummy,dummy,dummy,dummy with {Hp=0}],[dummy,dummy,dummy,dummy]),catalog);
        foreach(var q in danceBoard.MySpirits.Concat(danceBoard.RivalSpirits))q.Sex=2;
        var dance=new BattleSimulation(catalog,danceBoard,first);
        check(dance.Play(1730,1097).Mine.Shield==451 && dance.Play(1730,1097).Mine.Shield==902,
            "尬舞只计场下存活雌性，满血按903回复获得451盾并叠加");
        var moved=dance.Play(-2,232);
        check(moved.Mine.Hp[0]<753 && moved.Mine.Hp[1]==5000,"尬舞下场承接技能伤害");
        var sea=new SimPet(3092,500,[3044,232,3491],320,1000,46,Pp:[3,2,2]);
        var wave=BattleLab.Load(new([],[sea],[dummy]),catalog);
        wave.RivalActive!.Buffs.Add(new(1,1,0));
        var ocean=new BattleSimulation(catalog,wave,first);
        var wake=ocean.Play(3044,1097);
        check(wake.Mine.Pp.Take(3).SequenceEqual([4,4,4]) && wake.Mine.Hp[0]==1000 && wake.Field==19,
            "霞姿月韵首回合解除睡眠回复全技能2PP");
        var light=BattleLab.Load(new([],[new(3220,500,[3383,3384,232],360,800,Pp:[1,2,3],Panel:new(2500,300,300,300))],
            [dummy,dummy,dummy],Weather:4,WeatherLeft:6),catalog);
        int? angelHit=null;
        for(int stacks=0;stacks<=3;stacks++)
        {
            var board=BattleLab.Load(new([],[new(3220,500,[3383,3384,232],360,800,Pp:[0,3,3],Panel:new(420,320,320,320))],
                [dummy,dummy with {Hp=4000},dummy]),catalog);
            board.MyActive!.Buffs.Add(new BuffInfo(5,1,0));
            board.MyActive.Stages[0]=-1;
            board.RivalActive!.Stages[1]=stacks-1;
            board.RivalActive.TalentDisplayMarks["bright_light"]=new("bright_light","明光",stacks.ToString());
            int raw=0,pp=board.RivalActive.KnownPpAt(1)!.Value;
            var shot=new BattleSimulation(catalog,board,first with {ObservePower=(mine,id,value)=>raw=value});
            var turn=shot.Play(3384,1097);
            angelHit??=raw;
            check(raw>0 && raw==angelHit && turn.Rival.Stages[1]==stacks-1 &&
                turn.Rival.Hp[0]==5000-raw-(stacks+1)/2*(raw*3/10) && turn.Rival.Hp[2]==5000-raw*3/10 &&
                turn.Rival.Hp[1]==4000 && turn.Rival.Pp[1]==pp-1-stacks/2 &&
                turn.Mine.Stages[0]==1 && shot.State.MyActive!.Buffs.Count==0 &&
                turn.Mine.Hp[0]==540+20*stacks && turn.Mine.Pp[1]==(stacks==3?4:2),
                $"电戟明光{stacks}层的净化、倒置、删回PP、物防视为-1、非雷暴波及及逐段取整 {turn}");
        }
        light.RivalActive!.TalentDisplayMarks["bright_light"]=new("bright_light","明光","3",false,"3");
        int bolt=0;
        var thunder=new BattleSimulation(catalog,light,first with {ObservePower=(mine,id,hit)=>bolt=hit}).Play(3384,1097);
        check(bolt>400 && thunder.Rival.Hp[0]==5000-bolt-2*(bolt*3/10) &&
            thunder.Rival.Hp[1]==5000-bolt/2 && thunder.Rival.Hp[2]==5000 && thunder.Mine.Pp[1]==3,
            "三层明光两段追加，雷暴波及最高精力同血靠左不封顶，回PP顺延 "+string.Join(" ",thunder.Actions));
        light.MyActive!.TalentId=92;
        light.MyActive.TalentLevel=1;
        var consumed=new BattleSimulation(catalog,light,first with {ObservePower=(mine,id,hit)=>bolt=hit}).Play(3384,1097);
        check(consumed.Rival.Hp[0]==5000-bolt-Math.Min(150,bolt/4) && consumed.Mine.Pp[1]==3,
            "明光被血脉消耗后不重复追加两段，回PP取起手层数");
        var cappedTarget=light.RivalActive!;
        cappedTarget.TalentId=46;cappedTarget.TalentLevel=1;
        cappedTarget.TalentDisplayMarks["bright_light"]=new("bright_light","明光","1",false,"1");
        var cappedBolt=new BattleSimulation(catalog,light,first).Play(3384,1097);
        check(cappedBolt.Rival.Hp[0]==4600 && cappedBolt.Rival.Hp[1]<4800,
            "电戟威力与追加分别限伤，波及按限伤前的威力计算");
        var panda=dummy with {Species=3407,Skills=[3913,3914,1097],Pp=[3,3,3]};
        var party=BattleLab.Load(new([],[panda,dummy with {Hp=21}],[dummy,dummy]),catalog);
        var blades=new BattleSimulation(catalog,party,first);
        var open=blades.Play(3913,1097);
        check(open.Mine.Hp[1]==1 && open.Rival.Hp[1]==4960 && blades.Play(1097,1097).Mine.Pp[2]==3 &&
            blades.Play(1097,1097).Mine.Pp[2]==2,"欢愉藏锋消耗不致死，只带出一次并回当回合技能PP");
        var paired=BattleLab.Load(new([],[dummy,panda,dummy with {Hp=20}],
            [dummy,dummy,dummy with {Hp=60}]),catalog);
        paired.MyActiveIndex=2;
        var doubleSplash=new BattleSimulation(catalog,paired,first).Play(3913,1097);
        check(doubleSplash.Mine.Hp[0]==4960 && doubleSplash.Mine.Hp[2]==1 &&
            doubleSplash.Rival.Hp[1]==4920 && doubleSplash.Rival.Hp[2]==1,
            "欢愉藏锋两名相邻队友各触发40波及，残血消耗和波及均不致死");
        var isolated=Duel(panda,dummy);
        isolated.Play(3913,1097);
        check(isolated.Play(1097,1097).Mine.Pp[2]==3 && isolated.Play(1097,1097).Mine.Pp[2]==3 &&
            isolated.Play(1097,1097).Mine.Pp[2]==2,"相邻无可消耗队友时欢愉藏锋共三回合");
        party.MySpirits[1].PandoraShadow=true;
        party.MyActive!.Stages[0]=-2;
        var noBlood=new BattleSimulation(catalog,party,first);
        noBlood.Play(3914,1097);
        check(noBlood.State.MyActive!.Stages[0]==-2 && noBlood.State.MySpirits[1].Stages.All(x=>x>=0),
            "未觉醒血脉时魇梦不向队友转移或施加负面");
        party.MyActive.TalentId=127;
        party.MyActive.TalentLevel=1;
        var nightmare=new BattleSimulation(catalog,party,first);
        var song=nightmare.Play(3914,1097);
        check(song.Field==24 && song.Mine.Stages[2]==1 && song.Mine.Pp[1]==3 &&
            song.Rival.Stages.Count(x=>x>0)==3 && song.Rival.Stages[3]==0 &&
            nightmare.State.MySpirits[1].Stages.All(x=>x>=0),"魇梦先转负面、扣厄影魔攻，再按负面项数赋予强化并净化");
        var randomBoosts=new BattleSimulation(catalog,party,first){SkillRoll=159999};
        var otherSong=randomBoosts.Play(3914,1097);
        check(otherSong.Rival.Stages.Count(x=>x>0)==3 && otherSong.Rival.Stages[3]==0 &&
            otherSong.Rival.Stages[1]==0 && otherSong.Rival.Stages[6]==1,
            "魇梦可抽中闪避而不加物防，不得固定按数组顺序赋予正强");
        var fullBoosts=new BattleSimulation(catalog,party,first);
        var target=fullBoosts.State.RivalActive!;
        for(int i=0;i<7;i++)if(i!=3)target.Stages[i]=1;
        var fullSong=fullBoosts.Play(3914,1097);
        check(fullSong.Rival.Stages[3]==0 && fullSong.Rival.Stages.Count(x=>x==1)==6,
            "魇梦哀歌其余六项均有正强时也不会给对手加魔抗");
        var missing=new BattleSimulation(catalog,party,first){SkillRoll=0};
        missing.State.RivalActive!.Stages[0]=2;
        missing.State.RivalActive.Stages[1]=1;
        var filled=missing.Play(3914,1097);
        check(filled.Rival.Stages[0]==2 && filled.Rival.Stages[1]==1 && filled.Rival.Stages[3]==0 &&
            filled.Rival.Stages.Count(x=>x>0)==5 && filled.Rival.Pp[0]==2 &&
            filled.Mine.Pp[0]==4 && filled.Mine.Pp[1]==3 && filled.Mine.Pp[2]==4,
            "魇梦优先补缺，不重复强化已有项，先群删后额外群删并回自身PP");
        var twins=BattleLab.Load(new([],[dummy,panda with { Talent=127 },dummy,dummy],[dummy]),catalog);
        twins.MyActiveIndex=2;
        twins.MyActive!.PandoraShadowUnlocked=true;
        twins.MySpirits[0].Stages[5]=-2;
        twins.MySpirits[2].Stages[5]=-1;
        twins.MySpirits[3].PandoraShadow=true;
        int powerLoss=0;
        var duo=new BattleSimulation(catalog,twins,first with
            {ObservePower=(mine,id,n)=>{if(mine && id==3914)powerLoss=n;}});
        var chorus=duo.Play(3914,1097);
        check(chorus.Rival.Stages.Count(x=>x>0)==3 && chorus.Rival.Stages[3]==0 &&
            chorus.Mine.Stages[2]==1 && duo.State.MySpirits[3].Stages[2]==-1 &&
            duo.State.MySpirits[0].Stages[5]==0 && duo.State.MySpirits[2].Stages[5]==0 &&
            chorus.Rival.Hp[0]==5000-48-powerLoss,
            "魇梦两名队友同项负面分别计项，非相邻厄影也降魔攻，按强化后魔攻追加固伤并只净化相邻");
        var calm=BattleLab.Load(new([],[panda with {Talent=127},dummy,dummy],[dummy]),catalog);
        calm.MySpirits[2].PandoraShadow=true;
        calm.MyActive!.Stages[2]=2;
        var quiet=new BattleSimulation(catalog,calm,first);
        var noField=quiet.Play(3914,1097);
        check(noField.Field!=24 && quiet.State.MySpirits[1].Stages[6]==-1 &&
            quiet.State.MySpirits[2].Stages[2]==0 && noField.Mine.Stages[2]==2 &&
            noField.Rival.Stages.All(x=>x==0) && noField.Rival.Pp[0]==3,
            "魇梦魔攻已达两级不消耗厄影魔攻，邻宠无负面仅降闪避，不立即触发乐园");
    }

    private static void CheckFlowers(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet flower=new(3262,2000,[232,3490,3491,3493],330,2000,99,Panel:new(310,310,440,310));
        SimPet foe=new(3361,4000,[232,1097],320,5000,Panel:new(320,320,320,320));
        var line=new SimLine("辛西娅花蕾",[]){ReplayFirst=false};
        var switchIn=new BattleSimulation(catalog,BattleLab.Load(new([],
            [foe,flower with {Hp=500},flower with {Species=3109,Talent=0,Hp=500}],[foe],
            Weather:16,WeatherLeft:5),catalog),line);
        check(switchIn.Play(-2,1097).Mine.Hp[1]==700 && switchIn.Play(-3,1097).Mine.Hp[2]==800,
            "芬芳主动换入分别给神草和草系回复10%、15%，后排不触发");
        var fragrant=new BattleSimulation(catalog,BattleLab.Load(new([],
            [flower with {Hp=300,Skills=[3489,3491,3492,1097]}],[foe,foe]),catalog),line with {ReplayFirst=true});
        var opening=fragrant.Play(3489,1097);
        check(opening.Mine.Hp[0]==1500,"瑰姿沐兰首回合回复50%后芬芳再回10%");
        var ppTarget=fragrant.Play(3492,232);
        check(ppTarget.Rival.Pp[0]==opening.Rival.Pp[0]-4 && ppTarget.Rival.Pp[1]==opening.Rival.Pp[1],
            "含英游仙只额外扣本回合选中技能3PP");
        var fullBud=new BattleSimulation(catalog,BattleLab.Load(new([],[flower],[foe,foe]),catalog),line);
        for(int i=0;i<5;i++)fullBud.Play(232,1097);
        check(fullBud.State.RivalSpirits[1].Hp==4100,"滋养满三次仍给场下回复20，连续五次共100");
        var prior=BattleLab.Load(new([],[flower with {Hp=200,Skills=[232,3489,3492,3490],Pp=[10,0,5,1]}],
            [foe,foe,foe,foe,foe]),catalog);
        foreach(int target in new[]{1,1,1,2,3})
            SimEvent.Append(prior,true,1,232,target:target,round:++prior.Round);
        prior.RivalSpirits[1].Hp=0;
        prior.RivalActiveIndex=3;
        int dealt=0;
        var restored=new BattleSimulation(catalog,prior,line with {ReplayFirst=true,
            ObservePower=(mine,id,n)=>{if(mine && id==3492)dealt=n;}});
        check(restored.LadderMarks(restored.State.MyActive!,restored.State.RivalActive!)==(2/6f,-1f),
            "采撷后阵亡不抹掉历史滋养，存活目标仍已采，全局累计两次");
        var drain=restored.Play(3492,1097);
        check(drain.Mine.Hp[0]==332 && drain.Mine.Pp[1]==2 && drain.Rival.Hp[2]==4000-120-dealt,
            $"含英已采目标固伤封顶120，回132并补瑰姿2PP {drain.Mine.Hp[0]} {drain.Mine.Pp[1]} {drain.Rival.Hp[2]} {dealt}");
        foreach(int target in new[]{4,5})
            SimEvent.Append(prior,true,1,232,target:target,round:++prior.Round);
        prior.RivalActiveIndex=5;
        prior.MyActive!.Hp=2000;
        prior.MyActive.SetKnownPp(1,2);
        var threshold=new BattleSimulation(catalog,prior,line with {ReplayFirst=true});
        threshold.Play(3489,1097);
        threshold.State.WeatherId=0;
        threshold.State.MyActive!.Hp=1401;
        var edge=threshold.Fork();
        edge.State.MyActive!.Hp=1400;
        check(threshold.Play(232,1097).Field!=16 && edge.Play(232,1097).Field==16,
            "瑰姿已采四次仍以70%为上限，含等号");
        var petals=flower with {Skills=[3491,3492,1097,232]};
        var caster=foe with {Skills=[3493,1097,232]};
        var replacement=BattleLab.Load(new([],[petals,foe with {Hp=0}],[caster]),catalog);
        replacement.Round=4;
        replacement.MySpirits[1].ControlledFaintRound=4;
        var guardOrder=new BattleSimulation(catalog,replacement,new("控死后补位",[]));
        guardOrder.Play(1097,232);
        check(guardOrder.FirstSide=="Mine","补位方15速变化防控可以先于普通低先手技能");
        var normalOrder=new BattleSimulation(catalog,replacement,new("控死后普通技能",[]));
        normalOrder.Play(3491,232);
        check(normalOrder.FirstSide=="Rival","非15速变化招保留控死补位惩罚");
        var race=BattleLab.Load(new([],[caster with {Speed=293}],[petals]),catalog);
        race.Round=1;
        race.RivalActive!.OwnPanelSpeed=null;
        var firstRace=new SimEvent(null,true,1,1,232,false){Round=1,Reading=DuelReading.Capture(race)};
        race.SimHistory=new SimEvent(firstRace,false,1,1,232,false){Round=1};
        var capped=new BattleSimulation(catalog,race,new("同速上界",[]));
        check(capped.PanelOf(capped.State.RivalActive!).Speed<=293,"已观测的同先手竞速给辛西娅估速设置上界");
        race.RivalActive.OwnPanelSpeed=330;
        var known=new BattleSimulation(catalog,race,new("面板优先",[]));
        check(known.PanelOf(known.State.RivalActive!).Speed==330,"已知实测速度不应用竞速估算");
        int segments=0;
        var chain=new BattleSimulation(catalog,BattleLab.Load(new([],[petals with {Skills=[3491,3492,1097,3489]}],[caster]),catalog),
            new("翠芽面板先手",[]){ObservePower=(mine,id,_)=>{if(mine && id==3491)segments++;}});
        chain.Play(3491,232);
        chain.Play(3491,232);
        check(segments==2,"重复主动翠芽取消旧段，当回合只打一次");
        chain.Play(3492,3493);
        check(chain.FirstSide=="Mine" && segments==3,"翠芽续段按9对10抢先，保留末段");
        var end=chain.Play(1097,1097);
        check(segments==4 && end.Mine.Stages[2]==1 && end.Field==16 && end.FieldLeft==6,
            "重开的翠芽第三段召芬芳六回合并将魔攻置1");
        var dream=new BattleSimulation(catalog,BattleLab.Load(new([],[petals],[caster],Weather:7,WeatherLeft:6),catalog),
            new("梦境下翠芽",[]));
        dream.Play(3491,1097);
        dream.Play(3492,3493);
        check(dream.FirstSide=="Mine","梦境不反转翠芽的面板必先");
        var locked=BattleLab.Load(new([],[petals],[foe,foe]),catalog);
        var clears=new BattleSimulation(catalog,locked,line);
        for(int i=0;i<3;i++)clears.Play(232,1097);
        clears.Play(3491,-2);
        clears.Play(1097,1097);
        clears.State.WeatherId=21;
        clears.State.WeatherEndRound=clears.State.Round+5;
        check(clears.Play(1097,1097).Field==0,"翠芽末段遇已采撷目标清除天气环境锁定");
        var stone=new SimPet(2456,2000,[1840,232],189,Panel:new(450,400,300,350));
        var rockBoard=BattleLab.Load(new([],[stone],[foe]),catalog);
        var ownRock=new BattleSimulation(catalog,rockBoard,new("金石误指",[])
            {RecordedAccuracy=true,MineSelfTarget=true,ReplayFirst=true}).Play(1840,1097);
        check(ownRock.Mine.Hp[0]<2000 && ownRock.Mine.Stages[1]==-1 && ownRock.Mine.ControlLeft>0 &&
            ownRock.Rival.Hp[0]==4000 && ownRock.Rival.Stages[1]==0 && ownRock.Mine.Pp[1]==24,
            $"金石误指时自身承受恐惧、降防、删PP和威力伤害 {ownRock}");
        var sproutHits=new System.Collections.Generic.List<int>();
        BattleSimulation Grow(ushort talent,bool crit=false)
        {
            var state=BattleLab.Load(new([], [flower with {Talent=talent},foe],[foe,foe]),catalog);
            var sim=new BattleSimulation(catalog,state,line with {CriticalMine=crit?[5]:null,CriticalRival=crit?[5]:null,
                ObservePower=(mine,id,n)=>{if(mine && id==3491)sproutHits.Add(n);}});
            for(int i=0;i<3;i++)sim.Play(232,1097);
            check(sim.State.RivalSpirits[1].Hp==4060,"场下三次滋养各回复20点");
            check(sim.FlowerTarget(sim.State.RivalSpirits[1])==(1f,1f,0f) &&
                  sim.FlowerTarget(sim.State.RivalActive!)==(1f,0f,0f),"滋养按对方位置编码，满三层和零层分离");
            var before=sim.State.MyActive!.KnownPpAt(0);
            sim.Play(232,-2);
            check(sim.State.MyActive!.KnownPpAt(0)==before,"满三次滋养后采撷，返还主动消耗");
            check(sim.FlowerTarget(sim.State.RivalActive!)==(0f,0f,1f),"被采撷后清除滋养并保留已采状态");
            return sim;
        }
        var life=Grow(99);
        check(life.State.RivalSpirits.All(q=>q.StageLockTurns==255),"生息锁定敌方全体强化");
        var bloom=life.Fork();
        bloom.State.WeatherId=16;
        bloom.State.WeatherEndRound=bloom.State.Round+5;
        bloom.Play(3491,1097);
        var secondHit=bloom.Play(3490,1097);
        check(sproutHits is [var direct,var repeat] && direct>repeat && Math.Abs(direct*2-repeat*3)<=6 &&
            secondHit.Mine.Stages[2]==0,
            $"生息芬芳下翠芽主动招虚拟魔攻+1，续段用真实等级，两段都计已采威力 {string.Join('/',sproutHits)}");
        int PierceDamage(int afterCast,ushort afterRound)
        {
            var turn=BattleLab.Load(new([],[flower with {Skills=[3492,3491,3489,1097]}],[foe with {Hp=afterRound}]),catalog);
            turn.Round=1;
            turn.RivalActive!.Stages[3]=2;
            SimEvent.Append(turn,true,1,3492,round:1,receipt:new(FlowerHpLeft:afterCast));
            return afterRound-new BattleSimulation(catalog,turn,line).Play(3491,1097).Rival.Hp[0];
        }
        check(PierceDamage(2500,2000)>PierceDamage(2499,3000),
            "含英用技能结算时的半血线判穿透，不受同回合续段或回血干扰");
        var exit=life.Fork();
        exit.Play(-2,1097);
        check(exit.State.RivalSpirits.All(q=>q.StageLockTurns==0),"辛西娅离场解除全队临时锁强");
        int done=life.State.RivalActive!.Hp;
        life.Play(232,-1);
        check(life.State.RivalSpirits[1].Hp==done,"已经采撷的目标回到后排不再收到滋养回血");
        check(life.State.RivalSpirits.All(q=>q.StageLockTurns==0),"被采撷目标换下解除临时锁强");
        var harvest=Grow(100);
        int pp=harvest.State.RivalActive!.KnownPpAt(0)!.Value;
        var plain=harvest.Play(232,232);
        var crit=Grow(100,true).Play(232,232);
        check(plain.Mine.Hp[0]==crit.Mine.Hp[0] && plain.Rival.Hp[1]==crit.Rival.Hp[1] &&
            plain.Rival.Pp[0]==pp-2,"采撷后双方威力转固伤，独立暴击失效，目标主动技能额外耗PP");
        var star=new BattleSimulation(catalog,BattleLab.Load(new([],[flower],[foe,foe]),catalog),line);
        check(star.Play(3490,1097).Rival.Hp[1]==4020,"星临苏物滋养场下存活宠物");
        var healer=new SimPet(3266,100,[1748,3497],310,1000,98);
        var board=BattleLab.Load(new([],[flower with {Skills=[232,1097,3491,3493]}],[foe,healer],Weather:8,WeatherLeft:9),catalog);
        board.RivalSpirits[1].Chorus=4;
        board.RivalSpirits[1].Closeness=100;
        var stacked=new BattleSimulation(catalog,board,line);
        for(int i=0;i<3;i++)stacked.Play(232,1097);
        stacked.Play(1097,-2);
        int hp=stacked.State.RivalActive!.Hp;
        int gain=stacked.Play(1097,1748).Rival.Hp[1]-hp;
        check(gain==552,$"滋养三层与共鸣四层、瘴气相乘，800×1.15×1.2×0.5 应回复552，实际{gain}");
        var cap=BattleLab.Load(new([], [flower],[foe with {Panel=new(20000,320,20000,320)}]),catalog);
        check(new BattleSimulation(catalog,cap,line).Play(232,232).Mine.Hp[0]==1400,
            "生息未采撷时非芬芳环境单段威力伤害上限30%");
    }

    private static void CheckCraneAndTurtle(CombatCatalog catalog,Action<bool,string> check)
    {
        check(BattleDamageCalculator.CapAfterShield(800,500,100)==600 &&
            BattleDamageCalculator.CapAfterShield(450,500,100)==450 &&
            BattleDamageCalculator.CapAfterShield(570,500,100)==570,"先扣护盾，再限制溢出的精力损失");
        var first=new SimLine("天梯时序",[]){ReplayFirst=true};
        var dummy=new SimPet(3361,6000,[1097,232],400,6000,Panel:new(320,320,320,320));
        var turtle=new SimPet(3361,500,[3807,3805,3809,3806],300,800,121,Panel:new(360,340,230,330));
        var crane=new SimPet(3266,400,[3496,1097,3494,3497],360,800,98,Panel:new(420,340,230,330));
        BattleState Board(SimPet p,SimPet t)=>BattleLab.Load(new([], [p],[t]),catalog);
        var shield=Board(dummy with {Panel=new(20000,320,20000,320)},
            new(3220,400,[1097],300,1000,92,Shield:500));
        var capped=new BattleSimulation(catalog,shield,first).Play(232,1097);
        check(capped.Rival is {Shield:0,Hp:[300]},"500护盾吸收后半血奥德诺只扣100精力 "+string.Join(" ",capped.Actions));
        var start=Board(crane,dummy);
        start.MyActive!.Chorus=4;
        start.MyActive.Stages[4]=1;
        start.MyActive.Stages[0]=1;
        start.MyActive.Buffs.Add(new(3,1,0));
        int[] Sequence(bool crit)
        {
            var hits=new List<int>();
            var sim=new BattleSimulation(catalog,start,first with {
                FollowRolls=[new(2,true,3496,crit,false)],
                ObservePower=(mine,id,n)=>{if(mine && id==3496)hits.Add(n);}
            });
            var open=sim.Play(3496,1097);
            check(open.Mine.Stages[4]==0 && open.Mine.Stages[0]==2 && sim.State.MyActive!.Chorus==2 &&
                sim.State.MyActive.Buffs.Count==0 && open.Mine.Pp[0]==catalog.Skill(3496)!.PpMax,
                "平波首次出招返PP净化，满共鸣消耗后再加一层，速度到二重置");
            for(int i=0;i<3;i++)sim.Play(1097,1097);
            check(hits.Count==3 && sim.State.MyActive!.Chorus==4,"平波延长至三次，每次获得一层共鸣");
            return hits.ToArray();
        }
        var normal=Sequence(false);
        var critical=Sequence(true);
        check(critical[0]==normal[0] && critical[1]==normal[1]*2 && critical[2]==normal[2],
            "带出招单独读取本段暴击，不能影响主动招和下一次带出");
        var coins=Board(turtle with {Pp=[1,1,1,1]},dummy);
        coins.RivalActive!.QingFu=4;
        coins.MyActive!.BloodKey="qingfu";coins.MyActive.BloodCount=5;
        var game=new BattleSimulation(catalog,coins,first);
        var recovered=game.Play(3806,1097);
        check(recovered.Mine is {Hp:[520],Shield:160,Pp:[3,3,3,2]} && recovered.Mine.Stages[4]==-6 &&
            game.State.RivalActive!.QingFu==1,"青蚨回收到一再回血，返全技能2PP，六次回收速度为负六");
        check(PpImmunity.Contains(3807),"济寿散蚨免疫删除");
        var replay=ExperienceBoard.Capture(game.State);
        check(replay.Mine[0].QingFuCollections==6 && replay.Rival[0].QingFu==1,"回放保留青蚨和回收次数");
        var clean=Board(turtle,dummy);
        clean.RivalActive!.Stages[4]=2;clean.RivalActive.Stages[1]=-2;
        var reset=new BattleSimulation(catalog,clean,first).Play(3809,232);
        check(reset.Rival.Stages[1]==-2 && reset.Rival.Stages[4]==0 && reset.Mine.Stages[4]==-2,
            "离舟疏影只重置正面，按重置等级降低自身速度");
        var slow=new BattleSimulation(catalog,Board(turtle with {Skills=[3807,3805,3809,1097]},dummy),first);
        var once=slow.Play(3805,1097);
        var twice=slow.Play(1097,1097);
        check(once.Mine.Stages[4]==-1 && twice.Mine.Stages[4]==-2 && twice.Field==16 && twice.Actions.Contains("扣100"),
            "甘棠普通两回合，按降速后速度差250打100固伤，末回合召芬芳");
        var miss=new BattleSimulation(catalog,Board(turtle,dummy),first with {MissMine=[1]});
        check(miss.Play(3805,1097).Mine.Stages[4]==0 && miss.Play(3807,1097).Rival.Hp[0]==6000,
            "甘棠首回合未命中不变速、不带出");
    }
}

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
        Check(song.Actions.Contains("必中穿闪") && song.RivalLoss>0 && song.Rival.Pp[1]==10 &&
            song.Mine.Stages[1]==1 && song.Mine.Stages[3]==1, "极矩穿闪挂电子，寒音回补已用过的恶灵");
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
        Check(replay.Play(0,2398).Mine.Hp[0]==535 && replay.Play(0,2398).Mine.Stages[0]==1,"策略按模拟后的状态重算");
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
        var queen = new SpiritState { Id=2378, FieldStatusKnown=true, ImmuneStatus=0 };
        foreach (byte status in new byte[] {1,2,4,7,8,11})
            Check(AdviceControl.Immune(queen,status,0),$"毒后常驻免疫 {status}");
        Check(VioletRules.TripleImmune(queen,0) && !AdviceControl.Immune(queen,13,0) &&
            !AdviceControl.Immune(queen,10,0) && !AdviceControl.Immune(queen,0,0),"六免挡禁锢，不免束缚或诅咒");
        Check(AdviceControl.Controls(catalog.Skill(1761)!).Single().Status==13 &&
            AdviceControl.Controls(catalog.Skill(1762)!).Single().Status==11,"寂灭束缚、幻魅迷惑分开判断");
        var rose = new SimPet(2378,452,[1763,1761,1762,1438],383);
        var roses = BattleLab.Load(new([], [rose,crystal], [rose]),catalog);
        Check(AdviceControl.Evaluate(roses,catalog) is {RiskBeforeSwitch:true, NeedsProtection:false},
            "毒后内战寂灭能拦换，六免不需要再防迷惑");
        roses.RivalActive!.SetKnownPp(1,0);
        Check(AdviceControl.Evaluate(roses,catalog) is {RiskBeforeSwitch:false}, "寂灭空槽后迷惑不拦毒后换出");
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
        foreach (uint id in new uint[] {1438,1540,1768,2798,3464,3652,3992,3996})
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

        SimPet dis=new(3406,554,[3907,3908,2399,1112],204,Talent:75,Panel:new(421,301,292,266));
        SimPet train=new(3366,526,[3817,3819,3818,3008],247,Talent:120,Panel:new(449,307,238,282));
        BattleSimulation Duel(SimPet p,ushort faster,SimLine? line=null) =>
            new(catalog,BattleLab.Load(new([], [p],[p with {Speed=faster}]),catalog),line??new("互点",[]));
        var d=Duel(dis,232,new("锁定穿闪",[],MissMine:[2]));
        var start=d.Play(3907,3907);
        Check(start is {Field:13,FieldLeft:5,Mine.Hp:[554],Rival.Hp:[500]},"互贪后手补满，血月含本轮");
        Check(d.Play(3908,3908) is {Mine.Hp:[411],Rival.Hp:[328],Mine.Pp:[8,6,10,5],Rival.Pp:[8,6,10,5]},
            "锁定巨口穿闪与双方定删");
        Check(d.Play(2399,3908) is {Mine.Pp:[8,6,5,5],Rival.Pp:[6,2,8,4]},"迪斯慢呼啸保巨口");
        Check(AdviceBoard.Project(d.State.MyActive!,true,catalog,d.State.Round).Growth?.Contains("饱食度")==true,"迪斯饱食度送入建议");
        var delayedMoon=Duel(dis,232);
        delayedMoon.Play(3907,3907);
        Check(delayedMoon.Play(1112,3908) is {Field:0,Mine.Pp:[7,11,10,0]},"吞月清场且被删空");
        Check(delayedMoon.Play(3907,3907) is {Field:13,Mine.Pp:[7,11,10,0]},"吞月续段不再清场耗PP");
        var v=Duel(train,275,new("我剑敌雾",[],MineDraws:[1]));
        Check(v.Play(3817,3817) is {Field:13,FieldLeft:7,Mine.Guards:[7],Rival.Guards:[4]},"列车长囚界先后与血月");
        Check(v.Play(3008,3008) is {Mine.Hp:[526], Rival.Hp:[324],Mine.Pp:[6,10,15,8]},"慢独妙补差");
        Check(v.Play(3008,3008) is {Mine.Hp:[416],Rival.Hp:[0]},"倒疗压回复后独妙收尾");
        var bad=Duel(train,275,new("双标反制",[],MineDraws:[1],RivalDraws:[0,1,0,1]));
        bad.Play(3817,3817);
        bad.Play(3008,3817);
        Check(bad.Play(3008,3818).Mine.Hp[0]==90 && bad.Play(3008,3819).Mine.Hp[0]==0,"双标烙轨转骸灵反例");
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

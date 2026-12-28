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
        Console.WriteLine($"对战模拟框架 {count} 项通过");
    }
}

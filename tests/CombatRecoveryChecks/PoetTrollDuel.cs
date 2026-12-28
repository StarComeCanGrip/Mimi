using MxClient.Core.Combat;

internal static class PoetTrollDuel
{
    private static SpiritState Pet(uint species, ushort hp, ushort max, ushort speed, params ushort[] moves)
    {
        var pet = new SpiritState { Index=1, Id=species, Hp=hp, MaxHp=max, Level=100, OwnPanelSpeed=speed };
        for (int i=0;i<moves.Length;i++) {pet.SkillIds[i]=moves[i];pet.SetKnownPp(i,8);}
        return pet;
    }

    private static BattleState Position(bool poetSide,int field,int remaining,bool poetFaster,bool protectedTroll)
    {
        var poet=Pet(2908,659,659,poetFaster?(ushort)400:(ushort)200,2591,2590,2592,1401);
        poet.TalentId=28;poet.TalentLevel=1;poet.OwnStats=new(179,338,467,311);
        var troll=Pet(3446,563,563,300,3993,3994,3995,3996);
        troll.TalentId=126;troll.TalentLevel=1;troll.OwnStats=new(126,296,439,305);
        if(protectedTroll){troll.Guard.SkillId=3993;troll.Guard.Turns=4;}
        var state=new CombatModel().State;
        state.MyActiveIndex=state.RivalActiveIndex=1;state.Round=3;state.Bar=CombatBar.From(17);
        state.WeatherId=field;state.WeatherEndRound=(uint)(3+remaining);
        state.MySpirits.Add(poetSide?poet:troll);state.RivalSpirits.Add(poetSide?troll:poet);
        return state;
    }

    internal static void Check(CombatCatalog catalog)
    {
        int comparisons=0;
        foreach(bool poetSide in new[]{false,true})
        foreach(bool faster in new[]{false,true})
        foreach(bool guarded in new[]{false,true})
        foreach(var field in new (int Id,int Left)[]{(0,0),(16,1),(16,2),(18,4),(1,4),(15,3),(21,2)})
        {
            var state=Position(poetSide,field.Id,field.Left,faster,guarded);
            var forecast=BattleForecast.Build(state,catalog);
            var board=AdviceBoard.Capture(state,catalog,null,forecast);
            var action=BattleAdvisor.Recommend(state,catalog,forecast);
            Assert(action!=null && board.Allows(action.Slot),"有限对位应得到合法本地方案");
            if(!poetSide && !guarded)
                Assert(action?.Slot==1,"无睡眠免疫的巨魔未能可靠抢杀时先13防鸿篇");
            var poet=poetSide?state.MyActive!:state.RivalActive!;
            var troll=poetSide?state.RivalActive!:state.MyActive!;
            var effect=FixedDamageForecast.Estimate(state,catalog,poet,troll,catalog.Skill(2591)!,default,poetSide);
            Assert(effect.Details.Contains("双控斩杀")==!guarded,"招魂免异常按是否实际生效判断999");
            var fire=AdviceField.BeforeEffects(state,catalog,troll,poet,catalog.Skill(3995)!,!poetSide);
            if(field.Id is 15 or 16 or 21) Assert(fire.All(x=>x.Field==field.Id),"环境和锁场阻暴晒");
            comparisons++;
        }
        var danger=Position(true,1,4,true,true);
        danger.MyActive!.Hp=403;danger.MyActive.Guard.SkillId=2590;danger.MyActive.Guard.Turns=4;
        danger.RivalActive!.Hp=334;danger.RivalActive.Stages[2]=1;
        Assert(AdviceMatchup.FragranceLine(danger,false)?.Slot==2,"已有防控仍比较千古回血改天");
        danger.WeatherId=0;danger.LastRivalSkillId=3994;
        Assert(AdviceMatchup.FragranceLine(danger,false)==null,"刚被吞光记录后不盲选鸿篇铺场");
        Console.WriteLine($"史妹巨魔双向 {comparisons} 个局面通过，涵盖快慢、保护、七类场地。");
    }

    internal static void Print(CombatCatalog catalog)
    {
        Check(catalog);
        Console.WriteLine("以下是本地候选比较，按已知面板与配招计算，未模拟整局或统计胜率。");
        foreach(bool faster in new[]{false,true})
        foreach(var field in new (int Id,int Left)[]{(0,0),(16,1),(16,2),(18,4),(1,4),(15,3),(21,2)})
        foreach(bool poetSide in new[]{false,true})
        {
            var state=Position(poetSide,field.Id,field.Left,faster,false);
            var forecast=BattleForecast.Build(state,catalog);
            var action=BattleAdvisor.Recommend(state,catalog,forecast);
            Console.WriteLine($"我方{(poetSide?"史妹":"巨魔")} 史妹{(faster?"快":"慢")} 场{field.Id}余{field.Left} 推荐{action?.Slot} {action?.Reason}");
            Console.WriteLine($"候选估伤 {forecast.Outgoing}");
            Console.WriteLine($"对手分支 {forecast.Incoming}");
        }
        Console.WriteLine("边界涵盖概率命中与招魂有无。未把吞光四轮记录、异常持续与后续PP逐轮搜索合成全局最优。");
    }

    private static void Assert(bool condition,string message)
    {
        if(!condition)throw new InvalidOperationException("史妹巨魔对线失败 "+message);
    }
}

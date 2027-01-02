using MxClient.Core.Combat;

internal static class JanLeagueChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        const string bans="革凡普王 赛诺拉斯 姝绒 戟叶蓼 混沌石王 阿尔贝西 史小韵 圣湮伊莱娜 御械女帝 雪莉再生机 织魇帅帅";
        uint[] selected=[2374,2474,2762,3044,3114,3233,3333,2579,3149,3170,3205,3299,3300,3338,2743,2862,3116,3175,3400];
        var league=new BagLeague(catalog,"普通 石 机械",bans);
        var roster=BagLeague.Defaults().Where(p=>selected.Contains(p.Id)).ToArray();
        // Independent of any local replay directory. Derived from the final forms in luoke.db.
        (uint species,int start,int end)[] families=[
            (2374,1639,1640),(2474,1861,1864),(2762,2416,2418),(3044,2919,2921),
            (3114,3132,3135),(3233,3423,3425),(3333,3730,3732),(2579,2343,2346),
            (3149,3216,3218),(3170,3259,3261),(3205,3363,3365),(3299,3647,3649),
            (3300,3650,3652),(3338,3744,3748),(2743,2352,2354),(2862,2638,2640),
            (3116,3108,3116),(3175,3286,3288),(3400,3890,3893)];
        foreach(var (species,start,end) in families)
            for(int m=start;m<=end;m++)
                check(roster.Any(p=>p.Id==species && p.Moves.Contains((ushort)m)) &&
                    BattleSimulation.HasDedicatedRule(m),$"missing exclusive {species}/{m}");
        var monarch=roster.Single(p=>p.Id==2374);
        check(monarch.Talent==0 && monarch.Moves is [1640,1639,1410,1442] && BattleSimulation.HasDedicatedRule(1638),
            "先锋君主训练固定恶魔形态，旧回放保留白与黑");
        var old=monarch with { Moves=[1638,1639,1640,1442] };
        var restored=BagLeague.TrainingLoadouts([old,monarch with { Moves=[1410,1640,1639,1442] },monarch]).ToArray();
        check(restored is [{Moves:[1640,1639,1410,1442]}] && old.Moves[0]==1638,
            "合并训练目录和历史配招只选今天的君主，不修改旧记录");
        SimPet Pet(LeaguePet p)=>new(p.Id,1200,p.Moves,310,1200,p.Talent,Panel:new(360,350,360,350));
        BattleSimulation Game(SimPet[] a,SimPet[] b,int field=0,bool first=true) =>
            new(catalog,BattleLab.Load(new([],a,b,Weather:field,WeatherLeft:field==0?0:6),catalog),
                new("January league",[]){ReplayFirst=first});

        foreach(var p in roster)
        {
            string? issue=league.Issue(p);
            check(issue==null,issue??"legal moves");
            foreach(var move in p.Moves)
            {
                var sim=Game([Pet(p)],[new(2378,2500,[1768],200,Panel:new(350,350,350,350))]);
                sim.Play(move,1768);
                check(!sim.Unresolved && !sim.AppliedPartial && sim.PartialMoves.Length==0,
                    $"incomplete preset {p.Id}/{p.Talent}/{move} {string.Join(',',sim.PartialMoves)}");
            }
        }

        foreach(int talent in new[]{0,52})
            foreach(int fourth in new[]{1916,3297})
                check(roster.Any(p=>p.Id==3299 && p.Talent==talent && p.Moves[3]==fourth),
                    $"missing lizard preset {talent}/{fourth}");

        // Rotate the active pairs and exercise switches, status, repeated moves and KO replacements.
        var groups=roster.GroupBy(league.Element).Select(g=>g.DistinctBy(p=>p.Id).ToArray()).ToArray();
        LeaguePet[] Six(int start)=>groups.SelectMany(g=>new[]{g[start%g.Length],g[(start+1)%g.Length]}).ToArray();
        for(int i=0;i<selected.Length;i++)
        {
            var left=Six(i);
            var right=Six(i+2);
            check(league.Check(left)==null && league.Check(right)==null,"January 6v6 composition");
            var sim=Game(left.Skip(i%6).Concat(left.Take(i%6)).Select(Pet).ToArray(),
                right.Reverse().Select(Pet).ToArray(),first:i%2==0);
            var random=new Random(1000+i);
            for(int step=0;step<45;step++)
            {
                int Action(bool mine)
                {
                    int[] legal=sim.LegalActions(mine);
                    return legal[random.Next(legal.Length)];
                }
                if(sim.State.MySpirits.All(p=>p.Died) || sim.State.RivalSpirits.All(p=>p.Died))break;
                sim.Advance(Action(true),Action(false));
                check(!sim.Unresolved && !sim.AppliedPartial,$"January 6v6 {i}/{step}");
            }
        }

        SimPet fire=new(2579,2400,[2343,2344,2345,2346],300,Panel:new(350,350,350,350));
        SimPet target=new(2378,4000,[1768,247],320,Panel:new(350,350,350,350));
        var budget=catalog.Skill(247)!.PpMax;
        var other=catalog.Skill(1768)!.PpMax;
        foreach(int mode in new[]{0,1,2,3})
        {
            var sim=Game([fire],[target],mode==2?15:0,false);
            var foe=sim.State.RivalActive!;
            foe.ImmuneDebuff=mode is 1 or 2;
            foe.Stages[3]=mode==3?-2:2;
            foe.Stages[4]=1;
            var result=sim.Play(2346,247);
            check(result.Rival.Stages[3]==(mode==1?2:0),$"朱红烈焰清强 {mode}");
            check(result.Rival.Pp[0]==other-(mode==1?2:0) && result.Rival.Pp[1]==budget-1-(mode==2?0:2),
                $"朱红烈焰删 PP 分支 {mode} {string.Join(',',result.Rival.Pp)}");
            if(mode==0 || mode==3)
            {
                var mirror=Game([fire],[target],first:false);
                mirror.State.RivalActive!.Stages[3]=mode==3?2:-2;
                mirror.State.RivalActive!.Stages[4]=1;
                check(mirror.Play(2346,247).Rival.Hp[0]==result.Rival.Hp[0],"威力计算使用清强后的魔防");
            }
        }

        SimPet wolf=new(3116,600,[3112,3113,3115,3116],330,1200,50,Panel:new(350,350,350,350));
        var machine=catalog.Spirit(3175);
        var iron=Game([Pet(roster.First(p=>p.Id==3175))],[target],15);
        check(BattlePetSpeeds.FieldPanel(iron.State.MyActive!,310,15,catalog)==155 &&
            BattlePetSpeeds.FieldPanel(iron.State.RivalActive!,310,15,catalog)==310,"铁壁仅使机械系速度减半");
        check(AdviceField.PowerReduction(15,machine,1,1)==.5 &&
            AdviceField.PowerReduction(15,machine,2,2)==.5 &&
            AdviceField.PowerReduction(15,machine,2,0)==1 &&
            AdviceField.PowerReduction(15,machine,3,1)==1,"铁壁仅降低克制威力伤害");
        var stormPet=Pet(roster.Single(p=>p.Id==3300 && p.Moves.Contains((ushort)1305)));
        var soil=Game([stormPet with { Hp=500, Shield=400, Excited=false }],[target],9);
        var soilResult=soil.Play(1768,247);
        check(soilResult.Mine.Hp[0]==740,"沃土下泰山回复最大精力的20%");
        var quake=Game([stormPet],[target,target]);
        var quakeResult=quake.Play(1768,247);
        check(quakeResult.Rival.Hp[1]<target.Hp,"泰山场外波及");
        var storm=Game([stormPet],[target]);
        var opening=storm.Play(3651,247);
        var follow=storm.Play(1305,247);
        check(follow.Field==4 && follow.Rival.Hp[0]<opening.Rival.Hp[0]-75,"基态极矩续段与电磁风暴独立结算");
        var turn3=storm.Play(3650,247);
        check(storm.State.MyActive!.CrystalExcited==true && turn3.Rival.Hp[0]<follow.Rival.Hp[0],
            "电磁风暴后续段与雷暴激发");
        var charged=Game([stormPet with {Excited=true}],[target]);
        charged.Play(1305,247);
        charged.Play(1305,247);
        check(charged.State.MyActive!.CrystalExcited==true,"电磁风暴不消耗攻击次数");
        var basic=Game([Pet(roster.Single(p=>p.Id==3300 && p.Moves is [3650,3651,3652,1768])) with {Excited=true}],[target]);
        basic.Play(3652,247);
        basic.Play(3652,247);
        check(basic.State.MyActive!.CrystalExcited==false,"两次荷旋互生触发退回基态");
        var steel=Game([new(3300,1800,[1768,1647,3651,3650],330,1800,105)],[target]);
        steel.State.RivalActive!.Stages[1]=2;
        var howl=steel.Play(1647,247);
        check(howl.Rival.Stages[1]==0 && !steel.AppliedPartial,"钢铁战嚎先清正面强化");
        var guard=Game([wolf],[target]).Play(3112,247);
        check(guard.Field==15 && guard.Mine.Hp[0]>600,"钢铁守护回血及铁壁");
        var loaded=Game([wolf],[target],first:false);
        var axe=loaded.Fork().Play(3113,247);
        check(axe.Rival.Pp[1]==budget-5 && loaded.Play(3113,247).Rival.Pp[1]==budget-5,"分支独立消耗战斧导弹");
        var second=loaded.Play(3113,247);
        check(second.Rival.Pp[1]==budget-6,"第二次战斧不重复消耗特殊导弹");
    }
}

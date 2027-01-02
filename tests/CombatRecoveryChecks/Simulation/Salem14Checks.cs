using MxClient.Core.Combat;

internal static class Salem14Checks
{
    private sealed class Probe(CombatCatalog catalog):ZeroSearch(catalog)
    {
        internal (float Power,float[] Private,float[] All) Dynamic(BattleSimulation sim)
        {
            Vocabulary([int.MinValue,0,-3362,-3407,3814,3812,3813,3810,3910,3911,3912,3913,
                ..ContextKeys([0,118,119]),..Enumerable.Range(SkillEffectBase,SkillEffectColumns)],true);
            var x=new float[Width];
            Encode(sim.State,true,x,simulation:sim);
            float Value(int key,int plane)=>x[24+Array.IndexOf(ids,key)+plane*Actions];
            int song=(int)BattleSimulation.MarkKind.Song;
            return (Value(SkillEffectBase,1)*300,
                [x[8],x[9],Value(MarkBase+song,1),Value(MarkBase+song,2),Value(SlotBase,1),
                 Value(SlotBase,2),Value(SlotKindBase+2*song,0)],x);
        }
        internal float[] Read(BattleSimulation sim,bool extended)
        {
            int[] keys=[int.MinValue,0,-3362,-3407,3814,3812,3813,3810,BattleContextKey,TeamEffectKey];
            Vocabulary(extended?[..keys,StatusKey,ProtectionKey,MarkBase+(int)BattleSimulation.MarkKind.Song,TalentBase+118,TalentBase+119]:keys,true);
            var x=new float[Width];
            Encode(sim.State,true,x,simulation:sim);
            return x;
        }
    }

    internal static void Run(CombatCatalog catalog, Action<bool,string> check)
    {
        SimPet salem = new(3362,600,[3814,3812,3813,3810],310,MaxHp:1000,Talent:119,
            Panel:new(160,300,400,350),Pp:[7,8,8,4]);
        SimPet rival = new(3407,3000,[3910,3912,3913,3911],250,Panel:new(300,300,350,300));
        BattleSimulation Game(int field=0, bool mineFirst=true, Action<BattleState>? setup=null,
            SimLine.FollowRoll[]? follow=null, Action<uint>? hit=null)
        {
            var board = BattleLab.Load(new([],[salem],[rival],Weather:field,WeatherLeft:field>0?6:0),catalog);
            setup?.Invoke(board);
            return new(catalog,board,new("塞勒姆",[],MissMine:[1])
                {ReplayFirst=mineFirst,FollowRolls=follow,ObservePower=(mine,id,_)=>{if(mine)hit?.Invoke(id);}});
        }

        var presets=BagLeague.Defaults();
        var shared=BagLeague.Defaults(combine:true);
        var variants=shared.Where(p=>p.Id==3362).ToArray();
        check(variants.Select(p=>p.Talent).Distinct().Order().SequenceEqual(new ushort[]{118,119}) &&
              variants.GroupBy(p=>p.Talent).All(g=>g.Select(p=>string.Join(",",p.Moves.Order())).Distinct().Count()==5) &&
              variants.All(p=>p.Moves.All(id=>id is >=3810 and <=3814)), "塞勒姆两血脉均支持五选四");
        check(presets.All(p=>shared.Any(q=>q.Id==p.Id && q.Talent==p.Talent && p.Moves.SequenceEqual(q.Moves))) &&
              shared.All(p=>p.Moves.Distinct().Count()==4) &&
              shared.DistinctBy(p=>(p.Id,p.Talent,string.Join(",",p.Moves))).Count()==shared.Length,
              "共享池保留所有模板格位且无重复组合");
        var probe=new Probe(catalog);
        var zeroSongs=Game();
        var threeSongs=Game(setup:s=>s.MyActive!.Chorus=3);
        var zeroReading=probe.Dynamic(zeroSongs);
        var threeReading=probe.Dynamic(threeSongs);
        check(threeReading.Private.All(v=>v==0) && zeroReading.Power>0 &&
            Math.Abs(threeReading.Power-3*zeroReading.Power)<.001,
            "动态输入以试算威力区分三歌与零歌，专属层数列为零");
        check(threeSongs.SimulatedTurns==0 && threeSongs.State.MyActive!.Chorus==3 &&
            threeSongs.State.MyActive!.KnownPpAt(0)==7 && threeSongs.State.RivalActive!.Hp==3000 &&
            threeReading.All.SequenceEqual(probe.Dynamic(threeSongs).All),
            "逐招试算不更改原局面、PP、目标或回合数");
        var clean=Game();
        clean.SkillRoll=159999;
        clean.PowerDraw=new(1,0);
        check(zeroReading.All.SequenceEqual(probe.Dynamic(clean).All),
            "试算不读取实战随机结果");
        var empty=Game(setup:s=>s.MyActive!.SetKnownPp(0,0));
        check(empty.SkillEffects(true)[0]==0 && empty.SkillEffects(true)[24]>0,
            "零 PP 跳过且技能槽不重排");
        threeSongs.Play(3814,3910);
        check(!threeReading.All.SequenceEqual(probe.Dynamic(threeSongs).All) &&
            threeSongs.SkillEffects(true).SequenceEqual(threeSongs.Fork().SkillEffects(true)),
            "回合推进后试算刷新且与独立副本一致");
        var recitativeSample=Game();
        var ariaSample=Game(setup:s=>s.MyActive!.TalentId=118);
        check(probe.Read(recitativeSample,false).SequenceEqual(probe.Read(ariaSample,false)) &&
              !probe.Read(recitativeSample,true).SequenceEqual(probe.Read(ariaSample,true)) &&
              recitativeSample.LegalActions(true).SequenceEqual(ariaSample.LegalActions(true)),
              "同配招换血脉只改变新词表输入，不增加动作");
        var first=probe.Read(ariaSample,true);
        var dormant=Game(setup:s=>s.MyActive!.TalentLevel=0);
        var absent=probe.Read(dormant,true);
        dormant.State.MyActive!.Chorus=dormant.State.RivalActive!.Melody=2;
        check(first[36]==1f && first[51]==0 && first[66]==0 && absent[36]==0 &&
              absent.SequenceEqual(probe.Read(dormant,true)),"未觉醒及其他物种忽略歌曲字段，区别于已觉醒零层");
        ariaSample.State.MyActive!.Melody=3;
        ariaSample.State.MyActive!.Chorus=1;
        ariaSample.State.RivalActive!.Charmed=true;
        check(first.Zip(probe.Read(ariaSample,true)).Count(z=>z.First!=z.Second)==3,"旋律、歌曲和敌方魅惑独立编码");
        check(salem.Skills.All(id=>BattleSimulation.HasDedicatedRule(id)), "塞勒姆四招均有专用结算");
        check(BattleMatchup.Relation(6,19,null,20,true)==1 && BattleMatchup.Relation(6,19,null,20,false)==-1 &&
            BattleMatchup.Relation(6,19,null,0,true)==-1,"神火抵抗冰，咏叹调仅在星云天气下改为克制");
        check(Enumerable.Range(0,5).Select(BloodRules.SalemSongMultiplier).SequenceEqual([1d,2,2.5,3,3]),
            "未吟唱无增威，首歌提升一倍，最多三歌");
        int SongHit(int songs)
        {
            var board=BattleLab.Load(new([],[salem],[rival]),catalog);
            board.MyActive!.Chorus=songs;
            int amount=0;
            var game=new BattleSimulation(catalog,board,new("223359 宣叙",[])
                {ReplayFirst=true,ObservePower=(mine,_,value)=>{if(mine)amount=value;}});
            game.Play(3814,3910);
            return amount;
        }
        int baseHit=SongHit(0);
        check(baseHit>0 && Math.Abs(SongHit(1)-baseHit*2)<=6,"宣叙首歌按两倍基础威力攻击");
        var guard = Game(setup:s=>s.MyActive!.Stages[3]=-2);
        var protectedTurn = guard.Play(3810,3913);
        check(protectedTurn.Mine.Hp[0]>900 && protectedTurn.Mine.Stages[3]==0 &&
            protectedTurn.Mine.Guards.Contains(6), "瑶阶先净化，回复六成并开启六回合减伤");

        var cloud = Game(setup:s=>s.MyActive!.Stages[2]=2);
        var hail = cloud.Play(3812,3910);
        check(hail.Field==3 && hail.Mine.Stages[2]==0 && hail.Mine.Pp[0]==8 &&
            hail.Mine.Hp[0]>600 && cloud.State.MyActive!.Melody==0, "流云先开冰雹，重置自身并吸血，冰雹不算环境");

        var melody = Game(field:24,mineFirst:false,setup:s=>s.MyActive!.Melody=4);
        var recitative = melody.Play(3814,3910);
        check(melody.State.MyActive!.Chorus==1 && melody.State.MyActive.Melody==0 &&
            recitative.Mine.Stages[4]==1 && recitative.Mine.Pp is [6,9,9,5],
            "宣叙环境内威力技第五段旋律转歌，回其余三个技能 PP");

        var cut = Game(field:24,setup:s=>s.WeatherEndRound=s.Round+3);
        check(cut.Play(3812,3910).Field==24 && cut.State.MyActive!.Chorus==1,
            "流云开冰雹失败并提前清除环境时，宣叙唱一首歌");
        var expire = Game(field:24,setup:s=>s.WeatherEndRound=s.Round+1);
        expire.Play(3810,3910);
        check(expire.State.MyActive!.Chorus==0 && expire.State.MyActive.Melody==2,
            "环境自然到期后宣叙的无场变化招获两段旋律");

        var charm = Game();
        charm.Play(3810,3910);
        charm.Play(3810,3910);
        check(!charm.State.RivalActive!.Charmed,"连续二回合尚未魅惑");
        charm.Play(3810,3910);
        check(charm.State.RivalActive.Charmed,"连续三回合触发魅惑");

        List<uint> hits = [];
        var aria = Game(setup:s=>{s.MyActive!.Chorus=1;s.RivalActive!.Charmed=true;s.RivalActive.Stages[3]=3;},
            follow:[new(2,true,3813,false,true)],hit:hits.Add);
        var start = aria.Play(3813,3913);
        check(start.Rival.Stages[3]==0 && start.Rival.Pp[2]==6 && start.Mine.Pp[3]==5 &&
            hits.SequenceEqual([3813u]), $"萦空首段必中，清正强、删当前招三 PP，魅惑时回瑶阶 ({start.Rival.Stages[3]}, {start.Rival.Pp[2]}, {start.Mine.Pp[3]}, {string.Join(',',hits)})");
        aria.Play(3810,3910);
        check(hits.SequenceEqual([3813u]), "萦空第一续段独立未命中");
        aria.Play(3810,3910);
        aria.Play(3810,3910);
        check(hits.SequenceEqual([3813u,3813u]), "萦空第二续段命中且无需消耗主动技能 PP");

        var machine = new SimPet(2862,1600,[2640,2639,2638,2195],290,Talent:31,Panel:new(450,350,190,350));
        var machineBoard = BattleLab.Load(new([],[salem],[machine],Weather:24,WeatherLeft:6),catalog);
        int power = 0;
        var shell = new BattleSimulation(catalog,machineBoard,new("机械龙护壳受击次序",[])
            {ReplayFirst=true,ObservePower=(mine,_,amount)=>{if(mine)power=amount;}});
        int fixedDamage = shell.Play(3813,2640).RivalLoss - power;
        int resist = BattlePanelEstimate.From(machineBoard.RivalActive!,catalog.Spirit(2862),null)[3];
        check(power>0 && fixedDamage==Math.Min(120,resist/5)/2,
            $"萦空先威力，固伤按机械护壳第二段减免 ({fixedDamage})");

        var history = Game(setup:s=>
        {
            var before = ExperienceBoard.Capture(s);
            s.RivalActive!.Charmed = true;
            var after = ExperienceBoard.Capture(s);
            s.Round = 3;
            s.SimHistory = BattleSimulation.RecordedEvents([new(3,before,[new("Mine",1,"Skill",1,3813)],after)]);
        },hit:hits.Add);
        hits.Clear();
        history.Play(3810,3910);
        check(hits.Count==0,"成品回放在萦空主动招之后才魅惑，下一回合不凭空生成续段");
    }
}

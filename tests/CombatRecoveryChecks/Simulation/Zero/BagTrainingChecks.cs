using MxClient.Core.Combat;

internal static class BagTrainingChecks
{
    internal static void Repeat(CombatCatalog catalog,string directory,string opponent,string tag)
    {
        var reports=new[]{directory,Path.Combine(directory,"未通过")}.Where(Directory.Exists)
            .SelectMany(dir=>Directory.EnumerateFiles(dir,"系别*.json"))
            .Where(f=>Path.GetFileNameWithoutExtension(f).EndsWith("-"+tag,StringComparison.Ordinal))
            .Order().ToArray();
        if(reports.Length==0)throw new FileNotFoundException("没有匹配的训练存档");
        var first=System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(File.ReadAllText(reports[0]));
        T Get<T>(string name)=>System.Text.Json.JsonSerializer.Deserialize<T>(first.GetProperty(name).GetRawText())!;
        var mine=Get<BagMember[]>("mine");
        var held=Get<LeaguePet[][]>("validation");
        var cfg=Get<BagTrainer.Settings>("cfg");
        int seed=cfg.Seed+200000;
        string output=Path.Combine(directory,"repeat-"+tag);
        Directory.CreateDirectory(output);
        foreach(string model in reports.Select(f=>Path.ChangeExtension(f,".net")).Append(opponent))
        {
            string path=Path.Combine(output,Path.GetFileNameWithoutExtension(model)+".json");
            if(File.Exists(path))continue;
            if(model!=opponent)
            {
                var current=System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(
                    File.ReadAllText(Path.ChangeExtension(model,".json")));
                foreach(var key in new[]{"session","cfg","validation","mine"})
                    if(first.GetProperty(key).GetRawText()!=current.GetProperty(key).GetRawText())
                        throw new InvalidDataException("复测报告不属于同一批次");
            }
            var outcomes=new BagTrainer(catalog).ReplayEvaluation(mine,held,model,opponent,cfg.Visits,seed,default);
            var score=Enumerable.Range(0,4).Select(i=>outcomes.Count(x=>x==i)).ToArray();
            Console.WriteLine($"{Path.GetFileName(model)} {cfg.Visits} 搜索 {string.Join('/',score)}");
            File.WriteAllText(path,System.Text.Json.JsonSerializer.Serialize(new{seed,score,outcomes,cfg.Visits}));
        }
    }
    internal static void Compare(CombatCatalog catalog,string previous,string stage,string rival,string target)
    {
        var old=System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(File.ReadAllText(previous));
        var next=System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(File.ReadAllText(stage));
        T Read<T>(System.Text.Json.JsonElement obj,string key)=>
            System.Text.Json.JsonSerializer.Deserialize<T>(obj.GetProperty(key).GetRawText())!;
        var mine=Read<BagMember[]>(next,"mine");
        var held=Read<uint[][]>(old,"validation");
        var test=Read<LeaguePet[][]>(next,"validation").Take(held.Length).ToArray();
        var cfg=Read<BagTrainer.Settings>(next,"cfg");
        if(test.Length!=held.Length || !test.Zip(held).All(t=>t.First.Select(p=>p.Id).SequenceEqual(t.Second)) ||
           Read<BagTrainer.Settings>(old,"cfg").Seed!=cfg.Seed)
            throw new InvalidDataException("验证阵容或种子不一致");
        int[] Score(int[] outcomes)=>Enumerable.Range(0,4).Select(i=>outcomes.Count(x=>x==i)).ToArray();
        var comparisons=new List<object>();
        foreach(var file in new[]{previous,stage})
        foreach(int visits in new[]{48,128})
        {
            var net=Path.ChangeExtension(file,".net");
            var outcomes=new BagTrainer(catalog).ReplayEvaluation(mine,test,net,rival,visits,cfg.Seed,default);
            int[] score=Score(outcomes);
            Console.WriteLine($"{Path.GetFileName(net)} {visits} 搜索 {string.Join('/',score)}");
            if(file==previous && visits==48 && !score.SequenceEqual(Read<int[]>(old.GetProperty("report"),"Candidate")) ||
               file==stage && visits==128 && !outcomes.SequenceEqual(Read<int[]>(next,"outcomes").Take(test.Length)))
                throw new InvalidDataException("未复现原对测");
            comparisons.Add(new{model=Path.GetFileName(net),visits,score,outcomes});
        }
        File.WriteAllText(target,System.Text.Json.JsonSerializer.Serialize(comparisons));
    }

    private static void CheckOpening(LeaguePet[] roster)
    {
        var bag=roster.Select((p,i)=>new TeamPet(i+1,(int)p.Id,100,
            p.Moves.Select(id=>new TeamSkill(id,4)).ToArray(),(uint)(i+30)){
            BagMaxHp=500,PanelAttack=330,PanelDefense=310,PanelMagic=400,PanelMagicDefense=300,PanelSpeed=280
        }).ToArray();
        var state=new CombatModel().State;
        state.MyActiveIndex=1;
        state.MyGuardianStats=new(50,40,30,20,10);
        foreach(var p in bag)
        {
            var s=new SpiritState{Id=(uint)p.Species,Index=p.Slot,Level=100,Hp=100,MaxHp=680,
                TalentId=88,TalentLevel=1,Sex=1,Affiliation=3,Closeness=75};
            for(int i=0;i<4;i++)s.SkillIds[i]=p.Skills[i].Id;
            new BattleGear(90,0,0,65,10,130).Restore(s);
            state.MySpirits.Add(s);
        }
        var team=BagMember.Calibrate(bag.Reverse().ToArray(),state);
        if(!team.Select(p=>p.Pet.Id).SequenceEqual(roster.Select(p=>p.Id)) ||
            team.Any(m=>m.Hp!=680 || m.Stats!=new BattlePanelStats(460,340,420,375) ||
                m.Speed!=290 || m.Pet.Talent!=88 || m.Bond!=3 || m.Close!=75 ||
                m.OpeningHp!=100 || m.OpeningPp?.SequenceEqual(new byte[]{4,4,4,4})!=true))
            throw new InvalidDataException("开局属性与装备加成错误");
        void Reject()
        {
            try{BagMember.Calibrate(bag,state);}
            catch(InvalidDataException){return;}
            throw new InvalidDataException("错误快照通过校准");
        }
        state.MySpirits[2].SkillIds[0]=0;
        Reject();
        state.MySpirits[2].SkillIds[0]=bag[2].Skills[0].Id;
        state.MyGuardianStats=null;
        Reject();
    }

    internal static void Run(CombatCatalog catalog,string dir,string backend)
    {
        string Html(string name)=>LeagueBulletin.Decode(File.ReadAllBytes(Path.Combine(dir,name+".html")));
        LeagueBulletin News(DateOnly date)
        {
            var (uri,fri)=LeagueBulletin.Find(Html("league-news"),date);
            return LeagueBulletin.Parse(Html(Path.GetFileNameWithoutExtension(uri.AbsolutePath)),fri,uri,date);
        }
        var now=News(new(2026,12,31));
        var friday=News(new(2027,1,1));
        var tue=News(new(2027,1,5));
        Console.WriteLine(now);
        if(now.Start!=new DateOnly(2026,12,29) || !now.Banned.Contains("黑小虎") ||
            now.LadderBanned?.Contains("迪斯佩尔")!=true || friday.Allowed!="普通、石、机械" ||
            tue.Allowed!="萌、虫、水" || friday.LadderBanned!=tue.LadderBanned ||
            LeagueBulletin.Period(new(2027,1,4))!=friday.Start)throw new InvalidDataException("公告跨年或分期错误");
        using var page=new System.Drawing.Bitmap(Path.Combine(dir,"game.png"));
        var screen=MxClient.UI.LeaguePageReader.Read(page,catalog);
        if(!screen.Banned.Split('、').ToHashSet().SetEquals(now.Banned.Split('、')))throw new InvalidDataException("名单与游戏不一致");
        var rule=new BagLeague(catalog,now.Allowed,now.Banned);
        var presets=BagLeague.Defaults();
        LeaguePet Pick(uint id)=>presets.First(p=>p.Id==id);
        var roster=new uint[]{2941,3366,3229,2378,3174,3109}.Select(Pick).ToArray();
        CheckOpening(roster);
        var illegal=roster.ToArray();
        illegal[0]=Pick(2376);
        if(rule.Check(roster)!=null || rule.Check(illegal)==null || rule.Issue(new(3261,0,[]))?.Contains("禁赛")!=true)
            throw new InvalidDataException("阵容验证失败 "+rule.Check(roster));
        illegal[4]=Pick(3307);
        if(rule.Check(illegal)?.Contains("不可同时")!=true)throw new InvalidDataException("互斥未拦截");
        var pool=rule.Opponents(roster,[roster],32);
        if(pool.Test.Concat(pool.Train).Any(t=>rule.Check(t)!=null))throw new InvalidDataException("对手违规");
        string Key(LeaguePet[] team)=>string.Join(",",team.Select(p=>p.Id).Order());
        if(!pool.Train[0].SequenceEqual(roster) || pool.Train.Select(Key).Intersect(pool.Test.Select(Key)).Any())
            throw new InvalidDataException("镜像阵容或测试隔离有误");
        var mine=roster.Select((p,i)=>new BagMember(p,700,new(485,430,400,370),(ushort)(300+i),3,1,100,"模拟")).ToArray();
        if(backend=="window")
        {
            using var form=new MxClient.UI.BagTrainingForm(catalog,()=>throw new Exception(),()=>throw new Exception(),
                ()=>true,(_,_)=>throw new Exception());
            const System.Reflection.BindingFlags flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
            void Set(string field,string value)=>((System.Windows.Forms.Control)form.GetType().GetField(field,flags)!.GetValue(form)!).Text=value;
            Set("types",now.Allowed);
            Set("bans",now.Banned);
            Set("ladder",now.LadderBanned!);
            Set("source","官网  12/29 至 12/31    天梯名单仅供参考");
            Set("status","背包符合本期系别规则，可以开始训练。");
            form.GetType().GetMethod("Display",flags)!.Invoke(form,[mine]);
            void Prepare(System.Windows.Forms.Control c)
            {
                _=c.Handle;
                foreach(System.Windows.Forms.Control child in c.Controls)Prepare(child);
            }
            Prepare(form);
            using var image=new System.Drawing.Bitmap(form.Width,form.Height);
            form.DrawToBitmap(image,new System.Drawing.Rectangle(0,0,image.Width,image.Height));
            image.Save(Path.Combine(dir,"bag-window.png"));
            return;
        }
        string location=Path.Combine(dir,"train-"+backend);
        Directory.CreateDirectory(location);
        bool quick=backend.StartsWith("quick");
        bool replay=backend.StartsWith("replay");
        LeaguePet[][] history=[roster];
        if(replay)
        {
            var latest=Directory.EnumerateFiles(BattleExperienceStore.Root,"*.json").OrderDescending().Take(100)
                .Select(f=>System.Text.Json.JsonSerializer.Deserialize<BattleExperience>(File.ReadAllText(f)))
                .Where(m=>m?.Mode==21 && m.Steps.Length>0).Select(m=>m!.Steps[0].Before).ToArray();
            history=latest.Select(b=>b.Rival.OrderByDescending(p=>p.Active).ThenBy(p=>p.Index).Select(LeaguePet.From).ToArray()).ToArray();
            mine=latest.First().Mine.OrderBy(p=>p.Index).Select(p=>{
                if(p.Gear==null || p.Guardian==null || p.Panel==null || p.PanelSpeed==null || p.Index==1 && !p.Active)
                    throw new InvalidDataException("回放缺少完整面板或开局首发不符");
                var pet=new TeamPet(p.Index,(int)p.Species,100,p.Moves().Select(m=>new TeamSkill(m.Id,m.Pp!.Value)).ToArray())
                {
                    PanelAttack=p.Panel.Attack,PanelDefense=p.Panel.Defense,PanelSpeed=p.PanelSpeed,
                    PanelMagic=p.Panel.MagicAttack,PanelMagicDefense=p.Panel.MagicDefense,BagMaxHp=p.MaxHp
                };
                var m=BagMember.Read(pet,p);
                if(m.Source!="背包＋历史配装")throw new InvalidDataException("缺少校准面板");
                return m with {OpeningHp=p.Hp,OpeningPp=p.Moves().Select(x=>x.Pp!.Value).ToArray(),Source="最近系别回放"};
            }).ToArray();
            Console.WriteLine(string.Join("、",mine.Select(m=>catalog.Spirit(m.Pet.Id)!.Name+" "+m.Hp+"血 "+m.Speed+"速")));
        }
        string name=backend.Contains("3072")?"灿灿号 3072局 · 78宠":ZeroSearch.BuiltIn;
        bool stages=backend=="replaycuda3072-stages";
        int games=stages?4096:replay?256:quick?64:4;
        var report=new BagTrainer(catalog).Run(mine,rule,history,new(name,games,stages?128:replay||quick?48:16,
            stages?128:replay?32:quick?16:3,331,backend.Contains("cuda"),stages),location,
            line=>Console.WriteLine($"{DateTime.Now:HH:mm:ss} {line}"),default);
        if(report.Completed!=games || report.Rows==0 || !File.Exists(Path.Combine(location,
            report.Passed?"":"未通过",report.Name+".net")))throw new InvalidDataException("候选模型未正确保存");
        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(report));
    }
}

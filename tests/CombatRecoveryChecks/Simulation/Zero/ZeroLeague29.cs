using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private const string LeagueDir=Dir+"/league29";
    private const string CurrentLeagueDir=Dir+"/league30";
    private ZeroTrial? baseline;
    private Network? baselineNet;

    private Network LoadModel(string folder,string name)
    {
        var (keys,model,panels)=ReadExternal(folder,name);
        Vocabulary(keys,panels);
        return model;
    }

    private void League(string edition,string[] args)
    {
        string folder=Dir+"/"+edition;
        bool tiger=edition=="league30";
        bool family=edition=="league38";
        bool eagle=family || edition=="league37";
        bool panels=eagle || edition is "league35" or "league35plus" or "league36";
        bool expanded=edition=="league30plus" || panels;
        Directory.CreateDirectory(folder);
        const int held=1;
        var train=new List<Start>();
        var validation=new List<Start>();
        var challenge=new List<Start>();
        var test=new List<Start>();
        var openings=new List<Start>();
        var required=new HashSet<int>();
        var variants=new List<Start>();
        if(family) required.Add(-2377);
        foreach(int i in Enumerable.Range(0,eagle?18:edition=="league36"?16:edition=="league35plus"?15:panels?14:expanded?13:tiger?10:8))
        {
            var log=Load(Matches[i]);
            if(log.Mode!=21)throw new InvalidDataException(Matches[i]);
            if(expanded)
            {
                WeeklyRules(log.Steps[0].Before.Mine);
                WeeklyRules(log.Steps[0].Before.Rival);
            }
            foreach(var step in log.Steps)
            foreach(var board in new[]{step.Before,step.After})
            foreach(var p in board.Mine.Concat(board.Rival))
            {
                required.Add(-(int)p.Species);
                foreach(var slot in new[]{p.Slot1,p.Slot2,p.Slot3,p.Slot4})
                    if(slot!=null && slot.Id>0)required.Add(slot.Id);
            }
            var positions=Positions(i);
            openings.Add(positions[0]);
            if(i==held){test.AddRange(positions);continue;}
            var first=positions[0].State;
            if(first.Round!=0 || first.MySpirits.Count!=6 || first.RivalSpirits.Count!=6)
                throw new InvalidDataException("需要完整初始阵容");
            // Use only pre-action boards, never the recorded outcome. The instant exit
            // contributes a roster only. Reserve unseen opening pairs for validation/test.
            train.AddRange(positions);
            foreach(var a in first.MySpirits)
            foreach(var b in first.RivalSpirits)
            {
                if(a.Index==first.MyActiveIndex && b.Index==first.RivalActiveIndex)continue;
                var s=first.Copy();
                s.MyActiveIndex=a.Index;
                s.RivalActiveIndex=b.Index;
                var sim=Create(s,new("live",[]));
                if(sim.PartialMoves.Length!=0)throw new InvalidDataException(string.Join(",",sim.PartialMoves));
                var item=new Start(i,-(a.Index*10+b.Index),s,sim.LegalActions(true));
                int shift=(b.Index-a.Index+6)%6;
                if(shift==1)validation.Add(item);
                else if(shift==2)challenge.Add(item);
                else {train.Add(item);train.Add(item);}
                // Augment only fresh openings. Keep both the original and all variants
                // in the same split. RandomBuilds recalculates HP and panels by species.
                if(!family)continue;
                foreach(bool mine in new[]{true,false})
                {
                    var lead=mine?a:b;
                    if(!PoisonQueenRules.AppliesTo(lead.Id))continue;
                    foreach(uint form in new uint[]{2376,2377,2378})
                    {
                        if(form==lead.Id || (mine?s.MySpirits:s.RivalSpirits).Any(p=>p.Id==form))continue;
                        var copy=s.Copy();
                        (mine?copy.MyActive!:copy.RivalActive!).Id=form;
                        var variant=item with {State=copy};
                        (shift==1?validation:shift==2?variants:train).Add(variant);
                    }
                }
            }
        }
        var keys=train.SelectMany(s=>s.State.MySpirits.Concat(s.State.RivalSpirits))
            .SelectMany(p=>p.SkillIds.Select(id=>(int)id).Append(-(int)p.Id))
            .Where(k=>k!=0).Distinct().Order().Prepend(0).Prepend(int.MinValue).ToArray();
        if(!required.SetEquals(keys.Skip(2)))throw new InvalidDataException("阵容或技能未覆盖");
        Vocabulary(keys,panels);
        Console.WriteLine($"{edition} species={keys.Count(k=>k<0)-1} skills={keys.Count(k=>k>0)} width={Width} train={train.Count} valid={validation.Count} test={test.Count} extra={challenge.Count}");
        // Compare on the existing league split, using each model's own feature indices.
        if(family && args is ["trace",var version,var opening,var seed,var attempts])
        {
            if(!System.Text.RegularExpressions.Regex.IsMatch(version,"^[A-Za-z0-9_-]+$"))throw new ArgumentException();
            var start=RandomBuilds(challenge[int.Parse(opening)],int.Parse(seed),out _);
            baseline=new ZeroTrial(catalog);
            baselineNet=baseline.LoadModel(folder,"gen2");
            foreach(string model in new[]{"seed",version})
            {
                var net=LoadModel(Dir+"/ladder10",model);
                var log=new List<string>();
                var result=Game(start,int.Parse(seed),int.Parse(attempts),net,1,null,trace:log);
                Console.WriteLine($"{model} {result.Outcome} {result.Rounds}");
                File.WriteAllLines($"{Dir}/ladder10/trace_{model}_{seed}.txt",log);
            }
            return;
        }
        if(family && args is ["transfer" or "trial",var candidate,var output,var trials,var budget,var roll])
        {
            foreach(string value in new[]{candidate,output})
                if(!System.Text.RegularExpressions.Regex.IsMatch(value,"^[A-Za-z0-9_-]+$"))
                    throw new ArgumentException("无效的实验名称");
            int times=int.Parse(trials),nodes=int.Parse(budget);
            if(times<1 || nodes<10)throw new ArgumentOutOfRangeException();
            baseline=new ZeroTrial(catalog);
            baselineNet=baseline.LoadModel(folder,"gen2");
            var challenger=LoadModel(candidate=="gen2"?folder:Dir+"/ladder10",candidate);
            if(!keys.All(ids.Contains))throw new InvalidDataException("缺少系别词表");
            string path="ladder10/league_"+output;
            var pool=args[0]=="trial"?validation.GroupBy(s=>s.Match).SelectMany(g=>g.Take(2)).ToList():challenge;
            string Digest(string file)=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(file)));
            string candidateHash=Digest(candidate=="gen2"?folder+"/gen2.net":Dir+"/ladder10/"+candidate+".net");
            string opponentHash=Digest(folder+"/gen2.net");
            Batch(path,pool,checked(times*pool.Count),nodes,int.Parse(roll),challenger,true,0);
            File.WriteAllText($"{Dir}/{path}.meta.json",JsonSerializer.Serialize(new{
                candidateHash,opponentHash,
                candidate,opponent="league38/gen2",split=args[0],sources=Matches,openings=pool.Count,times,nodes,roll}));
            return;
        }
        if(family && args is ["transfer-time",..var models] && models.Length>0)
        {
            var runs=new List<(string Name,ZeroTrial Agent,Network Model)>();
            foreach(string model in models.Prepend("gen2"))
            {
                if(!System.Text.RegularExpressions.Regex.IsMatch(model,"^[A-Za-z0-9_-]+$"))
                    throw new ArgumentException("无效的模型名称");
                var agent=new ZeroTrial(catalog);
                var net=agent.LoadModel(model=="gen2"?folder:Dir+"/ladder10",model);
                runs.Add((model,agent,net));
                agent.Decide(openings[0],net,256,0);
            }
            var rows=new List<object>();
            for(int i=0;i<openings.Count;i++)
            for(int j=0;j<runs.Count;j++)
            {
                var (model,agent,net)=runs[(i+j)%runs.Count];
                var d=agent.Decide(openings[i],net,DefaultVisits,940000+i);
                if(d.visits!=DefaultVisits || !openings[i].Legal.Contains(d.move))
                    throw new InvalidDataException("未完成合法首发决策");
                rows.Add(new{model,source=i,d.visits,d.ms,d.move});
            }
            string timing=models.Length==2?$"timing_{models[1]}":"timing";
            File.WriteAllText($"{Dir}/ladder10/{timing}.json",JsonSerializer.Serialize(rows));
            Console.WriteLine($"timings {rows.Count} at {DefaultVisits} visits");
            return;
        }
        if(args is ["inspect"] or ["schema"])
        {
            if(args[0]=="schema")File.WriteAllText($"{folder}/schema.json",JsonSerializer.Serialize(new{ids,Width,panels}));
            return;
        }
        if(args is ["smoke"])
        {
            var model=LoadModel(folder,"gen2");
            if(!ids.SequenceEqual(keys))throw new InvalidDataException(edition+" schema mismatch");
            var cases=openings.Concat(challenge).Concat(variants.Select((v,i)=>RandomBuilds(v,280000+i,out _))).ToArray();
            var species=cases.SelectMany(s=>new[]{s.State.MyActive!.Id,s.State.RivalActive!.Id}).Distinct().Count();
            if(species!=keys.Count(k=>k<0)-1)throw new InvalidDataException("missing active species");
            var timing=new List<double>();
            foreach(var start in cases)
            {
                var d=Decide(start,model,4096,280000+timing.Count);
                if(d.visits!=4096||!start.Legal.Contains(d.move))throw new InvalidDataException("invalid decision");
                timing.Add(d.ms);
            }
            timing.Sort();
            Console.WriteLine($"4096 visits: {cases.Length} cases, {species} species, median {timing[timing.Count/2]:F0} ms, max {timing[^1]:F0} ms");
            return;
        }
        if(args.Length is <5 or >6)throw new ArgumentException(edition+" train|valid|test|challenge|openings|tiger|eagle name count visits seed [model]");
        var set=args[0] switch {"train"=>train,"valid"=>validation,"test"=>test,"challenge"=>challenge,
            "openings"=>openings,
            "tiger" when tiger=>challenge.Where(s=>s.State.RivalSpirits.Any(p=>p.Id==2604)).ToList(),
            "eagle" when eagle=>challenge.Where(s=>s.State.RivalActive?.Id==3250).ToList(),
            "forms" when family=>variants,
            "new" when expanded=>challenge.Where(s=>s.Match>=(eagle?16:10)).ToList(),
            _=>throw new ArgumentException(args[0])};
        bool arena=args[0] is "test" or "challenge" or "openings" or "tiger" or "eagle" or "new" or "forms";
        string name=args[1];
        if(!System.Text.RegularExpressions.Regex.IsMatch(name,"^[A-Za-z0-9_-]+$")||name=="schema")
            throw new ArgumentException(name);
        var schema=$"{folder}/schema.json";
        if(args[0]=="train" && args.Length==5)
            File.WriteAllText(schema,JsonSerializer.Serialize(new{ids,Width,panels}));
        using(var doc=JsonDocument.Parse(File.ReadAllText(schema)))
            if(!doc.RootElement.GetProperty("ids").Deserialize<int[]>()!.SequenceEqual(ids))
                throw new InvalidDataException(edition+" schema mismatch");
        Network? network=args.Length==6?new Network($"{folder}/{args[5]}.net",ids,Width):null;
        if(arena)
        {
            if(network==null)throw new ArgumentException("missing challenger");
            baseline=new ZeroTrial(catalog);
            baselineNet=baseline.LoadModel(family?Dir+"/league37":eagle?Dir+"/league36":edition=="league36"?Dir+"/league35plus":panels?Dir+"/league30plus":expanded?CurrentLeagueDir:tiger?LeagueDir:Dir,"gen2");
        }
        int count=int.Parse(args[2]),visits=int.Parse(args[3]);
        if(count<=0||visits<10)throw new ArgumentOutOfRangeException();
        Batch(edition+"/"+name,set,count,visits,int.Parse(args[4]),network,arena,0);
    }
}

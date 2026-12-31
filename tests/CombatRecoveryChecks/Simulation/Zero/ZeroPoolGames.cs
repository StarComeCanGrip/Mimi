using System.Text.Json;
using System.Diagnostics;
using System.IO.Compression;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    // Preserve both intact, observed six-pet teams. Select opponents only within
    // the same game mode. Reserve original matchups for regression tests.
    private bool saveTeams;
    private void PoolGames(string[] args,bool context=false)
    {
        saveTeams=context;
        if(args.Length<8)throw new ArgumentException("pool name count visits seed offset model replay ...");
        string name=args[0];
        if(!System.Text.RegularExpressions.Regex.IsMatch(name,"^[A-Za-z0-9_-]+$"))throw new ArgumentException();
        const string root=Dir+"/continuous";
        Directory.CreateDirectory(root);
        int count=int.Parse(args[1]), visits=int.Parse(args[2]), seed=int.Parse(args[3]);
        long offset=long.Parse(args[4]);
        if(count<=0 || visits<10 || offset<0)throw new ArgumentException();
        string model=Path.GetFullPath(args[5]);
        // Optional coverage batch: observed loadouts and opposing leads only.
        // No move or outcome is forced, and the roster-pair holdout still applies.
        var focus=new List<(uint pet,int move,uint foe)>();
        int fileStart=6;
        while(context && fileStart<args.Length && args[fileStart]=="--focus")
        {
            var spec=args[fileStart+1].Split(':');
            if(spec.Length!=3)throw new ArgumentException("--focus species:move:opponent (0 = any)");
            focus.Add((uint.Parse(spec[0]),int.Parse(spec[1]),uint.Parse(spec[2])));
            fileStart+=2;
        }
        bool Focus(AdvicePet p,uint foe)=>focus.Any(f=>p.Species==f.pet && (f.foe==0 || f.foe==foe)
            && (f.move==0 || p.Moves().Any(x=>x.Id==f.move)));
        var (labels,net,panels)=ReadExternal(Path.GetDirectoryName(model)!,Path.GetFileNameWithoutExtension(model));
        Vocabulary(labels,panels);
        string Key(AdvicePet[] pets)=>string.Join(",",pets.Select(p=>p.Species).Order());
        var groups=new Dictionary<byte,List<AdvicePet[]>>();
        var held=new HashSet<(string,string)>();
        foreach(string file in args[fileStart..])
        {
            var log=file.EndsWith(".json",StringComparison.OrdinalIgnoreCase)?
                JsonSerializer.Deserialize<BattleExperience>(File.ReadAllText(file))!:ReadReplay(file);
            var board=log.Steps[0].Before;
            if(!groups.TryGetValue(log.Mode,out var group))groups[log.Mode]=group=[];
            foreach(var side in new[]{board.Mine,board.Rival})
            {
                if(side.Length!=6 || side.Any(p=>p.Hp==0 || !labels.Contains(-(int)p.Species)))
                    throw new InvalidDataException($"不完整或词表缺失 {file}");
                group.Add(side);
            }
            held.Add((Key(board.Mine),Key(board.Rival)));
            held.Add((Key(board.Rival),Key(board.Mine)));
        }
        var pools=groups.OrderBy(g=>g.Key).Select(g=>
        {
            // Retain different loadouts while holding out entire roster pairs, regardless of moves.
            string Loadout(AdvicePet[] team)=>string.Join(";",team.Select(p=>
                $"{p.Species}/{p.TalentId}/"+string.Join(",",p.Moves().Select(x=>x.Id))));
            var teams=g.Value.DistinctBy(team=>context?Loadout(team):Key(team)).ToArray();
            var choices=new Dictionary<(uint,uint),List<(int,int,int,int)>>();
            for(int a=0;a<teams.Length;a++)
            for(int b=a+1;b<teams.Length;b++)
            {
                if(Key(teams[a])==Key(teams[b]) || held.Contains((Key(teams[a]),Key(teams[b]))))continue;
                for(int i=0;i<6;i++)
                for(int j=0;j<6;j++)
                {
                    uint x=teams[a][i].Species,y=teams[b][j].Species;
                    if(focus.Count>0 && !Focus(teams[a][i],y) && !Focus(teams[b][j],x))continue;
                    var key=(Math.Min(x,y),Math.Max(x,y));
                    if(!choices.TryGetValue(key,out var options))choices[key]=options=[];
                    options.Add((a,b,i,j));
                }
            }
            var buckets=choices.OrderBy(x=>x.Key).Select(x=>x.Value).ToArray();
            var rng=new Random(413+g.Key);
            rng.Shuffle(buckets);
            Console.WriteLine($"mode {g.Key} teams {teams.Length} lead pairs {buckets.Length}");
            return (mode:g.Key,teams,buckets);
        }).Where(p=>p.buckets.Length>0).ToArray();
        if(pools.Length==0 || focus.Count==0 && pools.Length!=groups.Count)throw new InvalidDataException("每个赛制都需要有未用于回归的完整对阵");
        var games=new List<Result>();
        var timer=Stopwatch.StartNew();
        string path=root+"/"+name;
        using(var stream=new GZipStream(File.Create(path+".bin.gz"),CompressionLevel.Fastest))
        {
            var pending=new Queue<long>(Enumerable.Range(0,count).Select(i=>offset+i));
            int complete=0;
            while(complete<count)
            {
                int n=Math.Min(48,count-complete);
                var slots=Enumerable.Range(0,n).Select(_=>pending.Dequeue()).ToArray();
                var rows=new (Result result,byte[] samples)[n];
                Parallel.For(0,n,new ParallelOptions{MaxDegreeOfParallelism=Math.Min(12,Environment.ProcessorCount)},k=>
                {
                    int roll=checked(seed+games.Count+k);
                    long slot=slots[k];
                    var pool=pools[slot%pools.Length];
                    var bucket=pool.buckets[(slot/pools.Length)%pool.buckets.Length];
                    var random=new Random(roll^673);
                    var (a,b,i,j)=bucket[random.Next(bucket.Count)];
                    if(random.Next(2)==1){(a,b)=(b,a);(i,j)=(j,i);}
                    AdvicePet[] Side(int team,int lead)=>pool.teams[team].Select((p,h)=>p with {Active=h==lead}).ToArray();
                    var board=new ExperienceBoard(0,0,false,false,Side(a,i),Side(b,j));
                    var state=BattleAdviceChecks.RestorePosition(new(1,board,[],board));
                    state.CombatType=pool.mode;
                    if(state.MySpirits.Concat(state.RivalSpirits).Any(p=>p.SkillIds.Any(id=>id!=0 && !labels.Contains(id))))
                        throw new InvalidDataException("技能词表需要扩展");
                    var start=RandomBuilds(new(pool.mode,100*(a*pool.teams.Length+b)+10*i+j,state,[]),roll,out _);
                    var sim=Create(start.State,new("live",[]));
                    using var buffer=new MemoryStream();
                    using var writer=new BinaryWriter(buffer);
                    var result=Game(start with {Legal=sim.LegalActions(true)},roll,visits,net,0,writer);
                    rows[k]=(result,buffer.ToArray());
                });
                for(int k=0;k<n;k++)
                {
                    var row=rows[k];
                    games.Add(row.result);
                    if(row.result.Outcome.HasValue){stream.Write(row.samples);complete++;}
                    else pending.Enqueue(slots[k]);
                }
                Console.WriteLine($"{name} {complete}/{count} attempts {games.Count} {timer.Elapsed.TotalSeconds:F1}s");
                if(games.Count>count*3+100)throw new InvalidDataException("未决比例异常");
            }
        }
        File.WriteAllText(path+".json",JsonSerializer.Serialize(new{visits,offset,seed,count,seconds=timer.Elapsed.TotalSeconds,
            contextWidth=context?TeamWidth:0,vocabulary=context?labels:null,
            pools=pools.Select(p=>new{p.mode,teams=p.teams.Select(t=>t.Select(x=>x.Species)),
                loadouts=p.teams.Select(t=>t.Select(x=>x.Moves().Select(m=>m.Id))),pairs=p.buckets.Length}),stats=games}));
    }
}

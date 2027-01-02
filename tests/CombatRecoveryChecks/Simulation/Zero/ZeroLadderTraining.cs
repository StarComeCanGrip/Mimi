using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    // Never use observed moves, rolls or results as labels. Historical positions
    // and new lead pairs are starting points for independent search games.
    private void LadderTraining(string[] args,bool universal=false)
    {
        string edition=universal?"universal":"ladder10";
        string folder=Dir+"/"+edition;
        Directory.CreateDirectory(folder);
        if(args.Length==0)throw new ArgumentException("需要指定 schema、train、valid 或 challenge");
        var split=args[0];
        int prefix=universal?(split=="schema"?2:split is "challenge" or "trial"?7:6):args.Length-10;
        if(prefix<1 || args.Length<=prefix)throw new ArgumentException("缺少训练参数或回放");
        var paths=args[prefix..].Select(Path.GetFullPath).OrderBy(Path.GetFileName,StringComparer.Ordinal).ToArray();
        if(paths.Select(Path.GetFileName).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=paths.Length)
            throw new ArgumentException("重复回放");
        string schema=folder+"/schema.json";
        var starts=new List<Start>();
        HashSet<int> keys;
        if(universal && split=="schema")
        {
            string prior=Path.GetFullPath(args[1]);
            if(!File.Exists(prior) || Path.GetExtension(prior)!=".net")throw new ArgumentException("需要已有模型 .net 文件");
            var parent=ReadExternal(Path.GetDirectoryName(prior)!,Path.GetFileNameWithoutExtension(prior));
            if(!parent.Panels)throw new InvalidDataException("通用训练需要包含面板的模型");
            keys=parent.Keys.ToHashSet();
            keys.UnionWith(ContextKeys([]));
        }
        else
        {
            using var vocab=JsonDocument.Parse(File.ReadAllText(universal?schema:Dir+"/league38/schema.json"));
            keys=vocab.RootElement.GetProperty("ids").Deserialize<int[]>()!.ToHashSet();
        }
        for(int i=0;i<paths.Length;i++)
        {
            var log=universal && Path.GetExtension(paths[i]).Equals(".json",StringComparison.OrdinalIgnoreCase)
                ?JsonSerializer.Deserialize<BattleExperience>(File.ReadAllText(paths[i]))!:ReadReplay(paths[i]);
            if(log?.Steps is not {Length:>0})throw new InvalidDataException("缺少出招前状态 "+paths[i]);
            var original=Restore(i,log,0).State;
            if(original.Round!=0 || original.MySpirits.Count!=6 || original.RivalSpirits.Count!=6)
                throw new InvalidDataException("需要完整初始阵容 "+paths[i]);
            foreach(var p in original.MySpirits.Concat(original.RivalSpirits))
            {
                keys.Add(-(int)p.Id);
                if(universal && split=="schema")keys.UnionWith(ContextKeys([p.TalentLevel>0?p.TalentId:(ushort)0]));
                foreach(int id in p.SkillIds)if(id>0)keys.Add(id);
            }
            for(int a=1;a<=6;a++)
            for(int b=1;b<=6;b++)
            {
                var group=((b-a+6)%6) switch{1=>"valid",2=>"challenge",_=>"train"};
                if(group!=(split=="trial"?"valid":split))continue;
                var state=original.Copy();
                state.MyActiveIndex=a;state.RivalActiveIndex=b;
                var sim=Create(state,new("live",[]));
                if(sim.PartialMoves.Length!=0)throw new InvalidDataException(string.Join(",",sim.PartialMoves));
                starts.Add(new(i,-(a*10+b),state,sim.LegalActions(true)));
            }
            if(split!="train")continue;
            for(int j=1;j<log.Steps.Length;j++)
            {
                var start=Restore(i,log,j);
                if(!Done(start.State,out _) && start.Legal.Length>0)starts.Add(start);
            }
        }
        Vocabulary(keys.Where(x=>x!=0 && x!=int.MinValue).Order().Prepend(0).Prepend(int.MinValue).ToArray(),true);
        Console.WriteLine($"{edition} species={ids.Count(x=>x<0)-1} skills={ids.Count(x=>x is >0 and <=ushort.MaxValue)} width={Width} {split}={starts.Count}");
        if(split=="schema")
        {
            File.WriteAllText(schema,JsonSerializer.Serialize(new{ids,Width,panels=true,sources=paths.Select(Path.GetFileName)}));
            return;
        }
        if((prefix!=6 && !(split is "challenge" or "trial" && prefix==7)) || split is not ("train" or "valid" or "challenge" or "trial") ||
            !System.Text.RegularExpressions.Regex.IsMatch(args[1],"^[A-Za-z0-9_-]+$") ||
            !System.Text.RegularExpressions.Regex.IsMatch(args[5],"^[A-Za-z0-9_-]+$") || args[1]=="schema")
            throw new ArgumentException("ladder10 train|valid|challenge name count visits seed model files...");
        using var saved=JsonDocument.Parse(File.ReadAllText(schema));
        if(!ids.SequenceEqual(saved.RootElement.GetProperty("ids").Deserialize<int[]>()!) ||
            !paths.Select(Path.GetFileName).SequenceEqual(saved.RootElement.GetProperty("sources").Deserialize<string[]>()!))
            throw new InvalidDataException("样本或词表不匹配");
        bool arena=split is "challenge" or "trial";
        if(split=="trial")starts=starts.GroupBy(s=>s.Match).SelectMany(g=>g.Take(3)).ToList();
        if(arena)
        {
            baseline=new ZeroTrial(catalog);
            if(prefix==7 && !System.Text.RegularExpressions.Regex.IsMatch(args[6],"^[A-Za-z0-9_-]+$"))
                throw new ArgumentException("对照模型文件名无效");
            baselineNet=prefix==7?baseline.LoadModel(folder,args[6]):baseline.LoadModel(Dir+"/league38","gen2");
        }
        string challenger=folder+"/"+args[5]+".net";
        var sourceIds=ids;
        var net=LoadModel(folder,args[5]);
        if(!sourceIds.All(ids.Contains) || !arena && !sourceIds.SequenceEqual(ids))
            throw new InvalidDataException("模型与对战词表不兼容");
        string Digest(string path)=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(path)));
        string candidateHash=Digest(challenger);
        string opponentHash=arena?Digest(prefix==7?folder+"/"+args[6]+".net":Dir+"/league38/gen2.net"):candidateHash;
        Batch(edition+"/"+args[1],starts,int.Parse(args[2]),int.Parse(args[3]),int.Parse(args[4]),net,arena,0);
        File.WriteAllText($"{folder}/{args[1]}.meta.json",JsonSerializer.Serialize(new{
            candidateHash,opponentHash,split,sources=paths.Select(Path.GetFileName),openings=starts.Count,
            nodes=int.Parse(args[3]),roll=args[4]}));
    }
}

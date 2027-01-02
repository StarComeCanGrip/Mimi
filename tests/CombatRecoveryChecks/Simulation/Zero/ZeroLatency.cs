using System.Diagnostics;
using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private void ReviewPet(uint species,string[] files)
    {
        var (keys,net,panels)=ReadExternal(ModelDirectory,SelectedName);
        Vocabulary(keys,panels);
        using var output=new StreamWriter($"{Dir}/review-{species}.jsonl");
        foreach(string file in files)
        {
            var match=ReadWithHits(file);
            for(int i=0;i<match.Steps.Length;i++)
            {
                var step=match.Steps[i];
                if(!step.Before.Mine.Any(p=>p.Active && p.Species==species && p.Hp>0) ||
                   !step.Before.Rival.Any(p=>p.Active && p.Hp>0))continue;
                var start=Restore(0,match,i);
                if(start.Legal.Length==0 || start.Legal is [0])continue;
                var state=start.State;
                var sim=Create(state,new("live",[]));
                var root=Search(new Frame(this,state),sim,0,start.Legal,net,DefaultVisits,
                    new Random(unchecked((int)state.Round*7919)),allowUnknown:true);
                var played=step.Actions.FirstOrDefault(x=>x.Side=="Mine" && x.Kind is "Skill" or "Switch");
                output.WriteLine(JsonSerializer.Serialize(new{model=SelectedName,date=match.EndedUtc.ToUniversalTime().AddHours(8).ToString("HHmmss"),
                    step=i,step.Round,opponent=catalog.Spirit(state.RivalActive!.Id)?.Name,
                    hp=state.MyActive!.Hp,foe=state.RivalActive.Hp,stages=state.MyActive.Stages,played=played?.Skill,played?.Decision,
                    chosen=Choose(root.A),root.LimitedVisits,arms=root.A.OrderByDescending(x=>x.Visits).Select(x=>
                        new{x.Move,name=TwoPlyBattleSearch.Name(x.Move,state,true,catalog),x.Visits,x.Prior,
                        value=x.Visits>0?x.Sum/x.Visits:(double?)null})},Options));
            }
            output.Flush();
        }
    }

    // Compare serial fixed-budget searches, excluding file I/O and CUDA setup.
    private void MeasureSingleSearch(string folder,string modelFile,string replayFile,int visits)
    {
        if(visits is <1 or >4096)throw new ArgumentOutOfRangeException(nameof(visits));
        var (keys,net,panels)=ReadExternal(folder,modelFile);
        Vocabulary(keys,panels);
        var log=ReadReplay(replayFile);
        var packed=PackNetwork(Path.Combine(folder,modelFile+".net"),this);
        int stride=1+Width+TeamWidth,outputs=Actions+1;
        var rows=new float[stride*2];
        var predictions=new float[outputs*2];
        using var cuda=new CudaSearch("ZeroBatchSearch.cu");
        cuda.LoadNetworks(packed,rows.Length);
        var records=new List<object>();
        for(int i=0;i<log.Steps.Length;i++)
        {
            var start=Restore(0,log,i);
            if(start.Legal.Length<2 || Done(start.State,out _))continue;
            var sim=Create(start.State,new("live",[]));
            if(!sim.LegalActions(true).SequenceEqual(start.Legal))continue;
            int seed=unchecked((int)start.State.Round*7919);
            (int move,double ms) Measure(bool gpu)
            {
                var clock=Stopwatch.StartNew();
                var frame=new Frame(this,start.State);
                var rng=new Random(seed);
                if(!gpu)
                {
                    var root=Search(frame,sim,0,null,net,visits,rng,allowUnknown:true);
                    return (Choose(root.A),clock.Elapsed.TotalMilliseconds);
                }
                var leaf=new Leaf();
                foreach(var req in SearchCuda(leaf,frame,sim,true,visits,rng,allowPartial:true))
                {
                    req.EncodeRow(rows.AsSpan(0,stride),true,0);
                    req.EncodeRow(rows.AsSpan(stride),false,0);
                    cuda.PredictBatch(rows,predictions,2,stride,outputs);
                    req.Finish(predictions.AsSpan(0,outputs),predictions.AsSpan(outputs));
                }
                return (leaf.Move,clock.Elapsed.TotalMilliseconds);
            }
            if(records.Count==0){Measure(false);Measure(true);}
            bool first=records.Count%2==0;
            var a=Measure(first);
            var b=Measure(!first);
            var (cpu,gpu)=first?(b,a):(a,b);
            records.Add(new{step=i,round=start.State.Round+1,cpuMs=cpu.ms,gpuMs=gpu.ms,cpuMove=cpu.move,gpuMove=gpu.move});
            Console.WriteLine($"{i} CPU {cpu.ms:F2} GPU {gpu.ms:F2}");
        }
        if(records.Count==0)throw new InvalidDataException("No comparable states");
        File.WriteAllText(Path.Combine(folder,$"{modelFile}-single-{visits}.json"),
            JsonSerializer.Serialize(new{modelFile,visits,records}));
    }

    // Time the same provider the client invokes, without performing any action.
    private void MeasureRecommendations(string expectedName,string[] files)
    {
        var provider=new MxClient.Core.AppConfig().AdviceProviders;
        if(provider is not {LocalZero:true} || files.Length==0)throw new InvalidDataException("需要灿灿号和回放");
        bool probe=files[0]=="--probe";
        if(probe)files=files[1..];
        HashSet<uint>? rounds=null;
        if(files.Length>0 && files[0].StartsWith("--rounds=",StringComparison.Ordinal))
        {
            rounds=files[0][9..].Split(',').Select(uint.Parse).ToHashSet();
            files=files[1..];
        }
        var rows=new List<object>();
        foreach(string file in files)
        {
            var log=file.EndsWith(".jsonl",StringComparison.OrdinalIgnoreCase) ? ReadReplay(file) : Load(file);
            int turns=0,swaps=0;
            for(int i=0;i<log.Steps.Length;i++)
            {
                if(rounds!=null && !rounds.Contains(log.Steps[i].Round))continue;
                var s=BattleLab.RestoreTurn(log,i);
                s.CombatType=log.Mode;
                if(Done(s,out _) || s.MyActive==null || s.RivalActive==null)continue;
                bool replacement=s.MyActive.Died;
                if(probe && (replacement?swaps>=1:turns>=2))continue;
                s.Bar=CombatBar.From(replacement?1:17);
                if(!BattleAdvisor.CanChoose(new BattleSnapshot{State=s,InBattle=true}))continue;
                long start=Stopwatch.GetTimestamp();
                var forecast=BattleForecast.Build(s,catalog);
                var board=AdviceBoard.Capture(s,catalog,null,forecast) with {Simulation=new(s,catalog)};
                if(!board.HasActions)continue;
                long request=Stopwatch.GetTimestamp();
                var answer=provider.DecideAsync(board,default).GetAwaiter().GetResult();
                long end=Stopwatch.GetTimestamp();
                if(answer is not {Searched:true,LocalFallback:false} ||
                    (FastEnabled ? answer.SearchNodes!=FastVisits : answer.SearchNodes is <DefaultVisits or >DefaultVisits*AdaptiveTree.MaxFactor) ||
                    SelectedName!=expectedName || !answer.Reason.StartsWith(provider.Description,StringComparison.Ordinal) ||
                    !board.StillLegal(board,answer) || AdviceActionGate.Resolve(s,answer.Slot) is not {} action ||
                    action.Replacement!=replacement)
                    throw new InvalidDataException($"R{s.Round+1} {answer?.Reason}");
                var ms=Stopwatch.GetElapsedTime(start,end).TotalMilliseconds;
                if(replacement)swaps++;else turns++;
                rows.Add(new{source=Path.GetFileName(file),mode=log.Mode,step=i,round=s.Round+1,
                    cold=rows.Count==0,replacement,choices=replacement?board.AllowedSwitches.Length:(int?)null,
                    providerMs=Stopwatch.GetElapsedTime(request,end).TotalMilliseconds,ms,
                    answer.Slot,answer.SearchNodes,answer.Reason});
                Console.WriteLine($"{rows.Count} R{s.Round+1} {(replacement?"补位":"行动")} {ms:F1} ms");
            }
        }
        if(rows.Count==0)throw new InvalidDataException("未找到可操作局面");
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"latency.json"),JsonSerializer.Serialize(new{model=SelectedName,rows}));
    }
}

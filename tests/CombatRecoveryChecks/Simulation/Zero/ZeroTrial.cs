using System.Diagnostics;
using System.Text.Json;
using MxClient.Core.Combat;

// Offline poison league experiment. Split on complete source matches before any sampling.
internal sealed partial class ZeroTrial(CombatCatalog source) : ZeroSearch(source)
{
    private const string Dir="artifacts/ZeroTrial";
    private static readonly string[] Matches=["20261229-021538083","20261229-030305465","20261229-033103130",
        "20261229-040538142","20261229-043832366","20261229-053230762","20261229-100253411",
        "20261229-043129008","20261230-010405307","20261230-024515474",
        "20261230-125839532","20261230-123144725","20261230-010653596","20261230-134218658","20261230-140616424",
        "20261230-143010508","20261230-144916304","20261230-145556386"];
    private static readonly JsonSerializerOptions Options=new(){Encoder=System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping};
    private static string? MatchFile(string id)
    {
        if(!System.Text.RegularExpressions.Regex.IsMatch(id,@"^\d{8}-\d{9}$"))return null;
        string path=$"{Dir}/imports/{id}.json";
        if(File.Exists(path))return path;
        if(!Directory.Exists(BattleExperienceStore.Root))return null;
        var found=Directory.GetFiles(BattleExperienceStore.Root,id+"-*.json");
        return found.Length==1?found[0]:null;
    }
    private static BattleExperience Load(string id) => JsonSerializer.Deserialize<BattleExperience>(
        File.ReadAllText(MatchFile(id)??throw new FileNotFoundException(id)))!;
    private sealed record Start(int Match,int Step,BattleState State,int[] Legal);
    internal static bool CheckForkDraw(CombatCatalog catalog,BattleSimulation branch,int a,int b)
    {
        var frame=new Frame(new ZeroTrial(catalog),branch.State);
        frame.Sim.ResetSearchFrame(branch);
        int offset=0;
        frame.Play(a,b,ref offset,new Random(413),catalog);
        return frame.LastRandom?.NaturalTurn==branch.SimulatedTurns && offset==branch.SimulatedTurns+1;
    }
    private Start Restore(int match,BattleExperience log,int step)
    {
        var state=BattleLab.RestoreTurn(log,step);
        state.CombatType=log.Mode;
        var board=AdviceBoard.Capture(state,catalog,null) with {Simulation=new(state,catalog)};
        var sim=Create(state,new("live",[]));
        int Slot(int a)=>a<=0?a:Array.IndexOf(state.MyActive!.SkillIds,(ushort)a)+1;
        var legal=sim.LegalActions(true).Where(a=>a==0 || board.SearchLegal(board,Slot(a))).ToArray();
        return new(match,step,state,legal);
    }
    private List<Start> Positions(int match)
    {
        var log=Load(Matches[match]);
        var list=new List<Start>();
        for(int i=0;i<log.Steps.Length;i++)
        {
            var s=Restore(match,log,i);
            if(!Done(s.State,out _) && s.Legal.Length>0) list.Add(s);
        }
        var sim=Create(list[0].State,new("live",[]));
        Console.WriteLine($"source {match} positions {list.Count}/{log.Steps.Length} partial [{string.Join(",",sim.PartialMoves)}]");
        return list;
    }
    internal static void Run(CombatCatalog catalog,string[] args)
    {
        Directory.CreateDirectory(Dir);
        var app=new ZeroTrial(catalog);
        if(args is ["control-audit",var auditFolder,var auditA,var auditB,var mode] && mode is "four" or "normal")
        {
            app.CounterArena("",Path.Combine(auditFolder,"held"),auditFolder,auditA,auditB,0,policyOnly:true,controlAudit:mode);
            return;
        }
        if(args is ["policy-starts",var startsDir,var startsSeed,var pairs])
        {
            app.GpuSelfPlay(startsDir,int.Parse(startsSeed),int.Parse(pairs),false,0,policyOnly:true,startsOnly:true);
            return;
        }
        if(args is ["policy-play" or "policy-team-play" or "policy-league-play",var policyFolder,var policySeed,var policyGames,..var temperature] && temperature.Length<=1)
        {
            app.GpuSelfPlay(policyFolder,int.Parse(policySeed),int.Parse(policyGames),false,0,policyOnly:true,
                temperature:double.Parse(temperature.FirstOrDefault()??"1",System.Globalization.CultureInfo.InvariantCulture),
                sharedTypes:args[0]!="policy-play",league:args[0]=="policy-league-play");
            return;
        }
        if(args is ["policy-arena",var policyArena,var challenger,var defender])
        {
            app.CounterArena("",Path.Combine(policyArena,"held"),policyArena,challenger,defender,0,policyOnly:true);
            return;
        }
        if(args is ["adaptive-arena",var arenaNet,var arenaStarts,var arenaOut,var arenaCount,var arenaVisits,var arenaSeed,..var baseline] && baseline.Length<=1)
        {
            app.AdaptiveArena(arenaNet,arenaStarts,arenaOut,int.Parse(arenaCount),int.Parse(arenaVisits),int.Parse(arenaSeed),
                int.Parse(baseline.FirstOrDefault()??arenaVisits));
            return;
        }
        if(args is ["opening-arena",var openingModel,var cases,var checks,var trials,var offsetText,var openingCount])
        {
            app.OpeningArena(openingModel,cases,checks,trials,int.Parse(offsetText),int.Parse(openingCount));
            return;
        }
        if(args is ["opening-checks" or "mixed-checks",var modelFile,var startsFile,var outputPath])
        {
            app.OpeningChecks(modelFile,startsFile,outputPath,args[0]=="mixed-checks");
            return;
        }
        if(args is ["dragon-mirror",var modelPath,var mirrorFile,var mirrorMode,var mirrorCount,var mirrorVisits,..var buildFilter] && buildFilter.Length<=1)
        {
            app.DragonMirror(modelPath,mirrorFile,mirrorMode,int.Parse(mirrorCount),int.Parse(mirrorVisits),buildFilter.FirstOrDefault());
            return;
        }
        if(args is ["gpu-forks" or "gpu-outcomes",var forkDir,var repeatsText,var visitsText])
        {
            app.GpuForks(forkDir,int.Parse(repeatsText),int.Parse(visitsText),args[0]=="gpu-outcomes");
            return;
        }
        if(args is ["team-forks",var scenarios,var forkModel,var forkOutput,var repeatCount])
        {
            app.TeamForks(scenarios,forkModel,forkOutput,int.Parse(repeatCount));
            return;
        }
        if(args is ["branch-play",var matchId,var stepIndex,var networkFile,var branchCount,var branchBudget,var reportFile])
        {
            app.BranchPlay(matchId,int.Parse(stepIndex),networkFile,int.Parse(branchCount),int.Parse(branchBudget),reportFile);
            return;
        }
        if(args is ["gpu-self-play" or "gpu-loadout-play" or "gpu-adaptive-play",var runFolder,var seedText,var gamesText,..var playBudget] && playBudget.Length<=1)
        {
            app.GpuSelfPlay(runFolder,int.Parse(seedText),int.Parse(gamesText),args[0]!="gpu-self-play",
                playBudget.Length==0?64:int.Parse(playBudget[0]),adaptive:args[0]=="gpu-adaptive-play");
            return;
        }
        if(args is ["all-cycle",var dirCycle,var cycleText])
        {
            int cycle=int.Parse(cycleText);
            if(cycle<3)throw new ArgumentOutOfRangeException(nameof(cycleText));
            int size=JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(Path.Combine(dirCycle,"roster.json"))).GetArrayLength();
            int offset=checked(size*(5+4*(cycle-3)));
            app.CounterPlay("",dirCycle,Path.Combine(dirCycle,"held"),1,offset+2*size,true);
            app.CounterPlay("",dirCycle,Path.Combine(dirCycle,"verify","held"),1,offset+3*size,true);
            app.CounterPlay("",dirCycle,Path.Combine(dirCycle,"play"),1,offset,true,true,true);
            return;
        }
        if(args is ["all-continue",var nextDir,var generationText])
        {
            int generation=int.Parse(generationText);
            if(generation<2)throw new ArgumentOutOfRangeException(nameof(generationText));
            int size=JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(Path.Combine(nextDir,"roster.json"))).GetArrayLength();
            int offset=checked(size*(2+3*(generation-2)));
            app.CounterPlay("",nextDir,Path.Combine(nextDir,"held"),1,offset+2*size,true);
            app.CounterPlay("",nextDir,Path.Combine(nextDir,"play"),1,offset,true,true);
            return;
        }
        if(args is ["battle-rng-arena",var rngFolder,var rngA,var rngB,var rngRepeatsText])
        {
            int rngRepeats=int.Parse(rngRepeatsText);
            if(rngRepeats is <2 or >64)throw new ArgumentOutOfRangeException(nameof(rngRepeatsText));
            app.CounterArena("",Path.Combine(rngFolder,"held"),rngFolder,rngA,rngB,randomRepeats:rngRepeats);
            return;
        }
        if(args is ["all-arena" or "cpu-arena" or "reply-arena",var experiment,var one,var two,..var budgetArgs] && budgetArgs.Length<=1)
        {
            int visits=budgetArgs.Length==0?64:int.Parse(budgetArgs[0]);
            app.CounterArena("",Path.Combine(experiment,"held"),experiment,one,two,visits,gpu:args[0]!="cpu-arena",compareReplies:args[0]=="reply-arena");
            return;
        }
        if(args is ["all-roster",var allDir]){app.AllRoster(allDir);return;}
        if(args is ["last-pp-check",var directory,var checkpoint])
        {
            app.LastPpCheck(directory,checkpoint);
            return;
        }
        if(args is ["audit-entry",var filePath,var entry, var move])
        {app.AuditEntry(filePath,int.Parse(entry),int.Parse(move));return;}
        if(args is ["all-play",var runDir,var gamesDir,var startOffset])
        {
            app.CounterPlay("",runDir,gamesDir,1,int.Parse(startOffset),true);
            return;
        }
        if(args is ["paired-turn",var pathToArena,var pairedDir,var candidateName,var gameId,var repeats])
        {
            app.PairedTurn(pathToArena,pairedDir,candidateName,int.Parse(gameId),int.Parse(repeats));
            return;
        }
        if(args is ["counter-play",var sourceReport,var labFolder,var cfFolder,var countText,..var skipText] && skipText.Length<=1)
        {
            app.CounterPlay(sourceReport,labFolder,cfFolder,int.Parse(countText),skipText.Length==0?0:int.Parse(skipText[0]));
            return;
        }
        if(args is ["counter-arena",var sourceArena,var heldDir,var trainedDir])
        {
            app.CounterArena(sourceArena,heldDir,trainedDir);
            return;
        }
        if(args is ["mechanics",var inputDir]){app.Mechanics(inputDir);return;}
        if(args is ["mechanics-arena",var reportPath,var modelDir,..var candidates])
        {
            app.MechanicsArena(reportPath,modelDir,candidates);
            return;
        }
        if(args is ["bag-repeat",var repeatFolder,var modelName,var tag])
        {
            BagTrainingChecks.Repeat(catalog,repeatFolder,modelName,tag);
            return;
        }
        if(args is ["bag-compare",var previous,var stage,var opponentModel,var target])
        {
            BagTrainingChecks.Compare(catalog,previous,stage,opponentModel,target);
            return;
        }
        if(args is ["bag-test",var folder,var device])
        {
            BagTrainingChecks.Run(catalog,folder,device);
            return;
        }
        if(args is ["league-page",var leagueImage])
        {
            using var bitmap=new System.Drawing.Bitmap(leagueImage);
            Console.WriteLine(MxClient.UI.LeaguePageReader.Read(bitmap,catalog));
            return;
        }
        if(args is ["review-pet",var species,..var records])
        {
            app.ReviewPet(uint.Parse(species),records);
            return;
        }
        if(args is ["linked-replay",var replay])
        {
            app.CheckLinkedReplay(replay);
            return;
        }
        if(args is ["depth-probe",var depthFolder,var depthModel,var depthReplay,var depthOut])
        {
            app.MeasureDepth(depthFolder,depthModel,depthReplay,depthOut);
            return;
        }
        if(args is ["single-search-time",var timingFolder,var timingModel,var timingReplay,var timingVisits])
        {
            app.MeasureSingleSearch(timingFolder,timingModel,timingReplay,int.Parse(timingVisits));
            return;
        }
        if(args is ["latency",var expectedName,..var logs])
        {
            app.MeasureRecommendations(expectedName,logs);
            return;
        }
        if(args is ["pool",..var poolArgs]){app.PoolGames(poolArgs);return;}
        if(args is ["pool-context",..var contextArgs]){app.PoolGames(contextArgs,true);return;}
        if(args is ["model-startup",var expectedModel])
        {
            if(SelectedName!=expectedModel || !LiveModelName.Contains(expectedModel,StringComparison.Ordinal) ||
                LiveModelName.Contains("灿灿号 · 灿灿号",StringComparison.Ordinal))
                throw new InvalidDataException($"启动模型不符，读到 {LiveModelName}");
            Console.WriteLine(LiveModelName);
            return;
        }
        if(args is ["model-check",var expected])
        {
            if(SelectedName!=expected)throw new InvalidDataException($"模型未恢复，读到 {SelectedName}");
            var start=app.Restore(0,Load(Matches[0]),0);
            var snapshot=new BattleSnapshot{InBattle=true,State=start.State};
            var sim=app.Create(start.State,new("live",[]));
            var names=ModelNames(ModelDirectory);
            if(names.Length<2)throw new InvalidDataException("缺少外部模型");
            foreach(var name in names.Prepend(BuiltIn))
            {
                if(!SelectLiveModel(name,out string message))throw new InvalidDataException(message);
                var win=app.EstimateLive(snapshot);
                var choice=app.Recommend(sim,start.Legal,CancellationToken.None);
                if(win is not {Probability:>=0 and <=1} || !start.Legal.Contains(choice.Move) ||
                   !choice.Reason.Contains(name) || SelectLiveModel("missing/model",out _) || SelectedName!=name)
                    throw new InvalidDataException("切换后胜率、推荐或失败回退异常");
                Console.WriteLine(choice.Reason);
            }
            Console.WriteLine("模型检查通过 "+SelectedName);
            using var panel=new MxClient.UI.Recovered.AiAssistantPanel(Console.WriteLine,()=>{},()=>{},()=>{},()=>{});
            var pickers=panel.Controls.OfType<System.Windows.Forms.ComboBox>().ToArray();
            var sourcePicker=pickers.Single(p=>p.AccessibleName=="推荐来源");
            var modelPicker=pickers.Single(p=>p.AccessibleName=="灿灿号模型");
            sourcePicker.SelectedIndex=3;
            if(modelPicker.Visible)throw new InvalidDataException("非灿灿号模式应隐藏模型选择");
            sourcePicker.SelectedIndex=4;
            if(!modelPicker.Visible || modelPicker.Items.Count!=names.Length+1 ||
                !Equals(modelPicker.SelectedItem,SelectedName) || modelPicker.Bounds.IntersectsWith(sourcePicker.Bounds))
                throw new InvalidDataException("模型选择列表、选中项或布局有误");
            using var host=new System.Windows.Forms.Form {ShowInTaskbar=false,Opacity=0,
                StartPosition=System.Windows.Forms.FormStartPosition.Manual,
                Location=new System.Drawing.Point(-32000,-32000),ClientSize=panel.Size};
            host.Controls.Add(panel);
            host.Show();
            panel.Refresh();
            foreach(var picker in pickers)
            {
                picker.CreateControl();
                if(string.IsNullOrWhiteSpace(picker.Text))throw new InvalidDataException("选择框文字为空");
            }
            using var image=new System.Drawing.Bitmap(panel.Width,panel.Height);
            panel.DrawToBitmap(image,panel.ClientRectangle);
            image.Save(Path.Combine(Dir,"ladder10","selector.png"));
            return;
        }
        if(args is ["ladder10",..var ladderArgs])
        {
            app.LadderTraining(ladderArgs);
            return;
        }
        if(args is ["universal",..var mixedArgs])
        {
            app.LadderTraining(mixedArgs,true);
            return;
        }
        if(args is ["audit-files",..var files] && files.Length>0)
        {
            app.AuditDay(default,files,true);
            return;
        }
        if(args is ["audit-out",var auditDay,var auditPath])
        {
            app.AuditDay(DateOnly.ParseExact(auditDay,"yyyyMMdd"),[],output:auditPath);
            return;
        }
        if(args is ["audit-day",var day,..var paths])
        {
            app.AuditDay(DateOnly.ParseExact(day,"yyyyMMdd"),paths);
            return;
        }
        if(args is ["dark-check"]){app.DarkChecks();return;}
        if(args is ["lineups"]){app.RankLineups();return;}
        if(args is ["head-to-head",var sourceId,var budget]){app.HeadToHead(sourceId,int.Parse(budget));return;}
        if(args is ["tiger-lines"]){app.TigerLines();return;}
        if(args is ["tiger-23"]){app.TigerMiddle();return;}
        if(args is ["review-plus",var recordId]){app.ReviewPlus(recordId);return;}
        if(args is ["review35",var id35]){app.ReviewPlus(id35,Dir+"/league35plus");return;}
        if(args is ["review36",var id36]){app.ReviewPlus(id36,Dir+"/league36");return;}
        if(args is ["review37",var id37]){app.ReviewPlus(id37,Dir+"/league37");return;}
        if(args is ["review38",var id38]){app.ReviewPlus(id38,Dir+"/league38");return;}
        if(args is ["replay" or "replay-unseen",var prefix])
        {
            app.ReplayLive(Load(prefix),args[0]=="replay-unseen");
            return;
        }
        if(args is ["expel",var record])
        {
            app.CheckRecordedExpulsion(record);
            return;
        }
        if(args is ["earl"])
        {
            app.CheckEarl();
            return;
        }
        if(args is ["branch",var file,var round])
        {
            app.ComparePlayerMoves(file,int.Parse(round));
            return;
        }
        if(args is ["league29" or "league30" or "league30plus" or "league35" or "league35plus" or "league36" or "league37" or "league38",..])
        {
            app.League(args[0],args[1..]);
            return;
        }
        if(args is ["window" or "window-check" or "demo" or "demo-check"])
        {
            app.demo=args[0] is "demo" or "demo-check";
            if(args[0] is "window-check" or "demo-check")
            {
                Window.CheckWindow(app);
                // End only the standalone offscreen host after all checks and disposal.
                Environment.Exit(0);
            }
            else System.Windows.Forms.Application.Run(app.NewWindow());
            return;
        }
        if(args is ["inspect"])
        {
            for(int i=0;i<Matches.Length;i++) app.Positions(i);
            return;
        }
        app.Experiment(args);
    }
    partial void Experiment(string[] args);
    // The model sees the pre-action board and the earlier events only. The observed
    // move is not an input or a target. An unsupported branch must fail this check.
    private void ReplayLive(BattleExperience log,bool unseen=false)
    {
        var provider=new MxClient.Core.AppConfig().AdviceProviders;
        if(provider is not {LocalZero:true})throw new InvalidDataException("启动时未选中灿灿号");
        Console.WriteLine($"启动默认推荐 {provider.Description}");
        var estimator=new ZeroSearch(catalog);
        var estimates=new List<double>();
        int searched=0,single=0,replacements=0,unseenCount=0;
        var times=new List<double>();
        for(int i=0;i<log.Steps.Length;i++)
        {
            var s=BattleLab.RestoreTurn(log,i);
            s.CombatType=log.Mode;
            if(Done(s,out _))continue;
            var snapshot=new BattleSnapshot{InBattle=true,State=s};
            long started=Stopwatch.GetTimestamp();
            var estimate=estimator.EstimateLive(snapshot);
            estimates.Add(Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            if(estimate is not {Probability:>=0 and <=1})throw new InvalidDataException("实战局面缺少胜率");
            var reverse=s.Copy();
            reverse.MySpirits.Clear();
            reverse.MySpirits.AddRange(s.RivalSpirits);
            reverse.RivalSpirits.Clear();
            reverse.RivalSpirits.AddRange(s.MySpirits);
            reverse.MyActiveIndex=s.RivalActiveIndex;
            reverse.RivalActiveIndex=s.MyActiveIndex;
            reverse.MyGuardianStats=s.RivalGuardianStats;
            reverse.RivalGuardianStats=s.MyGuardianStats;
            // 印记、形态、追踪和换宠事件也必须随双方的队伍一起交换。
            static ExperienceBoard Swap(ExperienceBoard b)=>new(b.Weather,b.WeatherLeft,b.RivalBud,b.MyBud,b.Rival,b.Mine);
            reverse.SimHistory=BattleSimulation.RecordedEvents(log.Steps.Take(i).Select(step=>
                new ExperienceStep(step.Round,Swap(step.Before),step.Actions.Select(a=>
                    a with {Side=a.Side=="Mine"?"Rival":"Mine"}).ToArray(),Swap(step.After))));
            var other=estimator.EstimateLive(new BattleSnapshot{InBattle=true,State=reverse});
            if(other==null || Math.Abs(estimate.Value.Probability+other.Value.Probability-1)>1e-6)
                throw new InvalidDataException($"R{s.Round+1} 交换双方后胜率不互补 {estimate.Value.Probability} / {other?.Probability}");
            bool replacing=s.MyActive!.Died;
            s.Bar=CombatBar.From(replacing?1:17);
            if(!BattleAdvisor.CanChoose(new BattleSnapshot{State=s,InBattle=true}))continue;
            var forecast=BattleForecast.Build(s,catalog);
            var board=AdviceBoard.Capture(s,catalog,null,forecast) with {Simulation=new(s,catalog)};
            if(!board.HasActions)continue;
            if(replacing)replacements++;
            if(replacing && board.AllowedSwitches.Length==1) single++;
            var sw=Stopwatch.StartNew();
            var a=provider.DecideAsync(board,default).GetAwaiter().GetResult();
            if(a is not {Searched:true,LocalFallback:false,PartialMoves.Length:0} ||
                a.SearchNodes!=(FastEnabled?FastVisits:DefaultVisits) ||
                !a.Reason.StartsWith(provider.Description,StringComparison.Ordinal) ||
                !board.StillLegal(board,a) || AdviceActionGate.Resolve(s,a.Slot) is not {} action ||
                action.Replacement!=replacing || !unseen && a.Reason.Contains("训练外"))
                throw new InvalidDataException($"R{s.Round+1} {a?.Reason}");
            if(a.Reason.Contains("训练外"))unseenCount++;
            times.Add(sw.Elapsed.TotalMilliseconds);
            searched++;
            Console.WriteLine($"R{s.Round+1} 我方预计胜率 {estimate.Value.Percent} {AdviceSummary.ActionName(board,a)} {sw.ElapsedMilliseconds}ms");
        }
        if(searched==0)throw new InvalidDataException("没有可复核的局面");
        if(unseen && unseenCount==0)throw new InvalidDataException("没有触发训练外提示");
        times.Sort();
        double first=estimates[0];
        estimates.Sort();
        Console.WriteLine($"胜率估算 {estimates.Count} 个局面，首个 {first:F2}ms，中位 {estimates[estimates.Count/2]:F3}ms");
        Console.WriteLine($"搜索 {searched}，补位 {replacements}（含唯一替补 {single}），中位 {times[times.Count/2]:F0}ms，最高 {times[^1]:F0}ms");
    }
    private CombatCatalog Catalog=>catalog;
    private bool demo;
    private partial Window NewWindow();
}

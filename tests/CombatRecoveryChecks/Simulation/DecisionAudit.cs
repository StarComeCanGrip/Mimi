using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using MxClient.Core.Combat;

internal static class DecisionAudit
{
    // Recommendation uses only the board and events available before the turn.
    // The command log is consulted afterwards for the independent outcome check.
    private static BattleExperience Load(string prefix)
    {
        if(!Regex.IsMatch(prefix,@"^\d{8}-\d{9}$")) throw new ArgumentException("需要战报时间前缀");
        var path=Directory.GetFiles(BattleExperienceStore.Root,prefix+"-*.json").Single();
        return JsonSerializer.Deserialize<BattleExperience>(File.ReadAllText(path))!;
    }

    internal static void ReplayLineup(string prefix, CombatCatalog catalog, string directory)
    {
        var match=Load(prefix);
        using var file=new StreamWriter(Path.Combine(directory,$"lineup-{prefix}.jsonl"),false,new UTF8Encoding(false)){AutoFlush=true};
        for(int i=0;i<match.Steps.Length;i++)
        {
            var step=match.Steps[i];
            var state=BattleLab.RestoreTurn(match,i);
            if(state.MyActive!.Died || state.RivalActive!.Died || step.Actions.Length==0) continue;
            state.CombatType=match.Mode;
            var board=AdviceBoard.Capture(state,catalog,null) with {Simulation=new(state,catalog)};
            if(!board.HasActions) continue;
            try
            {
                long start=System.Diagnostics.Stopwatch.GetTimestamp();
                var decision=AdviceProviders.CudaOnly.DecideAsync(board,default).GetAwaiter().GetResult()!;
                double ms=System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                if(!board.StillLegal(board,decision)) throw new InvalidOperationException("动作失效");
                int selected=decision.Slot<0?decision.Slot:state.MyActive.SkillIds[decision.Slot-1];
                file.WriteLine(JsonSerializer.Serialize(new {i,step.Round,selected,decision.SearchDepth,
                    decision.Reason,decision.Searched,decision.PartialMoves,ms}));
            }
            catch(Exception e) when(e is AdviceFailure or InvalidOperationException or ArgumentException)
            {
                file.WriteLine(JsonSerializer.Serialize(new {i,step.Round,error=e.Message}));
            }
        }
        Console.WriteLine($"{prefix} 完成");
    }

    // Replay identical pre-action snapshots serially to avoid timing other searches.
    internal static void CompareDepth(IEnumerable<string> cases, CombatCatalog catalog,string directory,bool live)
    {
        using var file=new StreamWriter(Path.Combine(directory,live?"adaptive.jsonl":"depth.jsonl"),false,new UTF8Encoding(false)){AutoFlush=true};
        bool warm=false;
        foreach(string item in cases)
        {
            var parts=item.Split(':');
            var prefix=parts[0];
            var match=Load(prefix);
            foreach(int i in parts.Skip(1).Select(int.Parse))
            {
                var state=BattleLab.RestoreTurn(match,i);
                state.CombatType=match.Mode;
                var input=new LocalBattleInput(state,catalog);
                var board=AdviceBoard.Capture(state,catalog,null) with {Simulation=input};
                if(!warm) { input.Decide(board,default,2); warm=true; }
                foreach(int requested in live?new[]{BattleSearch.LiveDepth}:Enumerable.Range(4,BattleSearch.LiveDepth-3).ToArray())
                {
                    long before=GC.GetTotalAllocatedBytes();
                    var timer=System.Diagnostics.Stopwatch.StartNew();
                    var result=live?AdviceProviders.CudaOnly.DecideAsync(board,default).GetAwaiter().GetResult()!
                        :input.Decide(board,default,requested);
                    long ms=timer.ElapsedMilliseconds;
                    if(!result.Searched || !board.StillLegal(board,result) || result.Reason.Contains("CPU"))
                        throw new InvalidOperationException(result.Reason);
                    int selected=result.Slot<0?result.Slot:state.MyActive!.SkillIds[result.Slot-1];
                    var row=new {prefix,i,match.Steps[i].Round,requested,result.SearchDepth,selected,ms,result.SearchNodes,allocated=GC.GetTotalAllocatedBytes()-before,result.Reason};
                    file.WriteLine(JsonSerializer.Serialize(row));
                    Console.WriteLine($"{prefix} R{row.Round} {requested}→{result.SearchDepth} {selected} {ms} ms");
                    if(result.SearchDepth<requested) break;
                }
            }
        }
    }

    // Independent boards prevent a CUDA table from leaking into the CPU oracle.
    internal static void VerifyAcceleration(IEnumerable<string> cases,CombatCatalog catalog)
    {
        using var gpu=new CudaSearch("PoisonTreeSearch.cu");
        static bool Same(double? x,double? y)=>x==y || x.HasValue && y.HasValue && Math.Abs(x.Value-y.Value)<1e-6;
        foreach(string item in cases)
        {
            var parts=item.Split(':');
            var match=Load(parts[0]);
            int i=int.Parse(parts[1]),depth=int.Parse(parts[2]);
            var state=BattleLab.RestoreTurn(match,i);
            state.CombatType=match.Mode;
            var board=AdviceBoard.Capture(state,catalog,null) with {Simulation=new(state,catalog)};
            BattleSimulation Create()
            {
                var s=new BattleSimulation(catalog,state,new("live",[]));
                foreach(var p in s.State.MySpirits.Concat(s.State.RivalSpirits).Where(p=>!p.Died))
                for(int slot=0;slot<4;slot++)
                    if(p.SkillIds[slot]!=0 && p.KnownPpAt(slot)==null)
                        p.SetKnownPp(slot,p.DisplayPpAt(slot)??(byte)Math.Clamp(catalog.Skill(p.SkillIds[slot])?.PpMax??1,1,255));
                return s;
            }
            var cpu=Create();
            var fast=Create();
            int Slot(int x)=>x<=0?x:Array.IndexOf(state.MyActive!.SkillIds,(ushort)x)+1;
            var moves=cpu.LegalActions(true).Where(x=>Slot(x)!=0 && board.SearchLegal(board,Slot(x))).ToArray();
            var expected=new BattleSearch(cpu,catalog,default){Reference=true}.Run(null,moves,depth);
            var actual=new BattleSearch(fast,catalog,default).Run(gpu,moves,depth);
            if(expected.Depth!=depth || actual.Depth!=depth || expected.Move!=actual.Move ||
                !Same(expected.Floor,actual.Floor) || !Same(expected.Value,actual.Value) ||
                !Same(expected.GuardValue,actual.GuardValue) || !Same(expected.OtherValue,actual.OtherValue))
                throw new InvalidOperationException($"{item} 基准 {expected} 加速 {actual}");
            // Exercise masks outside the PV, including multiple simultaneous PP changes.
            int checks=0;
            for(int position=0;position<cpu.State.MySpirits.Count+cpu.State.RivalSpirits.Count;position++)
            for(int mask=0;mask<16;mask++)
            {
                double Probe(BattleSimulation source)
                {
                    var s=source.Fork();
                    var pets=s.State.MySpirits.Concat(s.State.RivalSpirits).ToArray();
                    var pet=pets[position];
                    for(int k=0;k<4;k++)
                        if(pet.SkillIds[k]!=0) pet.SetKnownPp(k,(byte)((mask>>k)&1));
                    if(mask%3==0) pets[(position+1)%pets.Length].Hp=0;
                    if(mask%5==0) pets[(position+2)%pets.Length].SetKnownPp(0,0);
                    return s.Score();
                }
                if(!Same(Probe(cpu),Probe(fast))) throw new InvalidOperationException($"{item} 对位风险不一致 {position}/{mask}");
                checks++;
            }
            Console.WriteLine($"{item} 同深度动作 {actual.Move} 评分 {actual.Value:F6} 一致，另核对 {checks} 个状态");
        }
    }

    internal static void Profile(string prefix)
    {
        var boards=Load(prefix).Steps.Where(s=>s.Actions.Any(a=>a.Kind=="Skill" &&
            a.Skill is 3008 or 3817 or 3818 or 3819) && !s.Actions.Any(a=>a.Skill==3279))
            .Select(BattleAdviceChecks.RestorePosition).ToArray();
        if(boards.Length==0) throw new ArgumentException("战报没有适用的标记结算");
        foreach(var state in boards)
        {
            var prior=state.Copy();
            var saved=new VeilOpening(state);
            foreach(bool mine in new[]{true,false})
            foreach(var p in mine?prior.MySpirits:prior.RivalSpirits)
            for(int slot=0;slot<4;slot++)
                if(saved.Pp(mine,p,slot)!=p.KnownPpAt(slot)) throw new Exception("结算前PP不一致");
        }
        void Measure(string name,Func<BattleState,object> capture)
        {
            for(int i=0;i<1000;i++) GC.KeepAlive(capture(boards[i%boards.Length]));
            const int count=12000;
            var samples=new double[5];
            long bytes=GC.GetAllocatedBytesForCurrentThread();
            for(int batch=0;batch<samples.Length;batch++)
            {
                long start=System.Diagnostics.Stopwatch.GetTimestamp();
                for(int i=0;i<count;i++) GC.KeepAlive(capture(boards[i%boards.Length]));
                samples[batch]=System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMicroseconds/count;
            }
            bytes=(GC.GetAllocatedBytesForCurrentThread()-bytes)/(count*samples.Length);
            Console.WriteLine($"{name}，{boards.Length} 个局面，每帧 {samples.Order().ElementAt(2):F3} 微秒，分配 {bytes} 字节");
        }
        Measure("整队复制",state=>state.Copy());
        Measure("标记结算快照",state=>new VeilOpening(state));
    }

    internal static void Run(string prefix, CombatCatalog catalog, string directory)
    {
        var match=Load(prefix);
        var lines=new List<string>{"# 逐回合复算","",
            "每轮从当时的真实局面重新推演。新建议没有读取当轮对手选择，连续几行不能拼成一条新对局。保底分是模拟估值，不能解释为胜率。",
            "血差按原出招和对方实招重算，列出双方回合末前台的模拟血量减实际血量。正数表示高估存活血量。双方阵位不符时单列，缺少对方动作时不补造。随机暴击、标记、回补和面板估值可能引起偏差。",
            "", "|回合|对位及起始血量|原建议|对方实招|新建议|模拟最坏回应|原线血差（我 / 敌）|",
            "|---:|---|---|---|---|---|---|"};
        int decisions=0,changed=0,four=0,comparable=0,wrongLead=0,covered=0;
        var changes=new List<uint>();
        var branches=new List<string>();
        var latency=new List<double>();
        for(int i=0;i<match.Steps.Length;i++)
        {
            var step=match.Steps[i];
            var state=BattleAdviceChecks.RestorePosition(step);
            if(state.MyActive!.Died || state.RivalActive!.Died || step.Actions.Length==0) continue;
            state.SimHistory=BattleSimulation.RecordedEvents(match.Steps.Take(i));
            var board=AdviceBoard.Capture(state,catalog,null) with {Simulation=new(state,catalog)};
            if(!board.HasActions) continue;
            long start=System.Diagnostics.Stopwatch.GetTimestamp();
            var decision=AdviceProviders.CudaOnly.DecideAsync(board,default).GetAwaiter().GetResult()!;
            latency.Add(System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds);
            if(!board.StillLegal(board,decision)) throw new InvalidOperationException($"R{step.Round} 无效决策");
            int selected=decision.Slot<0?decision.Slot:state.MyActive.SkillIds[decision.Slot-1];
            string Pet(SpiritState pet)=>catalog.Spirit(pet.Id)?.Name??pet.Id.ToString();
            string Name(int move,bool own)=>move==0?"未出手":TwoPlyBattleSearch.Name(move,state,own,catalog);
            ExperienceAction? Cast(string side)=>step.Actions.FirstOrDefault(a=>a.Side==side &&
                (a.Kind=="Skill" || a.Kind=="Switch" && a.Index==a.SwitchTo));
            int Command(ExperienceAction? a)=>a?.Skill is uint id?(int)id:-(a?.SwitchTo??0);
            var mine=Cast("Mine");
            var rival=Cast("Rival");
            var interrupted=match.UnresolvedChoices?.FirstOrDefault(x=>x.Choice.Round==step.Round &&
                x.Choice.Actor==state.MyActiveIndex);
            var suggestion=(mine?.Decision??interrupted?.Decision)?.Recommendation;
            int old=suggestion?.Skill??Math.Min(0,suggestion?.Slot??0);
            int actual=mine!=null?Command(mine):(int)(interrupted?.Choice.Skill??0);
            int enemy=Command(rival);
            if(old!=0)
            {
                comparable++;
                if(old!=selected) {changed++;changes.Add(step.Round);}
            }
            decisions++;
            if(decision.SearchDepth>=4) four++;
            string diff="—";
            var sim=new BattleSimulation(catalog,state,new("实招复核",[]));
            if(actual!=0 && enemy!=0 && sim.LegalActions(true).Contains(actual) && sim.LegalActions(false).Contains(enemy))
            {
                string? noteBefore=actual is 3008 or 3818 || enemy is 3008 or 3818 ? sim.VeilNote() : null;
                var turn=sim.Play(actual,enemy);
                if(Environment.GetEnvironmentVariable("MIMI_TRACE_AUDIT")=="1" && (actual is 3818 or 3008 || enemy is 3818 or 3008))
                    Console.WriteLine($"TRACE R{step.Round} {decision.Reason} {turn}");
                var a=step.After.Mine.Single(p=>p.Active);
                var b=step.After.Rival.Single(p=>p.Active);
                if(!string.IsNullOrEmpty(noteBefore) && sim.RefundMask!=0)
                {
                    // Keep this strictly after the decision. Do not select a favorite
                    // roll using the actual outcome or feed it back into search.
                    var hp=new List<int>();
                    int mask=sim.RefundMask;
                    for(int k=mask;;k=(k-1)&mask)
                    {
                        var test=new BattleSimulation(catalog,state,new("随机结果复核",[])){RefundCase=k};
                        test.Advance(actual,enemy);
                        if(test.State.RivalActive!.Index==state.RivalActive!.Index &&
                            test.State.MyActive!.Index==state.MyActive!.Index)
                            hp.Add(test.State.RivalActive.Hp);
                        if(k==0) break;
                    }
                    if(hp.Count>0 && a.Index==state.MyActive!.Index && b.Index==state.RivalActive!.Index)
                        branches.Add($"|{step.Round}|{noteBefore.Trim(' ','·')}|{hp.Count}|{hp.Min()}–{hp.Max()}|{b.Hp}|");
                }
                if(turn.Mine.Active!=a.Index || turn.Rival.Active!=b.Index)
                {
                    diff=$"阵位模拟 {turn.Mine.Active}/{turn.Rival.Active}，实际 {a.Index}/{b.Index}";
                    bool possible=false;
                    for(int k=sim.RefundMask;k>0;k=(k-1)&sim.RefundMask)
                    {
                        var other=new BattleSimulation(catalog,state,new("回补分支",[])){RefundCase=k};
                        var alt=other.Play(actual,enemy);
                        if(alt.Mine.Active==a.Index && alt.Rival.Active==b.Index) possible=true;
                    }
                    if(possible) { covered++;diff+="（其他回补分支覆盖）"; }
                    else wrongLead++;
                }
                else diff=$"{sim.State.MyActive!.Hp-a.Hp:+#;-#;0} / {sim.State.RivalActive!.Hp-b.Hp:+#;-#;0}";
            }
            string note=mine==null && interrupted!=null?"（未结算）":"";
            if(step.Actions.Any(a=>a.Kind=="Switch" && a.Index!=a.SwitchTo && a.Side=="Mine"))
                note+=$"（被换至 {step.After.Mine.Single(p=>p.Active).Index} 号）";
            string response=Regex.Match(decision.Reason,"估计最坏回应 ([^，]+)").Groups[1].Value;
            var line=$"|{step.Round}|{Pet(state.MyActive)} {state.MyActive.Hp} / {Pet(state.RivalActive)} {state.RivalActive.Hp}|"+
                $"{(old!=0?Name(old,true):"未记录")}{note}|{Name(enemy,false)}|{(old!=0 && old!=selected?"**"+Name(selected,true)+"**":Name(selected,true))}|{response}|{diff}|";
            lines.Add(line);
            if(old!=selected || step.Round is 3 or 21 or 45 or 56 or 61) Console.WriteLine(line);
        }
        string summary=$"共复算 {decisions} 轮，至少完成四回合 {four} 轮。可对照原建议 {comparable} 轮，首选变化 {changed} 轮。原招默认回补情景的阵位偏差有 {covered+wrongLead} 轮，其中其他回补分支覆盖 {covered} 轮，仍未覆盖 {wrongLead} 轮。";
        lines.Insert(2,summary+"\n");
        lines.Insert(3,"首选变化的回合为 "+string.Join("、",changes)+"。\n");
        if(latency.Count!=0)
        {
            var sorted=latency.Order().ToArray();
            string times=$"本地推理耗时（含首次启动，毫秒）均值 {sorted.Average():F1}，中位数 {sorted[(sorted.Length-1)/2]:F1}，P95 {sorted[(int)Math.Ceiling(sorted.Length*.95)-1]:F1}。";
            lines.Insert(4,times+"\n");
            Console.WriteLine(times);
        }
        if(branches.Count>0)
        {
            lines.AddRange(["","## 恶灵相关实招的分支核对","",
                "先作决策，再固定双方实招。保留双方前台不变的回补、标记和待核倒疗分支。威力随机值取中位，随机降项仍为采样，范围只表示样本极值。","","|回合|出招前判断|同阵位分支数|敌方模拟精力范围|实战敌方精力|","|---:|---|---:|---:|---:|"]);
            lines.AddRange(branches);
        }
        Console.WriteLine(summary);
        File.WriteAllLines(Path.Combine(directory,"review-"+prefix+".md"),lines,new UTF8Encoding(true));
    }
}

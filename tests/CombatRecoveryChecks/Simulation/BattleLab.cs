using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using MxClient.Core.Combat;

internal sealed record SimPet(uint Species, ushort Hp, ushort[] Skills, ushort Speed = 0,
    ushort MaxHp = 0, ushort Talent = 0, bool? Excited = null, BattlePanelStats? Panel = null,
    byte[]? Pp = null, int Shield = 0);

internal sealed record SimPlan(SimLine[] Lines, SimPet[]? Mine = null, SimPet[]? Rival = null,
    string? Match = null, int Step = 1, int Weather = 0, int WeatherLeft = 0, int? RivalMagic = null,
    int? RivalSpeed = null, bool PriorColdHit = false, int? RivalExtraActions = null,
    int? RivalAttack = null, int? RivalDefense = null,
    SimLine.FollowRoll[]? FollowRolls = null, bool TracePower = false);

internal static class BattleLab
{
    private static readonly JsonSerializerOptions Json = new()
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private static void ReviewResources(SimPlan plan,BattleState state,CombatCatalog catalog)
    {
        var root=new BattleSimulation(catalog,state,new("资源复核",[]));
        root.PrepareOutlook();
        double Stock(BattleSimulation sim,bool own) => (own?sim.State.MySpirits:sim.State.RivalSpirits)
            .Where(p=>!p.Died).Sum(p=>Enumerable.Range(0,4).Sum(i=>sim.StockValue(own,p,i)));
        double a=Stock(root,true),b=Stock(root,false),basis=root.Score();
        Console.WriteLine("按给定双方指令复算，分差相对开局，负数表示我方亏损。PP 分已计入总分。");
        foreach(var line in plan.Lines)
        {
            var sim=root.Fork();
            Console.WriteLine(line.Name);
            foreach(var pair in line.Turns)
            {
                var result=sim.Play(pair[0],pair[1]);
                var changed=sim.State.MySpirits.Where(p=>Enumerable.Range(0,4).Any(i=>
                    p.KnownPpAt(i)!=state.MySpirits.Single(q=>q.Index==p.Index).KnownPpAt(i)))
                    .Select(p=>$"#{p.Index} "+string.Join("/",Enumerable.Range(0,4).Select(i=>p.KnownPpAt(i))));
                Console.WriteLine($"R{result.Round} {string.Join(" ",result.Actions)} 我方PP {string.Join(" ",changed)} 我耗{a-Stock(sim,true):F1} 敌耗{b-Stock(sim,false):F1} 总分差{sim.Score()-basis:F1}");
            }
        }
        foreach(int move in root.LegalActions(true))
        {
            var choice=new BattleSearch(root,catalog,default).Run(null,[move],4);
            Console.WriteLine($"{TwoPlyBattleSearch.Name(move,state,true,catalog)} {choice.Depth}回合 综合{choice.Value:F1} 保底{choice.Floor:F1} 防控{choice.GuardValue:F1}");
        }
    }

    internal static BattleState RestoreTurn(BattleExperience match, int index)
    {
        var current=match.Steps[index];
        if(index>0 && match.Steps[index-1] is {} prior && prior.Round==current.Round &&
            prior.Actions is [{Side:"Rival",Kind:"Switch",Type:17 or 21}] &&
            prior.Before.Rival.Any(p=>p.Active && p.Hp==0) &&
            prior.Before.Mine.FirstOrDefault(p=>p.Active && p.Hp>0) is {} waiting)
            current=current with {Before=BattleExperienceSession.BeforeQueuedCost(current.Before,waiting)};
        // A replacement can also prepay its own queued move before the first action.
        if(index>0 && match.Steps[index-1] is {} swap && swap.Round==current.Round &&
            swap.Actions is [{Side:"Mine",Kind:"Switch",Type:17 or 21}] &&
            swap.Before.Mine.Any(p=>p.Active && p.Hp==0) &&
            swap.After.Mine.FirstOrDefault(p=>p.Active && p.Hp>0) is {} incoming)
            current=current with {Before=BattleExperienceSession.BeforeQueuedCost(current.Before,incoming)};
        var state = BattleAdviceChecks.RestorePosition(current);
        state.SimHistory=BattleSimulation.RecordedEvents(match.Steps.Take(index));
        // Import only the pre-decision state and already observed actions. Never replay a future result.
        foreach (var step in match.Steps.Take(index))
        {
            if (step.Actions.Any(a => a.Side == "Rival" && a.Kind == "Switch")) state.RivalHistory = default;
            else if (step.Actions.FirstOrDefault(a => a.Side == "Rival" && a.Kind == "Skill") is { } move)
                state.RivalHistory = AdviceReplay.ObserveCommand(state.RivalHistory, step, state.RivalActive!, move);
        }
        return state;
    }

    internal static BattleState Load(SimPlan plan, CombatCatalog catalog)
    {
        BattleState state;
        if (plan.Match is { } prefix)
        {
            if (!Regex.IsMatch(prefix, @"^\d{8}-\d{9}$") || plan.Mine != null || plan.Rival != null)
                throw new ArgumentException("历史局只接受年月日-时分秒毫秒前缀，不混用自定义队伍");
            var files = Directory.GetFiles(BattleExperienceStore.Root, prefix + "-*.json");
            if (files.Length != 1) throw new ArgumentException("没有找到唯一的历史对局");
            using var stream = File.OpenRead(files[0]);
            var match = JsonSerializer.Deserialize<BattleExperience>(stream)!;
            if (plan.Step < 1 || plan.Step > match.Steps.Length) throw new ArgumentException("Step 超出记录范围");
            state = RestoreTurn(match, plan.Step - 1);
        }
        else
        {
            state = new CombatModel().State;
            state.Bar = CombatBar.From(17);
            state.MyActiveIndex = state.RivalActiveIndex = 1;
            state.WeatherId = plan.Weather;
            state.WeatherEndRound = checked((uint)plan.WeatherLeft);
            state.MySpirits.AddRange(Team(plan.Mine));
            state.RivalSpirits.AddRange(Team(plan.Rival));
        }
        var rival = state.RivalActive!;
        // 与 RivalMagic 一致，传入不含装备及守护的能力值。仅影响本次离线推演。
        if (plan.RivalAttack is int attack)
            rival.OwnStats = (rival.OwnStats ?? new(null,null,null,null)) with { Attack = checked((ushort)attack) };
        if (plan.RivalDefense is int defense)
            rival.OwnStats = (rival.OwnStats ?? new(null,null,null,null)) with { Defense = checked((ushort)defense) };
        if (plan.RivalMagic is int magic)
            rival.OwnStats = (rival.OwnStats ?? new(null,null,null,null)) with { MagicAttack = checked((ushort)magic) };
        if (plan.RivalSpeed is int speed) rival.OwnPanelSpeed = checked((ushort)speed);
        return state;

        IEnumerable<SpiritState> Team(SimPet[]? team)
        {
            if (team is not { Length: >= 1 and <= 6 }) throw new ArgumentException("每队需要 1–6 只宠物");
            int index = 0;
            foreach (var p in team)
            {
                if (catalog.Spirit(p.Species) == null || p.Skills.Length > 4 || p.Skills.Distinct().Count() != p.Skills.Length ||
                    p.Pp != null && p.Pp.Length != p.Skills.Length || p.Shield < 0 ||
                    p.MaxHp > 0 && p.Hp > p.MaxHp) throw new ArgumentException("宠物资料、血量或配招错误");
                var pet = new SpiritState { Index = ++index, Id = p.Species, Level = 100, Hp = p.Hp,
                    MaxHp = p.MaxHp == 0 ? p.Hp : p.MaxHp, Shield = p.Shield, TalentId = p.Talent,
                    TalentLevel = (ushort)(p.Talent == 0 ? 0 : 1), CrystalExcited = p.Excited,
                    OwnStats = p.Panel, OwnPanelSpeed = p.Speed == 0 ? null : p.Speed };
                for (int i = 0; i < p.Skills.Length; i++)
                {
                    var move = catalog.Skill(p.Skills[i]) ?? throw new ArgumentException($"未知技能 {p.Skills[i]}");
                    pet.SkillIds[i] = p.Skills[i];
                    int pp = p.Pp == null ? move.PpMax : p.Pp[i];
                    if (pp > move.PpMax) throw new ArgumentException($"技能 {move.Id} 超出 PP 上限");
                    pet.SetKnownPp(i, checked((byte)pp));
                }
                yield return pet;
            }
        }
    }

    internal static void Run(string directory, string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        var data = Path.Combine(directory,"data");
        var catalog = CombatCatalog.Load(data);
        Codex.Load(data);
        if(args is ["--stone-2456-check"])
        {
            Stone2456Checks.Run(catalog, (ok, message) =>
            {
                if(!ok)throw new InvalidOperationException(message);
                Console.WriteLine(message);
            });
            return;
        }
        if(args.Length>0 && args[0]=="--zero")
        {
            ZeroTrial.Run(catalog,args[1..]);
            return;
        }
        if(args.Length>=2 && args[0]=="--trade-review")
        {
            EntryComparison.Review(DateOnly.ParseExact(args[1],"yyyyMMdd"),catalog);
            return;
        }
        if(args.Length>=2 && args[0]=="--entry-survival")
        {
            EntrySurvival.Run(DateOnly.ParseExact(args[1],"yyyyMMdd"),catalog);
            return;
        }
        if(args.Length>=3 && args[0]=="--entry-comparison")
        {
            EntryComparison.Run(DateOnly.ParseExact(args[1],"yyyyMMdd"),catalog,int.Parse(args[2]),args.Contains("--full"));
            return;
        }
        if(args.Length>0 && args[0]=="--catalog-check")
        {
            CatalogMoveChecks.Run(catalog,directory);
            return;
        }
        if(args.Length>=2 && args[0]=="--verify-acceleration")
        {
            DecisionAudit.VerifyAcceleration(args.Skip(1),catalog);
            return;
        }
        if(args.Length>=2 && args[0] is "--depth-review" or "--adaptive-review")
        {
            DecisionAudit.CompareDepth(args.Skip(1),catalog,directory,args[0]=="--adaptive-review");
            return;
        }
        if(args.Length>=2 && args[0]=="--lineup-review")
        {
            Parallel.ForEach(args.Skip(1).Distinct(),new ParallelOptions {MaxDegreeOfParallelism=4},
                prefix=>DecisionAudit.ReplayLineup(prefix,catalog,directory));
            return;
        }
        if(args.Length==2 && args[0]=="--calibration-review")
        {
            DecisionAudit.Profile(args[1]);
            return;
        }
        if(args.Length==2 && args[0]=="--decision-review")
        {
            DecisionAudit.Run(args[1],catalog,directory);
            return;
        }
        if(args.Length>=2 && args[0]=="--local-cuda")
        {
            LocalSearchChecks.Run(DateOnly.ParseExact(args[1],"yyyyMMdd"),catalog,args.Contains("--all"),directory);
            return;
        }
        if(args.Length>0 && args[0] is "--today" or "--today-cuda")
        {
            using var gpu=args[0]=="--today-cuda"?new CudaSearch("PoisonTreeSearch.cu"):null;
            var day=args.Length==2?DateOnly.ParseExact(args[1],"yyyyMMdd"):DateOnly.FromDateTime(DateTime.UtcNow.AddHours(8));
            DaySearch.Run(day,catalog,gpu);
            return;
        }
        if (args.Length == 0 || args[0] == "--check")
        {
            BattleLabChecks.Run(catalog);
            return;
        }
        var plan = JsonSerializer.Deserialize<SimPlan>(File.ReadAllText(args[0]), Json)!;
        var initial = Load(plan, catalog);
        if (args.Contains("--pp-review"))
        {
            ReviewResources(plan,initial,catalog);
            return;
        }
        if (args.Contains("--two-ply"))
        {
            using var cuda = args.Contains("--cuda") ? new CudaSearch("PoisonTreeSearch.cu") : null;
            var result = TwoPlyBattleSearch.Search(new BattleSimulation(catalog,initial,
                new SimLine("two-ply",[]),plan.PriorColdHit,plan.RivalExtraActions),catalog,cuda);
            Console.WriteLine(result.Summary());
            Console.WriteLine("收益矩阵（我方行，对方列）");
            Console.WriteLine("        "+string.Join(" | ",result.RivalActions));
            for(int i=0;i<result.MineActions.Length;i++)
                Console.WriteLine($"{result.MineActions[i],-14} "+string.Join(" | ",Enumerable.Range(0,result.RivalActions.Length)
                    .Select(j=>result.Opening[i,j].ToString("0.0"))));
            return;
        }
        bool json = args.Contains("--json");
        bool summary = args.Contains("--summary") && !json;
        if (plan.Lines == null || plan.Lines.Length == 0 && !args.Contains("--matrix"))
            throw new ArgumentException("请填写 Lines");
        if (args.Skip(1).Any(arg => arg is not ("--json" or "--matrix" or "--summary" or "--two-ply" or "--cuda")))
            throw new ArgumentException("可用 --matrix、--summary 或 --json");
        if (!json) Console.WriteLine("离线条件推演。未知面板按种族估算，通用解析会标出未定效果，无法量化的分支止于施放。");
        IEnumerable<SimLine> lines = plan.Lines;
        if (args.Contains("--matrix"))
        {
            lines = from a in Ready(initial.MyActive!) from b in Ready(initial.RivalActive!)
                    let canTie = catalog.Skill((uint)a)!.Speed == catalog.Skill((uint)b)!.Speed &&
                        Speed(initial.MyActive!) == Speed(initial.RivalActive!)
                    from tie in canTie ? new[] { true, false } : new[] { true }
                    select new SimLine($"{a}/{b}" + (!canTie ? "" : tie ? " 我方赢同速" : " 对方赢同速"), [[a,b]], MineWinsTie:tie);

            int Speed(SpiritState p) => BattlePetSpeeds.Effective(p,BattlePanelEstimate.From(p,catalog.Spirit(p.Id),initial.MySpirits.Contains(p)?initial.MyGuardianStats:initial.RivalGuardianStats).Speed).Low;
        }
        int errors = 0;
        foreach (var line in lines)
        {
            if (!json && !summary) Console.WriteLine($"\n{line.Name}  伤害取值 {line.Roll:0.##}");
            try
            {
                if (line.Turns == null || line.Turns.Length == 0) throw new ArgumentException("路线为空");
                var scenario = line with { FollowRolls = plan.FollowRolls ?? line.FollowRolls };
                if (plan.TracePower && !json && !summary)
                    scenario = scenario with { ObservePower = (mine, skill, hit) =>
                        Console.WriteLine($"  {(mine ? "我" : "敌")}{skill} 威力伤害{hit}（含溢出）") };
                var sim = new BattleSimulation(catalog, initial, scenario, plan.PriorColdHit, plan.RivalExtraActions);
                BattleSimulation.Turn? last = null;
                foreach (var pair in line.Turns)
                {
                    if (pair.Length != 2) throw new ArgumentException("每轮需要双方各一个行动");
                    var row = sim.Play(pair[0],pair[1]);
                    last = row;
                    if (!summary) Console.WriteLine(json ? JsonSerializer.Serialize(new { line.Name, Turn = row }, Json) : row.ToString());
                    if (row.Finished || sim.Unresolved) break;
                }
                if (last != null) line.Expect?.Verify(last);
                if (summary && last != null)
                    Console.WriteLine($"{line.Name} | {string.Join("、",sim.PartialMoves)} | R{last.Round} | 我方净损 {last.MineLoss} | 敌方净损 {last.RivalLoss} | 我{last.Mine} | 敌{last.Rival}");
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or NotSupportedException)
            {
                errors++;
                Console.WriteLine(json ? JsonSerializer.Serialize(new { line.Name, Error = ex.Message }, Json) : $"{line.Name} 停止 " + ex.Message);
            }
        }
        if (errors != 0) Environment.ExitCode = 2;

        static IEnumerable<int> Ready(SpiritState pet) => Enumerable.Range(0,4)
            .Where(i => pet.SkillIds[i] > 0 && pet.KnownPpAt(i) > 0).Select(i => (int)pet.SkillIds[i]);
    }
}

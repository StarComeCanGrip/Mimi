using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using MxClient.Core.Combat;

internal sealed record SimPet(uint Species, ushort Hp, ushort[] Skills, ushort Speed = 0,
    ushort MaxHp = 0, ushort Talent = 0, bool? Excited = null, BattlePanelStats? Panel = null,
    byte[]? Pp = null, int Shield = 0);

internal sealed record ExpectedTurn(uint? Round = null, int[]? MineHp = null, int[]? RivalHp = null,
    int[]? MinePp = null, int[]? RivalPp = null, int? MineLock = null, int? RivalLock = null)
{
    internal void Verify(BattleSimulation.Turn turn)
    {
        if (Round != null && turn.Round != Round || MineLock != null && turn.Mine.Lock != MineLock ||
            RivalLock != null && turn.Rival.Lock != RivalLock)
            throw new InvalidOperationException($"R{turn.Round} 回合或禁锢余量与预期不符");
        Test(MineHp,turn.Mine.Hp,"我方血量");
        Test(RivalHp,turn.Rival.Hp,"敌方血量");
        Test(MinePp,turn.Mine.Pp,"我方前台PP");
        Test(RivalPp,turn.Rival.Pp,"敌方前台PP");
        static void Test(int[]? expected,int[] actual,string field)
        {
            if (expected != null && !expected.SequenceEqual(actual))
                throw new InvalidOperationException($"{field} 预期 [{string.Join("/",expected)}] 实际 [{string.Join("/",actual)}]");
        }
    }
}

internal sealed record SimLine(string Name, int[][] Turns, double Roll = 0.5,
    bool MineWinsTie = true, int[]? ThroughDodge = null, int[]? MissMine = null, int[]? MissRival = null,
    int[]? Paralyzed = null, bool NewShieldImmediate = false, ExpectedTurn? Expect = null,
    int[]? MineDraws = null, int[]? RivalDraws = null, int[]? MineDrops = null, int[]? RivalDrops = null,
    byte ExpelChoice = 0);

internal sealed record SimPlan(SimLine[] Lines, SimPet[]? Mine = null, SimPet[]? Rival = null,
    string? Match = null, int Step = 1, int Weather = 0, int WeatherLeft = 0, int? RivalMagic = null,
    int? RivalSpeed = null, bool PriorColdHit = false, int? RivalExtraActions = null);

internal static class BattleLab
{
    private static readonly JsonSerializerOptions Json = new()
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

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
            state = BattleAdviceChecks.RestorePosition(match.Steps[plan.Step - 1]);
            // Import only the pre-decision state and already observed actions. Never replay a future result.
            foreach (var step in match.Steps.Take(plan.Step - 1))
            {
                if (step.Actions.Any(a => a.Side == "Rival" && a.Kind == "Switch")) state.RivalHistory = default;
                else if (step.Actions.FirstOrDefault(a => a.Side == "Rival" && a.Kind == "Skill") is { } move)
                    state.RivalHistory = AdviceReplay.ObserveCommand(state.RivalHistory, step, state.RivalActive!, move);
            }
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
        if (args.Length == 0 || args[0] == "--check")
        {
            BattleLabChecks.Run(catalog);
            return;
        }
        var plan = JsonSerializer.Deserialize<SimPlan>(File.ReadAllText(args[0]), Json)!;
        var initial = Load(plan, catalog);
        bool json = args.Contains("--json");
        bool summary = args.Contains("--summary") && !json;
        if (plan.Lines == null || plan.Lines.Length == 0 && !args.Contains("--matrix"))
            throw new ArgumentException("请填写 Lines");
        if (args.Skip(1).Any(arg => arg is not ("--json" or "--matrix" or "--summary")))
            throw new ArgumentException("可用 --matrix、--summary 或 --json");
        if (!json) Console.WriteLine("离线条件推演。未知面板按种族估算，未实现的主动技能会停止该分支。");
        IEnumerable<SimLine> lines = plan.Lines;
        if (args.Contains("--matrix"))
        {
            lines = from a in Ready(initial.MyActive!) from b in Ready(initial.RivalActive!)
                    let canTie = catalog.Skill((uint)a)!.Speed == catalog.Skill((uint)b)!.Speed &&
                        Speed(initial.MyActive!) == Speed(initial.RivalActive!)
                    from tie in canTie ? new[] { true, false } : new[] { true }
                    select new SimLine($"{a}/{b}" + (!canTie ? "" : tie ? " 我方赢同速" : " 对方赢同速"), [[a,b]], MineWinsTie:tie);

            int Speed(SpiritState p) => BattlePetSpeeds.Effective(p,p.OwnPanelSpeed ?? BattlePetSpeeds.Maximum(p,catalog) ?? 0).Low;
        }
        int errors = 0;
        foreach (var line in lines)
        {
            if (!json && !summary) Console.WriteLine($"\n{line.Name}  伤害取值 {line.Roll:0.##}");
            try
            {
                if (line.Turns == null || line.Turns.Length == 0) throw new ArgumentException("路线为空");
                var sim = new BattleSimulation(catalog, initial, line, plan.PriorColdHit, plan.RivalExtraActions);
                BattleSimulation.Turn? last = null;
                foreach (var pair in line.Turns)
                {
                    if (pair.Length != 2) throw new ArgumentException("每轮需要双方各一个行动");
                    var row = sim.Play(pair[0],pair[1]);
                    last = row;
                    if (!summary) Console.WriteLine(json ? JsonSerializer.Serialize(new { line.Name, Turn = row }, Json) : row.ToString());
                    if (row.Finished) break;
                }
                if (last != null) line.Expect?.Verify(last);
                if (summary && last != null)
                    Console.WriteLine($"{line.Name} | R{last.Round} | 我方净损 {last.MineLoss} | 敌方净损 {last.RivalLoss} | 我{last.Mine} | 敌{last.Rival}");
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

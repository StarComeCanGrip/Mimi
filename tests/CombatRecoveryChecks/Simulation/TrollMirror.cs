using MxClient.Core.Combat;

// Simultaneous choices. The terminal value is a short-horizon comparison, not a win rate.
internal sealed class TrollMirror
{
    // Efforts use 4-point increments. Attack and Defense refer to magic stats throughout.
    // Kind 0/1 is physical gear, 2/3 magic gear. Odd kinds are Timid.
    // Only the Timid 515/439/305/322 panel is observed. Other builds are projections.
    internal readonly record struct Effort(int Hp, int Attack, int Resist, int Speed)
    {
        public override string ToString() => $"{Hp * 4}/{Attack * 4}/{Resist * 4}/{Speed * 4}";
    }
    internal readonly record struct Build(int Kind, Effort Ev, int Gear)
    {
        internal bool Timid => (Kind & 1) != 0;
        internal int Max => 515 + Ev.Hp;
        internal int Speed => (230 + Ev.Speed) * (Timid ? 11 : 10) / 10;
        internal int Attack => (346 + Ev.Attack) * (Timid ? 10 : 11) / 10 + 30;
        internal int Defense => 305 + Ev.Resist + (Kind >= 2 ? Gear : 0);
        internal string Name => (Timid ? "胆小" : "保守") + (Kind >= 2 ? "魔抗" : "物防");
        public override string ToString() => $"{Name} {Ev} 面板{Max}/{Attack}/{Defense}/{Speed}";
    }
    private const int Soul = 0, Fire = 1, Shadow = 2, Bone = 3;
    private static readonly int[] Priority = [13, 11, 10, 8];
    private static readonly uint[] Moves = [3993, 3995, 3994, 3996];
    private readonly int[] pp;
    private readonly int[] power;
    private readonly double ghost;
    private readonly record struct Stock(int Guard, int Flame, int Dark, int Strike)
    {
        public int FirstReady => Guard > 0 ? Soul : Flame > 0 ? Fire : Dark > 0 ? Shadow : Strike > 0 ? Bone : -1;
        public int At(int i) => i switch { Soul => Guard, Fire => Flame, Shadow => Dark, _ => Strike };
        public Stock Change(int i, int delta, int max)
        {
            int n = Math.Clamp(At(i) + delta, 0, max);
            return i switch { Soul => this with { Guard = n }, Fire => this with { Flame = n }, Shadow => this with { Dark = n }, _ => this with { Strike = n } };
        }
    }
    private struct Pet
    {
        public int Hp, Shield, Stage, Ward, Track, Tracked, Echo, LastBone;
        public bool Charged, Boost, DoubleHeal;
        public Stock Pp;
        public readonly double Value => Hp + Shield + Stage * 55 + Math.Min(2, Ward) * 18 + (Charged ? 52 : 0) +
            (Boost ? 50 : 0) + (DoubleHeal ? 60 : 0) + Echo * 60 + Math.Min(2, Pp.Guard) * 14 + Math.Min(3, Pp.Flame) * 8 + Pp.Dark * 3 + Pp.Strike * 2;
    }
    private struct Position { public Pet A, B; public int Sun; }
    private readonly record struct Scenario(Build A, Build B, double RollA = .5, double RollB = .5,
        bool BlockSun = false, bool Echo = true, int Tie = 0);
    private TrollMirror(CombatCatalog catalog)
    {
        var skills = Moves.Select(id => catalog.Skill(id)!).ToArray();
        pp = skills.Select(m => m.PpMax).ToArray();
        power = skills.Select(m => m.PowerValue).ToArray();
        ghost = BattleMatchup.DamageMultiplier(BattleMatchup.Relation(skills[Shadow].Property, catalog.Spirit(3446), 0, false));
        if (!skills.Select(m => m.Speed).SequenceEqual(Priority) || ghost != 2) throw new InvalidOperationException("巨魔数据已变更");
    }
    private Position Initial(Scenario s)
    {
        Pet Full(Build b) => new() { Hp = b.Max, Shield = 100, Pp = new(pp[0], pp[1], pp[2], pp[3]) };
        return new() { A = Full(s.A), B = Full(s.B) };
    }

    private static int Hit(ref Pet t, int max, int raw, bool isGhost, bool boost)
    {
        if (raw <= 0) return 0;
        if (boost) raw = raw * 13 / 10;
        if (t.Ward > 0) raw = (isGhost == (2 * raw >= max)) ? raw * 4 / 10 : raw - 40;
        int dealt = Math.Max(1, raw);
        int absorb = Math.Min(dealt, t.Shield);
        t.Shield -= absorb;
        t.Hp = Math.Max(0, t.Hp - dealt + absorb);
        return dealt;
    }
    private void Act(ref Pet p, ref Pet t, Build b, Build enemy, int move, int reply,
        bool first, ref int sun, double roll, Scenario s)
    {
        bool ghostMove = move != Fire;
        bool charge = p.Charged && move != Bone;
        // Spend a previous charge before Soul can establish the next one.
        if (charge) p.Charged = false;
        bool bonus = p.Boost, heal = p.DoubleHeal;
        p.Boost = p.DoubleHeal = false;
        if (p.Track > 0)
        {
            p.Track--;
            if (reply == p.Tracked && s.Echo) { p.Echo = 2; p.Track = 0; }
        }
        if (move == Soul)
        {
            p.Ward = 5;
            p.Hp = Math.Min(b.Max, p.Hp + b.Max * (heal ? 8 : 4) / 10);
            p.Charged = p.Hp == b.Max;
        }
        if (move == Fire && !first && !s.BlockSun) sun = 4;
        int damage = 0;
        if (move != Bone)
        {
            int basePower = power[move] + (move == Fire ? Math.Min(80, t.Stage * 20) : 0) - (!first && reply == Fire ? 20 : 0);
            double modifier = ghostMove ? ghost : sun > 0 ? 1.4 : 1;
            var range = BattleDamageCalculator.Power(100, basePower, b.Attack, enemy.Defense, p.Stage, 0, modifier)!.Value;
            int raw = range.Min + (int)Math.Round((range.Max - range.Min) * roll);
            damage = Hit(ref t, enemy.Max, raw, ghostMove, bonus);
        }
        if (move == Fire)
        {
            p.Stage = Math.Min(6, p.Stage + 1);
            Hit(ref t, enemy.Max, Math.Min(150, enemy.Defense / 5), false, bonus);
            if (t.Stage >= 2)
            {
                t.Stage = 0;
                Hit(ref t, enemy.Max, Math.Min(120, 30 + damage * 3 / 10), false, bonus);
            }
        }
        if (move == Shadow) { p.Tracked = reply; p.Track = 4; } // Both carry 3993, so confusion cannot restore HP/PP.
        if (move == Bone)
        {
            Hit(ref t, enemy.Max, Math.Min(300, 60 + (b.Max - p.Hp) * 4 / 10), true, bonus);
            for (int i = 0; i < 4; i++)
            {
                if (i != Bone) p.Pp = p.Pp.Change(i, 1, pp[i]);
                if (2 * p.Hp <= b.Max) t.Pp = t.Pp.Change(i, -(15 * pp[i] + 99) / 100, pp[i]);
            }
            if (p.LastBone > 0) { p.Boost = p.Hp > p.LastBone; p.DoubleHeal = p.Hp < p.LastBone; }
            p.LastBone = p.Hp;
        }
        if (charge)
        {
            Hit(ref t, enemy.Max, 80, ghostMove, bonus);
            t.Pp = t.Pp.Change(reply, -2, pp[reply]);
        }
        if (p.Echo > 0 && t.Hp > 0)
        {
            p.Echo--;
            int raw = Math.Min(150, 50 + (b.Max - p.Hp) * 3 / 10);
            Hit(ref t, enemy.Max, (int)(raw * (ghostMove ? ghost : 1)), ghostMove, bonus);
            if (t.Hp > p.Hp)
            {
                int amount = Math.Min(400, (t.Hp - p.Hp) / 2);
                int dealt = Hit(ref t, enemy.Max, amount, ghostMove, bonus);
                p.Hp = Math.Min(b.Max, p.Hp + dealt * (heal ? 2 : 1));
            }
            else for (int i = 0; i < 4; i++) t.Pp = t.Pp.Change(i, -1, pp[i]);
        }
    }
    private Position Step(Scenario s, Position pos, int a, int b, bool tieA)
    {
        bool first = a == b ? (s.A.Speed == s.B.Speed ? tieA : s.A.Speed > s.B.Speed) : a < b;
        // Actions are committed before target-slot PP deletion. A KO prevents the second hit.
        pos.A.Pp = pos.A.Pp.Change(a, -1, pp[a]);
        pos.B.Pp = pos.B.Pp.Change(b, -1, pp[b]);
        if (first) Act(ref pos.A, ref pos.B, s.A, s.B, a, b, true, ref pos.Sun, s.RollA, s);
        if (pos.B.Hp > 0) Act(ref pos.B, ref pos.A, s.B, s.A, b, a, !first, ref pos.Sun, s.RollB, s);
        if (!first && pos.A.Hp > 0) Act(ref pos.A, ref pos.B, s.A, s.B, a, b, false, ref pos.Sun, s.RollA, s);
        if (a != Soul && pos.A.Ward > 0) pos.A.Ward--;
        if (b != Soul && pos.B.Ward > 0) pos.B.Ward--;
        if (pos.Sun > 0) pos.Sun--;
        return pos;
    }

    private double Value(Scenario s, Position pos, int depth, Span<double> policy)
    {
        if (pos.A.Hp == 0 || pos.B.Hp == 0) return (pos.B.Hp == 0 ? 1 : -1) * (1400 + depth * 10);
        int row = pos.A.Pp.FirstReady, col = pos.B.Pp.FirstReady;
        if (row < 0 || col < 0) return row == col ? 0 : row < 0 ? -1000 : 1000;
        if (depth == 0) return pos.A.Value - pos.B.Value;
        Span<double> m = stackalloc double[16], sub = stackalloc double[4];
        for (int a = 0; a < 4; a++)
            for (int b = 0; b < 4; b++)
            {
                if (pos.A.Pp.At(a) == 0 || pos.B.Pp.At(b) == 0)
                {
                    continue;
                }
                double v = Value(s, Step(s, pos, a, b, s.Tie >= 0), depth - 1, sub);
                if (a == b && s.A.Speed == s.B.Speed && s.Tie == 0)
                    v = (v + Value(s, Step(s, pos, a, b, false), depth - 1, sub)) / 2;
                m[4 * a + b] = v;
            }
        // Replace exhausted moves with duplicates of legal actions, then fold their weights.
        for (int a = 0; a < 4; a++)
            for (int b = 0; b < 4; b++)
                if (pos.A.Pp.At(a) == 0 || pos.B.Pp.At(b) == 0)
                    m[4 * a + b] = m[4 * (pos.A.Pp.At(a) == 0 ? row : a) + (pos.B.Pp.At(b) == 0 ? col : b)];
        double result = FourMoveGame.Equilibrium(m, policy);
        for (int a = 0; a < 4; a++)
            if (pos.A.Pp.At(a) == 0) { policy[row] += policy[a]; policy[a] = 0; }
        return result;
    }
    private static string Plan(double[] p) => string.Join(" ", Enumerable.Range(0, 4).Where(i => p[i] >= .005)
        .Select(i => $"{Priority[i]}速{p[i]:P0}"));
    private (double Score, string Plan) Solve(Scenario s, int depth, Position? start = null)
    {
        double[] policy = new double[4];
        double score = Value(s, start ?? Initial(s), depth, policy);
        return (score, Plan(policy));
    }
    private static IEnumerable<Effort> Grid()
    {
        int[] points = [0, 1, 16, 32, 47, 48, 62, 63];
        foreach (int hp in points)
            foreach (int spd in points)
                foreach (int ma in points)
                {
                    int md = 127 - hp - spd - ma;
                    if (md >= 0 && md <= 63) yield return new(hp, ma, md, spd);
                }
    }
    private record Result(Build Build, double Mean, double Worst);
    private Result[] Rank(IEnumerable<Build> options, Build[] rivals, int depth, double roll = .5)
    {
        return options.AsParallel().WithDegreeOfParallelism(Math.Min(6, Environment.ProcessorCount)).Select(b =>
        {
            double sum = 0, min = double.PositiveInfinity;
            Span<double> p = stackalloc double[4];
            foreach (var r in rivals)
            {
                Scenario s = new(b, r, roll, roll);
                double score = Value(s, Initial(s), depth, p);
                min = Math.Min(score, min);
                sum += score;
            }
            return new Result(b, sum / rivals.Length, min);
        }).OrderByDescending(r => r.Mean).ThenByDescending(r => r.Worst).ThenByDescending(r => r.Build.Speed)
            .ThenByDescending(r => r.Build.Attack).ThenByDescending(r => r.Build.Max).ThenBy(r => r.Build.Kind).ToArray();
    }
    private static IEnumerable<Build> Fine(int gear, int kind)
    {
        for (int speed = 0; speed <= 1; speed++)
            for (int attack = 1 - speed; attack <= 63; attack++)
                yield return new(kind, new(63, attack, 64 - speed - attack, speed), gear);
    }
    // Full HP at key speed thresholds, plus full Speed with all three two-stat splits.
    private static IEnumerable<Build> TimidOptions(int gear, int kind)
    {
        foreach (int speed in new[] { 0, 1, 37, 38, 63 })
            for (int attack = 0; attack <= 63; attack++)
            {
                int resist = 64 - speed - attack;
                if (resist is >= 0 and <= 63) yield return new(kind, new(63, attack, resist, speed), gear);
            }
        for (int split = 1; split <= 63; split++)
        {
            yield return new(kind, new(split, 64 - split, 0, 63), gear);
            yield return new(kind, new(split, 0, 64 - split, 63), gear);
            yield return new(kind, new(0, split, 64 - split, 63), gear);
        }
    }
    private void TimidReport(int gear, int depth, Build[] rivals)
    {
        var options = new[] { 1, 3 }.SelectMany(k => TimidOptions(gear, k)).Distinct().ToArray();
        Console.WriteLine($"固定胆小，魔抗差额 +{gear}，{rivals.Length} 个对手，{options.Length} 组，精力/魔攻/魔抗/速度");
        var bySpeed = Rank(options, rivals, depth).GroupBy(r => (r.Build.Kind, r.Build.Speed)).ToArray();
        var selected = bySpeed.Select(g => g.First().Build).ToArray();
        foreach (var group in bySpeed)
        {
            var r = group.First();
            Console.WriteLine($"{r.Build} 均值{r.Mean:F2} 最低{r.Worst:F2}");
        }
        var current = new Build(1, new(0, 63, 0, 63), gear);
        const int ma = 37; // Fixed opponent allocation across gear scenarios.
        var modest = new Build(2, new(63, ma, 64 - ma, 0), gear);
        var slow = selected.First(b => b.Kind == 3 && b.Speed == 253);
        var fast = selected.First(b => b.Kind == 3 && b.Speed == 322);
        var common = selected.Concat(new[]{current,modest,new Build(3,new(1,63,0,63),gear),
            new Build(3,new(63,32,32,0),gear),new Build(3,new(63,1,63,0),gear)}).Distinct().ToArray();
        var opponents = rivals.Concat(selected).Append(modest).Distinct().ToArray();
        foreach (var (d, roll) in new[] { (3, .5), (4, 0.0), (4, .5), (4, 1.0), (5, .5) })
        {
            Console.WriteLine($"固定对手加各速度代表共{opponents.Length}组，深度{d}，伤害档{roll}");
            foreach (var r in Rank(common, opponents, d, roll))
                Console.WriteLine($"{r.Build} 均值{r.Mean:F2} 最低{r.Worst:F2}");
        }
        foreach (var b in new[] { slow, fast, current })
            foreach (var r in new[] { modest, slow, current })
                Lines(new(b, r), depth);
        Console.WriteLine("各档候选");
        foreach (var group in bySpeed)
            foreach (var r in group)
                Console.WriteLine($"{r.Build} 均值{r.Mean:F2} 最低{r.Worst:F2}");
    }
    private void Report(int gear, int depth, string mode, int ma)
    {
        var all = Enumerable.Range(0, 4).SelectMany(k => Grid().Select(ev => new Build(k, ev, gear))).ToArray();
        var profiles = all.Where(b => b.Ev is { Attack: 63, Speed: 63, Hp: 1 } or { Attack: 63, Hp: 63, Speed: 1 }
            or { Attack: 63, Resist: 63, Speed: 1 } or { Hp: 63, Resist: 63, Speed: 1 }).ToArray();
        if (mode is "fine" or "focus" or "timid")
        {
            // Identical opponent allocations for every candidate, including slow mirrors.
            var rivals = profiles.Concat(new[] { 1, 16, 32, 48, 63 }.Select(a => new Build(2, new(63, a, 64 - a, 0), gear))).ToArray();
            if (mode == "timid")
            {
                TimidReport(gear, depth, rivals);
                return;
            }
            var options = Enumerable.Range(0, 4).SelectMany(k => Fine(gear, k)).Concat(profiles).Distinct().ToArray();
            Console.WriteLine($"魔抗差额 +{gear}，{rivals.Length} 个固定对手，{depth} 回合，精力/魔攻/魔抗/速度");
            if (mode == "focus")
            {
                Build lead = new(2, new(63, ma, 64 - ma, 0), gear);
                Build fast = new(1, new(0, 63, 0, 63), gear); // Observed panel, no assumption about the unused 4 points.
                Build[] picks = [lead,
                    new(2, new(63, ma, 63 - ma, 1), gear),
                    new(2, new(62, ma, 65 - ma, 0), gear),
                    new(2, new(63, 16, 48, 0), gear),
                    new(2, new(63, 32, 32, 0), gear),
                    new(2, new(63, 63, 1, 0), gear),
                    new(2, new(63, 63, 0, 1), gear),
                    new(0, new(63, 1, 63, 0), gear),
                    new(3, new(63, 34, 30, 0), gear),
                    new(1, new(63, 1, 63, 0), gear),
                    fast];
                foreach (double roll in depth == 4 ? new[] { 0, .5, 1 } : new[] { .5 })
                {
                    Console.WriteLine($"伤害档 {roll}");
                    foreach (var r in Rank(picks.Distinct(), rivals, depth, roll))
                        Console.WriteLine($"{r.Build} 均值{r.Mean:F2} 最低{r.Worst:F2}");
                }
                foreach (var s in new Scenario[]{new(lead,lead),new(lead,fast),new(fast,lead),new(lead,lead,Tie:1),
                    new(lead,lead,Tie:-1)}) Lines(s, depth);
                return;
            }
            Console.WriteLine($"细筛 {options.Length} 组");
            foreach (var r in Rank(options, rivals, depth))
                Console.WriteLine($"{r.Build} 均值{r.Mean:F2} 最低{r.Worst:F2}");
            return;
        }
        Console.WriteLine($"魔抗装备差额 +{gear}，粗筛 {all.Length} 组，基准对手 {profiles.Length} 组。努力顺序精力/魔攻/魔抗/速度");
        var coarse = Rank(all, profiles, 3);
        var finalists = coarse.GroupBy(r => r.Build.Kind).SelectMany(group => group.Take(3)).Select(r => r.Build)
            .Concat(profiles).Distinct().ToArray();
        var final = Rank(finalists, finalists, depth);
        Console.WriteLine($"复赛 {final.Length} 组互打 {depth} 回合，按对全部对手平均分排序。");
        foreach (var r in final) Console.WriteLine($"{r.Build} 均值{r.Mean:F1} 最低{r.Worst:F1}");
        var top = final.GroupBy(r => r.Build.Kind).Select(g => g.First().Build).OrderBy(b => b.Kind).ToArray();
        Console.WriteLine("四类各取一组交叉。行方首招及均衡分");
        foreach (var a in top)
            foreach (var b in top)
            {
                var (v, line) = Solve(new(a, b), depth);
                Console.WriteLine($"{a.Name} 对 {b.Name} {v:F1} {line}");
            }
        var winner = final[0].Build;
        foreach (var rival in new[] { winner, top.First(b => b.Timid != winner.Timid), profiles.Single(b => b.Kind == 1 && b.Ev.Speed == 63) }.Distinct())
            Lines(new(winner, rival), depth);
    }
    private void Lines(Scenario s, int depth)
    {
        var (lead, rival) = (s.A, s.B);
        Console.WriteLine($"我 {lead} 对 {rival} 同速顺序{s.Tie}");
        foreach (var (desc, test) in new (string, Scenario)[]{
            ("中值",s),("双低",s with {RollA=0,RollB=0}),("双高",s with {RollA=1,RollB=1}),
            ("我低敌高",s with {RollA=0,RollB=1}),("我高敌低",s with {RollA=1,RollB=0}),
            ("只禁暴晒",s with {BlockSun=true}),("不计吞光追击",s with {Echo=false})})
        {
            var (v, line) = Solve(test, depth);
            Console.WriteLine($"  {desc} {v:F1} {line}");
        }
        foreach (int a in new[] { Fire, Soul, Shadow })
            foreach (int b in new[] { Fire, Soul, Shadow })
                foreach (bool first in a == b && lead.Speed == rival.Speed && s.Tie == 0 ? new[] { true, false } :
                    new[] { lead.Speed == rival.Speed ? s.Tie > 0 : lead.Speed > rival.Speed })
                {
                    var pos = Step(s, Initial(s), a, b, first);
                    var (v, line) = Solve(s, depth - 1, pos);
                    string order = a == b ? (first ? "快" : "慢") : "";
                    Console.WriteLine($"  {Priority[a]}/{Priority[b]}{order} 血盾{pos.A.Hp}+{pos.A.Shield} 对 {pos.B.Hp}+{pos.B.Shield} 续选{line} 分{v:F1}");
                    if (a == Fire && b == Fire)
                    {
                        var second = Step(s, pos, Fire, Fire, first);
                        Console.WriteLine($"    若双方再11且顺序不变，我{second.A.Hp}血魔攻+{second.A.Stage} 对 {second.B.Hp}血魔攻+{second.B.Stage}");
                    }
                }
    }
    // Start at the first actionable turn after entry. Resolve the outgoing pet's turn separately.
    private Position InterceptStart(Scenario s, int stage, int ward, int sun, int hp, int shield, int guardPp)
    {
        var start = Initial(s);
        start.B.Stage = stage;
        start.B.Hp = hp;
        start.B.Shield = shield;
        start.B.Pp = start.B.Pp with { Flame = pp[Fire] - stage, Guard = guardPp };
        start.B.Ward = ward;
        start.Sun = sun;
        return start;
    }

    // Check every integer power roll. Soul's half-HP threshold can make damage non-monotone.
    private (int Min, int Max) FireRange(Scenario s, Position start)
    {
        var range = BattleDamageCalculator.Power(100, power[Fire] + Math.Min(80, 20 * start.B.Stage),
            s.A.Attack, s.B.Defense, start.A.Stage, 0, start.Sun > 0 ? 1.4 : 1)!.Value;
        int low = int.MaxValue, high = 0;
        for (int raw = range.Min; raw <= range.Max; raw++)
        {
            var p = start;
            p.B.Hp = 10000;
            p.B.Shield = 0;
            double roll = (raw - range.Min) / (double)Math.Max(1, range.Max - range.Min);
            Act(ref p.A, ref p.B, s.A, s.B, Fire, Fire, true, ref p.Sun, roll, s);
            low = Math.Min(low, 10000 - p.B.Hp);
            high = Math.Max(high, 10000 - p.B.Hp);
        }
        return (low, high);
    }

    private void Intercept(int gear, int depth)
    {
        Build own = new(1, new(0, 63, 0, 63), gear);
        Build enemy = new(2, new(63, 37, 27, 0), gear);
        Scenario s = new(own, enemy);
        Console.WriteLine($"我方战报面板 {own.Max}/{own.Attack}/{own.Defense}/{own.Speed}，入场100盾。假设敌方 {enemy}，深度{depth}");
        foreach (var target in new[] { enemy, own, new Build(2, new(63, 1, 63, 0), gear) })
        foreach (int stage in new[] { 2, 3, 4 })
        foreach (int sun in new[] { 0, 2 })
        foreach (int ward in new[] { 0, 2 })
        {
            Scenario trial = new(own, target);
            var pos = InterceptStart(trial, stage, ward, sun, target.Max, 0, 5);
            var (low, high) = FireRange(trial, pos);
            Console.WriteLine($"先11 敌血上限{target.Max}魔抗{target.Defense} +{stage} 暴晒{sun} 防控{ward} 伤害{low}~{high}");
        }
        foreach (var (stage, ward, sun, hp, shield, guard) in new[] {
            (3,0,2,578,0,5), (3,0,2,380,0,5), (3,0,2,300,0,0), (3,2,2,578,0,5),
            (3,2,2,380,0,5), (3,0,0,578,0,5), (3,0,2,578,100,5), (4,0,1,578,0,5),
            (3,0,2,300,0,5), (3,5,1,578,0,5), (3,0,2,578,0,0), (2,0,2,578,0,5) })
        {
            var pos = InterceptStart(s, stage, ward, sun, hp, shield, guard);
            pos.B.Charged = ward == 5;
            var (score, opening) = Solve(s, depth, pos);
            Console.WriteLine($"敌+{stage} 血盾{hp}+{shield} 暴晒{sun} 招魂{ward}余{guard}PP 蓄满{pos.B.Charged} 首选{opening} 均衡分{score:F1}");
            for (int a = 0; a < 4; a++)
            {
                double worst = double.PositiveInfinity;
                int threat = -1;
                for (int b = 0; b < 4; b++)
                {
                    if (pos.B.Pp.At(b) == 0) continue;
                    var next = Step(s, pos, a, b, true);
                    var (value, plan) = Solve(s, depth - 1, next);
                    if (value < worst) { worst = value; threat = b; }
                    Console.WriteLine($"  {Priority[a]}/{Priority[b]} 我{next.A.Hp}+{next.A.Shield}魔攻{next.A.Stage} 敌{next.B.Hp}+{next.B.Shield}魔攻{next.B.Stage} 续选{plan} 分{value:F1}");
                }
                Console.WriteLine($"  固定{Priority[a]} 最差应对敌{Priority[threat]} 分{worst:F1}");
            }
        }
        var atEntry = InterceptStart(s, 3, 0, 2, enemy.Max, 0, 5);
        foreach (int reply in new[] { Fire, Soul })
        {
            var next = Step(s, atEntry, Fire, reply, true);
            foreach (int move in new[] { Soul, Fire, Shadow })
            foreach (int response in new[] { Soul, Fire, Shadow })
            {
                var end = Step(s, next, move, response, true);
                Console.WriteLine($"首轮11/{Priority[reply]} 次轮{Priority[move]}/{Priority[response]} 我{end.A.Hp}+{end.A.Shield}魔攻{end.A.Stage} 敌{end.B.Hp}+{end.B.Shield}魔攻{end.B.Stage}");
            }
        }
        // The same pair, changing only who wins the equal-speed race.
        var tied = new Scenario(own, own);
        var tieStart = InterceptStart(tied, 3, 0, 2, own.Max, 0, 5);
        foreach (bool first in new[] { true, false })
        {
            var after = Step(tied, tieStart, Fire, Fire, first);
            Console.WriteLine($"双方322速互11 我先{first} 我{after.A.Hp}+{after.A.Shield} 敌{after.B.Hp}+{after.B.Shield} 敌魔攻{after.B.Stage}");
        }
    }

    internal static void Run(string directory, string[] args)
    {
        var catalog = CombatCatalog.Load(Path.Combine(directory, "data"));
        var sim = new TrollMirror(catalog);
        sim.Check();
        if (args.Length > 0 && args[0] == "check") return;
        int gear = args.Length > 0 ? int.Parse(args[0]) : 40, depth = args.Length > 1 ? int.Parse(args[1]) : 4;
        if (gear is < 0 or > 150 || depth is < 3 or > 5) throw new ArgumentException("魔抗差额0至150，深度3至5");
        string mode = args.Length > 2 ? args[2] : "grid";
        if (mode == "intercept" && args.Length == 3) { sim.Intercept(gear, depth); return; }
        int ma = args.Length > 3 ? int.Parse(args[3]) : 148;
        if (mode is not ("grid" or "fine" or "focus" or "timid") || args.Length > (mode == "focus" ? 4 : 3) ||
            ma is < 8 or > 252 || ma % 4 != 0) throw new ArgumentException("grid、fine、timid、intercept 或 focus [魔攻努力8至252，4的倍数]");
        sim.Report(gear, depth, mode, ma / 4);
    }
    internal static void Check(CombatCatalog catalog) => new TrollMirror(catalog).Check();
    private void Check()
    {
        void Test(bool ok, string msg) { if (!ok) throw new InvalidOperationException("巨魔内战 " + msg); }
        Build a = new(1, new(0, 63, 1, 63), 40);
        var s = new Scenario(a, a);
        Test(a.Speed == 322 && a.Attack == 439 && a.Max == 515, "面板");
        var xy = Step(s, Initial(s), Fire, Fire, true);
        Test(xy.Sun > 0 && xy.A.Stage == 1 && xy.B.Stage == 1 && xy.A.Hp < xy.B.Hp, "后手立即暴晒");
        var ab = Step(s, Initial(s), Soul, Shadow, true);
        Test(ab.A.Charged && ab.B.Hp < a.Max && ab.B.Track == 4 && ab.B.Pp.Dark == 11, "不靠混乱回满");
        var echo = Step(s, ab, Soul, Fire, true);
        Test(echo.B.Echo == 1 && echo.B.Pp.Flame == 9, "复读触发和蓄满删2");
        var reset = Step(s, xy, Fire, Fire, true);
        Test(reset.A.Stage == 0 || reset.B.Hp == 0, "清二级魔攻");
        var locked = s with { BlockSun = true };
        var cold = Step(locked, Initial(s), Fire, Fire, true);
        Test(cold.Sun == 0 && cold.A.Hp > xy.A.Hp && cold.B.Hp == xy.B.Hp, "环境阻止暴晒");
        var low = Initial(s);
        low.A.Hp = 200;
        low.A.Pp = new(1, 1, 1, 2);
        var bone = Step(s, low, Bone, Soul, true);
        Test(bone.A.Hp > 0 && bone.A.Pp == new Stock(2, 2, 2, 1) && bone.B.Pp.Guard == pp[Soul] - 2, "低血斫骨删回");
        var tied = Step(s, Initial(s), Fire, Fire, false);
        Test(xy.A.Hp == tied.B.Hp && xy.B.Hp == tied.A.Hp, "同速交换先后手");
        var p = Initial(s).A; p.Ward = 1;
        Test(Hit(ref p, 516, 258, true, false) == 103 && Hit(ref p, 516, 258, false, false) == 218, "减伤边界");
        double[] mix = new double[4];
        Test(Math.Abs(FourMoveGame.Equilibrium([1, -1, 3, 3, -1, 1, 3, 3, -3, -3, -3, -3, -3, -3, -3, -3], mix)) < 1e-6 &&
            Math.Abs(mix[0] - .5) < 1e-6, "混合策略");
        Test(Math.Abs(Solve(s, 3).Score) < 1e-5, "同速对称");
        var t = new Scenario(a, a with { Kind = 2 });
        Test(Math.Abs(Solve(t, 3).Score + Solve(new(t.B, t.A), 3).Score) < 1e-5, "互换阵营");
        Test(Hit(ref p, 516, 0, true, false) == 0, "零伤害");
        var end = Initial(s);
        end.A.Pp = new(0, 1, 0, 0);
        Value(s, end, 2, mix);
        Test(mix[Fire] == 1, "不能选耗空招");
        end.A.Pp = end.B.Pp = default;
        Test(Solve(s, 2, end).Score == 0, "同时耗空");
        Test(Grid().All(x => x.Hp + x.Attack + x.Resist + x.Speed == 127) &&
            Fine(40, 2).All(x => x.Ev.Attack + x.Ev.Resist + x.Ev.Speed == 64 && x.Ev.Hp == 63 && x.Ev.Speed <= 1), "努力值预算");
        Test(TimidOptions(40, 3).Select(b => b.Speed).Distinct().SequenceEqual([253, 254, 293, 294, 322]) &&
            TimidOptions(40, 1).All(b => b.Ev.Hp + b.Ev.Attack + b.Ev.Resist + b.Ev.Speed == 127), "胆小速度分界");
        var faster = new Scenario(a, new Build(2, new(63, 37, 27, 0), 40));
        var start = InterceptStart(faster, 3, 0, 2, 578, 0, 5);
        var clash = Step(faster, start, Fire, Fire, true);
        var guarded = Step(faster, start, Fire, Soul, true);
        Test(clash.A.Hp > 0 && clash.B.Hp > 0 && clash.B.Stage == 1 && clash.A.Stage == 1, "先清三级后敌浴火重叠一级");
        Test(guarded.B.Stage == 0 && guarded.B.Charged && guarded.B.Hp > clash.B.Hp, "敌13先回满减伤仍被清强");
        start.B.Hp = FireRange(faster, start).Min;
        var finish = Step(faster with { RollA = 0 }, start, Fire, Fire, true);
        Test(finish.B.Hp == 0 && finish.A.Shield == 100, "拦截击倒中断敌11");
        Console.WriteLine("巨魔内战机制与策略对称性检查通过");
    }
}

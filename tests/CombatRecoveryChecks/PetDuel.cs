using MxClient.Core.Combat;
using static AnulaniDuel;

internal static class PetDuel
{
    private static readonly (uint Mine, uint Other)[] anu = [(3452, 2796), (3455, 2797), (3456, 2799)];
    private static readonly (uint Mine, uint Other)[] mirror = [(3452, 3452), (3455, 3455), (3456, 3456)];

    // Isolate formation and base priority. Both pets stay, use active moves and can finish each action.
    private static int[] ScaleTrace(CombatCatalog catalog, int target, (uint Mine, uint Other)[] script)
    {
        ushort states = 0;
        return script.Select(pair =>
        {
            var me = catalog.Skill(pair.Mine)!;
            var them = catalog.Skill(pair.Other)!;
            int bonus = OrpheusMechanics.ScaleBonus(me.Speed, them.Speed);
            states = OrpheusMechanics.AdvanceScales(states, target, true, bonus, false, false);
            return Enumerable.Range(0, 9).Single(n => states == 1 << n);
        }).ToArray();
    }

    internal static void Check(CombatCatalog catalog)
    {
        static void Assert(bool ok, string label)
        {
            if (!ok) throw new InvalidOperationException("对线测试失败 " + label);
        }
        for (int position = 1; position <= 6; position++)
        {
            Assert(ScaleTrace(catalog, position, anu).SequenceEqual(new[] { position, position + 1, Math.Min(8, position + 3) }),
                $"阿努{position}号，首次按原位、差一、同速");
            Assert(ScaleTrace(catalog, position, mirror).SequenceEqual(new[] { position, Math.Min(8, position + 2), Math.Min(8, position + 4) }),
                $"俄尔{position}号，首招同速不重复叠");
        }
        Assert(ScaleTrace(catalog, 6, [(3452,2796), (3455,2796), (3452,2799)]).SequenceEqual([6,6,6]), "错速可以阻止速通");
        Assert(OrpheusMechanics.AdvanceScales(256, 1, true, 0, false, false) == 256, "已有协奏不按原位重起");
        Assert(OrpheusMechanics.AdvanceScales(0, 5, true, 2, true, false) == 128 &&
            OrpheusMechanics.AdvanceScales(0, 6, true, 2, true, false) == 128, "流徵起手分开算技能和血脉");
        Assert(OrpheusMechanics.AdvanceScales(16, 1, true, 0, true, false) == 64 &&
            OrpheusMechanics.AdvanceScales(32, 1, true, 0, true, false) == 64, "流徵四层和五层边界");
        Assert(OrpheusMechanics.AdvanceScales(64, 2, true, null, false, false) == (64 | 128 | 256) &&
            OrpheusMechanics.AdvanceScales(64, 2, true, 1, true, true) == (128 | 256), "未知先手差或流徵未命中保留分支");
        Assert(OrpheusMechanics.AdvanceScales(0, 6, false, 2, false, false) == 0, "未觉醒不按位置起层");
        var duel = new AnulaniDuel(catalog);
        Pet normal = new(Full, duel.Max);
        Pet guarded = normal with { Ward = 4 };
        var open = duel.Play(normal, Tome, normal, Tome);
        Assert(open.Fear && open.Slow.Pp.C == 9 && open.Fast.Pp.C == 9, "裸对典籍快方先控，慢方未施放");
        var books = duel.Play(guarded, Tome, guarded with { Hp = 500 }, Tome);
        Assert(books.Miss && books.Fast.Pp == new Slots(6,10,6,10) && books.Slow.Pp == new Slots(4,8,7,8), "免恐典籍双删，后手落空反删3");
        var low = guarded with { Pp = new(0,0,0,4) };
        var pair = duel.Play(low, Scythe, low, Scythe);
        Assert(pair.Fast.Pp == new Slots(0,0,0,1) && pair.Slow.Pp == new Slots(1,1,1,1), "内战镰刀后手只回其他三槽，空槽可回");
        var mixed = duel.Play(low, Scythe, guarded, Song);
        Assert(!mixed.FastFirst && mixed.Fast.Pp == new Slots(1,1,1,3) && mixed.Slow.Pp.B == 7, "快宠9对慢宠12也能拿后手");
        var cleansed = duel.Play(guarded, Song, low with { Removable = 3 }, Scythe);
        Assert(cleansed.Slow.Pp == new Slots(3,3,3,3) && cleansed.Fast.Pp.B == 9, "净化最多回其他槽2，再叠命中后手1，不定删");
        var blocked = duel.Play(guarded, Tome, low, Scythe);
        Assert(blocked.Miss && blocked.Slow.Pp == new Slots(0,0,0,1) && blocked.Slow.Attack == 1, "镰刀落空不拿后手回补");
        var cleansedMiss = duel.Play(guarded, Tome, low with { Removable = 1 }, Scythe);
        Assert(cleansedMiss.Slow.Pp == new Slots(1,1,1,1), "未命中仍计净化回其他槽");
        var last = duel.Play(guarded, Song, guarded with { Pp = new(1,1,1,1) }, Scythe);
        Assert(last.Slow.Pp == new Slots(2,2,2,0), "最后一点镰刀不能自回");
        var expired = duel.Play(guarded with { Ward = 1 }, Song, guarded, Tome);
        Assert(expired.Fear, "快招交掉最后一层防控后会吃典籍");
        var save = duel.Play(guarded, Tome, normal with { Pp = new(0,1,0,0) }, Song);
        Assert(!save.Fear, "幽冥空槽时续曲首轮免控");
        var ko = duel.Play(guarded, Scythe, low with { Hp = 1 }, Scythe);
        Assert(ko.Slow.Hp == 0 && ko.Fast.Pp.D == 9, "击倒打断后手");
        var sample = duel.Play(new(431, new(0,0,0,4), 1, 2), Scythe, new(652, new(4,9,7,7), 3, 0, 1), Scythe);
        Assert(sample.Fast.Pp == new Slots(0,0,0,1) && sample.Slow.Pp == new Slots(5,10,8,4), "复现内战同点镰刀的逐槽变化");
    }

    internal static void Run(string directory, string[] args)
    {
        var catalog = CombatCatalog.Load(Path.Combine(directory, "data"));
        Check(catalog);
        PoetTrollDuel.Print(catalog);
        Console.WriteLine("食猴鹰困兽续段，假定目标无减免且本轮命中。按首轮清掉的正负项数列临界血线。");
        for (int n = 0; n <= 8; n++)
        {
            var memory = new EagleMemory(Start: 1, Count: n, Boosts: 2);
            int line = memory.Threshold;
            var below = memory.Follow(line - 1, false, true);
            var equal = memory.Follow(line, false, true);
            Console.WriteLine($"清{n}项  {line - 1}血打{below.Damage}回全体{below.RestorePp}PP  {line}血打{equal.Damage}  后两次威力+{memory.Bonus}");
        }
        Console.WriteLine("对线回归通过。以下均为离线条件推演。");
        Console.WriteLine("俄尔对阿努，只看血脉。14对13 → 11对12 → 9对9。双方留场并成功出招，8表示协奏。");
        for (int i = 1; i <= 6; i++)
            Console.WriteLine($"阿努{i}号  {string.Join(" → ", ScaleTrace(catalog, i, anu))}");
        Console.WriteLine("俄尔内战，我2敌5，双方14 → 11 → 9。");
        foreach (int i in new[] { 2, 5 }) Console.WriteLine($"{i}号身上  {string.Join(" → ", ScaleTrace(catalog, i, mirror))}");

        var duel = new AnulaniDuel(catalog);
        Pet open = new(Full, duel.Max);
        Pet safe = open with { Ward = 4 };
        Pet half = new(480, new(3,5,5,5), 4);
        Pet empty = new(480, new(0,0,0,4), 3);
        Console.WriteLine("阿努内战，PP按幽冥/续曲/典籍/镰刀。无天气，双方同面板仅速度不同，威力中值。");
        if (args.Length > 0)
        {
            // CLI input uses skill priorities, not the slot index.
            if (args.Length != 3) throw new ArgumentException("用法见 tests/CombatRecoveryChecks/对线测试.md");
            Pet Parse(string value)
            {
                int[] p = value.Split(',').Select(int.Parse).ToArray();
                if (p.Length != 9 || p[0] is < 1 or > Full || p[1] is < 0 or > 6 || p[2] is < 0 or > 3 ||
                    p[3] is < 0 or > 2 || p[4] is < 0 or > 6 || Enumerable.Range(0,4).Any(i => p[i+5] < 0 || p[i+5] > duel.Max[i]))
                    throw new ArgumentException("参数顺序为血量,防控,续段,物攻,物防,幽冥PP,续曲PP,典籍PP,镰刀PP，数值须在范围内。");
                return new(p[0], new(p[5],p[6],p[7],p[8]), p[1], p[2], p[3], p[4]);
            }
            var fast = Parse(args[0]);
            var slow = Parse(args[1]);
            foreach (var step in args[2].Split(','))
            {
                var pair = step.Split('/').Select(v => Array.IndexOf(Priority, int.Parse(v))).ToArray();
                if (pair.Length != 2 || pair.Min() < 0) throw new ArgumentException("双方技能限13/12/10/9");
                var turn = Print(fast, pair[0], slow, pair[1]);
                if (turn.Fear || turn.Fast.Hp == 0 || turn.Slow.Hp == 0) break;
                fast = turn.Fast;
                slow = turn.Slow;
            }
            return;
        }

        Round Print(Pet fast, int f, Pet slow, int s)
        {
            var turn = duel.Play(fast, f, slow, s);
            Console.WriteLine($"{Priority[f],2} 对 {Priority[s],2}   快 {turn.Fast}   慢 {turn.Slow}" +
                (turn.Fear ? " 恐惧生效" : turn.Miss ? " 后招未命中" : ""));
            return turn;
        }
        foreach (var (name, start) in new[] { ("满血无防",open), ("双方已防",safe), ("残血缺PP",half) })
        {
            Console.WriteLine($"\n{name} 初始各 {start}");
            for (int f = 0; f < 4; f++)
                for (int s = 0; s < 4; s++) Print(start, f, start, s);
        }
        Console.WriteLine("\n纯策略最坏应对，默认3回合，每轮重新选招。击倒 > 控制 > 耗空 > 血差及PP差。并列首招用 / 分隔，括号中举一条最坏应对路线。");
        foreach (var (name, us, them) in new[] { ("满血无防",open,open), ("双方已防",safe,safe),
            ("残血缺PP",half,half), ("我方三槽空",empty,half), ("对方三槽空",half,empty), ("对方无典籍",half,half with { Pp = new(3,5,0,5) }) })
        {
            foreach (bool fast in new[] { true, false })
            {
                string Policy(AnulaniDuel model, int weight, bool path = false, int depth = 3)
                {
                    var lines = model.Compare(fast ? us : them, fast ? them : us, fast, depth, weight).ToArray();
                    var best = lines.Where(l => l.Score == lines.Max(x => x.Score)).ToArray();
                    return string.Join("/", best.Select(l => l.Path.Split('对')[0])) + (path ? $"（{best[0].Path}）" : "");
                }
                Console.WriteLine($"{name} 我{(fast ? "快" : "慢")}  主线 {Policy(duel,15,true)}  " +
                    $"看2/4轮 {Policy(duel,15,depth:2)}、{Policy(duel,15,depth:4)}  " +
                    $"每PP折5/30血 {Policy(duel,5)}、{Policy(duel,30)}  低/高伤 {Policy(new(catalog,0),15)}、{Policy(new(catalog,1),15)}  " +
                    $"典籍计6宠 {Policy(new(catalog,countedPets:6),15)}  镰刀miss不定删 {Policy(new(catalog,scytheDeleteOnMiss:false),15)}");
            }
        }
    }
}

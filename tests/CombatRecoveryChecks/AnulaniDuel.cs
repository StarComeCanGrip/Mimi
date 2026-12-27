using MxClient.Core.Combat;

// Closed 1v1 experiment. No callbacks, replay inputs or live game state.
internal sealed class AnulaniDuel
{
    internal const int Guard = 0, Song = 1, Tome = 2, Scythe = 3;
    internal static readonly int[] Priority = [13, 12, 10, 9];
    internal readonly record struct Slots(int A, int B, int C, int D)
    {
        internal int this[int slot] => slot switch { Guard => A, Song => B, Tome => C, Scythe => D, _ => throw new ArgumentOutOfRangeException() };
        internal Slots Change(int slot, int delta, Slots max)
        {
            int value = Math.Clamp(this[slot] + delta, 0, max[slot]);
            return slot switch { Guard => this with { A = value }, Song => this with { B = value },
                Tome => this with { C = value }, _ => this with { D = value } };
        }
        internal int Total => A + B + C + D;
        public override string ToString() => $"{A}/{B}/{C}/{D}";
    }

    internal record struct Pet(int Hp, Slots Pp, int Ward = 0, int Echo = 0, int Attack = 0, int Defense = 0, int Removable = 0)
    {
        internal bool Immune => Ward > 0 || SongGuard;
        internal bool SongGuard;
        internal bool Boosted => Attack > 0 || Defense > 0;
        public override string ToString() => $"{Hp}血 [{Pp}] 防{Ward} 续{Echo} 攻{Attack} 抗{Defense}";
    }
    internal readonly record struct Round(Pet Fast, Pet Slow, bool FastFirst, bool Miss, bool Fear);
    internal readonly Slots Max;
    internal const int Full = 704;
    private readonly CombatSkill[] moves;
    private readonly int attack, defense, magicDefense;
    private readonly int[] relations;
    private readonly int teamBonus;
    private readonly bool scytheDeleteOnMiss;
    private readonly double roll;

    internal AnulaniDuel(CombatCatalog catalog, double roll = 0.5, int countedPets = 2, bool scytheDeleteOnMiss = true)
    {
        this.roll = roll;
        this.scytheDeleteOnMiss = scytheDeleteOnMiss;
        teamBonus = countedPets * 10;
        var pet = catalog.Spirit(3004)!;
        moves = Enumerable.Range(2796, 4).Select(id => catalog.Skill((uint)id)!).ToArray();
        if (!moves.Select(m => m.Speed).SequenceEqual(Priority)) throw new InvalidDataException("阿努技能先手值变化，请复核模型。");
        Max = new(moves[0].PpMax, moves[1].PpMax, moves[2].PpMax, moves[3].PpMax);
        attack = FixedDamageForecast.Stat(pet.Stats.Atk, 100, 255);
        defense = FixedDamageForecast.Stat(pet.Stats.Def, 100);
        magicDefense = FixedDamageForecast.Stat(pet.Stats.Md, 100);
        relations = moves.Select(m => BattleMatchup.Relation(m.Property, pet, 0, false)).ToArray();
    }

    internal Round Play(Pet fast, int f, Pet slow, int s)
    {
        if (fast.Hp <= 0 || slow.Hp <= 0 || fast.Pp[f] <= 0 || slow.Pp[s] <= 0)
            throw new InvalidOperationException("阵亡或所选技能没有PP");
        bool fastFirst = Priority[f] >= Priority[s];
        var a = fastFirst ? fast : slow;
        var b = fastFirst ? slow : fast;
        int first = fastFirst ? f : s, last = fastFirst ? s : f;
        bool fear = false, miss = false;
        Act(ref a, first, ref b, last, true, false, ref fear);
        if (b.Hp > 0 && !fear)
        {
            // Both choices are locked in before any deletion.
            miss = first == Tome && last is Tome or Scythe;
            Act(ref b, last, ref a, first, false, miss, ref fear);
        }
        return fastFirst ? new(a, b, true, miss, fear) : new(b, a, false, miss, fear);
    }

    private void All(ref Pet p, int delta, int except = -1)
    {
        for (int slot = 0; slot < 4; slot++)
            if (slot != except) p.Pp = p.Pp.Change(slot, delta, Max);
    }

    private static void Heal(ref Pet p, int value) => p.Hp = Math.Min(Full, p.Hp + value);
    private static void Hurt(ref Pet p, int value) => p.Hp = Math.Max(0, p.Hp - value);

    private void Act(ref Pet a, int move, ref Pet b, int other, bool first, bool miss, ref bool fear)
    {
        a.Pp = a.Pp.Change(move, -1, Max);
        a.SongGuard = false;
        if (move == Guard)
        {
            a.Removable = 0;
            a.Hp = Full;
            a.Ward = 6;
        }
        if (move == Song)
        {
            a.SongGuard = a.Pp.A == 0;
            a.Echo = 4;
        }
        if (move == Scythe)
        {
            a.Attack = Math.Min(2, a.Attack + 1);
            if (a.Removable > 0) All(ref a, Math.Min(2, a.Removable), Scythe);
            else if (!miss || scytheDeleteOnMiss) b.Pp = b.Pp.Change(other, -2, Max);
            a.Removable = 0;
        }
        if (miss)
        {
            if (a.Ward > 0)
            {
                int n = (int)Math.Round(2 + .14 * Max[other]);
                b.Pp = b.Pp.Change(other, -n, Max);
                Heal(ref a, 50 * n);
            }
        }
        else if (move is Tome or Scythe)
        {
            if (move == Tome)
            {
                if (b.Immune) All(ref b, -1);
                else fear = true;
                if (a.Defense == 0 && b.Boosted) a.Defense++;
                else if (a.Boosted) a.Attack = a.Defense = b.Attack = b.Defense = 0;
                else All(ref b, -1);
            }
            double power = moves[move].PowerValue + (move == Tome ? teamBonus :
                (first ? .10 : .08) * (defense + magicDefense));
            var hit = BattleDamageCalculator.Power(100, power, attack, defense, a.Attack, b.Defense,
                Math.Pow(2, relations[move]))!.Value;
            int damage = Math.Max(1, (int)(hit.Min + (hit.Max - hit.Min) * roll) - (b.Ward > 0 ? 60 : 0));
            Hurt(ref b, damage);
            if (move == Scythe)
            {
                if (first) Heal(ref a, damage * 3 / 10);
                else
                {
                    All(ref a, 1, Scythe);
                    if (relations[move] < 0) a.Pp = a.Pp.Change(Scythe, 1, Max);
                }
            }
        }
        if (a.Echo > 0 && b.Hp > 0)
        {
            Heal(ref a, Math.Clamp((b.Hp - a.Hp) * 3 / 10, 30, 100));
            Hurt(ref b, Math.Max(0, Math.Min(150, 40 + (Full - b.Hp) * 15 / 100) - (b.Ward > 0 ? 40 : 0)));
            a.Echo--;
        }
        if (b.Hp == 0 && b.Echo > 0) All(ref a, -3);
        if (move != Guard && b.Hp > 0) a.Ward = Math.Max(0, a.Ward - 1);
    }

    // Pure action maximin. Re-evaluate after each resolved pair, never pick our move after seeing theirs.
    internal readonly record struct Line(int Score, string Path);
    internal IEnumerable<Line> Compare(Pet fast, Pet slow, bool asFast, int depth, int ppWeight)
    {
        for (int mine = 0; mine < 4; mine++)
        {
            if ((asFast ? fast : slow).Pp[mine] == 0) continue;
            var worst = new Line(int.MaxValue, "");
            for (int enemy = 0; enemy < 4; enemy++)
            {
                if ((asFast ? slow : fast).Pp[enemy] == 0) continue;
                var r = Play(fast, asFast ? mine : enemy, slow, asFast ? enemy : mine);
                var us = asFast ? r.Fast : r.Slow;
                var them = asFast ? r.Slow : r.Fast;
                int score;
                string tail = "";
                if (us.Hp == 0 || them.Hp == 0) score = us.Hp == 0 ? -10000 - depth : 10000 + depth;
                else if (r.Fear) score = mine == Tome && (enemy != Tome || asFast) ? 5000 : -5000;
                else if (us.Pp.Total == 0 || them.Pp.Total == 0) score = Math.Sign(us.Pp.Total - them.Pp.Total) * 3000;
                else if (depth == 1) score = us.Hp - them.Hp + ppWeight * (us.Pp.Total - them.Pp.Total);
                else
                {
                    var next = Compare(r.Fast, r.Slow, asFast, depth - 1, ppWeight).MaxBy(l => l.Score);
                    score = next.Score;
                    tail = " → " + next.Path;
                }
                if (score < worst.Score) worst = new(score, $"{Priority[mine]}对{Priority[enemy]}" + tail);
            }
            yield return worst;
        }
    }
}

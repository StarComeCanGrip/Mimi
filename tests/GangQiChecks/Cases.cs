using MxClient.Core.Combat;

static partial class Checks
{
    public static int Run()
    {
        Policy();
        Marks();
        Actions();
        Refunds();
        Evidence();
        Revival();
        Replacements();
        LayersAndReset();
        Settlement();
        return failures == 0 ? 0 : 1;
    }

    static void Policy()
    {
        int[] lengths = [-1, 0, 1, 2, 3, 4, 6];
        var turns = lengths.Select(GangQiPolicy.QiYunLength).ToArray();
        Report("policy.duration", turns, turns.SequenceEqual([2, 2, 3, 4, 5, 5, 5]));
        (int Skill, int Attribute)[] pairs = [(2, 2), (2, 19), (3, 21), (5, 20), (19, 2), (0, 0), (2, 3)];
        var matches = pairs.Select(pair => GangQiPolicy.SameElement(pair.Skill, pair.Attribute)).ToArray();
        Report("policy.element", matches, matches.SequenceEqual([true, true, true, true, false, false, false]));
        foreach (ushort talent in new ushort[] { 0, 78, 79 })
        {
            int cap = GangQiPolicy.CapForTalent(talent);
            var matrix = (from remaining in new[] { -1, 0, 1, 6 }
                          from count in new[] { 0, 1, 2, 3 }
                          select new { remaining, count, allowed = GangQiPolicy.CanApply(remaining, count, cap) }).ToArray();
            Report($"policy.cap.{talent}", new { cap, matrix }, cap == (talent == 79 ? 1 : 2) &&
                matrix.All(row => row.allowed == (row.remaining > 0 && row.count < cap)));
        }
    }

    static void Marks()
    {
        var battle = new Battle(opponent: Pet(1, 79));
        battle.Check("start", 6, 0, battle.Foe.GangA == 6 && battle.Model.MySpirits[1].GangA == 6 &&
            battle.Model.MySpirits[2].GangA == -1 && battle.Lead.GangTip.Contains("#61001"));
        battle.Observe(1, Cast(), Cast(owner: Rival, defender: Mine));
        battle.Check("both.first", 5, 1, battle.Lead.GangB == 1 && battle.Lead.GangCap == 1 &&
            battle.Foe.GangCap == 2 && battle.Foe.GangA == 5 && battle.Lead.GangTip.Contains("当前对手 甲"));
        battle.Observe(2, Cast(Secondary), Cast(owner: Rival, defender: Mine));
        battle.Check("both.second", 4, 2, battle.Foe.GangA == 5 && battle.Lead.GangTip.Contains("满 2 层"));
        battle.Observe(3, Cast());
        battle.Check("cap.two", 4, 2);
        battle.Observe(4, Cast(target: 2));
        battle.Observe(5, Cast(Secondary, target: 2));
        battle.Check("alias.both", 2, 4, battle.Model.RivalSpirits[1].GangB == 2);
        battle.Observe(6, Cast(target: 3));
        battle.Observe(7, Cast(target: 3));
        battle.Observe(8, Cast(target: 4));
        battle.Check("pool.empty", 0, 6, battle.Model.RivalSpirits[3].GangB == 0);
        battle.Observe(9, With(Cast(type: 5, target: 2), Hp(slot: 2)));
        battle.Check("pool.refilled", 2, 4, battle.Model.RivalSpirits[1].GangB == 0);
        battle.Observe(10, Cast(target: 4));
        battle.Check("pool.reused", 1, 5);

        battle = new Battle(level: 0);
        battle.Observe(1, Cast());
        battle.Check("unawakened", -1, 0, battle.Lead.GangTip == "");
        battle = new Battle();
        battle.Observe(1, Cast(Other));
        battle.Check("different.first", 6, 0, battle.Lead.GangTip.Contains("累计 1/2"));
        battle.Observe(2, Cast());
        battle.Check("different.interleaved", 5, 1, battle.Lead.GangTip.Contains("累计 1/2"));
        battle.Observe(3, Cast(Other));
        battle.Check("different.second", 4, 2, battle.Lead.GangTip.Contains("累计 0/2"));
        battle = new Battle(opponent: Pet(1, id: 62000));
        battle.Observe(1, Cast());
        battle.Check("unknown.species.first", 6, 0);
        battle.Observe(2, Cast(Secondary));
        battle.Check("unknown.species.second", 5, 1);
    }

    static void Actions()
    {
        var battle = new Battle();
        battle.Rules.ObserveGangQiRound(Round(1, Cast()), null);
        battle.Rules.RefreshGang(null);
        battle.Check("no.catalog", 6, 0);
        (string Name, AttackResInfo Action)[] ignored =
        [
            ("unknown", Cast(64000)), ("status", Cast(Status)), ("zero", Cast(0)),
            ("same.side", Cast(defender: Mine)), ("wrong.defender", Cast(defender: 303)),
            ("wrong.owner", Cast(owner: 303)), ("missing.slot", Cast(target: 6)),
            ("no.talent", Cast(source: 3)), ("trigger.only", Cast(type: 5))
        ];
        foreach (var entry in ignored)
        {
            battle = new Battle();
            battle.Observe(1, entry.Action);
            battle.Check("ignore." + entry.Name, 6, 0);
        }
        foreach (byte type in new byte[] { 1, 2, 3, 4, 5 })
        {
            battle = new Battle();
            battle.Observe(1, Cast(Status, type), Cast());
            battle.Check($"priority.{type}", type == 5 ? 5 : 6, type == 5 ? 1 : 0);
        }
        battle = new Battle(opponent: Pet(1, 78));
        battle.Observe(1, Cast(), Cast());
        battle.Observe(1, Cast(), Cast(owner: Rival, defender: Mine));
        battle.Check("split.same.round", 5, 1, battle.Foe.GangA == 5 && battle.Lead.GangB == 1);
        battle.Observe(4, Cast(QiYun));
        battle.Check("gap.qiyun", 4, 2);
        battle.Observe(3, With(Cast(type: 5), Hp()));
        battle.Check("stale.ko", 4, 2);
    }

    static void Refunds()
    {
        (string Name, AttackResInfo Action, bool Return)[] cases =
        [
            ("direct", With(Cast(), Hp()), true), ("trigger", With(Cast(type: 5), Hp()), true),
            ("zero.hits", With(Cast(type: 5), Hp(hits: 0)), true),
            ("pp.hit", With(Cast(type: 5), Hp(pp: true)), true),
            ("pp.only", With(Cast(type: 5), Hp(hits: 0, pp: true)), false),
            ("zero.delta", With(Cast(type: 5), Hp(0)), false),
            ("survived", With(Cast(type: 5), Hp(-99, 1)), false),
            ("wrong.slot", With(Cast(type: 5), Hp(slot: 2)), false),
            ("wrong.side", With(Cast(type: 5), Hp(owner: Mine)), false),
            ("wrong.type", With(Cast(type: 3), Hp()), false),
            ("no.skill", With(Cast(0, 5), Hp()), false),
            ("no.talent", With(Cast(type: 5, source: 3), Hp()), false),
            ("revived", With(Cast(type: 5), Hp(), Hp(30, 30)), false),
            ("revived.then.ko", With(Cast(type: 5), Hp(), Hp(30, 30), Hp(-30)), true)
        ];
        foreach (var entry in cases)
        {
            var battle = new Battle(79);
            battle.Observe(1, Cast());
            battle.Observe(2, entry.Action);
            battle.Check("refund." + entry.Name, entry.Return ? 6 : 5, entry.Return ? 0 : 1,
                battle.Foe.Hp == 100 && battle.Foe.GangCap == (entry.Return ? 2 : 1));
        }
        var shared = new Battle();
        shared.Observe(1, Cast());
        shared.Observe(2, Cast());
        shared.Observe(3, With(Cast(type: 5, source: 2), Hp()));
        shared.Check("refund.to.finisher", 4, 0, shared.Model.MySpirits[1].GangA == 8);
        shared.Observe(4, With(Cast(), Hp()));
        shared.Check("refund.new.mark", 4, 0);
        shared.Observe(5, Cast());
        shared.Foe.Hp = 0;
        shared.Observe(6, With(Cast(type: 5), Hp()));
        shared.Check("refund.already.dead", 3, 1);
    }

    static void Evidence()
    {
        static BuffAffect Buff(byte hits, ushort left) => new()
        {
            Id = Rival, Index = 1, HpVar = new HpVar(hits, left == 0 ? (short)-100 : (short)20, left)
        };
        static AttackAffect All(int length, ushort first, bool enabled = true)
        {
            var effect = Hp(0, 100, slot: 2);
            effect.HasAllHp = enabled;
            effect.AllSpiritsHp.AddRange(Enumerable.Repeat((ushort)100, length));
            effect.AllSpiritsHp[0] = first;
            return effect;
        }
        var linked = Buff(0, 100);
        linked.Other = Buff(1, 0);
        (string Name, object Evidence, bool Alive)[] cases =
        [
            ("buff.ko", Buff(1, 0), false), ("buff.no.hit", Buff(0, 0), true), ("buff.other", linked, false),
            ("attack.ko", With(Cast(type: 5), Hp()), false),
            ("attack.pp", With(Cast(type: 5), Hp(hits: 0, pp: true)), true),
            ("attack.no.hit", With(Cast(type: 5), Hp(hits: 0)), false),
            ("all.six", With(Cast(type: 5), All(6, 0)), false),
            ("all.five", With(Cast(type: 5), All(5, 0)), true),
            ("all.disabled", With(Cast(type: 5), All(6, 0, false)), true),
            ("all.restored", With(Cast(type: 5), Hp(), All(6, 50)), true)
        ];
        foreach (var entry in cases)
        {
            var battle = new Battle();
            battle.Observe(1, entry.Evidence, Cast());
            battle.Check("evidence." + entry.Name, entry.Alive ? 5 : 6, entry.Alive ? 1 : 0, battle.Foe.Hp == 100);
        }
        foreach (bool dedup in new[] { false, true })
        {
            var battle = new Battle();
            battle.Model.DedupDeath = dedup;
            battle.Observe(1, With(Cast(type: 5), Hp(), Hp(-5, 95)), Cast());
            battle.Check($"evidence.dedup.{dedup}", dedup ? 6 : 5, dedup ? 0 : 1);
        }
        var dead = new Battle();
        dead.Foe.Hp = 0;
        dead.Observe(1, Cast());
        dead.Check("evidence.dead", 6, 0);
        dead.Observe(2, Buff(0, 20), Cast());
        dead.Check("evidence.buff.revive", 5, 1, dead.Foe.Hp == 0);
    }

    static void Revival()
    {
        static AttackResInfo Revive(ushort left = 30, bool marked = true)
        {
            var heal = Hp(30, left);
            if (marked) heal.BuffVars.Add(new BuffInfo(10, 1, 1));
            return With(Cast(type: 5), Hp(), heal);
        }
        var battle = new Battle(opponent: Pet(1, 91, id: 3219));
        battle.Observe(1, Cast());
        battle.Observe(2, Revive(marked: false));
        battle.Check("revive.no.buff", 5, 1);
        battle.Observe(3, Revive(31));
        battle.Check("revive.wrong.hp", 5, 1);
        battle.Observe(4, Revive());
        battle.Check("revive.first", 6, 0);
        battle.Observe(5, Cast());
        battle.Observe(6, Revive());
        battle.Check("revive.once", 5, 1);
        battle.Rules.Reset();
        battle.Rules.OnBattleStart(Catalog);
        battle.Observe(1, Cast());
        battle.Observe(2, Revive());
        battle.Check("revive.reset", 6, 0);
        battle = new Battle(opponent: Pet(1, 91, 0, 3219));
        battle.Observe(1, Cast());
        battle.Observe(2, Revive());
        battle.Check("revive.unawakened", 5, 1);
    }

    static void Replacements()
    {
        var battle = new Battle();
        battle.Observe(1, Cast());
        battle.Observe(2, Cast(Other));
        battle.Lead.QiYunTurns = 3;
        battle.Switch(Mine, 1, 1);
        battle.Check("replace.same", 5, 1, battle.Lead.QiYunTurns == 3 && battle.Lead.GangTip.Contains("累计 1/2"));
        battle.Switch(Mine, 1, 2);
        battle.Check("replace.source", 5, 1, battle.Lead.QiYunTurns == 0 && battle.Model.MyActiveIndex == 2);
        battle.Switch(Mine, 2, 1);
        battle.Observe(3, Cast(Other));
        battle.Check("replace.source.cleared", 5, 1, battle.Lead.GangTip.Contains("累计 1/2"));
        battle.Switch(Rival, 1, 2);
        battle.Observe(4, Cast(Other, target: 2));
        battle.Check("replace.target.separate", 5, 1, battle.Model.RivalSpirits[1].GangB == 0);
        battle.Switch(Rival, 2, 1);
        battle.Observe(5, Cast(Other));
        battle.Check("replace.target.retained", 4, 2, battle.Foe.GangB == 2);
        foreach (byte type in new byte[] { 1, 2 })
        {
            battle = new Battle();
            battle.Observe(1, Cast(Other));
            battle.Observe(2, type == 1 ? Cast(Status, source: 2) : Cast(2, 2));
            battle.Observe(3, Cast(Other));
            battle.Check($"replace.inferred.{type}", 6, 0, battle.Lead.GangTip.Contains("累计 1/2"));
        }
    }

    static void LayersAndReset()
    {
        var battle = new Battle();
        void Layers(uint number, params object[] events) => battle.Rules.OnRound(Round(number, events), Catalog, null);
        Layers(1, Cast(Layer, 5), With(Cast(Layer, 5), Hp(slot: 2)), Cast(Layer, defender: Mine),
            Cast(Layer, target: 6), Cast(Layer, owner: 303), Cast(Layer, 2));
        battle.Check("layer.ignored", 6, 0, battle.Rules.LayerOf(false, 1) == 0);
        Layers(2, Cast(Layer), Cast(Layer, owner: Rival, defender: Mine));
        battle.Check("layer.both", 6, 0, battle.Rules.LayerOf(false, 1) == 1 && battle.Rules.LayerOf(true, 1) == 1);
        Layers(3, With(Cast(Layer, 5), Hp(0, 0, 0, true)));
        battle.Check("layer.trigger", 6, 0, battle.Rules.LayerOf(false, 1) == 2);
        Layers(4, Cast(Layer), Cast(Layer));
        battle.Switch(Rival, 1, 2);
        battle.Check("layer.cap.bench", 6, 0, battle.Rules.LayerOf(false, 1) == 3 && battle.Rules.LayerOf(false, 2) == 0);
        battle.Observe(5, Cast(target: 2));
        battle.Observe(6, Cast(Other, target: 2));
        battle.Check("reset.before", 5, 1);
        battle.Rules.Reset();
        battle.Rules.RefreshGang(null);
        battle.Check("reset.cleared", -1, 0, battle.Rules.LayerOf(false, 1) == 0 && battle.Rules.LayerOf(true, 1) == 0 &&
            battle.Lead.GangTip == "" && battle.Model.MySpirits[1].GangA == -1);
        battle.Rules.OnBattleStart(Catalog);
        battle.Observe(1, Cast(Other, target: 2));
        battle.Check("reset.restarted", 6, 0, battle.Lead.GangTip.Contains("累计 1/2"));
    }

    static void Settlement()
    {
        foreach (int marks in new[] { 0, 1, 2, 4 })
        {
            var battle = new Battle();
            battle.Lead.SkillIds[0] = QiYun;
            for (uint number = 1; number <= marks; number++)
                battle.Observe(number, Cast(target: number <= 2 ? (byte)1 : (byte)2));
            var result = Round((uint)marks + 1, With(Cast(QiYun), Hp(-10, 90)));
            bool settled = CombatRound.Settle(battle.Model, battle.Rules, new BattleBroadcast(), result, Catalog, null, 1000);
            int total = marks < 2 ? marks + 1 : marks;
            battle.Check($"settle.qiyun.{marks}", 6 - total, total,
                settled && battle.Lead.QiYunTurns == Math.Min(4, 1 + marks) && battle.Foe.Hp == 90);
        }
        var empty = new Battle();
        empty.Lead.SkillIds[0] = QiYun;
        CombatRound.Settle(empty.Model, empty.Rules, new BattleBroadcast(), Round(1, Cast(QiYun)), Catalog, null, 1000);
        empty.Check("settle.qiyun.no.effect", 5, 1, empty.Lead.QiYunTurns == 0);

        var gap = new Battle();
        gap.Lead.SkillIds[0] = QiYun;
        CombatRound.Settle(gap.Model, gap.Rules, new BattleBroadcast(), Round(3, With(Cast(QiYun), Hp(-10, 90))), Catalog, null, 1000);
        gap.Check("settle.qiyun.gap", 5, 1, gap.Lead.QiYunTurns == 0);

        var neutral = new Battle(talent: 0, reserveTalent: 0);
        neutral.Lead.SkillIds[0] = QiYun;
        neutral.Observe(1, Cast());
        neutral.Check("no.reserve.normal", -1, 0);
        var unmarked = Round(2, With(Cast(QiYun), Hp(-10, 90)));
        CombatRound.Settle(neutral.Model, neutral.Rules, new BattleBroadcast(), unmarked, Catalog, null, 1000);
        neutral.Check("no.reserve.qiyun", -1, 0, neutral.Lead.QiYunTurns == 1);

        foreach (var (round, talent, turns) in new (uint, ushort, int)[] { (1, 0, 1), (2, 0, 0), (2, 78, 2) })
        {
            var rival = new Battle(opponent: Pet(1, talent, id: 3172));
            rival.Foe.SkillIds[0] = QiYun;
            if (round == 2) rival.Observe(1, Cast(owner: Rival, defender: Mine));
            var cast = With(Cast(QiYun, owner: Rival, defender: Mine), Hp(-10, 90, owner: Mine));
            CombatRound.Settle(rival.Model, rival.Rules, new BattleBroadcast(), Round(round, cast), Catalog, null, 1000);
            rival.Check($"settle.rival.3172.{round}.{talent}", 6, 0,
                rival.Foe.QiYunTurns == turns && rival.Lead.GangB == (talent == 78 ? 2 : 0));
        }

        var lethal = new Battle();
        lethal.Observe(1, Cast());
        var knockout = Round(2, With(Cast(Layer), Hp()));
        CombatRound.Settle(lethal.Model, lethal.Rules, new BattleBroadcast(), knockout, Catalog, null, 1000);
        lethal.Check("settle.lethal", 6, 0, lethal.Foe.Hp == 0 && lethal.Rules.LayerOf(false, 1) == 1);
    }
}

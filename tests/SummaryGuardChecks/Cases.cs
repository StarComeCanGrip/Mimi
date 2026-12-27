using MxClient.Core.Combat;
using static Battle;

static partial class Checks
{
    public static int Run()
    {
        Evidence();
        Weather();
        Lifetime();
        Continuation();
        Switching();
        Summary();
        Settlement();
        return failures == 0 ? 0 : 1;
    }

    static AttackResInfo WeatherCast(uint skill, byte weather, byte background, params AttackAffect[] effects)
    {
        var action = Cast(skill, effects);
        action.Weather = weather;
        action.SkillBgFlag = background;
        return action;
    }

    static AttackResInfo Opponent(uint skill, params AttackAffect[] effects)
    {
        var action = Cast(skill, effects);
        action.OffenseId = Away;
        action.DefenseId = Home;
        return action;
    }

    static void Single(string name, AttackResInfo action, string? expected, ushort before = 0)
    {
        var battle = new Battle();
        battle.Mine.ImmuneStatus = before;
        battle.Step(1, action);
        Check(name, battle.Mine, expected);
    }

    static void Evidence()
    {
        Single("heal.gained", Cast(2041, Heal()), "防控3回合");
        Single("heal.partial.before", Cast(2041, Heal()), "防控3回合", 7);
        Single("heal.already.full", Cast(2041, Heal()), null, High);
        Single("heal.missing", Cast(2041), null);
        Single("heal.zero.hits", Cast(2041, Effect(10)), null);
        Single("heal.damage", Cast(2041, Effect(-1, 1)), null);
        Single("heal.other", Cast(2041, Heal(Away)), null);
        Single("heal.wrong.slot", Cast(2041, Heal(slot: 2)), null);
        Single("heal.six", Cast(2228, Heal()), "防控6回合");
        Single("unknown.skill", Cast(60001, Heal()), null);
        Single("formula.unconfirmed", Cast(2797, Heal()), null);
        foreach (ushort mask in new ushort[] { 0, 1, 8190, Full, High, 65535 })
        {
            var action = Cast(2041, Heal());
            action.MyImbuff = mask;
            Single($"mask.{mask}", action, mask is Full or High or 65535 ? "防控3回合" : null);
        }
        foreach (byte type in new byte[] { 0, 2, 3, 4, 5 })
        {
            var action = Cast(2041, Heal());
            action.SkillType = type;
            Single($"ignore.type.{type}", action, null);
        }
        var unknown = Cast(2041, Heal(303));
        unknown.OffenseId = 303;
        Single("ignore.owner", unknown, null);
        var bench = Cast(2041, Heal(slot: 2));
        bench.OffenseIndex = 2;
        Single("ignore.bench", bench, null);
        foreach (byte id in new byte[] { 0, 1, 13, 14 })
        {
            var cleansed = Effect();
            cleansed.BuffVars.Add(new BuffInfo(id, 2, 1));
            Single($"cleanse.{id}", Cast(2103, cleansed), id is 1 or 13 ? "防控5回合" : null);
        }
        var all = Heal();
        all.HasAllHp = true;
        all.AllSpiritsHp.AddRange([85, 75, 0, 0, 0, 0]);
        Single("all.hp", Cast(3746, all), "防控3回合");
        Single("all.missing", Cast(3746, Heal()), null);
        Single("all.no.gain", Cast(3746, all), null, Full);
        foreach (var (skill, expected) in new (ushort, string?)[]
                 { (2041, "防控3回合"), (2103, "防控5回合"), (2228, "防控6回合"), (3044, "防控6回合"), (2797, null) })
        {
            foreach (bool match in new[] { false, true })
            {
                var battle = new Battle();
                battle.Mine.ImmuneStatus = Full;
                battle.Mine.SkillIds[0] = skill;
                battle.Model.NoteSkillSent(skill);
                battle.Model.NoteActionAck(1, 1, match ? (byte)1 : (byte)2, 4);
                battle.Step(1, Cast(skill, Heal()));
                Check($"ack.{skill}.{match}", battle.Mine, match ? expected : null);
            }
        }
        var stale = new Battle();
        stale.Mine.FieldStatusKnown = false;
        Tracker.Apply(stale, Packet(1, Cast(2041, Heal())), () =>
        {
            stale.Mine.FieldStatusKnown = true;
            stale.Mine.ImmuneStatus = Full;
        });
        Check("opening.unknown", stale.Mine, null);
        var mismatch = new Battle();
        Tracker.Apply(mismatch, Packet(1, Cast(2041, Heal())), () => mismatch.Mine.ImmuneStatus = 1);
        Check("mask.final.partial", mismatch.Mine, null);
        var partial = Cast(2041, Heal());
        partial.MyImbuff = 1;
        Tracker.Apply(mismatch, Packet(2, partial), () => mismatch.Mine.ImmuneStatus = Full);
        Check("mask.action.partial", mismatch.Mine, null);
    }

    static void Weather()
    {
        static AttackResInfo Pp() => Cast(2024, Effect(pp: true, owner: Away));
        foreach (int weather in new[] { 0, 1, 17, 21, 100 })
        {
            foreach (uint skill in new uint[] { 2024, 2432, 2479 })
            {
                var battle = new Battle();
                battle.Model.State.WeatherId = weather;
                battle.Model.State.WeatherEndRound = 2;
                var action = skill switch
                {
                    2024 => Pp(),
                    2432 => Cast(2432),
                    _ => WeatherCast(2479, 100, 0, Effect(magic: 1))
                };
                string? expected = (skill, weather) switch
                {
                    (2024, 1 or 17) => "防控2回合",
                    (2432, 1 or 21) => "防控1回合",
                    (2479, 1 or 17) => "防控3回合",
                    _ => null
                };
                Tracker.Apply(battle, Packet(1, action), () =>
                {
                    battle.Mine.ImmuneStatus = Full;
                    battle.Model.State.WeatherId = 0;
                });
                Check($"weather.{skill}.{weather}", battle.Mine, expected);
            }
        }
        var expired = new Battle();
        expired.Model.State.WeatherId = 1;
        expired.Model.State.WeatherEndRound = 1;
        expired.Step(1, Pp());
        Check("weather.end.exclusive", expired.Mine, null);
        var miss = Pp();
        miss.IsMiss = true;
        foreach (var (name, action, expected) in new (string, AttackResInfo, string?)[]
        {
            ("order", Pp(), "防控2回合"), ("miss", miss, null), ("wrong.pp", Cast(2024, Effect(pp: true)), null),
            ("no.boost", WeatherCast(2479, 100, 0), null), ("changed", WeatherCast(2432, 17, 0), null)
        })
        {
            var battle = new Battle();
            var earlier = Opponent(60002);
            earlier.Weather = 1;
            battle.Step(1, earlier, action);
            Check("weather." + name, battle.Mine, expected);
        }
        Single("weather.not.retroactive", WeatherCast(2024, 1, 0, Effect(pp: true, owner: Away)), null);
        Single("weather.22", WeatherCast(2103, 22, 6, Heal()), "防控5回合", Full);
        Single("weather.22.wrong.bg", WeatherCast(2103, 22, 5, Heal()), null, Full);
        Single("weather.19", WeatherCast(3044, 19, 6, Heal()), "防控6回合");
        Single("weather.19.no.heal", WeatherCast(3044, 19, 6), null);
        Single("weather.19.wrong.bg", WeatherCast(3044, 19, 8, Heal()), null);
        Single("weather.1.six", WeatherCast(3962, 1, 6, Heal()), "防控6回合");
        Single("weather.1.eight", WeatherCast(3962, 1, 8, Heal()), "防控8回合");
        Single("weather.1.other", WeatherCast(3962, 1, 7, Heal()), null);
    }

    static Battle Started()
    {
        var battle = new Battle();
        battle.Step(1, Cast(2041, Heal()));
        return battle;
    }

    static void Lifetime()
    {
        var battle = new Battle();
        battle.Step(0, WeatherCast(3044, 19, 6, Heal()));
        Check("round.zero", battle.Mine, null);
        battle = new Battle();
        var mine = Cast(2041, Heal());
        var rival = Opponent(2228, Heal(Away));
        battle.Step(1, mine, rival);
        Check("both.mine", battle.Mine, "防控3回合");
        Check("both.rival", battle.Rival, "防控6回合");
        battle.Step(1, mine, rival);
        Check("duplicate.cast", battle.Mine, "防控3回合");
        battle.Step(2);
        battle.Step(2);
        Check("duplicate.tick", battle.Mine, "防控2回合");
        battle.Step(1);
        Check("stale.empty", battle.Mine, "防控2回合");
        battle.Step(3);
        Check("last.turn", battle.Mine, "防控1回合");
        battle.Step(4);
        Check("expired", battle.Mine, null);
        Check("rival.independent", battle.Rival, "防控3回合");
        battle.Step(6);
        Check("gap", battle.Rival, null);
        battle = new Battle();
        battle.Step(1);
        battle.Step(1, Cast(2041, Heal()));
        Check("duplicate.no.opening", battle.Mine, null);
        battle = new Battle();
        var trigger = WeatherCast(3044, 19, 6, Heal());
        battle.Step(1, trigger, trigger);
        battle.Step(1, trigger);
        battle.Step(2);
        Check("duplicate.same.receipt", battle.Mine, "防控5回合");
        battle.Step(3, trigger);
        Check("refresh", battle.Mine, "防控6回合");
        foreach (string reason in new[] { "death", "unknown", "partial", "lost" })
        {
            battle = Started();
            switch (reason)
            {
                case "death": battle.Mine.Hp = 0; break;
                case "unknown": battle.Mine.FieldStatusKnown = false; break;
                case "partial": battle.Mine.ImmuneStatus = 3; break;
                case "lost": battle.Mine.ImmuneStatus = 0; break;
            }
            Check("hidden." + reason, battle.Mine, null);
            battle.Step(2);
            battle.Mine.Hp = 75;
            battle.Mine.FieldStatusKnown = true;
            battle.Mine.ImmuneStatus = Full;
            Check("invalidated." + reason, battle.Mine, null);
        }
        foreach (ushort mask in new ushort[] { 0, Full })
        {
            battle = new Battle();
            battle.Mine.ImmuneStatus = mask == 0 ? Full : (ushort)0;
            var earlier = Opponent(60002);
            earlier.OtherImbuff = mask;
            battle.Step(1, earlier, Cast(2041, Heal()));
            Check($"opponent.mask.{mask}", battle.Mine, mask == 0 ? "防控3回合" : null);
        }
    }

    static void Continuation()
    {
        static AttackResInfo Follow() => Cast(3915, Effect(physical: 1), Effect(magic: 1), Effect(pp: true));
        Single("thought.no.prior", Follow(), null);
        var battle = new Battle();
        battle.Step(1, Cast(3915, Heal()));
        Check("thought.start", battle.Mine, "防控");
        battle.Step(2, Follow());
        Check("thought.exact", battle.Mine, "防控2回合");
        battle.Step(2, Follow());
        Check("thought.duplicate", battle.Mine, "防控2回合");
        battle.Step(3);
        Check("thought.last", battle.Mine, "防控1回合");
        battle.Step(4);
        Check("thought.expired", battle.Mine, null);
        foreach (string missing in new[] { "physical", "magic", "pp", "miss", "gap" })
        {
            battle = new Battle();
            battle.Step(1, Cast(3915, Heal()));
            var action = Follow();
            switch (missing)
            {
                case "physical": action.AttackAffects.RemoveAt(0); break;
                case "magic": action.AttackAffects.RemoveAt(1); break;
                case "pp": action.AttackAffects.RemoveAt(2); break;
                case "miss": action.IsMiss = true; break;
            }
            battle.Step(missing == "gap" ? 3u : 2u, action);
            Check("thought.reject." + missing, battle.Mine, missing == "gap" ? null : "防控");
        }
        battle = new Battle();
        battle.Step(1, Cast(3915, Heal()));
        battle.Step(2, Cast(3915, Heal()));
        Check("thought.heal.follow", battle.Mine, "防控");
        battle.Step(3, Follow());
        Check("thought.at.boundary", battle.Mine, "防控2回合");
        battle = new Battle();
        battle.Step(1, Cast(3915, Heal()), WeatherCast(3044, 19, 6, Heal()));
        Check("overlap.uncertain", battle.Mine, "防控");
        battle.Step(2, Follow());
        Check("overlap.longest", battle.Mine, "防控5回合");
        battle.Step(3);
        battle.Step(4);
        Check("overlap.remaining", battle.Mine, "防控3回合");
        Single("speed.unknown", Cast(3962, Heal(), Effect(speed: 1)), "防控");
        var missed = Cast(3962, Heal(), Effect(speed: 1));
        missed.IsMiss = true;
        Single("speed.missed", missed, null);
        foreach (byte form in new byte[] { 1, 2, 3 })
        {
            battle = new Battle();
            battle.Mine.Id = 2930;
            var action = Cast(2622, Heal());
            action.SuperformType = form;
            action.MyImdebuff = 1;
            battle.Step(1, action);
            Check($"form.{form}", battle.Mine, form == 2 ? null : "防控");
            battle.Step(2);
            battle.Step(3);
            battle.Step(4);
            Check($"form.expire.{form}", battle.Mine, null);
        }
    }

    static void Switching()
    {
        foreach (uint slot in new uint[] { 0, 1, 2, 6, 7 })
        {
            var battle = Started();
            var action = Cast(slot);
            action.SkillType = 2;
            battle.Step(2, action);
            Check($"switch.action.{slot}", battle.Mine, slot is 2 or 6 ? null : "防控2回合");
        }
        var changed = Started();
        changed.Replace(1, 2);
        changed.Mine.ImmuneStatus = Full;
        changed.Mine.FieldStatusKnown = true;
        Check("switch.out", changed.Mine, null);
        Check("switch.in", changed.Bench, null);
        changed.Replace(2, 1);
        changed.Mine.ImmuneStatus = Full;
        changed.Mine.FieldStatusKnown = true;
        changed.Step(2);
        Check("switch.return", changed.Mine, null);

        var during = new Battle();
        var incoming = Cast(2041, Heal(slot: 2));
        incoming.OffenseIndex = 2;
        Tracker.Apply(during, Packet(1, incoming), () =>
        {
            during.Replace(1, 2);
            during.Bench.FieldStatusKnown = true;
            during.Bench.ImmuneStatus = Full;
        });
        Check("switch.opening.not.inherited", during.Bench, null);
        during.Bench.ImmuneStatus = 0;
        during.Step(2, incoming);
        Check("switch.new.opening", during.Bench, "防控3回合");
        Check("switch.old.unaffected", during.Mine, null);
    }

    static void Summary()
    {
        var battle = Started();
        var pet = battle.Mine;
        var effects = pet.GuardEffects;
        effects[2041] = new GuardState { SkillId = 2041, CountdownUnknown = true, MinimumTurns = 1, MaximumTurns = 5 };
        Check("summary.matching.unknown", pet, "防控3回合");
        effects[101] = new GuardState { SkillId = 101, CountdownUnknown = true, MinimumTurns = 1, MaximumTurns = 5 };
        Check("summary.other.unknown", pet, "防控3回合", "防控");
        effects.Clear();
        effects[101] = new GuardState { SkillId = 101, Turns = 4 };
        Check("summary.known", pet, "防控3回合", "防控4回合");
        effects[101].Permanent = true;
        Check("summary.permanent", pet, "防控3回合", "");
        effects.Clear();
        effects[10] = new GuardState { SkillId = 10, Scope = "NonControl", Turns = 2 };
        effects[11] = new GuardState { SkillId = 11, Scope = "ControlOnly", Turns = 1 };
        Check("summary.receipt.before.partial", pet, "防控3回合");
        pet.ImmuneStatus = 1;
        Check("summary.partial", pet, null, "控制免疫1回合·部分免疫2回合");
        effects[1097] = new GuardState { SkillId = 1097, Turns = 5 };
        Check("summary.1097.filtered", pet, null, "控制免疫1回合·部分免疫2回合");
        pet.ImmuneStatus = High;
        Check("summary.1097.full", pet, "防控3回合", "防控5回合");
        pet.Hp = 0;
        Check("summary.dead", pet, null);
    }

    static void Settlement()
    {
        var battle = new Battle();
        battle.Mine.SkillIds[0] = 2041;
        void Settle(uint round, params AttackResInfo[] actions)
        {
            if (!CombatRound.Settle(battle.Model, battle.Rules, battle.Broadcast, Packet(round, actions), null, null, 1000 + round))
                throw new InvalidOperationException($"Rejected synthetic round {round}");
        }
        Settle(1, Cast(2041, Heal()));
        Check("settle.cast", battle.Mine, "防控3回合");
        Settle(1, Cast(2041, Heal()));
        Check("settle.duplicate", battle.Mine, "防控3回合");
        var follow = Cast(2041, Heal());
        follow.SkillType = 5;
        Settle(2, follow);
        Check("settle.follow", battle.Mine, "防控2回合");
    }
}

using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;
using static Battle;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: GuardRulesChecks <Mimi.dll>");
    return 2;
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = new UTF8Encoding(false);
var assembly = Assembly.LoadFrom(Path.GetFullPath(args[0]));
(string Name, Action<Battle> Run)[] cases =
[
    ("cast-refresh-expire", battle =>
    {
        var mine = battle.Mine;
        battle.Update(10, [battle.Attack(101), battle.Attack(1097, RivalOwner)]);
        battle.Observe("cast", mine, 101, "4", "防控4回合");
        battle.Observe("rival", battle.Rival, 1097, "5", "防控5回合");
        Expect("source", "Inferred", Get(Get(mine, "Guard"), "Source").ToString());
        battle.Update(10, [battle.Attack(101), battle.Attack(185)]);
        Expect("one primary", 1, Effects(mine).Count);
        Expect("no refresh", 0u, Get(Get(mine, "Guard"), "RefreshedAtRound"));
        battle.Update(11);
        battle.Observe("tick", mine, 101, "3");
        battle.Update(11);
        battle.Update(9, [battle.Attack(1097)]);
        battle.Observe("duplicate-and-stale", mine, 101, "3");
        battle.Update(12, [battle.Attack(101)]);
        battle.Observe("refresh", mine, 101, "4");
        Expect("refreshed round", 12u, Get(Get(mine, "Guard"), "RefreshedAtRound"));
        battle.Update(15);
        battle.Observe("last-turn", mine, 101, "1", "防控1回合");
        battle.Observe("rival-expired", battle.Rival, 0, "无", "");
        battle.Update(16);
        battle.Observe("expired", mine, 0, "无", "");
    }),
    ("primary-filter", battle =>
    {
        Set(battle.Rival, "Hp", (ushort)0);
        var echo = battle.Attack(1097);
        Set(echo, "MyImbuff", (ushort)640);
        battle.Update(1, [battle.Attack(101, 999), battle.Attack(101, RivalOwner), battle.Attack(101, index: 2),
            battle.Attack(185, kind: 5), echo]);
        foreach (var pet in new[] { battle.Mine, battle.Bench, battle.Rival })
            battle.Observe("ignored", pet, 0, "无", "");
        battle.Update(2, [battle.Attack(1, kind: 2), battle.Attack(101)]);
        battle.Observe("action-consumed", battle.Mine, 0, "无");
        battle.Update(3, [battle.Attack(3268)]);
        battle.Observe("verified", battle.Mine, 3268, "4");
        Expect("source", "Verified", Get(Get(battle.Mine, "Guard"), "Source").ToString());
    }),
    ("terminal-round", battle =>
    {
        battle.Update(1, [battle.Attack(101)]);
        battle.Update(2, finished: true);
        battle.Observe("end-only", battle.Mine, 101, "4");
        battle.Update(3, [battle.Attack(185, RivalOwner)], finished: true);
        battle.Observe("end-with-attack", battle.Mine, 101, "3");
        battle.Observe("last-cast", battle.Rival, 185, "4");
    }),
    ("interruption-continuation", battle =>
    {
        battle.Update(1, [battle.Attack(101), battle.Attack(101, RivalOwner)]);
        battle.Update(2, interrupted: new HashSet<uint> { MyOwner });
        battle.Observe("paused", battle.Mine, 101, "4");
        battle.Observe("other-owner", battle.Rival, 101, "3");
        battle.Update(2, [battle.Attack(101, kind: 5)]);
        battle.Update(2, [battle.Attack(101, kind: 5)]);
        battle.Observe("late-continuation-once", battle.Mine, 101, "3");
        battle.Update(3);
        battle.Observe("resume", battle.Mine, 101, "2");
    }),
    ("miss-and-replacement", battle =>
    {
        battle.Seed(battle.Mine, 3240, 5);
        battle.Update(1, [battle.Attack(9999, miss: true)]);
        battle.Observe("miss-pauses", battle.Mine, 3240, "5");
        battle.Update(4);
        battle.Observe("single-action-tick", battle.Mine, 3240, "4");
        battle.Update(5, [battle.Attack(3241)]);
        Expect("replaced", false, Effects(battle.Mine).Contains(3240u));
        Expect("replacement trace", true, battle.Trace.Any(line => line.StartsWith("guard-replaced ", StringComparison.Ordinal)));
    }),
    ("opening-only", battle =>
    {
        Set(battle.Mine, "IsOpeningEntry", true);
        battle.Update(1, [battle.Attack(2393), battle.Attack(2393, RivalOwner)]);
        battle.Observe("opening", battle.Mine, 2393, "2");
        battle.Observe("not-opening", battle.Rival, 0, "无");
    }),
    ("uncertain-countdown", battle =>
    {
        battle.Seed(battle.Mine, 101, 0, minimum: 2, maximum: 4);
        battle.Seed(battle.Rival, 185, 0, minimum: 3, maximum: 3);
        battle.Update(1);
        battle.Observe("range", battle.Mine, 101, "未定", "防控");
        Expect("minimum", 1, Get(Get(battle.Mine, "Guard"), "MinimumTurns"));
        Expect("maximum", 3, Get(Get(battle.Mine, "Guard"), "MaximumTurns"));
        battle.Observe("collapsed", battle.Rival, 185, "2", "防控2回合");
        battle.Update(3);
        battle.Observe("possible-last", battle.Mine, 101, "未定", "防控");
        Expect("lower-bound", 0, Get(Get(battle.Mine, "Guard"), "MinimumTurns"));
        battle.Update(4);
        battle.Observe("range-expired", battle.Mine, 0, "无", "");
    }),
    ("single-to-multiple", battle =>
    {
        var legacy = Get(battle.Mine, "Guard");
        Set(legacy, "SkillId", 101u);
        Set(legacy, "Skill", "守护之力");
        Set(legacy, "Turns", 3);
        battle.Update(7, [battle.Attack(1097)]);
        battle.Observe("longest-wins", battle.Mine, 1097, "5", "防控5回合");
        Expect("preserved previous", 2, Get(Effects(battle.Mine)[101u]!, "Turns"));
        battle.Update(9);
        Expect("shorter expired", false, Effects(battle.Mine).Contains(101u));
        battle.Observe("longer-remains", battle.Mine, 1097, "3", "防控3回合");
    }),
    ("missing-computation", battle =>
    {
        battle.Seed(battle.Mine, 3915, 6);
        battle.Seed(battle.Mine, 185, 3);
        battle.Update(1);
        Expect("no computation window", false, Effects(battle.Mine).Contains(3915u));
        battle.Observe("unrelated-remains", battle.Mine, 185, "2", "防控2回合");
    }),
    ("display-priority", battle =>
    {
        battle.Seed(battle.Mine, 3309, 0, permanent: true, scope: "ControlOnly");
        battle.Seed(battle.Mine, 101, 2);
        battle.Seed(battle.Rival, 1097, 4);
        Set(battle.Rival, "FieldStatusKnown", true);
        Set(battle.Rival, "ImmuneStatus", (ushort)1);
        battle.Update(1);
        battle.Observe("full-before-partial", battle.Mine, 101, "1", "防控1回合");
        battle.Mark(battle.Mine, null);
        battle.Observe("partial-evidence", battle.Rival, 1097, "3", "");
        Set(battle.Rival, "ImmuneStatus", (ushort)8191);
        battle.Update(2);
        battle.Observe("full-evidence", battle.Rival, 1097, "2", "防控2回合");
        battle.Observe("control-permanent", battle.Mine, 3309, "永久", "");
        battle.Mark(battle.Mine, "七控免疫");
        battle.Update(99);
        battle.Observe("permanent-no-tick", battle.Mine, 3309, "永久", "");
        battle.Mark(battle.Mine, "七控免疫");
    }),
    ("dawn-transitions", battle =>
    {
        Set(battle.Mine, "Id", 2585u);
        battle.Seed(battle.Mine, 2103, 5);
        battle.Update(1);
        battle.Observe("unresolved", battle.Mine, 2104, "未定", "");
        battle.Mark(battle.Mine, "永久防控状态未定");
        Expect("old-form-removed", false, Effects(battle.Mine).Contains(2103u));
        battle.Update(2, [battle.Attack(2104, form: 1)], observeDawn: true);
        battle.Observe("entered", battle.Mine, 2104, "永久", "");
        battle.Mark(battle.Mine, "防控 永久");
        battle.Update(3, [battle.Attack(2103, form: 2)], observeDawn: true);
        Expect("left-form", false, Effects(battle.Mine).Contains(2104u));
        battle.Observe("finite-after-exit", battle.Mine, 2103, "5", "防控5回合");
        battle.Mark(battle.Mine, null);
    }),
    ("crown-and-reset", battle =>
    {
        Set(battle.Rival, "Id", 2829u);
        battle.Update(20, [battle.Attack(101)]);
        battle.Observe("crown-unknown", battle.Rival, 2509, "未定", "");
        battle.Mark(battle.Rival, "永久防控状态未定");
        battle.Reset();
        battle.Observe("reset-rival", battle.Rival, 0, "无", "");
        battle.Mark(battle.Rival, null);
        battle.Observe("reset-mine", battle.Mine, 0, "无", "");
        battle.Update(1, [battle.Attack(185)]);
        battle.Observe("lower-round-new-battle", battle.Mine, 185, "4");
    }),
    ("switch-bench-return", battle =>
    {
        battle.Seed(battle.Mine, 101, 3);
        battle.Seed(battle.Mine, 1604, 4);
        battle.Seed(battle.Mine, 3383, 3);
        battle.Switch(1, 2);
        Expect("ordinary-cleared", false, Effects(battle.Mine).Contains(101u));
        battle.Update(1, [battle.Attack(185, index: 2)]);
        battle.Update(5);
        battle.Observe("bench-paused", battle.Mine, 1604, "4");
        Expect("second-paused", 3, Get(Effects(battle.Mine)[3383u]!, "Turns"));
        battle.Observe("replacement-expired", battle.Bench, 0, "无");
        battle.Switch(2, 1);
        battle.Update(6);
        battle.Observe("returned", battle.Mine, 1604, "3");
        Expect("second-resumed", 2, Get(Effects(battle.Mine)[3383u]!, "Turns"));
    }),
    ("switch-special", battle =>
    {
        Set(battle.Mine, "Id", 2930u);
        battle.Seed(battle.Mine, 2622, 3);
        battle.Seed(battle.Bench, 3309, 0, permanent: true, scope: "ControlOnly");
        battle.Switch(1, 2);
        battle.Observe("a101-off-field", battle.Mine, 2622, "未定", "");
        battle.Mark(battle.Mine, "暴走免疫计时未定", "a101/guard-timing");
        battle.Switch(2, 1);
        battle.Observe("permanent-on-bench", battle.Bench, 3309, "永久", "");
        battle.Mark(battle.Bench, "七控免疫");
        battle.Update(1, [battle.Attack(2622, kind: 5, form: 2)]);
        battle.Observe("a101-exit", battle.Mine, 0, "无", "");
        battle.Mark(battle.Mine, null, "a101/guard-timing");
    })
];

int failures = 0;
foreach (var scenario in cases)
{
    Console.WriteLine($"[{scenario.Name}]");
    try
    {
        var battle = new Battle(assembly);
        scenario.Run(battle);
        foreach (string line in battle.Trace) Console.WriteLine(line);
    }
    catch (Exception error)
    {
        Console.Error.WriteLine($"FAIL {scenario.Name}: {error.GetBaseException().Message}");
        failures++;
    }
}
Console.WriteLine($"{cases.Length - failures}/{cases.Length} scenarios passed.");
return failures == 0 ? 0 : 1;

sealed class Battle
{
    public const uint MyOwner = 101;
    public const uint RivalOwner = 202;
    private readonly Assembly assembly;
    private readonly object model;
    private readonly object rules;
    public object Mine { get; }
    public object Bench { get; }
    public object Rival { get; }
    public List<string> Trace { get; } = [];

    public Battle(Assembly assembly)
    {
        this.assembly = assembly;
        model = New("CombatModel");
        var state = Get(model, "State");
        Set(state, "MyUin", MyOwner);
        Set(state, "RivalUin", RivalOwner);
        Set(state, "MyActiveIndex", 1);
        Set(state, "RivalActiveIndex", 1);
        Mine = AddPet("MySpirits", 1);
        Bench = AddPet("MySpirits", 2);
        Rival = AddPet("RivalSpirits", 1);
        rules = New("CombatRules", model);
    }

    private Type Find(string name) => assembly.GetType("MxClient.Core.Combat." + name, true)!;
    private object New(string name, params object[] args) => Activator.CreateInstance(Find(name), args)!;
    public static object Get(object target, string name) => target.GetType().GetProperty(name)!.GetValue(target)!;
    public static void Set(object target, string name, object value) => target.GetType().GetProperty(name)!.SetValue(target, value);
    public static IDictionary Effects(object pet) => (IDictionary)Get(pet, "GuardEffects");
    public static void Expect(string name, object? expected, object? actual)
    {
        if (!Equals(expected, actual)) throw new InvalidOperationException($"{name}: expected [{expected}], got [{actual}]");
    }

    private object AddPet(string side, int index)
    {
        var pet = New("SpiritState");
        Set(pet, "Index", index);
        Set(pet, "Id", 100u);
        Set(pet, "Hp", (ushort)100);
        Set(pet, "MaxHp", (ushort)100);
        ((IList)Get(model, side)).Add(pet);
        return pet;
    }

    public object Attack(uint skill, uint owner = MyOwner, byte index = 1, byte kind = 1, bool miss = false, byte form = 0)
    {
        var attack = New("AttackResInfo");
        Set(attack, "OffenseId", owner);
        Set(attack, "OffenseIndex", index);
        Set(attack, "DefenseId", owner == MyOwner ? RivalOwner : MyOwner);
        Set(attack, "DefenseIndex", (byte)1);
        Set(attack, "SkillId", skill);
        Set(attack, "SkillType", kind);
        Set(attack, "SuperformType", form);
        Set(attack, "IsMiss", miss);
        return attack;
    }

    public void Seed(object pet, uint skill, int turns, int minimum = 0, int maximum = 0, bool permanent = false, string scope = "AllAbnormal")
    {
        var guard = New("GuardState");
        Set(guard, "SkillId", skill);
        Set(guard, "Skill", $"synthetic-{skill}");
        Set(guard, "Turns", turns);
        Set(guard, "CountdownUnknown", maximum > 0);
        Set(guard, "MinimumTurns", minimum);
        Set(guard, "MaximumTurns", maximum);
        Set(guard, "Permanent", permanent);
        Set(guard, "Scope", scope);
        Effects(pet).Add(skill, guard);
    }

    public void Update(uint round, object[]? attacks = null, bool finished = false, HashSet<uint>? interrupted = null, bool observeDawn = false)
    {
        var result = New("FightResult");
        Set(result, "Round", round);
        var state = Get(model, "State");
        Set(state, "Round", Math.Max(round, (uint)Get(state, "Round")));
        foreach (var attack in attacks ?? [])
            ((IList)Get(result, "Blocks")).Add(New("FightBlock", (byte)0, Enum.Parse(Find("FightBlockKind"), "Attack"), attack));
        if (finished)
        {
            var info = New("CombatResultInfo");
            Set(info, "Finished", (byte)1);
            Set(result, "CombatResInfo", info);
        }
        Action<string> trace = Trace.Add;
        if (observeDawn)
        {
            var dawn = Get(rules, "DawnGuard");
            dawn.GetType().GetMethod("ObserveRound")!.Invoke(dawn, [result, null, trace]);
        }
        rules.GetType().GetMethod("UpdateGuards")!.Invoke(rules, [result, null, trace, interrupted]);
    }

    public void Reset()
    {
        Set(Get(model, "State"), "Round", 0u);
        rules.GetType().GetMethod("Reset")!.Invoke(rules, null);
    }

    public void Switch(byte previous, byte next)
    {
        var change = New("ReplaceSpirit");
        Set(change, "Id", MyOwner);
        Set(change, "OldIndex", previous);
        Set(change, "NewIndex", next);
        model.GetType().GetMethod("ApplyReplaceSpirit")!.Invoke(model, [change]);
        rules.GetType().GetMethod("OnReplace")!.Invoke(rules, [change]);
        Expect("active index", (int)next, Get(model, "MyActiveIndex"));
    }

    public void Observe(string label, object pet, uint skill, string duration, string? summary = null)
    {
        var guard = Get(pet, "Guard");
        var control = Find("ControlGuard");
        var display = control.GetMethod("DurationLabel")!.Invoke(null, [guard]);
        var active = control.GetMethod("ActiveSummary")!.Invoke(null, [pet]);
        string Describe(object effect) => string.Join(":", new[] { "SkillId", "Skill", "Scope", "Source", "Active", "Turns",
            "Permanent", "CountdownUnknown", "MinimumTurns", "MaximumTurns", "StartedAtRound", "ElapsedTurns",
            "LastSettledRound", "RefreshedAtRound" }.Select(name => Get(effect, name)));
        var effects = Effects(pet).Values.Cast<object>().OrderBy(effect => (uint)Get(effect, "SkillId")).Select(Describe);
        Console.WriteLine($"{label} {display} [{active}] primary={Describe(guard)} effects={string.Join("|", effects)}");
        Expect(label + " skill", skill, Get(guard, "SkillId"));
        Expect(label + " duration", duration, display);
        if (summary != null) Expect(label + " summary", summary, active);
        if (skill == 0) Expect(label + " empty", 0, Effects(pet).Count);
        else Expect(label + " primary matches effect", Describe(Effects(pet)[skill]!), Describe(guard));
    }

    public void Mark(object pet, string? expected, string key = "guard/permanent")
    {
        var mark = ((IDictionary)Get(pet, "TalentDisplayMarks"))[key];
        Expect(key + " present", expected != null, mark != null);
        if (mark == null) return;
        Expect(key, expected, Get(mark, "Summary"));
        Expect(key + " hover", true, Get(mark, "HoverOnly"));
        Console.WriteLine($"{key} {Get(mark, "Key")} {Get(mark, "Summary")} {JsonSerializer.Serialize(Get(mark, "Tip"))}");
    }
}

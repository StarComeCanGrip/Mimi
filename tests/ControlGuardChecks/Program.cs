using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: ControlGuardChecks <Mimi.dll>");
    return 2;
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = new UTF8Encoding(false);
var assembly = Assembly.LoadFrom(Path.GetFullPath(args[0]));
Type Combat(string name) => assembly.GetType("MxClient.Core.Combat." + name, true)!;
object New(string name) => Activator.CreateInstance(Combat(name))!;
static object Get(object target, string name) => target.GetType().GetProperty(name)!.GetValue(target)!;
static void Set(object target, string name, object value) => target.GetType().GetProperty(name)!.SetValue(target, value);
MethodInfo Method(string name) => Combat("ControlGuard").GetMethod(name, BindingFlags.Public | BindingFlags.Static)!;
var results = new List<string>();
void Check(string name, object? expected, object? actual)
{
    if (!Equals(expected, actual))
        throw new InvalidOperationException($"{name}: expected [{expected ?? "null"}], got [{actual ?? "null"}]");
    results.Add($"{name}={actual ?? "null"}");
}

(string Name, Action Run)[] groups =
[
    ("skills", Skills), ("text", Text), ("labels", Labels), ("summary", Summary), ("teams", Teams)
];
int failures = 0;
foreach (var group in groups)
{
    results.Clear();
    try
    {
        group.Run();
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n', results)));
        Console.WriteLine($"{group.Name} checks={results.Count} sha256={Convert.ToHexString(digest)}");
    }
    catch (Exception error)
    {
        Console.Error.WriteLine($"FAIL {group.Name}: {error.GetBaseException().Message}");
        failures++;
    }
}
Console.WriteLine($"{groups.Length - failures}/{groups.Length} groups passed.");
return failures == 0 ? 0 : 1;

void Skills()
{
    var replaces = Method("ReplacesGuard").CreateDelegate<Func<uint, uint, bool>>();
    (uint Current, uint Previous)[] pairs =
    [
        (1838, 1839), (1839, 1838), (2227, 2228), (2228, 2227), (2393, 2394), (2394, 2393),
        (2861, 2859), (3069, 3070), (3070, 3069), (3189, 3188), (3240, 3241), (3241, 3240),
        (3942, 3943), (3943, 3942)
    ];
    uint[] interrupted = [1541, 1604, 1605, 2682, 2710, 2891, 3037, 3044, 3146, 3180, 3183, 3240, 3267, 3383,
        3402, 3489, 3490, 3495, 3497, 3598, 3615, 3673, 3694, 3768, 3790, 3807, 3810, 3811, 3910];
    var special = pairs.SelectMany(pair => new[] { pair.Current, pair.Previous }).Distinct().ToArray();
    uint[] high = [65536, 65537, 0x7ffffffe, 0x7fffffff, 0x80000000, 0x80000001, 0xffff0000, uint.MaxValue - 1, uint.MaxValue];
    var aliases = special.Concat(interrupted).Concat([2393u, 2622u]).SelectMany(id => new[] { 65536u + id, 0x80000000u | id });
    var extra = high.Concat(aliases).Distinct().Order().ToArray();
    var domain = Enumerable.Range(0, 65536).Select(id => (uint)id).Concat(extra).ToArray();
    var anchors = special.SelectMany(id => new[] { id - 1, id, id + 1 }).Concat([0u, 1u, 65534u, 65535u]).Concat(high).Distinct().Order().ToArray();
    var byCurrent = pairs.ToDictionary(pair => pair.Current, pair => pair.Previous);
    var byPrevious = pairs.ToDictionary(pair => pair.Previous, pair => pair.Current);
    foreach (uint anchor in anchors)
    {
        bool hasPrevious = byCurrent.TryGetValue(anchor, out uint previous);
        bool hasCurrent = byPrevious.TryGetValue(anchor, out uint current);
        foreach (uint id in domain)
        {
            if (replaces(anchor, id) != (hasPrevious && previous == id))
                throw new InvalidOperationException($"ReplacesGuard({anchor}, {id}) mismatch");
            if (replaces(id, anchor) != (hasCurrent && current == id))
                throw new InvalidOperationException($"ReplacesGuard({id}, {anchor}) mismatch");
        }
    }
    foreach (var pair in pairs) Check($"replace:{pair.Current}:{pair.Previous}", true, replaces(pair.Current, pair.Previous));
    Console.WriteLine($"skill-ids={domain.Length} replacement-probes={2 * anchors.Length * domain.Length} positive-pairs={pairs.Length}");

    void Membership(string name, uint[] expected)
    {
        var query = Method(name).CreateDelegate<Func<uint, bool>>();
        Check(name, string.Join(',', expected), string.Join(',', domain.Where(query)));
    }
    Membership("PersistsOnBench", [1604, 3383]);
    Membership("KeepsGuardOnLeave", [1604, 2622, 3383]);
    Membership("PausesWhenInterrupted", interrupted);
    Membership("PausesAfterMiss", [3240]);
    var variable = Method("KnownVariableTurns");
    var opening = New("SpiritState");
    Set(opening, "IsOpeningEntry", true);
    foreach (var (label, caster) in new[] { ("absent", (object?)null), ("ordinary", New("SpiritState")), ("opening", opening) })
    {
        var hits = new List<string>();
        foreach (uint id in domain)
        {
            int turns = (int)variable.Invoke(null, [id, caster])!;
            if (turns != 0) hits.Add($"{id}:{turns}");
        }
        Check("variable:" + label, label == "opening" ? "2393:2" : "", string.Join(',', hits));
    }
}

void Text()
{
    var specified = Method("SpecifiedTurns").CreateDelegate<Func<string?, int>>();
    var parse = Method("ParseTurns").CreateDelegate<Func<string?, int, int>>();
    var control = Method("IsControlSkill").CreateDelegate<Func<string?, bool>>();
    (string? Description, int Specified, int Parsed, bool Control)[] cases =
    [
        (null, 0, 77, false), ("", 0, 77, false), ("净化异常3回合", 0, 3, false), ("永久免疫异常", 0, 77, false),
        ("免疫异常0回合", 0, 77, true), ("免疫异常13回合", 0, 77, true), ("免疫异常状态持续12 回合", 12, 12, true),
        ("3回合内，自身免疫所有异常状态", 3, 3, false), ("四回合中、自己不会被控制", 4, 4, false),
        ("免疫控制类异常和负面强化，持续 5 回合", 5, 5, false), ("获得防控十回合", 10, 10, false),
        ("免疫异常并召唤晴天均持续六回合", 6, 6, true), ("免疫异常2回合；获得防控2回合", 2, 2, true),
        ("免疫异常2回合。获得防控3回合", 0, 2, true), ("若成功，免疫异常3回合。获得防控5回合", 5, 3, true),
        ("免疫异常十一回合", 0, 1, true), ("九回合后持续二回合", 0, 2, false), ("0回合，持续3回合", 0, 77, false),
        ("免疫异常 ０３ 回合", 0, 77, true), ("防控3回合", 0, 3, false), ("免疫异常，均持续03回合", 3, 3, true)
    ];
    foreach (var entry in cases)
    {
        string label = entry.Description ?? "null";
        Check("specified:" + label, entry.Specified, specified(entry.Description));
        Check("parse:" + label, entry.Parsed, parse(entry.Description, 77));
        Check("control:" + label, entry.Control, control(entry.Description));
    }
    Check("default fallback", 5, Method("ParseTurns").Invoke(null, [null, Type.Missing]));
    foreach (char numeral in "一二三四五六七八九十")
    {
        int count = "一二三四五六七八九十".IndexOf(numeral) + 1;
        Check("chinese-prefix:" + numeral, count, specified($"{numeral}回合免疫控制"));
        Check("chinese-parse:" + numeral, count, parse($"{numeral}回合", -1));
    }
    foreach (string prefix in new[] { "若", "如果", "则", "几率", "概率", "先手时", "后手时", "成功时", "失败时", "首回合", "次回合",
        "末回合", "后续回合", "短暂", "暂时", "短时间", "对手", "对手可", "对手会", "使对手", "忽视对手" })
        Check("exclude:" + prefix, 0, specified(prefix + "免疫异常4回合"));
    foreach (char separator in "。！；;：:\n")
        Check($"clause:{(int)separator}", 4, specified($"若成功{separator}免疫异常4回合"));
}

void Labels()
{
    var longLabel = Method("ScopeLabel").CreateDelegate<Func<string?, string>>();
    var shortLabel = Method("ShortScopeLabel").CreateDelegate<Func<string?, string>>();
    (string? Scope, string Short, string Full)[] labels =
    [
        ("ControlExceptBindAndDebuff", "六控及负面免疫", "睡眠、冰冻、恐惧、麻醉、迷惑、混乱与负面强化"),
        ("PureShield", "冰冻睡眠及三种掉血异常免疫", "冰冻、睡眠、烧伤、中毒、寄生"),
        ("NonControl", "部分免疫", "烧伤、诅咒、寄生、中毒、剧毒"),
        ("ControlOnly", "控制免疫", "睡眠、冰冻、恐惧、麻醉、迷惑、混乱、束缚"),
        ("AllExceptBurn", "异常免疫（烧伤除外）", "除烧伤外的异常状态"),
        ("AllExceptPoisonParasite", "异常免疫（毒与寄生除外）", "除中毒、剧毒、寄生外的异常状态"),
        ("ControlAndCurse", "控制及诅咒免疫", "七种控制异常与诅咒"),
        ("SleepFreezeFear", "睡眠、冰冻、恐惧免疫", "睡眠、冰冻、恐惧"),
        ("SleepFreezeFearBindAndDebuff", "四控及负面免疫", "睡眠、冰冻、恐惧、束缚与负面强化"),
        ("AllExceptCurse", "异常免疫（诅咒除外）", "除诅咒外的异常状态"),
        ("ControlExceptBind", "控制免疫（束缚除外）", "睡眠、冰冻、恐惧、麻醉、迷惑、混乱"),
        ("ConfusionAndCurse", "混乱诅咒免疫", "混乱、诅咒"),
        ("ControlExceptConfusion", "控制免疫（混乱除外）", "睡眠、冰冻、恐惧、麻醉、迷惑、束缚"),
        ("AllAbnormal", "防控", "所有异常状态"), ("controlOnly", "防控", "所有异常状态"), (null, "防控", "所有异常状态")
    ];
    foreach (var label in labels)
    {
        Check("short:" + label.Scope, label.Short, shortLabel(label.Scope));
        Check("full:" + label.Scope, label.Full, longLabel(label.Scope));
    }
    var expiring = Method("ExpiringSoon").CreateDelegate<Func<int, bool, bool>>();
    var warning = Method("ExpiringText").CreateDelegate<Func<bool, string>>();
    var describe = Method("Describe").CreateDelegate<Func<int, int, string>>();
    foreach (bool first in new[] { false, true })
    foreach (int turns in new[] { -1, 0, 1, 2, int.MaxValue })
        Check($"expiring:{first}:{turns}", turns == 1 && first, expiring(turns, first));
    Check("mine", "⚠ 我方防控即将消失（剩 1 回合，先手出手后消失）", warning(true));
    Check("rival", "⚠ 对方防控即将消失（剩 1 回合，先手出手后消失）", warning(false));
    Check("no-rival", "防控：对方无（可控）· 我方 3", describe(3, -1));
    Check("zero", "防控：对方无（可控）· 我方 0", describe(0, 0));
    Check("both", "防控：对方 4 回合（免疫中）· 我方 2", describe(2, 4));
    var duration = Method("DurationLabel");
    var guard = New("GuardState");
    Check("null guard", "无", duration.Invoke(null, [null]));
    Check("empty", "无", duration.Invoke(null, [guard]));
    Set(guard, "Turns", 6);
    Check("finite", "6", duration.Invoke(null, [guard]));
    Set(guard, "CountdownUnknown", true);
    Check("uncertain", "未定", duration.Invoke(null, [guard]));
    Set(guard, "Permanent", true);
    Check("permanent wins", "永久", duration.Invoke(null, [guard]));
}

void Summary()
{
    var summary = Method("ActiveSummary");
    var pet = New("SpiritState");
    var effects = (IDictionary)Get(pet, "GuardEffects");
    void Verify(string label, string expected) => Check(label, expected, summary.Invoke(null, [pet]));
    object Add(uint skill, int turns, string scope = "AllAbnormal", int minimum = 0, int maximum = 0)
    {
        var guard = New("GuardState");
        Set(guard, "SkillId", skill);
        Set(guard, "Scope", scope);
        Set(guard, "Turns", turns);
        Set(guard, "CountdownUnknown", minimum > 0 || maximum > 0);
        Set(guard, "MinimumTurns", minimum);
        Set(guard, "MaximumTurns", maximum);
        effects.Add(skill, guard);
        return guard;
    }

    Verify("empty", "");
    var primary = Get(pet, "Guard");
    Set(primary, "Turns", 5);
    Verify("primary-only", "防控5回合");
    Set(primary, "Turns", 0);
    Add(1, 3, "NonControl");
    Add(2, 1, "ControlOnly");
    var longest = Add(3, 4, "ControlOnly");
    Add(4, 0);
    Verify("group-order-and-max", "控制免疫4回合·部分免疫3回合");
    Set(longest, "Permanent", true);
    Verify("hide-permanent-group", "部分免疫3回合");
    var full = Add(1097, 2);
    Verify("prefer-full", "防控2回合");
    Set(pet, "ImmuneStatus", (ushort)1);
    Verify("unknown-field", "防控2回合");
    Set(pet, "FieldStatusKnown", true);
    Verify("partial-mask", "部分免疫3回合");
    foreach (ushort mask in new ushort[] { 0, 8191, 32768, 65535 })
    {
        Set(pet, "ImmuneStatus", mask);
        Verify($"mask:{mask}", "防控2回合");
    }
    Set(full, "Permanent", true);
    Verify("permanent-full", "");
    effects.Clear();
    var range = Add(2429, 0, minimum: 1, maximum: 4);
    Verify("range", "防控");
    Set(pet, "Id", 2806u);
    Verify("cycle-min-positive", "防控·轮回");
    Set(range, "MinimumTurns", 0);
    Verify("cycle-uncertain", "防控");
    Set(range, "MinimumTurns", 4);
    Verify("cycle-exact", "防控4回合·轮回");
    Set(range, "MaximumTurns", 0);
    Verify("no-upper-bound", "防控·轮回");
    Set(range, "CountdownUnknown", false);
    Set(range, "Turns", 2);
    Verify("cycle-finite", "防控2回合·轮回");
    Set(pet, "MaxHp", (ushort)100);
    Set(pet, "Hp", (ushort)0);
    Verify("dead", "");
}

void Teams()
{
    var folder = Path.Combine(AppContext.BaseDirectory, "Synthetic");
    foreach (string file in new[] { "spirits.json", "spirit_skills.json", "items.json", "weathers.json" })
        if (!File.Exists(Path.Combine(folder, file))) throw new FileNotFoundException(file);
    var catalog = Combat("CombatCatalog").GetMethod("Load")!.Invoke(null, [folder])!;
    Check("synthetic-only", 11, Get(catalog, "SpiritCount"));
    var resolve = Combat("GuardConditionalRules").GetMethod("ResolveTeamDuration")!;
    var model = New("CombatModel");
    var state = Get(model, "State");
    Set(state, "MyUin", 101u);
    Set(state, "RivalUin", 202u);
    var mine = (IList)Get(state, "MySpirits");
    var rival = (IList)Get(state, "RivalSpirits");
    void Fill(IList team, params uint[] species)
    {
        team.Clear();
        foreach (uint id in species)
        {
            var pet = New("SpiritState");
            Set(pet, "Id", id);
            Set(pet, "Index", team.Count + 1);
            team.Add(pet);
        }
    }
    void Both(string label, int? first, int? second, uint owner = 101, int slot = 1)
    {
        Check(label + ":3121", first, resolve.Invoke(null, [3121u, model, catalog, owner, slot]));
        Check(label + ":3303", second, resolve.Invoke(null, [3303u, model, catalog, owner, slot]));
    }

    Fill(mine, 4);
    Both("not-started", null, null);
    Set(state, "StartedAt", new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
    Both("caster-excluded-vs-included", 4, 6);
    Both("no-owner", null, null, 0);
    Both("unknown-owner", null, null, 303);
    Both("empty-rival", null, null, 202);
    Both("absent-slot", null, null, slot: 2);
    Check("null-model", null, resolve.Invoke(null, [3121u, null, catalog, 101u, 1]));
    Check("null-catalog", null, resolve.Invoke(null, [3303u, model, null, 101u, 1]));
    foreach (uint skill in new uint[] { 0, 3120, 3122, 3302, 3304, 0x80000c31, uint.MaxValue })
        Check($"unsupported:{skill}", null, resolve.Invoke(null, [skill, model, catalog, 101u, 1]));
    Fill(rival, 1, 3, 4);
    Both("rival", 5, 7, 202);
    Both("rival-last-caster", 4, 7, 202, 3);
    Fill(mine, 1, 6, 7);
    Both("duplicate-feature-once", 5, 6);
    Fill(mine, 1, 2, 3, 4);
    Both("mixed", 6, 7);
    Set(mine[1]!, "MaxHp", (ushort)100);
    Set(mine[1]!, "Hp", (ushort)0);
    Both("fainted-member-counts", 6, 7);
    Fill(mine, 4, 5, 4, 5, 4, 5);
    Both("caps", 7, 8, slot: 6);
    Both("invalid-slot-low", null, null, slot: 0);
    Both("invalid-slot-high", null, null, slot: 7);
    Set(mine[5]!, "Index", 1);
    Both("duplicate-index", null, null);
    Set(mine[5]!, "Index", 7);
    Both("gap", null, null);
    Fill(mine, 1, 2, 3, 4, 5, 6, 7);
    Both("too-many", null, null);
    Fill(mine, 1, 0);
    Both("zero-id", null, null);
    foreach (uint invalid in new uint[] { 8, 9, 10, 11, 999 })
    {
        Fill(mine, 1, invalid);
        Both($"bad-member:{invalid}", null, null);
        Both($"bad-caster:{invalid}", 4, null, slot: 2);
    }
    Both("isolated-rival", 5, 7, 202);
}

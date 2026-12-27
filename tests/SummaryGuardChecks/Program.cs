using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using MxClient.Core.Combat;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: SummaryGuardChecks <Mimi.dll>");
    return 2;
}

try
{
    CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
    Console.OutputEncoding = new UTF8Encoding(false);
    AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
    return Checks.Run();
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

static class Tracker
{
    static readonly Type Target = typeof(CombatModel).Assembly.GetType(
        "MxClient.Core.Combat.Recovered.SummaryGuardTracker", throwOnError: true)!;
    static readonly MethodInfo Capture = Resolve("CaptureOpening", "MEog1D3gbJU", typeof(BattleState), typeof(uint));
    static readonly MethodInfo Describe = Resolve("Describe", "lC7g1JfLv8W", typeof(SpiritState));
    static readonly MethodInfo Observe = Resolve("Observe", "Y3Cg1dqHkBu", typeof(FightResult),
        typeof(CombatModel), typeof(CombatRules), typeof(BattleBroadcast), Capture.ReturnType);

    static MethodInfo Resolve(string current, string legacy, params Type[] signature)
    {
        const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        return Target.GetMethod(current, flags, signature) ?? Target.GetMethod(legacy, flags, signature)
            ?? throw new MissingMethodException(Target.FullName, current);
    }

    public static string? Read(SpiritState pet) => (string?)Describe.Invoke(null, [pet]);

    public static void Apply(Battle battle, FightResult result, Action settle)
    {
        var opening = Capture.Invoke(null, [battle.Model.State, result.Round]);
        settle();
        battle.Model.State.Round = Math.Max(battle.Model.Round, result.Round);
        Observe.Invoke(null, [result, battle.Model, battle.Rules, battle.Broadcast, opening]);
    }
}

sealed class Battle
{
    public const uint Home = 101, Away = 202;
    public const ushort Full = 8191, High = 0x8000;
    public CombatModel Model { get; } = new();
    public CombatRules Rules { get; }
    public BattleBroadcast Broadcast { get; } = new();
    public SpiritState Mine => Model.MySpirits[0];
    public SpiritState Rival => Model.RivalSpirits[0];
    public SpiritState Bench => Model.MySpirits[1];

    public Battle()
    {
        static SpiritState Pet(int slot) => new()
        {
            Index = slot, Id = (uint)(61000 + slot), Hp = 75, MaxHp = 100, FieldStatusKnown = true
        };
        Model.State.MyUin = Home;
        Model.State.RivalUin = Away;
        Model.State.MyActiveIndex = Model.State.RivalActiveIndex = 1;
        Model.MySpirits.AddRange([Pet(1), Pet(2)]);
        Model.RivalSpirits.Add(Pet(1));
        Rules = new CombatRules(Model);
        Rules.OnBattleStart();
    }

    public static AttackResInfo Cast(uint skill, params AttackAffect[] effects)
    {
        var action = new AttackResInfo
        {
            OffenseId = Home, OffenseIndex = 1, DefenseId = Away, DefenseIndex = 1,
            SkillId = skill, SkillType = 1, MyImbuff = Full
        };
        action.AttackAffects.AddRange(effects);
        return action;
    }

    public static AttackAffect Effect(short heal = 0, byte hits = 0, bool pp = false,
        short physical = 0, short magic = 0, short speed = 0, uint owner = Home, byte slot = 1) => new()
    {
        Id = owner, Index = slot, IsPp = pp, HpVar = new HpVar(hits, heal, (ushort)(75 + heal)),
        ProVars = new SpiritProps(physical, 0, magic, 0, speed, 0, 0, 0)
    };

    public static AttackAffect Heal(uint owner = Home, byte slot = 1) => Effect(10, 1, owner: owner, slot: slot);

    public static FightResult Packet(uint round, params AttackResInfo[] actions)
    {
        var packet = new FightResult { Round = round };
        foreach (var action in actions) packet.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, action));
        return packet;
    }

    public void Step(uint round, params AttackResInfo[] actions)
    {
        Tracker.Apply(this, Packet(round, actions), () =>
        {
            foreach (var action in actions)
            {
                if (action.OffenseId != Home && action.OffenseId != Away) continue;
                var caster = Model.State.ActiveOf(action.OffenseId == Home);
                if (caster?.Index == action.OffenseIndex) caster.ImmuneStatus = action.MyImbuff;
            }
        });
    }

    public void Replace(byte from, byte to)
    {
        var change = new ReplaceSpirit { Id = Home, OldIndex = from, NewIndex = to };
        Model.ApplyReplaceSpirit(change);
        Rules.OnReplace(change);
    }
}

static partial class Checks
{
    static readonly JsonSerializerOptions Json = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    static int failures;

    static void Check(string name, SpiritState pet, string? expected, string? summary = null)
    {
        string? describe = Tracker.Read(pet);
        string active = ControlGuard.ActiveSummary(pet);
        Console.Write(JsonSerializer.Serialize(new { name, describe, active }, Json) + "\n");
        summary ??= expected ?? "";
        if (describe == expected && active == summary) return;
        Console.Error.WriteLine($"FAIL {name}: Describe={describe ?? "null"}, ActiveSummary='{active}', expected {expected ?? "null"} / '{summary}'");
        failures++;
    }
}

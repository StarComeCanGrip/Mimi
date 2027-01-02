using System.Collections;
using System.Reflection;
using System.Runtime.Loader;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: FrostDragonChecks <Mimi.dll>");
    return 2;
}

var dll = Path.GetFullPath(args[0]);
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    var dependency = Path.Combine(Path.GetDirectoryName(dll)!, name.Name + ".dll");
    return File.Exists(dependency) ? context.LoadFromAssemblyPath(dependency) : null;
};
var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(dll);
var cases = new (string Name, Action<Battle> Run)[]
{
    ("opening six and fresh battle", battle =>
    {
        battle.Start();
        battle.Expect("FrostPact", 0);
        battle.Expect("FrostDragonEntryTier", 6);
        battle.Play(1, Battle.Jade);
        battle.Play(2, Battle.Jade);
        battle.Start();
        battle.Expect("FrostPact", 0);
        battle.Expect("FrostDragonIceFrost", false);
    }),
    ("benched dragon gains pact from an ice power skill", battle =>
    {
        battle.Start(active: 2);
        battle.Expect("FrostPact", 0);
        battle.Play(1, 379, attacker: 2);
        battle.Expect("FrostPact", 0);
        battle.Play(2, 376, attacker: 2);
        battle.Expect("FrostPact", 2);
        battle.Switch(2, 1);
        battle.Expect("FrostDragonEntryTier", 2);
        battle.Expect("FrostPact", 0);
    }),
    ("repeated jade grants ice frost then adds pact", battle =>
    {
        battle.Start();
        battle.Play(1, Battle.Jade);
        battle.Expect("FrostDragonIceFrost", true);
        battle.Expect("FrostPact", 0);
        battle.Expect("FrostDragonRecordedPower", 65);
        battle.Play(2, Battle.Jade);
        battle.Expect("FrostPact", 1);
        battle.Play(3, Battle.Jade);
        battle.Expect("FrostPact", 2);
    }),
    ("low HP jade and mountain cycle clamps pact and refunds jade PP", battle =>
    {
        battle.Start(hp: 200);
        battle.SetPact(6);
        battle.Play(1, Battle.Jade);
        battle.Expect("FrostPact", 8);
        battle.Play(2, Battle.Jade);
        battle.Expect("FrostPact", 11);
        battle.Play(3, Battle.Mountain);
        battle.Expect("FrostPact", 12);
        battle.ExpectPp(0, 6);
        battle.Play(4, Battle.Jade);
        battle.Expect("FrostPact", 15);
        battle.Play(5, Battle.Mountain);
        battle.Expect("FrostPact", 12);
        battle.ExpectPp(0, 7);
    }),
    ("re-entry spends pact and ice frost refunds half", battle =>
    {
        battle.Start();
        battle.Switch(1, 2);
        battle.Switch(2, 1);
        battle.Expect("FrostDragonEntryTier", 0);
        battle.Expect("FrostPact", 0);
        battle.Start();
        battle.Play(1, Battle.Jade);
        battle.Play(2, Battle.Jade);
        battle.SetPact(10);
        battle.Switch(1, 2);
        battle.Switch(2, 1);
        battle.Expect("FrostDragonEntryTier", 10);
        battle.Expect("FrostPact", 5);
        battle.Expect("FrostDragonIceFrost", false);
        battle.Expect("FrostDragonRecordedPower", 0);
        battle.Switch(1, 2);
        battle.Switch(2, 1);
        battle.Expect("FrostPact", 0);
    }),
    ("duplicate reports do not repeat resource effects", battle =>
    {
        battle.Start();
        battle.Play(1, Battle.Jade, copies: 2, replay: true);
        battle.Expect("FrostPact", 0);
        battle.ExpectPp(1, 6);
        battle.Play(2, Battle.Jade, copies: 2, replay: true);
        battle.Expect("FrostPact", 1);
        battle.ExpectPp(1, 7);
    })
};

int failures = 0;
foreach (var test in cases)
{
    try
    {
        test.Run(new Battle(assembly, Path.Combine(Path.GetDirectoryName(dll)!, "data")));
        Console.WriteLine($"PASS {test.Name}");
    }
    catch (Exception error)
    {
        failures++;
        Console.Error.WriteLine($"FAIL {test.Name} - {error.GetBaseException()}");
    }
}
return failures == 0 ? 0 : 1;

sealed class Battle(Assembly assembly, string dataDirectory)
{
    public const ushort Jade = 3998;
    public const ushort Mountain = 4000;
    private const uint Mine = 101;
    private const uint Rival = 202;
    private object? model;
    private object? catalog;
    private object Dragon => ((IList)Get(model!, "MySpirits"))[0]!;

    public void Start(int active = 1, ushort hp = 500)
    {
        catalog ??= Type("CombatCatalog").GetMethod("Load")!.Invoke(null, [dataDirectory]);
        model = Make("CombatModel");
        var own = Make("ObjCombatInfo", ("Id", Mine), ("CIndex", active));
        var enemy = Make("ObjCombatInfo", ("Id", Rival), ("CIndex", 1));
        Add(own, "Spirits", Pet(1, 3447, hp, Jade, Mountain, 3997, 3999));
        Add(own, "Spirits", Pet(2, 94, 500, 376, 379));
        Add(own, "Spirits", Pet(3, 95, 500, 376));
        Add(own, "Spirits", Pet(4, 96, 500, 376));
        Add(own, "Spirits", Pet(5, 97, 0, 376));
        Add(enemy, "Spirits", Pet(1, 110, 500, 376));
        Call(model, "ApplyStart", Make("StartResponse", ("MyInfo", own), ("RivalInfo", enemy)));
    }

    private object Pet(int index, uint species, ushort hp, params ushort[] skills)
    {
        var pet = Make("SpiritInfo", ("Index", index), ("Id", species), ("CurHp", hp), ("MaxHp", (ushort)500));
        foreach (var skill in skills)
            Add(pet, "Skills", Activator.CreateInstance(Type("SpiritSkillInfo"), skill, (byte)5, (byte)0)!);
        return pet;
    }

    public void Play(uint round, uint skill, byte attacker = 1, int copies = 1, bool replay = false)
    {
        var result = Make("FightResult", ("Round", round));
        var kind = Enum.Parse(Type("FightBlockKind"), "Attack");
        for (int copy = 0; copy < copies; copy++)
        {
            var attack = Make("AttackResInfo", ("OffenseId", Mine), ("OffenseIndex", attacker),
                ("DefenseId", Rival), ("DefenseIndex", (byte)1), ("SkillType", (byte)1), ("SkillId", skill));
            Add(result, "Blocks", Activator.CreateInstance(Type("FightBlock"), (byte)0, kind, attack)!);
        }
        Call(model!, "ApplyRound", result, catalog);
        if (replay)
            Call(model!, "ApplyRound", result, catalog);
    }

    public void Switch(byte from, byte to)
    {
        Call(model!, "ApplyReplaceSpirit", Make("ReplaceSpirit", ("Id", Mine), ("OldIndex", from), ("NewIndex", to)));
        Check("MyActiveIndex", (int)to, Get(model!, "MyActiveIndex"));
    }

    public void Expect(string property, object expected) => Check(property, expected, Get(Dragon, property));
    public void SetPact(int count) => Dragon.GetType().GetProperty("FrostPact")!.SetValue(Dragon,count);

    public void ExpectPp(int slot, byte expected)
    {
        var method = Dragon.GetType().GetMethod("DisplayPpAt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!;
        Check($"PP slot {slot + 1}", expected, method.Invoke(Dragon, [slot]));
    }

    private static void Check(string name, object expected, object? actual)
    {
        if (!Equals(expected, actual))
            throw new InvalidOperationException($"{name}: expected {expected}, got {actual ?? "null"}");
    }

    private Type Type(string name) => assembly.GetType("MxClient.Core.Combat." + name, throwOnError: true)!;

    private object Make(string type, params (string Name, object Value)[] properties)
    {
        var instance = Activator.CreateInstance(Type(type))!;
        foreach (var (name, value) in properties)
            instance.GetType().GetProperty(name)!.SetValue(instance, value);
        return instance;
    }

    private static object Get(object target, string name) => target.GetType().GetProperty(name)!.GetValue(target)!;
    private static void Add(object target, string name, object value) => ((IList)Get(target, name)).Add(value);
    private static void Call(object target, string name, params object?[] arguments) =>
        target.GetType().GetMethod(name)!.Invoke(target, arguments);
}

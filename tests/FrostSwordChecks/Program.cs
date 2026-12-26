using System.Collections;
using System.Reflection;
using System.Runtime.Loader;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: FrostSwordChecks <Mimi.dll>");
    return 2;
}

var path = Path.GetFullPath(args[0]);
var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
Console.WriteLine(path);

const uint Dawn = 4002, Drain = 4003, Thorn = 4004, Power = 4005;
var cases = new (string Name, Action<Battle, bool> Run)[]
{
    ("entry power +1 and only once", (battle, mine) =>
    {
        battle.Round(1, battle.Attack(mine, Power));
        battle.Round(1, battle.Attack(mine, Power));
        battle.Round(2, battle.Attack(mine, Power));
        battle.Marks(!mine, 1, 0);
        battle.Marks(mine, 0, 0);
    }),
    ("entry change +1 and only once", (battle, mine) =>
    {
        battle.Round(1, battle.Attack(mine, Dawn));
        battle.Marks(mine, 0, 1);
        battle.Round(2, battle.Attack(mine, Drain));
        battle.Marks(mine, 0, 1);
        battle.Marks(!mine, 0, 0);
    }),
    ("entry counts positive stages for power", (battle, mine) =>
    {
        battle.Boost(!mine);
        battle.Round(1, battle.Attack(mine, Power));
        battle.Marks(!mine, 4, 0);
    }),
    ("entry counts positive stages for change", (battle, mine) =>
    {
        battle.Boost(!mine);
        battle.Round(1, battle.Attack(mine, Dawn));
        battle.Marks(mine, 0, 4);
    }),
    ("full team transfers from each living bench pet", (battle, mine) =>
    {
        battle.Seed(!mine, 1, 1);
        battle.Bench(!mine, 2, 2, alive: true);
        battle.Bench(!mine, 3, 2, alive: true);
        battle.Bench(!mine, 4, 1, alive: false);
        battle.Round(1, battle.Attack(mine, Power));
        battle.Marks(!mine, 3, 0);
        battle.Marks(!mine, 1, 0, 2);
        battle.Marks(!mine, 1, 0, 3);
        battle.Marks(!mine, 1, 0, 4);
    }),
    ("extended 12-speed second segment gives no layers, third grants intent once", (battle, mine) =>
    {
        battle.Round(1, battle.Attack(mine, Thorn), battle.Attack(!mine, Dawn));
        battle.Marks(mine, 0, 0);
        battle.Marks(!mine, 1, 0);
        battle.Round(2, battle.Attack(mine, Thorn));
        battle.Round(2, battle.Attack(mine, Thorn));
        battle.Marks(mine, 0, 0);
        battle.Marks(!mine, 1, 0);
        battle.Round(3, battle.Attack(mine, Thorn));
        battle.Marks(mine, 0, 1);
        battle.Round(3, battle.Attack(mine, Thorn));
        battle.Marks(mine, 0, 1);
        battle.Marks(!mine, 1, 0);
    }),
    ("extended 12-speed third segment grants qi once when intent leads", (battle, mine) =>
    {
        battle.Round(1, battle.Attack(mine, Dawn));
        battle.Round(2, battle.Attack(mine, Thorn), battle.Attack(!mine, Dawn));
        battle.Round(3, battle.Attack(mine, Thorn));
        battle.Marks(mine, 0, 1);
        battle.Marks(!mine, 0, 0);
        battle.Round(4, battle.Attack(mine, Thorn));
        battle.Marks(!mine, 1, 0);
        battle.Round(4, battle.Attack(mine, Thorn));
        battle.Marks(!mine, 1, 0);
        battle.Marks(mine, 0, 1);
    }),
    ("unextended 12-speed has no third-segment reward", (battle, mine) =>
    {
        battle.Round(1, battle.Attack(mine, Thorn), battle.Attack(!mine, Power));
        battle.Round(2, battle.Attack(mine, Thorn));
        battle.Round(3, battle.Attack(mine, Thorn));
        battle.Marks(mine, 0, 0);
        battle.Marks(!mine, 1, 0);
    }),
    ("11-speed moves fallen bench qi up to six", (battle, mine) =>
    {
        battle.Seed(!mine, 1, 4);
        battle.Bench(!mine, 2, 1, alive: true);
        battle.Bench(!mine, 3, 3, alive: false);
        battle.Round(1, battle.Attack(mine, Drain));
        battle.Marks(mine, 0, 1);
        battle.Marks(!mine, 6, 0);
        battle.Marks(!mine, 1, 0, 2);
        battle.Marks(!mine, 1, 0, 3);
    }),
    ("15-speed converts intent after damage and observed recoil", (battle, mine) =>
    {
        battle.Seed(mine, 1, 2, intent: 2);
        var counter = battle.Attack(!mine, Power);
        battle.Hit(counter, mine, -30, 170);
        battle.Hit(counter, !mine, -100, 100);
        battle.Round(1, battle.Attack(mine, Dawn), counter);
        battle.Marks(mine, 2, 2);
        battle.Marks(!mine, 1, 0);
    }),
    ("15-speed converts qi after damage and observed healing", (battle, mine) =>
    {
        battle.Round(1, battle.Attack(mine, Power));
        battle.Seed(!mine, 1, 2);
        var counter = battle.Attack(!mine, Power);
        battle.Hit(counter, mine, -100, 100);
        battle.Hit(counter, mine, 100, 200);
        battle.Round(2, battle.Attack(mine, Dawn), counter);
        battle.Marks(mine, 0, 1);
        battle.Marks(!mine, 1, 0);
    })
};

int failures = 0;
foreach (var scenario in cases)
{
    foreach (bool mine in new[] { true, false })
    {
        string label = $"{scenario.Name} [{(mine ? "mine" : "rival")}]";
        try
        {
            scenario.Run(new Battle(assembly, mine), mine);
            Console.WriteLine($"PASS {label}");
        }
        catch (Exception error)
        {
            failures++;
            Console.Error.WriteLine($"FAIL {label}: {error.GetBaseException().Message}");
        }
    }
}

Console.WriteLine($"{cases.Length * 2 - failures}/{cases.Length * 2} passed");
return failures == 0 ? 0 : 1;

sealed class Battle
{
    private readonly Assembly assembly;
    private readonly object model;
    private readonly Dictionary<(bool Mine, int Index), object> pets = new();

    public Battle(Assembly assembly, bool frostMine)
    {
        this.assembly = assembly;
        model = Create("CombatModel");
        var state = Get(model, "State");
        Set(state, "MyUin", Owner(true));
        Set(state, "RivalUin", Owner(false));
        Set(state, "MyActiveIndex", 1);
        Set(state, "RivalActiveIndex", 1);
        AddPet(true, 1, frostMine ? 3448u : 100u, 200);
        AddPet(false, 1, frostMine ? 100u : 3448u, 200);
    }

    private void AddPet(bool mine, int index, uint species, ushort hp)
    {
        var pet = Create("SpiritState");
        Set(pet, "Index", index);
        Set(pet, "Id", species);
        Set(pet, "MaxHp", (ushort)200);
        Set(pet, "Hp", hp);
        ((IList)Get(model, mine ? "MySpirits" : "RivalSpirits")).Add(pet);
        pets.Add((mine, index), pet);
    }

    public void Bench(bool mine, int index, int qi, bool alive)
    {
        AddPet(mine, index, 100, (ushort)(alive ? 200 : 0));
        Seed(mine, index, qi);
    }

    public void Seed(bool mine, int index, int qi, int intent = 0)
    {
        var pet = pets[(mine, index)];
        Set(pet, "FrostSwordQi", qi);
        Set(pet, "FrostSwordIntent", intent);
    }

    public void Boost(bool mine)
    {
        var stages = (int[])Get(pets[(mine, 1)], "Stages");
        stages[0] = 2;
        stages[1] = 1;
        stages[2] = -3;
    }

    public void Marks(bool mine, int qi, int intent, int index = 1)
    {
        var pet = pets[(mine, index)];
        var actual = ((int)Get(pet, "FrostSwordQi"), (int)Get(pet, "FrostSwordIntent"));
        if (actual != (qi, intent))
            throw new InvalidOperationException($"{(mine ? "mine" : "rival")} pet {index} qi/intent expected ({qi}, {intent}), got {actual}");
    }

    public object Attack(bool mine, uint skill)
    {
        var attack = Create("AttackResInfo");
        Set(attack, "OffenseId", Owner(mine));
        Set(attack, "OffenseIndex", (byte)1);
        Set(attack, "DefenseId", Owner(!mine));
        Set(attack, "DefenseIndex", (byte)1);
        Set(attack, "SkillType", (byte)1);
        Set(attack, "SkillId", skill);
        return attack;
    }

    public void Hit(object attack, bool mine, short delta, ushort remaining)
    {
        var effect = Create("AttackAffect");
        Set(effect, "Id", Owner(mine));
        Set(effect, "Index", (byte)1);
        Set(effect, "HpVar", Create("HpVar", (byte)1, delta, remaining));
        ((IList)Get(attack, "AttackAffects")).Add(effect);
    }

    public void Round(uint round, params object[] attacks)
    {
        var result = Create("FightResult");
        Set(result, "Round", round);
        var blocks = (IList)Get(result, "Blocks");
        var kind = Enum.Parse(Find("FightBlockKind"), "Attack");
        foreach (var attack in attacks)
            blocks.Add(Create("FightBlock", (byte)0, kind, attack));
        model.GetType().GetMethod("ApplyRound")!.Invoke(model, [result, null]);
    }

    private static uint Owner(bool mine) => mine ? 101u : 202u;
    private Type Find(string name) => assembly.GetType("MxClient.Core.Combat." + name, throwOnError: true)!;
    private object Create(string name, params object[] values) => Activator.CreateInstance(Find(name), values)!;
    private static object Get(object target, string name) => target.GetType().GetProperty(name)!.GetValue(target)!;
    private static void Set(object target, string name, object value) => target.GetType().GetProperty(name)!.SetValue(target, value);
}

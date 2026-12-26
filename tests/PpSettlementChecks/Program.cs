using System.Collections;
using System.Reflection;
using System.Runtime.Loader;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: PpSettlementChecks <Mimi.dll>");
    return 2;
}

string path = Path.GetFullPath(args[0]);
Assembly assembly;
try
{
    assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
    Console.WriteLine(path);
}
catch (Exception error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}

var cases = new (string Name, Action<Settlement> Run)[]
{
    ("later PP report covers the used slot", battle =>
    {
        battle.Send(Settlement.SecondSkill);
        var attack = battle.Attack(true, Settlement.SecondSkill);
        var later = battle.Attack(false);
        battle.Report(later, true, 8, 5);
        battle.Reconcile(attack, battle.Result(attack, later));
        battle.Expect(battle.Mine, 1, 10, 9);
    }),
    ("partial PP report leaves the used slot to inference", battle =>
    {
        battle.Send(Settlement.SecondSkill);
        var attack = battle.Attack(true, Settlement.SecondSkill);
        var later = battle.Attack(false);
        battle.Report(later, true, 8);
        battle.Reconcile(attack, battle.Result(attack, later));
        battle.Expect(battle.Mine, 0, 10, 10);
        battle.Expect(battle.Mine, 1, null, 9);
    }),
    ("report for another side or pet does not suppress inference", battle =>
    {
        battle.Send(Settlement.FirstSkill);
        var attack = battle.Attack(true);
        var later = battle.Attack(false);
        battle.Report(later, false, 8);
        battle.ReportAt(later, true, 2, [8]);
        battle.Reconcile(attack, battle.Result(attack, later));
        battle.Expect(battle.Mine, 0, null, 9);
    }),
    ("matching ACK confirms PP and suppresses repeated settlement", battle =>
    {
        battle.Send(Settlement.SecondSkill);
        battle.Expect(battle.Mine, 1, 10, 9);
        battle.ExpectAck(true, 1, 1, 2, 6);
        battle.Send(Settlement.SecondSkill);
        battle.Expect(battle.Mine, 1, 6, 6);
        var attack = battle.Attack(true, Settlement.SecondSkill);
        var result = battle.Result(attack);
        battle.Reconcile(attack, result);
        battle.Reconcile(attack, result);
        battle.Expect(battle.Mine, 1, 6, 6);
        battle.Expect(battle.Mine, 0, 10, 10);
    }),
    ("ACK for another slot leaves the preview in place", battle =>
    {
        battle.Send(Settlement.FirstSkill);
        battle.ExpectAck(true, 1, 1, 2, 6);
        battle.ExpectAck(false, 2, 1, 1, 0);
        battle.ExpectAck(false, 1, 1, 0, 0);
        battle.ExpectAck(false, 1, 1, 5, 0);
        battle.ExpectAck(false, 1, 2, 1, 0);
        battle.Expect(battle.Mine, 0, 10, 9);
        var attack = battle.Attack(true);
        battle.Reconcile(attack, battle.Result(attack));
        battle.Expect(battle.Mine, 0, null, 9);
        battle.Expect(battle.Mine, 1, 6, 6);
    }),
    ("send preview replaces the prior slot and ignores playback", battle =>
    {
        battle.Send(Settlement.FirstSkill);
        battle.Send(Settlement.FirstSkill);
        battle.Send(Settlement.SecondSkill, playback: true);
        battle.Send(0);
        battle.Send(65536);
        battle.Send(Settlement.SecondSkill, index: 2);
        battle.Expect(battle.Mine, 0, 10, 9);
        battle.Expect(battle.Mine, 1, 10, 10);
        battle.Send(Settlement.SecondSkill);
        battle.Expect(battle.Mine, 0, 10, 10);
        battle.Expect(battle.Mine, 1, 10, 9);
    }),
    ("unknown and zero PP stay distinct on both sides", battle =>
    {
        foreach (bool mine in new[] { true, false })
        {
            var pet = mine ? battle.Mine : battle.Rival;
            battle.SetKnown(pet, 0, 0);
            if (mine) battle.Send(Settlement.ThirdSkill);
            var empty = battle.Attack(mine);
            var unknown = battle.Attack(mine, Settlement.ThirdSkill);
            var result = battle.Result(empty, unknown);
            battle.Reconcile(empty, result);
            battle.Reconcile(unknown, result);
            battle.Expect(pet, 0, 0, 0);
            battle.Expect(pet, 2, null, null);
        }
    }),
    ("own repeated reconciliation retains one preview estimate", battle =>
    {
        battle.Send(Settlement.FirstSkill);
        var attack = battle.Attack(true);
        var result = battle.Result(attack);
        battle.Reconcile(attack, result);
        battle.Expect(battle.Mine, 0, null, 9);
        battle.Reconcile(attack, result);
        battle.Expect(battle.Mine, 0, null, 9);
    }),
    ("frost thorn first segment consumes preview and estimates three extra PP once", battle =>
    {
        battle.Send(Settlement.FirstSkill);
        battle.StartFrost(battle.Rival, Settlement.Round);
        var attack = battle.Attack(true);
        var result = battle.Result(attack, battle.Attack(false, 4004));
        battle.Reconcile(attack, result);
        battle.Expect(battle.Mine, 0, null, 6);
        battle.Reconcile(attack, result);
        battle.Expect(battle.Mine, 0, null, 6);
    }),
    ("frost thorn continuation only retains the normal own preview", battle =>
    {
        battle.Send(Settlement.FirstSkill);
        battle.StartFrost(battle.Rival, Settlement.Round - 1);
        var attack = battle.Attack(true);
        battle.Reconcile(attack, battle.Result(attack, battle.Attack(false, 4004)));
        battle.Expect(battle.Mine, 0, null, 9);
    }),
    ("frost thorn first segment adds three to rival normal cost", battle =>
    {
        battle.StartFrost(battle.Mine, Settlement.Round);
        var attack = battle.Attack(false);
        var result = battle.Result(battle.Attack(true, 4004), attack);
        battle.Reconcile(attack, result, first: false);
        battle.Expect(battle.Rival, 0, null, 6);
        battle.Reconcile(attack, result, first: false);
        battle.Expect(battle.Rival, 0, null, 6);
    }),
    ("rival normal and extra costs update confirmed PP", battle =>
    {
        var normal = battle.Attack(false);
        battle.Reconcile(normal, battle.Result(normal));
        battle.Expect(battle.Rival, 0, 9, 9);
        var extra = battle.Attack(false, Settlement.SecondSkill);
        Settlement.Set(battle.Rival, "ExtraPp", true);
        Settlement.Set(extra, "MyUsePp", (byte)1);
        battle.Reconcile(extra, battle.Result(extra), rivalHadExtraCost: true);
        battle.Expect(battle.Rival, 1, 8, 8);
    }),
    ("ApplyRound charges rival ordinary PP once per round", battle =>
    {
        battle.Expect(battle.Rival, 0, 10, 10);
        battle.ApplyRound(Settlement.Round, battle.Attack(false), battle.Attack(false));
        battle.Expect(battle.Rival, 0, 9, 9);
        battle.ApplyRound(Settlement.Round, battle.Attack(false));
        battle.Expect(battle.Rival, 0, 9, 9);
        battle.ApplyRound(Settlement.Round + 1, battle.Attack(false));
        battle.Expect(battle.Rival, 0, 8, 8);
    }),
    ("rival reconciliation without cost context skips ordinary fallback", battle =>
    {
        var attack = battle.Attack(false);
        battle.Reconcile(attack, battle.Result(attack), rivalHadExtraCost: null);
        battle.Expect(battle.Rival, 0, 10, 10);
    }),
    ("ApplyRound rival non-skill actions consume the round's PP settlement opportunity", battle =>
    {
        foreach (byte skillType in new byte[] { 2, 3, 4 })
        {
            var action = battle.Attack(false, 1);
            Settlement.Set(action, "SkillType", skillType);
            battle.ApplyRound(Settlement.Round + skillType - 2, action, battle.Attack(false));
            battle.Expect(battle.Rival, 0, 10, 10);
        }
    }),
    ("ApplyRound ignores an unknown offense side for PP settlement", battle =>
    {
        var unknown = battle.Attack(false, Settlement.SecondSkill);
        Settlement.Set(unknown, "OffenseId", 303u);
        battle.ApplyRound(Settlement.Round, unknown, battle.Attack(false));
        battle.Expect(battle.Rival, 0, 9, 9);
        battle.Expect(battle.Rival, 1, 10, 10);
    }),
    ("ApplyRound invalid skill types leave rival PP settlement available", battle =>
    {
        var belowRange = battle.Attack(false, Settlement.SecondSkill);
        Settlement.Set(belowRange, "SkillType", (byte)0);
        var aboveRange = battle.Attack(false, Settlement.SecondSkill);
        Settlement.Set(aboveRange, "SkillType", (byte)5);
        battle.ApplyRound(Settlement.Round, belowRange, aboveRange, battle.Attack(false));
        battle.Expect(battle.Rival, 0, 9, 9);
        battle.Expect(battle.Rival, 1, 10, 10);
    })
};

int failures = 0;
foreach (var scenario in cases)
{
    try
    {
        scenario.Run(new Settlement(assembly));
        Console.WriteLine($"PASS {scenario.Name}");
    }
    catch (Exception error)
    {
        failures++;
        Console.Error.WriteLine($"FAIL {scenario.Name}: {error.GetBaseException().Message}");
    }
}

Console.WriteLine($"{cases.Length - failures}/{cases.Length} passed; {failures} failed");
return failures == 0 ? 0 : 1;

sealed class Settlement
{
    public const uint Round = 11;
    public const ushort FirstSkill = 1001;
    public const ushort SecondSkill = 1002;
    public const ushort ThirdSkill = 1003;
    private const uint MyUin = 101;
    private const uint RivalUin = 202;
    private const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private readonly Assembly assembly;
    private readonly object model;

    public object Mine { get; }
    public object Rival { get; }

    public Settlement(Assembly assembly)
    {
        this.assembly = assembly;
        model = Create("CombatModel");
        var state = Get(model, "State");
        Set(state, "MyUin", MyUin);
        Set(state, "RivalUin", RivalUin);
        Set(state, "Round", Round - 1);
        Set(state, "MyActiveIndex", 1);
        Set(state, "RivalActiveIndex", 1);
        Mine = AddPet("MySpirits");
        Rival = AddPet("RivalSpirits");
    }

    private object AddPet(string side)
    {
        var pet = Create("SpiritState");
        Set(pet, "Index", 1);
        Set(pet, "Id", 100u);
        Set(pet, "Hp", (ushort)100);
        Set(pet, "MaxHp", (ushort)100);
        var skills = (ushort[])Get(pet, "SkillIds");
        skills[0] = FirstSkill;
        skills[1] = SecondSkill;
        skills[2] = ThirdSkill;
        skills[3] = 4004;
        SetKnown(pet, 0, 10);
        SetKnown(pet, 1, 10);
        ((IList)Get(model, side)).Add(pet);
        return pet;
    }

    public object Attack(bool mine, uint skill = FirstSkill)
    {
        var attack = Create("AttackResInfo");
        Set(attack, "OffenseId", mine ? MyUin : RivalUin);
        Set(attack, "OffenseIndex", (byte)1);
        Set(attack, "DefenseId", mine ? RivalUin : MyUin);
        Set(attack, "DefenseIndex", (byte)1);
        Set(attack, "SkillType", (byte)1);
        Set(attack, "SkillId", skill);
        return attack;
    }

    public void Report(object attack, bool mine, params byte[] values) => ReportAt(attack, mine, 1, values);

    public void ReportAt(object attack, bool mine, byte index, byte[] values)
    {
        var effect = Create("AttackAffect");
        Set(effect, "Id", mine ? MyUin : RivalUin);
        Set(effect, "Index", index);
        Set(effect, "IsPp", true);
        Set(effect, "PpVar", values);
        ((IList)Get(attack, "AttackAffects")).Add(effect);
    }

    public object Result(params object[] attacks)
    {
        Set(Get(model, "State"), "Round", Round);
        return CreateResult(Round, attacks);
    }

    public void ApplyRound(uint round, params object[] attacks) =>
        Call(model, "ApplyRound", CreateResult(round, attacks), null);

    private object CreateResult(uint round, object[] attacks)
    {
        var result = Create("FightResult");
        Set(result, "Round", round);
        var blocks = (IList)Get(result, "Blocks");
        var kind = Enum.Parse(Find("FightBlockKind"), "Attack");
        foreach (var attack in attacks)
            blocks.Add(Activator.CreateInstance(Find("FightBlock"), (byte)0, kind, attack));
        return result;
    }

    public void Send(uint skill, byte index = 0, bool playback = false) =>
        Call(model, "NoteSkillSent", skill, index, playback);

    public void ExpectAck(bool expected, byte type, byte index, byte slot, byte pp)
    {
        var actual = (bool)Call(model, "NoteActionAck", type, index, slot, pp)!;
        if (actual != expected)
            throw new InvalidOperationException($"ACK type {type}, pet {index}, slot {slot}: expected {expected}, got {actual}");
    }

    public void Reconcile(object attack, object result, bool first = true, bool? rivalHadExtraCost = false) =>
        Call(model, "ReconcileSkillPp", attack, result, first, rivalHadExtraCost);

    public void StartFrost(object pet, uint round) => Set(pet, "FrostSwordComboStart", round);

    public void SetKnown(object pet, int slot, byte pp) => Call(pet, "SetKnownPp", slot, pp);

    public void Expect(object pet, int slot, byte? known, byte? display)
    {
        var actualKnown = (byte?)Call(pet, "KnownPpAt", slot);
        var actualDisplay = (byte?)Call(pet, "DisplayPpAt", slot);
        if ((actualKnown, actualDisplay) != (known, display))
        {
            string side = pet == Mine ? "mine" : "rival";
            throw new InvalidOperationException($"{side} slot {slot + 1}: expected known/display {Format(known)}/{Format(display)}, got {Format(actualKnown)}/{Format(actualDisplay)}");
        }
    }

    private static string Format(byte? pp) => pp?.ToString() ?? "unknown";
    private Type Find(string name) => assembly.GetType("MxClient.Core.Combat." + name, throwOnError: true)!;
    private object Create(string name) => Activator.CreateInstance(Find(name))!;
    private static object Get(object target, string name) => Property(target, name).GetValue(target)!;
    public static void Set(object target, string name, object value) => Property(target, name).SetValue(target, value);
    private static PropertyInfo Property(object target, string name) =>
        target.GetType().GetProperty(name, Members) ?? throw new MissingMemberException(target.GetType().FullName, name);

    private static object? Call(object target, string name, params object?[] arguments)
    {
        var method = target.GetType().GetMethod(name, Members) ?? throw new MissingMethodException(target.GetType().FullName, name);
        return method.Invoke(target, arguments);
    }
}

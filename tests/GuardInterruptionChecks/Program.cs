using System.Collections;
using System.Globalization;
using System.Reflection;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
const uint mine = 101, rival = 202, outsider = 303;
if (args.Length != 1) throw new ArgumentException("Usage: GuardInterruptionChecks <Mimi.dll>");
var path = Path.GetFullPath(args[0]);
var assembly = Assembly.LoadFrom(path);
Type Resolve(string name) => assembly.GetType("MxClient.Core.Combat." + name, throwOnError: true)!;
var interruption = Resolve("ControlGuard").GetMethod("InterruptedOwners", [Resolve("BattleState"), Resolve("FightResult")])!;
var blockType = Resolve("FightBlock");
var kindType = Resolve("FightBlockKind");

object Create(string type, params (string Name, object Value)[] values)
{
    var instance = Activator.CreateInstance(Resolve(type))!;
    foreach (var (name, value) in values)
        instance.GetType().GetProperty(name)!.SetValue(instance, value);
    return instance;
}

static IList List(object instance, string name) => (IList)instance.GetType().GetProperty(name)!.GetValue(instance)!;
object Construct(string type, params object[] values) => Activator.CreateInstance(Resolve(type), values)!;
object Pet(int slot, ushort hp = 100, uint species = 108) =>
    Create("SpiritState", ("Index", slot), ("Hp", hp), ("MaxHp", (ushort)100), ("Id", species));

object State(ushort mineHp, bool controlled)
{
    var state = Create("BattleState", ("MyUin", mine), ("RivalUin", rival), ("MyActiveIndex", 1), ("RivalActiveIndex", 1));
    var lead = Pet(1, mineHp);
    if (controlled)
        List(lead, "Buffs").Add(Construct("BuffInfo", (byte)8, (byte)1, (byte)0));
    var ownTeam = List(state, "MySpirits");
    ownTeam.Add(lead);
    ownTeam.Add(Pet(2));
    ownTeam.Add(Pet(3, species: 0));
    ownTeam.Add(Pet(6));
    var enemyTeam = List(state, "RivalSpirits");
    enemyTeam.Add(Pet(1));
    enemyTeam.Add(Pet(2));
    return state;
}

object Hp(uint owner, byte slot, ushort remaining, byte hits = 1, short delta = 0, bool pp = false) =>
    Create("AttackAffect", ("Id", owner), ("Index", slot), ("IsPp", pp),
        ("HpVar", Construct("HpVar", hits, delta, remaining)));

object TeamHp(uint owner, bool present, params ushort[] remaining)
{
    var affect = Create("AttackAffect", ("Id", owner), ("HasAllHp", present));
    foreach (var hp in remaining)
        List(affect, "AllSpiritsHp").Add(hp);
    return affect;
}

object Attack(uint source = rival, byte sourceSlot = 0, uint target = mine, byte targetSlot = 0,
    byte kind = 1, uint skill = 19, params object[] effects)
{
    var attack = Create("AttackResInfo", ("OffenseId", source), ("OffenseIndex", sourceSlot),
        ("DefenseId", target), ("DefenseIndex", targetSlot), ("SkillType", kind), ("SkillId", skill));
    foreach (var effect in effects)
        List(attack, "AttackAffects").Add(effect);
    return attack;
}

void Check(string name, bool expected, object[] packets, ushort mineHp = 100, bool controlled = false)
{
    var state = State(mineHp, controlled);
    var result = Create("FightResult");
    foreach (var packet in packets)
    {
        var kind = packet.GetType().Name switch
        {
            "AttackResInfo" => "Attack",
            "BuffAffect" => "Buff",
            _ => "Result"
        };
        List(result, "Blocks").Add(Activator.CreateInstance(blockType, (byte)0, Enum.Parse(kindType, kind), packet));
    }
    var owners = ((IEnumerable<uint>)interruption.Invoke(null, [state, result])!).Order().ToArray();
    uint[] expectedOwners = expected ? [mine, rival] : [];
    if (!owners.SequenceEqual(expectedOwners))
        throw new InvalidOperationException($"{name}: expected [{string.Join(',', expectedOwners)}], got [{string.Join(',', owners)}]");
    Console.WriteLine($"{name}=[{string.Join(',', owners)}]");
}

Check("empty", false, []);
Check("my-active-knocked-out", true, [Attack(effects: [Hp(mine, 1, 0)])]);
Check("rival-active-knocked-out", true, [Attack(mine, 1, rival, 1, effects: Hp(rival, 1, 0))]);
Check("bench-knocked-out", false, [Attack(effects: [Hp(mine, 2, 0)])]);
Check("active-survives", false, [Attack(effects: [Hp(mine, 1, 1)])]);
Check("already-zero", false, [Attack(effects: [Hp(mine, 1, 0)])], mineHp: 0);
Check("heal-then-knockout", true, [Attack(effects: [Hp(mine, 1, 50), Hp(mine, 1, 0)])], mineHp: 0);
Check("delta-without-hit", true, [Attack(effects: [Hp(mine, 1, 0, 0, -100)])]);
Check("pp-delta-without-hit", false, [Attack(effects: [Hp(mine, 1, 0, 0, -100, pp: true)])]);
Check("pp-affect-with-hit", true, [Attack(effects: [Hp(mine, 1, 0, pp: true)])]);
Check("zero-delta-without-hit", false, [Attack(effects: [Hp(mine, 1, 0, 0)])]);
Check("team-hp-six", true, [Attack(effects: [TeamHp(mine, true, 0, 100, 100, 100, 100, 100)])]);
Check("team-hp-short", false, [Attack(effects: [TeamHp(mine, true, 0, 100, 100, 100, 100)])]);
Check("team-hp-flag-clear", false, [Attack(effects: [TeamHp(mine, false, 0, 100, 100, 100, 100, 100)])]);

var replaceMine = Attack(mine, 1, rival, 1, 2, 2);
var knockOutMineBench = Attack(effects: [Hp(mine, 2, 0)]);
var knockOutMineLead = Attack(effects: [Hp(mine, 1, 0)]);
Check("replace-before-knockout", true, [replaceMine, knockOutMineBench]);
Check("replace-after-knockout", false, [knockOutMineBench, replaceMine]);
Check("replaced-lead-is-bench", false, [replaceMine, knockOutMineLead]);
Check("rival-replace-before-knockout", true, [Attack(rival, 1, mine, 1, 2, 2), Attack(effects: [Hp(rival, 2, 0)])]);
Check("both-replace-my-first", true, [replaceMine, Attack(rival, 1, mine, 0, 2, 2), knockOutMineBench]);
Check("both-replace-rival-first", true, [Attack(rival, 1, mine, 0, 2, 2), replaceMine, knockOutMineBench]);
Check("replace-other-block-ignored", false, [Create("ReplaceSpirit", ("Id", mine)), knockOutMineBench]);
Check("offense-index-selected", true, [Attack(mine, 2, rival, 1, effects: Hp(mine, 2, 0))]);
Check("defense-index-selected", true, [Attack(targetSlot: 2, effects: [Hp(mine, 2, 0)])]);
Check("offense-index-takes-precedence", false, [Attack(mine, 1, mine, 2, effects: Hp(mine, 2, 0))]);
Check("replace-slot-six", true, [Attack(mine, 1, rival, 1, 2, 6), Attack(effects: [Hp(mine, 6, 0)])]);
Check("replace-slot-seven-falls-back", true, [Attack(mine, 1, rival, 1, 2, 7), knockOutMineLead]);
Check("replace-slot-zero-falls-back", true, [Attack(mine, 2, rival, 1, 2, 0), knockOutMineBench]);
Check("replace-placeholder-ignored", true, [Attack(mine, 1, rival, 1, 2, 3), knockOutMineLead]);
Check("invalid-positive-index-keeps-active", true, [Attack(targetSlot: 255, effects: [Hp(mine, 1, 0)])]);
Check("invalid-affect-index", false, [Attack(effects: [Hp(mine, 0, 0), Hp(mine, 255, 0)])]);
Check("unknown-owner", false, [Attack(outsider, 1, outsider, 1, effects: Hp(outsider, 1, 0))]);
Check("controlled-without-knockout", false, [Attack(), Create("BuffAffect")], controlled: true);
Check("controlled-with-knockout", true, [knockOutMineLead], controlled: true);
Check("repeat-knockouts-deduplicated", true, [knockOutMineLead, Attack(effects: [Hp(rival, 1, 0)])]);

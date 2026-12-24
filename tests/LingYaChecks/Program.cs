using System.Collections;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

string assemblyPath = Path.GetFullPath(args[0]);
AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    string path = Path.Combine(Path.GetDirectoryName(assemblyPath)!, name.Name + ".dll");
    return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
};
var assembly = Assembly.LoadFrom(assemblyPath);
const BindingFlags all = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
Type T(string name) => assembly.GetType("MxClient.Core.Combat." + name, true)!;
object Create(string name) => Activator.CreateInstance(T(name))!;
object Get(object target, string name) => target.GetType().GetProperty(name, all)!.GetValue(target)!;
void Set(object target, string name, object value)
{
    var property = target.GetType().GetProperty(name, all)!;
    property.SetValue(target, Convert.ChangeType(value, property.PropertyType));
}
var apply = T("CombatModel").GetMethod("ApplyAttackResult", all)
    ?? T("CombatModel").GetMethod("xG8gvMt87i3", all)!;
var failures = new List<string>();
var observations = new List<object>();
int checks = 0;
void Check(bool pass, string label)
{
    checks++;
    if (!pass) failures.Add(label);
}
(object model, object attacker, object defender) Setup(bool mine, int dew = 0, int energy = 0, int count = 0, uint species = 3380u, ushort talent = 123, ushort level = 1)
{
    object model = Create("CombatModel");
    Set(model, "MyUin", 1001u);
    Set(model, "RivalUin", 2002u);
    Set(model, "MyActiveIndex", 1);
    Set(model, "RivalActiveIndex", 1);
    Set(model, "Round", 1u);
    T("CombatModel").GetProperty("IsChangeSkill", all)!.SetValue(model, (Func<uint, bool>)(skill => skill is 3846u or 3847u));
    object attacker = Create("SpiritState");
    object defender = Create("SpiritState");
    foreach (object pet in new[] { attacker, defender })
    {
        Set(pet, "Index", 1);
        Set(pet, "Hp", (ushort)1000);
        Set(pet, "MaxHp", (ushort)1000);
    }
    Set(attacker, "Id", species);
    Set(attacker, "TalentId", talent);
    Set(attacker, "TalentLevel", level);
    Set(attacker, "LingNeng", energy);
    Set(attacker, "LingNengCount", count);
    Set(defender, "Id", 1u);
    Set(defender, "LingLu", dew);
    ((IList)Get(model, mine ? "MySpirits" : "RivalSpirits")).Add(attacker);
    ((IList)Get(model, mine ? "RivalSpirits" : "MySpirits")).Add(defender);
    return (model, attacker, defender);
}
void Act(object model, bool mine, uint skill = 3849u, bool active = true, bool damaged = false, bool miss = false, bool targetsEnemy = true)
{
    object attack = Create("AttackResInfo");
    Set(attack, "OffenseId", mine ? 1001u : 2002u);
    Set(attack, "OffenseIndex", (byte)1);
    Set(attack, "DefenseId", targetsEnemy ? (mine ? 2002u : 1001u) : (mine ? 1001u : 2002u));
    Set(attack, "DefenseIndex", (byte)1);
    Set(attack, "SkillType", (byte)1);
    Set(attack, "SkillId", skill);
    Set(attack, "IsMiss", miss);
    apply.Invoke(model, new object?[] { attack, true, false, active, damaged, false, null, false });
}
void CheckState(object attacker, object defender, int energy, int count, int dew, string label)
{
    int actualEnergy = (int)Get(attacker, "LingNeng");
    int actualCount = (int)Get(attacker, "LingNengCount");
    int actualDew = (int)Get(defender, "LingLu");
    Check(actualEnergy == energy && actualCount == count && actualDew == dew, label);
    observations.Add(new { label, actualEnergy, actualCount, actualDew, expectedEnergy = energy, expectedCount = count, expectedDew = dew });
}
foreach (bool mine in new[] { true, false })
{
    string side = mine ? "mine" : "rival";
    for (int dew = 1; dew <= 3; dew++)
    {
        var c = Setup(mine, dew);
        Act(c.model, mine);
        CheckState(c.attacker, c.defender, 4 - dew, 0, 0, $"{side}: absorb {dew} dew after the skill");
    }
    var none = Setup(mine);
    Act(none.model, mine);
    CheckState(none.attacker, none.defender, 0, 0, 0, $"{side}: no dew means no energy");
    var followup = Setup(mine, dew: 2);
    Act(followup.model, mine, active: false);
    CheckState(followup.attacker, followup.defender, 0, 0, 2, $"{side}: follow-up cannot absorb dew");
    var wrongTarget = Setup(mine, dew: 2);
    Act(wrongTarget.model, mine, targetsEnemy: false);
    CheckState(wrongTarget.attacker, wrongTarget.defender, 0, 0, 2, $"{side}: own-side target cannot consume enemy dew");
    var existing = Setup(mine, dew: 3, energy: 2);
    Act(existing.model, mine);
    CheckState(existing.attacker, existing.defender, 2, 1, 3, $"{side}: existing energy counts skill without absorbing dew");
    var fourth = Setup(mine, dew: 2, energy: 2, count: 3);
    Act(fourth.model, mine);
    CheckState(fourth.attacker, fourth.defender, 0, 0, 2, $"{side}: fourth empowered skill releases energy without immediate reacquisition");
    Act(fourth.model, mine);
    CheckState(fourth.attacker, fourth.defender, 2, 0, 0, $"{side}: following active skill may acquire new energy");
    var sequence = Setup(mine, dew: 1);
    Act(sequence.model, mine);
    for (int count = 1; count <= 4; count++)
    {
        Act(sequence.model, mine);
        CheckState(sequence.attacker, sequence.defender, count < 4 ? 3 : 0, count < 4 ? count : 0, 0, $"{side}: acquired energy lifecycle, use {count}");
    }
    var expel = Setup(mine, dew: 2);
    Act(expel.model, mine, skill: 3847u);
    CheckState(expel.attacker, expel.defender, 0, 0, 0, $"{side}: DaiShan consumes dew for expulsion, not energy");
    Check((bool)Get(expel.attacker, "DaiShanExpelUsed"), $"{side}: expulsion use is recorded");
    Set(expel.defender, "LingLu", 2);
    Act(expel.model, mine, skill: 3847u);
    CheckState(expel.attacker, expel.defender, 2, 0, 0, $"{side}: once-used expulsion permits ordinary energy absorption");
    var daiShan = Setup(mine, energy: 2, count: 1);
    Act(daiShan.model, mine, skill: 3847u, damaged: false);
    CheckState(daiShan.attacker, daiShan.defender, 2, 1, 0, $"{side}: unharmed DaiShan does not advance consumed skill count");
    Act(daiShan.model, mine, skill: 3847u, damaged: true);
    CheckState(daiShan.attacker, daiShan.defender, 2, 2, 0, $"{side}: harmed DaiShan advances consumed skill count");
    var grant = Setup(mine);
    Act(grant.model, mine, skill: 3846u);
    Check((bool)Get(grant.model, mine ? "MyLingYaGiven" : "RivalLingYaGiven") && (bool)Get(grant.model, mine ? "RivalLingYa" : "MyLingYa") && (bool)Get(grant.attacker, "LingYaGiven"), $"{side}: first change skill grants LingYa to the opponent team");
    Set(grant.attacker, "LingYaGiven", false);
    Act(grant.model, mine, skill: 3846u);
    Check(!(bool)Get(grant.attacker, "LingYaGiven"), $"{side}: team-wide grant is not repeated");
    var ordinary = Setup(mine, species: 1u, talent: 0);
    Set(ordinary.model, mine ? "MyLingYa" : "RivalLingYa", true);
    for (int turn = 1; turn <= 4; turn++)
    {
        Act(ordinary.model, mine);
        Check((int)Get(ordinary.attacker, "LingLu") == Math.Min(3, turn), $"{side}: marked ordinary pet gains dew capped at three, use {turn}");
    }
    Act(ordinary.model, mine, active: false);
    Check((int)Get(ordinary.attacker, "LingLu") == 3, $"{side}: follow-up does not increase dew");
    var hidden = Setup(mine, dew: 2, talent: 0, level: 0);
    Act(hidden.model, mine);
    CheckState(hidden.attacker, hidden.defender, mine ? 0 : 2, 0, mine ? 2 : 0, $"{side}: unknown bloodline inference only applies to opponent Longjing");
    var unawakened = Setup(mine, dew: 2, level: 0);
    Act(unawakened.model, mine);
    CheckState(unawakened.attacker, unawakened.defender, 0, 0, 2, $"{side}: explicitly unawakened bloodline is inactive");
    var noTalent = Setup(mine, dew: 2, species: 1u, talent: 0);
    Act(noTalent.model, mine);
    CheckState(noTalent.attacker, noTalent.defender, 0, 0, 2, $"{side}: other species without bloodline cannot absorb dew");
}
File.WriteAllText(args[1], JsonSerializer.Serialize(new { passed = failures.Count == 0, checks, failures, observations }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine(JsonSerializer.Serialize(new { passed = failures.Count == 0, checks, failureCount = failures.Count, firstFailures = failures.Take(10) }));
return failures.Count == 0 ? 0 : 1;

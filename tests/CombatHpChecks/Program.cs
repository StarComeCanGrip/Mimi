using System.Collections;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

string assemblyPath = Path.GetFullPath(args[0]);
string dependencies = args.Length > 2 ? Path.GetFullPath(args[2]) : Path.GetDirectoryName(assemblyPath)!;
AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    string path = Path.Combine(dependencies, name.Name + ".dll");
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
var checks = new List<string>();
var failures = new List<string>();
var observations = new List<object>();
void Check(bool condition, string label)
{
    checks.Add(label);
    if (!condition) failures.Add(label);
}

foreach (bool mine in new[] { true, false })
foreach (string scenario in new[] { "mixed", "missing-slot", "short-payload", "flag-off", "extra-value", "awakened", "already-dead" })
{
    string label = (mine ? "mine/" : "rival/") + scenario;
    object model = Create("CombatModel");
    Set(model, "MyUin", 1001u);
    Set(model, "RivalUin", 2002u);
    Set(model, "MyActiveIndex", 1);
    Set(model, "RivalActiveIndex", 1);
    Set(model, "Round", 1u);
    ushort[] before = scenario == "already-dead" ? new ushort[6] : new ushort[] { 100, 200, 0, 400, 500, 600 };
    ushort[] after = scenario == "already-dead" ? new ushort[6] : new ushort[] { 70, 250, 0, 0, 550, 600 };
    var teams = new[] { (IList)Get(model, "MySpirits"), (IList)Get(model, "RivalSpirits") };
    int side = mine ? 0 : 1;
    for (int team = 0; team < 2; team++)
    for (int index = 1; index <= 6; index++)
    {
        if (scenario == "missing-slot" && team == side && index == 4) continue;
        object pet = Create("SpiritState");
        Set(pet, "Index", index);
        Set(pet, "Id", (uint)(team * 10 + index));
        Set(pet, "Hp", before[index - 1]);
        Set(pet, "MaxHp", (ushort)1000);
        Set(pet, "DanceGift", 3);
        if (scenario == "awakened")
        {
            Set(pet, "TalentId", (ushort)33);
            Set(pet, "TalentLevel", (ushort)1);
        }
        teams[team].Add(pet);
    }
    object attack = Create("AttackResInfo");
    Set(attack, "OffenseId", 1001u);
    Set(attack, "OffenseIndex", (byte)1);
    Set(attack, "DefenseId", 2002u);
    Set(attack, "DefenseIndex", (byte)1);
    Set(attack, "SkillType", (byte)1);
    Set(attack, "SkillId", 100u);
    object affect = Create("AttackAffect");
    Set(affect, "Id", mine ? 1001u : 2002u);
    Set(affect, "Index", (byte)1);
    Set(affect, "HasAllHp", scenario != "flag-off");
    var payload = (IList)Get(affect, "AllSpiritsHp");
    foreach (ushort hp in after.Take(scenario == "short-payload" ? 5 : 6)) payload.Add(hp);
    if (scenario == "extra-value") payload.Add((ushort)999);
    ((IList)Get(attack, "AttackAffects")).Add(affect);
    var trace = new List<string>();
    T("CombatModel").GetField("HpTrace", all)!.SetValue(model, (Action<string>)trace.Add);
    string? error = null;
    var apply = T("CombatModel").GetMethod("ApplyAttackResult", all)
        ?? T("CombatModel").GetMethod("xG8gvMt87i3", all)!;
    try
    {
        apply.Invoke(model, new object?[] { attack, true, false, false, false, false, null, false });
    }
    catch (TargetInvocationException exception)
    {
        error = exception.InnerException!.GetType().Name;
    }
    Check(error is null, label + ": all-team HP update completes without exception");
    bool sync = scenario is not "short-payload" and not "flag-off";
    var values = new List<object>();
    foreach (object pet in teams[side])
    {
        int index = (int)Get(pet, "Index") - 1;
        int expectedHp = sync ? after[index] : before[index];
        int expectedHealed = sync ? Math.Max(0, after[index] - before[index]) : 0;
        int hp = (ushort)Get(pet, "Hp");
        int healed = (int)Get(pet, "Healed");
        int gift = (int)Get(pet, "DanceGift");
        Check(hp == expectedHp && healed == expectedHealed, $"{label}: slot {index + 1} keeps HP and healing delta");
        Check(gift == (sync && before[index] > 0 && after[index] == 0 ? 0 : 3), $"{label}: slot {index + 1} applies death cleanup only on transition");
        values.Add(new { index = index + 1, hp, healed, gift });
    }
    Check(teams[1 - side].Cast<object>().All(pet => (ushort)Get(pet, "Hp") == before[(int)Get(pet, "Index") - 1]), label + ": opposite team is unchanged");
    int deaths = sync && scenario is not "missing-slot" and not "already-dead" ? 1 : 0;
    Check(trace.Count(line => line.Contains("via=allHp")) == deaths, label + ": death trace matches actual HP transitions");
    if (error is null && sync)
    {
        int count = trace.Count;
        apply.Invoke(model, new object?[] { attack, true, false, false, false, false, null, false });
        Check(trace.Count == count, label + ": repeated HP snapshot does not duplicate death trace");
    }
    observations.Add(new { label, error, values, trace });
}
object pandora = Create("PandoraMechanics");
object battle = Create("BattleState");
Set(battle, "MyUin", 1001u);
Set(battle, "RivalUin", 2002u);
object buff = Create("BuffAffect");
Set(buff, "Id", 1001u);
Set(buff, "Index", (byte)1);
var pandoraType = T("PandoraMechanics");
var observe = pandoraType.GetMethod("ObserveTeamHpSnapshot", all)
    ?? pandoraType.GetMethod("YMxHHU2i3wn", all)!;
var currentSettlement = pandoraType.GetField("_currentSettlement", all)
    ?? pandoraType.GetField("MiXHH1y7K7e", all)!;
bool Observe(uint owner, List<ushort> hp) => (bool)observe.Invoke(pandora, new object[] { owner, hp })!;
void BeginSettlement(uint round) => pandoraType.GetMethod("BeforeBuff", all)!.Invoke(pandora, new object[] { battle, buff, round });
var sample = new List<ushort> { 70, 250, 0, 0, 550, 600 };
Check(!Observe(1001u, sample), "snapshot: no settlement is ignored");
BeginSettlement(1u);
Check(!Observe(1001u, sample), "snapshot: settlement without first-cast snapshots is ignored");
object settlement = currentSettlement.GetValue(pandora)!;
var firstCastAccount = settlement.GetType().GetField("FirstCastAccountId", all)
    ?? settlement.GetType().GetField("RwJuE0TiSsi", all)!;
var firstCastSnapshots = settlement.GetType().GetField("FirstCastHpSnapshots", all)
    ?? settlement.GetType().GetField("yAyuEEhihsZ", all)!;
firstCastAccount.SetValue(settlement, 1001u);
var snapshots = new List<ushort[]>();
firstCastSnapshots.SetValue(settlement, snapshots);
Check(!Observe(2002u, sample) && snapshots.Count == 0, "snapshot: other account does not add a snapshot");
Check(!Observe(1001u, sample) && snapshots.Count == 1, "snapshot: first distinct HP sample is stored, not marked as replay");
sample[0] = 99;
Check(snapshots[0][0] == 70, "snapshot: stored sample is a copy of input");
sample[0] = 70;
Check(!Observe(1001u, sample) && snapshots.Count == 1, "snapshot: repeat within processing is not a first-sample replay");
BeginSettlement(1u);
Check(Observe(1001u, sample) && snapshots.Count == 1, "snapshot: processing same action again identifies its first repeated sample");
Check(!Observe(1001u, sample), "snapshot: only the first sample is marked as replay");
BeginSettlement(1u);
Check(!Observe(2002u, sample), "snapshot: other account is ignored during replay");
Check(Observe(1001u, sample), "snapshot: other account does not consume the first-sample flag");
BeginSettlement(1u);
var changedSample = new List<ushort>(sample) { [1] = 260 };
Check(!Observe(1001u, changedSample) && snapshots.Count == 2, "snapshot: distinct sample is retained on action replay");
Check(!Observe(1001u, sample), "snapshot: known sample after a distinct first sample is not a replay");
Set(buff, "BuffId", (byte)1);
BeginSettlement(1u);
Check(!Observe(1001u, sample), "snapshot: different action does not reuse first-cast snapshots");
Set(buff, "BuffId", (byte)0);
BeginSettlement(1u);
Check(Observe(1001u, sample), "snapshot: original action retains its own snapshots");
BeginSettlement(2u);
Check(!Observe(1001u, sample), "snapshot: new round discards previous action snapshots");
pandoraType.GetMethod("Reset", all)!.Invoke(pandora, null);
Check(!Observe(1001u, sample), "snapshot: reset clears the current settlement");

string json = JsonSerializer.Serialize(new { passed = failures.Count == 0, checks = checks.Count, failures, observations, details = checks },
    new JsonSerializerOptions { WriteIndented = true });
File.WriteAllText(args[1], json);
Console.WriteLine(JsonSerializer.Serialize(new { passed = failures.Count == 0, checks = checks.Count, failureCount = failures.Count, firstFailures = failures.Take(8) }));
return failures.Count == 0 ? 0 : 1;

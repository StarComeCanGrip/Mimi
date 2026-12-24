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
var apply = T("CombatModel").GetMethod("ApplyAttackResult", all)!;
var checks = new List<string>();
var failures = new List<string>();
var observations = new List<object>();
void Check(bool condition, string label)
{
    checks.Add(label);
    if (!condition) failures.Add(label);
}
(object model, object pet) Setup(bool mine, int yang, int yin, uint species = 3374u)
{
    object model = Create("CombatModel");
    Set(model, "MyUin", 1001u);
    Set(model, "RivalUin", 2002u);
    Set(model, "MyActiveIndex", 1);
    Set(model, "RivalActiveIndex", 1);
    Set(model, "Round", 1u);
    object pet = Create("SpiritState");
    Set(pet, "Index", 1);
    Set(pet, "Id", species);
    Set(pet, "Hp", (ushort)1000);
    Set(pet, "MaxHp", (ushort)1000);
    Set(pet, "TalentId", (ushort)122);
    Set(pet, "TalentLevel", (ushort)1);
    Set(pet, "Yang", yang);
    Set(pet, "Yin", yin);
    ushort[] skills = (ushort[])Get(pet, "SkillIds");
    for (int slot = 0; slot < skills.Length; slot++) skills[slot] = (ushort)(64001 + slot);
    ((IList)Get(model, mine ? "MySpirits" : "RivalSpirits")).Add(pet);
    return (model, pet);
}
void Act(object model, bool mine, uint skill, bool activeSkill = true)
{
    object attack = Create("AttackResInfo");
    Set(attack, "OffenseId", mine ? 1001u : 2002u);
    Set(attack, "OffenseIndex", (byte)1);
    Set(attack, "DefenseId", mine ? 2002u : 1001u);
    Set(attack, "DefenseIndex", (byte)1);
    Set(attack, "SkillType", (byte)1);
    Set(attack, "SkillId", skill);
    apply.Invoke(model, new object?[] { attack, true, false, activeSkill, false, false, null, false });
}
bool HasMarks(object pet, int yang, int yin) => (int)Get(pet, "Yang") == yang && (int)Get(pet, "Yin") == yin;

(int beforeYang, int beforeYin, int oddYang, int oddYin, int evenYang, int evenYin)[] cases =
{
    (0, 0, 1, 0, 0, 1),
    (1, 0, 2, 0, 1, 1),
    (0, 1, 1, 1, 0, 2),
    (2, 0, 2, 0, 2, 1),
    (0, 2, 1, 2, 0, 2),
    (2, 1, 2, 1, 2, 2),
    (1, 2, 2, 2, 1, 2),
    (1, 1, 1, 0, 0, 1),
    (2, 2, 1, 0, 0, 1),
};
foreach (bool mine in new[] { true, false })
{
    foreach (var test in cases)
    for (int slot = 0; slot < 4; slot++)
    {
        var (model, pet) = Setup(mine, test.beforeYang, test.beforeYin);
        Act(model, mine, (uint)(64001 + slot));
        int yang = slot % 2 == 0 ? test.oddYang : test.evenYang;
        int yin = slot % 2 == 0 ? test.oddYin : test.evenYin;
        string label = $"{(mine ? "mine" : "rival")}: {test.beforeYang}/{test.beforeYin}, slot {slot + 1} -> {yang}/{yin}";
        Check(HasMarks(pet, yang, yin), label);
        observations.Add(new { label, actualYang = Get(pet, "Yang"), actualYin = Get(pet, "Yin") });
    }
    var (sequenceModel, sequencePet) = Setup(mine, 0, 0);
    foreach (var step in new (int slot, int yang, int yin)[] { (0, 1, 0), (0, 2, 0), (1, 2, 1), (1, 2, 2) })
    {
        Act(sequenceModel, mine, (uint)(64001 + step.slot));
        Check(HasMarks(sequencePet, step.yang, step.yin), $"{mine}: consecutive casts retain {step.yang}/{step.yin}");
    }
    Act(sequenceModel, mine, 64001u, activeSkill: false);
    Check(HasMarks(sequencePet, 2, 2), $"{mine}: follow-up packet preserves pending 2/2");
    Act(sequenceModel, mine, 64999u);
    Check(HasMarks(sequencePet, 2, 2), $"{mine}: unmatched skill does not consume marks");
    var display = T("Recovered.TalentMarkDisplayPolicy").GetMethod("BuildYinYangMark", all)
        ?? T("Recovered.TalentMarkDisplayPolicy").GetMethod("X8wHvvDq54f", all)!;
    object side = Enum.ToObject(display.GetParameters()[1].ParameterType, mine ? 0 : 1);
    object? mark = display.Invoke(null, new object[] { sequencePet, side, true, mine });
    Check(mark is not null && (string)Get(mark, "Tip") == "阴阳：阳 2 · 阴 2", $"{mine}: pending 2/2 remains visible in mark tooltip");
    var addPetMarks = assembly.GetType("MxClient.UI.PetBattleMarks", true)!.GetMethod("AddTo", all)!;
    var badges = (IList)Activator.CreateInstance(addPetMarks.GetParameters()[0].ParameterType)!;
    var config = Activator.CreateInstance(addPetMarks.GetParameters()[2].ParameterType)!;
    Set(sequencePet, "WuShengMarked", true);
    Set(config, "MarkYinYang", true);
    void ReadBadges()
    {
        badges.Clear();
        addPetMarks.Invoke(null, new object[] { badges, sequencePet, config, side, true, mine, System.Drawing.Color.Gold });
    }
    ReadBadges();
    Check(badges.Count == 2 && (string)Get(badges[0]!, "Key") == "yinyang" &&
        (string)Get(badges[0]!, "Summary") == "阳2·阴2" && (bool)Get(badges[0]!, "HoverOnly") &&
        Get(badges[0]!, "Origin").ToString() == "Self" && (string)Get(badges[1]!, "Key") == "demon",
        $"{mine}: card keeps pending mark, origin and display order");
    Set(config, "MarkYinYang", false);
    ReadBadges();
    Check(badges.Count == 1 && (string)Get(badges[0]!, "Key") == "demon" && HasMarks(sequencePet, 2, 2),
        $"{mine}: hiding yin-yang preserves combat state and independent marks");
    Set(sequencePet, "WuShengMarked", false);
    Set(sequencePet, "LingYaGiven", true);
    Set(sequencePet, "LingLu", 3);
    Set(sequencePet, "LingNeng", 2);
    Set(sequencePet, "LingNengCount", 6);
    var toggles = (IDictionary)Get(config, "BattleDisplayMarks");
    toggles["lingya"] = toggles["linglu"] = true;
    ReadBadges();
    Check(badges.Cast<object>().Select(badge => (string)Get(badge, "Key"))
        .SequenceEqual(new[] { "lingya", "linglu", "lingneng", "lingneng_count" }) &&
        (string)Get(badges[1]!, "Count") == "3" && (string)Get(badges[2]!, "Count") == "2" &&
        (string)Get(badges[3]!, "Summary") == "强化4/4", $"{mine}: Longjing resources and capped enhancement");
    toggles["lingya"] = toggles["linglu"] = false;
    ReadBadges();
    Check(badges.Count == 0 && (int)Get(sequencePet, "LingNengCount") == 6,
        $"{mine}: hiding Longjing marks preserves resources");
    Set(sequenceModel, "Round", 2u);
    Act(sequenceModel, mine, 64001u);
    Check(HasMarks(sequencePet, 1, 0), $"{mine}: next active skill consumes pending balance and earns its own mark");
    Act(sequenceModel, mine, 64001u, activeSkill: false);
    Check(HasMarks(sequencePet, 1, 0), $"{mine}: follow-up packet does not award another mark");
    var (otherModel, otherPet) = Setup(mine, 2, 2, species: 1u);
    Act(otherModel, mine, 64001u);
    Check(HasMarks(otherPet, 2, 2), $"{mine}: other species is unaffected");
}
File.WriteAllText(args[1], JsonSerializer.Serialize(new { passed = failures.Count == 0, checks = checks.Count, failures, observations }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine(JsonSerializer.Serialize(new { passed = failures.Count == 0, checks = checks.Count, failureCount = failures.Count, firstFailures = failures.Take(8) }));
return failures.Count == 0 ? 0 : 1;

using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

if (args.Length is < 2 or > 3)
{
    Console.Error.WriteLine("Usage: PpMigrationChecks <old Mimi.dll> <new Mimi.dll> [BattleExperience directory]");
    return 2;
}

string phase = "assembly loading";
try
{
    var oldApi = new PpApi(args[0]);
    var newApi = new PpApi(args[1]);
    phase = "baseline scripted checks";
    Script(oldApi);
    phase = "candidate scripted checks";
    Script(newApi);
    Console.WriteLine("Scripted four-slot PP checks passed on both assemblies.");

    if (args.Length == 3)
    {
        phase = "snapshot directory";
        int files = 0, steps = 0, previews = 0, unmatched = 0;
        foreach (string file in Directory.EnumerateFiles(args[2], "*.json"))
        {
            int stepNumber = 0;
            phase = $"snapshot #{++files}, reading";
            using var stream = File.OpenRead(file);
            using var document = JsonDocument.Parse(stream);
            foreach (var step in document.RootElement.GetProperty("Steps").EnumerateArray())
            {
                string location = $"snapshot #{files}, step #{++stepNumber}";
                phase = location + ", Before";
                var states = new Dictionary<(string Side, int Index), (object Old, object New)>();
                Restore(step.GetProperty("Before"), states, oldApi, newApi);

                phase = location + ", Skill preview";
                foreach (var action in step.GetProperty("Actions").EnumerateArray())
                {
                    if (action.GetProperty("Kind").GetString() != "Skill") continue;
                    string side = action.GetProperty("Side").GetString()!;
                    int index = action.GetProperty("Index").GetInt32();
                    if (!action.TryGetProperty("Skill", out var skill) || !skill.TryGetUInt16(out ushort id) ||
                        id == 0 || !states.TryGetValue((side, index), out var pair))
                    {
                        unmatched++;
                        continue;
                    }

                    ushort[] ids = oldApi.Ids(pair.Old);
                    int slot = Array.IndexOf(ids, id);
                    if (slot < 0 || slot != Array.LastIndexOf(ids, id))
                    {
                        unmatched++;
                        continue;
                    }

                    oldApi.Preview(pair.Old, slot);
                    newApi.Preview(pair.New, slot);
                    for (int position = 0; position < 4; position++)
                        Check(oldApi.Read(pair.Old, position) == newApi.Read(pair.New, position), $"preview slot {position + 1}");
                    previews++;
                }

                phase = location + ", After";
                Restore(step.GetProperty("After"), states, oldApi, newApi);
                steps++;
            }
        }

        phase = "snapshot coverage";
        Check(steps > 0, "no snapshot steps found");
        Console.WriteLine($"Local snapshots only: {files} files, {steps} steps, {previews} Skill previews, {unmatched} unmatched Skill actions.");
    }
    return 0;
}
catch (Exception error)
{
    string detail = error is CheckFailure ? error.Message : (error.InnerException ?? error).GetType().Name;
    Console.Error.WriteLine($"FAIL ({phase}): {detail}");
    return 1;
}

static void Script(PpApi api)
{
    object pet = api.New();
    Check(api.Ids(pet).Length == 4, "four skill slots");
    ushort[] ids = api.Ids(pet);
    ids[0] = 1;
    ids[1] = 2;
    ids[2] = 3;

    void Expect(int slot, byte? known, byte? display, bool available, string label) =>
        Check(api.Read(pet, slot) == new PpView(known, display, available), label);

    for (int slot = 0; slot < 4; slot++) Expect(slot, null, null, false, "initial unknown");
    foreach (int slot in new[] { int.MinValue, -1, 4, int.MaxValue })
    {
        Expect(slot, null, null, false, "out-of-range read");
        Check(!api.Decrease(pet, slot, 1), "out-of-range decrease");
    }
    api.Increase(pet, 2, 1, 10);
    api.Retain(pet, 2, true);
    Check(!api.Decrease(pet, 2, 1), "unknown decrease rejected");
    Expect(2, null, null, false, "unknown stays unknown");
    api.Known(pet, 0, 2);
    api.Known(pet, 1, 0);
    api.Known(pet, 3, byte.MaxValue);
    Check(!api.AllKnown(pet), "partial knowledge");
    Expect(3, 255, 255, false, "empty skill with positive PP");

    api.Preview(pet, 0);
    api.Preview(pet, 0);
    Expect(0, 2, 1, true, "repeated preview applies once");
    api.Preview(pet, 1);
    Expect(0, 2, 2, true, "preview moves between slots");
    Expect(1, 0, 0, false, "zero preview does not underflow");
    api.Preview(pet, 2);
    Expect(2, null, null, false, "preview preserves unknown");
    api.Preview(pet, 0);
    Check(!api.Decrease(pet, 0, 0) && !api.Decrease(pet, 0, -1), "nonpositive decrease");
    Expect(0, 2, 1, true, "rejected decrease preserves preview");
    Check(api.Decrease(pet, 0, 1), "decrease consumes preview");
    Expect(0, null, 0, false, "decrease reaches estimated zero");
    api.Increase(pet, 0, 999, 255);
    Expect(0, null, 255, true, "increase clamps at byte maximum");
    Check(api.Decrease(pet, 0, int.MaxValue), "large decrease");
    Expect(0, null, 0, false, "decrease clamps at zero");
    api.Increase(pet, 3, 1, 255);
    Expect(3, 255, 255, false, "increase at cap preserves known PP");

    api.Known(pet, 0, 1);
    api.Preview(pet, 0);
    Expect(0, 1, 0, false, "preview exhausts last PP");
    api.Known(pet, 1, 4);
    Expect(0, 1, 0, false, "other slot correction preserves preview");
    api.Retain(pet, 0, false);
    Expect(0, null, 0, false, "retain without consuming preview");
    api.ClearPreview(pet);
    Expect(0, null, 1, true, "clear preview restores estimate");
    api.Preview(pet, 1);
    api.Retain(pet, 1, true);
    Expect(1, null, 3, true, "retain consumes preview");
    api.Increase(pet, 1, 1, 9);
    Expect(1, null, 4, true, "increase retained estimate");

    api.Preview(pet, 1);
    object copy = api.Copy(pet);
    for (int slot = 0; slot < 4; slot++)
        Check(api.Read(copy, slot) == api.Read(pet, slot), "copy preserves all slot views");
    api.Increase(copy, 1, 2, 9);
    Check(api.Read(copy, 1) == new PpView(null, 5, true), "increase preserves active preview");
    api.Ids(copy)[3] = 4;
    api.Known(copy, 3, 0);
    api.ClearPreview(copy);
    Expect(1, null, 3, true, "copy estimate and preview isolation");
    Expect(3, 255, 255, false, "copy known PP isolation");
    Check(api.Ids(pet)[3] == 0, "copy skill ID isolation");
    api.Known(pet, 1, 2);
    Expect(1, 2, 2, true, "same-slot correction clears preview and estimate");
    Check(api.Read(copy, 1) == new PpView(null, 6, true), "original correction isolated from copy");

    api.Known(pet, 0, 3);
    api.Known(pet, 2, 0);
    Check(api.AllKnown(pet), "all four slots known");
    api.Preview(pet, 0);
    api.SetAllKnown(pet, false);
    for (int slot = 0; slot < 4; slot++) Expect(slot, null, null, false, "clear all knowledge");
    api.SetAllKnown(pet, true);
    Check(api.AllKnown(pet), "mark all known");
    Expect(0, 3, 3, true, "bulk known clears preview");
    api.Retain(pet, 0, false);
    api.Preview(pet, 0);
    api.SetAllKnown(pet, false);
    Expect(0, null, null, false, "bulk clear discards estimate and preview");
}

static void Restore(JsonElement board, Dictionary<(string Side, int Index), (object Old, object New)> states,
    PpApi oldApi, PpApi newApi)
{
    var present = new HashSet<(string Side, int Index)>();
    foreach (string side in new[] { "Mine", "Rival" })
    {
        foreach (var pet in board.GetProperty(side).EnumerateArray())
        {
            var key = (side, pet.GetProperty("Index").GetInt32());
            Check(present.Add(key), "duplicate pet index");
            if (!states.TryGetValue(key, out var pair))
                states[key] = pair = (oldApi.New(), newApi.New());

            oldApi.SetAllKnown(pair.Old, false);
            newApi.SetAllKnown(pair.New, false);
            for (int slot = 0; slot < 4; slot++)
            {
                ushort id = 0;
                byte? known = null, estimate = null;
                if (pet.TryGetProperty($"Slot{slot + 1}", out var move) && move.ValueKind != JsonValueKind.Null)
                {
                    id = move.GetProperty("Id").GetUInt16();
                    known = ReadPp(move, "Pp");
                    estimate = ReadPp(move, "EstimatedPp");
                    Check(known == null || estimate == null, "conflicting snapshot PP values");
                }
                oldApi.RestoreSlot(pair.Old, slot, id, known, estimate);
                newApi.RestoreSlot(pair.New, slot, id, known, estimate);
                var expected = new PpView(known, known ?? estimate, id != 0 && (known ?? estimate) is > 0);
                Check(oldApi.Read(pair.Old, slot) == expected, $"baseline restored slot {slot + 1}");
                Check(newApi.Read(pair.New, slot) == expected, $"candidate restored slot {slot + 1}");
            }
        }
    }
    foreach (var key in states.Keys.Where(key => !present.Contains(key)).ToArray())
        states.Remove(key);
}

static byte? ReadPp(JsonElement move, string name) =>
    move.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null ? value.GetByte() : null;

static void Check(bool condition, string label)
{
    if (!condition) throw new CheckFailure(label);
}

sealed class CheckFailure(string label) : Exception(label);
readonly record struct PpView(byte? Known, byte? Display, bool Available);

sealed class PpApi
{
    private const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private readonly Type spirit;
    private readonly PropertyInfo skillIds, ppKnown;
    private readonly MethodInfo known, display, available, preview, clearPreview, setKnown, increase, decrease, retain, copy;

    public PpApi(string path)
    {
        path = Path.GetFullPath(path);
        var assembly = new MimiLoadContext(path).LoadFromAssemblyPath(path);
        spirit = assembly.GetType("MxClient.Core.Combat.SpiritState", throwOnError: true)!;
        var advisor = assembly.GetType("MxClient.Core.Combat.BattleAdvisor", throwOnError: true)!;
        skillIds = spirit.GetProperty("SkillIds", Members)!;
        ppKnown = spirit.GetProperty("PpKnown", Members)!;
        known = Method("KnownPpAt", typeof(int));
        display = Method("DisplayPpAt", typeof(int));
        available = advisor.GetMethod("Available", Members, [spirit, typeof(int)])!;
        preview = Method("PreviewSkillUse", typeof(int));
        clearPreview = Method("ClearPpPreview");
        setKnown = Method("SetKnownPp", typeof(int), typeof(byte));
        increase = Method("IncreasePpEstimate", typeof(int), typeof(int), typeof(int));
        decrease = Method("DecreasePpEstimate", typeof(int), typeof(int));
        retain = Method("RetainPpEstimate", typeof(int), typeof(bool));
        copy = Method("Copy");
    }

    private MethodInfo Method(string name, params Type[] types) =>
        spirit.GetMethod(name, Members, types) ?? throw new MissingMethodException();

    public object New() => Activator.CreateInstance(spirit)!;
    public ushort[] Ids(object pet) => (ushort[])skillIds.GetValue(pet)!;
    public bool AllKnown(object pet) => (bool)ppKnown.GetValue(pet)!;
    public void SetAllKnown(object pet, bool value) => ppKnown.SetValue(pet, value);
    public PpView Read(object pet, int slot) => new((byte?)known.Invoke(pet, [slot]),
        (byte?)display.Invoke(pet, [slot]), (bool)available.Invoke(null, [pet, slot])!);
    public void Preview(object pet, int slot) => preview.Invoke(pet, [slot]);
    public void ClearPreview(object pet) => clearPreview.Invoke(pet, null);
    public void Known(object pet, int slot, byte value) => setKnown.Invoke(pet, [slot, value]);
    public void Increase(object pet, int slot, int amount, int maximum) => increase.Invoke(pet, [slot, amount, maximum]);
    public bool Decrease(object pet, int slot, int amount) => (bool)decrease.Invoke(pet, [slot, amount])!;
    public void Retain(object pet, int slot, bool includePreview) => retain.Invoke(pet, [slot, includePreview]);
    public object Copy(object pet) => copy.Invoke(pet, null)!;

    public void RestoreSlot(object pet, int slot, ushort id, byte? knownPp, byte? estimatedPp)
    {
        Ids(pet)[slot] = id;
        if ((knownPp ?? estimatedPp) is not byte remaining) return;
        Known(pet, slot, remaining);
        if (knownPp == null) Retain(pet, slot, false);
    }
}

sealed class MimiLoadContext(string path) : AssemblyLoadContext(isCollectible: true)
{
    private readonly AssemblyDependencyResolver resolver = new(path);

    protected override Assembly? Load(AssemblyName name)
    {
        string? dependency = resolver.ResolveAssemblyToPath(name);
        if (dependency == null)
        {
            string sibling = Path.Combine(Path.GetDirectoryName(path)!, name.Name + ".dll");
            if (File.Exists(sibling)) dependency = sibling;
        }
        return dependency == null ? null : LoadFromAssemblyPath(dependency);
    }
}

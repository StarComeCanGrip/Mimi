using System.Text.Json;
using System.Text.RegularExpressions;
using dnlib.DotNet;
using dnlib.DotNet.Emit;

try
{
if (args is ["--inventory", var inputDirectory, var inventoryReport])
{
    var inventory = new List<object>();
    foreach (string name in new[] { "Mimi", "Mimi.Security" })
    {
        using var module = ModuleDefMD.Load(Path.Combine(inputDirectory, name + ".dll"));
        inventory.Add(new { assembly = name, types = module.GetTypes().Select(t => new { name = t.FullName,
            methods = t.Methods.Select(m => m.FullName).ToArray(), fields = t.Fields.Select(f => f.FullName).ToArray() }).ToArray() });
    }
    File.WriteAllText(inventoryReport, JsonSerializer.Serialize(inventory));
    return;
}

// Compare compiled members and method bodies without loading or running the app.
// Only the precise members listed in the reviewed removal manifest may disappear.
if (args.Length is < 4 or > 5 || args.Length == 5 && args[4] is not ("--lambda-ordinals" or "--pruned-methods"))
    throw new ArgumentException("Usage: ScaffoldingChecks <before-dir> <after-dir> <removals.json> <report.json> [--lambda-ordinals]");
bool lambdaOrdinals = args.Length == 5 && args[4] == "--lambda-ordinals";
bool prunedMethods = args.Length == 5 && args[4] == "--pruned-methods";
var removedGeneratedTypes = new List<string>();
var removedGeneratedMembers = new List<string>();
using var manifest = JsonDocument.Parse(File.ReadAllText(args[2]));
var allowed = new HashSet<string>();
foreach (var file in manifest.RootElement.GetProperty("files").EnumerateArray())
{
    string assembly = file.GetProperty("file").GetString()!.Split('\\', '/')[0];
    foreach (var group in file.GetProperty("groups").EnumerateArray())
    {
        string type = group.GetProperty("metadataType").GetString()!.TrimStart('.').Replace('+', '/');
        if (group.TryGetProperty("field", out var field))
            allowed.Add(assembly + ":" + type + "::" + field.GetString());
        foreach (var method in group.GetProperty("methods").EnumerateArray())
            allowed.Add(assembly + ":" + type + "::" + method.GetString());
    }
}
if (lambdaOrdinals && allowed.Count != 0)
    throw new ArgumentException("Lambda-ordinal comparison requires an empty removal manifest and unchanged member order.");
var removed = new HashSet<string>();
var changes = new List<string>();
var identifierRenames = new Dictionary<string, string>();
int comparedMethods = 0, comparedFields = 0, comparedTypes = 0;
foreach (string assembly in new[] { "Mimi", "Mimi.Security" })
{
    using var before = ModuleDefMD.Load(Path.Combine(args[0], assembly + ".dll"));
    using var after = ModuleDefMD.Load(Path.Combine(args[1], assembly + ".dll"));
    var generated = prunedMethods ? new GeneratedRemovalReachability(before, assembly, allowed) : null;

    var names = new Dictionary<string, string>();
    var methodPairs = new List<(MethodDef Before, MethodDef After)>();
    var fieldPairs = new List<(FieldDef Before, FieldDef After)>();
    // Removing source members changes Roslyn's synthesized numeric ordinals.
    // Match declaration order, retaining the method/closure identity and scope suffix.
    // Build a bijective mapping; no method body or business identifier is ignored.
    string Shape(string name)
    {
        if (lambdaOrdinals)
            name = Regex.Replace(name, @"(?<=b__)\d+_\d+$|(?<=<>9__)\d+_\d+$", "#_#");
        return Regex.Replace(name,
            @"(?<=DisplayClass)\d+|(?<=>d__)\d+|(?<=b__)\d+|(?<=\|)\d+|(?<=<>9__)\d+", "#");
    }
    void PairName(string oldName, string newName, string oldKey, string newKey)
    {
        if (oldName != newName && (!oldName.StartsWith('<') || !newName.StartsWith('<') || Shape(oldName) != Shape(newName)))
            changes.Add("Unexpected identifier: " + oldKey + " -> " + newKey);
        if (oldKey != newKey)
        {
            if (names.Values.Contains(oldKey)) throw new InvalidOperationException("Identifier mapping is not bijective: " + oldKey);
            names.Add(newKey, oldKey);
            identifierRenames.Add(assembly + ":" + newKey, assembly + ":" + oldKey);
        }
    }
    string SortKey(string name) => Shape(name) + ":" + Regex.Replace(name, @"\d+", match => match.Value.PadLeft(10, '0'));
    var typePairs = new List<(TypeDef Before, TypeDef After)>();
    void MatchTypes(IEnumerable<TypeDef> oldItems, IEnumerable<TypeDef> newItems)
    {
        var oldList = oldItems.Where(type =>
        {
            if (generated?.Types.Contains(type.FullName) != true) return true;
            removedGeneratedTypes.Add(assembly + ":" + type.FullName);
            return false;
        }).OrderBy(type => SortKey(type.Name), StringComparer.Ordinal).ToArray();
        var newList = newItems.OrderBy(type => SortKey(type.Name), StringComparer.Ordinal).ToArray();
        if (oldList.Length != newList.Length) throw new InvalidOperationException("Type count changed.");
        for (int i = 0; i < oldList.Length; i++)
        {
            typePairs.Add((oldList[i], newList[i]));
            MatchTypes(oldList[i].NestedTypes, newList[i].NestedTypes);
        }
    }
    MatchTypes(before.Types, after.Types);
    var oldTypes = typePairs.Select(pair => pair.Before).ToArray();
    var newTypes = typePairs.Select(pair => pair.After).ToArray();
    var newMembers = newTypes.SelectMany(type => type.Fields.Select(field => type.FullName + "::" + field.Name)
        .Concat(type.Methods.Select(method => type.FullName + "::" + method.Name))).ToHashSet();
    for (int i = 0; i < oldTypes.Length; i++)
    {
        var type = oldTypes[i];
        var updated = newTypes[i];
        PairName(type.Name, updated.Name, type.FullName, updated.FullName);
        // Dead local declarations can change lambda ordinals without changing their emission order.
        // Pair by metadata order in that mode, then still compare every signature, operand and body.
        var oldFields = lambdaOrdinals ? type.Fields.ToArray()
            : type.Fields.Where(field => !Remove(type, field.Name)).OrderBy(field => SortKey(field.Name), StringComparer.Ordinal).ToArray();
        var newFields = lambdaOrdinals ? updated.Fields.ToArray()
            : updated.Fields.OrderBy(field => SortKey(field.Name), StringComparer.Ordinal).ToArray();
        var oldMethods = lambdaOrdinals ? type.Methods.ToArray()
            : type.Methods.Where(method => !Remove(type, method.Name)).OrderBy(method => SortKey(method.Name), StringComparer.Ordinal).ToArray();
        var newMethods = lambdaOrdinals ? updated.Methods.ToArray()
            : updated.Methods.OrderBy(method => SortKey(method.Name), StringComparer.Ordinal).ToArray();
        if (oldFields.Length != updated.Fields.Count || oldMethods.Length != updated.Methods.Count)
            throw new InvalidOperationException($"Member count mismatch: {type.FullName}; fields {oldFields.Length}/{updated.Fields.Count}, methods {oldMethods.Length}/{updated.Methods.Count}; removed generated: "
                + string.Join(", ", removedGeneratedMembers.Where(m => m.StartsWith(assembly + ":" + type.FullName + "::"))));
        for (int j = 0; j < oldFields.Length; j++)
        {
            var field = oldFields[j]; var other = newFields[j];
            PairName(field.Name, other.Name, type.FullName + "::" + field.Name, updated.FullName + "::" + other.Name);
            fieldPairs.Add((field, other));
        }
        for (int j = 0; j < oldMethods.Length; j++)
        {
            var method = oldMethods[j]; var other = newMethods[j];
            // Overloads may share a member-name key; only generated renames need this entry.
            if (method.Name != other.Name)
                PairName(method.Name, other.Name, type.FullName + "::" + method.Name, updated.FullName + "::" + other.Name);
            methodPairs.Add((method, other));
        }
    }
    var namePattern = names.Count == 0 ? null : new Regex(string.Join('|', names.Keys.OrderByDescending(key => key.Length).Select(Regex.Escape)));
    string Normalize(string value) => namePattern == null ? value : namePattern.Replace(value, match => names[match.Value]);
    for (int i = 0; i < oldTypes.Length; i++)
    {
        var type = oldTypes[i]; var updated = newTypes[i];
        comparedTypes++;
        if (type.FullName != Normalize(updated.FullName) || type.Attributes != updated.Attributes
            || type.BaseType?.FullName != (updated.BaseType == null ? null : Normalize(updated.BaseType.FullName))
            || !type.Interfaces.Select(item => item.Interface.FullName).SequenceEqual(updated.Interfaces.Select(item => Normalize(item.Interface.FullName))))
            changes.Add("Type contract: " + type.FullName);
    }
    foreach (var (field, other) in fieldPairs)
    {
        comparedFields++;
        if (field.FullName != Normalize(other.FullName) || field.Attributes != other.Attributes
            || field.Constant?.Value?.ToString() != other.Constant?.Value?.ToString())
            changes.Add("Field contract: " + field.FullName);
    }
    foreach (var (method, other) in methodPairs)
    {
        comparedMethods++;
        if (method.FullName != Normalize(other.FullName) || method.Attributes != other.Attributes || method.ImplAttributes != other.ImplAttributes)
            changes.Add("Method contract: " + method.FullName);
        if (Snapshot(method, value => value) != Snapshot(other, Normalize)) changes.Add("Method body: " + method.FullName);
    }
    bool Remove(TypeDef type, string name)
    {
        string key = assembly + ":" + type.FullName + "::" + name;
        if (generated?.Members.Contains(key) == true)
        {
            removedGeneratedMembers.Add(key);
            return true;
        }
        if (!allowed.Contains(key)) return false;
        if (newMembers.Contains(type.FullName + "::" + name))
            throw new InvalidOperationException("Expected member removal: " + key);
        removed.Add(key);
        return true;
    }
}
changes.AddRange(allowed.Except(removed).Select(name => "Unmatched manifest entry: " + name));
File.WriteAllText(args[3], JsonSerializer.Serialize(new { passed = changes.Count == 0, comparedTypes, comparedMethods,
    comparedFields, removedMembers = removed.Count, lambdaOrdinals, prunedMethods, removedGeneratedTypes, removedGeneratedMembers, identifierRenames, changes }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Compared {comparedTypes} types, {comparedMethods} methods, {comparedFields} fields; {removed.Count} approved removals; {changes.Count} unexpected differences.");
Environment.ExitCode = changes.Count == 0 ? 0 : 1;
}
catch (Exception exception)
{
    Console.Error.WriteLine(exception);
    if (args.Length >= 4)
        File.WriteAllText(args[3], JsonSerializer.Serialize(new { passed = false, error = exception.ToString() }, new JsonSerializerOptions { WriteIndented = true }));
    Environment.ExitCode = 1;
}

static string Snapshot(MethodDef method, Func<string, string> normalize)
{
    if (!method.HasBody) return "no-body";
    var body = method.Body;
    var indices = body.Instructions.Select((instruction, index) => (instruction, index)).ToDictionary(item => item.instruction, item => item.index);
    int Index(Instruction? instruction) => instruction == null ? -1 : indices[instruction];
    string Operand(object? operand) => operand switch
    {
        null => "",
        Instruction target => "target:" + Index(target),
        IList<Instruction> targets => "targets:" + string.Join(',', targets.Select(Index)),
        Local local => "local:" + local.Index,
        Parameter parameter => "parameter:" + parameter.Index,
        IMemberRef member => normalize(member.FullName),
        _ => JsonSerializer.Serialize(operand.ToString())
    };
    return JsonSerializer.Serialize(new { body.InitLocals, locals = body.Variables.Select(local => normalize(local.Type.FullName)),
        instructions = body.Instructions.Select(instruction => instruction.OpCode.Name + " " + Operand(instruction.Operand)),
        handlers = body.ExceptionHandlers.Select(handler => new { handler.HandlerType, catchType = handler.CatchType == null ? null : normalize(handler.CatchType.FullName),
            tryStart = Index(handler.TryStart), tryEnd = Index(handler.TryEnd), start = Index(handler.HandlerStart),
            end = Index(handler.HandlerEnd), filter = Index(handler.FilterStart) }) });
}

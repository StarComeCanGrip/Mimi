using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
string output = Path.GetFullPath(args[0]);
AssemblyLoadContext.Default.Resolving += (_, name) => File.Exists(Path.Combine(output, name.Name + ".dll"))
    ? AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(output, name.Name + ".dll")) : null;
var app = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(output, "Mimi.dll"));
var security = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(output, "Mimi.Security.dll"));
using var baseline = JsonDocument.Parse(File.ReadAllText(args[1]));
var names = baseline.RootElement.EnumerateArray().Where(d => d.GetProperty("code").GetString() == "CS8851")
    .Select(d => Regex.Match(d.GetProperty("message").GetString()!, "“([^”]+)”").Groups[1].Value).ToHashSet();
var owners = baseline.RootElement.EnumerateArray().Where(d => d.GetProperty("code").GetString() == "CS8851")
    .Select(d => Path.GetFileNameWithoutExtension(d.GetProperty("file").GetString())).ToHashSet();
var observations = new SortedDictionary<string, object>();
int assertions = 0;
void Check(bool result, string label) { assertions++; if (!result) throw new Exception(label); }
var records = app.GetTypes().Concat(security.GetTypes()).Where(t => names.Contains(t.Name)
    && (t.DeclaringType == null || owners.Contains(t.DeclaringType.Name))
    && (t.GetMethod("<Clone>$", All) != null || t.IsValueType && t.GetMethod("Equals", All, [t]) != null)).OrderBy(t => t.FullName).ToArray();
Check(records.Length == 59, "Expected 59 warning record types, found " + records.Length + ": " + string.Join(", ", records.Select(t => t.FullName)));
foreach (var type in records)
{
    object left = RuntimeHelpers.GetUninitializedObject(type);
    object right = RuntimeHelpers.GetUninitializedObject(type);
    var equals = type.GetMethod("Equals", All, [type])!;
    bool Equal(object? a, object? b) => (bool)equals.Invoke(a, [b])!;
    var fields = type.GetFields(All).Where(f => !f.IsStatic).ToArray();
    Check(Equal(left, right), type + ": equal defaults");
    if (!type.IsValueType) Check(!Equal(left, null), type + ": null");
    Check(left.GetHashCode() == right.GetHashCode(), type + ": equal hashes");
    foreach (var field in fields)
    {
        object value = Sample(field.FieldType);
        field.SetValue(right, value);
        Check(!Equal(left, right), type + ": unequal " + field.Name);
        field.SetValue(left, value);
        Check(Equal(left, right), type + ": equal " + field.Name);
        Check(left.GetHashCode() == right.GetHashCode(), type + ": hash " + field.Name);
        if (field.FieldType.IsArray)
        {
            field.SetValue(right, ((Array)value).Clone());
            Check(!Equal(left, right), type + ": array reference equality " + field.Name);
            field.SetValue(right, value);
        }
    }
    // Check the original compiler's hash recurrence, including the large custom Equals type.
    int expectedHash = type.IsValueType ? 0 : type.GetProperty("EqualityContract", All)!.GetValue(left)!.GetHashCode();
    bool first = type.IsValueType;
    foreach (var field in fields)
    {
        var comparer = typeof(EqualityComparer<>).MakeGenericType(field.FieldType);
        object instance = comparer.GetProperty("Default")!.GetValue(null)!;
        int valueHash = (int)comparer.GetMethod("GetHashCode", [field.FieldType])!.Invoke(instance, [field.GetValue(left)])!;
        expectedHash = first ? valueHash : unchecked(expectedHash * -1521134295 + valueHash);
        first = false;
    }
    // Derived records hash the base record's state first; their generated behavior is covered above.
    if (type.BaseType == typeof(object) || type.IsValueType) Check(left.GetHashCode() == expectedHash, type + ": compiler hash recurrence");
    observations[type.FullName!] = fields.Select(f => f.Name).ToArray();
}
foreach (var assembly in new[] { app, security })
{
    var constants = assembly.GetTypes().Single(t => t.Name is "ObfuscationConstantTable" or "ModuleRuntimeData2");
    var singleton = constants.GetFields(All).Single(f => f.IsStatic && f.Name.StartsWith("m_"));
    object table = singleton.GetValue(null)!;
    observations[constants.Name + ".constants"] = constants.GetFields(All).Where(f => !f.IsStatic).ToDictionary(f => f.Name, f => (int)f.GetValue(table)!);
    var runtime = assembly.GetTypes().Single(t => t.Name is "MainObfuscationRuntime" or "SecurityObfuscationRuntime");
    var aesFactory = runtime.GetMethods(All).Single(m => m.ReturnType == typeof(SymmetricAlgorithm) && m.GetParameters().Length == 0 && m.IsAssembly);
    using var aes = (SymmetricAlgorithm)aesFactory.Invoke(null, null)!;
    aes.Key = Enumerable.Range(0, 32).Select(i => (byte)i).ToArray();
    aes.IV = Enumerable.Range(0, 16).Select(i => (byte)(i + 32)).ToArray();
    byte[] plaintext = Enumerable.Range(0, 73).Select(i => (byte)i).ToArray();
    using var encryptor = aes.CreateEncryptor();
    byte[] ciphertext = encryptor.TransformFinalBlock(plaintext, 0, plaintext.Length);
    using var decryptor = aes.CreateDecryptor();
    Check(decryptor.TransformFinalBlock(ciphertext, 0, ciphertext.Length).SequenceEqual(plaintext), runtime.Name + ": AES round trip");
    observations[runtime.Name + ".AES"] = Convert.ToHexString(ciphertext);
    foreach (var method in runtime.GetMethods(All).Where(m => m.Name is "LZ6KDnsXHRw" or "HgAKDYwROs8" or "V5sw8jXKWC" or "KhmKzbXKgh"))
    {
        byte[] result = (byte[])method.Invoke(null, [plaintext])!;
        Check(result.SequenceEqual(MD5.HashData(plaintext)), runtime.Name + ": MD5 " + method.Name);
        observations[runtime.Name + ".MD5." + method.Name] = Convert.ToHexString(result);
    }
}
foreach (string name in new[] { "MxClient.Core.Net.CacheProbe+NativeFileTime", "MxClient.Core.Net.CacheProbe+InternetCacheEntryInfo", "MxClient.UI.GameForm+NativeRectangle" })
{
    var type = app.GetType(name, true)!;
    observations[name + ".layout"] = new { size = Marshal.SizeOf(type), offsets = type.GetFields(All).Where(f => !f.IsStatic).ToDictionary(f => f.Name, f => Marshal.OffsetOf(type, f.Name).ToInt64()) };
}
File.WriteAllText(args[2], JsonSerializer.Serialize(new { assertions, records = records.Length, observations }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Passed {assertions} assertions across {records.Length} records, crypto factories, and native layouts.");

static object Sample(Type type)
{
    if (Nullable.GetUnderlyingType(type) is { } underlying) return Sample(underlying);
    if (type == typeof(string)) return "warning-check";
    if (type == typeof(bool)) return true;
    if (type == typeof(DateTime)) return new DateTime(2026, 11, 30);
    if (type == typeof(DateTimeOffset)) return new DateTimeOffset(2026, 11, 30, 0, 0, 0, TimeSpan.Zero);
    if (type.IsEnum) return Enum.ToObject(type, 1);
    if (type.IsPrimitive || type == typeof(decimal)) return Convert.ChangeType(1, type);
    if (type.IsArray) return Array.CreateInstance(type.GetElementType()!, 1);
    object value = RuntimeHelpers.GetUninitializedObject(type);
    if (type.IsValueType)
    {
        var field = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).First();
        field.SetValue(value, Sample(field.FieldType));
    }
    return value;
}

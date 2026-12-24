using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

if (args is ["--self-test", var testReport])
{
    SelfTests.Run(testReport);
    return;
}
if (args.Length != 4)
    throw new ArgumentException("Usage: RemoveDeadStateLocals <msbuild-inputs.json> <project-root> <staged-project-root> <report.json>");

using var inputs = JsonDocument.Parse(File.ReadAllText(args[0]));
var properties = inputs.RootElement.GetProperty("Properties");
var items = inputs.RootElement.GetProperty("Items");
string projectRoot = Path.GetFullPath(args[1]);
string outputRoot = Path.GetFullPath(args[2]);
if (projectRoot.Equals(outputRoot, StringComparison.OrdinalIgnoreCase))
    throw new ArgumentException("Write to an isolated project copy, not the input project.");
var parseOptions = new CSharpParseOptions(LanguageVersion.CSharp12,
    preprocessorSymbols: properties.GetProperty("DefineConstants").GetString()!.Split(';', StringSplitOptions.RemoveEmptyEntries));
var trees = items.GetProperty("Compile").EnumerateArray().Select(item =>
{
    string path = item.GetProperty("FullPath").GetString()!;
    return CSharpSyntaxTree.ParseText(File.ReadAllText(path), parseOptions, path, Encoding.UTF8);
}).ToArray();
var references = items.GetProperty("ReferencePath").EnumerateArray()
    .Select(item => MetadataReference.CreateFromFile(item.GetProperty("FullPath").GetString()!));
var outputKind = properties.GetProperty("OutputType").GetString() switch
{
    "WinExe" => OutputKind.WindowsApplication,
    "Exe" => OutputKind.ConsoleApplication,
    "Library" => OutputKind.DynamicallyLinkedLibrary,
    var value => throw new ArgumentException("Unsupported project output type: " + value)
};
string? startupObject = properties.GetProperty("StartupObject").GetString();
var options = new CSharpCompilationOptions(outputKind,
    mainTypeName: string.IsNullOrEmpty(startupObject) ? null : startupObject,
    optimizationLevel: bool.Parse(properties.GetProperty("Optimize").GetString()!) ? OptimizationLevel.Release : OptimizationLevel.Debug,
    allowUnsafe: bool.Parse(properties.GetProperty("AllowUnsafeBlocks").GetString()!),
    checkOverflow: bool.Parse(properties.GetProperty("CheckForOverflowUnderflow").GetString()!),
    platform: Platform.X64);
var compilation = CSharpCompilation.Create(properties.GetProperty("AssemblyName").GetString(), trees, references, options);
var beforeDiagnostics = compilation.GetDiagnostics();
RequireNoErrors(beforeDiagnostics, "input");
var transformed = compilation;
var changes = new List<object>();
var skipped = new Dictionary<string, int>();
var pending = new List<(string Path, byte[] Before, byte[] After)>();
int variables = 0, statements = 0, semicolons = 0;
foreach (var tree in trees)
{
    var result = DeadStateLocals.Rewrite(compilation.GetSemanticModel(tree),
        beforeDiagnostics.Where(d => d.Location.SourceTree == tree));
    foreach (var reason in result.Skipped)
        skipped[reason.Key] = skipped.GetValueOrDefault(reason.Key) + reason.Value;
    if (result.Variables.Count == 0) continue;
    string relative = Path.GetRelativePath(projectRoot, tree.FilePath);
    if (relative.StartsWith("..") || Path.IsPathRooted(relative))
        throw new InvalidOperationException("Compile input is outside project: " + tree.FilePath);
    string target = Path.Combine(outputRoot, relative);
    byte[] original = File.ReadAllBytes(tree.FilePath);
    if (!File.ReadAllBytes(target).SequenceEqual(original))
        throw new InvalidOperationException("Staged input differs from original: " + target);
    // Retain each file's BOM and line endings; text edits touch only approved statements.
    bool bom = original.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf });
    var encoding = new UTF8Encoding(bom, throwOnInvalidBytes: true);
    string before = File.ReadAllText(tree.FilePath, encoding);
    byte[] after = encoding.GetPreamble().Concat(encoding.GetBytes(result.Text)).ToArray();
    pending.Add((target, original, after));
    changes.Add(new
    {
        file = relative.Replace('\\', '/'),
        beforeSha256 = Hash(original), afterSha256 = Hash(after),
        beforeLines = LineCount(before), afterLines = LineCount(result.Text),
        variables = result.Variables, removedStatements = result.RemovedStatements,
        retainedEmptyStatements = result.RetainedEmptyStatements
    });
    variables += result.Variables.Count;
    statements += result.RemovedStatements;
    semicolons += result.RetainedEmptyStatements;
    transformed = transformed.ReplaceSyntaxTree(tree, tree.WithChangedText(Microsoft.CodeAnalysis.Text.SourceText.From(result.Text, Encoding.UTF8)));
}
var afterDiagnostics = transformed.GetDiagnostics();
RequireNoErrors(afterDiagnostics, "rewritten");
// Validate every staged target again before the first write.
foreach (var item in pending)
    if (!File.ReadAllBytes(item.Path).SequenceEqual(item.Before)) throw new InvalidOperationException("Staged source drift: " + item.Path);
foreach (var item in pending) File.WriteAllBytes(item.Path, item.After);
foreach (var item in pending)
    if (!File.ReadAllBytes(item.Path).SequenceEqual(item.After)) throw new InvalidOperationException("Read-back mismatch: " + item.Path);
var report = new
{
    status = "staged-semantic-checks-passed", sourceRoot = projectRoot, stagedRoot = outputRoot,
    compileInputs = trees.Length, referenceInputs = compilation.References.Count(),
    inputErrors = 0, rewrittenErrors = 0,
    inputWarnings = Warnings(beforeDiagnostics), rewrittenWarnings = Warnings(afterDiagnostics),
    removedVariables = variables, removedStatements = statements, retainedEmptyStatements = semicolons,
    skipped, files = changes
};
File.WriteAllText(args[3], JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }), new UTF8Encoding(false));
Console.WriteLine($"Staged {variables} dead Int32 locals, {statements} statements in {pending.Count} files; kept {semicolons} necessary empty statements. Both semantic compilations have zero errors.");

static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
static int LineCount(string text) => text.Length == 0 ? 0 : text.Count(c => c == '\n') + (text.EndsWith('\n') ? 0 : 1);
static Dictionary<string, int> Warnings(IEnumerable<Diagnostic> diagnostics) => diagnostics
    .Where(d => d.Severity == DiagnosticSeverity.Warning).GroupBy(d => d.Id).ToDictionary(g => g.Key, g => g.Count());
static void RequireNoErrors(IEnumerable<Diagnostic> diagnostics, string label)
{
    var errors = diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
    if (errors.Length > 0) throw new InvalidOperationException($"{label}: {errors.Length} compilation errors\n" + string.Join("\n", errors.Take(15).Select(d => d.ToString())));
}

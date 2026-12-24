using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

if (args.Length != 5) throw new ArgumentException("Usage: StageRecoveredTypes <original-root> <recovered-root> <isolated-root> <candidate-list.json> <report.json>");
string originalRoot = Path.GetFullPath(args[0]), recoveredRoot = Path.GetFullPath(args[1]), stagedRoot = Path.GetFullPath(args[2]);
if (originalRoot.Equals(stagedRoot, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Write an isolated stage first.");
using var candidates = JsonDocument.Parse(File.ReadAllText(args[3]));
var changed = new List<object>();
var skipped = new List<object>();
var options = new CSharpParseOptions(LanguageVersion.CSharp12, preprocessorSymbols: ["DEBUG", "TRACE"]);
var generatedComments = new HashSet<string>(StringComparer.Ordinal)
{
    "//ILSpy generated this explicit interface implementation from .override directive in MoveNext",
    "//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine",
    "/*cast due to constrained. prefix*/",
    "// Could not convert BlockContainer to single expression",
    "//try-fault",
    "//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()",
    "//yield-return decompiler failed: Unable to find new state assignment for yield return",
    "//yield-return decompiler failed: Unable to find 'return true' for yield return"
};
foreach (var item in candidates.RootElement.GetProperty("allReducedCandidates").EnumerateArray())
{
    string file = item.GetProperty("file").GetString()!;
    if (file.Contains("/Deobfuscation/")) { skipped.Add(new { file, reason = "runtime infrastructure reviewed separately" }); continue; }
    string original = File.ReadAllText(Path.Combine(originalRoot, file));
    string candidate = File.ReadAllText(Path.Combine(recoveredRoot, file));
    var oldSyntax = CSharpSyntaxTree.ParseText(original, options).GetCompilationUnitRoot();
    var newSyntax = CSharpSyntaxTree.ParseText(candidate, options).GetCompilationUnitRoot();
    var errors = newSyntax.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).ToArray();
    if (errors.Length != 0) { skipped.Add(new { file, reason = "decompiler syntax errors", errors = errors.Take(3).Select(error => error.ToString()).ToArray() }); continue; }
    if (oldSyntax.ContainsDirectives || oldSyntax.DescendantNodes().OfType<TypeDeclarationSyntax>().Any(type => type.Modifiers.Any(SyntaxKind.PartialKeyword)))
    { skipped.Add(new { file, reason = "conditional or partial source must be restored member by member" }); continue; }
    if (oldSyntax.DescendantTrivia().Any(trivia => (trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
        || trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
        && !generatedComments.Contains(trivia.ToString().Trim())))
    { skipped.Add(new { file, reason = "preserve existing comments with their source context" }); continue; }
    int oldGotos = oldSyntax.DescendantNodes().OfType<GotoStatementSyntax>().Count();
    int newGotos = newSyntax.DescendantNodes().OfType<GotoStatementSyntax>().Count();
    if (newGotos >= oldGotos) { skipped.Add(new { file, reason = "no control-flow reduction" }); continue; }
    string[] RootTypes(CompilationUnitSyntax syntax) => syntax.DescendantNodes().OfType<BaseTypeDeclarationSyntax>()
        .Where(type => !type.Ancestors().OfType<BaseTypeDeclarationSyntax>().Any()).Select(type => type.Identifier.ValueText).Order().ToArray();
    if (!RootTypes(oldSyntax).SequenceEqual(RootTypes(newSyntax))) throw new InvalidOperationException("Top-level type mismatch: " + file);
    File.WriteAllText(Path.Combine(stagedRoot, file), candidate, new System.Text.UTF8Encoding(false));
    changed.Add(new { file, oldLines = original.Split('\n').Length, newLines = candidate.Split('\n').Length, oldGotos, newGotos,
        originalSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(originalRoot, file)))),
        stagedSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(stagedRoot, file)))) });
}
File.WriteAllText(args[4], JsonSerializer.Serialize(new { status = "isolated-stage-not-applied", files = changed, skipped }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Staged {changed.Count} types; {skipped.Count} need separate recovery. Build and compare before applying.");

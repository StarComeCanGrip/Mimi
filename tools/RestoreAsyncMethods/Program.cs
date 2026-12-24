using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

if (args.Length != 4) throw new ArgumentException("Usage: RestoreAsyncMethods <original.cs> <recovered.cs> <staged.cs> <report.json>");
if (Path.GetFullPath(args[0]).Equals(Path.GetFullPath(args[2]), StringComparison.OrdinalIgnoreCase))
    throw new ArgumentException("Write the result to an isolated stage before validating it.");
var options = new CSharpParseOptions(LanguageVersion.CSharp12, preprocessorSymbols: ["DEBUG", "TRACE"]);
var original = CSharpSyntaxTree.ParseText(File.ReadAllText(args[0]), options).GetCompilationUnitRoot();
string recoveredText = File.ReadAllText(args[1]);
string Key(MethodDeclarationSyntax method) => string.Join(".", method.Ancestors().OfType<TypeDeclarationSyntax>().Reverse().Select(type => type.Identifier.ValueText))
    + "." + method.Identifier.ValueText + ":" + method.ParameterList.Parameters.Count;
// ILSpy may emit invalid unsafe expressions in other members. Parse each candidate
// member independently, so those errors cannot distort the containing type tree.
var candidates = new Dictionary<string, MethodDeclarationSyntax>();
foreach (Match start in Regex.Matches(recoveredText, @"(?m)^\t(?:public|private|internal|protected) [^\r\n]*\basync\b[^\r\n]*\r?\n\t\{"))
{
    int end = recoveredText.IndexOf("\n\t}", start.Index + start.Length, StringComparison.Ordinal);
    if (end < 0) continue;
    var member = SyntaxFactory.ParseMemberDeclaration(recoveredText[start.Index..(end + 3)], options: options) as MethodDeclarationSyntax;
    if (member == null || member.GetDiagnostics().Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
        || member.Modifiers.Any(SyntaxKind.UnsafeKeyword) || member.DescendantNodes().OfType<GotoStatementSyntax>().Any()) continue;
    candidates.Add("GameForm." + member.Identifier.ValueText + ":" + member.ParameterList.Parameters.Count, member);
}
var replacements = new Dictionary<MethodDeclarationSyntax, MethodDeclarationSyntax>();
var removed = new HashSet<TypeDeclarationSyntax>();
var changes = new List<object>();
var skipped = new List<object>();
var diagnostics = new { originalErrors = original.GetDiagnostics().Where(item => item.Severity == DiagnosticSeverity.Error).Take(5).Select(item => item.ToString()).ToArray(),
    candidateKeys = candidates.Keys.ToArray(),
    wrapperKeys = original.DescendantNodes().OfType<MethodDeclarationSyntax>().Where(method => method.AttributeLists.ToString().Contains("AsyncStateMachine")).Select(Key).Take(5).ToArray() };
foreach (var wrapper in original.DescendantNodes().OfType<MethodDeclarationSyntax>())
{
    // Start with the main window's own methods; nested session/closure types are
    // restored separately so their cross-references can be audited as a unit.
    if (wrapper.Parent is not TypeDeclarationSyntax owner || owner.Identifier.ValueText != "GameForm") continue;
    var attribute = wrapper.AttributeLists.SelectMany(list => list.Attributes).FirstOrDefault(attribute => attribute.Name.ToString() == "AsyncStateMachine");
    var machineName = attribute?.ArgumentList?.Arguments.Single().Expression as TypeOfExpressionSyntax;
    if (machineName == null || !candidates.TryGetValue(Key(wrapper), out var candidate)) continue;
    var machine = owner.Members.OfType<TypeDeclarationSyntax>().Single(type => type.Identifier.ValueText == machineName.Type.ToString());
    var outsideReferences = original.DescendantTokens().Where(token => token.IsKind(SyntaxKind.IdentifierToken)
        && token.ValueText == machine.Identifier.ValueText && !machine.FullSpan.Contains(token.Span) && !wrapper.FullSpan.Contains(token.Span));
    if (outsideReferences.Any()) { skipped.Add(new { method = Key(wrapper), reason = "state machine referenced outside wrapper", references = outsideReferences.Select(token => token.Parent?.ToString()).ToArray() }); continue; }
    if (!wrapper.ParameterList.Parameters.Select(parameter => parameter.Identifier.ValueText)
        .SequenceEqual(candidate.ParameterList.Parameters.Select(parameter => parameter.Identifier.ValueText))) { skipped.Add(new { method = Key(wrapper), reason = "parameter names differ", before = wrapper.ParameterList.ToString(), after = candidate.ParameterList.ToString() }); continue; }
    if (!owner.Members.OfType<ConstructorDeclarationSyntax>().Any(constructor => constructor.Modifiers.Any(SyntaxKind.StaticKeyword)
        && constructor.ToString().Contains("MainObfuscationRuntime.y9vKDXS2hFZ()"))) { skipped.Add(new { method = Key(wrapper), reason = "parent initialization differs" }); continue; }
    replacements.Add(wrapper, candidate.WithLeadingTrivia(wrapper.GetLeadingTrivia()).WithTrailingTrivia(wrapper.GetTrailingTrivia()));
    removed.Add(machine);
    changes.Add(new { method = Key(wrapper), stateMachine = machine.Identifier.ValueText,
        oldLines = wrapper.ToFullString().Split('\n').Length + machine.ToFullString().Split('\n').Length,
        newLines = candidate.ToFullString().Split('\n').Length });
}
var result = (CompilationUnitSyntax)new Restore(replacements, removed).Visit(original)!;
if (result.GetDiagnostics().Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error))
    throw new InvalidOperationException("Async rewrite contains syntax errors.");
File.WriteAllText(args[2], result.ToFullString(), new UTF8Encoding(false));
File.WriteAllText(args[3], JsonSerializer.Serialize(new { status = "staged-not-yet-validated", methods = changes.Count, candidateCount = candidates.Count, changes, skipped, diagnostics }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Restored {changes.Count} main-window methods to async/await in the isolated stage.");

internal sealed class Restore(Dictionary<MethodDeclarationSyntax, MethodDeclarationSyntax> replacements, HashSet<TypeDeclarationSyntax> removed) : CSharpSyntaxRewriter
{
    public override SyntaxNode? VisitMethodDeclaration(MethodDeclarationSyntax node) => replacements.TryGetValue(node, out var replacement) ? replacement : base.VisitMethodDeclaration(node);
    public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node) => removed.Contains(node) ? null : base.VisitStructDeclaration(node);
    public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node) => removed.Contains(node) ? null : base.VisitClassDeclaration(node);
}

using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

if (args.Length != 3 || args[2] is not ("scan" or "apply"))
    throw new ArgumentException("Usage: RemoveUnusedScaffolding <source-root> <report.json> <scan|apply>");
string rootPath = Path.GetFullPath(args[0]);
var files = Directory.EnumerateFiles(rootPath, "*.cs", SearchOption.AllDirectories)
    .Where(path => !Path.GetRelativePath(rootPath, path).Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj")).ToArray();
var parsed = new Dictionary<string, CompilationUnitSyntax>();
var references = new Dictionary<string, int>();
var occurrences = new Dictionary<string, int>();
var options = new CSharpParseOptions(LanguageVersion.CSharp12, preprocessorSymbols: ["DEBUG", "TRACE"]);
foreach (string file in files)
{
    string source = File.ReadAllText(file);
    var syntax = CSharpSyntaxTree.ParseText(source, options).GetCompilationUnitRoot();
    if (syntax.GetDiagnostics().Any(item => item.Severity == DiagnosticSeverity.Error))
        throw new InvalidOperationException("Source must parse before analysis: " + file);
    parsed.Add(file, syntax);
    foreach (var token in syntax.DescendantTokens().Where(token => token.IsKind(SyntaxKind.IdentifierToken)))
        references[token.ValueText] = references.GetValueOrDefault(token.ValueText) + 1;
    // Include strings, comments, and disabled #if text. A textual mention is enough
    // to retain a member, even when the C# compiler does not see it as a reference.
    foreach (Match match in Regex.Matches(source, @"\b[A-Za-z_][A-Za-z_0-9]*\b"))
        occurrences[match.Value] = occurrences.GetValueOrDefault(match.Value) + 1;
}

var reports = new List<object>();
var pending = new Dictionary<string, string>();
int removedGroups = 0, removedMethods = 0, removedLines = 0;
foreach (var (file, syntax) in parsed)
{
    if (file.Contains(Path.DirectorySeparatorChar + "Deobfuscation" + Path.DirectorySeparatorChar)) continue;
    var remove = new HashSet<MemberDeclarationSyntax>();
    var groups = new List<object>();
    foreach (var type in syntax.DescendantNodes().OfType<TypeDeclarationSyntax>())
    {
        foreach (var field in type.Members.OfType<FieldDeclarationSyntax>())
        {
            if (!field.Modifiers.Any(SyntaxKind.StaticKeyword) || field.Modifiers.Any(SyntaxKind.PublicKeyword)
                || field.AttributeLists.Count != 0 || field.Declaration.Variables.Count != 1) continue;
            string fieldType = field.Declaration.Type.ToString();
            if (fieldType.TrimEnd('?') != "object" && fieldType.TrimEnd('?') != type.Identifier.ValueText) continue;
            var variable = field.Declaration.Variables.Single();
            string name = variable.Identifier.ValueText;
            if (variable.Initializer != null || !Regex.IsMatch(name, @"^[A-Za-z][A-Za-z0-9]{15,}$")) continue;
            var getters = type.Members.OfType<MethodDeclarationSyntax>().Where(method =>
                method.Modifiers.Any(SyntaxKind.StaticKeyword) && !method.Modifiers.Any(SyntaxKind.PublicKeyword)
                && method.AttributeLists.Count == 0 && method.ParameterList.Parameters.Count == 0
                && method.TypeParameterList == null && method.Body?.Statements.Count == 1
                && method.Body.Statements[0] is ReturnStatementSyntax returned
                && (returned.Expression is IdentifierNameSyntax identifier && identifier.Identifier.ValueText == name
                    || returned.Expression is BinaryExpressionSyntax binary && binary.IsKind(SyntaxKind.EqualsExpression)
                    && UnwrapObjectCast(binary.Left) is IdentifierNameSyntax left && left.Identifier.ValueText == name
                    && binary.Right.IsKind(SyntaxKind.NullLiteralExpression))).ToArray();
            if (getters.Length != 2 || getters.Any(method => !Regex.IsMatch(method.Identifier.ValueText, @"^[A-Za-z][A-Za-z0-9]{15,}$"))) continue;
            var members = getters.Cast<MemberDeclarationSyntax>().Prepend(field).ToArray();
            string[] names = getters.Select(method => method.Identifier.ValueText).Prepend(name).ToArray();
            if (names.Any(memberName =>
            {
                int inside = members.Sum(member => member.DescendantTokens().Count(token => token.IsKind(SyntaxKind.IdentifierToken) && token.ValueText == memberName));
                return references.GetValueOrDefault(memberName) != inside || occurrences.GetValueOrDefault(memberName) != inside;
            })) continue;
            foreach (var member in members) remove.Add(member);
            groups.Add(new { type = string.Join('.', type.AncestorsAndSelf().OfType<TypeDeclarationSyntax>().Reverse().Select(item => item.Identifier.ValueText)),
                metadataType = string.Join('.', type.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().Reverse().Select(item => item.Name.ToString())) + "."
                    + string.Join('+', type.AncestorsAndSelf().OfType<TypeDeclarationSyntax>().Reverse().Select(item => item.Identifier.ValueText
                        + (item.TypeParameterList is { Parameters.Count: > 0 } parameters ? "`" + parameters.Parameters.Count : ""))),
                field = name, methods = getters.Select(method => method.Identifier.ValueText).ToArray(),
                fieldHasInitializer = false, referencesOutsideGroup = 0, textualReferencesOutsideGroup = 0 });
            removedGroups++;
            removedMethods += getters.Length;
        }
    }
    if (remove.Count == 0) continue;
    string original = syntax.ToFullString();
    string result = syntax.RemoveNodes(remove, SyntaxRemoveOptions.KeepNoTrivia)!.ToFullString();
    if (CSharpSyntaxTree.ParseText(result, options).GetDiagnostics().Any(item => item.Severity == DiagnosticSeverity.Error))
        throw new InvalidOperationException("Removal broke source parsing: " + file);
    int lines = original.Split('\n').Length - result.Split('\n').Length;
    removedLines += lines;
    pending.Add(file, result);
    reports.Add(new { file = Path.GetRelativePath(rootPath, file), removedLines = lines,
        beforeSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))),
        afterSha256 = Convert.ToHexString(SHA256.HashData(new UTF8Encoding(false).GetBytes(result))), groups });
}
if (args[2] == "apply")
    foreach (var (file, source) in pending) File.WriteAllText(file, source, new UTF8Encoding(false));
File.WriteAllText(args[1], JsonSerializer.Serialize(new { mode = args[2], removedGroups, removedMethods, removedLines,
    changedFiles = pending.Count, retainsTypeInitializers = true, excludesObfuscationRuntime = true, files = reports }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"{args[2]}: {removedGroups} unused sentinel groups, {removedMethods} methods, {removedLines} lines in {pending.Count} files.");

static ExpressionSyntax UnwrapObjectCast(ExpressionSyntax expression)
{
    while (expression is ParenthesizedExpressionSyntax parenthesized) expression = parenthesized.Expression;
    if (expression is CastExpressionSyntax { Type: PredefinedTypeSyntax type } cast && type.Keyword.IsKind(SyntaxKind.ObjectKeyword))
        return UnwrapObjectCast(cast.Expression);
    return expression;
}

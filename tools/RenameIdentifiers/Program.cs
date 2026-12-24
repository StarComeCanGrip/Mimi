using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

if (args.Length != 3) throw new ArgumentException("Usage: RenameIdentifiers <source-root> <unique-name-map.json> <report.json>");
var names = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(args[1]))!;
if (names.Values.Distinct().Count() != names.Count || names.Any(pair => !SyntaxFacts.IsValidIdentifier(pair.Key) || !SyntaxFacts.IsValidIdentifier(pair.Value)))
    throw new ArgumentException("The map must contain distinct valid identifiers.");
var changes = new List<object>();
var pending = new Dictionary<string, string>();
int count = 0;
foreach (string path in Directory.EnumerateFiles(args[0], "*.cs", SearchOption.AllDirectories))
{
    if (Path.GetRelativePath(args[0], path).Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj")) continue;
    string original = File.ReadAllText(path);
    if (!names.Keys.Any(original.Contains)) continue;
    var root = CSharpSyntaxTree.ParseText(original, new CSharpParseOptions(LanguageVersion.CSharp12, preprocessorSymbols: ["DEBUG", "TRACE"])).GetRoot();
    if (root.GetDiagnostics().Any(item => item.Severity == DiagnosticSeverity.Error)) throw new InvalidOperationException("Parse errors: " + path);
    var tokens = root.DescendantTokens().Where(token => token.IsKind(SyntaxKind.IdentifierToken) && names.ContainsKey(token.ValueText)).ToArray();
    if (tokens.Length == 0) continue;
    var result = root.ReplaceTokens(tokens, (token, _) => SyntaxFactory.Identifier(token.LeadingTrivia, names[token.ValueText], token.TrailingTrivia));
    pending.Add(path, result.ToFullString());
    count += tokens.Length;
    changes.Add(new { file = Path.GetRelativePath(args[0], path), tokens = tokens.Length });
}
foreach (var item in pending) File.WriteAllText(item.Key, item.Value, new UTF8Encoding(false));
File.WriteAllText(args[2], JsonSerializer.Serialize(new { count, names, changes }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Renamed {count} identifier tokens in {pending.Count} files. Strings and comments preserved.");

using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

try
{
    if (args.Length != 4) throw new ArgumentException("Usage: RepairRecoveredMembers <original-root> <isolated-root> <build.log> <report.json>");
    string originalRoot = Path.GetFullPath(args[0]), stagedRoot = Path.GetFullPath(args[1]);
    if (originalRoot.Equals(stagedRoot, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Repair an isolated stage.");
    var diagnostics = Regex.Matches(File.ReadAllText(args[2]), @"(?m)^(.+?\.cs)\((\d+),\d+\): error (CS\d+):")
        .Select(match => (File: match.Groups[1].Value, Line: int.Parse(match.Groups[2].Value), Code: match.Groups[3].Value)).Distinct().ToArray();
    var repairs = new List<object>();
    var pending = new Dictionary<string, string>();
    foreach (var group in diagnostics.GroupBy(item => item.File))
    {
        string file = Path.GetFullPath(group.Key);
        string relative = Path.GetRelativePath(stagedRoot, file);
        if (relative.StartsWith("..")) throw new ArgumentException("Diagnostics must belong to the isolated source root.");
        string source = File.ReadAllText(file);
        var tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.CSharp12, preprocessorSymbols: ["DEBUG", "TRACE"]));
        var syntax = tree.GetCompilationUnitRoot();
        var original = CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(originalRoot, relative))).GetCompilationUnitRoot();
        string Key(BaseMethodDeclarationSyntax method) => string.Join('.', method.Ancestors().OfType<TypeDeclarationSyntax>().Reverse().Select(type => type.Identifier.ValueText))
            + "." + (method is MethodDeclarationSyntax m ? m.ExplicitInterfaceSpecifier?.ToString() + m.Identifier.ValueText : ".ctor") + ":" + method.ParameterList.ToString();
        var restore = new Dictionary<BaseMethodDeclarationSyntax, BaseMethodDeclarationSyntax>();
        foreach (var error in group)
        {
            int position = tree.GetText().Lines[error.Line - 1].Start;
            var token = syntax.FindToken(position + tree.GetText().Lines[error.Line - 1].ToString().TakeWhile(char.IsWhiteSpace).Count());
            var method = token.Parent!.AncestorsAndSelf().OfType<BaseMethodDeclarationSyntax>().FirstOrDefault();
            if (method == null) throw new InvalidOperationException("Error is outside a method: " + error);
            if (restore.ContainsKey(method)) continue;
            var candidates = original.DescendantNodes().OfType<BaseMethodDeclarationSyntax>().Where(item => Key(item) == Key(method)).ToArray();
            if (candidates.Length != 1) throw new InvalidOperationException("Cannot uniquely match original member: " + Key(method));
            restore.Add(method, candidates[0]);
            repairs.Add(new { file = relative, method = Key(method), error.Code, action = "retained original member; remaining recovered members preserved" });
        }
        string result = syntax.ReplaceNodes(restore.Keys, (node, _) => restore[node]).ToFullString();
        pending.Add(file, result);
    }
    foreach (var (file, source) in pending) File.WriteAllText(file, source, new UTF8Encoding(false));
    File.WriteAllText(args[3], JsonSerializer.Serialize(repairs, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine($"Retained {repairs.Count} original methods in the isolated stage; other restored members kept.");
}
catch (Exception error) when (error is InvalidOperationException or ArgumentException)
{
    Console.Error.WriteLine(error.Message);
    Environment.ExitCode = 2;
}

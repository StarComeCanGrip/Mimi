using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

if (args.Length != 3) throw new ArgumentException("Usage: RestoreMemberSyntax <source-root> <reviewed-map.json> <report.json>");
var map = JsonSerializer.Deserialize<MemberMap>(File.ReadAllText(args[1]))!;
var rewrites = new List<object>();
var pending = new Dictionary<string, string>();
var options = new CSharpParseOptions(LanguageVersion.CSharp12, preprocessorSymbols: ["DEBUG", "TRACE"]);
foreach (string file in Directory.EnumerateFiles(args[0], "*.cs", SearchOption.AllDirectories))
{
    if (Path.GetRelativePath(args[0], file).Split(Path.DirectorySeparatorChar).Any(p => p is "bin" or "obj")) continue;
    string source = File.ReadAllText(file);
    if (!map.Names.Keys.Concat(map.Access.Keys).Any(source.Contains)) continue;
    var syntax = CSharpSyntaxTree.ParseText(source, options).GetRoot();
    if (syntax.ContainsDiagnostics && syntax.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error))
        throw new InvalidOperationException("Input parse errors: " + file);
    var rewriter = new MemberRewriter(map);
    string updated = rewriter.Visit(syntax)!.ToFullString();
    if (updated == source) continue;
    if (CSharpSyntaxTree.ParseText(updated, options).GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error))
        throw new InvalidOperationException("Output parse errors: " + file);
    pending.Add(file, updated);
    rewrites.Add(new { file = Path.GetRelativePath(args[0], file), rewriter.Tokens, rewriter.Accesses });
}
foreach (var (file, source) in pending) File.WriteAllText(file, source, new UTF8Encoding(false));
File.WriteAllText(args[2], JsonSerializer.Serialize(new { files = rewrites }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Restored member syntax in {pending.Count} files; strings and comments preserved.");

internal sealed record AccessRule(string Name, string Kind);
internal sealed record MemberMap(Dictionary<string, string> Names, Dictionary<string, AccessRule> Access);
internal sealed class MemberRewriter(MemberMap map) : CSharpSyntaxRewriter
{
    public int Tokens { get; private set; }
    public int Accesses { get; private set; }
    public override SyntaxToken VisitToken(SyntaxToken token)
    {
        if (!token.IsKind(SyntaxKind.IdentifierToken) || !map.Names.TryGetValue(token.ValueText, out var name)) return base.VisitToken(token);
        Tokens++;
        return SyntaxFactory.Identifier(token.LeadingTrivia, name, token.TrailingTrivia);
    }
    public override SyntaxNode? VisitInvocationExpression(InvocationExpressionSyntax node)
    {
        string? name = node.Expression switch
        {
            MemberAccessExpressionSyntax member => member.Name.Identifier.ValueText,
            MemberBindingExpressionSyntax member => member.Name.Identifier.ValueText,
            IdentifierNameSyntax identifier => identifier.Identifier.ValueText,
            _ => null
        };
        var visited = (InvocationExpressionSyntax)base.VisitInvocationExpression(node)!;
        if (name == null || !map.Access.TryGetValue(name, out var rule)) return visited;
        int count = rule.Kind == "get" ? 0 : 1;
        if (visited.ArgumentList.Arguments.Count != count) throw new InvalidOperationException("Unexpected argument count: " + name);
        ExpressionSyntax target = visited.Expression switch
        {
            MemberAccessExpressionSyntax member => member.WithName(SyntaxFactory.IdentifierName(rule.Name).WithTriviaFrom(member.Name)),
            MemberBindingExpressionSyntax member => member.WithName(SyntaxFactory.IdentifierName(rule.Name).WithTriviaFrom(member.Name)),
            IdentifierNameSyntax identifier => SyntaxFactory.IdentifierName(rule.Name).WithTriviaFrom(identifier),
            _ => throw new InvalidOperationException("Unsupported member: " + name)
        };
        Accesses++;
        if (rule.Kind == "get") return target.WithTriviaFrom(node);
        if (node.Parent is not ExpressionStatementSyntax || target is MemberBindingExpressionSyntax)
            throw new InvalidOperationException("Only direct statement setters/subscriptions are supported: " + name);
        SyntaxKind kind = rule.Kind switch
        {
            "set" => SyntaxKind.SimpleAssignmentExpression,
            "add" => SyntaxKind.AddAssignmentExpression,
            "remove" => SyntaxKind.SubtractAssignmentExpression,
            _ => throw new InvalidOperationException("Unknown operation: " + rule.Kind)
        };
        return SyntaxFactory.AssignmentExpression(kind, target.WithTrailingTrivia(SyntaxFactory.Space),
            visited.ArgumentList.Arguments[0].Expression.WithLeadingTrivia(SyntaxFactory.Space)).WithTriviaFrom(node);
    }
}

using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

if (args.Length != 1) throw new ArgumentException("Expected a source directory");
Console.OutputEncoding = new UTF8Encoding(false);
foreach (var file in Directory.EnumerateFiles(args[0], "*.cs", SearchOption.AllDirectories).Order())
{
    if (file.Split(Path.DirectorySeparatorChar).Any(part => part is "obj" or "bin")) continue;
    var source = File.ReadAllText(file);
    if (!source.Contains("goto IL_") && !source.Contains("goto end_IL_")) continue;
    var root = ParseCompilationUnit(source);
    if (root.ContainsDiagnostics) continue;
    var bodies = root.DescendantNodes().OfType<BlockSyntax>()
        .Where(body => body.Parent is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax);
    var updated = root.ReplaceNodes(bodies, (_, body) => Recovery.Simplify(body));
    if (updated == root) continue;
    var text = updated.ToFullString();
    if (source == text) continue;
    if (!ParseCompilationUnit(text).IsEquivalentTo(updated)) throw new InvalidDataException(file);
    Console.WriteLine(JsonSerializer.Serialize(new { file, text }));
}

sealed class Recovery : CSharpSyntaxRewriter
{
    readonly HashSet<string> targets;
    readonly HashSet<string> integers;
    readonly HashSet<string> writeOnly;

    Recovery(BlockSyntax body)
    {
        var nodes = body.DescendantNodes().ToArray();
        targets = nodes.OfType<GotoStatementSyntax>().Select(Target).ToHashSet();
        integers = nodes.OfType<VariableDeclaratorSyntax>()
            .Where(variable => variable.Parent is VariableDeclarationSyntax { Type: PredefinedTypeSyntax type, Parent: LocalDeclarationStatementSyntax } &&
                type.Keyword.IsKind(SyntaxKind.IntKeyword) && variable.Identifier.Text.StartsWith("num", StringComparison.Ordinal))
            .Select(variable => variable.Identifier.Text).ToHashSet();
        writeOnly = new HashSet<string>(integers);
        foreach (var name in nodes.OfType<IdentifierNameSyntax>())
        {
            if (name.Parent is AssignmentExpressionSyntax assignment && assignment.Left == name &&
                assignment.Parent is ExpressionStatementSyntax { Parent: BlockSyntax } && ConstantStore(assignment.Parent) != null) continue;
            writeOnly.Remove(name.Identifier.Text);
        }
    }

    internal static BlockSyntax Simplify(BlockSyntax body)
    {
        if (!body.DescendantNodes().OfType<GotoStatementSyntax>().Any(jump => Generated(Target(jump)))) return body;
        if (body.DescendantTrivia().Any(trivia => !trivia.IsKind(SyntaxKind.WhitespaceTrivia) && !trivia.IsKind(SyntaxKind.EndOfLineTrivia))) return body;
        for (int iteration = 0; iteration < 64; iteration++)
        {
            var updated = (BlockSyntax)new Recovery(body).Visit(body)!;
            if (updated == body) return body;
            body = updated;
        }
        throw new InvalidOperationException("Control flow simplification did not converge");
    }

    static string Target(GotoStatementSyntax jump) => jump.IsKind(SyntaxKind.GotoStatement) &&
        jump.Expression is IdentifierNameSyntax name ? name.Identifier.Text : "";

    static bool Generated(string name) => name.StartsWith("IL_", StringComparison.Ordinal) || name.StartsWith("end_IL_", StringComparison.Ordinal);

    static (string Name, int Value)? ConstantStore(SyntaxNode statement) => statement switch
    {
        ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax { Left: IdentifierNameSyntax name, Right: LiteralExpressionSyntax { Token.Value: int value } } assignment }
            when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) => (name.Identifier.Text, value),
        LocalDeclarationStatementSyntax { Declaration.Variables: [var variable] }
            when variable.Initializer?.Value is LiteralExpressionSyntax { Token.Value: int value } => (variable.Identifier.Text, value),
        _ => null
    };

    public override SyntaxNode? VisitLabeledStatement(LabeledStatementSyntax node)
    {
        var label = node.Identifier.Text;
        return Generated(label) && !targets.Contains(label) ? Visit(node.Statement) : base.VisitLabeledStatement(node);
    }

    public override SyntaxNode? VisitBlock(BlockSyntax node)
    {
        var block = (BlockSyntax)base.VisitBlock(node)!;
        var result = new List<StatementSyntax>();
        foreach (var statement in block.Statements)
        {
            if (statement is EmptyStatementSyntax) continue;
            if (statement is LabeledStatementSyntax label && result.LastOrDefault() is GotoStatementSyntax jump &&
                Generated(Target(jump)) && Target(jump) == label.Identifier.Text) result.RemoveAt(result.Count - 1);
            if (result.LastOrDefault() is { } previous && ConstantStore(previous) is { } state && integers.Contains(state.Name) &&
                statement is WhileStatementSyntax loop && TryDispatch(loop, state, out var selected))
            {
                if (selected != null) result.Add(selected.WithTriviaFrom(statement));
                continue;
            }
            if (statement is WhileStatementSyntax candidate && TryUnwrap(candidate, out var replacements))
            {
                result.AddRange(replacements);
                continue;
            }
            if (ConstantStore(statement) is { } store && writeOnly.Contains(store.Name)) continue;
            if (statement is LocalDeclarationStatementSyntax { Declaration.Variables: [var variable] } &&
                variable.Initializer == null && writeOnly.Contains(variable.Identifier.Text)) continue;
            result.Add(statement);
        }
        for (int index = 0; index < result.Count - 1; index++)
        {
            if (!Terminates(result[index])) continue;
            var tail = result.Skip(index + 1).ToArray();
            if (tail.All(item => item is BreakStatementSyntax or ContinueStatementSyntax or GotoStatementSyntax))
            {
                result.RemoveRange(index + 1, tail.Length);
                break;
            }
        }
        return result.SequenceEqual(block.Statements) ? block : block.WithStatements(List(result));
    }

    static bool TryDispatch(WhileStatementSyntax loop, (string Name, int Value) state, out StatementSyntax? selected)
    {
        selected = null;
        if (!loop.Condition.IsKind(SyntaxKind.TrueLiteralExpression) || loop.Statement is not BlockSyntax body ||
            body.Statements.FirstOrDefault() is not SwitchStatementSyntax { Expression: IdentifierNameSyntax name } dispatch ||
            name.Identifier.Text != state.Name || dispatch.DescendantNodes().OfType<LabeledStatementSyntax>().Any()) return false;
        if (dispatch.Sections.SelectMany(section => section.Labels).Any(label => label is not
            (DefaultSwitchLabelSyntax or CaseSwitchLabelSyntax { Value: LiteralExpressionSyntax { Token.Value: int } }))) return false;
        var match = dispatch.Sections.FirstOrDefault(section => section.Labels.OfType<CaseSwitchLabelSyntax>()
            .Any(label => ((LiteralExpressionSyntax)label.Value).Token.Value is int value && value == state.Value)) ??
            dispatch.Sections.FirstOrDefault(section => section.Labels.Any(label => label is DefaultSwitchLabelSyntax));
        if (match?.Statements is not [var exit]) return false;
        if (exit is GotoStatementSyntax jump && Generated(Target(jump)))
        {
            var destination = body.Statements.OfType<LabeledStatementSyntax>().FirstOrDefault(label => label.Identifier.Text == Target(jump));
            if (destination != null) return destination.Statement is BreakStatementSyntax;
        }
        else if (exit is not (ReturnStatementSyntax or ThrowStatementSyntax)) return false;
        selected = exit;
        return true;
    }

    static bool Terminates(StatementSyntax statement) => statement is ReturnStatementSyntax or ThrowStatementSyntax or
        BreakStatementSyntax or ContinueStatementSyntax or GotoStatementSyntax;

    static bool TryUnwrap(WhileStatementSyntax loop, out IEnumerable<StatementSyntax> replacements)
    {
        replacements = [];
        if (loop.Statement is not BlockSyntax body || body.Statements.LastOrDefault() is not { } exit ||
            !Terminates(exit) || exit is ContinueStatementSyntax) return false;
        if (body.DescendantNodes().Any(node => node != exit && node is BreakStatementSyntax or ContinueStatementSyntax &&
            node.Ancestors().First(ancestor => ancestor is WhileStatementSyntax or ForStatementSyntax or CommonForEachStatementSyntax or DoStatementSyntax ||
                node is BreakStatementSyntax && ancestor is SwitchStatementSyntax) == loop)) return false;
        if (exit is BreakStatementSyntax) body = body.WithStatements(body.Statements.RemoveAt(body.Statements.Count - 1));
        if (!loop.Condition.IsKind(SyntaxKind.TrueLiteralExpression))
        {
            replacements = [IfStatement(loop.Condition, body).WithIfKeyword(Token(SyntaxKind.IfKeyword).WithTriviaFrom(loop.WhileKeyword))
                .WithOpenParenToken(loop.OpenParenToken).WithCloseParenToken(loop.CloseParenToken)];
            return true;
        }
        if (body.Statements.Any(item => item is LocalDeclarationStatementSyntax local && !local.UsingKeyword.IsKind(SyntaxKind.None) ||
            item is LocalFunctionStatementSyntax)) return false;
        replacements = body.Statements.Select(item => item.ReplaceTrivia(item.DescendantTrivia().Where(trivia =>
            trivia.IsKind(SyntaxKind.WhitespaceTrivia) && trivia.ToString().StartsWith('\t') && trivia.Token.LeadingTrivia.FirstOrDefault() == trivia),
            (trivia, _) => Whitespace(trivia.ToString()[1..])));
        return true;
    }
}

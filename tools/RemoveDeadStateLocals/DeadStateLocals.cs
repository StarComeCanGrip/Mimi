using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

internal sealed record RemovedLocal(string Name, int Line, string Owner, int ConstantWrites);
internal sealed record RewriteResult(string Text, List<RemovedLocal> Variables, int RemovedStatements,
    int RetainedEmptyStatements, Dictionary<string, int> Skipped);

internal static class DeadStateLocals
{
    public static RewriteResult Rewrite(SemanticModel model, IEnumerable<Diagnostic> diagnostics)
    {
        var tree = model.SyntaxTree;
        var root = tree.GetRoot();
        var source = tree.GetText();
        var skipped = new Dictionary<string, int>();
        var candidates = new Dictionary<ISymbol, Candidate>(SymbolEqualityComparer.Default);
        var warnings = diagnostics.Where(d => d.Id == "CS0219" && d.Location.SourceTree == tree).ToArray();
        void Skip(string reason) => skipped[reason] = skipped.GetValueOrDefault(reason) + 1;
        if (root.ContainsDirectives)
        {
            skipped["file-has-directives"] = warnings.Length;
            return new(source.ToString(), [], 0, 0, skipped);
        }
        foreach (var warning in warnings)
        {
            var variable = root.FindToken(warning.Location.SourceSpan.Start).Parent?.AncestorsAndSelf()
                .OfType<VariableDeclaratorSyntax>().FirstOrDefault();
            if (variable?.Parent?.Parent is not LocalDeclarationStatementSyntax declaration
                || declaration.Declaration.Variables.Count != 1 || declaration.Modifiers.Count != 0
                || declaration.UsingKeyword.RawKind != 0 || declaration.AwaitKeyword.RawKind != 0
                || model.GetDeclaredSymbol(variable) is not ILocalSymbol symbol
                || symbol.Type.SpecialType != SpecialType.System_Int32 || symbol.RefKind != RefKind.None || symbol.IsConst)
            {
                Skip("not-ordinary-single-int-local");
                continue;
            }
            if (variable.Initializer is { } initializer && !IsIntConstant(initializer.Value, model))
            {
                Skip("initializer-not-int-constant");
                continue;
            }
            var owner = Owner(declaration);
            if (owner == null || IsAsync(owner) || owner.DescendantNodes().OfType<YieldStatementSyntax>().Any(y => Owner(y) == owner))
            {
                Skip("async-iterator-or-unknown-owner");
                continue;
            }
            if (!OnlyWhitespace(declaration))
            {
                Skip("declaration-has-comment-or-special-trivia");
                continue;
            }
            candidates.Add(symbol, new Candidate(variable, declaration, owner));
        }
        var names = candidates.Keys.Select(s => s.Name).ToHashSet(StringComparer.Ordinal);
        foreach (var identifier in root.DescendantNodes().OfType<IdentifierNameSyntax>())
        {
            if (!names.Contains(identifier.Identifier.ValueText)
                || model.GetSymbolInfo(identifier).Symbol is not { } symbol
                || !candidates.TryGetValue(symbol, out var candidate) || candidate.Rejection != null) continue;
            if (Owner(identifier) != candidate.Owner)
                candidate.Rejection = "captured-across-function-boundary";
            else if (identifier.Parent is not AssignmentExpressionSyntax assignment
                || !assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) || assignment.Left != identifier
                || assignment.Parent is not ExpressionStatementSyntax statement
                || !IsIntConstant(assignment.Right, model))
                candidate.Rejection = "read-or-nonconstant-or-nonstandalone-write";
            else if (!OnlyWhitespace(statement))
                candidate.Rejection = "assignment-has-comment-or-special-trivia";
            else candidate.Writes.Add(statement);
        }
        var changes = new List<TextChange>();
        var removed = new List<RemovedLocal>();
        int removedStatements = 0, emptyStatements = 0;
        foreach (var (symbol, candidate) in candidates)
        {
            if (candidate.Rejection is { } reason) { Skip(reason); continue; }
            removed.Add(new RemovedLocal(symbol.Name, tree.GetLineSpan(candidate.Variable.Span).StartLinePosition.Line + 1,
                symbol.ContainingSymbol.ToDisplayString(), candidate.Writes.Count));
            changes.Add(new TextChange(candidate.Declaration.FullSpan, ""));
            removedStatements++;
            foreach (var statement in candidate.Writes)
            {
                if (statement.Parent is BlockSyntax or SwitchSectionSyntax)
                {
                    changes.Add(new TextChange(statement.FullSpan, ""));
                    removedStatements++;
                }
                else
                {
                    // Keep labels and embedded loop/if bodies. Their conditions can have side effects.
                    changes.Add(new TextChange(statement.Span, ";"));
                    emptyStatements++;
                }
            }
        }
        return new(source.WithChanges(changes.OrderBy(c => c.Span.Start)).ToString(), removed,
            removedStatements, emptyStatements, skipped);
    }

    private static bool IsIntConstant(ExpressionSyntax expression, SemanticModel model)
        => model.GetConstantValue(expression) is { HasValue: true, Value: int };

    private static bool OnlyWhitespace(SyntaxNode node) => node.DescendantTrivia(descendIntoTrivia: true)
        .All(t => t.IsKind(SyntaxKind.WhitespaceTrivia) || t.IsKind(SyntaxKind.EndOfLineTrivia));

    private static SyntaxNode? Owner(SyntaxNode node) => node.Ancestors().FirstOrDefault(n => n is
        BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax);

    private static bool IsAsync(SyntaxNode node) => node switch
    {
        BaseMethodDeclarationSyntax method => method.Modifiers.Any(SyntaxKind.AsyncKeyword),
        LocalFunctionStatementSyntax function => function.Modifiers.Any(SyntaxKind.AsyncKeyword),
        AnonymousFunctionExpressionSyntax function => function.AsyncKeyword.RawKind != 0,
        _ => false
    };

    private sealed class Candidate(VariableDeclaratorSyntax variable, LocalDeclarationStatementSyntax declaration, SyntaxNode owner)
    {
        public VariableDeclaratorSyntax Variable { get; } = variable;
        public LocalDeclarationStatementSyntax Declaration { get; } = declaration;
        public SyntaxNode Owner { get; } = owner;
        public List<ExpressionStatementSyntax> Writes { get; } = [];
        public string? Rejection { get; set; }
    }
}

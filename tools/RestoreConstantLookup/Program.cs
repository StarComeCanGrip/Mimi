using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

try
{
    if (args.Length != 6)
        throw new ArgumentException("Usage: RestoreConstantLookup <source.cs> <assembly-dir> <type> <method> <candidate.cs> <report.json>");
    if (Path.GetFullPath(args[0]) == Path.GetFullPath(args[4]))
        throw new ArgumentException("Write a separate candidate and validate before applying.");
    string original = File.ReadAllText(args[0]);
    var syntax = CSharpSyntaxTree.ParseText(original, new CSharpParseOptions(LanguageVersion.CSharp12)).GetCompilationUnitRoot();
    if (syntax.GetDiagnostics().Any(item => item.Severity == DiagnosticSeverity.Error))
        throw new InvalidOperationException("Source must parse.");
    if (syntax.ContainsDirectives)
        throw new InvalidOperationException("Unsupported source directives: analyze an unambiguous source file matching the compiled assembly.");
    var method = syntax.DescendantNodes().OfType<MethodDeclarationSyntax>().Single(item => item.Identifier.ValueText == args[3]);
    if (!method.Modifiers.Any(SyntaxKind.StaticKeyword) || method.ParameterList.Parameters.Count != 1
        || method.ParameterList.Parameters[0].Type?.ToString() != "uint" || method.Body == null)
        throw new InvalidOperationException("Only static uint lookups are supported.");
    string parameter = method.ParameterList.Parameters[0].Identifier.ValueText;
    string returnType = method.ReturnType.ToString();
    var locals = method.Body.DescendantNodes().OfType<VariableDeclaratorSyntax>().Select(item => item.Identifier.ValueText).ToHashSet();
    var labels = method.Body.DescendantNodes().OfType<LabeledStatementSyntax>().Select(item => item.Identifier.ValueText).ToHashSet();
    foreach (var declaration in method.Body.DescendantNodes().OfType<VariableDeclarationSyntax>())
        if (declaration.Type.ToString() is not ("int" or "uint" or "bool") && declaration.Type.ToString() != returnType)
            throw new InvalidOperationException("Non-integral local: " + declaration.Type);

    // Reject all observable work and any expression outside integer/boolean control
    // flow. Each use of the input must be a direct constant comparison or switch.
    var allowed = new HashSet<SyntaxKind>
    {
        SyntaxKind.Block, SyntaxKind.LocalDeclarationStatement, SyntaxKind.VariableDeclaration, SyntaxKind.VariableDeclarator,
        SyntaxKind.EqualsValueClause, SyntaxKind.PredefinedType, SyntaxKind.IdentifierName, SyntaxKind.NumericLiteralExpression,
        SyntaxKind.TrueLiteralExpression, SyntaxKind.FalseLiteralExpression, SyntaxKind.DefaultExpression, SyntaxKind.CastExpression,
        SyntaxKind.ParenthesizedExpression, SyntaxKind.ExpressionStatement, SyntaxKind.SimpleAssignmentExpression,
        SyntaxKind.WhileStatement, SyntaxKind.DoStatement, SyntaxKind.IfStatement, SyntaxKind.ElseClause,
        SyntaxKind.SwitchStatement, SyntaxKind.SwitchSection, SyntaxKind.CaseSwitchLabel, SyntaxKind.DefaultSwitchLabel,
        SyntaxKind.GotoStatement, SyntaxKind.GotoCaseStatement, SyntaxKind.GotoDefaultStatement, SyntaxKind.LabeledStatement,
        SyntaxKind.BreakStatement, SyntaxKind.ContinueStatement, SyntaxKind.ReturnStatement, SyntaxKind.EmptyStatement,
        SyntaxKind.EqualsExpression, SyntaxKind.NotEqualsExpression, SyntaxKind.LessThanExpression, SyntaxKind.LessThanOrEqualExpression,
        SyntaxKind.GreaterThanExpression, SyntaxKind.GreaterThanOrEqualExpression, SyntaxKind.LogicalAndExpression,
        SyntaxKind.LogicalOrExpression, SyntaxKind.LogicalNotExpression, SyntaxKind.AddExpression, SyntaxKind.SubtractExpression,
        SyntaxKind.MultiplyExpression, SyntaxKind.BitwiseAndExpression, SyntaxKind.BitwiseOrExpression,
        SyntaxKind.ExclusiveOrExpression, SyntaxKind.LeftShiftExpression, SyntaxKind.RightShiftExpression,
        SyntaxKind.UnaryMinusExpression, SyntaxKind.UnaryPlusExpression, SyntaxKind.BitwiseNotExpression
    };
    var boundaries = new SortedSet<ulong> { 0, 1UL << 32 };
    int inputUses = 0;
    void AddBoundary(ExpressionSyntax expression)
    {
        if (expression is not LiteralExpressionSyntax literal || !literal.IsKind(SyntaxKind.NumericLiteralExpression)
            || literal.Token.Value is not (int or uint or long or ulong))
            throw new InvalidOperationException("Input boundary must be an unsigned integer literal: " + expression);
        ulong value = Convert.ToUInt64(literal.Token.Value);
        if (value > uint.MaxValue) throw new InvalidOperationException("Input boundary outside uint domain.");
        boundaries.Add(value);
        boundaries.Add(value + 1);
    }
    foreach (var node in method.Body.DescendantNodesAndSelf())
    {
        if (!allowed.Contains(node.Kind())) throw new InvalidOperationException("Unsupported syntax: " + node.Kind());
        if (node is AssignmentExpressionSyntax assignment
            && (assignment.Left is not IdentifierNameSyntax left || !locals.Contains(left.Identifier.ValueText)))
            throw new InvalidOperationException("Assignment must target a local.");
        if (node is CastExpressionSyntax cast && cast.Type.ToString() is not ("int" or "uint" or "bool") && cast.Type.ToString() != returnType)
            throw new InvalidOperationException("Unsupported cast.");
        if (node is not IdentifierNameSyntax identifier) continue;
        string name = identifier.Identifier.ValueText;
        if (name == parameter)
        {
            inputUses++;
            if (identifier.Parent is BinaryExpressionSyntax comparison && comparison.Left == identifier
                && comparison.Kind() is SyntaxKind.EqualsExpression or SyntaxKind.NotEqualsExpression or SyntaxKind.LessThanExpression
                    or SyntaxKind.LessThanOrEqualExpression or SyntaxKind.GreaterThanExpression or SyntaxKind.GreaterThanOrEqualExpression)
                AddBoundary(comparison.Right);
            else if (identifier.Parent is SwitchStatementSyntax selection && selection.Expression == identifier)
            {
                foreach (var label in selection.Sections.SelectMany(section => section.Labels))
                    if (label is CaseSwitchLabelSyntax item) AddBoundary(item.Value);
            }
            else throw new InvalidOperationException("Input used outside direct comparisons: " + identifier.Parent);
        }
        else if (!locals.Contains(name) && !(labels.Contains(name) && identifier.Parent is GotoStatementSyntax)
            && !(name == returnType && (identifier.Parent is CastExpressionSyntax or DefaultExpressionSyntax or VariableDeclarationSyntax)))
            throw new InvalidOperationException("Non-local dependency: " + identifier);
    }

    string directory = Path.GetFullPath(args[1]);
    AssemblyLoadContext.Default.Resolving += (_, name) =>
    {
        string path = Path.Combine(directory, name.Name + ".dll");
        return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
    };
    var assembly = Assembly.LoadFrom(Path.Combine(directory, "Mimi.dll"));
    var target = assembly.GetType(args[2], true)!.GetMethod(args[3], BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!;
    if (!(target.ReturnType.IsEnum && Enum.GetUnderlyingType(target.ReturnType) == typeof(int))
        && target.ReturnType != typeof(int) && target.ReturnType != typeof(uint) && target.ReturnType != typeof(bool))
        throw new InvalidOperationException("Return type is not integral, boolean, or an int-backed enum.");
    long Evaluate(uint input) => Convert.ToInt64(target.Invoke(null, [input]));
    var points = boundaries.ToArray();
    var ranges = new List<RangeResult>();
    for (int index = 0; index + 1 < points.Length; index++)
    {
        uint first = (uint)points[index], last = (uint)(points[index + 1] - 1);
        long value = Evaluate(first);
        if (Evaluate(last) != value || Evaluate(first + (last - first) / 2) != value)
            throw new InvalidOperationException("Partition validation failed.");
        ranges.Add(new(first, last, value));
    }
    // All input predicates have a fixed truth value within each partition. Because
    // every other operation is local integer control flow, evaluating one member
    // determines the same execution for every input in that partition.
    long defaultValue = ranges.GroupBy(item => item.Value).OrderByDescending(group => group.Sum(item => (decimal)item.Last - item.First + 1)).First().Key;
    string Result(long value) => target.ReturnType == typeof(bool) ? (value == 0 ? "false" : "true")
        : target.ReturnType.IsEnum ? $"({returnType}){value}" : value.ToString() + (target.ReturnType == typeof(uint) ? "u" : "");
    var lines = new List<string> { "return " + parameter + " switch", "{" };
    foreach (var range in ranges.Where(item => item.Value != defaultValue))
        lines.Add((range.First == range.Last ? range.First + "u" : $">= {range.First}u and <= {range.Last}u") + " => " + Result(range.Value) + ",");
    lines.Add("_ => " + Result(defaultValue) + ",");
    lines.Add("};");
    var body = (BlockSyntax)SyntaxFactory.ParseStatement("{\n" + string.Join('\n', lines) + "\n}");
    var replacement = method.WithBody(body).NormalizeWhitespace(indentation: "    ", eol: "\n")
        .WithLeadingTrivia(method.GetLeadingTrivia()).WithTrailingTrivia(method.GetTrailingTrivia());
    string candidate = syntax.ReplaceNode(method, replacement).ToFullString();
    File.WriteAllText(args[4], candidate, new UTF8Encoding(false));
    var report = new { type = args[2], method = args[3], sourceSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(args[0]))),
        assemblySha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(directory, "Mimi.dll")))),
        inputDomain = "all uint values", inputUses, partitions = ranges.Count, checkedPoints = ranges.Count * 3,
        pureIntegerControlFlow = true, allInputUsesAreConstantPredicates = true, defaultValue, ranges,
        originalLines = original.Split('\n').Length, candidateLines = candidate.Split('\n').Length, status = "candidate-not-applied" };
    File.WriteAllText(args[5], JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine($"Proved {ranges.Count} input partitions; {report.originalLines} -> {report.candidateLines} source lines. Candidate only.");
}
catch (Exception error) when (error is InvalidOperationException or ArgumentException)
{
    Console.Error.WriteLine(error.Message);
    Environment.ExitCode = 2;
}

internal sealed record RangeResult(uint First, uint Last, long Value);

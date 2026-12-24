using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

// Operates on the isolated compilation described by MSBuild; validates all edits before writing.
using var input = JsonDocument.Parse(File.ReadAllText(args[0]));
var props = input.RootElement.GetProperty("Properties");
var items = input.RootElement.GetProperty("Items");
var parse = new CSharpParseOptions(LanguageVersion.CSharp12, preprocessorSymbols: props.GetProperty("DefineConstants").GetString()!.Split(';'));
var trees = items.GetProperty("Compile").EnumerateArray().Select(i => i.GetProperty("FullPath").GetString()!).Select(p => CSharpSyntaxTree.ParseText(File.ReadAllText(p), parse, p, Encoding.UTF8)).ToArray();
var refs = items.GetProperty("ReferencePath").EnumerateArray().Select(i => MetadataReference.CreateFromFile(i.GetProperty("FullPath").GetString()!));
var compilation = CSharpCompilation.Create(props.GetProperty("AssemblyName").GetString(), trees, refs,
    new CSharpCompilationOptions(props.GetProperty("OutputType").GetString() == "Library" ? OutputKind.DynamicallyLinkedLibrary : OutputKind.WindowsApplication,
        allowUnsafe: true, nullableContextOptions: NullableContextOptions.Annotations, platform: Platform.X64));
var diagnostics = compilation.GetDiagnostics();
Check(diagnostics);
var allText = string.Join("\n", trees.Select(t => t.GetText().ToString()));
var changed = compilation;
var pending = new List<(string Path, string Text)>();
var report = new List<object>();
foreach (var tree in trees)
{
    var model = compilation.GetSemanticModel(tree);
    var root = tree.GetRoot();
    var edits = new List<TextChange>();
    void Remove(SyntaxNode node, string code)
    {
        if (node.ContainsDirectives || edits.Any(e => e.Span.OverlapsWith(node.FullSpan))) return;
        var embedded = node is StatementSyntax && node.Parent is not (BlockSyntax or SwitchSectionSyntax);
        edits.Add(new TextChange(embedded ? node.Span : node.FullSpan, embedded ? ";" : ""));
        report.Add(new { file = tree.FilePath, code, line = tree.GetLineSpan(node.Span).StartLinePosition.Line + 1, text = node.ToString() });
    }
    foreach (var type in root.DescendantNodes().OfType<ClassDeclarationSyntax>().Where(t => t.Modifiers.Any(SyntaxKind.PrivateKeyword)
        && t.Identifier.ValueText.StartsWith("CallbackScope", StringComparison.Ordinal)))
    {
        string outside = tree.GetText().ToString().Remove(type.FullSpan.Start, type.FullSpan.Length);
        if (!Regex.IsMatch(outside, @"\b" + Regex.Escape(type.Identifier.ValueText) + @"\b")) Remove(type, "unused-closure");
    }
    foreach (var d in diagnostics.Where(d => d.Location.SourceTree == tree))
    {
        var node = root.FindToken(d.Location.SourceSpan.Start).Parent!;
        if (d.Id == "CS8851" && node.AncestorsAndSelf().OfType<MethodDeclarationSyntax>().FirstOrDefault() is { } equals
            && RecordEquality.IsSynthesizedEquivalent(equals, model)) Remove(equals, d.Id);
        if (d.Id == "CS8851" && node.AncestorsAndSelf().OfType<MethodDeclarationSyntax>().FirstOrDefault() is { Parent: RecordDeclarationSyntax { Identifier.ValueText: "PerformanceSample" } record } performanceEquals)
        {
            var fields = model.GetDeclaredSymbol(performanceEquals)!.ContainingType.GetMembers().OfType<IFieldSymbol>().Where(f => !f.IsStatic).ToArray();
            string hash = "\r\n\tpublic override int GetHashCode()\r\n\t{\r\n\t\tint hash = EqualityComparer<Type>.Default.GetHashCode(EqualityContract);\r\n";
            foreach (var field in fields)
                hash += $"\t\thash = unchecked(hash * -1521134295 + EqualityComparer<{field.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}>.Default.GetHashCode({field.AssociatedSymbol?.Name ?? field.Name}!));\r\n";
            hash += "\t\treturn hash;\r\n\t}\r\n";
            edits.Add(new TextChange(new TextSpan(record.CloseBraceToken.SpanStart, 0), hash));
            report.Add(new { file = tree.FilePath, code = "CS8851-explicit-hash", fields = fields.Select(f => f.AssociatedSymbol?.Name ?? f.Name).ToArray() });
        }
        if (d.Id == "CS0649" && node.AncestorsAndSelf().OfType<VariableDeclaratorSyntax>().FirstOrDefault() is { } sentinel
            && model.GetDeclaredSymbol(sentinel) is IFieldSymbol { IsStatic: true } sentinelSymbol && sentinel.Parent?.Parent is FieldDeclarationSyntax sentinelField)
        {
            var owner = sentinelField.Parent!;
            var getters = owner.ChildNodes().OfType<MethodDeclarationSyntax>().Where(m => m.Modifiers.Any(SyntaxKind.StaticKeyword) && !m.Modifiers.Any(SyntaxKind.PublicKeyword)
                && m.ParameterList.Parameters.Count == 0 && m.Body?.Statements.Count == 1 && m.Body.Statements[0] is ReturnStatementSyntax r
                && (r.Expression?.ToString() == sentinelSymbol.Name || r.Expression?.ToString() == sentinelSymbol.Name + " == null")).ToArray();
            if (getters.Length == 2 && Regex.Matches(allText, @"\b" + Regex.Escape(sentinelSymbol.Name) + @"\b").Count == 3
                && getters.All(m => Regex.Matches(allText, @"\b" + Regex.Escape(m.Identifier.ValueText) + @"\b").Count == 1))
            {
                Remove(sentinelField, "unused-sentinel");
                foreach (var getter in getters) Remove(getter, "unused-sentinel");
            }
        }
        if (d.Id is "CS0649" or "CS0169")
        {
            var variable = node.AncestorsAndSelf().OfType<VariableDeclaratorSyntax>().FirstOrDefault();
            if (variable?.Parent?.Parent is not FieldDeclarationSyntax field || field.Declaration.Variables.Count != 1 || variable.Initializer != null || field.AttributeLists.Count != 0) continue;
            if (model.GetDeclaredSymbol(variable) is not IFieldSymbol symbol || symbol.ContainingType.TypeKind != TypeKind.Class || symbol.DeclaredAccessibility == Accessibility.Public && symbol.ContainingType.DeclaredAccessibility == Accessibility.Public) continue;
            if (!symbol.IsStatic && symbol.ContainingType.GetAttributes().Any(a => a.AttributeClass?.Name is "StructLayoutAttribute" or "DataContractAttribute" or "SerializableAttribute")) continue;
            if (Regex.Matches(allText, @"\b" + Regex.Escape(symbol.Name) + @"\b").Count != 1) continue;
            Remove(field, d.Id);
        }
        if (d.Id == "CS0162")
        {
            var statement = node.AncestorsAndSelf().OfType<StatementSyntax>().FirstOrDefault();
            if (statement is not (ContinueStatementSyntax or BreakStatementSyntax or GotoStatementSyntax or ReturnStatementSyntax or ExpressionStatementSyntax)) continue;
            if (model.AnalyzeControlFlow(statement) is { Succeeded: true, StartPointIsReachable: false }) Remove(statement, d.Id);
        }
        if (d.Id == "CS1717" && node.AncestorsAndSelf().OfType<AssignmentExpressionSyntax>().FirstOrDefault() is { Parent: ExpressionStatementSyntax selfAssignment } assignment
            && model.GetSymbolInfo(assignment.Left).Symbol is ILocalSymbol left && SymbolEqualityComparer.Default.Equals(left, model.GetSymbolInfo(assignment.Right).Symbol)) Remove(selfAssignment, d.Id);
        if (d.Id == "CS0219")
        {
            var variable = node.AncestorsAndSelf().OfType<VariableDeclaratorSyntax>().FirstOrDefault();
            if (variable?.Parent?.Parent is not LocalDeclarationStatementSyntax declaration || declaration.Declaration.Variables.Count != 1 || declaration.UsingKeyword.RawKind != 0 || declaration.Modifiers.Count != 0) continue;
            var symbol = model.GetDeclaredSymbol(variable);
            if (symbol is not ILocalSymbol { RefKind: RefKind.None } local || local.Type.TypeKind is not (TypeKind.Enum or TypeKind.Struct or TypeKind.Class) || (local.Type.SpecialType == SpecialType.None && local.Type.TypeKind != TypeKind.Enum)) continue;
            if (variable.Initializer != null && !model.GetConstantValue(variable.Initializer.Value).HasValue) continue;
            var writes = new List<StatementSyntax>();
            bool safe = true;
            foreach (var id in root.DescendantNodes().OfType<IdentifierNameSyntax>().Where(i => i.Identifier.ValueText == local.Name && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(i).Symbol, local)))
            {
                if (id.Parent is AssignmentExpressionSyntax a && a.Left == id && a.IsKind(SyntaxKind.SimpleAssignmentExpression) && a.Parent is ExpressionStatementSyntax s && model.GetConstantValue(a.Right).HasValue) writes.Add(s);
                else { safe = false; break; }
            }
            if (!safe || declaration.ContainsDirectives || writes.Any(w => w.ContainsDirectives)) continue;
            Remove(declaration, d.Id);
            foreach (var write in writes) Remove(write, d.Id);
        }
    }
    if (edits.Count == 0) continue;
    var text = tree.GetText().WithChanges(edits.OrderBy(e => e.Span.Start));
    changed = changed.ReplaceSyntaxTree(tree, tree.WithChangedText(text));
    pending.Add((tree.FilePath, text.ToString()));
}
Check(changed.GetDiagnostics());
File.WriteAllText(args[1] + ".warnings.json", JsonSerializer.Serialize(changed.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Warning).Select(d => new { code = d.Id, file = d.Location.SourceTree?.FilePath, line = d.Location.GetLineSpan().StartLinePosition.Line + 1, column = d.Location.GetLineSpan().StartLinePosition.Character + 1, message = d.GetMessage() }), new JsonSerializerOptions { WriteIndented = true }));
foreach (var (path, text) in pending)
{
    bool bom = File.ReadAllBytes(path).AsSpan().StartsWith(new byte[] { 239, 187, 191 });
    File.WriteAllText(path, text, new UTF8Encoding(bom));
}
File.WriteAllText(args[1], JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Validated {report.Count} removals in {pending.Count} files. Remaining compiler warnings: {changed.GetDiagnostics().Count(d => d.Severity == DiagnosticSeverity.Warning)}");
static void Check(IEnumerable<Diagnostic> diagnostics)
{
    var errors = diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
    if (errors.Length != 0) throw new Exception(string.Join("\n", errors.Take(20).Select(d => d.ToString())));
}

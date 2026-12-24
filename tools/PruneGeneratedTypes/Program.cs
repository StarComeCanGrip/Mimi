using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

if (args.Length != 3 || args[2] is not ("scan" or "apply"))
    throw new ArgumentException("PruneGeneratedTypes <msbuild-inputs.json> <report.json> scan|apply");
using var inputs = JsonDocument.Parse(File.ReadAllText(args[0]));
var props = inputs.RootElement.GetProperty("Properties");
var items = inputs.RootElement.GetProperty("Items");
var parse = new CSharpParseOptions(LanguageVersion.CSharp12, preprocessorSymbols: props.GetProperty("DefineConstants").GetString()!.Split(';'));
var trees = items.GetProperty("Compile").EnumerateArray().Select(i => i.GetProperty("FullPath").GetString()!)
    .Select(p => CSharpSyntaxTree.ParseText(File.ReadAllText(p), parse, p, Encoding.UTF8)).ToArray();
var refs = items.GetProperty("ReferencePath").EnumerateArray().Select(i => MetadataReference.CreateFromFile(i.GetProperty("FullPath").GetString()!));
var compilation = CSharpCompilation.Create(props.GetProperty("AssemblyName").GetString(), trees, refs,
    new CSharpCompilationOptions(props.GetProperty("OutputType").GetString() == "Library" ? OutputKind.DynamicallyLinkedLibrary : OutputKind.WindowsApplication,
        allowUnsafe: true, nullableContextOptions: NullableContextOptions.Annotations, platform: Platform.X64));
Check(compilation);
var candidates = new Dictionary<INamedTypeSymbol, ClassDeclarationSyntax>(SymbolEqualityComparer.Default);
foreach (var tree in trees)
{
    var model = compilation.GetSemanticModel(tree);
    foreach (var node in tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>())
    {
        if (node.ContainsDirectives || !node.Modifiers.Any(SyntaxKind.PrivateKeyword) || !node.Modifiers.Any(SyntaxKind.SealedKeyword)
            || node.Modifiers.Any(SyntaxKind.PartialKeyword)) continue;
        var symbol = model.GetDeclaredSymbol(node)!;
        if (!symbol.GetAttributes().Any(a => a.AttributeClass?.ToDisplayString() == "System.Runtime.CompilerServices.CompilerGeneratedAttribute")) continue;
        candidates.Add(symbol, node);
    }
}
var names = candidates.Keys.Select(t => t.Name).ToHashSet();
var live = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
var dependencies = candidates.Keys.ToDictionary(t => t, _ => new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default), (IEqualityComparer<INamedTypeSymbol>)SymbolEqualityComparer.Default);
foreach (var tree in trees)
{
    var model = compilation.GetSemanticModel(tree);
    foreach (var node in tree.GetRoot().DescendantNodes())
    {
        // Preserve potential reflection/serialization names even without a bound type reference.
        if (StringText(node) is { } text)
            foreach (var type in candidates.Keys.Where(t => text.Contains(t.Name, StringComparison.Ordinal))) live.Add(type);
        if (node is not SimpleNameSyntax name || !names.Contains(name.Identifier.ValueText)) continue;
        if (model.GetSymbolInfo(name).Symbol is not INamedTypeSymbol reference || !candidates.ContainsKey(reference.OriginalDefinition)) continue;
        reference = reference.OriginalDefinition;
        var owner = name.Ancestors().OfType<ClassDeclarationSyntax>().Select(c => model.GetDeclaredSymbol(c)!)
            .FirstOrDefault(candidates.ContainsKey);
        if (owner == null) live.Add(reference);
        else if (!SymbolEqualityComparer.Default.Equals(owner, reference)) dependencies[owner].Add(reference);
    }
}
var queue = new Queue<INamedTypeSymbol>(live);
while (queue.TryDequeue(out var owner))
    foreach (var target in dependencies[owner]) if (live.Add(target)) queue.Enqueue(target);
var dead = candidates.Where(kv => !live.Contains(kv.Key)).ToArray();
// An outer removed class already includes its nested generated classes.
var outer = dead.Where(kv => !kv.Value.Ancestors().OfType<ClassDeclarationSyntax>().Any(p => dead.Any(d => d.Value == p))).ToArray();
var methodCandidates = new Dictionary<IMethodSymbol, MethodDeclarationSyntax>(SymbolEqualityComparer.Default);
foreach (var (type, declaration) in candidates)
{
    var model = compilation.GetSemanticModel(declaration.SyntaxTree);
    var implementations = type.AllInterfaces.SelectMany(i => i.GetMembers()).Select(type.FindImplementationForInterfaceMember).ToHashSet(SymbolEqualityComparer.Default);
    foreach (var method in declaration.Members.OfType<MethodDeclarationSyntax>())
    {
        var symbol = model.GetDeclaredSymbol(method)!;
        if (symbol.MethodKind != MethodKind.Ordinary || symbol.IsOverride || symbol.IsVirtual || symbol.IsAbstract || symbol.IsExtern
            || implementations.Contains(symbol) || method.ContainsDirectives || method.Body == null) continue;
        if (symbol.GetAttributes().Any(a => a.AttributeClass?.ToDisplayString() is not
            ("System.Runtime.CompilerServices.CompilerGeneratedAttribute" or "System.Runtime.CompilerServices.AsyncStateMachineAttribute"
            or "System.Diagnostics.DebuggerHiddenAttribute" or "System.Diagnostics.DebuggerStepThroughAttribute"))) continue;
        methodCandidates.Add(symbol, method);
    }
}
var methodNames = methodCandidates.Keys.Select(m => m.Name).ToHashSet();
var usedMethods = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
var methodDependencies = methodCandidates.Keys.ToDictionary(m => m, _ => new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default), (IEqualityComparer<IMethodSymbol>)SymbolEqualityComparer.Default);
foreach (var tree in trees)
{
    var model = compilation.GetSemanticModel(tree);
    foreach (var node in tree.GetRoot().DescendantNodes())
    {
        if (StringText(node) is { } text)
            foreach (var method in methodCandidates.Keys.Where(m => text.Contains(m.Name, StringComparison.Ordinal))) usedMethods.Add(method);
        if (node is not SimpleNameSyntax name || !methodNames.Contains(name.Identifier.ValueText)) continue;
        var info = model.GetSymbolInfo(name);
        var references = info.Symbol == null ? info.CandidateSymbols : [info.Symbol];
        var caller = name.Ancestors().OfType<MethodDeclarationSyntax>().Select(m => model.GetDeclaredSymbol(m)!).FirstOrDefault(methodCandidates.ContainsKey);
        foreach (var reference in references.OfType<IMethodSymbol>().Select(m => m.OriginalDefinition).Where(methodCandidates.ContainsKey))
        {
            if (caller == null) usedMethods.Add(reference);
            else if (!SymbolEqualityComparer.Default.Equals(caller, reference)) methodDependencies[caller].Add(reference);
        }
    }
}
var methodQueue = new Queue<IMethodSymbol>(usedMethods);
while (methodQueue.TryDequeue(out var caller))
    foreach (var target in methodDependencies[caller]) if (usedMethods.Add(target)) methodQueue.Enqueue(target);
var deadMethods = methodCandidates.Where(kv => !usedMethods.Contains(kv.Key)
    && !outer.Any(t => t.Value.SyntaxTree == kv.Value.SyntaxTree && t.Value.FullSpan.Contains(kv.Value.FullSpan))).ToArray();
var updated = compilation;
var pending = new List<(string Path, string Text)>();
foreach (var tree in trees)
{
    var changes = outer.Where(kv => kv.Value.SyntaxTree == tree).Select(kv => new TextChange(kv.Value.FullSpan, ""))
        .Concat(deadMethods.Where(kv => kv.Value.SyntaxTree == tree).Select(kv => new TextChange(kv.Value.FullSpan, ""))).OrderBy(c => c.Span.Start).ToArray();
    if (changes.Length == 0) continue;
    var text = tree.GetText().WithChanges(changes);
    updated = updated.ReplaceSyntaxTree(tree, tree.WithChangedText(text));
    pending.Add((tree.FilePath, text.ToString()));
}
Check(updated);
var report = new { candidates = candidates.Count, live = live.Count, removedTypes = dead.Length, removedOuterTypes = outer.Length,
    methodCandidates = methodCandidates.Count, removedMethods = deadMethods.Length,
    methods = deadMethods.Select(kv => new { file = kv.Value.SyntaxTree.FilePath, type = MetadataName(kv.Key.ContainingType), name = kv.Key.Name,
        signature = kv.Key.ToDisplayString(), lines = kv.Value.ToFullString().Count(c => c == '\n') }).ToArray(),
    removedLines = outer.Sum(kv => kv.Value.ToFullString().Count(c => c == '\n')) + deadMethods.Sum(kv => kv.Value.ToFullString().Count(c => c == '\n')),
    files = outer.GroupBy(kv => kv.Value.SyntaxTree.FilePath).Select(g => new { file = g.Key,
        types = g.Select(kv => new { name = MetadataName(kv.Key), line = kv.Value.GetLocation().GetLineSpan().StartLinePosition.Line + 1,
            lines = kv.Value.ToFullString().Count(c => c == '\n'), members = kv.Value.Members.Count }).ToArray() }).ToArray() };
File.WriteAllText(args[1], JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
if (args[2] == "apply")
    foreach (var (path, text) in pending)
        File.WriteAllText(path, text, new UTF8Encoding(File.ReadAllBytes(path).AsSpan().StartsWith(new byte[] { 239, 187, 191 })));
Console.WriteLine($"{args[2]}: {dead.Length} unreachable generated classes ({outer.Length} outer), {deadMethods.Length} unreachable generated methods, {report.removedLines} lines, {pending.Count} files; both compilations have zero errors.");

static string MetadataName(INamedTypeSymbol type) => type.ContainingType != null ? MetadataName(type.ContainingType) + "+" + type.MetadataName
    : (type.ContainingNamespace.IsGlobalNamespace ? "" : type.ContainingNamespace.ToDisplayString() + ".") + type.MetadataName;
static string? StringText(SyntaxNode node) => node switch
{
    LiteralExpressionSyntax literal => literal.Token.Value as string,
    InterpolatedStringTextSyntax interpolated => interpolated.TextToken.ValueText,
    _ => null
};
static void Check(CSharpCompilation compilation)
{
    var errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
    if (errors.Length != 0) throw new InvalidOperationException(string.Join("\n", errors.Take(15).Select(e => e.ToString())));
}

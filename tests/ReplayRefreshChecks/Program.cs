using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

if (args.Length != 2 || args.Any(path =>
    !string.Equals(Path.GetExtension(path), ".cs", StringComparison.OrdinalIgnoreCase) || !File.Exists(path)))
{
    Console.Error.WriteLine("Usage: ReplayRefreshChecks <replay-library.cs> <replay-selection.cs>");
    return 2;
}

static MethodDeclarationSyntax Extract(string path, string name) =>
    CSharpSyntaxTree.ParseText(File.ReadAllText(path)).GetRoot().DescendantNodes()
        .OfType<ClassDeclarationSyntax>().Where(type => type.Identifier.ValueText == "GameForm")
        .SelectMany(type => type.Members.OfType<MethodDeclarationSyntax>())
        .Single(method => method.Identifier.ValueText == name && method.Body != null);

var refresh = Extract(args[0], "RefreshReplayListAsync");
var request = Extract(args[1], "RequestReplayListRefresh");
var scheduler = refresh.DescendantNodes().OfType<InvocationExpressionSyntax>()
    .Single(call => call.Expression is MemberAccessExpressionSyntax member
        && member.Expression is IdentifierNameSyntax { Identifier.ValueText: "Task" }
        && member.Name.Identifier.ValueText == "Run");
refresh = refresh.ReplaceNode(scheduler.Expression,
    SyntaxFactory.IdentifierName("RunScan").WithTriviaFrom(scheduler.Expression));

var fixture = CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixture.cs.txt")));
var root = fixture.GetRoot();
var form = root.DescendantNodes().OfType<ClassDeclarationSyntax>()
    .Single(type => type.Identifier.ValueText == "GameForm");
var source = fixture.WithRootAndOptions(root.ReplaceNode(form, form.AddMembers(request, refresh)), fixture.Options);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
    .Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("ReplayRefreshFixture", [source], references,
    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
using var output = new MemoryStream();
var result = compilation.Emit(output);
if (!result.Success)
{
    Console.Error.WriteLine(string.Join(Environment.NewLine,
        result.Diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)));
    return 1;
}

var test = Assembly.Load(output.ToArray()).GetType("GameForm", throwOnError: true)!.GetMethod("Check")!;
await ((Task)test.Invoke(null, null)!).WaitAsync(TimeSpan.FromSeconds(15));
return 0;

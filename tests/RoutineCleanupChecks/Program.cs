using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var sourcePath = args.SingleOrDefault() ?? Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
    "../../../../../src/Mimi/MxClient/UI/Automation/GameForm.BattleRoutines.cs"));
var microSourcePath = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(sourcePath))!, "../Pets/GameForm.MicroOperations.cs");
var methods = Extract(sourcePath, "RunBattleRoutineAsync", "ExecuteBattleRoutineAsync", "RunBattleActionStageAsync", "GetRoutineSkillPp")
    .Concat(Extract(microSourcePath, "HasMicroOperationTarget", "RunMicroActionStageAsync"));
var fixture = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixture.cs.txt"));
var testSource = CSharpSyntaxTree.ParseText(fixture.Replace("/* Extracted methods */", string.Join("\n", methods), StringComparison.Ordinal));
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
    .Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("RoutineCleanupFixture", [testSource], references,
    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
using var output = new MemoryStream();
var result = compilation.Emit(output);
if (!result.Success)
    throw new InvalidOperationException(string.Join(Environment.NewLine, result.Diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)));
var fixtureType = Assembly.Load(output.ToArray()).GetType("GameForm", throwOnError: true)!;
await (Task)fixtureType.GetMethod("Check")!.Invoke(null, null)!;

static IEnumerable<string> Extract(string path, params string[] names)
{
    var source = CSharpSyntaxTree.ParseText(File.ReadAllText(path));
    var gameForm = source.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>()
        .Single(declaration => declaration.Identifier.ValueText == "GameForm");
    return names.Select(name =>
        gameForm.Members.OfType<MethodDeclarationSyntax>().Single(method => method.Identifier.ValueText == name).ToFullString());
}

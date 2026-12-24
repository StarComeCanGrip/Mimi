using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

internal static class SelfTests
{
    public static void Run(string reportPath)
    {
        var cases = new (string Name, string Members, int Removed)[]
        {
            ("constant-writes", "public static int Run(){ int state=1; state=2; state=unchecked(int.MaxValue+1); return 7; }", 1),
            ("embedded-side-effects", "static int n; static bool Next()=>n++<3; public static int Run(){ int state=1; while(Next()) state=2; if(Next()) state=3; else state=4; return n; }", 1),
            ("label-target", "public static int Run(){int state=1; int n=0; again: state=2; if(n++<2) goto again; return n;}", 1),
            ("switch-section", "public static int Run(){int state=1; int n=Environment.TickCount; switch(n%2){case 0: state=2; break; default: state=3; break;} return 8;}", 1),
            ("try-finally", "static int n; public static int Run(){int state=1; try {state=2; throw new Exception();} catch(Exception){state=3; n++;} finally {state=4; n++;} return n;}", 1),
            ("live-value", "public static int Run(){int state=1; state=2; return state;}", 0),
            ("read-in-condition", "public static int Run(){int state=1; if(state==1) state=2; return 9;}", 0),
            ("side-effect-initializer", "static int n; static int Next()=>++n; public static int Run(){int state=Next(); state=2; return n;}", 0),
            ("side-effect-assignment", "static int n; static int Next()=>++n; public static int Run(){int state=1; state=Next(); return n;}", 0),
            ("nameof-read", "public static string Run(){int state=1; return nameof(state);}", 0),
            ("compound-write", "public static int Run(){int state=1; state+=2; return 7;}", 0),
            ("expression-write", "public static int Run(){int state=1; return (state=2);}", 0),
            ("lambda-capture", "public static int Run(){int state=1; Action a=()=>state=2; a(); return a.Target==null?0:1;}", 0),
            ("local-function-capture", "public static int Run(){int state=1; void Assign(){state=2;} Assign(); return 4;}", 0),
            ("same-spelling-different-symbols", "static int Live(){int state=5; return state;} public static int Run(){int state=1; state=2; return Live();}", 1),
            ("lambda-local", "public static int Run(){Func<int> f=()=>{int state=1; state=2; return 5;}; return f();}", 1),
            ("ref-use", "public static int Run(){int state=1; ref int alias=ref state; alias=2; return alias;}", 0),
            ("address-use", "public static unsafe int Run(){int state=1; int* pointer=&state; return *pointer;}", 0),
            ("multiple-declaration", "public static int Run(){int state=1, other=2; state=3; other=4; return 8;}", 0),
            ("const-declaration", "public static int Run(){const int state=1; return 4;}", 0),
            ("other-numeric-type", "public static int Run(){long state=1; state=2; return 4;}", 0),
            ("declaration-comment", "public static int Run(){int state=1; // explanation\n state=2; return 4;}", 0),
            ("assignment-comment", "public static int Run(){int state=1; state= /* explanation */ 2; return 4;}", 0),
            ("conditional-directive", "public static int Run(){\n#if DEBUG\nint state=1; state=2;\n#endif\nreturn 4;}", 0),
            ("async-owner", "static async Task<int> Work(){int state=1; await Task.Yield(); state=2; return 3;} public static int Run()=>Work().GetAwaiter().GetResult();", 0),
            ("iterator-owner", "static IEnumerable<int> Work(){int state=1; state=2; yield return 3;} public static int Run()=>Work().Single();", 0),
            ("property-accessor", "static int n; static int Value {set{int state=1; state=2; n=value;}} public static int Run(){Value=9; return n;}", 1),
            ("nested-owner-kept", "static async Task<int> Work(){int state=1; Func<int> f=()=>{int inner=1; inner=2; return 3;}; await Task.Yield(); state=2; return f();} public static int Run()=>Work().GetAwaiter().GetResult();", 1),
            ("for-embedded-body", "public static int Run(){int state=1; int n=0; for(;n<4;n++) state=2; return n;}", 1),
            ("do-embedded-body", "public static int Run(){int state=1; int n=0; do state=2; while(n++<3); return n;}", 1)
        };
        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
            .Select(path => MetadataReference.CreateFromFile(path)).ToArray();
        var reports = new List<object>();
        var descriptor = new DiagnosticDescriptor("CS0219", "candidate", "candidate", "test", DiagnosticSeverity.Warning, true);
        foreach (var test in cases)
        {
            string source = "using System; using System.Linq; using System.Collections.Generic; using System.Threading.Tasks; public class Fixture {" + test.Members + "}";
            var tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.CSharp12, preprocessorSymbols: ["DEBUG"]));
            var compilation = CSharpCompilation.Create("DeadLocalFixture", [tree], references,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));
            var diagnostics = compilation.GetDiagnostics();
            if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error))
                throw new InvalidOperationException(test.Name + ": input errors: " + string.Join("\n", diagnostics));
            // Also nominate live locals to prove the semantic checks do not trust warning IDs alone.
            var nominated = tree.GetRoot().DescendantNodes().OfType<VariableDeclaratorSyntax>()
                .Select(v => Diagnostic.Create(descriptor, v.Identifier.GetLocation()));
            var strict = DeadStateLocals.Rewrite(compilation.GetSemanticModel(tree), nominated);
            var actual = DeadStateLocals.Rewrite(compilation.GetSemanticModel(tree), diagnostics);
            if (strict.Variables.Count != test.Removed || actual.Variables.Count != test.Removed)
                throw new InvalidOperationException($"{test.Name}: expected {test.Removed}; actual warnings {actual.Variables.Count}, forced candidates {strict.Variables.Count}.");
            if (test.Removed == 0 && (strict.Text != source || actual.Text != source))
                throw new InvalidOperationException(test.Name + ": refused input was changed.");
            var updated = compilation.ReplaceSyntaxTree(tree, CSharpSyntaxTree.ParseText(actual.Text, (CSharpParseOptions)tree.Options));
            var errors = updated.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
            if (errors.Length != 0) throw new InvalidOperationException(test.Name + ": output errors: " + string.Join("\n", errors.Select(d => d.ToString())));
            var secondTree = updated.SyntaxTrees.Single();
            var second = DeadStateLocals.Rewrite(updated.GetSemanticModel(secondTree), updated.GetDiagnostics());
            if (second.Text != actual.Text) throw new InvalidOperationException(test.Name + ": non-idempotent transformation.");
            string before = Execute(compilation), after = Execute(updated);
            if (before != after) throw new InvalidOperationException(test.Name + ": output changed: " + before + " -> " + after);
            reports.Add(new { name = test.Name, removed = actual.Variables.Count, actual.RemovedStatements,
                actual.RetainedEmptyStatements, strict.Skipped, before, after, idempotent = true });
        }
        File.WriteAllText(reportPath, JsonSerializer.Serialize(new { passed = true, cases = reports.Count, results = reports }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Passed {reports.Count} compiled transformation cases, including side effects, labels, captures, ref use, async, iterators and trivia.");
    }

    private static string Execute(CSharpCompilation compilation)
    {
        using var stream = new MemoryStream();
        var result = compilation.Emit(stream);
        if (!result.Success) throw new InvalidOperationException(string.Join("\n", result.Diagnostics));
        stream.Position = 0;
        var context = new AssemblyLoadContext("dead-local-self-test", isCollectible: true);
        try
        {
            var assembly = context.LoadFromStream(stream);
            return JsonSerializer.Serialize(assembly.GetType("Fixture")!.GetMethod("Run")!.Invoke(null, null));
        }
        finally { context.Unload(); }
    }
}

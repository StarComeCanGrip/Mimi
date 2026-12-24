"""Exercise semantic pruning with real compilations, including live delegate and interface roots."""
from pathlib import Path
import json
import subprocess
import sys

root = Path(__file__).resolve().parents[1]
work = Path(sys.argv[1]).resolve()
work.mkdir(parents=True, exist_ok=True)
tool = root / "tools/PruneGeneratedTypes/bin/Debug/net8.0/PruneGeneratedTypes.dll"


def run(args, cwd=work):
    result = subprocess.run(args, cwd=cwd, capture_output=True, encoding="utf-8", errors="replace")
    if result.returncode:
        raise RuntimeError(result.stdout + result.stderr)
    return result.stdout


(work / "Fixture.csproj").write_text('''<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup>
</Project>''', encoding="utf-8")
(work / "Program.cs").write_text('''using System.Runtime.CompilerServices;
public static partial class Probe
{
    private interface IWork { int Work(); }
    private abstract class Base { public abstract int Virtual(); }
    [CompilerGenerated]
    private sealed class Used : Base, IWork
    {
        public int Work() { return 11; }
        public override int Virtual() { return 12; }
        public int Direct() { return 13; }
        public int Delegate() { return 14; }
        public T Generic<T>(T value) { return value; }
        public int MutualA(int n) { return n == 0 ? 15 : MutualB(n - 1); }
        private int MutualB(int n) { return MutualA(n); }
        public int DeadA() { return DeadB(); }
        private int DeadB() { return DeadA(); }
        public int DeadEffect() { Console.WriteLine("must never run"); return 1; }
        public string Named() { return "retained by nameof"; }
        public string Reflected() { return "retained by a literal"; }
        public int Overloaded() { return 16; }
        public int Overloaded(int value) { return value; }
        [Obsolete] public int Attributed() { return 17; }
    }
    [CompilerGenerated]
    private sealed class Unused
    {
        private static readonly Unused Self = new();
        public int Dead() { return 22; }
    }
    private sealed class Business { public int UnusedButNotCompilerGenerated() { return 23; } }
    public static void Main() => Run();
}
''', encoding="utf-8")
(work / "Roots.cs").write_text('''public static partial class Probe
{
    private static void Run()
    {
        var value = new Used();
        IWork contract = value;
        Base parent = value;
        Func<int> callback = value.Delegate;
        Console.WriteLine($"{contract.Work()}:{parent.Virtual()}:{value.Direct()}:{callback()}:{value.Generic(18)}:{value.MutualA(2)}:{nameof(Used.Named)}:{nameof(Used.Overloaded)}:Reflected");
    }
}
''', encoding="utf-8")
run(["dotnet", "build", "Fixture.csproj", "-c", "Debug", "--nologo", "-v:q"])
before = run(["dotnet", "bin/Debug/net8.0/Fixture.dll"])
inputs = run(["dotnet", "msbuild", "Fixture.csproj", "-t:ResolveReferences", "-p:Configuration=Debug",
              "-getProperty:DefineConstants,OutputType,AssemblyName", "-getItem:Compile,ReferencePath", "-nologo"])
(work / "inputs.json").write_text(inputs, encoding="utf-8")
run(["dotnet", str(tool), str(work / "inputs.json"), str(work / "removals.json"), "apply"])
result = json.loads((work / "removals.json").read_text())
assert result["removedTypes"] == 1
assert {m["name"] for m in result["methods"]} == {"DeadA", "DeadB", "DeadEffect"}
text = (work / "Program.cs").read_text()
for name in ["Work", "Virtual", "Direct", "Delegate", "Generic", "MutualA", "MutualB", "Named", "Reflected", "Overloaded", "Attributed", "UnusedButNotCompilerGenerated"]:
    assert name in text, name
run(["dotnet", "build", "Fixture.csproj", "-c", "Debug", "--nologo", "-v:q"])
after = run(["dotnet", "bin/Debug/net8.0/Fixture.dll"])
assert before == after
run(["dotnet", str(tool), str(work / "inputs.json"), str(work / "second-pass.json"), "scan"])
second = json.loads((work / "second-pass.json").read_text())
assert second["removedTypes"] == 0 and second["removedMethods"] == 0
(work / "verified.json").write_text(json.dumps({"passed": True, "removedTypes": 1, "removedMethods": 3,
    "retainedRootKinds": ["interface", "override", "direct", "delegate", "generic", "mutual calls", "nameof", "literal", "overload group", "attribute", "business class", "partial source"],
    "idempotent": True, "output": after}, indent=2), encoding="utf-8")
print("Generated-method pruning fixture passed: real output unchanged, dead methods removed, all live roots retained, second pass empty.")

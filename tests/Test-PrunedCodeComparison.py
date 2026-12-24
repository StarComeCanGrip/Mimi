"""Verify approved method removal, compiler artifacts, and rejection of unrelated edits."""
from pathlib import Path
import json
import shutil
import subprocess
import sys

root = Path(__file__).resolve().parents[1]
work = Path(sys.argv[1]).resolve()
work.mkdir(parents=True, exist_ok=True)
pruner = root / "tools/PruneGeneratedTypes/bin/Debug/net8.0/PruneGeneratedTypes.dll"
comparer = root / "tests/ScaffoldingChecks/bin/Debug/net8.0/ScaffoldingChecks.dll"


def run(args, expected=0):
    result = subprocess.run(args, cwd=work, capture_output=True, encoding="utf-8", errors="replace")
    if result.returncode != expected:
        raise RuntimeError(result.stdout + result.stderr)
    return result.stdout


(work / "Fixture.csproj").write_text('''<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup>
</Project>''', encoding="utf-8")
source = '''using System.Runtime.CompilerServices;
public record Data(int Number);
public static class Probe
{
    [CompilerGenerated]
    private sealed class Cache
    {
        public int Keep(int x) { var tag = new { Number = x }; return new Func<int>(() => tag.Number + 1)(); }
        public int Drop(int x) { return new Func<int>(() => x + 2)(); }
    }
    public static int Entry(int x) { return new Cache().Keep(new Data(x).Number); }
    public static int PublicContract() { return 18; }
}
'''
(work / "Source.cs").write_text(source, encoding="utf-8")
run(["dotnet", "build", "Fixture.csproj", "-c", "Debug", "--nologo", "-v:q"])
for label in ["before", "after"]:
    (work / label).mkdir(exist_ok=True)
    shutil.copy2(root / "src/Mimi.Security/bin/Debug/net8.0/Mimi.Security.dll", work / label / "Mimi.Security.dll")
shutil.copy2(work / "bin/Debug/net8.0/Fixture.dll", work / "before/Mimi.dll")
inputs = run(["dotnet", "msbuild", "Fixture.csproj", "-t:ResolveReferences", "-p:Configuration=Debug",
              "-getProperty:DefineConstants,OutputType,AssemblyName", "-getItem:Compile,ReferencePath", "-nologo"])
(work / "inputs.json").write_text(inputs, encoding="utf-8")
run(["dotnet", str(pruner), str(work / "inputs.json"), str(work / "removals.json"), "apply"])
removals = json.loads((work / "removals.json").read_text())
assert [m["name"] for m in removals["methods"]] == ["Drop"]
(work / "approved.json").write_text(json.dumps({"files": [{"file": "Mimi/Source.cs", "groups": [
    {"metadataType": "Probe+Cache", "methods": ["Drop"]}]}]}), encoding="utf-8")
pruned = (work / "Source.cs").read_text()
cases = [
    ("approved-only", pruned, 0),
    ("changed-retained-lambda", pruned.replace("tag.Number + 1", "tag.Number + 7"), 1),
    ("removed-public-contract", pruned.replace("    public static int PublicContract() { return 18; }\n", ""), 1),
]
results = []
for label, text, expected in cases:
    (work / "Source.cs").write_text(text, encoding="utf-8")
    run(["dotnet", "build", "Fixture.csproj", "-c", "Debug", "--nologo", "-v:q"])
    shutil.copy2(work / "bin/Debug/net8.0/Fixture.dll", work / "after/Mimi.dll")
    run(["dotnet", str(comparer), str(work / "before"), str(work / "after"), str(work / "approved.json"),
         str(work / (label + ".json")), "--pruned-methods"], expected)
    report = json.loads((work / (label + ".json")).read_text())
    assert report["passed"] == (expected == 0)
    if expected == 0:
        assert report["removedMembers"] == 1 and len(report["removedGeneratedTypes"]) == 1
    results.append({"case": label, "accepted": expected == 0})
(work / "Source.cs").write_text(pruned, encoding="utf-8")
(work / "verified.json").write_text(json.dumps({"passed": True, "cases": results}, indent=2), encoding="utf-8")
print("Compiled comparison passed its control and rejected a changed retained lambda and an unapproved public-method deletion.")

"""Exercise partition recovery and reject hidden input uses or observable work.

Run from Mimi after building RestoreConstantLookup and ConstantLookupChecks.
"""
from pathlib import Path
import json
import subprocess
import tempfile

tool = Path("tools/RestoreConstantLookup/bin/Debug/net8.0-windows/RestoreConstantLookup.dll").resolve()
check = Path("tests/ConstantLookupChecks/bin/Debug/net8.0-windows/ConstantLookupChecks.dll").resolve()
fixture = """public static class LookupFixture {
    public static int Lookup(uint input) {
        int result;
        if (input < 2) result = -7;
        else if (input <= 4) result = 6;
        else if (input == 0xffffffffu) result = 100;
        else if (input > 0x7fffffffu) result = 9;
        else {
            switch (input) {
                case 10: return 12;
                case 20: return 15;
                default: return 0;
            }
        }
        return result;
    }
}
"""
with tempfile.TemporaryDirectory(prefix="mimi-lookup-") as temp:
    root = Path(temp)
    project = '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net8.0-windows</TargetFramework><AssemblyName>Mimi</AssemblyName></PropertyGroup></Project>'
    before = root / "before"
    before.mkdir()
    (before / "Fixture.csproj").write_text(project, encoding="utf-8")
    source = before / "Fixture.cs"
    source.write_text(fixture, encoding="utf-8")
    def build(folder):
        subprocess.run(["dotnet", "build", str(folder / "Fixture.csproj"), "--nologo", "-v", "quiet"], check=True)
        return folder / "bin/Debug/net8.0-windows"
    old_output = build(before)
    after = root / "after"
    after.mkdir()
    (after / "Fixture.csproj").write_text(project, encoding="utf-8")
    candidate = after / "Fixture.cs"
    report = root / "partitions.json"
    def recover():
        return subprocess.run(["dotnet", str(tool), str(source), str(old_output), "LookupFixture", "Lookup", str(candidate), str(report)], capture_output=True, text=True, encoding="utf-8", errors="replace")
    result = recover()
    assert result.returncode == 0, result.stderr
    proof = json.loads(report.read_text(encoding="utf-8"))
    assert proof["allInputUsesAreConstantPredicates"]
    new_output = build(after)
    subprocess.run(["dotnet", str(check), str(old_output), str(new_output), "LookupFixture", "Lookup", "Lookup", str(report), str(root / "comparison.json")], check=True)
    retained = candidate.read_bytes()
    cases = {
        "arithmetic input": "return (int)(input + 1);",
        "copied input": "uint copy = input; return 0;",
        "input reassignment": "input = 0; return 0;",
        "observable call": "System.Console.WriteLine(input); return 0;",
        "external field": "return (int)External.Value;",
        "indirect boundary": "uint boundary = 5; if (input < boundary) return 1; return 0;",
        "fractional boundary": "if (input < 0.5m) return 1; return 0;",
        "conditional source": "\n#if DEBUG\nreturn (int)input;\n#else\nreturn 0;\n#endif\n",
        "exception path": "throw new System.Exception();",
    }
    for label, body in cases.items():
        source.write_text("public static class LookupFixture { public static int Lookup(uint input) {" + body + "} }", encoding="utf-8")
        result = recover()
        assert result.returncode != 0, label
        assert any(message in result.stderr for message in ("Unsupported", "Input", "Non-local", "Assignment")), (label, result.stderr)
        assert candidate.read_bytes() == retained, label
    print("PASS: signed results, unsigned boundaries, ranges, switches, and 9 rejected unsafe source shapes.")

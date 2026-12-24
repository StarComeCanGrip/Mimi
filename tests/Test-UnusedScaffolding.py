"""Exercise the real remover, including references hidden from the syntax tree.

Run from Mimi after building tools/RemoveUnusedScaffolding.
"""
import json
from pathlib import Path
import subprocess
import tempfile

tool = Path("tools/RemoveUnusedScaffolding/bin/Debug/net8.0/RemoveUnusedScaffolding.dll").resolve()


def group(index, *, initializer="", body=None, attribute="", visibility="internal"):
    field = f"SentinelUnusedField{index:03}"
    check = f"SentinelUnusedCheck{index:03}"
    getter = f"SentinelUnusedGetter{index:03}"
    return f"""
    {attribute} {visibility} static object {field}{initializer};
    internal static bool {check}() {{ return {field} == null; }}
    internal static object {getter}() {{ {body or f'return {field};'} }}
"""


with tempfile.TemporaryDirectory(prefix="mimi-scaffolding-") as temp:
    root = Path(temp)
    source = root / "src"
    source.mkdir()
    cases = [
        group(0),  # The only removable group; keep its containing type and cctor.
        group(1),  # Real method reference in another file.
        group(2),  # Reflection/name reference in a string.
        group(3),  # Reference under disabled #if.
        group(4, initializer=" = new object()"),
        group(5, body="System.Console.WriteLine(1); return SentinelUnusedField005;"),
        group(6, attribute="[System.Obsolete]"),
        group(7, visibility="public"),
        group(8),  # Comment reference retained conservatively.
        group(9),  # Real field reference in another file.
    ]
    original = "namespace Fixtures; partial class Example {\nstatic Example() { System.Console.WriteLine(42); }\n" + "".join(cases) + "}\n"
    (source / "Example.cs").write_text(original, encoding="utf-8")
    (source / "References.cs").write_text('''namespace Fixtures;
partial class Example {
    static object Use() { _ = SentinelUnusedCheck001(); return SentinelUnusedField009; }
    const string Name = "SentinelUnusedGetter002";
    // SentinelUnusedField008 must be retained.
#if NEVER_ENABLED
    object Hidden() => SentinelUnusedGetter003();
#endif
}
''', encoding="utf-8")
    excluded = source / "Deobfuscation"
    excluded.mkdir()
    runtime = "namespace Fixtures; class Runtime {" + group(10) + "}"
    (excluded / "Runtime.cs").write_text(runtime, encoding="utf-8")
    report = root / "report.json"
    def run(mode):
        subprocess.run(["dotnet", str(tool), str(source), str(report), mode], check=True)
        return json.loads(report.read_text(encoding="utf-8"))
    scanned = run("scan")
    assert (source / "Example.cs").read_text(encoding="utf-8") == original
    assert scanned["removedGroups"] == 1, scanned
    applied = run("apply")
    result = (source / "Example.cs").read_text(encoding="utf-8")
    assert applied["removedGroups"] == 1
    assert "SentinelUnusedField000" not in result
    assert "static Example() { System.Console.WriteLine(42); }" in result
    for index in range(1, 10):
        assert f"SentinelUnusedField{index:03}" in result
    assert (excluded / "Runtime.cs").read_text(encoding="utf-8") == runtime
    assert run("apply")["removedGroups"] == 0
    print("PASS: removable group, 10 retention cases, scan purity, type initializer preservation, and idempotence.")

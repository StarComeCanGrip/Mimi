"""Build synthetic IL and require both behavioral equality and actual coverage.

Run from Mimi: py -3 tests/Test-DispatchRecovery.py
"""
import json
from pathlib import Path
import subprocess

root = Path(__file__).resolve().parent.parent
reports = root.parent / "docs"
artifacts = root / "artifacts/restoration-20261130"


def run(*args):
    subprocess.run(list(map(str, args)), cwd=root, check=True, timeout=60)


for project in ("tools/SourceRecovery/SourceRecovery.csproj", "tests/SourceRecoveryChecks/SourceRecoveryChecks.csproj",
                "tests/DispatchRecoveryFixtures/DispatchRecoveryFixtures.csproj"):
    run("dotnet", "build", project, "--nologo", "-v", "quiet")

runner = root / "tests/SourceRecoveryChecks/bin/Debug/net8.0/SourceRecoveryChecks.dll"
original = artifacts / "dispatch-fixture/SourceRecoveryChecks.dll"
cleaned = artifacts / "dispatch-fixture-cleaned/SourceRecoveryChecks.dll"
expectations = reports / "Mimi-分发跳转合成用例-2026-11-30.json"
transformation = reports / "Mimi-分发跳转合成转换-2026-11-30.json"
before = reports / "Mimi-分发跳转转换前行为-2026-11-30.json"
after = reports / "Mimi-分发跳转转换后行为-2026-11-30.json"
run("dotnet", root / "tests/DispatchRecoveryFixtures/bin/Debug/net8.0/DispatchRecoveryFixtures.dll", runner, original, expectations)
run("dotnet", runner, original, before)
run("dotnet", root / "tools/SourceRecovery/bin/Debug/net8.0/SourceRecovery.dll", original, cleaned, transformation)
run("dotnet", runner, cleaned, after)

old = json.loads(before.read_text(encoding="utf-8"))
new = json.loads(after.read_text(encoding="utf-8"))
assert old == new, [(a, b) for a, b in zip(old, new) if a != b]
report = json.loads(transformation.read_text(encoding="utf-8"))
checks = []
for test in json.loads(expectations.read_text(encoding="utf-8")):
    method = next((item for item in report["methodReports"] if "::" + test["method"] + "(" in item["method"]), {})
    edges = method.get("dispatchEdges", [])
    assert bool(edges) == test["mustSpecialize"], (test, method)
    assert not test["mustPreserveStores"] or any(edge["stores"] for edge in edges), (test, method)
    checks.append({"method": test["method"], "edges": len(edges), "preservedStores": sum(len(edge["stores"]) for edge in edges)})
result = {"passed": True, "observations": len(old), "fixtureChecks": checks, "allMethodsStackVerified": report["allMethodsStackVerified"]}
(reports / "Mimi-分发跳转合成验证-2026-11-30.json").write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")
print(f"PASS: {len(old)} observations; actual transformation coverage verified for {len(checks)} IL cases.")

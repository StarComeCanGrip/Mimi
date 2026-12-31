"""Build a text-only source snapshot from the full development workspace."""
import hashlib
import os
import re
import tempfile
from pathlib import Path
from zipfile import ZipFile, ZipInfo, ZIP_DEFLATED

ROOT = Path(__file__).resolve().parents[1]
NAME = "源码-R4"
OUT = ROOT / "artifacts" / "R4" / (NAME + ".zip")
SIM = "src/Mimi/MxClient/Core/Combat/Simulation/"
CHECKS = "tests/CombatRecoveryChecks/Simulation/"
SKILL = ".agents/skills/mimi-battle-turn/"
MANIFEST = "docs/文件清单.sha256"
TEXT = set(".cs .csproj .resx .py .ps1 .cmd .manifest .cpp .cu .h .md .config .txt".split())
SKIP = set("bin obj artifacts replay-video __pycache__ .vs .git archive .venv node_modules".split())


def read(name):
    return (ROOT / name).read_text(encoding="utf-8-sig")


def selected():
    yield from ("Mimi.sln", "global.json", ".gitignore", "build.cmd", SIM + "Zero/league30.json")
    for folder in ("src", "tests", "tools", "scripts", SKILL):
        for base, dirs, files in os.walk(ROOT / folder):
            # The replay archive is a production C# module. Keep other archives out.
            replay = Path(base) == ROOT / "src/Mimi/MxClient/Core/Replay"
            dirs[:] = [d for d in dirs if (d.lower() not in SKIP or (replay and d == "Archive"))
                       and not d.startswith(".")
                       and not (Path(base) / d).is_junction()]
            for file in files:
                path = Path(base) / file
                key = path.relative_to(ROOT).as_posix()
                if key in ("scripts/Pack-Source.ps1", "scripts/package_source.py",
                           CHECKS + "Forum/INDEX.md"):
                    continue
                if folder == SKILL:
                    if path.suffix == ".md" or key == SKILL + "references/combos.json":
                        yield key
                elif path.suffix.lower() in TEXT or (
                    key.startswith("tests/ControlGuardChecks/Synthetic/") and path.suffix == ".json"
                ):
                    yield key
    for fixture in ("dis", "luna", "poison-duel", "veil", "violet", "from-record"):
        yield CHECKS + fixture + ".json"
    for file in ("NativeBattlePlayer.as", "fast-export.html", "export_fast.py"):
        yield "content/replay-video/" + file
    for file in (ROOT / "docs").iterdir():
        if file.suffix in (".md", ".txt") and file.name not in (
            "对局复盘-2026-12-26.md", "原生视频对照实录迭代-2026-12-09.md", "源码导读.md"
        ):
            yield "docs/" + file.name


def exports():
    for key in selected():
        if (ROOT / key).is_symlink() or not (ROOT / key).resolve().is_relative_to(ROOT):
            raise ValueError(key)
        if key.endswith("/BattleMarkImageResources.cs"):
            yield key, """using System.IO;

namespace MxClient.Core.Resources;

// Artwork omitted from the source distribution.
internal static class BattleMarkImageResources
{
    internal static byte[]? hBYgz9lhinL(string? P_0) => null;
    internal static Stream? cpEgzkhQpZm(string? P_0) => null;
}
""".encode()
            continue
        data = (ROOT / key).read_bytes()
        if key == CHECKS + "Zero/README.md":
            data = data.replace(b"../../../../artifacts/ZeroTrial/league30/report.md",
                                "../../../../docs/系别模型训练报告.md".encode())
        yield key, data
    yield "README.md", read("docs/源码导读.md").encode()
    yield "docs/系别模型训练报告.md", read("artifacts/ZeroTrial/league30/report.md").encode()
    demo, = re.findall(r"^~~~python\n(.*?)^~~~$", read("docs/zero-selfplay-training.md"), re.M | re.S)
    yield "examples/train_demo.py", demo.encode()


def collect():
    links = read("src/Mimi/MxClient/Core/CommunityLinks.cs")
    current, legacy = re.findall(r'(?:DefaultGroupNumber = |config.QqGroup == )"(\d+)"', links)
    old_a, old_b = re.search(r'Trim\(\) is "([^"]+)" or "([^"]+)"', links).groups()
    replacements = {current: "10000001", legacy: "10000002",
                    old_a: "https://example.invalid/group/old-a", old_b: "https://example.invalid/group/old-b"}
    unsafe = re.compile(
        r"(?i)\x00|\b[C-Z]:[\\/]+(?:Users|桌面)[\\/]|-----BEGIN [A-Z ]*PRIVATE KEY"
        r"|\b(?:sk-[a-z0-9_-]{15,}|gh[pso]_[a-z0-9_]{18,}|Bearer\s+[a-z\d._-]{16,}|AKIA[A-Z\d]{16})"
        r"|(?:password|authorization|apikey|[a-z]+Token)\s*[:=]\s*[\x22\x27][^\x22\x27\n]{12,}"
        r"|[a-z\d+/]{500,}"
    )
    files = {}
    for key, data in exports():
        for real, sample in replacements.items():
            data = data.replace(real.encode(), sample.encode())
        if unsafe.search(data.decode("utf-8-sig")) or key in files:
            raise ValueError("Review before sharing: " + key)
        files[key] = data
    for base in ("MxClient", "Mimi", "Properties"):
        for source in (ROOT / "src/Mimi" / base).rglob("*"):
            if source.suffix.lower() in {".cs", ".resx", ".cu"} and source.relative_to(ROOT).as_posix() not in files:
                raise ValueError(f"Missing application source: {source.relative_to(ROOT)}")
    if len({k.casefold() for k in files}) != len(files):
        raise ValueError("Case collision")
    files[MANIFEST] = "".join(
        f"{hashlib.sha256(files[k]).hexdigest()}  {k}\n" for k in sorted(files)
    ).encode()
    return files


def main():
    files = collect()
    OUT.parent.mkdir(exist_ok=True)
    with tempfile.TemporaryDirectory(dir=OUT.parent) as tmp:
        target = Path(tmp) / OUT.name
        with ZipFile(target, "w") as archive:
            for key in sorted(files):
                archive.writestr(ZipInfo(NAME + "/" + key), files[key], ZIP_DEFLATED, compresslevel=9)
        with ZipFile(target) as archive:
            for key, data in files.items():
                if archive.read(NAME + "/" + key) != data:
                    raise ValueError(key)
        target.replace(OUT)
    print(OUT, len(files), "files", OUT.stat().st_size, "bytes")
    print("SHA256", hashlib.sha256(OUT.read_bytes()).hexdigest())


if __name__ == "__main__":
    main()

"""Generate the per-species references embedded by Mimi. Run from any directory."""
import argparse
from collections import defaultdict
import json
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "tests/CombatRecoveryChecks/Simulation/Forum/forum-152843.json"
REF = ROOT / ".agents/skills/mimi-battle-turn/references"
THREAD = "https://17roco.gamebbs.qq.com/forum.php?mod=viewthread&tid=152843"

# These tactical guides supplement the forum mechanics. Keep the full source
# for per-slot prompts, passive traits and BattleAccuracy.FromForum.
TACTICS_ONLY = {2744, 3109, 3174, 3229, 3305, 3307}

# For a hand-written species, only supplement these reviewed alternative moves.
# New guides default to no forum overrides until their extra moves are reviewed.
EXTRA = {
    2542: {1954, 1442}, 2792: {1284}, 2908: {1194, 344}, 3004: {1284},
    3147: {3210, 3215, 2224}, 3300: {1647, 2349, 1795, 1431, 1305},
    3362: {3812, 3814}, 3366: {1930, 1442}, 3406: {3909}, 3443: {1310, 512},
}


def pages():
    guides = {int(key): file for file, key in re.findall(
        r'references/([\w-]+\.md)" LogicalName="Mimi\.BattleTurnSkill\.(\d+)"',
        (ROOT / "src/Mimi/Mimi.csproj").read_text(encoding="utf-8"))}
    common = {int(p.stem[5:]): p.name for p in REF.glob("move-*.md")}
    records = defaultdict(list)
    definitions = defaultdict(set)
    for entry in json.loads(SOURCE.read_text(encoding="utf-8")):
        species = entry["Species"]
        records[species].append(entry)
        for m in entry["Moves"]:
            if "ForumHeader" in m:
                definitions[m["Name"]].add((m["Id"], m["Text"]))

    index = ["# 宠物技能测试速查", "",
             "按种族号打开资料，再按实际携带的技能编号查对应段。手写专精与通用技优先。※ 表示原表只给了参照关系。", "",
             "| 种族 | 宠物 | 技能与编号 |", "| ---: | --- | --- |"]
    for species, entries in sorted(records.items(), reverse=True):
        entry = entries[0]
        if any(e[k] != entry[k] for e in entries for k in ("Traits", "Moves", "Name")):
            raise ValueError(f"Conflicting records for {species}")
        name = entry["Name"]
        guide = guides.get(species)
        if species in TACTICS_ONLY:
            guide = None
        sources = "、".join(f"[第{e['Page']}页{e['Floor']}楼]({THREAD}&page={e['Page']}#pid{e['PostId']})"
                           for e in entries)
        lines = [f"# {name}（{species}）", "", f"论坛技能测试见{sources}。仅核对实际配招。"]
        links = []
        if guide:
            lines.append(f"优先读[手写专精](../{guide})。下方仅补充其他配招。")
        elif entry["Traits"]:
            lines.extend(["", "## 特性", "", entry["Traits"]])
        titles = []
        for m in entry["Moves"]:
            key, title, body = m["Id"], m["Name"], m["Text"]
            alias = "ForumHeader" not in m
            titles.append(f"{title}（{key}）" + ("※" if alias else ""))
            override = common.get(key) or (guide if key not in EXTRA.get(species, ()) else None)
            if override:
                links.append(f"[{title}（{key}）](../{override})")
                continue
            if alias:
                ref = re.match(r"效果参照([^（。]+)", body)
                variants = definitions.get(ref[1]) if ref else None
                if variants and len(variants) == 1:
                    base, text = next(iter(variants))
                    if base not in common and base != key:
                        body += f"\n\n参照技能「{ref[1]}」（{base}）的测试如下，仅参考效果，差异按上文。\n{text}"
            if re.search(r"^## ", body, re.M):
                raise ValueError(f"Unexpected heading in {species}/{key}")
            lines.extend(["", f"## 技能 {key} {title}", "", body])
        if links:
            lines.extend(["", "## 已有详解", "", "、".join(links)])
        index.append(f"| {species} | [{name}]({species}.md) | {'、'.join(titles)} |")
        yield f"{species}.md", "\n".join(lines) + "\n"
    yield "index.md", "\n".join(index) + "\n"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true")
    parser.add_argument("--output", type=Path, default=REF / "forum")
    args = parser.parse_args()
    expected = dict(pages())
    if not args.check:
        args.output.mkdir(parents=True, exist_ok=True)
    for file, content in expected.items():
        path = args.output / file
        if path.exists() and path.read_text(encoding="utf-8") == content:
            continue
        if args.check:
            raise SystemExit(f"Missing or outdated: {path}")
        path.write_text(content, encoding="utf-8", newline="\n")
    stale = {p.name for p in args.output.glob("[0-9]*.md")} - expected.keys()
    if stale:
        raise SystemExit(f"Review stale references: {sorted(stale)}")
    print(len(expected) - 1, "species and index OK")


if __name__ == "__main__":
    main()

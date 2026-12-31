"""Audit training rows and paired arenas. Run from the repository root."""
import hashlib
import argparse
import json
from collections import Counter
from pathlib import Path

import numpy as np


parser = argparse.ArgumentParser()
parser.add_argument("--league30", action="store_true")
tiger = parser.parse_args().league30
root = Path("artifacts/ZeroTrial") / ("league30" if tiger else "league29")


def read(name):
    return json.loads((root / f"{name}.json").read_text(encoding="utf-8-sig"))


def catalog(name):
    path = Path("artifacts/BattleLabCancan/data") / f"{name}.json"
    return {v["id"]: v["name"] for v in json.loads(path.read_text(encoding="utf-8-sig"))}


schema = read("schema")
ids, width = schema["ids"], schema["Width"]
old = set(read("../league29/schema" if tiger else "../schema")["ids"])
k = len(ids)
species = [i for i in ids[2:] if i < 0]
skills = [i for i in ids if i > 0]
assert (len(species), len(skills), k) == ((18, 73, 93) if tiger else (17, 69, 88))
assert k == len(set(ids))
if tiger:
    assert set(ids) - old == {-2604, 1448, 1732, 1733, 1734}
assert width == 4 + 2 * (20 + 3 * k)
lead = np.zeros(k, dtype=np.int64)
visited = np.zeros(k, dtype=np.int64)
model = read("gen2")
starts = set()
games = completed = 0
for name in model["datasets"]:
    stats = read(name)["stats"]
    assert {r["Source"] for r in stats} == set(range(10 if tiger else 8)) - {1}
    starts.update((r["Source"], r["Step"]) for r in stats)
    games += len(stats)
    completed += sum(r["Outcome"] is not None for r in stats)
    rows = np.memmap(root / f"{name}.bin", dtype="<f4", mode="r").reshape(-1, width + k + 1)
    assert len(rows) == sum(r["Samples"] for r in stats)
    for offset in range(0, len(rows), 8192):
        batch = rows[offset:offset+8192]
        assert np.isfinite(batch).all()
        for side in (0, 1):
            # Lead species, team HP by species, lead PP by skill. Column zero is unknown.
            base = 24 + side * (20 + 3 * k)
            assert not batch[:, base:base+3*k:k].any()
            assert (batch[:, base:base+k].sum(1) == 1).all()
        pi = batch[:, width:-1]
        assert (pi[:, 0] == -1).all()
        assert np.allclose(pi.clip(min=0).sum(1), 1)
        lead += (batch[:, 24:24+k] > 0).sum(0)
        visited += (pi > 0).sum(0)
assert lead.sum() == model["train"]
assert all(lead[ids.index(i)] > 0 for i in species)
assert all(visited[ids.index(i)] > 0 for i in skills)
valid = {(r["Source"], r["Step"]) for r in read("valid")["stats"]}
assert len(valid) == (54 if tiger else 42) and starts.isdisjoint(valid)
pets, moves = catalog("spirits"), catalog("spirit_skills")
lines = [
    "# 灿灿号 2026-12-29 系别版",
    "",
    f"8 份系别战报涵盖 {len(species)} 只宠物、{len(skills)} 个技能。7 份用于生成自对弈起点，其中一份秒退局只使用初始阵容。另 1 份仅用于新版测试，旧版训练见过该场。",
    "",
    f"两轮自对弈共 {games:,} 局，{completed:,} 局到达终局，训练样本 {model['train']:,} 条，验证样本 {model['valid']:,} 条。选择第 {model['chosen']} 轮权重。",
    "",
    "## 新版对原版",
    "",
    "每个起点和随机种子交换双方再打一局。未决指达到步数或回合上限。换首发沿用训练阵容，未将这些首发组合用作训练起点。相同来源的重复模拟有相关性，不能直接推算真人胜率。",
    "",
    "| 测试 | 每步搜索次数 | 胜 | 负 | 平 | 未决 |",
    "|---|---:|---:|---:|---:|---:|",
]
arenas = [("holdout", "留出战报的 14 个局面", 14), ("challenge", "42 组换首发", 42),
                       ("deeper", "42 组换首发复测", 42), ("full", "8 场原始首发（含训练开局）", 8)]
if tiger:
    lines[0] = "# 灿灿号 2026-12-30 系别版"
    lines[2] = "10 份系别战报涵盖 18 只宠物、73 个技能。9 份提供训练起点，另一份整场留出。两代模型均未用该留出场训练。"
    lines[6] = "## 12 月 30 日版对 12 月 29 日版"
    lines[8] += " 两版均使用本次更新后的模拟器。元夕白鄂专项沿用同一场阵容，换首发复测与综合测试有重叠。"
    arenas = [("holdout", "整场留出的 14 个局面", 14), ("challenge", "54 组换首发", 54),
              ("tiger", "含元夕白鄂阵容的 6 组换首发", 6)]
for name, label, n in arenas:
    data = read(name)
    stats = data["stats"]
    points = Counter((r["Source"], r["Step"]) for r in stats)
    assert len(points) == n and len(set(points.values())) == 1
    if name != "full":
        assert starts.isdisjoint(points) and valid.isdisjoint(points)
    else:
        assert all(step == 0 for _, step in points)
    score = Counter()
    for i in range(0, len(stats), 2):
        a, b = stats[i:i+2]
        assert all(a[f] == b[f] for f in ("Source", "Step", "Seed"))
        assert (a["NetworkSide"], b["NetworkSide"]) == (1, -1)
        for r in (a, b):
            score[None if r["Outcome"] is None else r["Outcome"] * r["NetworkSide"]] += 1
    lines.append(f"| {label} | {data['visits']} | {score[1]} | {score[-1]} | {score[0]} | {score[None]} |")
lines.extend(["", "## 训练覆盖", "", "在场数按训练行的行动方统计，含阵亡待补位。技能计数为搜索分布中该技能有访问的训练行数，不能当作实际出招次数。", ""])
for group, names, total, title in [(species, pets, lead, "宠物"), (skills, moves, visited, "技能")]:
    lines.extend([f"| {title} | ID | 相对上一版词表 | 训练行数 |", "|---|---:|---|---:|"])
    for key in sorted(group, key=lambda v: total[ids.index(v)]):
        lines.append(f"| {names[abs(key)]} | {abs(key)} | {'已有' if key in old else '新增'} | {total[ids.index(key)]:,} |")
    lines.append("")
lines.append("模型 SHA-256 为 " + hashlib.sha256((root / "gen2.net").read_bytes()).hexdigest())
(root / "report.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
print("\n".join(lines[:24]))

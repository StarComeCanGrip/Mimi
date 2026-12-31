"""Verify the split, paired seats and retained weights before reporting a candidate."""
from collections import Counter
import json
from pathlib import Path
from statistics import median
import struct

import numpy as np

root = Path("artifacts/ZeroTrial/ladder10")


def read(name):
    return json.loads((root / (name + ".json")).read_text(encoding="utf-8-sig"))


def network(name):
    with (root / (name + ".net")).open("rb") as f:
        magic, width, count = struct.unpack("<iii", f.read(12))
        assert magic in (0x5A455231, 0x5A455232)
        assert np.fromfile(f, "<i4", count).tolist() == read("schema")["ids"]
        h, = struct.unpack("<i", f.read(4))
        depth = 1 if magic == 0x5A455231 else struct.unpack("<i", f.read(4))[0]
        out = []
        for n in [h] * depth + [count + 1]:
            out.append(np.fromfile(f, "<f4", n * width).reshape(n, width))
            out.append(np.fromfile(f, "<f4", n))
            width = n
        return out


def pairs(name):
    games = read(name)["stats"]
    builds = read(name + ".builds")
    assert len(games) == len(builds) and len(games) % 2 == 0
    values = []
    for i in range(0, len(games), 2):
        a, b = games[i:i + 2]
        assert builds[i] == builds[i + 1]
        assert all(a[k] == b[k] for k in ("Source", "Step", "Seed"))
        assert (a["NetworkSide"], b["NetworkSide"]) == (1, -1)
        values.extend([a["Outcome"], None if b["Outcome"] is None else -b["Outcome"]])
    c = Counter(values)
    return values, f'{c[1]} 胜、{c[-1]} 负、{c[0]} 平、{c[None]} 未决'


def main():
    labels = {"seed": "仅扩词表", "shallowA": "A 单层", "deepA": "A 三层",
              "retainB": "B 三层 96", "retainC": "C 三层 128"}
    lines = ["# 灿灿号训练与系别复核", "",
             "本次使用十场原始对局中的阵容和行动前状态生成 6v6 自对弈。胜负与策略标签来自模拟对局和搜索。"
             "相同阵容可跨集合，验证与挑战各保留不同的首发组合，不能据此估计陌生阵容胜率。", "",
             "|批次|每步搜索|训练完成 / 尝试|训练样本|验证完成 / 尝试|验证样本|",
             "|---|---:|---:|---:|---:|---:|"]
    for batch in "ABC":
        row = []
        for split in ("train", "valid"):
            name = split + batch
            stats = read(name)["stats"]
            assert len(set(g["Seed"] for g in stats)) == len(stats)
            assert {g["Source"] for g in stats} == set(range(10))
            builds = read(name + ".builds")
            assert len(builds) == len(stats)
            for team in builds:
                assert len(team) == 12
                for p in team:
                    assert 0 <= p["Nature"] < 25 and 1 <= p["Bond"] <= 4
                    assert sum(p["Effort"]) == 510 and 0 <= min(p["Effort"]) <= max(p["Effort"]) <= 255
                    assert sum(p["Gear"].values()) == 300
            row.append(f"{sum(g['Outcome'] is not None for g in stats)}/{len(stats)}|{sum(g['Samples'] for g in stats)}")
        lines.append(f"|{batch}|{read(name)['visits']}|{'|'.join(row)}|")
    lines += ["", "各批验证集不同，只比较同一行的训练前后。每批训练 16 轮，按验证集两项损失之和选择。", "",
              "|候选|参数|轮次|胜负均方误差|策略交叉熵|", "|---|---:|---:|---:|---:|"]
    for model in list(labels)[1:]:
        item = read(model)
        epoch = item["chosen"]
        best = item["history"][epoch - 1]
        v, p = item["initial"]
        lines.append(f"|{labels[model]}|{item['parameters']}|{epoch}|{v:.4f} → {best['mse']:.4f}|{p:.4f} → {best['ce']:.4f}|")
    for b, c in zip(network("retainB"), network("retainC"), strict=True):
        assert np.array_equal(b, c[tuple(slice(n) for n in b.shape)])
    lines += ["", "已逐张量验证 C 版保留 B 版全部已有参数。新增输入仅连接原系别词表以外的宠物或技能。", "",
              "## 原系别对测", "",
              "对手为微端内置的 38 宠版。17 组阵容共 102 种首发，每组交换双方，固定配装、随机种子和每步 96 次搜索。"
              "与只扩词表的结果逐局比较，未决单列。", "", "|版本|结果|与仅扩词表结果不同的局数|旧胜未保留|",
              "|---|---|---:|---:|"]
    control, _ = pairs("league_seed")
    regressions = {}
    for model in labels:
        name = "league_" + model
        assert read(name + ".builds") == read("league_seed.builds")
        assert read(name)["visits"] == 96
        for a, b in zip(read(name)["stats"], read("league_seed")["stats"], strict=True):
            assert all(a[k] == b[k] for k in ("Source", "Step", "Seed", "NetworkSide"))
        result, text = pairs(name)
        changed = sum(a != b for a, b in zip(control, result))
        lost = sum(a == 1 and b != 1 for a, b in zip(control, result))
        regressions[model] = lost
        lines.append(f"|{labels[model]}|{text}|{changed}|{lost}|")
    duel, result = pairs("duelCB")
    assert len(duel) == 120
    for g in read("duelCB")["stats"]:
        a, b = divmod(-g["Step"], 10)
        assert (b-a) % 6 == 2
    previous, previous_result = pairs("duelB38")
    assert read("duelB38.builds") == read("duelCB.builds")
    for a, b in zip(read("duelB38")["stats"], read("duelCB")["stats"], strict=True):
        assert all(a[k] == b[k] for k in ("Source", "Step", "Seed", "NetworkSide"))
    lines += ["", "## 新旧天梯候选对测", "",
              f"B 对内置 38 宠版取得 {previous_result}。内置版对新增宠物与技能共用未知标签。",
              f"C 对 B 使用十场天梯的 60 组留出首发，每组换边两局，每步 96 次搜索。C 版取得 {result}。",
              "150 回合或 190 步未结束的对局不算胜负。保留原系别参数不能保证所有新局面都变强。", "",
              "## 实际搜索耗时", "", "18 个系别开局各搜索 4096 次。计时包含搜索和特征计算，受并发负载影响。", ""]
    timing = read("timing")
    ref = {x["source"]: x["move"] for x in timing if x["model"] == "gen2"}
    for model in dict.fromkeys(x["model"] for x in timing):
        rows = [x for x in timing if x["model"] == model]
        assert len(rows) == len(ref) == 18
        same = sum(x["move"] == ref[x["source"]] for x in rows)
        lines.append(f"- {labels.get(model, '内置版')} 中位 {median(x['ms'] for x in rows):.0f} 毫秒，与内置首选相同 {same}/18。")
    flipped = [i for i in range(0, len(duel), 2) if duel[i:i+2] == [-1, -1]]
    same = sum(x["move"] == ref[x["source"]] for x in timing if x["model"] == "retainC")
    # A prior winner that loses with the candidate is a regression even if
    # other openings improved. Never write to the live model selection here.
    gate = dict(oldWinsLost=regressions["retainC"], unchangedOpenings=same,
                newDoubleLosses=len(flipped), unfinished=duel.count(None),
                netWins=duel.count(1)-duel.count(-1))
    gate["eligible"] = (not gate["oldWinsLost"] and same == 18 and not flipped
                        and gate["netWins"] > 0 and not gate["unfinished"])
    gate["B"] = dict(oldWinsLost=regressions["retainB"],
                     newDoubleLosses=sum(previous[i:i+2] == [-1, -1] for i in range(0, len(previous), 2)),
                     unfinished=previous.count(None), netWins=previous.count(1)-previous.count(-1))
    (root / "gate.json").write_text(json.dumps(gate, indent=2))
    lines += ["", "## 换版检查", "",
              f"B 对内置版的天梯换边测试有 {gate['B']['newDoubleLosses']} 组双败。B 仅供手动测试。",
              f"原系别对照丢掉 {gate['oldWinsLost']} 个旧胜局。天梯换边后，C 版双败 {len(flipped)} 组。"
              "双败意味着同一组阵容换边后，B 版能用两侧获胜。未决也不视为通过。",
              "符合本批复测条件，仍需手动选用。" if gate["eligible"] else "未通过全部条件，保留原默认版。",
              "", "[十场实战复算与剩余差异](../audit-files/report.md)", ""]
    (root / "report.md").write_text("\n".join(lines), encoding="utf-8")
    print("\n".join(lines))


if __name__ == "__main__":
    main()

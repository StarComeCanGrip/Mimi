"""Reproduce the full-parameter experiment, using match outcomes for model selection."""
from collections import Counter
from pathlib import Path

import numpy as np

from ladder_report import network, pairs, read, root
from playoff import compare


def coverage():
    species, rosters, opposing, active = set(), set(), set(), set()
    for name in ("trainC", "../league38/mixTrainD"):
        schema = read(str(Path(name).with_name("schema")))
        ids = np.array(schema["ids"])
        width, size = schema["Width"], len(ids)
        assert width == 4 + 2 * (90 + 3 * size)
        for team in read(name + ".builds"):
            a, b = (tuple(sorted(p["Species"] for p in side)) for side in (team[:6], team[6:]))
            rosters.add((a, b))
            species.update(a+b)
            opposing.update(tuple(sorted((x, y))) for x in a for y in b if x != y)
        rows = np.memmap(root / (name + ".bin"), dtype="<f4", mode="r").reshape(-1, width+size+1)
        for i in range(0, len(rows), 4096):
            block = rows[i:i+4096]
            left, right = (-ids[block[:, j:j+size].argmax(axis=1)] for j in (24, 24+90+3*size))
            active.update(tuple(sorted((int(x), int(y)))) for x, y in zip(left, right) if x != y)
    assert active <= opposing
    return len(species), len(rosters), len(opposing), len(active)


def main():
    selection = compare(root, ["joint_1", "joint_2"], ["league_valid_", "valid_"])
    assert selection == read("playoff")
    name = selection["challenger"]
    changed = []
    for old, new in zip(network("retainB"), network(name), strict=True):
        overlap = new[tuple(slice(n) for n in old.shape)]
        changed.append(int(np.count_nonzero(old != overlap)))
    assert all(changed)
    pets, rosters, opposing, active = coverage()
    lines = ["# 灿灿号通用模型复测", "",
             f"系别与天梯共用一套网络，双方阵容来自同一场实战。训练使用 {read('joint')['train']} 条样本，"
             f"覆盖 {pets} 种宠物、{rosters} 组双方阵容组合（忽略队内顺序）。"
             f"{opposing} 种不同宠物配对出现在对立队伍中，{active} 种在训练行中同时站场。"
             "配对不区分左右，不含内战。未保存的强制动作和未决对局不计入站场数。", "",
             f"从 B 版扩至三层各 128 单元，全部参数参与训练。旧参数按层比较，8 组均有变化，共 {sum(changed)} 个旧数值改变。",
             "", "## 按完整对局选择候选", "",
             "每步 48 次搜索，交换双方，平局计半胜，未决不计胜场。两个赛制等权。", "",
             "|轮次|系别对内置版|天梯对 B 版|得分|", "|---|---|---|---:|"]
    for tag, runs in selection["results"].items():
        def show(key):
            s = runs[key]
            return f"{s['wins']} 胜 {s['losses']} 负 {s['draws']} 平 {s['undecided']} 未决"
        lines.append(f"|{tag}|{show('league_valid_')}|{show('valid_')}|{selection['scores'][tag]:.2%}|")
    lines += ["", f"选择 {name}。最终复测采用另外的首发组合，每步 96 次搜索。"
              "两组复用了历史阵容，不代表陌生阵容或实战胜率。", ""]
    league, ladder = "league_"+name, "duel_"+name
    for tag, control in ((league, "league_seed"), (ladder, "duelCB")):
        assert read(tag+".builds") == read(control+".builds")
        assert read(tag)["visits"] == 96
        for a, b in zip(read(tag)["stats"], read(control)["stats"], strict=True):
            assert all(a[k] == b[k] for k in ("Source", "Step", "Seed", "NetworkSide"))
            left, right = divmod(-a["Step"], 10)
            assert (right-left) % 6 == 2
    for label, tag in (("系别对内置版", league), ("天梯对 B 版", ladder)):
        result, text = pairs(tag)
        doubles = Counter(tuple(result[i:i+2]) for i in range(0, len(result), 2))
        lines.append(f"- {label}取得 {text}。换边双胜 {doubles[1,1]} 组，双败 {doubles[-1,-1]} 组。")
    shifts = Counter(zip(pairs("league_seed")[0], pairs(league)[0], strict=True))
    lines += ["", f"系别对照从负变胜 {shifts[-1,1]} 局，从胜变负 {shifts[1,-1]} 局，"
              f"从胜变未决 {shifts[1,None]} 局。未自动替换微端模型。", "",
              "## 初次混训的分歧示例", "",
              "以下记录来自较早的 universalD 实验，和本轮候选分开统计。"
              "第八回合双方指令第一次出现差异。这个分歧不足以单独解释整局胜负。", "",
              "[对照逐回合记录](trace_seed_910000.txt) · [第一次混训记录](trace_universalD_910000.txt)", ""]
    text = "\n".join(lines)
    (root / "joint_report.md").write_text(text, encoding="utf8")
    print(text)


if __name__ == "__main__":
    main()

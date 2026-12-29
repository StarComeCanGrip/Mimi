"""Verify the six-on-six tournament outputs and render a Chinese team sheet."""
import csv
import json
from collections import Counter, defaultdict
from pathlib import Path

out = Path(__file__).resolve().parents[4] / "artifacts/League"
roster = json.loads((out / "roster.json").read_text(encoding="utf-8"))
catalog = {p["species"]: p for p in roster}
names = {k: v["name"] for k, v in catalog.items()}
types = {p["species"]: ("恶魔", "毒", "翼")[i // 6] for i, p in enumerate(roster)}


def read(name):
    with (out / (name + ".csv")).open(encoding="utf-8-sig") as f:
        for row in csv.DictReader(f):
            yield {k: int(v) for k, v in row.items()}


def ids(row):
    return tuple(row[k] for k in ("lead", "p2", "p3", "p4", "p5", "p6"))


def stats(row):
    w, l, u = (row[k] for k in ("wins", "losses", "draws"))
    return f"{w:,} | {l:,} | {u:,} | {w/(w+l+u):.2%}"


def check(row, n):
    team = ids(row)
    assert len(set(team)) == 6 and max(Counter(types[k] for k in team).values()) <= 3
    assert row["wins"] + row["losses"] + row["draws"] == n
    return team


def queen_comparison(results, counts):
    queen = 2378
    ref = next(team for team in results["all_openers"] if queen not in team)
    tables = {}
    for name in ("all_openers", "repeat", "elite"):
        label = "all" if name == "all_openers" else name
        rows = list(read("queen_control_" + label))
        tables[name] = {check(row, counts[name]): row for row in rows}
        assert len(rows) == len(tables[name])
        assert tables[name][ref] == results[name][ref], "请重新运行 teams.exe queen"
    full = tables["all_openers"]
    assert full.keys() == tables["repeat"].keys() == tables["elite"].keys()
    candidates = [team for team in full if queen in team]
    pick = max(candidates, key=lambda t: (full[t]["wins"], -full[t]["losses"]))
    assert sum(queen in team for team in results["screen"]) == 30750
    assert catalog[queen]["panel"][-1] == 383
    lines = ["", "## 蔓羽毒后专项", "",
             "双方毒后均满速 383，常驻免睡眠、冰冻、恐惧、麻醉、迷惑和混乱，仍可被束缚。技能先手值和实际速度都相同时，整局模拟逐回合独立抽先后手。", "",
             "5,125 支合法毒后队的六种首发全部参加初筛。再单独筛选带毒后的队伍，并逐一替换不带毒后的最高分阵容中的一只。表内各队共用对手、随机数和强队样本。", "",
             "专项最高为 " + "、".join(names[k] for k in pick) + "。首位为首发。", "",
             "| 方案 | 胜 | 负 | 双倒或未决 | 全池胜率 | 独立复测 | 对前十六 | 双方场均主动换宠合计 |",
             "|---|---:|---:|---:|---:|---:|---:|---:|"]
    seen = set()
    for team in (ref, pick, *candidates):
        if team in seen:
            continue
        seen.add(team)
        removed = set(ref) - set(team)
        if team == ref:
            label = "不带毒后对照"
        elif len(removed) == 1 and team[0] == (queen if ref[0] in removed else ref[0]):
            label = "换下" + names[next(iter(removed))]
        elif team == pick:
            label = "毒后专项最高"
        else:
            continue
        repeat = tables["repeat"][team]["wins"] / counts["repeat"]
        elite = tables["elite"][team]["wins"] / counts["elite"]
        average = full[team]["switches"] / counts["all_openers"]
        lines.append(f"| {label} | {stats(full[team])} | {repeat:.2%} | {elite:.2%} | {average:.2f} |")
    lines += ["", "主动换宠只统计实际完成的换宠，不含阵亡补位和驱逐。部分局面有束缚或先手击倒，尝试换宠可能失败。"]
    audit = out / "switches.csv"
    if audit.exists() and audit.stat().st_mtime >= (out / "queen_control_all.csv").stat().st_mtime:
        by_team = defaultdict(list)
        for row in read("switches"):
            by_team[ids(row)].append(row)
        lines += ["", "## 独立复测中的主动换宠", "",
                  "每队 15,375 局，其中 5,125 局对手带毒后。胜率按对方全队是否携带毒后分组。场次可能重叠。", "",
                  "| 队伍 | 我方换过 | 对方换过 | 对方首轮换 | 出现同轮互换 | 对面带毒后胜率 | 对面无毒后胜率 |",
                  "|---|---:|---:|---:|---:|---:|---:|"]
        for team, title in ((ref, "不带毒后对照"), (pick, "毒后专项最高")):
            rows = by_team[team]
            result = tables["repeat"][team]
            assert len(rows) == len({r["seed"] for r in rows}) == counts["repeat"]
            assert sum(r["mine"] + r["rival"] for r in rows) == result["switches"]
            assert sum(r["result"] == 1 for r in rows) == result["wins"]
            assert sum(r["vsQueen"] for r in rows) == 5125
            stats_by_side = [sum(r[k] > 0 for r in rows) for k in ("mine","rival","earlyRival","both")]
            rates = [sum(r["result"] == 1 and r["vsQueen"] == v for r in rows)/n
                     for v,n in ((1,5125),(0,10250))]
            lines.append(f"| {title} | " + " | ".join(f"{n:,}" for n in stats_by_side) +
                         f" | {rates[0]:.2%} | {rates[1]:.2%} |")
    pivots = sorted(read("pivots"), key=lambda r: (-r["wins"], r["losses"], ids(r)))
    assert {check(r, counts["repeat"]) for r in pivots} == full.keys() | results["repeat"].keys()
    lines += ["", "## 对方更愿意提前换宠时", "",
              f"共 {len(pivots)} 套候选，每套沿用独立复测的 15,375 局。只调整对方策略，劣势时把改善对位的评分权重翻倍，保留换前生存检查。首轮可以立即换，刚换上后至少行动一次才再享受加权。", "",
              "| 阵容（首发在前） | 胜 | 负 | 双倒或未决 | 胜率 | 对方换过 | 对方首轮换 |",
              "|---|---:|---:|---:|---:|---:|---:|"]
    for row in pivots:
        lines.append(f"| {'、'.join(names[k] for k in ids(row))} | {stats(row)} | {row['rivalSwitched']:,} | {row['earlyRival']:,} |")
    return lines


def render():
    counts = {"screen": 36, "semis": 576, "neighbors": 648,
              "final": 15375, "all_openers": 92250, "repeat": 15375,
              "leads": 15375, "elite": 16 * 600}
    results = {}
    for name, count in counts.items():
        rows = list(read(name))
        results[name] = {check(row, count): row for row in rows}
        assert len(results[name]) == len(rows)
    assert len(results["screen"]) == 92250
    assert len(results["all_openers"]) == len(results["repeat"]) == len(results["elite"]) == 16
    assert len(results["leads"]) == 6
    winner = next(iter(results["all_openers"]))
    assert results["all_openers"].keys() == results["repeat"].keys() == results["elite"].keys()
    assert all(row["wins"] <= results["all_openers"][winner]["wins"]
               for row in results["all_openers"].values())
    assert {tuple(sorted(team)) for team in results["leads"]} == {tuple(sorted(winner))}
    assert results["leads"][winner] == results["repeat"][winner]
    validation = list(read("validation"))
    assert len(validation) == len({tuple(sorted(ids(r))) for r in validation}) == 15375
    groups = defaultdict(Counter)
    for r in validation:
        groups[r["lead"]][r["result"]] += 1
    for code, label in [(1, "wins"), (-1, "losses"), (0, "draws")]:
        assert sum(g[code] for g in groups.values()) == results["repeat"][winner][label]
    lines = ["# 恶魔、毒、翼系别赛模拟推荐", "",
             "首发按整队对局胜率选择。后排按模拟时的阵位列出，未穷举后排全排列。", "",
             "| 阵位 | 宠物 | 主系 | 速度 | 配招 |", "|---|---|---|---:|---|"]
    for i, k in enumerate(winner, 1):
        pet = catalog[k]
        moves = "、".join(s or "空槽" for s in pet["skills"])
        lines.append(f"| {i} | {names[k]} {k} | {types[k]} | {pet['panel'][-1]} | {moves} |")
    lines += ["", "## 同一阵容的表现", "", "| 对手 | 胜 | 负 | 双倒或未决 | 胜率 |",
              "|---|---:|---:|---:|---:|"]
    for title, name in [("所有合法队伍的六种首发", "all_openers"),
                        ("所有合法队伍重抽首发和随机数", "repeat"),
                        ("决赛前十六种阵容与首发组合，含自身", "elite")]:
        lines.append(f"| {title} | {stats(results[name][winner])} |")
    lines += queen_comparison(results, counts)
    lines += ["", "## 同队更换首发", "", "| 首发 | 胜 | 负 | 双倒或未决 | 胜率 |", "|---|---:|---:|---:|---:|"]
    for team, row in results["leads"].items():
        lines.append(f"| {names[team[0]]} | {stats(row)} |")
    lines += ["", "## 复测按对方首发分组", "", "这里统计全队最终胜率，不能当作单挑胜率。", "",
              "| 对方首发 | 胜 | 负 | 双倒或未决 | 胜率 |", "|---|---:|---:|---:|---:|"]
    for k, g in sorted(groups.items(), key=lambda item: item[1][1]/item[1].total()):
        lines.append(f"| {names[k]} | {stats(dict(wins=g[1], losses=g[-1], draws=g[0]))} |")
    move_path = out / "first_moves.csv"
    if move_path.exists() and move_path.stat().st_mtime >= (out / "all_openers.csv").stat().st_mtime:
        lead = catalog[winner[0]]
        moves = {0: "自动选择", **{k: s for k, s in zip(lead["slots"], lead["skills"]) if k}}
        rates = defaultdict(dict)
        for row in read("first_moves"):
            assert row["lead"] == winner[0]
            assert row["wins"] + row["losses"] + row["draws"] == 5125
            rates[row["enemy"]][row["action"]] = row["wins"] / 5125
        assert rates.keys() == names.keys()
        lines += ["", "## 固定首招对照", "",
                  "每种敌方首发各有 5,125 个对手，分别试自动选招和固定首招，次轮起都交给相同策略。数字为整局胜率。强行出招可能吃控，实战先核对能否安全行动。", "",
                  "| 对方首发 | " + " | ".join(moves.values()) + " |", "|---|" + "---:|" * len(moves)]
        for k, group in rates.items():
            lines.append(f"| {names[k]} | " + " | ".join(f"{group[m]:.2%}" for m in moves) + " |")
    lines += ["", "## 前十六种方案", "", "按全池总胜率排序。强队互打列使用这十六个方案作为对手，每种各 600 局。", "",
              "| 首发 | 其余成员 | 胜 | 负 | 双倒或未决 | 全池胜率 | 强队互打胜率 |",
              "|---|---|---:|---:|---:|---:|---:|"]
    for team, row in results["all_openers"].items():
        elite = results["elite"][team]["wins"] / counts["elite"]
        lines.append(f"| {names[team[0]]} | {'、'.join(names[k] for k in team[1:])} | {stats(row)} | {elite:.2%} |")
    lines += ["", "## 测试范围", "",
              "沿用指定热门池，去掉迪斯佩尔、凯路斯、黑小虎。按主属性限每系最多三只。双方列车长勇敢零速，其他按满速模板。空谷第三格未确认，留空，第四格虚弱无力。毒后按六免蔷薇形态，带娑罗蔓羽、寂灭封印、幻魅之瞳、虚弱无力。", "",
              "双方从首轮起比较留场与主动换宠，按不利对位、残血和 PP 耗尽预判撤退。先于 8 速的攻击落在原宠，换入后重新计算承伤。换宠评估会筛掉可能被提前击倒、停动或束缚的路线。双方可以同轮换宠。", "",
              "六回合 CUDA 对位搜索辅助选招和补位。双方逐招预判当回合回应，优先能存活且免于停动的选项。整局模拟主动换宠、后排波及、组队回复、PP、场地与随机先后手。按胜场除以全场计，双倒和 100 回合未结束均不计胜。", "",
              "各队等权，分轮筛选，决赛覆盖每支合法对手的六种首发各一次。复测改用独立随机数，每队抽一种首发。伤害浮动、状态持续、命中率、血脉及换宠策略有简化，结果只代表本模型。", "",
              "| 阶段 | 方案数 | 每方案对局数 |", "|---|---:|---:|"]
    for name, label in zip(counts, ("首轮", "复筛", "替换一只与改首发", "全队抽首发", "全队全首发", "独立复测", "同队改首发", "强队互打")):
        lines.append(f"| {label} | {len(results[name]):,} | {counts[name]:,} |")
    (out / "推荐阵容.md").write_text("\n".join(lines) + "\n", encoding="utf-8")


if __name__ == "__main__":
    render()

"""Summarize audit-files output locally, without including account or packet data."""
import csv
import json
import sys
from collections import Counter, defaultdict
from pathlib import Path
from audit_summary import compare

root = Path(sys.argv[1] if len(sys.argv) > 1 else "artifacts/ZeroTrial/audit-files")


def read(name):
    with (root / name).open(encoding="utf-8-sig") as stream:
        return [json.loads(line) for line in stream if line.strip()]


def label(name):
    return name.split("-")[-2] if "天梯" in name else name[:6]


def pets(board):
    return {side * p["Index"]: p for side, key in ((1, "Mine"), (-1, "Rival")) for p in board[key]}


def dead(board):
    return {slot for slot, pet in pets(board).items() if not pet["Hp"]}


def weather(board):
    w = board["Weather"]
    return (w, board["WeatherLeft"]) if w not in (0, 100) and board["WeatherLeft"] else (0, 0)


def hp(board):
    return " / ".join(f"{pet['Hp']}+{pet['Shield']}" for pet in pets(board).values() if pet["Active"])


def dump(name, rows):
    with (root / name).open("w", encoding="utf-8-sig", newline="") as stream:
        csv.writer(stream).writerows(rows)


data = read("day.jsonl")
coverage = read("coverage.jsonl")
count = defaultdict(Counter)
changes, problems = [], []
seen = Counter()
partial = set()
for x in data:
    l, r, observed = x["line"], x["result"], x["actual"]
    name, rd = label(l["date"]), l["Round"]
    t = count[name]
    t["total"] += 1
    partial.update(l["partial"])
    row = [name, l["i"] + 1, rd, "补位" if l["replace"] else "行动", l["mine"], l["ma"], l["rival"], l["mb"]]
    t["rep"] += l["replace"]
    for k in ("a", "b"):
        if (l[k] or 0) > 0:
            seen[l[k]] += 1
    if isinstance(r, str):
        t[r] += 1
        notes = ""
        if x.get("tries"):
            trials = [j for j in x["tries"] if not j["Unresolved"]]
            matches = [j for j in trials if j["Hp"] == 0 and j["FirstSide"] == l["recordedFirst"]]
            t["ko_missing"] += 1
            t["ko_possible"] += bool(matches)
            notes = f"缺招方尝试 {len(trials)} 种技能，其中 {len(matches)} 种重现先手击杀"
        changes.append(row + [r, hp(observed), "", "", "", "", "", "", notes])
        continue
    t["valid"] += 1
    t["valid_rep"] += l["replace"]
    if not l["replace"]:
        bounds = compare(x, 2)
        t["sampled_power"] += "power_tolerance" in bounds
        t["raw_hp_outside"] += "raw_hp_outside" in bounds
        t["hp_outside"] += "hp" in bounds["differences"]
    sim = r["mid"]["after"]
    real, pred = pets(observed), pets(sim)
    if real.keys() != pred.keys():
        raise ValueError(f"阵位不一致 {name} R{rd}")
    detail = defaultdict(list)
    unknown = 0
    for slot, pet in real.items():
        q = pred[slot]
        key = ("我" if slot > 0 else "敌") + str(abs(slot))
        for attr, title in (("Hp", "精力"), ("Shield", "盾"), ("Stages", "强化"), ("Active", "站位")):
            if pet[attr] != q[attr]:
                detail[title].append(f"{key} {pet[attr]}→{q[attr]}")
        for i in range(1, 5):
            first, second = pet.get(f"Slot{i}"), q.get(f"Slot{i}")
            if not first or not first["Id"]:
                continue
            if first["Pp"] is None or not second or second["Pp"] is None:
                unknown += 1
            elif first["Pp"] != second["Pp"]:
                detail["PP"].append(f"{key}格{i} {first['Pp']}→{second['Pp']}")
        buffs = lambda p: sorted(set(filter(None, (p["BuffIds"] or "").split(","))))
        if buffs(pet) != buffs(q):
            detail["异常"].append(f"{key} {buffs(pet)}→{buffs(q)}")
    if weather(observed) != weather(sim):
        detail["场地"].append(f"{weather(observed)}→{weather(sim)}")
    if not l["replace"] and l["recordedFirst"] and l["a"] and l["b"]:
        t["ordered"] += 1
        if l["recordedFirst"] != r["mid"]["FirstSide"]:
            detail["先后手"].append(f"{l['recordedFirst']}→{r['mid']['FirstSide']}")
    front = {s for s in real if real[s]["Active"] or pred[s]["Active"]}
    front_ok = all(real[s]["Active"] == pred[s]["Active"] and real[s]["Hp"] == pred[s]["Hp"] for s in front)
    t["front"] += front_ok
    t["unknown"] += bool(unknown)
    t["pp_full"] += not unknown and "PP" not in detail
    t["hp100"] += any(abs(real[s]["Hp"] - pred[s]["Hp"]) >= 100 for s in real)
    t["range"] += all(min(pets(y["after"])[s]["Hp"] for y in (r["lo"], r["mid"], r["hi"])) <= real[s]["Hp"]
                     <= max(pets(y["after"])[s]["Hp"] for y in (r["lo"], r["mid"], r["hi"])) for s in front)
    t["same"] += not detail and not unknown
    t["same_turn"] += not detail and not unknown and not l["replace"]
    for kind in detail:
        t[kind] += 1
    note = ""
    if dead(observed) != dead(sim):
        t["dead"] += 1
        if any(dead(observed) == dead(r[k]["after"]) for k in ("lo", "hi")):
            note = "同向浮动端点可重现"
        elif r.get("ordered") and dead(r["ordered"]["after"]) == dead(observed):
            note = "按实战顺序可重现"
        elif dead(observed) in [{int(v) for v in line.split(",") if v} for line in r.get("variants", [])]:
            note = "交叉浮动或药剂分支可重现"
        else:
            note = "已测分支仍不符"
            t["unexplained"] += 1
        slots = []
        for slot in sorted(dead(observed) ^ dead(sim)):
            side = "我" if slot > 0 else "敌"
            slots.append(f"{side}{abs(slot)} {real[slot]['Hp']}→{pred[slot]['Hp']}")
        different = "，".join(slots)
        problems.append(f"|{name}|{rd}|{l['mine']}·{l['ma']} / {l['rival']}·{l['mb']}|{hp(observed)}|{hp(sim)}|{different}|{note}|")
    text = " / ".join(k + " " + "，".join(vals) for k, vals in detail.items())
    if unknown:
        text += f" 有 {unknown} 个 PP 槽缺读数"
    changes.append(row + ["已复算", hp(observed), hp(sim), hp(r["lo"]["after"]), hp(r["hi"]["after"]),
                          l["recordedFirst"], r["mid"]["FirstSide"], note, text or "所查字段一致"])
dump("turns.csv", [["对局", "步骤", "回合", "类型", "我方", "我方动作", "对方", "对方动作", "结果", "实战血+盾 我/敌",
                    "中值血+盾 我/敌", "低端血+盾", "高端血+盾", "记录先手", "模拟先手", "阵亡分歧", "细项 实战→模拟"]] + changes)
dump("skills.csv", [["宠物编号", "宠物", "技能编号", "技能", "记录主动指令数", "完成场景数", "错误"]] +
     [[p["species"], p["pet"], p["move"], p["name"], seen[p["move"]], p["checkedCases"], p["error"]] for p in coverage])
total = sum(count.values(), Counter())
print(total)
print("skills",len(coverage),len(seen),len({p["species"] for p in coverage}), sum(p["checkedCases"] for p in coverage))
print("partial",partial,"errors",[p for p in coverage if p["error"]])
print("\n".join(problems))

def ratio(matches, attempts):
    return f"{matches}/{attempts}" if attempts else "—"


def game(key, t):
    return "|" + "|".join(map(str, [
        key, t["total"], t["valid"] - t["valid_rep"], t["valid_rep"], t["total"] - t["valid"],
        ratio(t["ordered"] - t["先后手"], t["ordered"]), t["pp_full"], t["精力"], t["range"],
        t["盾"], t["强化"], t["异常"], t["场地"], t["站位"], t["dead"], t["unexplained"], t["same"]
    ])) + "|"


errors = [p for p in coverage if p["error"]]
species = len({p["species"] for p in coverage})
scenarios = sum(p["checkedCases"] for p in coverage)
unseen = sum(not seen[p["move"]] for p in coverage)
valid = total["valid"]
incomplete = sorted({label(d["line"]["date"]) for d in data if d["line"].get("incomplete")})
summary = [
    "# 对战回放逐步核对",
    "",
    "六位场次编号取自经验记录的结束时间或原始回放的开始时间。"
    + ("未结束的回放为 " + "、".join(incomplete) + "，只核对已记录步骤。" if incomplete else ""),
    "",
    f"共 {len(count)} 场 {len(data)} 步。可复算 {valid} 步，包括 {total['valid_rep']} 步补位。"
    f"中值分支的全部检查项一致 {total['same']} 步，其中正常行动 {total['same_turn']} 步。",
    "",
    f"按全队各阵位检查精力，容许 2 点取整差。正常行动中原区间外 {total['raw_hp_outside']} 步，"
    f"其中加入威力浮动端点诊断后仍超出 {total['hp_outside']} 步。共 {total['sampled_power']} 步有额外采样。"
    "各阵位分别落入区间不代表能同时复现，阵亡和护盾仍单独核对。",
    "",
    f"中值阵亡名单一致 {valid-total['dead']}/{valid}。另有 {total['dead']-total['unexplained']} 步在诊断分支重现阵亡名单，"
    f"还有 {total['unexplained']} 步未对上。诊断分支只比较阵亡阵位，不代表其他结果相同。",
    "",
    f"共 {species} 种宠物，{len(coverage)} 个宠物与技能组合。尝试先手、后手及命中、未命中组合，完成 {scenarios} 个冒烟场景，"
    f"报错 {len(errors)} 项，回放标记部分实现 {len(partial)} 项。{unseen} 项没有观察到主动指令。"
    "即使场景执行完毕，后手也可能因阵亡未出手。效果细节仍需实战验证。",
    "",
    "## 各场检查结果",
    "",
    "|场次|步数|行动复算|补位复算|未复算|出手顺序一致|全队PP一致|精力差|前台在区间|盾差|强化差|异常差|场地差|站位差|阵亡差|分支仍不符|全项一致|",
    "|---|" + "---:|" * 16,
    *(game(key, count[key]) for key in sorted(count)),
    game("合计", total),
    "",
    "每步用回放中的前置状态、已知历史和双方指令重新结算。主动招和支持的带出招分别读取可识别的命中、暴击标记，"
    "同速可用实际顺序解平局。狱车囚界的首段回血在仅有一种标记组合符合时用于还原本回合避匿抽签"
    "（容许取整相差 1 点，双方推断冲突的标记保持未知）。这些结算信息不参与本回合出招预测。"
    "下一步重新读取真实前置状态。统计不能用作整局预测胜率。",
    "",
    f"- {len(data)-valid} 步未复算。缺指令且该侧阵亡的 {total['ko_missing']} 步中，"
    f"枚举可选技能可重现先手击杀 {total['ko_possible']} 步，未计入复算。",
    f"- 除顺序列外均按步计数。全队 PP 缺读数的 {total['unknown']} 步不计一致。"
    "异常只核对状态编号，场地核对类型和剩余回合。各类差异可以同时发生。",
    f"- 精力差按全队逐宠核对，{total['hp100']} 步至少一只宠物相差 100 或更多。"
    "前台在区间表示双方前台都落在低、中、高三档模拟精力的包络内，未穷举每段随机数。",
    "",
    "## 中值阵亡分歧",
    "",
    "血盾按我方 / 敌方显示。箭头由实战指向模拟，包括后排。",
    "",
    "|场次|回合|我方 / 敌方|实战血+盾|模拟血+盾|阵位精力差|复核结果|",
    "|---|---:|---|---|---|---|---|",
    *problems,
    "",
    "## 复查文件",
    "",
    "- [逐步差异](turns.csv) 包含指令、精力区间和逐宠差异。",
    "- [技能覆盖](skills.csv) 包含主动指令数、冒烟场景数和错误。",
    "- 运行 CombatRecoveryChecks 的 `--simulate --zero audit-files` 并附上各原始回放路径后，在仓库根目录运行 "
    "`py -3.13 -X utf8 tests/CombatRecoveryChecks/Simulation/Zero/audit_report.py` 可更新报告。",
]
(root / "report.md").write_text("\n".join(summary) + "\n", encoding="utf-8-sig")

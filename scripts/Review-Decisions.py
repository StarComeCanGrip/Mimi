"""按结算回合查看本机脱敏对局的手动选择与当时推荐。"""
import argparse
import json
import os
from collections import Counter
from pathlib import Path

SOURCES = {"ManualAdvice": "手动点推荐", "ManualReservation": "手动预约",
           "ManualEmergency": "手动应急", "Native": "原生提交", "Linked": "联动"}
ROOT = Path(__file__).resolve().parents[1]


def names(filename):
    for folder in ("content/protocol/combat/data", "src/Mimi/bin/Release/net8.0-windows/data",
                   "artifacts/PanelDebug/data", "src/Mimi/bin/Debug/net8.0-windows/data"):
        path = ROOT / folder / filename
        if path.is_file():
            return {item["id"]: item["name"] for item in json.loads(path.read_text(encoding="utf-8-sig"))}
    return {}


def review(game, pets, moves, show_all=False):
    counts = Counter()
    changed = 0
    lines = []
    for step in game["Steps"]:
        before = step["Before"]
        team = {p["Index"]: p for p in before["Mine"]}
        lead = next((p for p in team.values() if p["Active"]), {})
        rival = next((p for p in before["Rival"] if p["Active"]), {})

        def name(p):
            return pets.get(p.get("Species"), str(p.get("Species", "?")))

        def choice(skill, target):
            if target:
                return f"换{target}号{name(team.get(target, {}))}"
            return moves.get(skill, str(skill))

        for action in step["Actions"]:
            if action["Side"] != "Mine" or action["Kind"] not in ("Skill", "Switch"):
                continue
            info = action.get("Decision") or {}
            source = info.get("Source")
            if source not in SOURCES:
                continue
            counts[source] += 1
            if source == "Linked" and not show_all:
                continue
            actual = choice(action.get("Skill"), action.get("SwitchTo"))
            if action["Kind"] == "Switch" and lead.get("Hp") == 0:
                actual = "补位" + actual[1:]
            suggestion = info.get("Recommendation")
            compare = "无推荐记录"
            if suggestion:
                slot = suggestion["Slot"]
                expected = choice(suggestion.get("Skill"), -slot if slot < 0 else None)
                label = "AI" if suggestion["FromAI"] else "本地"
                status = {True: "一致", False: "改选"}.get(info.get("Matches"), "未知")
                changed += source != "Linked" and info.get("Matches") is False
                compare = f"{label}建议{expected}，{status}"
            deltas = []
            for side, pet in (("Mine", lead), ("Rival", rival)):
                after = next((p for p in step["After"][side] if p["Index"] == pet.get("Index")), {})
                deltas.append(f"{name(pet)} {pet.get('Hp', '?')}→{after.get('Hp', '?')}")
            lines.append(f"R{step['Round']} {SOURCES[source]} {actual}（{compare}）  " + " / ".join(deltas))
    pending = []
    for item in game.get("UnresolvedChoices") or []:
        key, info = item["Choice"], item["Decision"]
        source = info.get("Source")
        if source not in SOURCES or source == "Linked" and not show_all:
            continue
        def describe(skill, target):
            return f"换{target}号" if target else moves.get(skill, str(skill))
        actual = describe(key["Skill"], key["Target"])
        expected = info.get("Recommendation")
        suggestion = ""
        if expected:
            label = "AI" if expected["FromAI"] else "本地"
            suggestion = f"（{label}建议" + describe(expected.get("Skill"), max(0, -expected["Slot"])) + "）"
        pending.append(f"R{key['Round']} {SOURCES[source]} {key['Actor']}号选择{actual}{suggestion}")
    if pending:
        lines.extend(["以下选择未匹配到结算，不计入出手统计", *pending])
    if not counts and not pending:
        return ["没有可确认的操作来源。旧记录不追认手动或联动。"]
    summary = "，".join(f"{label} {counts[key]}" for key, label in SOURCES.items())
    return [f"已结算 {summary}，非联动改选 {changed}", *lines]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--recent", type=int, default=1, help="最近几局，默认 1")
    parser.add_argument("--all", action="store_true", help="同时列出联动动作")
    args = parser.parse_args()
    if args.recent < 1:
        parser.error("--recent 必须大于零")
    directory = Path(os.environ["LOCALAPPDATA"]) / "Mimi" / "BattleExperience"
    files = sorted(directory.glob("????????-?????????-*.json"))[-args.recent:]
    if not files:
        print("尚无对局经验，请在回放助手的存储设置中确认已开启自动提取。")
        return
    pets, moves = names("spirits.json"), names("spirit_skills.json")
    print("原生提交可能来自游戏内手动选择，无法确认点击者。血量为整步结算前后值。")
    for path in files:
        try:
            game = json.loads(path.read_text(encoding="utf-8-sig"))
            print(path.name[:18], game["Outcome"])
            print(*review(game, pets, moves, args.all), sep="\n")
        except (OSError, ValueError, TypeError, KeyError):
            print("本局记录无法读取，已跳过。")


if __name__ == "__main__":
    main()

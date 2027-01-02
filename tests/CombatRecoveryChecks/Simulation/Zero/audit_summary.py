"""Compare one-turn predictions with recorded end states, without fitting to the outcome."""
import argparse
import json
from collections import Counter
from pathlib import Path


def weather(board):
    return (board["Weather"], board["WeatherLeft"]) if board["WeatherLeft"] else (0, 0)


def tags(values):
    return set(filter(None, (values or "").split(",")))


def compare(row, tolerance, strict_power=False, *, diagnostics=True):
    line, result, actual = row["line"], row["result"], row["actual"]
    item = dict(step=line["i"], round=line["Round"], replacement=line["replace"])
    if isinstance(result, str):
        item["unavailable"] = result
        if "tries" in row:
            item["possible_knockout"] = any(
                not trial["Unresolved"] and trial["Hp"] == 0 for trial in row["tries"])
        return item
    mid = result["mid"]
    predicted = mid["after"]
    diff = {}
    extra = [] if strict_power or line["replace"] else result.get("hpToleranceBranches", [])
    if extra:
        item["power_tolerance"] = result["powerTolerance"]
    if (not line["replace"] and line["a"] and line["b"] and line["recordedFirst"]
            and line["recordedFirst"] != mid["FirstSide"]):
        diff["order"] = [mid["FirstSide"], line["recordedFirst"]]
    if weather(predicted) != weather(actual):
        diff["weather"] = [weather(predicted), weather(actual)]
    for side in ("Mine", "Rival"):
        boards = [{pet["Index"]: pet for pet in result[roll]["after"][side]}
                  for roll in ("lo", "mid", "hi")]
        for pet in actual[side]:
            slot = pet["Index"]
            key = f"{side}{slot}"
            expected = boards[1][slot]
            for field in ("Active", "Shield", "Stages", "ImmuneDebuff", "ExtraPp", "ImmuneExpel",
                          "CrystalExcited", "BuffIds", "Guards"):
                left, right = expected.get(field), pet.get(field)
                if field in ("BuffIds", "Guards") and tags(left) == tags(right):
                    continue
                if left != right:
                    diff.setdefault(field, {})[key] = [left, right]
            if (expected["Hp"] == 0) != (pet["Hp"] == 0):
                diff.setdefault("knockout", []).append(key)
            # Per-slot extrema need not be reached simultaneously. A value
            # inside this envelope is not proof of a matching joint outcome.
            hp = [board[slot]["Hp"] for board in boards]
            hp.extend(branch[side][str(slot)] for branch in result.get("hpBranches", []))
            if not min(hp) - tolerance <= pet["Hp"] <= max(hp) + tolerance:
                item.setdefault("raw_hp_outside", {})[key] = dict(
                    mid=expected["Hp"], recorded=pet["Hp"], low=min(hp), high=max(hp))
                hp.extend(branch[side][str(slot)] for branch in extra)
                if not min(hp) - tolerance <= pet["Hp"] <= max(hp) + tolerance:
                    diff.setdefault("hp", {})[key] = dict(mid=expected["Hp"], recorded=pet["Hp"],
                                                           low=min(hp), high=max(hp))
            for i in range(1, 5):
                name = f"Slot{i}"
                a, b = expected.get(name), pet.get(name)
                if b and b.get("Pp") is not None and (not a or (a["Id"], a["Pp"]) != (b["Id"], b["Pp"])):
                    diff.setdefault("pp", {})[f"{key}/{i}"] = [a, b]
    # Diagnostics are kept separate. Never replace the blind prediction or mix
    # slot-wise extrema from different branches into a claimed exact match.
    if diagnostics and "order" in diff and all(result.get(k) for k in ("orderedLo", "ordered", "orderedHi")):
        ordered = dict(lo=result["orderedLo"], mid=result["ordered"], hi=result["orderedHi"])
        item["recorded_order_differences"] = compare(
            dict(row, result=ordered), tolerance, strict_power=True, diagnostics=False)["differences"]
    if diagnostics and "knockout" in diff:
        matches = []
        for key in ("lo", "hi"):
            branch = result[key]
            trial = dict(lo=branch, mid=branch, hi=branch)
            if not compare(dict(row, result=trial), tolerance, strict_power=True, diagnostics=False)["differences"]:
                matches.append(key)
        if matches:
            item["matching_knockout_rolls"] = matches
    return dict(item, differences=diff)


def summarize(path, tolerance, strict_power=False):
    with path.open(encoding="utf-8-sig") as stream:
        steps = [compare(json.loads(line), tolerance, strict_power) for line in stream if line.strip()]
    compared = [item for item in steps if "differences" in item]
    actions = [item for item in compared if not item["replacement"]]
    return dict(steps=len(steps), compared=len(compared), tolerance=tolerance,
                actions=len(actions), power_samples=sum("power_tolerance" in i for i in actions),
                raw_hp_outside=sum("raw_hp_outside" in i for i in actions),
                hp_outside=sum("hp" in i["differences"] for i in actions),
                compared_replacements=sum(item["replacement"] for item in compared),
                outside=Counter(key for item in compared for key in item["differences"]),
                details=[item for item in steps if item.get("differences") or "unavailable" in item
                         or "raw_hp_outside" in item])


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("file", type=Path)
    parser.add_argument("--tolerance", type=int, default=2)
    parser.add_argument("--strict-power", action="store_true", help="use only the original damage range")
    args = parser.parse_args()
    if args.tolerance < 0:
        parser.error("negative tolerance")
    print(json.dumps(summarize(args.file, args.tolerance, args.strict_power), ensure_ascii=False, indent=2))

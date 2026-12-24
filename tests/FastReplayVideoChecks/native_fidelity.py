"""Prepare synthetic native actions, or verify reports from the real renderer."""
import copy
import json
import sys
from pathlib import Path


def read(path):
    return json.loads(Path(path).read_text(encoding="utf-8-sig"))


def prepare(plan, destination):
    opening = copy.deepcopy(plan["events"][0])
    opening["time"] = 0
    casts = [event for event in plan["events"]
             if event["kind"] == "attack" and event["attack"]["SkillType"] == 1]
    templates = {kind: next(event for event in casts if event["skill"]["attackType"] == kind)
                 for kind in (1, 2)}
    base = copy.deepcopy(casts[0]["attack"]["AttackAffects"][0])
    base.update(Id=plan["uids"][1], Index=1, HasAllHp=False, AllSpiritsHp=[])

    def cast(kind, time, hp, delta, miss=False, critical=False, hits=1):
        event = copy.deepcopy(templates[kind])
        event.update(time=time, round=1, side=0)
        affect = copy.deepcopy(base)
        affect["HpVar"] = dict(HpV=delta, HpLeft=hp, HitTimes=hits)
        event["attack"].update(IsMiss=miss, IsShaut=critical,
                               OffenseId=plan["uids"][0], DefenseId=plan["uids"][1],
                               OffenseIndex=1, DefenseIndex=1, AttackAffects=[affect])
        return event

    hp = opening["state"]["rival"][0]["hp"]
    plan["events"] = [opening, cast(1, 3000, hp, 0, miss=True, hits=0),
                      cast(2, 7000, hp-30, -30, critical=True),
                      cast(1, 11000, hp-120, -90, hits=3),
                      cast(2, 16000, hp-210, -90, hits=3)]
    healing = copy.deepcopy(base)
    healing["HpVar"] = dict(HpV=40, HpLeft=hp-170, HitTimes=1)
    plan["events"][-1]["attack"]["AttackAffects"].append(healing)
    end = copy.deepcopy(opening)
    end["time"] = 22000
    end["state"].update(finished=2, round=1)
    end["state"]["rival"][0]["hp"] = hp-170
    plan["events"].append(end)
    plan.update(duration=22000, rounds=1)
    Path(destination).write_text(json.dumps(plan, ensure_ascii=False), encoding="utf-8")


def check(plan, full, actions):
    assert full["status"] == f"complete {len(plan['events'])}/{len(plan['events'])}"
    expected = []
    for index, event in enumerate(plan["events"], 1):
        if event["kind"] != "attack" or event["attack"]["SkillType"] not in (1, 5):
            continue
        for affect in event["attack"]["AttackAffects"]:
            hp = affect["HpVar"]
            if not affect["HasAllHp"] and any(hp.values()):
                expected.append((index, plan["uids"].index(affect["Id"]), affect["Index"], hp["HpLeft"], hp["HpV"]))
    actual = [(entry["event"], entry["hpTarget"], entry["index"], entry["hp"], entry["delta"])
              for entry in full["audit"] if "hpTarget" in entry]
    assert actual == expected, "HP changes must preserve packet order, without omissions or duplicates"
    final = plan["events"][-1]["state"]
    for team, values in zip(full["teams"], (final["my"], final["rival"])):
        for pet, state in zip(team, values):
            assert pet["hp"] == state["hp"]
            assert [skill["pp"] for skill in pet["skills"]] == state["pps"]
    assert actions["status"] == "complete 6/6"
    audit = actions["audit"]
    for label in ("MISS", "BEAT_DOWN"):
        assert any(entry.get("reaction") == label for entry in audit)
        assert any(entry.get("nativeEvent") == label + "_END" for entry in audit)
    assert sum(entry.get("hits") == 3 and entry["perHit"] == -30 for entry in audit) == 2
    last_cast = [entry for entry in audit if entry["event"] == 5]
    ended = next(i for i, entry in enumerate(last_cast) if entry.get("nativeEvent") == "ATTACK_END")
    healed = next(i for i, entry in enumerate(last_cast) if entry.get("perHit") == 40)
    assert ended < healed, "Supplemental healing must wait for the cast animation"
    assert audit[-1]["result"] == 2
    print(json.dumps(dict(orderedHpChanges=len(actual), finalHpAndPp=True,
                         miss=True, critical=True, magicAndPhysicalMultiHit=True,
                         supplementalOrder=True, victory=True)))


if sys.argv[1] == "prepare":
    prepare(read(sys.argv[2]), sys.argv[3])
else:
    check(read(sys.argv[2]), read(sys.argv[3]), read(sys.argv[4]))

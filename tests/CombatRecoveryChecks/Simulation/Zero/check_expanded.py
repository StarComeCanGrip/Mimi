"""Check a mixed-roster candidate before adding it to the optional model list."""
import argparse
from collections import Counter
import json
from pathlib import Path
from cuda_arena import digest, read, validate
from iterate_unified import LIVE, audit_rosters, checked_copy, leads


def check(folder, previous, arena_dir=None, live_baseline=None):
    audit_rosters(folder)
    old = read(previous / "builds.json")
    migration = read(folder / "roster-upgrade.json")
    fit = read(folder / "fit.json")
    baseline = digest(previous / "ordinary.net")
    model = digest(folder / "ordinary.net")
    if (migration["source_net_sha256"] != baseline or migration["top_changes"] or
            migration["rows"] != fit["valid"] or migration["rows"] <= 0 or
            not 0 <= migration["exported_max_abs"] < 1e-4 or
            migration["parent_net_sha256"] != digest(folder / "parent.net") or
            fit["parent_sha256"] != migration["parent_net_sha256"] or
            fit["ordinary"]["sha256"] != model or not (folder / "ordinary.pt").is_file()):
        raise ValueError("invalid expansion or training provenance")
    if not (fit["ordinary"]["ce"] <= fit["parent"]["ce"] and
            fit["ordinary"]["mse"] <= fit["parent"]["mse"]):
        raise ValueError("historical calibration regressed")
    if fit.get("architecture") in ("ZER6","ZER7"):
        expected=0x5A455237 if fit["architecture"]=="ZER7" else 0x5A455236
        if (any(int.from_bytes((folder/name).read_bytes()[:4],"little")!=expected
                for name in ("initial-attention.net","ordinary.net")) or
                migration["initial_attention_sha256"]!=digest(folder/"initial-attention.net") or
                fit["forks"]["sha256"]!=digest(folder/"play/forks.json") or
                not 0<fit["forks"]["informative"]<=fit["forks"]["positions"]):
            raise ValueError("missing attention or paired outcomes")
        if "replay_forks" in fit:
            replay=Path(fit["replay"])
            extra=fit["replay_forks"]
            if (digest(replay/"parent.net")!=fit["parent_sha256"] or
                    digest(replay/"play/forks.json")!=extra["sha256"] or
                    not 0<extra["informative"]<=extra["positions"] or
                    fit["paired_positions"]!=fit["forks"]["positions"]+extra["positions"]):
                raise ValueError("invalid supplemental paired outcomes")
    arena_dir = arena_dir or folder
    for part in ("held","verify/held"):
        if digest(folder/part/"starts.json")!=digest(arena_dir/part/"starts.json"):
            raise ValueError("evaluation lineups changed")
    verdict = dict(model=model, baseline=baseline, approved=True, tests={})
    verdict["tests"], verdict["approved"] = series_check(arena_dir, "incumbent", fit, model, baseline, old)
    if live_baseline:
        live_hash = digest(live_baseline/"ordinary.net")
        legacy = read(live_baseline/"builds.json")
        tests,passed = series_check(arena_dir, "six", fit, model, live_hash, legacy)
        verdict.update(live_baseline=live_hash, live_tests=tests, approved=passed and verdict["approved"])
    return verdict


def series_check(folder, opponent, fit, model, baseline, old):
    tests = {}
    passed = True
    seeds = set()
    for label, path in [("screen", folder), ("confirm", folder / "verify")]:
        game = validate(path, "ordinary", opponent, 64)
        series = read(path / "held/starts.json")["starts"]
        if (game["challengerHash"].lower() != model or game["defenderHash"].lower() != baseline or
                len(series) != fit["species"] or game["challengerPets"] != fit["species"]):
            raise ValueError("model or evaluation pool changed")
        scores = game["scores"]
        pairs = Counter(zip(scores[::2], scores[1::2]))
        legacy = []
        for i, opening in enumerate(series):
            # CounterArena derives its RNG and panel seed from the opening index.
            if opening["i"] in seeds:
                raise ValueError("duplicate arena seed")
            seeds.add(opening["i"])
            if all(p in old for p in opening["a"] + opening["b"]):
                legacy.extend(scores[2*i:2*i+2])
        result = dict(totals=game["totals"], double_win=pairs[0,0], double_loss=pairs[1,1],
                      split=pairs[0,1]+pairs[1,0], old_loadouts=[legacy.count(k) for k in range(4)])
        tests[label] = result
        passed &= leads(result) and bool(legacy) and legacy.count(0) >= legacy.count(1)
    return tests, passed


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("previous", type=Path)
    parser.add_argument("--list-as", help="Add approved candidate without changing the default")
    parser.add_argument("--arena-dir", type=Path, help="Isolated rerun on the same withheld starts")
    parser.add_argument("--live-baseline", type=Path, help="Also require both series against six.net")
    args = parser.parse_args()
    result = check(args.folder, args.previous, args.arena_dir, args.live_baseline)
    report = (args.arena_dir or args.folder) / "verdict.json"
    if report.exists():
        if read(report) != result:
            raise ValueError("refusing to replace previous evidence")
    else:
        with report.open("x", encoding="utf8") as output:
            json.dump(result, output, indent=2)
    print(result)
    if not result["approved"]:
        raise SystemExit("candidate rejected")
    if args.list_as:
        name = args.list_as
        if not name.strip() or Path(name).name != name or ":" in name:
            raise ValueError("invalid model name")
        selection = (LIVE / "当前模型.txt").read_text(encoding="utf-8-sig").strip()
        if digest(LIVE / (selection + ".net")) != result.get("live_baseline", result["baseline"]):
            raise ValueError("active model changed")
        checked_copy(args.folder / "ordinary.net", LIVE / (name + ".net"))

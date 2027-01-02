"""Verify matched CUDA arenas and the two historical prediction metrics before promotion."""
import argparse
import json
from collections import Counter
from pathlib import Path
from statistics import mean, stdev

from cuda_arena import digest, read, validate


def summary(scores):
    if not scores or len(scores) % 2:
        raise ValueError("missing paired games")
    pairs = list(zip(scores[::2], scores[1::2]))
    counts = Counter(pairs)
    margins = [pair.count(0)-pair.count(1) for pair in pairs]
    # Pair, not game, is the sampling unit. Ties and timeouts contribute zero.
    return dict(totals=[scores.count(i) for i in range(4)], double_win=counts[0, 0],
                double_loss=counts[1, 1], split=counts[0, 1]+counts[1, 0],
                margin_per_pair=mean(margins),
                se=stdev(margins)/len(pairs)**.5 if len(pairs)>1 else None)


def leads(stats, allow_tie=False):
    w, l, d, u = stats["totals"]
    delta = int(not allow_tie)
    return (w-l >= delta and stats["double_win"]-stats["double_loss"] >= delta
            and (allow_tie or w+l+d >= .9*(w+l+d+u)))


def regression_screen(stats):
    """Paired score rate is 0.5 + mean(pair margin)/4. Reused groups guard regressions."""
    overall=stats["overall"]
    lower=.5+(overall["margin_per_pair"]-1.96*overall["se"])/4
    weakest=min(.5+t["margin_per_pair"]/4 for t in stats["groups"].values())
    complete=all(t["totals"][3]==0 for t in stats["groups"].values())
    return dict(stats, rule="paired-regression-v2", lower95=lower, weakest=weakest,
                passed=complete and lower>=.48 and weakest>=.45)


def league(scores, groups, *, regression=False):
    if list(groups.items()) != [("mixed",112), ("confirm",112), ("old97",224), ("jan01",112)]:
        raise ValueError("unexpected group layout")
    tests = {}
    overall = summary(scores)
    for key, n in groups.items():
        tests[key] = summary(scores[:2*n])
        scores = scores[2*n:]
    if scores or sum(sum(t["totals"]) for t in tests.values()) != 1120:
        raise ValueError("incomplete group")
    stats=dict(groups=tests, overall=overall,
               passed=all(leads(t, k=="old97") for k,t in tests.items()))
    return regression_screen(stats) if regression else stats


def independent(scores, *, attempt=None):
    stats = summary(scores)
    # Approximate paired interval for a single predetermined comparison.
    stats["passed"] = bool(leads(stats) and stats["se"] is not None
                            and stats["margin_per_pair"] > 1.96*stats["se"])
    if attempt is not None:
        # Spend at most .025 across an open-ended sequence of challengers.
        # All endpoints must pass, so this is an intersection-union test.
        from statistics import NormalDist
        if not isinstance(attempt,int) or attempt<1:
            raise ValueError("invalid candidate number")
        alpha=.025/(attempt*(attempt+1))
        lower=.5+(stats["margin_per_pair"]+NormalDist().inv_cdf(alpha)*stats["se"])/4
        stats.update(rule="paired-confirm-v2",attempt=attempt,alpha=alpha,lower=lower,
                     passed=bool(stats["passed"] and not stats["totals"][3] and lower>.5))
    return stats


def lineups(path):
    games = read(path)["starts"]
    teams = [tuple(sorted(p["Id"] for p in g[k])) for g in games for k in ("a","b")]
    if len(set(teams)) != len(teams) or len({g["i"] for g in games}) != len(games):
        raise ValueError("duplicate team or arena index")
    return set(teams)


def disjoint_draw(manifest, excluded, count):
    """Choose by species and source order only, before playing either side."""
    if count < 1 or not manifest.get("useStartSeed"):
        raise ValueError("expected a fresh seeded draw")
    seen = set(excluded)
    selected = []
    for game in manifest["starts"]:
        sides = [tuple(sorted(p["Id"] for p in game[k])) for k in ("a","b")]
        if sides[0] == sides[1] or any(side in seen for side in sides):
            continue
        selected.append(game)
        seen.update(sides)
        if len(selected) == count:
            return dict(manifest, starts=selected)
    raise ValueError("insufficient unused lineups")


PAIRED_RANDOM = "round-side-v1"


def verify_rng(record, protocol):
    if (record.get("pairedRandom") != protocol or
            record.get("randomRepeats", 1 if protocol is None else None) != 1):
        raise ValueError("unexpected arena random protocol or repeated diagnostic games")


def evidence(folder, model, candidate, defender, visits, protocol=PAIRED_RANDOM):
    e = validate(folder, model, "incumbent", visits)
    verify_rng(e, protocol)
    manifest = read(folder/"held/starts.json")
    if e.get("useStartSeed",False) != manifest.get("useStartSeed",False):
        raise ValueError("arena seed mode differs from manifest")
    if (e["challengerHash"].lower() != candidate or e["defenderHash"].lower() != defender
            or e["challengerPets"] != e["defenderPets"] or e["compareReplies"]
            or e["policyOnly"] != (visits == 0) or e["searchVisits"] != e["searches"]*visits):
        raise ValueError("unexpected opponent or budget")
    if visits == 0:
        if e["searches"] or e["policyEvaluations"] != e["cuda"]["Rows"]:
            raise ValueError("search in policy-only game")
    elif e["searches"] <= 0 or e["policyEvaluations"]:
        raise ValueError("missing fixed-budget searches")
    return e["scores"]


def ancestry(trial, candidate, base):
    seen, chain = set(), []
    while True:
        fit = read(trial/"fit.json")
        start = Path(fit["source"])
        score, = [e for e in fit["epochs"] if e["sha256"] == candidate]
        if "history" in base and fit.get("history") != base["history"]:
            raise ValueError("held-out history has changed")
        if "parent_pt" in fit and fit["parent_pt"] != digest(start/"parent.pt"):
            raise ValueError("training checkpoint has changed")
        if fit.get("league") and fit["opponent_sha256"] != digest(start/"opponent.net"):
            raise ValueError("league opponent has changed")
        if fit["algorithm"] == "terminal-value":
            if chain or not score["passed"] or score["holdout"] >= fit["original_holdout_mse"]:
                raise ValueError("invalid post-PPO value calibration")
            if score["changed"] or score["ce"] != fit["baseline"]["ce"]:
                raise ValueError("calibration changed the policy")
        elif fit["algorithm"] != "terminal-ppo":
            raise ValueError("unexpected training method")
        if (fit["visits"] or candidate in chain
                or digest(start/"parent.net") != fit["parent"] or not 0 <= fit["behavior_error"] < 1e-4
                or fit["valid"] != base["valid"]):
            raise ValueError("training lineage differs")
        seen.update(lineups(start/"play/starts.json"))
        chain.append(candidate)
        if len(chain)==1:
            latest = score
        candidate = fit["parent"]
        if candidate == base["scores"]["control"]["sha256"]:
            if fit["algorithm"] != "terminal-ppo":
                raise ValueError("missing full-parameter PPO stage")
            if any(fit["baseline"][k] != base["scores"]["control"][k] for k in ("ce","mse")):
                raise ValueError("control metrics differ")
            return seen, latest, chain
        trial = Path(read(start/"previous.json")["trial"])


def check(trial, model, arena, fresh, control, incumbent, protocol=PAIRED_RANDOM):
    base = read(control/"fit.json")
    parent = digest(control/"control.net")
    before = digest(incumbent)
    candidate = digest(trial/f"{model}.net")
    if before != base["parent"] or parent != base["scores"]["control"]["sha256"]:
        raise ValueError("incumbent or control changed")
    seen, score, chain = ancestry(trial,candidate,base)
    tests = {}
    groups = read(arena/"held/groups.json")
    for visits in (0,64):
        tests[f"visits{visits}"] = league(evidence(arena,model,candidate,before,visits,protocol),groups)
    extra = trial/(fresh+"-inc")
    extra_control = trial/(fresh+"-control")
    if digest(extra/"held/starts.json") != digest(extra_control/"held/starts.json"):
        raise ValueError("different ablation lineups")
    for folder in (arena,extra):
        teams = lineups(folder/"held/starts.json")
        if seen & teams:
            raise ValueError("training or test lineup reused")
        seen.update(teams)
    for name, folder, opponent in [("independent",extra,before),("ablation",extra_control,parent)]:
        tests[name] = independent(evidence(folder,model,candidate,opponent,0,protocol))
    historical = all(score[k] <= base["baseline"][k] for k in ("ce","mse"))
    return dict(model=candidate, incumbent=before, control=parent, chain=chain, historical=historical,
                pairedRandom=protocol,
                start_metrics=base["baseline"], metrics=score, tests=tests,
                approved=historical and all(t["passed"] for t in tests.values()))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("trial","model","arena","fresh","control","incumbent"):
        parser.add_argument(name, type=str if name in ("model","fresh") else Path)
    args = parser.parse_args()
    verdict = check(**vars(args))
    result = json.dumps(verdict,indent=2)
    print(result)
    (args.trial/f"{args.model}-{args.fresh}-verdict.json").write_text(result,encoding="utf8")
    raise SystemExit(0 if verdict["approved"] else 1)

"""Recompute a paired v2 decision from frozen artifacts. Never install weights."""
import argparse
import json
from pathlib import Path

from cuda_arena import digest, read, validate
from policy_gate import ancestry, independent, league, lineups, verify_rng, PAIRED_RANDOM


def verify(root, attempt):
    prefix=f"confirm-v2-{attempt:03}"
    saved=read(root/(prefix+".json"))
    plan=saved["plan"]
    name=plan["candidate"]
    trial=root/name.split("/")[0]
    base=read(root/"parent09/fit.json")
    baseline=root.parent/"V15/live/ordinary.net"
    control=root/"parent09/control.net"
    candidate=root/(name+".net")
    suite=root.parent/"V15/revised/screen/held"
    if (plan["rule"]!="paired-confirm-v2" or plan["attempt"]!=attempt
            or plan["pairs"]!=6144 or plan["fixed_pairs"]!=768
            or plan["seed"]!=317900000+2*attempt or plan["hash"]!=digest(candidate)
            or plan["baseline"]!=digest(baseline) or plan["control"]!=digest(control)
            or plan["baseline"]!=read(root/"run09/roster-upgrade.json")["source_net_sha256"]
            or plan["control"]!=base["scores"]["control"]["sha256"]):
        raise ValueError("model, schedule or reference changed")
    used,score,chain=ancestry(trial,plan["hash"],base)
    review=read(trial/(prefix+"-review.json"))
    if (chain!=plan["chain"] or score!=plan["metrics"] or review["model"]!=plan["hash"]
            or review["weights"]!=digest(candidate.with_suffix(".pt"))
            or review["incumbent"]!=digest(root/"run09/parent.net")
            or review["history"]!=base["history"]
            or review["groups"]["total"]["samples"]!=base["valid"]):
        raise ValueError("history or lineage changed")
    historical=all(abs(review["groups"]["total"]["candidate"][k]-score[k])<=1e-6
                   and score[k]<=base["baseline"][k] for k in ("ce","mse"))
    paths={"screen":suite/"starts.json",prefix:root/prefix/"held/starts.json",
           prefix+"-fixed":root/(prefix+"-fixed")/"held/starts.json"}
    for key,count in zip(paths,(560,6144,768)):
        teams=lineups(paths[key])
        if len(teams)!=2*count or used & teams:
            raise ValueError("overlap or incomplete lineup set")
        used.update(teams)
        if key!="screen" and (digest(paths[key])!=saved[key] or not read(paths[key]).get("useStartSeed")):
            raise ValueError("invalid independent draw")
    tests={}
    for label,group,budget,foe in [
        ("screen","screen",0,"live"),("live",prefix,0,"live"),
        ("parent09/control",prefix,0,"parent09_control"),("fixed","screen",64,"live"),
        ("fresh_fixed",prefix+"-fixed",64,"live")]:
        folder=root/"arena"/name/(group+"-"+foe)
        e=validate(folder,"new","old",budget)
        verify_rng(e,PAIRED_RANDOM)
        if (e["challengerHash"].lower()!=plan["hash"]
                or e["defenderHash"].lower()!=plan["baseline" if foe=="live" else "control"]
                or e["startsHash"].lower()!=digest(paths[group])
                or e.get("useStartSeed",False)!=read(paths[group]).get("useStartSeed",False)
                or e["roundLimit"]!=180 or e["adjudication"]!="pp-180-mean-ratio-v1"
                or len(e["endings"])!=len(e["scores"]) or "Playing" in e["endings"]
                or 3 in e["scores"] or e["compareReplies"] or e["policyOnly"]!=(budget==0)
                or e["searchVisits"]!=e["searches"]*budget
                or (budget and (not e["searches"] or e["policyEvaluations"]))
                or (not budget and (e["searches"] or e["policyEvaluations"]!=e["cuda"]["Rows"]))):
            raise ValueError("unmatched evaluation: "+label)
        tests[label]=(league(e["scores"],read(suite/"groups.json"),regression=True)
                      if group=="screen" else independent(e["scores"],attempt=attempt))
        if tests[label]!=saved[label]:
            raise ValueError("stored metrics differ: "+label)
    return dict(selected=name,model=plan["hash"],plan=plan,historical=historical,
                approved=historical and all(t["passed"] for t in tests.values()),**tests)


if __name__=="__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("root",type=Path)
    parser.add_argument("attempt",type=int)
    verdict=verify(**vars(parser.parse_args()))
    print(json.dumps(verdict,indent=2))
    raise SystemExit(0 if verdict["approved"] else 1)

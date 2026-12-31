"""Audit a paired rollout experiment. This command never stages a checkpoint."""
import argparse
import json
import math
from collections import defaultdict
from hashlib import sha256
from pathlib import Path


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def robustness(path):
    complete = gap = consistent = reverse = 0
    for source in path.glob("game-*.json"):
        for row in read(source)["rows"]:
            groups = defaultdict(list)
            for q in row["pairs"]:
                a,b = q["left"],q["right"]
                groups[q["b"]].append(None if a is None or b is None else a-b)
            if any(None in rr for rr in groups.values()):
                continue
            complete += 1
            margins = [sum(events) for events in zip(*groups.values())]
            total = sum(margins)
            if not total:
                continue
            gap += 1
            # Drop the same repetition across all opposing moves.
            leave_one = [total*(total-x) for x in margins]
            consistent += min(leave_one)>0
            reverse += min(leave_one)<0
    return dict(complete=complete,gap=gap,consistent=consistent,reverse=reverse)


def sign_test(a,b):
    n=a+b
    return min(1.,2*sum(math.comb(n,k) for k in range(min(a,b)+1))/2**n)


def summarize(root,out,report):
    arena=read(report)
    new=[any(p["Id"] in (2150,2811,3087,2179) for p in team) for team in arena["validation"]]
    head=read(out/"head.json")
    played=head["scores"]
    if len(played)!=2*len(read(root/"cf1"/"starts.json")["starts"]):
        raise ValueError("incomplete paired arena")
    pairs=list(zip(played[::2],played[1::2]))
    wins,losses=pairs.count((0,0)),pairs.count((1,1))
    result=dict(head=dict(totals=head["totals"],both_won=wins,both_lost=losses,
                          split=sum(set(p)=={0,1} for p in pairs),decisive_pair_sign_p=sign_test(wins,losses)),
                train=robustness(root/"cftrain"),held=robustness(root/"cf1"),arena={})
    for folder,model in [(root,"reference"),(root,"addition-413"),(out,"ordinary"),(out,"paired")]:
        a=read(folder/(model+".arena.json"))["outcomes"]
        if len(a)!=128 or len(new)!=len(a) or any(x not in range(4) for x in a):
            raise ValueError("bad series")
        if model=="reference" and a!=arena["baselineOutcomes"]:
            raise ValueError("different reference")
        stats=dict(sha256=sha256((folder/(model+".net")).read_bytes()).hexdigest(),
                   total=[a.count(k) for k in range(4)])
        for name,flag in [("old",False),("new",True)]:
            subset=[i for i,f in enumerate(new) if f==flag]
            stats[name]=[sum(a[i]==k for i in subset) for k in range(4)]
        stats["old_regressions"]=[i+1 for i,base in enumerate(arena["baselineOutcomes"])
                                  if not new[i] and base==0 and a[i]!=0]
        result["arena"][model]=stats
    (out/"comparison.json").write_text(json.dumps(result,indent=2),encoding="utf8")
    print(result)


if __name__=="__main__":
    parser=argparse.ArgumentParser()
    for name in ("root","out","report"):
        parser.add_argument(name,type=Path)
    args=parser.parse_args()
    summarize(args.root,args.out,args.report)

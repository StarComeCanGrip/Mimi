"""Audit completed rolling self-play batches without reading the slot being written."""
from collections import Counter
import gzip
from itertools import combinations
import json
from pathlib import Path

import numpy as np


def read(path):
    return json.loads(path.read_text(encoding="utf8"))


def inspect(work):
    schema = read(work.parent/"ladder10/schema.json")
    ids = np.array(schema["ids"], dtype=np.int64)
    n = len(ids)
    side = 90 + 3*n
    width = schema["Width"]
    if width != 4+2*side:
        raise ValueError("unexpected feature layout")
    state = read(work/"state.json")
    # Leave two slots for prefetch and the next write. Scan oldest first.
    stop = state["batches"]
    first = max(0, stop-6)
    counts = Counter()
    expected = state["trained"]
    batches = []
    for i in reversed(range(first,stop)):
        name = work/f"batch{i%8:06d}"
        meta = read(name.with_suffix(".json"))
        if meta["offset"]+meta["count"] != expected:
            raise ValueError("batch changed, rerun")
        expected = meta["offset"]
        batches.append((name,meta))
    for name,meta in reversed(batches):
        with gzip.open(name.with_suffix(".bin.gz"),"rb") as file:
            for game in meta["stats"]:
                if game["Outcome"] is None:
                    continue
                k = game["Samples"]
                rows = np.frombuffer(file.read(4*k*(width+n+1)),"<f4").reshape(k,width+n+1)
                # ZeroGames.Save emits the two decisions consecutively. Exclude
                # replacements and forced actions. Match both views of the board.
                a,b = rows[:,4:4+side], rows[:,4+side:width]
                x,y = (-ids[z[:,20:20+n].argmax(1)] for z in (a,b))
                valid = (a[:,0]>0)&(b[:,0]>0)&(a[:,2]==0)&(b[:,2]==0)&(x!=y)
                match = np.flatnonzero(valid[:-1] & valid[1:] & (x[:-1]==y[1:]) &
                                       (y[:-1]==x[1:]) & (rows[:-1,0]==rows[1:,0]))
                pairs = set()
                for j in match:
                    if (np.array_equal(rows[j,:4],rows[j+1,:4]) and
                            np.array_equal(a[j],b[j+1]) and np.array_equal(b[j],a[j+1])):
                        pairs.add((game["Source"],*sorted((int(x[j]),int(y[j])))))
                counts.update(pairs)
            if file.read(1) or read(name.with_suffix(".json"))["offset"] != meta["offset"]:
                raise ValueError("batch changed, rerun")
    result = dict(firstGame=expected+1,lastGame=state["trained"],modes={})
    for p in batches[0][1]["pools"]:
        mode = p["mode"]
        pets = sorted(set().union(*p["teams"]))
        eligible = {tuple(map(int,key.split("/")[1:])) for key in state["pairs"] if key.startswith(f"{mode}/")}
        if len(eligible)!=p["pairs"]:
            raise ValueError("lead cycle incomplete, cannot infer eligible set")
        data = [(x,y,counts[mode,x,y]) for x,y in combinations(pets,2) if (x,y) in eligible]
        missing = [(x,y) for x,y in combinations(pets,2) if (x,y) not in eligible]
        result["modes"][mode] = dict(species=len(pets),eligible=len(data),unavailable=len(missing),
            observed=sum(k>0 for x,y,k in data),oneOrTwo=sum(0<k<=2 for x,y,k in data),
            atLeastTen=sum(k>=10 for x,y,k in data),unavailablePairs=missing,gamesPerPair=data)
    return result


if __name__ == "__main__":
    root = Path("artifacts/ZeroTrial/continuous")
    report = inspect(root)
    (root/"pair-report.json").write_text(json.dumps(report),encoding="utf8")
    print(report["firstGame"],report["lastGame"])
    for mode,stats in report["modes"].items():
        print(mode,{k:v for k,v in stats.items() if isinstance(v,int)})

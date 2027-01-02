"""Paired terminal outcomes for the two actions at one self-play decision."""
import numpy as np
import torch
from cuda_arena import digest, read


def advantages(outcomes, repeats):
    if (len(outcomes)!=2*repeats or repeats<2 or
            any(v is not None and (type(v) is not int or v not in (-1,0,1)) for v in outcomes)):
        raise ValueError("invalid fork results")
    pairs=[(a-b)*.5 for a,b in zip(outcomes[::2],outcomes[1::2]) if a is not None and b is not None]
    # Unfinished comparisons provide no preference. Keep the fixed denominator.
    return sum(pairs)/repeats, len(pairs), sum(p!=0 for p in pairs)


def outcome_loss(logit_change, gap):
    """Fit the relative policy update to paired terminal advantages.

    Opposing results cancel. Unsettled or identical outcomes supply no gradient.
    """
    return torch.nn.functional.binary_cross_entropy_with_logits(
        logit_change, (1+gap)*.5, weight=gap.abs())


def read_forks(folder, data, ids):
    path=folder/"play"
    evidence=read(path/"forks.json")
    starts=read(path/"starts.json")
    cuda=evidence["cuda"]
    if (evidence["source"].lower()!=digest(path/"starts.json") or
            evidence["parent"].lower()!=digest(folder/"parent.net") or
            cuda["Rows"]<=0 or cuda["Batches"]<=0 or not 0<=cuda["ReferenceError"]<1e-4
            or evidence["visits"]<=0 or starts["keys"]!=ids):
        raise ValueError("invalid fork provenance")
    cases={item["i"]:item for item in evidence["cases"]}
    if len(cases)!=len(evidence["cases"]):
        raise ValueError("duplicate fork record")
    count=finished=discordant=0
    rows=[]
    for g in starts["starts"]:
        case=read(path/("game-%04d.json"%g["i"]))
        if case["result"] is None:
            continue
        item=cases.pop(g["i"])
        n=len(case["choices"])
        a,b=item["Keys"]
        moves=case["steps"][item["step"]]
        seat=0 if item["Mine"] else 1
        if (not 0<=item["Row"]<n or not 0<a<len(ids) or not 0<b<len(ids) or a==b
                or moves[seat]!=item["Moves"][0] or item["Reply"]!=moves[1-seat]
                or item["Moves"][0]==item["Moves"][1]):
            raise ValueError("misaligned pair")
        adv,complete,different=advantages(item["Outcomes"],evidence["repeats"])
        finished+=complete
        discordant+=different
        rows.append((count+item["Row"],a,b,adv))
        count+=n
    if count!=len(data) or cases or not discordant:
        raise ValueError("incomplete fork records")
    idx,first,second,gap=map(np.asarray,zip(*rows))
    sample=data[idx]
    actions=torch.as_tensor(np.stack([first,second],1),device=data.device,dtype=torch.long)
    if (sample[:,-len(ids)-1:-1].gather(1,actions)<0).any():
        raise ValueError("illegal fork label")
    return sample,actions,torch.as_tensor(gap,device=data.device,dtype=torch.float32),dict(
        positions=len(rows), pairs=len(rows)*evidence["repeats"], complete=finished, discordant=discordant,
        informative=int(np.count_nonzero(gap)), visits=evidence["visits"], sha256=digest(path/"forks.json"),
        uncertainty=evidence.get("uncertainty",False))

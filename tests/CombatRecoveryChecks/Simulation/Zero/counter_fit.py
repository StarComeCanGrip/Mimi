"""Offline paired-rollout update and its matched ordinary self-play control."""
import argparse
import copy
import json
from pathlib import Path
import numpy as np
import torch
from torch import nn
from team_train import TeamNet
from mechanics_trial import features, objective, split
from promote import decode, read


def cases(path, keys, seen):
    meta = read(path/"starts.json")
    if meta["keys"] != keys:
        raise ValueError("training vocabulary changed")
    rows, pairs, advantages = [], [], []
    total = excluded = finished = 0
    for match in meta["starts"]:
        for side in ("a","b"):
            team = tuple(sorted(p["Id"] for p in match[side]))
            if team in seen or len(set(team)) != 6 or (not meta.get("unified") and 2179 in team):
                raise ValueError("reused roster or reserved pet")
            seen.add(team)
        game = read(path/("game-%04d.json" % match["i"]))
        if game["i"] != match["i"]:
            raise ValueError("wrong game")
        if game["result"] is None:
            continue
        finished += 1
        for r in game["rows"]:
            policy = np.full(len(keys),-1,np.float32)
            for a in r["arms"]:
                k = a["Key"]
                if k <= 0 or policy[k] != -1:
                    raise ValueError("unknown or duplicate action")
                policy[k] = a["Visits"]/meta["visits"]
            if not np.isclose(policy.clip(min=0).sum(),1):
                raise ValueError("missing visits")
            rows.append([*r["x"],*policy,game["result"]])
            pairs.append([a["Key"] for a in r["arms"][:2]])
            by_reply = {}
            for q in r["pairs"]:
                total += 1
                group = by_reply.setdefault(q["b"],[])
                if q["left"] is None or q["right"] is None:
                    excluded += 1
                    continue
                group.append((q["left"]-q["right"])/2)
            # Give each tested reply equal weight. Incomplete pairs have no
            # winner. Require two complete comparisons per reply.
            required=meta["repeats"]//2 if meta.get("unified") else 2
            valid = all(len(g)>=required for g in by_reply.values())
            advantages.append(np.mean([np.mean(g) for g in by_reply.values()]) if valid else 0.)
    info = dict(starts=len(meta["starts"]),finished=finished,states=len(rows),
                pairs=total,unresolved_pairs=excluded,informative=int(np.count_nonzero(advantages)))
    data = torch.tensor(np.asarray(rows,np.float32),device="cuda")
    if data.shape[1]!=377+7*len(keys) or not torch.isfinite(data).all():
        raise ValueError("invalid features")
    return (data,torch.tensor(pairs,device="cuda"),torch.tensor(advantages,dtype=torch.float32,device="cuda")),info


def delta(net,x,pairs):
    logits = net(x).gather(1,pairs)
    return logits[:,0]-logits[:,1]


def fit(folder,out,report):
    torch.set_num_threads(2)
    torch.backends.cuda.matmul.allow_tf32 = False
    print(torch.cuda.get_device_name(),flush=True)
    keys, groups = split(folder,True)
    seed = torch.load(folder/"addition-413.pt",map_location="cpu",weights_only=True)
    if seed["keys"] != keys:
        raise ValueError("parent vocabulary changed")
    parent = TeamNet(folder/"initial-413.net",allies=True)
    parent.features = features(folder,keys)
    parent.shared = nn.Linear(parent.features.size(1),8,bias=False)
    parent.load_state_dict(seed["state"])
    parent.cuda().eval()
    arena = read(report)
    seen = {tuple(sorted(p["Id"] for p in team)) for team in arena["validation"]}
    seen.add(tuple(sorted(p["Pet"]["Id"] for p in arena["mine"])))
    train, train_info = cases(folder/"cftrain",keys,seen)
    test, test_info = cases(folder/"cf1",keys,seen)
    print(train_info,test_info,flush=True)
    w = parent.width
    @torch.no_grad()
    def check(net,path):
        ids,predict = decode(path.read_bytes())
        if keys != ids:
            raise ValueError("bad export")
        x = test[0][:64]
        arr = x.cpu().numpy()
        np.testing.assert_allclose(predict(arr[:,:w],arr[:,w:w+192]),net(x).cpu().numpy(),rtol=0,atol=1e-4)
    check(parent,folder/"addition-413.net")
    @torch.no_grad()
    def evaluate(net):
        result = {}
        for name in ("old_test","new_test"):
            vals = torch.cat([objective(net,t,False) for t in groups[name].split(1024)])
            result[name] = vals.mean(0).tolist()
        for name,(x,keys2,gap) in (("held",test),("training",train)):
            raw = delta(net,x,keys2)
            reward = gap*raw.sign()
            result[name] = dict(correct=int((reward>0).sum()),count=int((gap!=0).sum()),
                                alignment=float(reward.sum()/gap.abs().sum()),
                                mse=float(objective(net,x,False)[:,1].mean()))
        return result
    metrics = dict(train=train_info,test=test_info,parent=evaluate(parent))
    # Same initial parameters, state order, replay and optimization budget.
    replay = torch.cat([groups["old"],groups["addition"]])
    data,pair,adv = train
    out.mkdir(parents=True,exist_ok=True)
    for tag in ("ordinary","paired"):
        net = copy.deepcopy(parent).train()
        opt = torch.optim.AdamW(net.parameters(),lr=.00015)
        rng = torch.Generator(device="cuda").manual_seed(907)
        for epoch in range(6):
            for ix in torch.randperm(len(data),device="cuda",generator=rng).split(96):
                j = torch.randint(len(replay),(len(ix),),device="cuda",generator=rng)
                opt.zero_grad(set_to_none=True)
                loss = objective(net,torch.cat([data[ix],replay[j]]),False).mean(0).sum()
                if tag=="paired":
                    # A tie leaves the original target untouched. Long-run return
                    # differences train the relative logits of these two legal actions.
                    d = delta(net,data[ix],pair[ix])
                    margin = nn.functional.softplus(-adv[ix].sign()*d)
                    loss = loss+(margin*adv[ix].abs()).mean()
                loss.backward()
                nn.utils.clip_grad_norm_(net.parameters(),1.,error_if_nonfinite=True)
                opt.step()
        net.eval()
        metrics[tag] = evaluate(net)
        model = out/(tag+".net")
        net.write(model,data[:1])
        check(net,model)
        torch.save(dict(keys=keys,state=net.state_dict()),model.with_suffix(".pt"))
    print(metrics)
    (out/"fit.json").write_text(json.dumps(metrics,indent=2))


if __name__=="__main__":
    ap=argparse.ArgumentParser()
    ap.add_argument("folder",type=Path)
    ap.add_argument("output",type=Path)
    ap.add_argument("report",type=Path)
    args=ap.parse_args()
    fit(args.folder,args.output,args.report)

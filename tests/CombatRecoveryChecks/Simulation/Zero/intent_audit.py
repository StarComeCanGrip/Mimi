"""Evaluate opponent-response heads on new games with no training updates."""
import argparse
import gzip
import json
from pathlib import Path

import numpy as np
import torch

from intent_targets import Intent, targets
from policy_fit import restore, read, digest


def metrics(scores, truth, available):
    switched = truth >= 4
    slots = truth[switched]-4
    live = available[switched]
    choice = scores[switched,4:]
    # Compare the networks after restricting both to the same pre-action bench.
    possible = live.gather(1,slots[:,None]).flatten()
    masked = choice.masked_fill(~live,-torch.inf)
    baseline = (1/live[possible].sum(1)).mean()
    return dict(samples=len(scores), switches=len(slots),
                switch_brier=float((scores.softmax(1)[:,4:].sum(1)-switched.float()).square().mean()),
                all_action_hits=int((scores[switched].argmax(1)==slots+4).sum()),
                hits=int((choice.argmax(1)==slots).sum()),
                comparable=int(possible.sum()), random_bench=float(baseline) if possible.any() else None,
                masked_hits=int(((masked.argmax(1)==slots)&possible).sum()))


@torch.no_grad()
def evaluate(probe, checkpoints):
    play = probe/"play"
    manifest, proof = read(play/"starts.json"),read(play/"cuda.json")
    if proof['games']!=proof['finished'] or proof['seed']!=manifest['seed']:
        raise ValueError("incomplete probe games")
    models = {}
    for path in checkpoints:
        meta = read(path.parent/"fit.json")
        if proof["seed"] == read(Path(meta["source"])/"play/cuda.json")["seed"]:
            raise ValueError("training seed reused")
        model = restore(path.parent,path.stem)
        if model.ids != manifest["keys"]:
            raise ValueError("probe vocabulary mismatch")
        intent = Intent(model,per_pet=meta.get("intent_per_pet",False)).cuda()
        intent.load_state_dict(torch.load(path.with_suffix(".intent.pt"),weights_only=True,map_location="cuda"))
        models[str(path)] = model,intent,[]
    labels, available, own = [],[],[]
    for index in range(proof["games"]):
        game = read(play/f"game-{index:04}.json")
        pairs = targets(game)
        rows = np.flatnonzero(pairs[:,1]>=0)
        if not len(rows):
            continue
        width = model.width+192+len(model.ids)+1
        with gzip.open(play/f"turns-{index:04}.bin.gz") as stream:
            raw = np.frombuffer(stream.read(),"<f4").reshape(len(pairs),width)
        data = torch.from_numpy(raw[rows,:model.width+192].copy())
        pets = data[:,-96:].reshape(-1,6,16)
        available.append((pets[:,:,1]>0)&(pets[:,:,2]==0))
        labels.extend(pairs[rows,1])
        own.extend(game["responses"][s][seat]>=4 for s,seat in (game["decisionsAt"][i] for i in rows))
        action = torch.tensor(np.asarray(game["choices"])[rows],device="cuda",dtype=torch.long)
        data = data.cuda()
        for model,head,pred in models.values():
            _,h,*team = model(data,return_latent=True,return_opponents=head.per_pet)
            pred.append(head(h,model.tables()[action],*team)[:,1].cpu())
    bench,truth,subset = torch.cat(available), torch.tensor(labels), torch.tensor(own)
    results = {}
    for key,(_,_,pred) in models.items():
        logits = torch.cat(pred)
        results[key] = dict(sha256=digest(Path(key)),intent_sha256=digest(Path(key).with_suffix(".intent.pt")),
                            all=metrics(logits,truth,bench),
                            after_switch=metrics(logits[subset],truth[subset],bench[subset]))
    return dict(seed=proof["seed"],games=proof["games"],results=results)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("probe",type=Path)
    parser.add_argument("output",type=Path)
    parser.add_argument("checkpoints",type=Path,nargs="+")
    args = parser.parse_args()
    torch.set_num_threads(2)
    report = evaluate(args.probe,args.checkpoints)
    with args.output.open("x",encoding="utf8") as f:
        json.dump(report,f,indent=2,allow_nan=False)
    print(report)

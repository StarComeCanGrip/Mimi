"""Post-PPO value calibration on new policy-only games, with a whole-game holdout."""
import argparse
import json
from pathlib import Path

import torch

from policy_fit import (audit, behavior, digest, history_validation, read, restore,
                        trajectories)


def fit_delta(features, logits, outcomes, penalty):
    """One damped least-squares step on terminal MSE around the PPO solution."""
    if penalty <= 0:
        raise ValueError("positive damping required")
    v = logits.double().tanh()
    jac = features.double() * (1-v.square())[:,None]
    gram = jac.T @ jac
    gram.diagonal().add_(penalty * len(v))
    return torch.linalg.solve(gram, jac.T @ (outcomes.double()-v)).float()


@torch.no_grad()
def design(net, data):
    # Retain the exact pre-activations used by the two linear readouts.
    inputs = {}
    def capture(layer, args):
        inputs[layer] = args[0]
    hooks = [layer.register_forward_pre_hook(capture) for layer in (net.output,net.head)]
    parts = []
    try:
        for batch in data.split(1024):
            x = batch.cuda()
            logits = net(x)[:,-1]
            team = x[:,net.width:net.width+192].reshape(len(x),12,16)
            index = team[:,:,[0,8,10,12,14]].long()
            gain = torch.nn.functional.pad(net.gain.abs(),(1,0))[index].amax((1,2))[:,None]
            ones = torch.ones_like(gain)
            features = torch.cat((inputs[net.output],ones,inputs[net.head]*gain,gain),1)
            parts.append(torch.cat((features,logits[:,None],x[:,-1:]),1))
    finally:
        for hook in hooks:
            hook.remove()
    rows = torch.cat(parts)
    return rows[:,:-2], rows[:,-2], rows[:,-1]


@torch.no_grad()
def calibrate(folder, source, output, penalties):
    torch.set_num_threads(2)
    torch.backends.cuda.matmul.allow_tf32 = False
    net = restore(folder)
    parent = digest(folder/"parent.net")
    if parent not in [e["sha256"] for e in read(source/"fit.json")["epochs"]]:
        raise ValueError("parent must be an existing PPO checkpoint")
    data, keys, proof, ends = trajectories(folder,net)
    _,_,_,error = behavior(net,data,keys,proof["temperature"])
    features, logits, rewards = design(net,data)
    cut = ends[int(.8*len(ends))-1]
    valid, hashes = history_validation(net.ids)
    baseline, selected = audit(net,valid)
    output.mkdir(parents=True,exist_ok=False)
    previous = folder/"previous.json"
    if previous.exists():
        if Path(read(previous)["trial"]).resolve()!=source.resolve():
            raise ValueError("different training parent")
    else:
        with previous.open("x") as f:
            json.dump(dict(trial=str(source)),f)
    stats = dict(algorithm="terminal-value",parent=parent,parent_pt=digest(folder/"parent.pt"),
                 source=str(folder),visits=0,behavior_error=error,valid=len(valid),history=hashes,
                 baseline=baseline,decisions=len(keys),games=proof["games"],finished=len(ends),
                 train_games=int(.8*len(ends)),train_decisions=cut,epochs=[])
    def holdout(y):
        return float((y[cut:].tanh()-rewards[cut:]).square().mean())
    stats["original_holdout_mse"] = holdout(logits)
    params = [net.output.weight[-1],net.output.bias[-1:],net.head.weight[-1],net.head.bias[-1:]]
    origin = torch.cat(params)
    for i,penalty in enumerate(penalties,1):
        delta = fit_delta(features[:cut],logits[:cut],rewards[:cut],penalty)
        for p, value in zip(params,(origin+delta).split([p.numel() for p in params]),strict=True):
            p.copy_(value)
        expected = logits + features@delta
        torch.testing.assert_close(net(data[:128].cuda())[:,-1],expected[:128],atol=1e-4,rtol=0)
        score, top = audit(net,valid)
        if not torch.equal(top,selected) or score["ce"] != baseline["ce"]:
            raise ValueError("policy changed during value calibration")
        path = output/f"e{i}.net"
        net.write(path,data[:1].cuda())
        torch.save(dict(keys=net.ids,state=net.state_dict()),path.with_suffix(".pt"))
        score.update(epoch=i,penalty=penalty,sha256=digest(path),changed=0,holdout=holdout(expected),
                     passed=score["mse"]<=baseline["mse"] and holdout(expected)<stats["original_holdout_mse"])
        stats["epochs"].append(score)
        print(score,flush=True)
    (output/"fit.json").write_text(json.dumps(stats,indent=2),encoding="utf8")
    print("PPO holdout",stats["original_holdout_mse"])


if __name__=="__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    for key in ("folder","source","output"):
        parser.add_argument(key,type=Path)
    parser.add_argument("--penalties",type=float,nargs="+",default=[1.,.1,.01,.001])
    calibrate(**vars(parser.parse_args()))

"""Optional global context calibration. Save the untrained control for paired ablation."""
import argparse
from pathlib import Path
import json

import torch

from policy_fit import audit, digest, history_validation, restore


@torch.no_grad()
def scale_context(net, factor):
    if not 0 < factor <= 1:
        raise ValueError("invalid context factor")
    # Only the policy residual is scaled. The final row is the value head.
    net.head.weight[:-1].mul_(factor)
    net.head.bias[:-1].mul_(factor)
    for param in net.query.parameters():
        param.mul_(factor)


@torch.no_grad()
def prepare(folder, output, factor):
    torch.set_num_threads(2)
    torch.backends.cuda.matmul.allow_tf32 = False
    net = restore(folder)
    valid, hashes = history_validation(net.ids)
    baseline, top = audit(net, valid)
    scale_context(net, factor)
    score, selected = audit(net, valid)
    output.mkdir(parents=True, exist_ok=False)
    path = output/"control.net"
    net.write(path, valid[:1])
    torch.save(dict(keys=net.ids, state=net.state_dict()), path.with_suffix(".pt"))
    score.update(changed=int((selected != top).sum()), sha256=digest(path),
                 passed=all(score[k] <= baseline[k] for k in ("ce", "mse")))
    report = dict(parent=digest(folder/"parent.net"), factor=factor, baseline=baseline,
                  valid=len(valid), history=hashes, scores=dict(control=score))
    (output/"fit.json").write_text(json.dumps(report, indent=2), encoding="utf8")
    print(report)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("output", type=Path)
    parser.add_argument("--factor", type=float, default=1.)
    prepare(**vars(parser.parse_args()))

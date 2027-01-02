"""Re-evaluate exported weights on held-out games, without any optimizer steps."""
import argparse
import hashlib
import json
from pathlib import Path

import torch
from cuda_arena import digest, read
from policy_fit import restore
from unified_fit import HISTORY, audit, pool


@torch.no_grad()
def review(source, candidate, out):
    torch.set_num_threads(2)
    torch.backends.cuda.matmul.allow_tf32 = False
    baseline = restore(source)
    net = restore(candidate.parent, candidate.stem)
    if net.ids != baseline.ids:
        raise ValueError("vocabulary mismatch")
    records, blocks, hashes = {}, [], {}
    for key in HISTORY:
        data = pool(key, net.ids, validation_only=True)
        hashes[key] = hashlib.sha256(data.numpy()).hexdigest()
        blocks.append(data.cuda())
    for group, block in [*zip(HISTORY, blocks, strict=True), ("total", torch.cat(blocks))]:
        old, a = audit(baseline, block)
        new, b = audit(net, block)
        records[group] = dict(samples=len(block), incumbent=old, candidate=new,
                              changed=(a != b).sum().item())
    fit = read(candidate.parent/"fit.json")
    entry, = [e for e in fit["epochs"] if e["sha256"] == digest(candidate)]
    if hashes != fit["history"] or any(
            abs(records["total"]["candidate"][k]-entry[k]) > 1e-6 for k in ("ce","mse")):
        raise ValueError("validation set or checkpoint changed")
    report = dict(incumbent=digest(source/"parent.net"), model=digest(candidate),
                  weights=digest(candidate.with_suffix(".pt")), history=hashes, groups=records)
    with out.open("x", encoding="utf8") as f:
        json.dump(report, f, indent=2)
    print(json.dumps(records, indent=2))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("source", "candidate", "out"):
        parser.add_argument(name, type=Path)
    review(**vars(parser.parse_args()))

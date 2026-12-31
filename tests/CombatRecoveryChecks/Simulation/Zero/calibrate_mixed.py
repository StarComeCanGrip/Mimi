"""Export one mixed model from an archived training epoch before fresh arenas."""
import argparse
import json
from pathlib import Path

import numpy as np
import torch

from cuda_arena import digest, read
from iterate_unified import audit_rosters
from unified_fit import HISTORY, audit, decode, make_network, pool


@torch.no_grad()
def calibrate(source, folder, epoch, step, scale):
    if not (0 < step <= 1 and 0 < scale <= 1):
        raise ValueError("invalid update or value scale")
    if (folder / "ordinary.net").exists() or (folder / "fit.json").exists():
        raise FileExistsError(folder)
    audit_rosters(folder)
    for name in ("parent.net", "parent.pt", "builds.json", "schema.json", "roster-upgrade.json"):
        if digest(source/name) != digest(folder/name):
            raise ValueError("source mismatch: " + name)
    torch.set_num_threads(2)
    torch.backends.cuda.matmul.allow_tf32 = False
    model = make_network(folder, True)
    valid = torch.cat([pool(name, model.ids)[1] for name in HISTORY]).cuda()
    stats = read(source/"fit.json")
    if stats["parent_sha256"] != digest(folder/"parent.net") or len(valid) != stats["valid"]:
        raise ValueError("parent or calibration pool mismatch")
    checkpoint = source/f"epoch-{epoch}.pt"
    saved = torch.load(checkpoint, weights_only=True, map_location="cuda")
    if saved["keys"] != model.ids or not torch.equal(saved["state"]["features"], model.features):
        raise ValueError("epoch vocabulary or features differ")
    if stats.get("architecture") in ("ZER6","ZER7"):
        from unified_fit import upgrade_attention
        upgrade_attention(model,stats["architecture"]=="ZER7")
    stats["parent"], before = audit(model, valid)
    for name, param in model.named_parameters():
        param.lerp_(saved["state"][name], step)
    # The value is the last logit in both additive heads. Keep policy logits intact.
    for head in (model.output, model.head):
        head.weight[-1].mul_(scale)
        head.bias[-1].mul_(scale)
    score, after = audit(model, valid)
    score.update(epoch=epoch, changed=float((before != after).float().mean()))
    stats.update(training_source=str(source), epoch_sha256=digest(checkpoint),
                 parameter_step=step, value_scale=scale, ordinary=score)
    model.write(folder/"ordinary.net", valid[:1])
    keys, predict = decode((folder/"ordinary.net").read_bytes())
    if keys != model.ids:
        raise ValueError("exported vocabulary mismatch")
    sample = valid[:192].cpu().numpy()
    np.testing.assert_allclose(predict(sample[:, :model.width], sample[:, model.width:model.width+192]),
                               model(valid[:192]).cpu().numpy(), atol=1e-4, rtol=0)
    score["sha256"] = digest(folder/"ordinary.net")
    with (folder/"ordinary.pt").open("xb") as output:
        torch.save(dict(keys=model.ids, state=model.state_dict()), output)
    with (folder/"fit.json").open("x", encoding="utf8") as output:
        json.dump(stats, output, indent=2)
    print(score, flush=True)
    if any(score[key] > stats["parent"][key] for key in ("ce", "mse")):
        raise ValueError("historical calibration regressed")


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("source", type=Path)
    parser.add_argument("folder", type=Path)
    parser.add_argument("--epoch", type=int, required=True)
    parser.add_argument("--step", type=float, required=True)
    parser.add_argument("--scale", type=float, required=True)
    calibrate(**vars(parser.parse_args()))

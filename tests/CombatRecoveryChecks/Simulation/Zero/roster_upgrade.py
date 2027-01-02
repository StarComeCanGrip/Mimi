"""Expand the deployed mixed-roster checkpoint and verify its old predictions."""
import argparse
import hashlib
import json
from pathlib import Path
import tempfile

import numpy as np
import torch
from torch import nn

from expand import expand, CONTEXT_KEYS, new_context_columns
from mechanics_trial import features
from promote import decode, read
from team_train import TeamNet, pool, remap


PARENT = Path("artifacts/ZeroTrial/all-pets-04")
HISTORY = ("teamA", "teamB", "teamC", "teamD", "teamE", "teamF82")
MAX_ERROR = 1e-4


def base_columns(source_count, target_count, slots):
    """Return the target base-column offset for each source input."""
    columns = list(range(4))
    for side in range(2):
        start = 4 + side * (90 + 3 * target_count)
        columns.extend(range(start, start + 20))
        for block in range(3):
            columns.extend(start + 20 + block * target_count + slots)
        tail = start + 20 + 3 * target_count
        columns.extend(range(tail, tail + 70))
    if len(columns) != 184 + 6 * source_count:
        raise ValueError("unexpected base-feature layout")
    return columns


def load_context(path, measured):
    model = TeamNet(path, allies=True)
    model.features = measured
    model.shared = nn.Linear(measured.shape[1], 8, bias=False)
    return model


@torch.no_grad()
def expand_state(old, new, old_state):
    old_lookup = {key: i for i, key in enumerate(old.ids)}
    old_slots = np.array([new.ids.index(key) for key in old.ids])
    source_slots = [old_lookup.get(key, 0) for key in new.ids]
    old_outputs = source_slots + [len(old.ids)]
    state = dict(old_state)
    state["features"] = new.features.clone()
    state["features"][old_slots] = old.features
    state["gain"] = old.gain[source_slots].clone()
    state["identity"] = old.identity[source_slots].clone()
    # Keep the trained identity rows exact. Give new rows a descriptor-driven
    # embedding while carrying over the learned offset of the unknown token.
    columns = base_columns(len(new.ids), len(old.ids), np.array(source_slots))
    state["trunk.0.weight"] = old_state["trunk.0.weight"][:, columns].clone()
    state["trunk.0.weight"][:, new_context_columns(old.ids, new.ids)] = 0
    if old.action_head is not None:
        old_width=old.action_head[0].in_features
        added=new.action_head[0].in_features-old_width
        if added:
            w=old_state["action_head.0.weight"]
            state["action_head.0.weight"]=torch.cat([w[:,:-40],w.new_zeros((len(w),added)),w[:,-40:]],1)
    for layer in ("output", "head"):
        for param in ("weight", "bias"):
            name = f"{layer}.{param}"
            state[name] = old_state[name][old_outputs].clone()
    new.load_state_dict(state, strict=True)
    if not all(param.requires_grad for param in new.parameters()):
        raise ValueError("expanded checkpoint contains frozen parameters")
    return old_slots


def rows_for_audit(keys):
    for name in HISTORY:
        _, held = pool(name, keys)
        yield from held.split(512)


@torch.no_grad()
def audit(old, new, old_binary, new_binary, slots, device):
    _, predict_old = decode(old_binary.read_bytes())
    _, predict_new = decode(new_binary.read_bytes())
    output = np.r_[slots, len(new.ids)]
    old.to(device).eval()
    new.to(device).eval()
    report = dict(rows=0, top_changes=0, checkpoint_max_abs=0.0,
                  exported_max_abs=0.0, format_max_abs=0.0)
    for rows in rows_for_audit(old.ids):
        if len(rows) == 0:
            continue
        promoted = remap(rows.numpy(), old.ids, new.ids, True)
        before = old(rows.to(device)).cpu().numpy()
        after = new(promoted.to(device)).cpu().numpy()[:, output]
        original = predict_old(rows[:, :old.width].numpy(), rows[:, old.width:old.width + 192].numpy())
        exported = predict_new(promoted[:, :new.width].numpy(),
                               promoted[:, new.width:new.width + 192].numpy())[:, output]
        legal = rows[:, old.width + 192:-1].numpy() >= 0
        if not legal.any(axis=1).all():
            raise ValueError("historical position has no legal action")
        a = np.where(legal, before[:, :-1], -np.inf)
        b = np.where(legal, after[:, :-1], -np.inf)
        report["rows"] += len(rows)
        report["top_changes"] += int((a.argmax(1) != b.argmax(1)).sum())
        for key, difference in (
            ("checkpoint_max_abs", before - after),
            ("exported_max_abs", original - exported),
            ("format_max_abs", np.stack([before - original, after - exported])),
        ):
            if not np.isfinite(difference).all():
                raise ValueError("non-finite prediction in migration audit")
            report[key] = max(report[key], float(np.abs(difference).max()))
    if report["rows"] == 0 or report["top_changes"] or any(
        report[key] > MAX_ERROR for key in ("checkpoint_max_abs", "exported_max_abs", "format_max_abs")
    ):
        raise ValueError(f"expanded checkpoint changed historical predictions: {report}")
    return report


def migrate(folder, device, previous=PARENT):
    schema = read(folder / "schema.json")
    ids = schema["ids"]
    if ids[:2] != [-2**31, 0] or len(set(ids)) != len(ids):
        raise ValueError("invalid action vocabulary")
    if schema["Width"] != 184 + 6 * len(ids) or not schema["panels"]:
        raise ValueError("expected the panel-aware base-feature layout")
    builds = read(folder / "builds.json")
    build_keys = {key for build in builds for key in [-build["Id"], *build["Moves"]] if key != 0}
    if build_keys != {key for key in ids[2:] if key not in CONTEXT_KEYS}:
        raise ValueError("loadouts and vocabulary differ")
    for name in ("parent.pt", "parent.net", "roster-upgrade.json"):
        if (folder / name).exists():
            raise FileExistsError(folder / name)

    old_binary = previous / "ordinary.net"
    old_checkpoint = previous / "ordinary.pt"
    checkpoint = torch.load(old_checkpoint, map_location="cpu", weights_only=True)
    old = load_context(old_binary, checkpoint["state"]["features"])
    if old.ids != checkpoint["keys"] or not old.has_context:
        raise ValueError("the source binary and training checkpoint are incompatible")
    # A retired move still needs a column for historical positions. Do not
    # add its obsolete loadout back to self-play or drop a whole species.
    roster_ids = ids
    retained = sorted(k for k in set(old.ids) - set(ids) if 0 < k < 65536 or k in CONTEXT_KEYS)
    if retained:
        ids = ids + retained
        schema.update(ids=ids, Width=184 + 6*len(ids))
    if not set(old.ids) < set(ids):
        raise ValueError(f"expected a strict vocabulary expansion, missing {sorted(set(old.ids) - set(ids))}")
    old.load_state_dict(checkpoint["state"], strict=True)

    torch.set_num_threads(2)
    torch.backends.cuda.matmul.allow_tf32 = False
    if device == "cuda" and not torch.cuda.is_available():
        raise RuntimeError("CUDA is unavailable. Use a CUDA-enabled PyTorch environment.")
    with tempfile.TemporaryDirectory(prefix=".upgrade-", dir=folder) as temporary:
        draft = Path(temporary)
        (draft / "schema.json").write_text(json.dumps(schema), encoding="utf8")
        seed = draft / "seed.net"
        expand(old_binary, seed)
        measured = features(folder, roster_ids)
        if retained:
            measured = torch.cat([measured, old.features[[old.ids.index(k) for k in retained]]])
        new = load_context(seed, measured)
        slots = expand_state(old, new, checkpoint["state"])
        sample = next(rows_for_audit(old.ids))[:1]
        sample = remap(sample.numpy(), old.ids, ids, True)
        target = draft / "parent.net"
        new.write(target, sample)
        verification = audit(old, new, old_binary, target, slots, device)
        new.cpu()
        torch.save({"keys": ids, "state": new.state_dict()}, draft / "parent.pt")
        report = dict(source=str(previous), previous_tokens=len(old.ids), tokens=len(new.ids),
                      added=sorted(set(new.ids) - set(old.ids)), retained_moves=retained,
                      device=torch.cuda.get_device_name() if device == "cuda" else device,
                      trainable_parameters=sum(param.numel() for param in new.parameters() if param.requires_grad),
                      source_net_sha256=hashlib.sha256(old_binary.read_bytes()).hexdigest(),
                      parent_net_sha256=hashlib.sha256(target.read_bytes()).hexdigest(),
                      **verification)
        (draft / "roster-upgrade.json").write_text(json.dumps(report, indent=2), encoding="utf8")
        for name in ("parent.pt", "parent.net", "roster-upgrade.json"):
            (draft / name).rename(folder / name)
    print(json.dumps(report, indent=2), flush=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("--previous", type=Path, default=PARENT)
    parser.add_argument("--device", choices=("cuda", "cpu"), default="cuda")
    arguments = parser.parse_args()
    migrate(arguments.folder, arguments.device, arguments.previous)

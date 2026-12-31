"""Local-only accelerated update for a ZER2 panel network."""
import sys
import struct
from pathlib import Path

import numpy as np
import torch
from torch import nn

if not torch.cuda.is_available():
    raise RuntimeError("CUDA unavailable")
if sys.argv[1] == "check":
    print(torch.cuda.get_device_name(0))
    sys.exit(0)

torch.manual_seed(int(sys.argv[1]))
torch.backends.cuda.matmul.allow_tf32 = False
with Path("seed.net").open("rb") as f:
    version, width, actions = struct.unpack("<3i", f.read(12))
    assert version == 0x5A455232 and width == 184 + 6 * actions
    f.read(actions * 4)
    hidden, depth = struct.unpack("<ii", f.read(8))
    head = f.tell()
    layers = []
    for size in [hidden] * depth + [actions + 1]:
        layer = nn.Linear(hidden if layers else width, size)
        with torch.no_grad():
            for p in layer.parameters():
                p.copy_(torch.from_numpy(np.fromfile(f, "<f4", p.numel()).reshape(p.shape)))
        layers.append(layer)
        if size != actions + 1 or len(layers) < 2 * depth + 1:
            layers.append(nn.ReLU())
model = nn.Sequential(*layers).cuda()
optimizer = torch.optim.AdamW(model.parameters(), lr=0.00015)
data = torch.from_numpy(np.fromfile("batch.bin", "<f4").reshape(-1, width + actions + 1)).cuda()
for idx in torch.randperm(len(data), device="cuda").split(128):
    batch = data[idx]
    pred = model(batch[:, :width])
    goal = batch[:, width:-1]
    logp = pred[:, :-1].masked_fill(goal < 0, -1e9).log_softmax(-1)
    loss = -(goal.clamp_min(0) * logp).sum(1).mean() + (pred[:, -1].tanh() - batch[:, -1]).square().mean()
    optimizer.zero_grad(set_to_none=True)
    loss.backward()
    nn.utils.clip_grad_norm_(model.parameters(), 1.0, error_if_nonfinite=True)
    optimizer.step()
model.cpu().eval()
with Path("fit.net").open("wb") as output, torch.no_grad():
    output.write(Path("seed.net").read_bytes()[:head])
    for p in model.parameters():
        p.numpy().astype("<f4").tofile(output)
    x = data[0, :width].cpu()
    x.numpy().tofile(output)
    model(x).numpy().tofile(output)

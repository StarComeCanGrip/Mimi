"""Rehearse old decisions while training every layer of the single live network."""
import copy
import struct

import numpy as np
import torch


class Rehearsal:
    def __init__(self, model, parent, ids, width, validations, limit):
        with parent.open("rb") as f:
            magic, size, n = struct.unpack("<iii", f.read(12))
            old = np.fromfile(f, "<i4", n).tolist()
        if (magic not in (0x5A455231, 0x5A455232) or size != 4 + 2*(90+3*n)
                or not set(old) <= set(ids) or not 0 < limit < 1):
            raise ValueError("invalid parent vocabulary or drift bound")
        self.width, self.limit = width, limit
        self.initial = copy.deepcopy(model).eval()
        self.new = [i for i, key in enumerate(ids) if key not in old]
        self.columns = [4 + side*(90+3*len(ids)) + 20 + group*len(ids) + i
                        for side in range(2) for group in range(3) for i in self.new]
        self.cal = torch.cat([data[self.old_rows(data)] for data in validations.values()])
        if not len(self.cal):
            raise ValueError("include previous matchups in calibration")
        self.ref = self.initial(self.cal[:, :width]).detach()
        self.mask = self.cal[:, width:-1] >= 0

    def old_rows(self, data):
        return ~(data[:, self.columns].ne(0).any(1) | data[:, self.width:-1][:, self.new].ge(0).any(1))

    def penalty(self, model, data):
        prior = data[self.old_rows(data)]
        x = prior[:, :self.width]
        with torch.no_grad():
            target = self.initial(x)
        delta = model(x) - target
        legal = prior[:, self.width:-1] >= 0
        policy = (delta[:, :-1].square()*legal).sum()/legal.sum().clamp_min(1)
        return 2 * (policy + delta[:, -1].square().sum()/max(1, len(prior)))

    @torch.no_grad()
    def export(self, model):
        # Backtrack on shared changes only if old positions changed too far.
        # Keep the full update on new input/output IDs, invisible on old boards.
        candidate = copy.deepcopy(model)
        power = 1.
        for _ in range(30):
            for dst, start, trained in zip(candidate.parameters(), self.initial.parameters(), model.parameters()):
                dst.copy_(torch.lerp(start, trained, power))
            candidate[0].weight[:, self.columns] = model[0].weight[:, self.columns]
            candidate[-1].weight[self.new] = model[-1].weight[self.new]
            candidate[-1].bias[self.new] = model[-1].bias[self.new]
            out = candidate(self.cal[:, :self.width])
            drift = max((out[:, -1].tanh()-self.ref[:, -1].tanh()).abs().max().item(),
                        ((out[:, :-1]-self.ref[:, :-1]).abs()*self.mask).max().item())
            if np.isfinite(drift) and drift <= self.limit:
                break
            power *= .5
        else:
            raise ValueError("no acceptable step on old calibration data")
        return candidate, dict(calibration=len(out), sharedStep=power, drift=drift, bound=self.limit)

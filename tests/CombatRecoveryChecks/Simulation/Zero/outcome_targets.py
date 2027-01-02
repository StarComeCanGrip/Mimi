"""Training-only, action-conditioned prediction of later observations from self-play."""
import numpy as np
import torch
from torch import nn
from expand import SKILL_EFFECT_BASE, SKILL_EFFECT_COLUMNS, ENDGAME_KEY, TEAM_OUTCOMES

from expand import BATTLE_CONTEXT, TEAM_EFFECT, STATUS_CONTEXT, PROTECTION, CONTROL_CONTEXT, CONTROL_WINDOW, MARK_BASE, TALENT_BASE, SLOT_BASE, TARGET_BASE


def future_rows(rewards, ends, horizons=(1, 4)):
    """Index each player's next decisions within a game. Never cross a terminal boundary."""
    labels = np.asarray(rewards)
    out = np.full((len(labels), len(horizons)), -1, dtype=np.int64)
    start = 0
    for end in ends:
        if not start < end <= len(labels):
            raise ValueError("invalid game boundary")
        game = labels[start:end]
        # Rows have terminal results from the acting seat. Draws cannot identify seats.
        for side in (-1, 1):
            rows = np.flatnonzero(game == side) + start
            for j, h in enumerate(horizons):
                out[rows[:-h], j] = rows[h:]
        start = end
    if start != len(labels):
        raise ValueError("missing terminal boundary")
    return torch.from_numpy(out)


def observation(data, ids):
    n = len(ids)
    stride = 90+3*n
    # Current HP, shield, guard, seven stages, control, survivors, team HP and PP.
    columns = [0, 1, 6, *range(7, 14), 16, 17, 18, 19]
    dynamic = SKILL_EFFECT_BASE in ids
    targets = (range(SKILL_EFFECT_BASE, SKILL_EFFECT_BASE+SKILL_EFFECT_COLUMNS) if dynamic
               else [*range(SLOT_BASE,SLOT_BASE+6), *range(TARGET_BASE,TARGET_BASE+6),
                     *range(TARGET_BASE+14,TARGET_BASE+26)])
    if dynamic and not set(targets).issubset(ids):
        raise ValueError("partial skill effect vocabulary")
    for key in (BATTLE_CONTEXT, TEAM_EFFECT, STATUS_CONTEXT, PROTECTION, CONTROL_CONTEXT, CONTROL_WINDOW, ENDGAME_KEY,
                *range(SLOT_BASE+6,SLOT_BASE+12), *targets, *TEAM_OUTCOMES):
        if key in ids:
            columns.extend(20+ids.index(key)+j*n for j in range(3))
    marks = [20+i for i,k in enumerate(ids) if MARK_BASE < k < TALENT_BASE]
    parts = []
    for side in range(2):
        base = 4+stride*side
        parts.append(data[:,[base+i for i in columns]])
        # At most one active reading. The present bit distinguishes an unused resource.
        if marks and not dynamic:
            for plane in range(3):
                parts.append(data[:,[base+plane*n+i for i in marks]].sum(1,keepdim=True))
    return torch.cat(parts,1)


class OutcomePrediction:
    def __init__(self, model, data, ends, normalize=False, action_local=False):
        self.action_local=action_local
        if action_local and model.action_head is None:
            raise ValueError("local outcomes need the action branch")
        future = future_rows(data[:,-1], ends)
        values = observation(data, model.ids)
        self.delta = values[future.clamp_min(0)] - values[:,None]
        self.mask = future >= 0
        self.cut = ends[max(0, int(.9*len(ends))-1)]
        self.scale = None
        if normalize:
            # Fit a common transform to training transitions only. Rarely changing
            # counters would otherwise be dominated by HP and shield prediction.
            count=self.mask[:self.cut].sum(0).clamp_min(1)[:,None]
            sums=torch.zeros_like(self.delta[0])
            for chunk in range(0,self.cut,4096):
                stop=min(chunk+4096,self.cut)
                sums+=(self.delta[chunk:stop].square()*self.mask[chunk:stop,:,None]).sum(0)
            self.scale=(sums/count).sqrt().clamp_min(.05).cuda()
        with torch.random.fork_rng(devices=[]):
            local_width=model.action_head[0].out_features if action_local else 0
            self.head = nn.Sequential(nn.Linear(model.output.in_features+model.head.in_features+8+local_width,96),
                                      nn.SiLU(),nn.Linear(96, self.delta.size(1)*self.delta.size(2))).cuda()
            if normalize:
                # Start at the identity transition, then learn deviations.
                nn.init.zeros_(self.head[-1].weight)
                nn.init.zeros_(self.head[-1].bias)
                self.head.register_buffer("target_scale",self.scale)

    def loss(self, latent, actions, ix, held=False):
        actual = self.delta[ix].cuda()
        mask = self.mask[ix].cuda()
        if not held:
            mask = mask & (ix < self.cut).cuda()[:,None]
        prediction = self.head(torch.cat([latent, actions],1)).view_as(actual)
        if self.scale is not None:
            if held:
                prediction=prediction*self.scale
            else:
                actual=actual/self.scale
        return (((prediction-actual)**2).mean(-1)*mask).sum()/mask.sum().clamp_min(1)

    @torch.no_grad()
    def review(self, model, data, choices):
        ix = torch.arange(self.cut,len(data))
        error, count = 0., 0
        for part in ix.split(1024):
            _, latent = model(data[part].cuda(), return_latent=True,
                              latent_choice=choices[part].cuda() if self.action_local else None)
            n = int(self.mask[part].sum())
            error += n*self.loss(latent,model.tables()[choices[part].cuda()],part,held=True).item()
            count += n
        return dict(pairs=count,mse=error/max(1,count),
                    unchanged_mse=float(self.delta[ix][self.mask[ix]].square().mean()) if count else None)

"""Training-only targets for simultaneous actions and the reply after a decision."""
import numpy as np
import torch
from torch import nn
from torch.nn import functional as F


def targets(game):
    slots = game["responses"]
    indices = game["decisionsAt"]
    if len(indices) != len(game["choices"]) or len(slots) != len(game["steps"]):
        raise ValueError("decision metadata does not align with replay")
    result = np.full((len(indices), 2), -1, np.int64)
    for i, (step, seat) in enumerate(indices):
        if seat not in (0,1) or not 0 <= step < len(slots):
            raise ValueError("invalid seat or step")
        if slots[step][seat] < 0:
            continue
        result[i,0] = slots[step][1-seat]
        if step+1 < len(slots):
            result[i,1] = slots[step+1][1-seat]
    if np.any((result < -1) | (result > 9)):
        raise ValueError("invalid opponent slot")
    return result


def switch_metrics(logits, y, train):
    """Evaluate switch probability and destination given a switch separately."""
    switched = y >= 4
    prior = train[train >= 0]
    rate = ((prior >= 4).sum()+1)/(len(prior)+2)
    probability = logits.softmax(1)[:,4:].sum(1)
    result = dict(switch_brier=(probability-switched.float()).square().mean().item(),
                  prior_brier=(rate-switched.float()).square().mean().item())
    if switched.any():
        slots = logits[switched,4:]
        targets = y[switched]-4
        counts = (prior[prior >= 4]-4).bincount(minlength=6)
        result.update(destination_correct=int((slots.argmax(1)==targets).sum()),
                      prior_destination_correct=int((counts.argmax()==targets).sum()),
                      destination_nll=F.cross_entropy(slots,targets).item())
    return result


class Intent(nn.Module):
    def __init__(self, model, *, per_pet=False):
        super().__init__()
        self.shared = model.output.in_features + model.head.in_features
        self.per_pet = per_pet
        size = 5 if per_pet else 10
        self.now = nn.Sequential(nn.Linear(self.shared,64),nn.SiLU(),nn.Linear(64,size))
        self.next_step = nn.Sequential(nn.Linear(self.shared+8,64),nn.SiLU(),nn.Linear(64,size))
        if per_pet:
            # Shared scoring across all six opponent slots, conditional on a switch.
            self.dest = nn.Linear(18,32,bias=False)
            self.query = nn.Linear(self.shared,32)
            self.reply_query = nn.Linear(self.shared+8,32)

    def forward(self, latent, action, pets=None):
        # Exclude the choice-specific local vector from the simultaneous readout.
        x = latent[:,:self.shared]
        after = torch.cat((x,action),1)
        logits = torch.stack((self.now(x),self.next_step(after)),1)
        if not self.per_pet:
            return logits
        queries = torch.stack((self.query(x),self.reply_query(after)),1)
        scores = queries @ self.dest(pets).transpose(1,2) / 32**.5
        # A currently active pet can be a switch-in next turn.
        unavailable = (pets[:,:,16] <= 0) | (pets[:,:,17] > 0)
        scores = torch.stack((scores[:,0].masked_fill(unavailable,-1e4),scores[:,1]),1)
        return torch.cat((logits[:,:,:4], logits[:,:,4:] + scores.log_softmax(2)),2)

    def loss(self, latent, action, labels, pets=None):
        logits = self(latent,action,pets)
        return F.cross_entropy(logits.flatten(0,1),labels.flatten(),ignore_index=-1,
                               reduction="sum")/(labels>=0).sum().clamp_min(1)

    @torch.no_grad()
    def review(self,model,data,choices,labels,cut):
        scores=[]
        for ix in torch.arange(cut,len(choices)).split(1024):
            _,h,*team=model(data[ix].cuda(),return_latent=True,return_opponents=self.per_pet)
            scores.append(self(h,model.tables()[choices[ix].cuda()],*team).cpu())
        result=[]
        for logits,y,train in zip(torch.cat(scores).unbind(1),labels[cut:].T,labels[:cut].T):
            valid=y>=0
            y,logits=y[valid],logits[valid]
            if not len(y):
                result.append(None)
                continue
            prior=train[train>=0].bincount(minlength=10).float()+1
            pred=logits.argmax(1)
            result.append(dict(samples=len(y),switches=int((y>=4).sum()),
                **switch_metrics(logits,y,train),
                nll=F.cross_entropy(logits,y).item(),frequency_nll=-(prior/prior.sum()).log()[y].mean().item(),
                correct=int((pred==y).sum()),switch_correct=int(((y>=4)&(pred==y)).sum())))
        return result

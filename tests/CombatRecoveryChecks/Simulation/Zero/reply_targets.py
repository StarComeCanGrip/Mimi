"""Supervise skill attention with the other side's simultaneous search visits."""
import numpy as np
import torch


def replies(rows, width):
    # A forced pass, control or replacement may leave just one recorded side.
    # Require both perspectives of exactly the same pre-action board within a game.
    result = np.zeros((len(rows), 6, 5), dtype=np.float32)
    if len(rows) < 2:
        return result
    left, right = rows[:-1], rows[1:]
    half = (width-4)//2
    pair = ((left[:,:4] == right[:,:4]).all(1)
            & (left[:,4:4+half] == right[:,4+half:width]).all(1)
            & (left[:,4+half:width] == right[:,4:4+half]).all(1)
            & (left[:,width:width+96] == right[:,width+96:width+192]).all(1)
            & (left[:,width+96:width+192] == right[:,width:width+96]).all(1)
            & (left[:,-1] == -right[:,-1]))
    # Drop ambiguous chains instead of assigning a reply from a different turn.
    start = np.flatnonzero(pair & ~np.r_[False,pair[:-1]] & ~np.r_[pair[1:],False])
    ix = np.r_[start,start+1]
    other = np.r_[start+1,start]
    if not len(ix):
        return result
    opponent = rows[ix,width+96:width+192].reshape(-1,6,16)
    visits = rows[other,width+192:-1].clip(min=0)
    tokens = opponent[:,:,[0,8,10,12,14]].astype(np.int64)
    valid = (tokens[:,:,0:1]>0) & (tokens[:,:,1:]>0) & (opponent[:,:,9::2]!=0)
    active = opponent[:,:,2:3] == 1
    target = visits[np.arange(len(ix))[:,None,None],(tokens-1).clip(min=0)]
    target[:,:,0:1] *= (~active & valid.any(2,keepdims=True))
    target[:,:,1:] *= active & valid
    result[ix] = target
    return result


def reply_loss(weights, target):
    # One action per active skill, one action per reserve. The latter constrains
    # only the sum over a reserve, never inventing which move it would use.
    slots = weights.reshape(-1,6,4)
    probability = torch.cat((slots.sum(-1,keepdim=True),slots),-1)
    return -(target*probability.clamp_min(1e-12).log()).sum()/target.sum().clamp_min(1)

"""Train a single team network on complete pool-context games. Never installs a model."""
import argparse
import copy
import gzip
import hashlib
import json
from pathlib import Path
import struct

import numpy as np
import torch
from torch import nn
import torch.nn.functional as F
from promote import decode, read, predictions
from expand import CONTEXT_KEYS, action_columns

ROOT = Path("artifacts/ZeroTrial")
DATA = Path("content/protocol/combat/data")


def descriptors(ids):
    moves = {p["id"]: p for p in read(DATA/"spirit_skills.json")}
    pets = {p["id"]: p for p in read(DATA/"spirits.json")}
    # Shared skill descriptors supplement the trainable identity embeddings.
    # Description tags are features only. The simulator owns the actual rules.
    rows = np.zeros((len(ids), 48), np.float32)
    for key, row in zip(ids[2:], rows[2:]):
        if key in CONTEXT_KEYS:
            continue
        if key < 0:
            pet = pets[-key]
            row[0] = 1
            row[1:7] = [pet["stats"][k]/200 for k in ("hp","atk","def","ma","md","spd")]
            elements = pet["features"]
        else:
            move = moves[key]
            power = str(move["power"])
            row[7:10] = [move["speed"]/16, move["ppMax"]/30, int(power)/200 if power.isdigit() else 0]
            row[10:13] = [move["damageType"] == n for n in (1,2,3)]
            text = move.get("description","")
            row[13:23] = [tag in text for tag in ("免疫","强化","净化","回复","删除","护盾","连续","驱逐","必中","固伤")]
            elements = [move["property"]]
        for e in elements:
            if 0 < e <= 25:
                row[22+e] = 1
    return torch.from_numpy(rows)


def remap(data, source, ids, context):
    n, m = len(source), len(ids)
    slots = np.array([ids.index(k) for k in source])
    cols = list(range(4))
    for side in range(2):
        start = 4+side*(90+3*m)
        cols.extend(range(start,start+20))
        for block in range(3):
            cols.extend(start+20+block*m+slots)
        cols.extend(range(start+20+3*m,start+90+3*m))
    width = 184+6*m
    out = np.zeros((len(data),width+192+m+1),np.float32)
    out[:,width+192:-1] = -1
    out[:,cols] = data[:,:len(cols)]
    out[:,width+192+slots] = data[:,-n-1:-1]
    out[:,-1] = data[:,-1]
    if context:
        teams = out[:,width:width+192].reshape(-1,12,16)
        teams[:] = data[:,len(cols):len(cols)+192].reshape(teams.shape)
        mapping = np.r_[0,slots+1]
        for col in [0,8,10,12,14]:
            v = teams[:,:,col]
            if np.any((v<0)|(v>n)|(v!=np.floor(v))):
                raise ValueError("invalid team index")
            v[:] = mapping[v.astype(int)]
    return torch.from_numpy(out)


def pool(name, ids, *, validation_only=False):
    path = ROOT/"continuous"/name
    meta = read(path.with_suffix(".json"))
    keys = meta["vocabulary"]
    if meta["contextWidth"]!=192 or sum(g["Outcome"] is not None for g in meta["stats"])!=meta["count"]:
        raise ValueError("need complete context games")
    with gzip.open(path.with_suffix(".bin.gz")) as f:
        data = np.frombuffer(f.read(),"<f4").reshape(-1,377+7*len(keys))
    if len(data)!=sum(g["Samples"] for g in meta["stats"]) or not np.isfinite(data).all() or not (
        np.isin(data[:,-1],[-1,0,1]).all() and np.allclose(data[:,-len(keys)-1:-1].clip(min=0).sum(1),1)):
        raise ValueError("bad policy or outcome")
    # Hold out whole games, never individual turns.
    cut = sum(g["Samples"] for g in meta["stats"][:int(.9*len(meta["stats"]))])
    if validation_only:
        return remap(data[cut:],keys,ids,True)
    rows = remap(data,keys,ids,True)
    return rows[:cut],rows[cut:]


class ActionTransformer(nn.Module):
    """ZER9 uses two heads. The 32-wide successor has four policy-only heads."""
    def __init__(self, width=16):
        super().__init__()
        if width not in (16,32):
            raise ValueError("unsupported action width")
        self.width=width
        # Binary order shared with the CPU and CUDA evaluators. No slot embeddings.
        self.role=nn.Parameter(torch.randn(4,16)*.05)
        self.readout=nn.Parameter(torch.zeros(3 if width==16 else 2,width))
        self.q,self.k,self.v,self.o=[nn.Linear(n,width,bias=False) for n in (width,16,16,width)]
        self.up=nn.Linear(width,2*width,bias=False)
        self.down=nn.Linear(2*width,width,bias=False)
        self.project=nn.Identity() if width==16 else nn.Linear(16,width,bias=False)

    @staticmethod
    def norm(x):
        return x*torch.rsqrt(x.square().mean(-1,keepdim=True)+1e-5)

    def forward(self,t,z,local):
        def heads(x):
            return x.unflatten(-1,(self.width//8,8)).transpose(1,2)
        rows=t.flatten(1,2)
        valid=rows[:,:,0]!=0
        role=2*(torch.arange(12,device=z.device)//6)+rows[:,:,2].long()
        memory=(z.flatten(1,2)+self.role[role])*valid.unsqueeze(-1)
        actions=self.project(torch.cat([local,memory[:,:6]],1))
        m=self.norm(memory)
        q=heads(self.q(self.norm(actions)))
        scores=(q@heads(self.k(m)).transpose(-1,-2))*(8**-.5)
        # Empty rows have zero values, even if both teams are empty.
        weights=scores.masked_fill(~valid[:,None,None,:],torch.finfo(scores.dtype).min).softmax(-1)
        context=(weights@heads(self.v(m))).transpose(1,2).flatten(2)
        h=actions+self.o(context)
        h=self.norm(h+self.down(F.relu(self.up(self.norm(h)))))
        pets=h[:,4:]@self.readout[1:].T
        return h[:,:4]@self.readout[0],pets


class TeamNet(nn.Module):
    def __init__(self, seed, matchups=False, allies=False):
        super().__init__()
        self.ids, _ = decode(seed.read_bytes())
        with seed.open("rb") as f:
            magic,self.width,n = struct.unpack("<iii",f.read(12))
            self.attention = False
            self.skill_attention = False
            self.action_head = None
            self.hybrid = None
            self.has_context = magic >= 0x5a455233
            self.allies = allies or magic >= 0x5a455235
            self.matchups = self.allies or matchups or magic==0x5a455234
            f.seek(4*n,1)
            h, = struct.unpack("<i",f.read(4))
            depth = 1 if magic==0x5a455231 else struct.unpack("<i",f.read(4))[0]
            self.trunk = nn.ModuleList(nn.Linear(h if i else self.width,h) for i in range(depth))
            self.output = nn.Linear(h,n+1)
            self.register_buffer("features",descriptors(self.ids))
            self.identity = nn.Parameter(torch.randn(n,8)*.025)
            self.shared = nn.Linear(48,8,bias=False)
            self.gain = nn.Parameter(torch.full((n,),.25))
            self.pet = nn.Linear(61,16)
            self.mix = nn.Linear(h+(144 if self.allies else 112 if self.matchups else 64),32)
            self.head = nn.Linear(32,n+1)
            self.query = nn.Linear(32,8) if self.matchups else None
            if self.query is not None:
                nn.init.zeros_(self.query.weight)
                nn.init.zeros_(self.query.bias)
            with torch.no_grad():
                def load(param):
                    param.copy_(torch.from_numpy(np.fromfile(f,"<f4",param.numel()).reshape(param.shape)))
                for layer in [*self.trunk,self.output]:
                    for param in layer.parameters():
                        load(param)
                if self.has_context:
                    load(self.identity)
                    self.identity.sub_(self.shared(self.features))
                    load(self.gain)
                    load(self.pet.weight)
                    load(self.pet.bias)
                    if (self.matchups and magic==0x5a455233) or (self.allies and magic==0x5a455234):
                        self.mix.weight.zero_()
                        load(self.mix.weight[:,:h+(112 if magic==0x5a455234 else 64)])
                    else:
                        load(self.mix.weight)
                    load(self.mix.bias)
                    load(self.head.weight)
                    load(self.head.bias)
                    if magic>=0x5a455234:
                        load(self.query.weight)
                        load(self.query.bias)
                    if magic>=0x5a455236:
                        self.enable_attention()
                        for param in (self.attn_q.weight,self.attn_k.weight,self.attn_v.weight,self.same_side_bias):
                            load(param)
                    if magic>=0x5a455237:
                        self.enable_skill_attention()
                        for layer in (self.skill_q,self.skill_k,self.skill_v):
                            load(layer.weight)
                    if magic>=0x5a455238:
                        self.enable_action_head()
                        for param in self.action_head.parameters():
                            load(param)
                    if magic>=0x5a455239:
                        self.enable_hybrid(32 if magic==0x5a45523a else 16)
                        for param in self.hybrid.parameters():
                            load(param)
                else:
                    nn.init.zeros_(self.head.weight)
                    nn.init.zeros_(self.head.bias)

    def enable_attention(self):
        if self.attention:
            return
        if not self.allies:
            raise ValueError("attention requires the ZER5 team layers")
        device, dtype = self.pet.weight.device, self.pet.weight.dtype
        self.attn_q = nn.Linear(16,8,bias=False,device=device,dtype=dtype)
        self.attn_k = nn.Linear(16,8,bias=False,device=device,dtype=dtype)
        self.attn_v = nn.Linear(16,16,bias=False,device=device,dtype=dtype)
        nn.init.zeros_(self.attn_v.weight)
        self.same_side_bias = nn.Parameter(self.pet.weight.new_zeros(()))
        self.attention = True

    def enable_skill_attention(self):
        if self.skill_attention:
            return
        if not self.attention:
            raise ValueError("skill attention requires the ZER6 pet attention layers")
        device, dtype = self.pet.weight.device, self.pet.weight.dtype
        self.skill_q = nn.Linear(16,8,bias=False,device=device,dtype=dtype)
        self.skill_k = nn.Linear(16,8,bias=False,device=device,dtype=dtype)
        self.skill_v = nn.Linear(16,32,bias=False,device=device,dtype=dtype)
        nn.init.zeros_(self.skill_v.weight)
        self.skill_attention = True

    def enable_action_head(self):
        if self.action_head is not None:
            return
        if not self.skill_attention:
            raise ValueError("ZER8 requires a ZER7 parent")
        device=self.head.weight.device
        self.register_buffer("effect_index",torch.tensor(action_columns(self.ids),device=device),persistent=False)
        # Preserve the paired control's RNG state and its initial policy exactly.
        with torch.random.fork_rng(devices=[]):
            head=nn.Sequential(nn.Linear(40+self.effect_index.numel()//4,16),nn.ReLU(),nn.Linear(16,1,bias=False))
            nn.init.zeros_(head[-1].weight)
        self.action_head=head.to(self.head.weight)

    def enable_hybrid(self,width=16):
        if self.hybrid is not None and self.hybrid.width!=width:
            raise ValueError("cannot silently replace an existing action branch")
        if self.hybrid is None:
            self.enable_action_head()
            with torch.random.fork_rng(devices=[]):
                self.hybrid=ActionTransformer(width).to(self.head.weight)

    def action_delta(self,base,t,mixed):
        # Four rows of [measured effects, 8 skill embedding, 32 global context].
        effects=base.index_select(1,self.effect_index).reshape(-1,4,self.effect_index.numel()//4)
        tokens=(t[:,0,:,8::2]*t[:,0,:,2:3]).sum(1).long()
        emb=F.embedding(tokens,F.pad(self.tables(),(0,0,1,0)))
        features=torch.cat([effects,emb,mixed[:,None,:].expand(-1,4,-1)],2)
        hidden=self.action_head[1](self.action_head[0](features))
        delta=self.action_head[2](hidden).squeeze(-1)
        valid=(tokens>2)&(effects[:,:,0]>0)
        return (tokens-1).clamp_min(0),delta*valid,hidden*valid.unsqueeze(-1),valid

    def tables(self):
        return self.identity+self.shared(self.features)

    def forward(self,x,*,return_skill_weights=False,return_latent=False,latent_choice=None,return_opponents=False):
        if return_opponents and not return_latent:
            raise ValueError("opponent tokens are for auxiliary training only")
        if latent_choice is not None and (not return_latent or self.action_head is None):
            raise ValueError("action labels are only valid for ZER8 auxiliary training")
        if return_latent and (return_skill_weights or x.size(1)<self.width+192):
            raise ValueError("auxiliary prediction requires team inputs")
        if return_skill_weights and (not self.skill_attention or x.size(1)<self.width+192):
            raise ValueError("reply prediction requires skill attention and team inputs")
        base = x[:,:self.width]
        h = base
        for layer in self.trunk:
            h = F.relu(layer(h))
        out = self.output(h)
        if x.size(1)==self.width:
            return out
        t = x[:,self.width:self.width+192].reshape(-1,2,6,16)
        index = t[:,:,:,[0,8,10,12,14]].long()
        emb = F.embedding(index,F.pad(self.tables(),(0,0,1,0)))
        pp = t[:,:,:,9::2,None]
        codes = emb[:,:,:,1:]
        if self.allies:
            codes = codes*(pp!=0)
        skills = torch.cat([codes,pp/12,(pp>0).float()],-1)
        panels = base[:,4:].reshape(len(x),2,-1)[:,:,-60:].reshape(-1,2,6,10)
        rows = torch.cat([emb[:,:,:,0],t[:,:,:,1:8],panels[:,:,:,:6],skills.flatten(3)],-1)
        valid = t[:,:,:,0:1]!=0 if self.attention else t[:,:,:,0:1]>0
        z = F.relu(self.pet(rows))*valid
        if self.attention:
            z = z.flatten(1,2)
            valid = valid.reshape(-1,12)
            scores = (self.attn_q(z)@self.attn_k(z).transpose(-1,-2))*(8**-.5)
            side = torch.arange(12,device=z.device)//6
            scores = scores+self.same_side_bias*(side[:,None]==side)
            scores = scores.masked_fill(~valid[:,None,:],-torch.inf)
            scores = scores.masked_fill(~valid.any(1)[:,None,None],0)
            z = F.relu(z+scores.softmax(dim=-1)@self.attn_v(z))*valid[:,:,None]
            z = z.reshape(-1,2,6,16)
        active = t[:,:,:,2:3]
        summary = torch.cat([(z*active).sum(2),(z*(1-active)).sum(2)/5],-1)
        inputs = [h,summary.flatten(1)]
        if self.matchups:
            # Keep the strongest reserve response in each channel as well as the mean.
            front = summary[:,:,:16]
            reserve = (z*(1-active)).amax(2)
            inputs.extend([front[:,0]*front[:,1],reserve[:,0]*front[:,1],reserve[:,1]*front[:,0]])
            if self.allies:
                inputs.append((front*reserve).flatten(1))
        mixed = self.mix(torch.cat(inputs,1))
        if self.skill_attention:
            status = t[:,1,:,[2,1,3,4,5,7]].unsqueeze(2).expand(-1,-1,4,-1)
            features = torch.cat([skills[:,1],status],dim=-1).flatten(1,2)
            valid_skills = ((index[:,1,:,0:1]!=0) & (index[:,1,:,1:]!=0) &
                            (pp[:,1,:,:,0]!=0)).flatten(1)
            query = self.skill_q(summary[:,0,:16]).unsqueeze(1)
            scores = (query@self.skill_k(features).transpose(-1,-2)).squeeze(1)*(8**-.5)
            scores = scores.masked_fill(~valid_skills,-torch.inf)
            scores = scores.masked_fill(~valid_skills.any(1,keepdim=True),0)
            weights = scores.softmax(dim=-1)*valid_skills
            mean = (weights.unsqueeze(1)@features).squeeze(1)
            mixed = mixed+self.skill_v(mean)
        mixed = F.relu(mixed)
        strength = F.pad(self.gain.abs(),(1,0))[index].amax((1,2,3))
        correction = self.head(mixed)
        if self.matchups:
            correction = correction+F.pad(self.query(mixed)@self.tables().T,(0,1))
        result = out+strength[:,None]*correction
        if self.action_head is not None:
            keys,delta,local,usable=self.action_delta(base,t,mixed)
            if self.hybrid is not None:
                moves,pets=self.hybrid(t,z,local)
                delta=delta+moves*usable
                own=index[:,0,:,0]
                lead=active[:,0,:,0]!=0
                reserve=(own>2)&~lead
                result=result.scatter_add(1,(own-1).clamp_min(0),pets[:,:,0]*reserve)
                if pets.size(2)>1:
                    value=(pets[:,:,1]*lead*(own!=0)).sum(1,keepdim=True)
                    result=torch.cat([result[:,:-1],result[:,-1:]+value],1)
            result=result.scatter_add(1,keys,delta)
        if return_latent:
            parts = [h,mixed]
            if latent_choice is not None:
                # Labels select an auxiliary readout only after all policy scores
                # and the value have been computed. Switches get no move vector.
                selected=(local*(keys==latent_choice[:,None]).unsqueeze(-1)).sum(1)
                parts.append(selected)
            latent = torch.cat(parts,dim=1)
            if return_opponents:
                return result,latent,torch.cat((z[:,1],t[:,1,:,1:3]),2)
            return result,latent
        return (result,weights) if return_skill_weights else result

    @torch.no_grad()
    def write(self,path,sample):
        with path.open("xb") as f:
            magic = 0x5a455238 if self.action_head is not None else 0x5a455237 if self.skill_attention else 0x5a455236 if self.attention else 0x5a455235 if self.allies else 0x5a455234 if self.matchups else 0x5a455233
            if self.hybrid is not None:
                magic=0x5a455239 if self.hybrid.width==16 else 0x5a45523a
            header = [magic,self.width,len(self.ids),*self.ids,self.output.in_features,len(self.trunk)]
            attention = (self.attn_q.weight,self.attn_k.weight,self.attn_v.weight,self.same_side_bias) if self.attention else ()
            skill_attention = (self.skill_q.weight,self.skill_k.weight,self.skill_v.weight) if self.skill_attention else ()
            np.asarray(header,dtype="<i4").tofile(f)
            for t in [*self.trunk.parameters(),*self.output.parameters(),self.tables(),self.gain,
                      *self.pet.parameters(),*self.mix.parameters(),*self.head.parameters(),
                      *(self.query.parameters() if self.matchups else []),*attention,*skill_attention,
                      *(self.action_head.parameters() if self.action_head is not None else []),
                      *(self.hybrid.parameters() if self.hybrid is not None else []),
                      sample[:,:self.width+192],self(sample)]:
                t.cpu().numpy().astype("<f4").tofile(f)
        decode(path.read_bytes())


def losses(model,batch,teacher=None):
    y = model(batch)
    policy = batch[:,model.width+192:-1]
    legal = policy>=0
    logp = y[:,:-1].masked_fill(~legal,-1e6).log_softmax(1)
    value = y[:,-1].tanh()
    mse = (value-batch[:,-1]).square().mean()
    ce = -(policy.clamp_min(0)*logp).sum(1).mean()
    if teacher is None:
        return [float(mse),float(ce)]
    with torch.no_grad():
        ref = teacher(batch)
        q = ref[:,:-1].masked_fill(~legal,-1e6).softmax(1)
    return mse+ce+2*((value-ref[:,-1].tanh()).square().mean()+F.kl_div(logp,q,reduction="batchmean"))


def audit_context(parent,candidate,batches):
    """Repeat the prediction check on held-out rows that include bench PP."""
    keys,before = decode(parent)
    ids,after = decode(candidate)
    slots = np.array([ids.index(k) for k in keys])
    cols = list(range(4))
    for side in range(2):
        start = 4+side*(90+3*len(ids))
        cols.extend(range(start,start+20))
        for group in range(3):
            cols.extend(start+20+group*len(ids)+slots)
        cols.extend(range(start+20+3*len(ids),start+90+3*len(ids)))
    mapping = np.array([0]+[keys.index(k)+1 if k in keys else -1 for k in ids])
    width = 184+6*len(ids)
    changes = count = 0
    value = policy = 0.
    for name in batches:
        _,held = pool(name,ids)
        rows = held.numpy()
        team = rows[:,width:width+192].reshape(-1,12,16)
        older = team.copy()
        for col in [0,8,10,12,14]:
            older[:,:,col] = mapping[team[:,:,col].astype(int)]
        keep = (older[:,:,[0,8,10,12,14]]>=0).all((1,2))
        # A fainted lead is omitted from the live team rows but still appears in
        # the lead input block while the replacement decision is pending.
        unseen = [i for i,k in enumerate(ids) if k not in keys]
        for side in range(2):
            start = 4+side*(90+3*len(ids))
            for group in range(3):
                block = start+20+group*len(ids)
                keep &= ~(rows[:,block+np.asarray(unseen,dtype=int)]!=0).any(1)
        keep &= ~(rows[:,width+192:-1][:,unseen]>=0).any(1)
        if not keep.any():
            continue
        a = before(rows[keep][:,cols],older[keep])
        b = after(rows[keep,:width],team[keep])
        legal = rows[keep,width+192:-1][:,slots]>=0
        if not legal.any(1).all() or not (np.isfinite(a).all() and np.isfinite(b).all()):
            raise ValueError("invalid context predictions")
        x,y = a[:,:-1],b[:,slots]
        count += len(a)
        changes += int((np.where(legal,x,-np.inf).argmax(1)!=np.where(legal,y,-np.inf).argmax(1)).sum())
        value = max(value,float(abs(np.tanh(a[:,-1])-np.tanh(b[:,-1])).max()))
        policy = max(policy,float(abs(x-y)[legal].max()))
    return dict(rows=count,topChanges=changes,maxValue=value,maxLegalLogit=policy)


def train(args):
    torch.manual_seed(413)
    torch.set_num_threads(3)
    device = torch.device(args.device)
    model = TeamNet(args.seed,args.matchups).to(device)
    ref = copy.deepcopy(model).eval()
    ids = model.ids
    old = ROOT/"league38"
    replay_keys = read(old/"schema.json")["ids"]
    keys = decode(args.parent.read_bytes())[0] if args.parent else replay_keys
    if not set(replay_keys).issubset(keys) or not set(keys).issubset(ids):
        raise ValueError("parent or replay vocabulary missing from expansion")
    oldslots = [ids.index(k) for k in keys]
    novel = [i for i,k in enumerate(ids) if k not in keys]
    cols = [4+s*(90+3*len(ids))+20+b*len(ids)+i for s in range(2) for b in range(3) for i in novel]
    pools = [pool(name,ids) for name in args.datasets]
    raw = np.memmap(old/"mixTrainD.bin",mode="r",dtype="<f4").reshape(-1,185+7*len(replay_keys))
    sample = np.random.default_rng(413).permutation(len(raw))[:8192]
    data = torch.cat([*(p[0] for p in pools),remap(raw[sample],replay_keys,ids,False)]).to(device)
    valid = torch.cat([p[1] for p in pools]).to(device)
    calibration = np.memmap(old/"mixValidD.bin",mode="r",dtype="<f4").reshape(-1,185+7*len(replay_keys))
    cal = remap(calibration,replay_keys,ids,False).to(device)
    if args.parent:
        # Calibrate on old complete training positions, leaving held-out games for the gate.
        context = data[:,model.width:model.width+192].reshape(-1,12,16)
        known = torch.tensor([True]+[k in keys for k in ids],device=device)
        keep = known[context[:,:,[0,8,10,12,14]].long()].all(dim=(1,2))
        keep &= (data[:,cols]==0).all(1) & (data[:,model.width+192:-1][:,novel]<0).all(1)
        cal = torch.cat([cal,data[keep][:4096]])
    mask = cal[:,model.width+192:-1]>=0
    with torch.no_grad():
        baseline = losses(ref,valid)
        target = ref(cal)
    optimizer = torch.optim.AdamW(model.parameters(),lr=args.lr)
    report = dict(device=str(device),architecture="ZER7" if model.skill_attention else "ZER6" if model.attention else "ZER5" if model.allies else "ZER4" if model.matchups else "ZER3",datasets=args.datasets,train=len(data),validation=len(valid),
                  seed=hashlib.sha256(args.seed.read_bytes()).hexdigest(),baseline=baseline,
                  parameters=sum(p.numel() for p in model.parameters()),epochs=[])
    best = float("inf")
    for epoch in range(args.epochs):
        for ix in torch.randperm(len(data),device=device).split(512):
            optimizer.zero_grad(set_to_none=True)
            loss = losses(model,data[ix],ref)
            loss.backward()
            torch.nn.utils.clip_grad_norm_(model.parameters(),1.)
            optimizer.step()
        with torch.no_grad():
            candidate = copy.deepcopy(model)
            # Only project changes that can affect the original vocabulary. Keep the
            # shared pet/skill encoder and interaction head at their full trained step.
            for i in range(30):
                step = 2.**(-i)
                parts = ["trunk","output"]
                if ref.has_context:
                    parts.extend(["pet","mix","head","identity","shared"])
                    if ref.matchups:
                        parts.append("query")
                for part in parts:
                    if part=="identity":
                        candidate.identity.copy_(torch.lerp(ref.identity,model.identity,step))
                        candidate.identity[novel]=model.identity[novel]
                        continue
                    for dest,a,b in zip(getattr(candidate,part).parameters(),getattr(ref,part).parameters(),
                                        getattr(model,part).parameters()):
                        dest.copy_(torch.lerp(a,b,step))
                candidate.trunk[0].weight[:,cols] = model.trunk[0].weight[:,cols]
                candidate.output.weight[novel] = model.output.weight[novel]
                candidate.output.bias[novel] = model.output.bias[novel]
                start_gain = ref.gain[oldslots] if ref.has_context else torch.zeros_like(ref.gain[oldslots])
                candidate.gain[oldslots] = torch.lerp(start_gain,model.gain[oldslots],step)
                out = candidate(cal)
                drift = max((out[:,-1].tanh()-target[:,-1].tanh()).abs().max().item(),
                            ((out[:,:-1]-target[:,:-1]).abs()*mask).max().item())
                if drift<=1e-5 and torch.equal(out[:,:-1].masked_fill(~mask,-1e6).argmax(1),
                                               target[:,:-1].masked_fill(~mask,-1e6).argmax(1)):
                    break
            else:
                raise ValueError("no stable candidate")
            scores = losses(candidate,valid)
            report["epochs"].append(dict(step=step,drift=drift,scores=scores))
            print(epoch+1,report["epochs"][-1],flush=True)
            if sum(scores)<best:
                best = sum(scores)
                selected = candidate
                report["chosen"] = epoch+1
    selected.write(args.out,valid[:1])
    report["prediction"] = predictions((old/"gen2.net").read_bytes(),args.out.read_bytes(),old/"mixValidD.bin")
    if args.parent:
        report["parent"] = hashlib.sha256(args.parent.read_bytes()).hexdigest()
        report["context"] = audit_context(args.parent.read_bytes(),args.out.read_bytes(),args.datasets)
    report["hash"] = hashlib.sha256(args.out.read_bytes()).hexdigest()
    args.out.with_suffix(".train.json").write_text(json.dumps(report,indent=2),encoding="utf8")
    print(report)


if __name__=="__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("seed",type=Path)
    parser.add_argument("out",type=Path)
    parser.add_argument("datasets",nargs="+")
    parser.add_argument("--parent",type=Path,help="protect the full incumbent vocabulary during expansion")
    parser.add_argument("--device",default="cuda")
    parser.add_argument("--matchups",action="store_true",help="ZER4 pair features and shared action scoring")
    parser.add_argument("--lr",default=.0004,type=float)
    parser.add_argument("--epochs",default=4,type=int)
    train(parser.parse_args())

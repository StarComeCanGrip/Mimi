"""Paired CUDA experiment. Use observed 6v6 self-play samples, never pretrained parameters."""
from pathlib import Path
import argparse
import gzip
import json
import numpy as np
import torch
from torch import nn
from team_train import TeamNet, remap, read, descriptors
from promote import decode
from expand import BATTLE_CONTEXT

ROOT = Path("artifacts/ZeroTrial/continuous")
NEW = {2150,2811,3087,2179}


def batches():
    for name in ("teamA","teamB","teamC","teamD","teamE","teamF82"):
        meta = read(ROOT/(name+".json"))
        keys = meta["vocabulary"]
        assert meta["contextWidth"] == 192
        with gzip.open(ROOT/(name+".bin.gz")) as f:
            raw = np.frombuffer(f.read(),"<f4").reshape(-1,377+7*len(keys))
        start = 0
        for g in meta["stats"]:
            stop = start+g["Samples"]
            if g["Source"] == 21 and stop > start:
                assert g["Outcome"] is not None
                game = raw[start:stop]
                ix = 184+6*len(keys)
                first = game[0,ix:ix+192].reshape(12,16)
                builds = [tuple(keys[int(v)-1] for v in p[[0,8,10,12,14]]) for p in first if p[0]]
                assert len(builds)==12 and all(p[0]<0 and min(p[1:])>0 for p in builds)
                yield name,keys,game,builds
            start = stop
        assert start==len(raw)


def prepare(folder,report):
    data = read(report)
    builds = {(-p["Id"],*p["Moves"]):p["Talent"] for t in data["validation"] for p in t}
    for p in data["mine"]:
        p=p["Pet"]
        builds[(-p["Id"],*p["Moves"])]=p["Talent"]
    for p in read("src/Mimi/MxClient/Core/Combat/Simulation/Zero/TrainingMoves.json"):
        builds.setdefault((-p[0],*p[2:]),max(p[1],0))
    observed = set()
    for _,_,_,rows in batches():
        observed.update(rows)
    requested = observed | {(-p["Id"],*p["Moves"]) for t in data["validation"] for p in t}
    mapped = []
    for row in sorted(requested):
        talent = builds.get(row)
        if talent is None:
            talent = next((v for b,v in builds.items() if row[0]==b[0] and v>0),0)
        mapped.append(dict(Id=-row[0],Moves=list(row[1:]),Talent=talent))
    (folder/"builds.json").write_text(json.dumps(mapped))
    print("loadouts",len(mapped),"skills",len({i for t in requested for i in t[1:]}))


def split(folder,update=False):
    cache = {}
    builds = read(folder/"builds.json")
    keys = [-2**31,0]+sorted({k for b in builds for k in [-b["Id"],*b["Moves"]]})
    groups = {"old":[],"old_test":[],"new_test":[]}
    if update:
        groups["addition"]=[]
    additions={}
    taken = {}
    for name,source,game,rows in batches():
        roster = tuple(sorted(tuple(sorted(-r[0] for r in side)) for side in [rows[:6],rows[6:]]))
        unseen = any(-r[0] in NEW for r in rows)
        if unseen:
            part="new_test"
            if update and all(r[0]!=-2179 for r in rows):
                part=additions.setdefault(roster,"new_test" if len(additions)%6==0 else "addition")
        else:
            part=taken.setdefault(roster,"old_test" if len(taken)%6==0 else "old")
        # Remap only columns seen in this league, including the forced pass.
        if tuple(source) not in cache:
            keep=[i for i,k in enumerate(source) if k in keys]
            cols=list(range(4))
            for side in range(2):
                left=4+side*(90+3*len(source))
                cols.extend(range(left,left+20))
                for block in range(3):
                    cols.extend(left+20+block*len(source)+i for i in keep)
                cols.extend(range(left+20+3*len(source),left+90+3*len(source)))
            cols.extend(range(184+6*len(source),376+6*len(source)))
            cols.extend(376+6*len(source)+i for i in keep)
            cols.append(-1)
            cache[tuple(source)]=(keep,cols)
        keep,cols=cache[tuple(source)]
        small=game[:,cols].copy()
        t=small[:,184+6*len(keep):376+6*len(keep)].reshape(-1,12,16)
        lookup=np.array([0]+[keep.index(i)+1 if i in keep else -1 for i in range(len(source))])
        for col in [0,8,10,12,14]:
            t[:,:,col]=lookup[t[:,:,col].astype(int)]
            assert t[:,:,col].min()>=0
        x=remap(small,[source[i] for i in keep],keys,True)
        groups[part].append(x)
    print({k:(len(v),sum(map(len,v))) for k,v in groups.items()},flush=True)
    return keys,{k:torch.cat(v).cuda() for k,v in groups.items()}


def features(folder,keys):
    # Six controlled counterfactuals per skill. Keep first/last, HP and
    # protection channels separate. Share effects across all species.
    measured={}
    for entry in read(folder/"probes.json"):
        v=np.asarray(entry["probes"],dtype=np.float32)
        assert v.shape==(6,28) and np.isfinite(v).all()
        measured.setdefault(entry["move"],[]).append(v.flatten())
        measured.setdefault(-entry["pet"],[]).append(v.flatten())
    base=descriptors(keys)
    # Drop the short-description keyword flags. Ambiguous prose such as
    # 'non-guaranteed hit' must not imply a guaranteed hit.
    base[:,13:23]=0
    effects=np.zeros((len(keys),168),np.float32)
    for i,k in enumerate(keys[2:],2):
        if k == BATTLE_CONTEXT:
            continue
        effects[i]=np.mean(measured[k],axis=0)
    return torch.cat([base,torch.from_numpy(effects).clamp(-2,2)],1)


def initialize(path,keys):
    # Initialize a new trunk, never load a previous model for training.
    n=len(keys)
    width=184+6*n
    h=64
    trunk=nn.Sequential(nn.Linear(width,h),nn.ReLU(),nn.Linear(h,h),nn.ReLU(),
                        nn.Linear(h,h),nn.ReLU(),nn.Linear(h,n+1))
    x=torch.zeros(width)
    with path.open("xb") as f, torch.no_grad():
        np.asarray([0x5a455232,width,n,*keys,h,3],"<i4").tofile(f)
        for p in [*trunk.parameters(),x,trunk(x)]:
            p.numpy().astype("<f4").tofile(f)


def objective(net,data,flat,value_penalty=0.0):
    pred=net(data[:,:net.width] if flat else data)
    return prediction_loss(pred,data,net.width,value_penalty)


def prediction_loss(pred,data,width,value_penalty=0.0):
    target=data[:,width+192:-1]
    logits=pred[:,:-1].masked_fill(target<0,-1e6)
    ce=-(target.clamp_min(0)*logits.log_softmax(1)).sum(1)
    value=pred[:,-1].tanh()
    error=(value-data[:,-1]).square()
    if value_penalty:
        error=error+value_penalty*value.square()
    return torch.stack([ce,error],1)


def fit(folder,seed):
    torch.set_num_threads(2)
    torch.cuda.set_device(0)
    print(torch.cuda.get_device_name(),flush=True)
    torch.backends.cuda.matmul.allow_tf32=False
    keys,groups=split(folder)
    n=len(keys)
    w=184+6*n
    data=groups.pop("old")
    for batch in (data,*groups.values()):
        assert torch.isfinite(batch).all()
        assert torch.allclose(batch[:,w+192:-1].clamp_min(0).sum(1),torch.ones(len(batch),device="cuda"))
    tokens=data[:,w:w+192].reshape(-1,16)[:,[0,8,10,12,14]].unique().long().cpu().tolist()
    unseen=[i for i in range(2,n) if i+1 not in tokens]
    assert all(keys.index(-p) in unseen for p in NEW)
    print("unseen",[keys[i] for i in unseen],flush=True)
    cols=[4+s*(90+3*n)+20+b*n+i for s in range(2) for b in range(3) for i in unseen]
    torch.manual_seed(seed)
    start=folder/f"initial-{seed}.net"
    initialize(start,keys)
    table=features(folder,keys)
    for variant in ("flat","team","effects"):
        torch.manual_seed(seed)
        model=TeamNet(start,allies=True)
        model.features=table if variant=="effects" else torch.zeros_like(table)
        model.shared=nn.Linear(table.size(1),8,bias=False)
        with torch.no_grad():
            model.trunk[0].weight[:,cols]=0
            model.identity[unseen]=0
            model.output.weight[unseen]=0
            model.output.bias[unseen]=0
            model.gain.fill_(1)
        model.cuda()
        is_flat=variant=="flat"
        optim=torch.optim.AdamW(model.parameters(),lr=.001)
        rng=torch.Generator(device="cuda").manual_seed(seed)
        record=[]
        for epoch in range(8):
            model.train()
            for ix in torch.randperm(len(data),generator=rng,device="cuda").split(512):
                optim.zero_grad(set_to_none=True)
                loss=objective(model,data[ix],is_flat).mean(0).sum()
                loss.backward()
                nn.utils.clip_grad_norm_(model.parameters(),1.0,error_if_nonfinite=True)
                optim.step()
            with torch.no_grad():
                model.eval()
                record.append({k:torch.cat([objective(model,t,is_flat) for t in v.split(2048)]).mean(0).tolist()
                               for k,v in groups.items()})
        print(variant,record[-1],flush=True)
        path=folder/f"{variant}-{seed}.net"
        # All models have the same serialization. A zero gain exactly removes
        # the context branch, including the shared policy head.
        if is_flat:
            with torch.no_grad():
                model.gain.zero_()
        model.write(path,data[:1])
        _,predict=decode(path.read_bytes())
        sample=groups["new_test"][:128]
        raw=sample.cpu().numpy()
        np.testing.assert_allclose(predict(raw[:,:w],raw[:,w:w+192]),
                                   model(sample).detach().cpu().numpy(),atol=1e-4,rtol=0)
        path.with_suffix(".json").write_text(json.dumps(dict(seed=seed,variant=variant,
            train=len(data),held={k:len(v) for k,v in groups.items()},metrics=record),indent=2))
        torch.save(dict(keys=keys,state=model.state_dict()),path.with_suffix(".pt"))


def update_trial(folder,seed,variant="effects",old_only=False):
    """Compare adding new games directly to updating with replay and a prior policy."""
    import copy
    torch.set_num_threads(2)
    torch.backends.cuda.matmul.allow_tf32=False
    keys,groups=split(folder,True)
    old,extra=groups.pop("old"),groups.pop("addition")
    checkpoint=torch.load(folder/f"{variant}-{seed}.pt",map_location="cpu",weights_only=True)
    assert checkpoint["keys"]==keys
    model=TeamNet(folder/f"initial-{seed}.net",allies=True)
    model.features=features(folder,keys)
    model.shared=nn.Linear(model.features.size(1),8,bias=False)
    model.load_state_dict(checkpoint["state"])
    model.cuda().eval()
    n=model.width+192
    assert not (extra[:,model.width:n].reshape(-1,16)[:,0]==keys.index(-2179)+1).any()
    @torch.no_grad()
    def audit(net):
        result={}
        for name,batch in groups.items():
            stats=torch.cat([objective(net,t,False) for t in batch.split(2048)]).mean(0)
            def top(policy):
                return torch.cat([policy(t)[:,:-1].masked_fill(t[:,n:-1]<0,-1e6).argmax(1)
                                  for t in batch.split(2048)])
            result[name]=dict(ce=stats[0].item(),mse=stats[1].item(),
                              changed=(top(net)!=top(model)).float().mean().item())
        return result
    report=dict(before=audit(model))
    with torch.no_grad():
        teacher=torch.cat([model(t) for t in old.split(2048)])
    prefix="" if variant=="effects" else variant+"-"
    modes=["addition","replay"] if variant=="effects" else ["addition"]
    if old_only:
        # Control for extra optimizer steps without introducing any new pet games.
        rng=torch.Generator(device="cuda").manual_seed(seed+9)
        if len(old)<len(extra):
            raise ValueError("too few old positions for a matched update")
        extra=old[torch.randperm(len(old),generator=rng,device="cuda")[:len(extra)]]
        modes=["oldonly"]
        prefix+="control-"
    for name in modes:
        policy=copy.deepcopy(model).train()
        opt=torch.optim.AdamW(policy.parameters(),lr=.0003)
        rng=torch.Generator(device="cuda").manual_seed(seed+7)
        samples=torch.Generator(device="cuda").manual_seed(seed+8)
        for epoch in range(3):
            for ix in torch.randperm(len(extra),generator=rng,device="cuda").split(384):
                opt.zero_grad(set_to_none=True)
                loss=objective(policy,extra[ix],variant=="flat").mean(0).sum()
                if name=="replay":
                    j=torch.randint(len(old),(len(ix),),generator=samples,device="cuda")
                    target=teacher[j]
                    pred=policy(old[j])
                    mask=old[j,n:-1]<0
                    q=target[:,:-1].masked_fill(mask,-1e6).softmax(1)
                    logp=pred[:,:-1].masked_fill(mask,-1e6).log_softmax(1)
                    kl=nn.functional.kl_div(logp,q,reduction="batchmean")
                    drift=(pred[:,-1].tanh()-target[:,-1].tanh()).square().mean()
                    loss=loss+objective(policy,old[j],False).mean(0).sum()+3*(kl+drift)
                loss.backward()
                nn.utils.clip_grad_norm_(policy.parameters(),1.,error_if_nonfinite=True)
                opt.step()
        policy.eval()
        report[name]=audit(policy)
        policy.write(folder/f"{prefix}{name}-{seed}.net",extra[:1])
        torch.save(dict(keys=keys,state=policy.state_dict()),folder/f"{prefix}{name}-{seed}.pt")
    (folder/f"{prefix}update-{seed}.json").write_text(json.dumps(report,indent=2))
    print(report,flush=True)


def compare(folder,seed,report):
    """Summarize paired decisions and keep original 1-based game IDs for replay."""
    from hashlib import sha256
    data=read(report)
    teams=data["validation"]
    baseline=data["baselineOutcomes"]
    if (len(teams)!=128 or read(folder/"reference.arena.json")["outcomes"]!=baseline
            or data["outcomeLabels"]!=["胜","负","平","未决"]):
        raise ValueError("baseline evaluation did not reproduce")
    species=[frozenset(p["Id"] for p in team) for team in teams]
    if len(set(species))!=len(teams):
        raise ValueError("repeated enemy lineup")
    for _,_,_,pets in batches():
        if any(frozenset(-r[0] for r in team) in species for team in (pets[:6],pets[6:])):
            raise ValueError("enemy team in training pool")
    cases={"old":[i for i,t in enumerate(species) if not t&NEW],
           "new":[i for i,t in enumerate(species) if t&NEW],
           "untrained":[i for i,t in enumerate(species) if 2179 in t]}
    def results(name):
        a=read(folder/(name+".arena.json"))["outcomes"]
        if len(a)!=len(teams) or not all(x in range(4) for x in a):
            raise ValueError("incomplete series: "+name)
        return a
    def paired(a,b,idx):
        return dict(score=[sum(b[i]==v for i in idx) for v in range(4)],
                    win_to_loss=[i+1 for i in idx if a[i]==0 and b[i]==1],
                    win_to_other=[i+1 for i in idx if a[i]==0 and b[i]>=2],
                    loss_to_win=[i+1 for i in idx if a[i]==1 and b[i]==0])
    output={}
    parents={"flat-addition":"flat","team-addition":"team","addition":"effects",
             "replay":"effects","control-oldonly":"effects"}
    for label in ("reference","flat","team","effects",*parents):
        name=label if label=="reference" else f"{label}-{seed}"
        a=results(name)
        stats=dict(sha256=sha256((folder/(name+".net")).read_bytes()).hexdigest(),
                   total=[a.count(v) for v in range(4)],
                   vs_reference={k:paired(baseline,a,v) for k,v in cases.items()})
        if label in parents:
            prior=results(f"{parents[label]}-{seed}")
            stats["vs_parent"]={k:paired(prior,a,v) for k,v in cases.items()}
        output[name]=stats
        print(name,stats["total"],*[s["score"] for s in stats["vs_reference"].values()])
    (folder/f"paired-{seed}.json").write_text(json.dumps(output,indent=2))


if __name__=="__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("folder",type=Path)
    parser.add_argument("--prepare",type=Path)
    parser.add_argument("--compare",type=Path)
    parser.add_argument("--seed",type=int,default=413)
    parser.add_argument("--update",action="store_true")
    parser.add_argument("--old-only",action="store_true")
    parser.add_argument("--variant",choices=["effects","team","flat"],default="effects")
    args=parser.parse_args()
    args.folder.mkdir(parents=True,exist_ok=True)
    if args.compare:
        compare(args.folder,args.seed,args.compare)
    elif args.prepare:
        prepare(args.folder,args.prepare)
    elif args.update:
        update_trial(args.folder,args.seed,args.variant,args.old_only)
    else:
        fit(args.folder,args.seed)

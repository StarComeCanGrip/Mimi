"""One all-roster network. Learn from complete games and paired alternatives."""
import argparse
from collections import Counter
import copy
import gzip
import hashlib
import json
from pathlib import Path

import numpy as np
import torch
from torch import nn
from torch.nn import functional as F

from counter_fit import cases, delta
from cuda_arena import digest
from lineup_audit import independent_starts
from mechanics_trial import features, objective, prediction_loss
from reply_targets import replies, reply_loss
from promote import decode, read
from team_train import TeamNet, losses as distill_loss, pool, remap

HISTORY = ["teamA","teamB","teamC","teamD","teamE","teamF82"]


def outcome_policy(policy, choices, outcomes):
    """One bounded policy update using only randomized actions and game results."""
    if len(choices)!=len(policy) or any(type(k) is not int or k < -1 or k>=policy.shape[1] for k in choices):
        raise ValueError("misaligned self-play decisions")
    sampled=np.asarray(choices,dtype=np.int64)
    ix=np.flatnonzero(sampled>=0)
    selected=sampled[ix]
    if np.any(policy[ix,selected]<=0):
        raise ValueError("sampled action had no visits")
    # Choose samples proportional to visits squared. Center the observed action
    # against that distribution, not the network prior. No labels from replays.
    p=policy[ix].clip(min=0)
    behavior=p**2
    behavior/=behavior.sum(1,keepdims=True)
    direction=-behavior
    direction[np.arange(len(ix)),selected]+=1
    p*=np.exp(outcomes[ix,None]*direction)
    p/=p.sum(1,keepdims=True)
    result=policy.copy()
    result[ix]=np.where(policy[ix]<0,policy[ix],p)
    return result


def unpack(folder,ids,*,write_coverage=True,outcome_credit=False,reply_rows=None,stage_on_host=False):
    n=len(ids)
    w=184+6*n
    roster={s["id"]:s["name"] for s in read(folder/"roster.json")}
    if set(roster)!={-k for k in ids[2:] if k<0}:
        raise ValueError("roster differs from network")
    held=read(folder/"held/starts.json")
    seen={tuple(sorted(q["Id"] for q in g[side])) for g in held["starts"] for side in ("a","b")}
    if len(seen)!=2*len(held["starts"]):
        raise ValueError("duplicate validation lineup")
    path=folder/"play"
    meta=read(path/"starts.json")
    ordinary=meta.get("ordinaryOnly",False)
    if ordinary:
        proof=read(path/"cuda.json")
        evidence=proof["cuda"]
        if (meta["backend"]!="cuda" or meta["keys"]!=ids or meta["repeats"]!=0 or
                proof["backend"]!="cuda" or not proof["ordinaryOnly"] or proof["seed"]!=meta["seed"] or
                proof["visits"]!=meta["visits"] or proof["games"]!=len(meta["starts"]) or
                evidence["Rows"]<=0 or evidence["Batches"]<=0 or not 0<=evidence["ReferenceError"]<1e-4):
            raise ValueError("invalid CUDA self-play evidence")
        cf=(None,None,None)
        info=dict(starts=proof["games"],finished=proof["finished"],ordinary_only=True,selfplay_visits=proof["visits"],
                  loadout_pairs=len(meta.get("pairedWith", {})))
    else:
        cf,info=cases(path,ids,seen)
    if not meta["unified"] or (not ordinary and meta["repeats"]<16) or not held["unified"] or held["keys"]!=ids:
        raise ValueError("expected mixed training and evaluation")
    starts=Counter()
    samples=[]
    for g in meta["starts"]:
        for side in ("a","b"):
            starts[g[side][0]["Id"]]+=1
        case=read(path/("game-%04d.json"%g["i"]))
        if ordinary and (case["rows"] or case["i"]!=g["i"] or case["result"] not in (-1,0,1,None)):
            raise ValueError("invalid CUDA game")
        for r in case["rows"]:
            counts=Counter(item["b"] for item in r["pairs"])
            if not counts or set(counts.values()) not in ({16},{32}):
                raise ValueError("incomplete paired rollout")
        if case["result"] is None:
            continue
        with gzip.open(path/("turns-%04d.bin.gz"%g["i"])) as f:
            rows=np.frombuffer(f.read(),"<f4").reshape(-1,w+192+n+1)
        if len(rows)==0 or not np.isfinite(rows).all() or not np.isin(rows[:,-1],[-1,0,1]).all():
            raise ValueError("empty or invalid game")
        if not np.allclose(rows[:,w+192:-1].clip(min=0).sum(1),1) or np.any(rows[:,w+192]>=0):
            raise ValueError("invalid action distribution")
        if reply_rows is not None:
            # Keep the raw simultaneous search, before any outcome-based correction.
            reply_rows.append(replies(rows,w))
        if outcome_credit:
            if not ordinary or case.get("vsLive") is not False or "choices" not in case:
                raise ValueError("expected randomized CUDA self-play choices")
            rows=rows.copy()
            rows[:,w+192:-1]=outcome_policy(rows[:,w+192:-1],case["choices"],rows[:,-1])
            info["sampled_actions"]=info.get("sampled_actions",0)+sum(k>=0 for k in case["choices"])
        samples.append(rows)
    data=np.concatenate(samples)
    if ordinary and (len(data)!=proof["decisions"] or len(samples)!=proof["finished"]):
        raise ValueError("missing CUDA decisions")
    teams=data[:,w:w+192].reshape(-1,2,6,16)
    active=teams[:,0]
    slot=active[:,:,2]==1
    counts=Counter(-ids[int(k)-1] for k in active[:,:,0][slot])
    coverage=[dict(id=p,name=name,starts=starts[p],decisions=counts[p]) for p,name in roster.items()]
    if write_coverage:
        (folder/"coverage.json").write_text(json.dumps(coverage,ensure_ascii=False,indent=2),encoding="utf8")
    if set(counts)!=set(roster) or any(starts[p]<2 for p in roster):
        raise ValueError("missing active decisions or starts, inspect coverage.json")
    info.update(species=len(roster),decisions=len(data),min_decisions=min(counts.values()),
                min_starts=min(starts.values()),held=len(held["starts"]))
    tensor=torch.from_numpy(data)
    return (tensor if stage_on_host else tensor.cuda()),cf,info


def history(ids,*,stage_on_host=False):
    trains,tests=zip(*(pool(name,ids) for name in HISTORY))
    memory=torch.cat(trains)
    return (memory if stage_on_host else memory.cuda()),torch.cat(tests).cuda()


def make_network(folder,expanded=False):
    torch.manual_seed(8091)
    model=TeamNet(folder/"parent.net",allies=True)
    model.features=features(folder,model.ids)
    model.shared=nn.Linear(model.features.size(1),8,bias=False)
    # Exported embeddings are fused. Only the training checkpoint retains
    # the learnable map from simulator measurements to those embeddings.
    if model.has_context:
        previous=torch.load(folder/"parent.pt",map_location="cpu",weights_only=True)
        if expanded:
            # Migration keeps old probe rows to preserve the deployed function.
            # New rows must still correspond to the current simulator.
            indices=[model.ids.index(k) for k in read(folder/"roster-upgrade.json")["added"]]
            saved=previous["state"]["features"]
            if saved.shape!=model.features.shape or not torch.equal(saved[indices],model.features[indices]):
                raise ValueError("expanded feature mismatch")
            model.features=saved
        if previous["keys"]!=model.ids or not torch.equal(previous["state"]["features"],model.features):
            raise ValueError("checkpoint, roster or simulator measurements changed")
        model.load_state_dict(previous["state"],strict=True)
    return model.cuda().eval()


@torch.no_grad()
def audit(net,valid):
    chunks=[objective(net,x,False) for x in valid.split(1024)]
    ce,mse=torch.cat(chunks).mean(0).tolist()
    pred=torch.cat([net(x) for x in valid.split(1024)])
    legal=valid[:,net.width+192:-1]>=0
    return dict(ce=ce,mse=mse),pred[:,:-1].masked_fill(~legal,-torch.inf).argmax(1)


def upgrade_attention(model,skill_attention):
    model.enable_attention()
    if skill_attention:
        # Reproduce the same initial Q/K in the migration audit and actual fit.
        with torch.random.fork_rng(devices=[torch.cuda.current_device()]):
            torch.cuda.manual_seed(8091)
            model.enable_skill_attention()


def verify_preset_coverage(previous, expanded):
    # Match the same species, talent and skill-set identity as ZeroFullRoster.
    def identities(rows):
        return {(p["Id"],p["Talent"],tuple(p["Moves"])) for p in rows}
    lost = identities(previous)-identities(expanded)
    if lost:
        raise ValueError(f"attention expansion lost existing loadouts: {sorted(lost)}")


def verify_expanded_attention(folder, previous, version):
    """When growing a trained attention net, verify the entire warm start before fitting."""
    from roster_upgrade import audit as migration_audit, expand_state, load_context
    report=read(folder/"roster-upgrade.json")
    source=previous/"ordinary.net"
    parent=folder/"parent.net"
    if (int.from_bytes(source.read_bytes()[:4],"little")!=version or
            int.from_bytes(parent.read_bytes()[:4],"little")!=version or
            report["source_net_sha256"]!=digest(source) or report["parent_net_sha256"]!=digest(parent)):
        raise ValueError("attention expansion requires the audited parent and unchanged architecture")
    old_state=torch.load(previous/"ordinary.pt",map_location="cpu",weights_only=True)
    old=load_context(source,old_state["state"]["features"])
    old.load_state_dict(old_state["state"],strict=True)
    keys=read(folder/"schema.json")["ids"]
    added=sorted(set(keys)-set(old.ids))
    if (old.ids!=old_state["keys"] or not set(old.ids)<set(keys) or added!=report["added"]):
        raise ValueError("inconsistent expansion vocabulary")
    verify_preset_coverage(read(previous/"builds.json"), read(folder/"builds.json"))
    expanded=load_context(parent,features(folder,keys))
    if expanded.ids!=keys:
        raise ValueError("parent vocabulary mismatch")
    slots=expand_state(old,expanded,old_state["state"])
    actual=torch.load(folder/"parent.pt",map_location="cpu",weights_only=True)
    expected=expanded.state_dict()
    if (actual["keys"]!=keys or expected.keys()!=actual["state"].keys() or
            any(not torch.equal(t,actual["state"][name]) for name,t in expected.items())):
        raise ValueError("expanded attention checkpoint changed")
    evidence=migration_audit(old,expanded,source,parent,slots,"cuda")
    if report["top_changes"] or not report["rows"] or report["rows"]!=evidence["rows"]:
        raise ValueError("incomplete historical prediction audit")


def mix_history_policy(target, logits, fraction):
    """Blend search visits with the parent's legal-action distribution on replay only."""
    illegal=target<0
    policy=logits.masked_fill(illegal,-torch.inf).softmax(1)
    return torch.where(illegal,target,torch.lerp(target,policy,fraction))


def train(folder,previous=None,value_penalty=0.0,replay=None,distill=False,value_scale=1.0,outcome_credit=False,
          attention_forks=False,calibrate_value=False,skill_attention=False,reply_weight=0.0,ema=False,replay_forks=False,
          anchor_value=0.0,anchor_policy=0.0):
    torch.set_num_threads(2)
    torch.backends.cuda.matmul.allow_tf32=False
    ordinary=read(folder/"play/starts.json").get("ordinaryOnly",False)
    if not 0 < value_scale <= 1 or (distill and value_penalty):
        raise ValueError("invalid value scale or conflicting losses")
    if not 0 <= value_penalty <= 1 or ((value_penalty or replay or distill or value_scale!=1) and not ordinary):
        raise ValueError("expected a CUDA mixed training run and a value penalty in [0,1]")
    if calibrate_value and (not ordinary or value_scale!=1):
        raise ValueError("value calibration requires CUDA self-play and no fixed scale")
    if skill_attention and not attention_forks:
        raise ValueError("skill attention requires paired CUDA comparisons")
    if attention_forks:
        if not ordinary or not previous:
            raise ValueError("attention forks require CUDA self-play and an existing parent")
        parent_magic=int.from_bytes((folder/"parent.net").read_bytes()[:4],"little")
        if skill_attention and parent_magic not in (0x5A455236,0x5A455237):
            raise ValueError("skill attention requires a ZER6 or ZER7 parent")
        skill_attention=skill_attention or parent_magic==0x5A455237
        target=folder/"initial-attention.net"
        expanding=read(previous/"schema.json")["ids"]!=read(folder/"schema.json")["ids"]
        if expanding:
            verify_expanded_attention(folder,previous,0x5A455237 if skill_attention else 0x5A455236)
        else:
            for src,dst in [("ordinary.net","parent.net"),("ordinary.pt","parent.pt"),
                            ("schema.json","schema.json"),("probes.json","probes.json"),("builds.json","builds.json")]:
                if digest(previous/src)!=digest(folder/dst):
                    raise ValueError("same-roster upgrade input changed: "+src)
        if not expanding and not (folder/"roster-upgrade.json").exists():
            from roster_upgrade import audit as migration_audit
            source=TeamNet(folder/"parent.net",allies=True)
            saved=torch.load(folder/"parent.pt",map_location="cpu",weights_only=True)
            source.features=saved["state"]["features"]
            source.shared=nn.Linear(source.features.size(1),8,bias=False)
            source.load_state_dict(saved["state"],strict=True)
            upgraded=copy.deepcopy(source).cuda()
            upgrade_attention(upgraded,skill_attention)
            sample=pool(HISTORY[0],source.ids)[1][:1].cuda()
            upgraded.write(target,sample)
            evidence=migration_audit(source,upgraded,folder/"parent.net",target,np.arange(len(source.ids)),"cuda")
            evidence.update(added=[],source_net_sha256=digest(previous/"ordinary.net"),
                            parent_net_sha256=digest(folder/"parent.net"),initial_attention_sha256=digest(target))
            with (folder/"roster-upgrade.json").open("x",encoding="utf8") as output:
                json.dump(evidence,output,indent=2)
            del source,upgraded
        evidence=read(folder/"roster-upgrade.json")
        if not expanding and (evidence.get("initial_attention_sha256")!=digest(target) or
                int.from_bytes(target.read_bytes()[:4],"little")!=(0x5A455237 if skill_attention else 0x5A455236)):
            raise ValueError("attention migration changed or belongs to another architecture")
    if not 0<=reply_weight<=1 or (reply_weight and (not skill_attention or distill)):
        raise ValueError("reply supervision needs skill attention and a weight in [0,1] without distillation")
    if not 0<=anchor_value<=1 or (anchor_value and not reply_weight):
        raise ValueError("value anchoring requires reply supervision and a fraction in [0,1]")
    if not 0<=anchor_policy<=1 or (anchor_policy and not anchor_value):
        raise ValueError("policy anchoring requires anchored replay and a fraction in [0,1]")
    if replay_forks and not (replay and attention_forks):
        raise ValueError("extra paired outcomes require replay and attention forks")
    if ema and not attention_forks:
        raise ValueError("EMA requires paired CUDA training")
    net=make_network(folder,ordinary)
    targets=[] if reply_weight else None
    data,(x,actions,adv),stats=unpack(folder,net.ids,outcome_credit=outcome_credit,reply_rows=targets)
    if reply_weight:
        targets=torch.from_numpy(np.concatenate(targets)).cuda()
        rows=int((targets.sum((1,2))>0).sum())
        if len(targets)!=len(data) or not rows or not torch.isfinite(targets).all() or (targets.sum((1,2))>1.00001).any():
            raise ValueError("invalid paired reply supervision")
        stats.update(reply_rows=rows,reply_weight=reply_weight,reply_training_loss=[])
    if attention_forks:
        from fork_targets import read_forks, outcome_loss
        x,actions,adv,stats["forks"]=read_forks(folder,data,net.ids)
        stats["architecture"]="ZER7" if skill_attention else "ZER6"
        upgrade_attention(net,skill_attention)
        if not all(p.requires_grad for p in net.parameters()):
            raise ValueError("frozen parameters")
    if outcome_credit and not stats.get("sampled_actions"):
        raise ValueError("no exploratory decisions")
    memory,valid=history(net.ids,stage_on_host=net.has_context)
    if net.has_context:
        if ordinary:
            migration=read(folder/"roster-upgrade.json")
            if (not previous or migration["source_net_sha256"]!=digest(previous/"ordinary.net") or
                    migration["parent_net_sha256"]!=digest(folder/"parent.net") or migration["top_changes"]):
                raise ValueError("invalid parent migration")
        elif not previous or (previous/"paired.net").read_bytes()!=(folder/"parent.net").read_bytes():
            raise ValueError("missing or mismatched previous round")
        used=set()
        previous_fit=read(previous/"fit.json")
        training_source=Path(previous_fit.get("training_source",previous))
        if training_source!=previous and digest(training_source/"schema.json")!=digest(previous/"schema.json"):
            raise ValueError("previous training vocabulary changed")
        source_ids=read(training_source/"play/starts.json")["keys"]
        for group in [previous,folder]:
            for part in (["play","held","verify/held"] if ordinary else ["play","held"]):
                origin=training_source if group==previous and part=="play" else group
                meta=read(origin/part/"starts.json")
                if meta["keys"]!=(source_ids if group==previous and ordinary else net.ids):
                    raise ValueError("different action schema")
                for match in independent_starts(meta, training=part=="play"):
                    for side in ("a","b"):
                        team=tuple(sorted(p["Id"] for p in match[side]))
                        if team in used:
                            raise ValueError("duplicate train or validation team")
                        used.add(team)
        prior_rows=[]
        for source in sorted((training_source/"play").glob("turns-*.bin.gz")):
            with gzip.open(source) as stream:
                prior_rows.append(np.frombuffer(stream.read(),"<f4").reshape(-1,377+7*len(source_ids)))
        prior_data=remap(np.concatenate(prior_rows),source_ids,net.ids,True)
        if len(prior_data)!=previous_fit["decisions"] or not torch.isfinite(prior_data).all():
            raise ValueError("incomplete historical turns")
        # Allocate the replay buffer only once on 8 GB cards.
        extra_len=read(replay/"play/cuda.json")["decisions"] if replay else 0
        buffer=data.new_empty((len(memory)+len(prior_data)+extra_len,memory.size(1)))
        buffer[:len(memory)].copy_(memory)
        buffer[len(memory):len(memory)+len(prior_data)].copy_(prior_data)
        memory=buffer
        stats.update(previous_decisions=len(prior_data),distinct_teams=len(used))
        del prior_data, prior_rows
        if replay:
            if digest(replay/"parent.net")!=digest(folder/"parent.net"):
                raise ValueError("supplemental self-play used a different parent")
            for part in ("play","held","verify/held"):
                for match in independent_starts(read(replay/part/"starts.json"), training=part=="play"):
                    for side in ("a","b"):
                        team=tuple(sorted(p["Id"] for p in match[side]))
                        if team in used:
                            raise ValueError("overlapping supplemental lineup")
                        used.add(team)
            extra,_,evidence=unpack(replay,net.ids,write_coverage=False,stage_on_host=True)
            if len(extra)!=extra_len:
                raise ValueError("supplemental replay length changed")
            memory[-extra_len:].copy_(extra)
            stats.update(replay=str(replay),replay_decisions=len(extra),
                         replay_finished=evidence["finished"],distinct_teams=len(used))
            if replay_forks:
                # Match against the exact supplemental rows before concatenating.
                # Do not carry over any gradients or choices from a different teacher.
                more,keys,gaps,stats["replay_forks"]=read_forks(replay,extra,net.ids)
                x=torch.cat((x,more.to(data.device)))
                actions=torch.cat((actions,keys.to(data.device)))
                adv=torch.cat((adv,gaps.to(data.device)))
                del more,keys,gaps
            del extra
    if attention_forks:
        with torch.no_grad():
            reference=delta(net,x,actions)
            stats["paired_positions"]=len(x)
            stats["mean_abs_advantage"]=float(adv.abs().mean())
    league=ordinary or read(folder/"play/starts.json").get("league",False)
    lr=.000075 if net.has_context else .00015
    stats.update(device=torch.cuda.get_device_name(),memory=len(memory),valid=len(valid),
                 parameters=sum(p.numel() for p in net.parameters()),epochs=6,lr=lr,value_penalty=value_penalty,
                 distill_history=distill,value_scale=value_scale,
                 parent_sha256=hashlib.sha256((folder/"parent.net").read_bytes()).hexdigest())
    if anchor_value:
        # On replay examples only, interpolate the outcome label with the incumbent
        # estimate. New games always keep their actual terminal rewards.
        with torch.no_grad():
            for chunk in memory.split(1024):
                prediction=net(chunk)
                chunk[:,-1].lerp_(prediction[:,-1].tanh(),anchor_value)
                if anchor_policy:
                    target=chunk[:,net.width+192:-1]
                    target.copy_(mix_history_policy(target,prediction[:,:-1],anchor_policy))
            if anchor_policy:
                mass=memory[:,net.width+192:-1].clamp_min(0).sum(1)
                if not torch.allclose(mass,torch.ones_like(mass),atol=1.e-5):
                    raise ValueError("invalid probability mass in anchored replay")
                stats.update(anchor_policy=anchor_policy)
        stats.update(anchor_value=anchor_value, replay_per_fresh=4)
    stats["parent"],prior=audit(net,valid)
    print(stats,flush=True)
    def check(path,model):
        ids,predict=decode(path.read_bytes())
        sample=valid[:192]
        raw=sample.cpu().numpy()
        if ids!=model.ids:
            raise ValueError("vocabulary mismatch")
        np.testing.assert_allclose(predict(raw[:,:model.width],raw[:,model.width:model.width+192]),
                                   model(sample).detach().cpu().numpy(),atol=1e-4,rtol=0)
    check(folder/"parent.net",net)
    # Both candidates learn from the same winning and losing trajectories.
    # Only the extra relative-policy objective sees alternative final results.
    for variant in (["ordinary"] if ordinary else ["paired","ordinary"]):
        model=copy.deepcopy(net).train()
        best=None
        losses=[]
        scales=[]
        params=list(model.named_parameters())
        if attention_forks:
            # Retain the original higher attention LR in ordinary fits. In anchored
            # fits an already trained ZER7 projection uses the trunk rate.
            groups=[dict(params=[p for k,p in params if (k.startswith(("attn_","skill_")) or k=="same_side_bias")==new],
                         lr=lr*(5 if new and not (anchor_value and parent_magic==0x5A455237) else 1)) for new in (False,True)]
            opt=torch.optim.AdamW(groups)
        else:
            opt=torch.optim.AdamW(model.parameters(),lr=lr)
        rng=torch.Generator(device="cuda").manual_seed(9091)
        if ema:
            average=copy.deepcopy(model).eval()
            stats["ema_decay"]=.99
        for epoch in range(stats["epochs"]):
            if reply_weight:
                reply_total=data.new_zeros(())
            chunks=torch.randperm(len(data),generator=rng,device="cuda").split(192)
            compare=([None]*len(chunks) if ordinary else
                     torch.randperm(len(x),generator=rng,device="cuda").tensor_split(len(chunks)))
            for ix,review in zip(chunks,compare):
                old=torch.randint(len(memory),(stats.get("replay_per_fresh",2)*len(ix),),generator=rng,device="cuda")
                batch=torch.cat((data[ix],memory[old]))
                opt.zero_grad(set_to_none=True)
                if reply_weight:
                    predictions,weights=model(batch,return_skill_weights=True)
                    auxiliary=reply_loss(weights[:len(ix)],targets[ix])
                    reply_total+=auxiliary.detach()
                    loss=prediction_loss(predictions,batch,model.width,value_penalty).mean(0).sum()+reply_weight*auxiliary
                elif distill:
                    fresh=objective(model,batch[:len(ix)],False).mean(0).sum()
                    retained=distill_loss(model,batch[len(ix):],teacher=net)
                    loss=(fresh+2*retained)/3
                else:
                    loss=objective(model,batch,False,value_penalty=value_penalty).mean(0).sum()
                if variant=="paired" and review.numel():
                    d=delta(model,x[review],actions[review])
                    gap=adv[review]
                    loss=loss+(F.softplus(-gap.sign()*d)*gap.abs()).mean()
                if attention_forks:
                    subset=torch.randint(len(x),(32,),generator=rng,device="cuda")
                    diff=delta(model,x[subset],actions[subset])-reference[subset]
                    gap=adv[subset]
                    if stats["forks"]["uncertainty"]:
                        loss=loss+.1*outcome_loss(diff,gap)
                    else:
                        loss=loss+.1*(F.softplus(-gap.sign()*diff)*gap.abs()).mean()
                loss.backward()
                nn.utils.clip_grad_norm_(model.parameters(),1.,error_if_nonfinite=True)
                opt.step()
                if ema:
                    with torch.no_grad():
                        torch._foreach_lerp_(list(average.parameters()),list(model.parameters()),1-stats["ema_decay"])
            if reply_weight:
                stats["reply_training_loss"].append(float(reply_total/len(chunks)))
            candidate=average if ema else model
            if calibrate_value:
                # Calibration stays entirely inside the historical split. The
                # two independent arenas never participate in epoch selection.
                with torch.no_grad():
                    raw=torch.cat([candidate(v)[:,-1] for v in valid.split(1024)])
                    grid=torch.linspace(.5,1.,51,device=valid.device)
                    error=((raw[:,None]*grid).tanh()-valid[:,-1,None]).square().mean(0)
                    value_scale=grid[error.argmin()].item()
            scales.append(value_scale)
            if value_scale!=1:
                candidate=copy.deepcopy(candidate).eval()
                with torch.no_grad():
                    for head in (candidate.output,candidate.head):
                        head.weight[-1].mul_(value_scale)
                        head.bias[-1].mul_(value_scale)
            if ordinary:
                checkpoint=folder/f"epoch-{epoch+1}.pt"
                with checkpoint.open("xb") as stream:
                    torch.save(dict(keys=candidate.ids,state=candidate.state_dict()),stream)
            if league:
                # Pick on historical calibration only, before either arena.
                # Do not use the incumbent's moves or any validation wins as labels.
                with torch.no_grad():
                    measurement=torch.cat([objective(candidate,xv,False) for xv in valid.split(1024)]).mean(0)
                    losses.append(measurement.tolist())
                    criterion=float(measurement.sum())
                    if ordinary:
                        # Prefer eligible epochs. Never relax the final calibration gate.
                        ce,mse=losses[-1]
                        criterion=(ce>stats["parent"]["ce"] or mse>stats["parent"]["mse"],criterion)
                    if best is None or criterion<best[0]:
                        best=(criterion,epoch+1,copy.deepcopy(candidate.state_dict()))
        if best is not None:
            model.load_state_dict(best[2])
        model.eval()
        score,top=audit(model,valid)
        if best is not None:
            score.update(epoch=best[1],calibration=losses)
            if calibrate_value:
                stats.update(value_scale=scales[best[1]-1],calibration_scales=scales)
        score["changed"]=float((top!=prior).float().mean())
        path=folder/(variant+".net")
        model.write(path,data[:1])
        check(path,model)
        torch.save(dict(keys=net.ids,state=model.state_dict()),path.with_suffix(".pt"))
        score["sha256"]=hashlib.sha256(path.read_bytes()).hexdigest()
        stats[variant]=score
        print(variant,score,flush=True)
    (folder/"fit.json").write_text(json.dumps(stats,indent=2),encoding="utf8")


if __name__=="__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("folder",type=Path)
    parser.add_argument("--previous",type=Path)
    parser.add_argument("--replay",type=Path,help="Additional CUDA self-play from the same expanded parent")
    parser.add_argument("--value-penalty",type=float,default=0.0,help="Training-only penalty on squared value predictions")
    parser.add_argument("--distill",action="store_true",help="Match parent policy and value on replay samples alongside terminal targets")
    parser.add_argument("--value-scale",type=float,default=1.,help="Value logit multiplier during validation and export")
    parser.add_argument("--outcome-credit",action="store_true",help="Use terminal results of randomized self-play actions in the policy target")
    parser.add_argument("--attention-forks",action="store_true",help="Train attention layers with GPU paired terminal comparisons")
    parser.add_argument("--skill-attention",action="store_true",help="Add ZER7 attention over opposing skill slots")
    parser.add_argument("--calibrate-value",action="store_true",help="Calibrate each checkpoint on historical values before arena tests")
    parser.add_argument("--reply-weight",type=float,default=0.,help="Train skill attention on simultaneous opposing search distributions")
    parser.add_argument("--ema",action="store_true",help="Evaluate an exponential moving average of all learned parameters")
    parser.add_argument("--anchor-value",type=float,default=0.,help="For ZER7 retention runs, mix incumbent values into 4 replay rows per new example and use the trunk learning rate")
    parser.add_argument("--anchor-policy",type=float,default=0.,help="Also blend the parent legal policy into replay targets. Fresh self-play is unchanged.")
    parser.add_argument("--replay-forks",action="store_true",help="Reuse verified paired outcomes from the same self-play parent")
    args=parser.parse_args()
    train(**vars(args))

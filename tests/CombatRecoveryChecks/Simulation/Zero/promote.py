"""Offline regression check. Only an accepted single network can enter the release directory."""
import argparse
from collections import Counter
import hashlib
import io
import json
from pathlib import Path
import os
import struct
import tempfile

import numpy as np


def check(condition, reason):
    if not condition:
        raise ValueError(reason)


def digest(blob):
    return hashlib.sha256(blob).hexdigest().upper()


def read(path):
    return json.loads(Path(path).read_text(encoding="utf-8-sig"))


def decode(blob):
    stream = io.BytesIO(blob)
    magic, width, size = struct.unpack("<iii", stream.read(12))
    check(0x5A455231 <= magic <= 0x5A45523A and 3 <= size <= 4096 and width == 184+6*size, "bad panel model")
    ids = np.frombuffer(stream.read(size*4), "<i4").tolist()
    check(ids[:2] == [-2147483648, 0] and len(set(ids)) == size, "bad vocabulary")
    hidden, = struct.unpack("<i", stream.read(4))
    depth = 1 if magic == 0x5A455231 else struct.unpack("<i", stream.read(4))[0]
    check(1 <= hidden <= 256 and 1 <= depth <= 8, "bad shape")
    layers = []
    n = width
    for m in [hidden]*depth+[size+1]:
        w = np.frombuffer(stream.read(m*n*4), "<f4").reshape(m, n)
        b = np.frombuffer(stream.read(m*4), "<f4")
        check(np.isfinite(w).all() and np.isfinite(b).all(), "invalid weights")
        layers.append((w,b))
        n = m

    skill_attention = magic >= 0x5A455237
    attention = magic >= 0x5A455236
    allies = magic == 0x5A455235 or attention
    matchup = magic == 0x5A455234 or allies
    team = magic == 0x5A455233 or matchup
    if team:
        def take(*shape):
            a = np.frombuffer(stream.read(4*int(np.prod(shape))), "<f4").reshape(shape)
            check(np.isfinite(a).all(), "invalid team weights")
            return a
        embedding, gain = take(size,8), take(size)
        pet, bp = take(16,61), take(16)
        mix, bm = take(32,hidden+(144 if allies else 112 if matchup else 64)), take(32)
        head, bh = take(size+1,32), take(size+1)
        if matchup:
            query, bq = take(8,32),take(8)
        if attention:
            attn_q, attn_k, attn_v, same_side_bias = take(8,16),take(8,16),take(16,16),take(1)
            side = np.arange(12)//6
            same_side = side[:,None]==side
        if skill_attention:
            skill_q, skill_k, skill_v = take(8,16),take(8,16),take(32,16)
        if magic>=0x5A455238:
            from expand import action_columns
            effect_index=action_columns(ids)
            local,local_bias,score=take(16,40+len(effect_index)//4),take(16),take(16)
        if magic>=0x5A455239:
            dim=32 if magic==0x5A45523A else 16
            roles,readout=take(4,16),take(2 if dim==32 else 3,dim)
            q9,k9,v9,o9=[take(dim,d) for d in (dim,16,16,dim)]
            up,down=take(2*dim,dim),take(dim,2*dim)
            project=take(dim,16) if dim==32 else None

    def predict(x, context=None):
        original = x
        for i, (w,b) in enumerate(layers):
            if i == len(layers)-1:
                trunk = x
            x = x @ w.T + b
            if i < len(layers)-1:
                np.maximum(0, x, out=x)
        if team and context is not None:
            t = context.reshape(-1,2,6,16)
            token = t[:,:,:,[0,8,10,12,14]].astype(int)
            check(token.min()>=0 and token.max()<=size,"invalid team indices")
            a = np.pad(embedding,((1,0),(0,0)))[token]
            pp = t[:,:,:,9::2,None]
            if allies:
                a[:,:,:,1:] *= pp != 0
            skill = np.concatenate([a[:,:,:,1:], pp/12, pp>0],axis=-1)
            panel = original.reshape(-1,width)[:,4:].reshape(-1,2,(width-4)//2)[:,:,-60:].reshape(-1,2,6,10)
            rows = np.concatenate([a[:,:,:,0],t[:,:,:,1:8],panel[:,:,:,:6],skill.reshape(-1,2,6,40)],axis=-1)
            valid = t[:,:,:,0:1]!=0 if attention else t[:,:,:,0:1]>0
            z = np.maximum(0,rows@pet.T+bp)*valid
            if attention:
                z = z.reshape(-1,12,16)
                valid = valid.reshape(-1,12)
                scores = ((z@attn_q.T)@(z@attn_k.T).swapaxes(-1,-2))*(8**-.5)
                scores += same_side_bias*same_side
                scores = np.where(valid[:,None,:],scores,-np.inf)
                scores = np.where(valid.any(1)[:,None,None],scores,0)
                weights = np.exp(scores-scores.max(axis=-1,keepdims=True))
                weights /= weights.sum(axis=-1,keepdims=True)
                z = (np.maximum(0,z+weights@(z@attn_v.T))*valid[:,:,None]).reshape(-1,2,6,16)
            active = t[:,:,:,2:3]
            pooled = np.concatenate([(z*active).sum(2),(z*(1-active)).sum(2)/5],axis=-1)
            parts = [trunk.reshape(-1,hidden),pooled.reshape(-1,64)]
            if matchup:
                front = pooled[:,:,:16]
                reserve = (z*(1-active)).max(2)
                parts.extend([front[:,0]*front[:,1],reserve[:,0]*front[:,1],reserve[:,1]*front[:,0]])
                if allies:
                    parts.append((front*reserve).reshape(-1,32))
            h = np.concatenate(parts,axis=1)
            scale = np.pad(abs(gain),(1,0))[token].max((1,2,3))[:,None]
            mixed = h@mix.T+bm
            if skill_attention:
                status = t[:,1][:,:,[2,1,3,4,5,7]]
                status = np.broadcast_to(status[:,:,None,:],(*status.shape[:2],4,6))
                features = np.concatenate([skill[:,1],status],axis=-1).reshape(-1,24,16)
                valid_skills = ((token[:,1,:,0:1]!=0) & (token[:,1,:,1:]!=0) &
                                (pp[:,1,:,:,0]!=0)).reshape(-1,24)
                skill_query = (pooled[:,0,:16]@skill_q.T)[:,None,:]
                scores = (skill_query@(features@skill_k.T).swapaxes(-1,-2))[:,0,:]*(8**-.5)
                scores = np.where(valid_skills,scores,-np.inf)
                scores = np.where(valid_skills.any(1,keepdims=True),scores,0)
                weights = np.exp(scores-scores.max(axis=-1,keepdims=True))
                weights /= weights.sum(axis=-1,keepdims=True)
                mean = ((weights*valid_skills)[:,None,:]@features)[:,0,:]
                mixed += mean@skill_v.T
            mixed = np.maximum(0,mixed)
            correction = mixed@head.T+bh
            if matchup:
                correction[:,:-1] += (mixed@query.T+bq)@embedding.T
            x = x + (scale*correction).reshape(x.shape)
            if magic>=0x5A455238:
                effects=original.reshape(-1,width)[:,effect_index].reshape(-1,4,len(effect_index)//4)
                tokens=(t[:,0,:,8::2]*t[:,0,:,2:3]).sum(1).astype(int)
                codes=np.pad(embedding,((1,0),(0,0)))[tokens]
                data=np.concatenate([effects,codes,np.repeat(mixed[:,None,:],4,axis=1)],2)
                hidden_move=np.maximum(0,data@local.T+local_bias)
                delta=hidden_move@score
                usable=(tokens>2)&(effects[:,:,0]>0)
                if magic>=0x5A455239:
                    def norm(a):
                        return a/np.sqrt(np.mean(a*a,axis=-1,keepdims=True)+1e-5)
                    def heads(a):
                        return a.reshape(*a.shape[:2],dim//8,8).swapaxes(1,2)
                    role=side*2+t.reshape(-1,12,16)[:,:,2].astype(int)
                    memory=(z.reshape(-1,12,16)+roles[role])*valid[:,:,None]
                    actions=np.concatenate([hidden_move*usable[:,:,None],memory[:,:6]],1)
                    if project is not None:
                        actions=actions@project.T
                    m=norm(memory)
                    logits=(heads(norm(actions)@q9.T)@heads(m@k9.T).swapaxes(-1,-2))*(8**-.5)
                    logits=np.where(valid[:,None,None,:],logits,np.finfo(logits.dtype).min)
                    w=np.exp(logits-logits.max(-1,keepdims=True))
                    context=(w/w.sum(-1,keepdims=True)@heads(m@v9.T)).swapaxes(1,2).reshape(-1,10,dim)
                    h=actions+context@o9.T
                    h=norm(h+np.maximum(0,norm(h)@up.T)@down.T)
                    delta+=h[:,:4]@readout[0]
                    own=token[:,0,:,0]
                    lead=t[:,0,:,2]!=0
                    b,p=np.where((own>2)&~lead)
                    y=x.reshape(-1,size+1)
                    np.add.at(y,(b,own[b,p]-1),h[b,4+p]@readout[1])
                    if dim==16:
                        y[:,-1]+=((h[:,4:]@readout[2])*lead*(own!=0)).sum(1)
                batch,slot=np.where(usable)
                np.add.at(x.reshape(-1,size+1),(batch,tokens[batch,slot]-1),delta[batch,slot])
        return x

    x = np.frombuffer(stream.read(width*4), "<f4")
    context = take(192) if team else None
    expected = np.frombuffer(stream.read(n*4), "<f4")
    check(len(expected)==n and not stream.read() and np.max(abs(predict(x,context)-expected)) < .0001, "invalid vector")
    return ids, predict


def predictions(old, new, samples):
    keys, before = decode(old)
    ids, after = decode(new)
    check(set(keys) <= set(ids), "dropped vocabulary")
    slots = np.array([ids.index(key) for key in keys])
    n, m = len(keys), len(ids)
    cols = list(range(4))
    for side in range(2):
        offset = 4 + side*(90+3*m)
        cols.extend(range(offset, offset+20))
        for group in range(3):
            cols.extend(offset+20+group*m+slots)
        cols.extend(range(offset+20+3*m, offset+90+3*m))
    check(read(samples.parent/"schema.json")["ids"] == keys, "incompatible samples")
    data = np.memmap(samples, dtype="<f4", mode="r").reshape(-1, len(cols)+n+1)
    check(len(data)>0, "empty old data")
    changes, value, policy = 0, 0., 0.
    for i in range(0, len(data), 1024):
        rows = data[i:i+1024]
        legal = rows[:, len(cols):-1] >= 0
        check(legal.any(1).all(), "no legal labels")
        x = rows[:, :len(cols)]
        expanded = np.zeros((len(x), 184+6*m), dtype=np.float32)
        expanded[:, cols] = x
        a, b = before(x), after(expanded)
        value = max(value, float(abs(np.tanh(a[:, -1])-np.tanh(b[:, -1])).max()))
        u, v = a[:, :-1], b[:, slots]
        check(np.isfinite(a).all() and np.isfinite(b).all(), "non-finite prediction")
        policy = max(policy, float(abs(u-v)[legal].max()))
        changes += int((np.where(legal,u,-np.inf).argmax(1) != np.where(legal,v,-np.inf).argmax(1)).sum())
    return dict(rows=len(data), topChanges=changes, maxValue=value, maxLegalLogit=policy)


def series(folder, tag, candidate, opponent):
    meta = read(folder/(tag+".meta.json"))
    check(meta["split"] in ("challenge","transfer"), "not a final test")
    check(meta["candidateHash"] == candidate and meta["opponentHash"] == opponent, "wrong checkpoint")
    games = read(folder/(tag+".json"))
    stats = games["stats"]
    teams = read(folder/(tag+".builds.json"))
    check(len(stats)==len(teams)==2*meta["openings"]*meta.get("times",1)>0, "incomplete test")
    check(games["visits"] == meta["nodes"] and games["milliseconds"] == 0, "budget mismatch")
    outcomes, starts = [], []
    for i in range(0,len(stats),2):
        left,right = stats[i:i+2]
        info = tuple(left[k] for k in ("Source","Step","Seed"))
        check(info==tuple(right[k] for k in ("Source","Step","Seed")), "unpaired starts")
        check((left["NetworkSide"],right["NetworkSide"]) == (1,-1) and teams[i]==teams[i+1], "unpaired builds")
        check(left["Seed"] == int(meta["roll"])+i//2, "seed mismatch")
        a,b = divmod(-left["Step"],10)
        check(1 <= a <= 6 and 1 <= b <= 6 and (b-a)%6 == 2, "validation/test overlap")
        starts.append(info)
        for game in (left,right):
            check(game["Outcome"] in (-1,0,1,None), "bad game result")
            outcomes.append(None if game["Outcome"] is None else game["NetworkSide"]*game["Outcome"])
    check(len(set(x[:2] for x in starts))==meta["openings"], "missing start")
    return outcomes, (meta["sources"],meta["nodes"],starts,teams)


def summary(values):
    c = Counter(values)
    return dict(wins=c[1], losses=c[-1], draws=c[0], undecided=c[None],
                swept=sum(a==b==-1 for a,b in zip(values[::2], values[1::2])))


def verdict(metrics, base, old, new, head=None):
    check(len(base) == len(old) and len(old)>0 and len(new)>0, "missing games")
    lost = [i for i,(a,b) in enumerate(zip(base,old)) if a==1 and b!=1]
    old_stats, new_stats = summary(old), summary(new)
    reasons = []
    if metrics["maxValue"] > .0001 or metrics["maxLegalLogit"] > .0001 or metrics["topChanges"]:
        reasons.append("旧局面评分偏移或网络首选变化")
    for key in ("teams","incumbent"):
        if key not in metrics:
            continue
        full = metrics[key]
        if not full["rows"] or full["topChanges"] or full["maxValue"] > .0001 or full["maxLegalLogit"] > .0001:
            reasons.append("现用模型的完整阵容预测变化" if key=="incumbent" else "完整旧阵容预测未通过复核")
    if lost:
        reasons.append("旧胜局丢失")
    if old_stats["losses"] > base.count(-1) or old_stats["undecided"] > base.count(None):
        reasons.append("旧局负场或未决增加")
    if new_stats["wins"] <= new_stats["losses"] + new_stats["undecided"]:
        reasons.append("新对局未取得明确净胜")
    if new_stats["swept"]:
        reasons.append("新对局仍有换边双败")
    extra = {}
    if head is not None:
        check(len(head)==len(new), "incomplete head-to-head")
        direct = summary(head)
        extra["head"] = direct
        if direct["wins"] < direct["losses"] + direct["undecided"]:
            reasons.append("直接对现用模型未能保平（未决按最坏情况计）")
        if direct["swept"]:
            reasons.append("直接对现用模型出现换边双败")
    return dict(passed=not reasons, reasons=reasons, prediction=metrics, old=old_stats, new=new_stats, lost=lost,**extra)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("parent", type=Path)
    parser.add_argument("candidate", type=Path)
    parser.add_argument("samples", type=Path)
    parser.add_argument("reference")
    parser.add_argument("old")
    parser.add_argument("new")
    parser.add_argument("--stage", type=Path, help="write an accepted model into a staging directory")
    parser.add_argument("--context", nargs="+", help="pool-context batch names for ZER3")
    parser.add_argument("--incumbent",type=Path,help="compare the currently deployed network as well")
    parser.add_argument("--head",help="direct paired series against the incumbent on the challenge starts")
    args = parser.parse_args()
    folder = args.candidate.parent
    parent, candidate = args.parent.read_bytes(), args.candidate.read_bytes()
    a,b = digest(parent), digest(candidate)
    base, starts = series(folder,args.reference,a,a)
    old, replay = series(folder,args.old,b,a)
    check(starts==replay,"control and challenger used different rosters or seeds")
    new, cases = series(folder,args.new,b,a)
    check(not set(cases[0]).intersection(starts[0]), "overlap in old and new cases")
    check(cases[1] == starts[1], "different search budgets")
    check(not set(x[2] for x in cases[2]).intersection(x[2] for x in starts[2]), "shared random seeds")
    if folder.name == "ladder10":
        check(len(old)==204 and len(new)==120 and cases[1]==96, "incomplete benchmark")
        check(cases[0]==read(folder/"schema.json")["sources"], "wrong ladder sources")
        check(len(set(starts[0])) == 18 and {s[0] for s in starts[2]} == set(range(18))-{1},
              "wrong old sources")
        check({s[0] for s in cases[2]} == set(range(10)), "missing ladder source")
    metrics = predictions(parent,candidate,args.samples)
    head = None
    if 0x5A455233 <= struct.unpack("<i",candidate[:4])[0] <= 0x5A455237:
        check(args.context,"team models require context batches")
        from team_train import audit_context
        metrics["teams"] = audit_context(parent,candidate,args.context)
        check(args.incumbent and args.head,"team models require the incumbent checkpoint and paired series")
        incumbent=args.incumbent.read_bytes()
        metrics["incumbent"] = audit_context(incumbent,candidate,args.context)
        metrics["incumbent"]["hash"] = digest(incumbent)
        head, paired = series(folder,args.head,b,digest(incumbent))
        check(paired==cases,"incumbent and challenge series used different starts or budgets")
    elif args.incumbent or args.head:
        raise ValueError("incumbent context check requires a team model")
    result = verdict(metrics,base,old,new,head)
    result.update(parent=a,candidate=b,control=summary(base),visits=cases[1])
    message = json.dumps(result,ensure_ascii=False,indent=2)
    print(message)
    args.candidate.with_suffix(".gate.json").write_text(message,encoding="utf8")
    if not result["passed"]:
        raise SystemExit(2)
    if args.stage:
        args.stage.mkdir(parents=True,exist_ok=True)
        target = args.stage/"通用版.net"
        check(not target.exists() or digest(target.read_bytes()) == a, "published model changed")
        with tempfile.NamedTemporaryFile(dir=args.stage,delete=False) as temp:
            temp.write(candidate)
        os.replace(temp.name,target)


if __name__ == "__main__":
    main()

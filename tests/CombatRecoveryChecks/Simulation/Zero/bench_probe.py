"""Paired bench-resource probe on held-out self-play states. No search or training."""
import argparse
import json
from pathlib import Path
import numpy as np
from mechanics_trial import split
from promote import decode


def probe(folder,seed):
    ids,groups=split(folder,True)
    w=184+6*len(ids)
    x=groups["old_test"].cpu().numpy()
    teams=x[:,w:w+192].reshape(-1,12,16)
    target=ids.index(-3174)+1
    guard,attack=ids.index(3276)+1,ids.index(3279)+1
    i,j=np.where((teams[:,:6,0]==target)&(teams[:,:6,2]==0))
    moves=teams[i,j,8::2]
    valid=(moves==guard).any(1)&(moves==attack).any(1)
    i,j=i[valid],j[valid]
    moves=moves[valid]
    a=9+2*(moves==guard).argmax(1)
    b=9+2*(moves==attack).argmax(1)
    g,h=teams[i,j,a],teams[i,j,b]
    actual=((g==0)&(h>0)&(h<=6))|((h==0)&(g>0)&(g<=6))
    print("eligible",len(i),"natural exchanges",int(actual.sum()))
    results={}
    for label,keep in (("actual",actual),("one_point",np.ones(len(i),bool))):
        if not keep.any():
            continue
        idx=i[keep]
        row=np.arange(len(idx))
        left=x[idx,:w].copy()
        amount=g[keep]+h[keep] if label=="actual" else np.ones(len(idx))
        left[:,23]+=(amount-g[keep]-h[keep])/150
        contexts=[]
        for has_guard in (True,False):
            t=teams[idx].copy()
            t[row,j[keep],a[keep]]=amount if has_guard else 0
            t[row,j[keep],b[keep]]=0 if has_guard else amount
            contexts.append(t.reshape(len(row),192))
        result={"positions":len(row)}
        for variant in ("reference",f"team-addition-{seed}",f"addition-{seed}"):
            keys,predict=decode((folder/(variant+".net")).read_bytes())
            # ZER2 stores the active skills and total PP, no bench context.
            target_x=np.zeros((len(idx),184+6*len(keys)),np.float32)
            target_x[:,:4]=left[:,:4]
            mapping=np.array([keys.index(k) if k in keys else 0 for k in ids])
            for side in (0,1):
                p=4+side*(90+3*len(ids))
                q=4+side*(90+3*len(keys))
                target_x[:,q:q+20]=left[:,p:p+20]
                for block in range(3):
                    for k,m in enumerate(mapping):
                        target_x[:,q+20+block*len(keys)+m]+=left[:,p+20+block*len(ids)+k]
                target_x[:,q+20+3*len(keys):q+90+3*len(keys)]=left[:,p+20+3*len(ids):p+90+3*len(ids)]
            if variant!="reference":
                assert ids==keys and np.array_equal(target_x,left)
            z,y=[predict(target_x,context) for context in contexts]
            diff=np.tanh(z[:,-1])-np.tanh(y[:,-1])
            legal=x[idx,w+192:-1]>=0
            assert np.all((mapping!=0)|~legal.any(0)|(np.arange(len(ids))==0))
            top=lambda f:np.where(legal,f[:,mapping],-np.inf).argmax(1)
            result[variant]=dict(changed=int((np.max(abs(z-y),axis=1)>1e-6).sum()),
                                 top_changed=int((top(z)!=top(y)).sum()),
                                 higher_with_guard=int((diff>1e-6).sum()),
                                 mean_abs_value_delta=float(np.abs(diff).mean()))
        results[label]=result
    print(results)
    (folder/f"bench-{seed}.json").write_text(json.dumps(results,indent=2))


if __name__=="__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("folder",type=Path)
    parser.add_argument("--seed",type=int,default=413)
    args=parser.parse_args()
    probe(args.folder,args.seed)

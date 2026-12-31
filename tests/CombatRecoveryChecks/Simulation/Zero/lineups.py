"""Pre-screen legal six-pet rosters using the fitted value head, then pass diverse leads to ZeroTrial."""
import itertools
import json
import os
from pathlib import Path
import numpy as np
import torch

root = Path("artifacts/ZeroTrial/league30plus")
imports = root.parent / "imports"
historical = Path(os.environ["LOCALAPPDATA"]) / "Mimi/BattleExperience"
species = {s["id"]: s for s in json.loads(Path("content/protocol/combat/data/spirits.json").read_text(encoding="utf-8-sig"))}
sources = ["20261229-021538083","20261229-030305465","20261229-033103130",
           "20261229-040538142","20261229-043832366","20261229-053230762","20261229-100253411",
           "20261229-043129008","20261230-010405307","20261230-024515474",
           "20261230-125839532","20261230-123144725","20261230-010653596"]

def read(prefix):
    path = imports / (prefix + ".json")
    if not path.exists():
        path, = historical.glob(prefix + "-*.json")
    return json.loads(path.read_text(encoding="utf-8-sig"))["Steps"][0]["Before"]

boards = [read(s) for s in sources]
types = (8,10,16)
banned = {i for i,p in species.items() if p["name"] in {"黑小虎","帝斯佩尔","迪斯佩尔","凯路斯"}}
assert {3261,3406,2661} <= banned
if any(p["Species"] in banned for s in boards for side in ["Mine","Rival"] for p in s[side]):
    raise ValueError("本周禁赛宠物不能参与推演，请替换对应战报。")
own = {p["Species"] for s in boards for p in s["Mine"]}
pool = {}
for side in ["Rival","Mine"]:
    for i in sorted(range(len(boards)), key=lambda i:sources[i]):
        for p in boards[i][side]:
            # Prefer complete measurements, then the most recent setup.
            key = (side=="Mine",p.get("Guardian") is not None,p.get("Panel") is not None,sources[i])
            if p["Species"] not in pool or pool[p["Species"]][0]<key:
                pool[p["Species"]] = key,p
pets = [pool[k][1] for k in sorted(pool)]
with (root/"gen2.net").open("rb") as f:
    def take(n,kind="<f4"): return np.fromfile(f,dtype=kind,count=n)
    magic,width,n = take(3,"<i4")
    ids = list(take(n,"<i4"))
    h = int(take(1,"<i4")[0])
    weight = take(h*width).reshape(h,width)
    bias = take(h)
    v = take(h*(n+1)).reshape(n+1,h)[-1]
    c = take(n+1)[-1]
assert magic==0x5A455231 and width==4+2*(20+3*n)
def pieces(p):
    lead,member=np.zeros((2,20+3*n),np.float32)
    idx=ids.index(-p["Species"])
    lead[0]=p["Hp"]/800
    lead[20+idx]=1
    member[17]=1/6
    member[18]=p["Hp"]/4800
    member[20+n+idx]=p["Hp"]/800
    for j in range(1,5):
        move=p["Slot"+str(j)]
        pp=move["Pp"]
        member[19]+=pp/150
        lead[20+2*n+ids.index(move["Id"])]=(pp+1)/12
    return lead,member
def field(p):return [int(t==species[p["Species"]]["features"][0]) for t in types]
def opponent(team):
    return pieces(next(p for p in team if p["Active"]))[0]+sum(pieces(p)[1] for p in team)
# No original lead from the final validation set is used in screening.
opponents=[opponent(boards[i]["Rival"]) for i in [0,2,3,4,5,7,8,11,12]]
types_matrix=np.array([field(p) for p in pets])
assert (types_matrix.sum(1)>0).all()
teams=np.array(list(itertools.combinations(range(len(pets)),6)),dtype=np.int32)
teams=teams[(types_matrix[teams].sum(1)<=3).all(1)]
mine=np.array([p["Species"] in own for p in pets])[teams].all(1)
device="cuda" if torch.cuda.is_available() else "cpu"
def tensor(x):return torch.as_tensor(x,device=device)
lead,bench=tensor(np.array([pieces(p) for p in pets])).unbind(1)
left,right=tensor(weight[:,4:].T.copy()).chunk(2)
other=tensor(np.array(opponents))
# First layer is linear before ReLU. Precompute exactly the parts shared across lineups.
la,lb,ba,bb=lead@left,lead@right,bench@left,bench@right
oa,ob=other@right+tensor(bias),other@left+tensor(bias)
scores=[]
for group in tensor(teams).long().split(4096):
    a=ba[group].sum(1,keepdim=True)+la[group]
    b=bb[group].sum(1,keepdim=True)+lb[group]
    def value(x,o):
        return ((x.unsqueeze(2)+o).relu()@tensor(v)+float(c)).tanh()
    scores.append((.5+.25*(value(a,oa)-value(b,ob))).mean(-1).cpu().numpy())
scores=np.vstack(scores)
choices=set()
def choose(team,lead_index):
    choices.add((int(lead_index),*sorted(int(j) for j in team if j!=lead_index)))
rng=np.random.default_rng(20261230)
for local in (False,True):
    for i in range(len(pets)):
        rows,cols=np.where((teams==i)&(mine[:,None] if local else True))
        if not len(rows):continue
        best=np.argsort(scores[rows,cols])[-2:]
        for r in [*best,rng.integers(len(rows))]:choose(teams[rows[r]],i)
for i in [0,10,11]:
    side=boards[i]["Mine"]
    ix=[next(k for k,p in enumerate(pets) if p["Species"]==q["Species"]) for q in side]
    if (types_matrix[ix].sum(0)<=3).all():
        for j in ix:choose(ix,j)
spec=dict(pool=pets,owned=sorted(own),teams=sorted(choices),legal=len(teams),local=int(mine.sum()))
(root/"primary").mkdir(exist_ok=True)
(root/"primary"/"candidates.json").write_text(json.dumps(spec,ensure_ascii=False),encoding="utf8")
print(device,len(teams),mine.sum(),len(choices))

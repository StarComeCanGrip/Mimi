"""Resume mixed training, save every candidate, and check two unseen paired series."""
import argparse
from collections import Counter
from hashlib import sha256
import json
from pathlib import Path
import shutil
import subprocess
import sys
from cuda_arena import arena, validate
from lineup_audit import independent_starts

ROOT=Path("artifacts/ZeroTrial")
LIVE=Path("src/Mimi/bin/Debug/net8.0-windows/模型")
BASE="41c157161002a29089d4239f503a15045d152b75c7abd6a96295bebabed3aa6d"


def digest(path):
    return sha256(path.read_bytes()).hexdigest()


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def simulate(*args):
    subprocess.run(["dotnet","artifacts/TeamRunnerLearn/CombatRecoveryChecks.dll",
                    "artifacts/TeamLabEffects2","--simulate","--zero",*args],check=True)


def checked_copy(source,dest):
    if not dest.exists():
        shutil.copyfile(source,dest)
    if digest(source)!=digest(dest):
        raise ValueError("checkpoint changed: "+str(dest))


def evaluate(path,name,confirm=False):
    folder=path/"verify" if confirm else path
    if confirm:
        for item in (name+".net","live3072.net"):
            checked_copy(path/item,folder/item)
    target=folder/(name+"-vs-live3072.json")
    d=(validate if target.exists() else arena)(folder,name,"live3072",64)
    if (d["challengerHash"].lower()!=digest(path/(name+".net")) or
        d["defenderHash"].lower()!=BASE or d["defenderPets"]!=78 or d["visits"]!=64):
        raise ValueError("wrong model or budget")
    s=d["scores"]
    if len(s)!=2*len(read(folder/"held/starts.json")["starts"]) or d["totals"]!=[s.count(k) for k in range(4)]:
        raise ValueError("wrong arena size")
    c=Counter(zip(s[::2],s[1::2]))
    result=dict(totals=d["totals"],double_win=c[0,0],double_loss=c[1,1],split=c[0,1]+c[1,0])
    print(folder,name,result,flush=True)
    return result


def leads(stats):
    w,l,_,_=stats["totals"]
    return w>l and stats["double_win"]>stats["double_loss"]


def audit_rosters(path):
    historical=set()
    for f in (ROOT/"continuous").glob("team*.json"):
        for pool in read(f)["pools"]:
            historical.update(tuple(sorted(roster)) for roster in pool["teams"])
    seen=set()
    folders={p.resolve() for p in ROOT.glob("all-pets-*") if p.is_dir() and p.name.split("-")[-1].isdigit()}
    path=path.resolve()
    for older in sorted(folders | {path}):
        for key in ["held","play","verify/held"]:
            source=older/key/"starts.json"
            if older==path and key=="play" and not source.exists() and (path/"fit.json").exists():
                origin=read(path/"fit.json").get("training_source")
                if origin:
                    source=Path(origin)/key/"starts.json"
            if not source.exists():
                continue
            for game in independent_starts(read(source),training=key=="play"):
                for side in ("a","b"):
                    team=tuple(sorted(q["Id"] for q in game[side]))
                    if team in seen or (older==path and key!="play" and team in historical):
                        raise ValueError("overlapping team")
                    seen.add(team)


def run(index):
    if index<3:
        raise ValueError("needs both earlier rounds")
    while True:
        prev=ROOT/f"all-pets-{index-1:02d}"
        folder=ROOT/f"all-pets-{index:02d}"
        folder.mkdir(exist_ok=True)
        selection=(LIVE/"当前模型.txt").read_text(encoding="utf-8-sig").strip()
        incumbent=LIVE/(selection+".net")
        if digest(incumbent)!=BASE:
            raise ValueError("incumbent changed, do not mix opponents")
        checked_copy(incumbent,folder/"live3072.net")
        for filename in ["roster.json","schema.json","builds.json","probes.json","rejected.json"]:
            checked_copy(prev/filename,folder/filename)
        for ext in [".net",".pt"]:
            checked_copy(prev/("paired"+ext),folder/("parent"+ext))
        if not (folder/"play/starts.json").exists():
            simulate("all-cycle",folder,str(index))
        audit_rosters(folder)
        if not (folder/"fit.json").exists():
            subprocess.run([sys.executable,"-X","utf8",Path(__file__).with_name("unified_fit.py"),
                            folder,"--previous",prev],check=True)
        stats=read(folder/"fit.json")
        if stats["parent_sha256"]!=digest(folder/"parent.net"):
            raise ValueError("wrong parent")
        decision=dict(generation=index,baseline=BASE,tests={},confirmed=None)
        for name in ["paired","ordinary"]:
            if digest(folder/(name+".net"))!=stats[name]["sha256"]:
                raise ValueError("wrong candidate")
            initial=evaluate(folder,name)
            record=decision["tests"][name]=dict(screen=initial)
            if leads(initial):
                # The confirmation set is opened only once per generation.
                second=evaluate(folder,name,True)
                record["confirm"]=second
                if leads(second):
                    decision["confirmed"]=name
                break
        (folder/"verdict.json").write_text(json.dumps(decision,indent=2))
        if decision["confirmed"]:
            print("confirmed",folder,decision["confirmed"],flush=True)
            return
        index+=1


if __name__=="__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("generation",type=int)
    run(parser.parse_args().generation)

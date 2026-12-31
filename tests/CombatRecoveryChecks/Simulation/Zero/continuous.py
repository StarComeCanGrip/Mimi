"""Continuous 6v6 self-play on Windows. Run from the repository root."""
import argparse
from concurrent.futures import ThreadPoolExecutor
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
import time
import traceback

HERE = Path(__file__).resolve().parent
REPO = HERE.parents[3]
ROOT = Path("artifacts/ZeroTrial")
WORK = ROOT / "continuous"
LAB = ROOT / "ladder10"
OLD = ROOT / "league38"
STATE = WORK / "state.json"
PAUSE = WORK / "pause"
CLI = ["dotnet", REPO/"artifacts/PoolRunner/CombatRecoveryChecks.dll", REPO/"artifacts/PoolLab", "--simulate", "--zero"]
PY = [sys.executable, "-X", "utf8", "-u"]
MILESTONE = 10000
SEED_BASE = 1010000


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def write(path, obj):
    temp = path.with_suffix(".tmp")
    temp.write_text(json.dumps(obj, ensure_ascii=False, indent=2), encoding="utf8")
    os.replace(temp, path)


def run(args, log, accepted=(0,)):
    with (WORK / log).open("wb") as output:
        code = subprocess.run(args, stdout=output, stderr=subprocess.STDOUT,
                              creationflags=subprocess.CREATE_NO_WINDOW).returncode
    if code not in accepted:
        raise RuntimeError(f"exit {code}, see {WORK/log}")
    return code


def batch(i):
    return f"batch{i%8:06d}"


def batch_size(total, target):
    size = min(256, MILESTONE - total % MILESTONE)
    return min(size, max(0,target-total)) if target else size


def generate(paths, i, total, model, target):
    name = batch(i)
    size = batch_size(total,target)
    if size <= 0:
        raise ValueError("target already reached")
    seed = (SEED_BASE + i*10000) % 2147480000
    stats = WORK / (name+".json")
    if stats.exists():
        try:
            cached = read(stats)
        except json.JSONDecodeError:
            cached = {}
        if cached.get("offset") == total and (WORK / (name+".bin.gz")).exists():
            if (cached["seed"], cached["visits"]) != (seed,96):
                raise ValueError("incompatible cached batch")
            if cached["count"] == size:
                return
    run([*CLI, "pool", name, str(size), "96", str(seed), str(total),
         LAB / (model+".net"), *paths], "games.log")
    result = read(stats)
    if (result["offset"],result["count"],result["visits"]) != (total,size,96):
        raise ValueError("wrong batch")


def train(i, model):
    name = "roll"+str(i%2)
    inputs = [batch(j) for j in range(max(0,i-1), i+1)]
    run([*PY, HERE/"train.py", "--ladder10", "--pool", "--require-cuda",
         "--initialize", model, "--anchor", "seed", "--hidden", "64", "--mentor", OLD/"gen2.net",
         "--playoff", "1", "--depth", "3", "--validation", "validC", "--lr", "0.0002",
         name, *inputs], "cuda.log")
    report = read(LAB/(name+".json"))
    if report["device"] != "cuda" or report["datasets"] != inputs:
        raise ValueError("wrong training backend or data")
    return name+"_1", report


def check_model(model, paths):
    run([*CLI, "league38", "transfer", model, "pool_test", "1", "96", "910000"], "old.log")
    run([*CLI, "ladder10", "challenge", "pool_ladder", "60", "96", "936000", model,
         *[p for p in paths if p.endswith(".jsonl")]], "new.log")
    code = run([*PY, HERE/"promote.py", OLD/"gen2.net", LAB/(model+".net"), OLD/"mixValidD.bin",
                "league_pool_reference", "league_pool_test", "pool_ladder"], "gate.log", (0,2))
    result = read(LAB/(model+".gate.json"))
    if result["passed"] != (code == 0):
        raise RuntimeError("inconsistent gate")
    if result["passed"]:
        # Only an offline candidate. No auto-install or change to the selected model.
        pending = WORK / "accepted.tmp"
        shutil.copyfile(LAB/(model+".net"), pending)
        os.replace(pending, WORK/"accepted.net")
        write(WORK/"accepted.json",result)
    return result


def account(state, meta):
    pools = {p["mode"]:p for p in meta["pools"]}
    seen = set(state.get("pairs",[]))
    for game in meta["stats"]:
        if game["Outcome"] is None:
            continue
        mode = game["Source"]
        teams = pools[mode]["teams"]
        key, pos = divmod(game["Step"],100)
        a,b = divmod(key,len(teams))
        x,y = sorted((teams[a][pos//10],teams[b][pos%10]))
        seen.add(f"{mode}/{x}/{y}")
    state["pairs"] = sorted(seen)
    state["coverage"] = {str(k): [sum(s.startswith(f"{k}/") for s in seen), v["pairs"]] for k,v in pools.items()}
    state["trained"] += meta["count"]
    state["attempts"] += len(meta["stats"])
    state["samples"] += sum(x["Samples"] for x in meta["stats"])
    state["batches"] += 1


def archive_evaluation(state):
    model = state["model"]
    if state.get("tested") != state["trained"]:
        raise ValueError("missing final evaluation")
    net = LAB / (model+".net")
    digest = hashlib.sha256(net.read_bytes()).hexdigest().upper()
    if digest != state["gate"]["candidate"]:
        raise ValueError("evaluation and final network differ")
    dest = WORK / str(state["trained"])
    if (dest/"candidate.net").exists() and hashlib.sha256((dest/"candidate.net").read_bytes()).hexdigest().upper() != digest:
        dest = WORK / f"{state['trained']}-{digest}"
    dest.mkdir(exist_ok=True)
    files = [(net, "candidate.net"), (WORK/(model+".pt"), "resume.pt")]
    for tag in ("league_pool_test","pool_ladder","league_pool_reference"):
        for suffix in (".json",".builds.json",".meta.json"):
            path = LAB / (tag+suffix)
            files.append((path,path.name))
    for source, name in files:
        tmp = dest/(name+".tmp")
        shutil.copyfile(source,tmp)
        os.replace(tmp,dest/name)
    state["archive"] = dest.name
    write(dest/"result.json", {k:v for k,v in state.items() if k!="pairs"})


def loop(target=None):
    global SEED_BASE
    os.environ["OPENBLAS_NUM_THREADS"] = "3"
    paths = read(WORK/"replays.json")
    for p in paths:
        if not Path(p).is_file():
            raise FileNotFoundError(p)
    h = hashlib.sha256()
    for file in [LAB/"schema.json", LAB/"seed.net", OLD/"gen2.net", WORK/"replays.json", *map(Path,paths)]:
        h.update(file.read_bytes())
    state = read(STATE) if STATE.exists() else dict(trained=0, attempts=0, samples=0, batches=0,
                                                  model="seed", inputs=h.hexdigest())
    if h.hexdigest() != state["inputs"]:
        raise RuntimeError("training inputs changed, check schema and create a new working directory")
    if (WORK/"seed.json").exists():
        SEED_BASE = int(read(WORK/"seed.json")["base"])
    if state.setdefault("seedBase",SEED_BASE) != SEED_BASE:
        raise RuntimeError("self-play seed changed during training")
    if target is not None:
        if target < 0 or (target and target < state["trained"]):
            raise ValueError("target must be zero or at least the current game count")
        state["target"] = target
        write(STATE,state)
    target = state.get("target",0)
    if target and state["trained"] == target and state.get("tested") != target:
        state["pending"] = True

    if target and os.name == "nt":
        # Keep this worker awake during a finite run. Windows clears the request
        # when this thread exits. Display sleep and manual suspend are unaffected.
        import ctypes
        state["keepAwake"] = bool(ctypes.windll.kernel32.SetThreadExecutionState(0x80000001))
    else:
        state.pop("keepAwake",None)

    def status(phase):
        write(WORK/"status.json", dict(phase=phase, pid=os.getpid(), updated=time.strftime("%Y-%m-%d %H:%M:%S"),
                                      **{k:v for k,v in state.items() if k!="pairs"}))

    PAUSE.unlink(missing_ok=True)
    status("准备")
    if not (LAB/"league_pool_reference.meta.json").exists():
        run([*CLI, "league38", "transfer", "gen2", "pool_reference", "1", "96", "910000"], "control.log")
    with ThreadPoolExecutor(max_workers=1) as workers:
        while not PAUSE.exists():
            if shutil.disk_usage(WORK).free < 5*1024**3:
                status("剩余空间不足 5 GiB，已暂停")
                return
            if state.get("pending"):
                status("换边复测")
                state["gate"] = check_model(state["model"], paths)
                state["tested"] = state["trained"]
                state["pending"] = False
                archive_evaluation(state)
                write(STATE,state)
                write(WORK/"last-test.json", dict(trained=state["trained"], **state["gate"]))
                if state["trained"]%MILESTONE == 0:
                    write(WORK/"milestone.json",{k:v for k,v in state.items() if k!="pairs"})
                continue
            i, total, model = state["batches"], state["trained"], state["model"]
            if target and total == target:
                if not state.get("archive"):
                    archive_evaluation(state)
                status("已完成目标及换边复测")
                return
            status("自对弈")
            generate(paths,i,total,model,target)
            data = read(WORK/(batch(i)+".json"))
            # The next batch uses the most recent committed weights at launch.
            # Updating the other model slot cannot race with self-play.
            next_total = total+data["count"]
            prefetch = batch_size(next_total,target)>0 and not PAUSE.exists()
            status("CUDA 训练与下一批自对弈" if prefetch else "CUDA 训练")
            future = workers.submit(generate,paths,i+1,next_total,model,target) if prefetch else None
            new_model, report = train(i,model)
            account(state,data)
            state.update(model=new_model, gpu=report["gpu"], peakMiB=report["peakMiB"],
                         stability=report["history"][-1]["stability"],
                         pending=state["trained"]==target or state["trained"]%MILESTONE == 0 or state["batches"]%8 == 4)
            write(STATE,state)
            if future:
                status("等待自对弈完成")
                future.result()
    status("已暂停")


def main():
    import msvcrt
    parser = argparse.ArgumentParser()
    parser.add_argument("action",choices=["start","pause","status"])
    parser.add_argument("--target",type=int,help="cumulative finished games, 0 for continuous, omitted resumes saved target")
    args = parser.parse_args()
    action = args.action
    WORK.mkdir(parents=True,exist_ok=True)
    if action == "pause":
        PAUSE.touch()
        print("已请求在当前批次后暂停")
        return
    with (WORK/"worker.lock").open("a+b") as lock:
        try:
            msvcrt.locking(lock.fileno(),msvcrt.LK_NBLCK,1)
            active = False
        except OSError:
            active = True
        if action == "status":
            print("运行中" if active else "已停止", "请求暂停" if PAUSE.exists() else "")
            if (WORK/"status.json").exists():
                print((WORK/"status.json").read_text(encoding="utf8"))
            return
        if active:
            raise SystemExit("已在运行")
        try:
            loop(args.target)
        except Exception:
            (WORK/"failure.log").write_text(traceback.format_exc(),encoding="utf8")
            write(WORK/"status.json",dict(phase="异常停止，查看 failure.log", pid=os.getpid(),
                                        trained=read(STATE)["trained"] if STATE.exists() else 0))
            raise


if __name__ == "__main__":
    main()

"""Run consecutive CUDA self-play updates. No deployment or live game access."""
import argparse
import json
from pathlib import Path
import shutil
import subprocess
import sys

from policy_gate import ancestry, check, digest, evidence, independent, league, read


def save(path, value):
    with path.open("x", encoding="utf8") as out:
        json.dump(value, out, indent=2)


def run(args):
    control, current = args.control, args.incumbent
    baseline = read(control/"fit.json")
    if (digest(current) != baseline["parent"] or
            digest(control/"control.net") != baseline["scores"]["control"]["sha256"]):
        raise ValueError("control is not derived from this incumbent")
    if args.rounds < 1 or args.games < 1 or args.pairs < 2:
        raise ValueError("invalid run size")
    origin = control/"control.net"
    parent = args.resume_from or origin
    if parent != origin:
        ancestry(parent.parent,digest(parent),baseline)
    args.output.mkdir(parents=True,exist_ok=False)
    save(args.output/"settings.json", {k:str(v) for k,v in vars(args).items()})
    for i in range(args.rounds):
        root = args.output/f"round-{i+1:03d}"
        root.mkdir()
        sample, trial = root/"sample", root/"fit"
        seed = args.seed+2*i
        with (root/"run.log").open("x", encoding="utf8") as log:
            def execute(*command):
                subprocess.run(command, check=True, stdout=log, stderr=subprocess.STDOUT)

            def simulate(*options):
                execute(args.runner, args.client, "--simulate", "--zero", *map(str,options))

            def setup(folder):
                folder.mkdir()
                shutil.copyfile(parent,folder/"parent.net")
                shutil.copyfile(current.parent/"builds.json",folder/"builds.json")

            setup(sample)
            shutil.copyfile(parent.with_suffix(".pt"),sample/"parent.pt")
            if parent != origin:
                save(sample/"previous.json",dict(trial=str(parent.parent)))
            print(f"Round {i+1} seed {seed} from {digest(parent)}",flush=True)
            simulate("policy-play",sample,seed,args.games,args.temperature)
            execute(sys.executable,"-X","utf8",Path(__file__).with_name("policy_fit.py"),
                    sample,trial,"--epochs","1","--batch-size","2048","--trace",str(args.trace),
                    "--lr",str(args.lr),"--seed",str(seed),"--max-kl",str(args.max_kl),
                    "--kl-weight",str(args.kl_weight),"--value-weight",str(args.value_weight))
            fit = read(trial/"fit.json")
            metrics = fit["epochs"][0]
            candidate = trial/"e1.net"
            historical = all(metrics[k] <= baseline["baseline"][k] for k in ("ce","mse"))
            report = dict(candidate=digest(candidate), historical=historical, metrics=metrics, approved=False)

            def match(folder, starts, opponent, visits=0):
                if not folder.exists():
                    folder.mkdir()
                    (folder/"held").mkdir()
                    shutil.copyfile(starts/"starts.json",folder/"held/starts.json")
                    shutil.copyfile(candidate,folder/"e1.net")
                    shutil.copyfile(opponent,folder/"incumbent.net")
                simulate("policy-arena" if not visits else "all-arena",folder,"e1","incumbent")
                return evidence(folder,"e1",digest(candidate),digest(opponent),visits)

            # The same regression suite is used for screening only. New lineups are
            # generated AFTER the checkpoint has been selected, with a separate seed.
            arena = trial/"screen"
            groups = read(args.suite/"groups.json")
            report["zero"] = league(match(arena,args.suite,current),groups)
            save(arena/"held/groups.json",groups)
            advance = historical and report["zero"]["passed"]
            if advance:
                fresh = root/"fresh"
                setup(fresh)
                simulate("policy-starts",fresh,seed+1,args.pairs)
                for name, opponent in (("inc",current),("control",origin)):
                    report[name] = independent(match(trial/("fresh-"+name),fresh/"held",opponent))
                if report["inc"]["passed"] and report["control"]["passed"]:
                    match(arena,args.suite,current,64)
                    report = check(trial,"e1",arena,"fresh",control,current)
            save(root/"result.json",report)
            print(root,report["approved"],metrics,flush=True)
            if report["approved"]:
                save(args.output/"accepted.json",report)
                return
            # Keep all trials, but do not compound a measured regression.
            if advance:
                parent = candidate
            else:
                print("Retaining previous training point",flush=True)
    print("No promotion. All checkpoints retained.",flush=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("output","runner","client","control","incumbent","suite"):
        parser.add_argument(key,type=Path)
    parser.add_argument("--rounds",type=int,default=3)
    parser.add_argument("--games",type=int,default=1120)
    parser.add_argument("--pairs",type=int,default=4096)
    parser.add_argument("--temperature",type=float,default=.2)
    parser.add_argument("--trace",type=float,default=1.)
    parser.add_argument("--lr",type=float,default=5e-6)
    parser.add_argument("--max-kl",type=float,default=0.)
    parser.add_argument("--kl-weight",type=float,default=0.)
    parser.add_argument("--value-weight",type=float,default=.25)
    parser.add_argument("--seed",type=int,required=True)
    parser.add_argument("--resume-from",type=Path,help="continue from a previous fit/e1.net")
    run(parser.parse_args())

"""CUDA head-to-head tests against a fixed, previously generated set of starts."""
import argparse
from functools import lru_cache
import hashlib
import json
from pathlib import Path
import shutil
import subprocess

LAB = Path("artifacts/CudaArenaLab")
RUNNER = Path("artifacts/CudaArenaRunner")
PROJECT = Path("tests/CombatRecoveryChecks")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().lower()


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


@lru_cache(maxsize=1)
def build():
    # Never replace the executable or active model in the player's Debug directory.
    subprocess.run(["dotnet", "build", "src/Mimi/Mimi.csproj", "-c", "Debug",
                    "--no-restore", "-o", LAB, "-v:q"], check=True)
    subprocess.run(["dotnet", "build", PROJECT/"CombatRecoveryChecks.csproj", "-c", "Release",
                    "--no-restore", f"-p:MimiBuildDir={LAB.resolve()}", "-o", RUNNER, "-v:q"], check=True)
    if digest(RUNNER/"Simulation/ZeroBatchSearch.cu") != digest(PROJECT/"Simulation/ZeroBatchSearch.cu"):
        raise RuntimeError("kernel changed during build")
    return RUNNER/"CombatRecoveryChecks.dll"


def validate(folder, a, b, visits):
    suffix = "" if visits == 64 else f"-v{visits}"
    data = read(folder/f"{a}-vs-{b}{suffix}.json")
    cuda = data.get("cuda")
    if (data.get("backend") != "cuda" or not cuda or cuda["Rows"] <= 0 or
            cuda["Batches"] <= 0 or not 0 <= cuda["ReferenceError"] < 1e-4):
        raise ValueError("missing or invalid CUDA evidence")
    starts = folder/"held/starts.json"
    if (data["challengerHash"].lower() != digest(folder/f"{a}.net") or
            data["defenderHash"].lower() != digest(folder/f"{b}.net") or
            data["startsHash"].lower() != digest(starts) or data["visits"] != visits):
        raise ValueError("model, openings or budget changed")
    scores = data["scores"]
    if (len(scores) != 2*len(read(starts)["starts"]) or not set(scores) <= {0,1,2,3} or
            data["totals"] != [scores.count(i) for i in range(4)]):
        raise ValueError("incomplete paired games")
    if (data.get("pairedRandom") and data["challengerHash"] == data["defenderHash"]
            and not data.get("compareReplies", False)):
        verify_mirror(scores)
    return data


def verify_mirror(scores):
    """Identical weights must reproduce the same game from opposite seats."""
    reverse = (1, 0, 2, 3)
    for i in range(0, len(scores), 2):
        if reverse[scores[i]] != scores[i+1]:
            raise ValueError(f"non-symmetric same-model replay at pair {i//2}")


def arena(folder, a, b, visits=64):
    if not 1 <= visits <= 4096:
        raise ValueError("expected 1..4096 visits")
    subprocess.run(["dotnet", build(), LAB, "--simulate", "--zero", "all-arena",
                    folder, a, b, str(visits)], check=True)
    return validate(folder, a, b, visits)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("starts", type=Path, help="held/starts.json")
    parser.add_argument("challenger", type=Path)
    parser.add_argument("defender", type=Path)
    parser.add_argument("output", type=Path, help="new result directory")
    parser.add_argument("--visits", type=int, default=64)
    parser.add_argument("--reference", type=Path, help="archived scores on the same starts and budget")
    args = parser.parse_args()
    if args.reference:
        ref = read(args.reference)
        if (ref["visits"] != args.visits or ref["challengerHash"].lower() != digest(args.challenger)
                or ref["defenderHash"].lower() != digest(args.defender)
                or digest(args.reference.parent/"held/starts.json") != digest(args.starts)):
            raise ValueError("incompatible reference series")
    folder = args.output
    folder.mkdir(parents=True, exist_ok=False)
    (folder/"held").mkdir()
    shutil.copyfile(args.starts, folder/"held/starts.json")
    shutil.copyfile(args.challenger, folder/"challenger.net")
    shutil.copyfile(args.defender, folder/"defender.net")
    data = arena(folder, "challenger", "defender", args.visits)
    if args.reference:
        if ref.get("pairedRandom") != data.get("pairedRandom"):
            raise ValueError("cannot replay a reference from a different RNG protocol")
        changes = [i for i,(a,b) in enumerate(zip(data["scores"],ref["scores"],strict=True)) if a!=b]
        if changes:
            raise ValueError(f"results differ at games {changes}")
        print("All paired outcomes match the reference.")


if __name__ == "__main__":
    main()

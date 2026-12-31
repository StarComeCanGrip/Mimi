"""Check split, pair symmetry, model outputs and saved trial results."""
import json
import statistics
from collections import Counter
from pathlib import Path

root = Path("artifacts/ZeroTrial")


def read(name):
    return json.loads((root / (name + ".json")).read_text(encoding="utf8"))


def lines(name):
    return [json.loads(line) for line in (root / (name + ".jsonl")).read_text(encoding="utf8").splitlines()]


for name in ("train0", "train1", "valid"):
    rows = read(name)["stats"]
    assert {r["Source"] for r in rows} == ({5} if name == "valid" else set(range(5)))
    assert all(r["Samples"] == 0 for r in rows if r["Outcome"] is None)
    print(name, len(rows), Counter(r["Outcome"] for r in rows), sum(r["Samples"] for r in rows))

for name in ("arena", "timed"):
    rows = read(name)["stats"]
    assert len(rows) % 2 == 0
    pairs = Counter()
    for a, b in zip(rows[::2], rows[1::2]):
        assert a["Source"] == b["Source"] == 6 and a["Step"] == b["Step"]
        assert a["Seed"] == b["Seed"] and a["NetworkSide"] == 1 and b["NetworkSide"] == -1
        x, y = a["Outcome"], b["Outcome"]
        pairs[None if None in (x, y) else x - y] += 1
    score = Counter(None if r["Outcome"] is None else r["Outcome"] * r["NetworkSide"] for r in rows)
    print(name, score, "pairs", pairs, "win fraction among decisive games", score[1] / (score[1] + score[-1]))
    if name == "timed":
        print("visit ratio", sum(r["PlainVisits"] for r in rows) / sum(r["GuidedVisits"] for r in rows))

review = lines("review")
assert len(review) == len({(r["source"], r["i"]) for r in review}) == 26
for row in review:
    for decision in [row["plain"], row["guided"]]:
        arms = decision["distribution"]
        assert sum(a["Visits"] for a in arms) == decision["visits"]
        assert decision["move"] in [a["move"] for a in arms if a["Visits"] == arms[0]["Visits"]]
print("review median ms", statistics.median(r["guided"]["ms"] for r in review))
print("changed against CUDA", sum(r["selected"] != r["guided"]["move"] for r in review))
print("mirror extra seeds", Counter(x["name"] for x in read("mirror")))
print("deep", Counter((x["step"], x["choice"]["name"]) for x in lines("deep")))
for row in lines("continuations"):
    assert row["outcomes"].count(1) == row["wins"] and row["outcomes"].count(-1) == row["losses"]
    print(row["step"], row["neural"], row["name"], row["wins"], row["losses"])
print("R5", Counter((row["roll"], row["ko"]) for row in lines("turn5") if row["a"] == 3278))

"""Select an offline challenger by complete game results. Never change live settings."""
import argparse
from collections import Counter
import json
from pathlib import Path


def compare(folder, models, prefixes):
    def read(name):
        return json.loads((folder / (name + ".json")).read_text(encoding="utf8"))

    results = {model: {} for model in models}
    for prefix in prefixes:
        reference = None
        for model in models:
            if not (folder / (model + ".net")).is_file():
                raise FileNotFoundError(model)
            name = prefix + model
            batch = read(name)
            games = batch["stats"]
            teams = read(name + ".builds")
            seats = [(g["Source"], g["Step"], g["Seed"], g["NetworkSide"]) for g in games]
            if not games or len(games) != len(teams) or len(games) % 2:
                raise ValueError(f"incomplete series: {name}")
            settings = (batch["visits"], batch["milliseconds"], seats, teams)
            if reference is None:
                reference = settings
            if settings != reference:
                raise ValueError("different teams, budgets or seeds")
            outcomes = Counter()
            for i in range(0, len(seats), 2):
                a, b = seats[i:i+2]
                if a[:3] != b[:3] or (a[-1], b[-1]) != (1, -1) or teams[i] != teams[i+1]:
                    raise ValueError("seats not paired")
                left, right = divmod(-a[1], 10)
                if not (1 <= left <= 6 and 1 <= right <= 6 and (right-left) % 6 == 1):
                    raise ValueError("playoff must use validation starts only")
                for game in games[i:i+2]:
                    result = game["Outcome"]
                    outcomes[None if result is None else result * game["NetworkSide"]] += 1
            results[model][prefix] = dict(wins=outcomes[1], losses=outcomes[-1], draws=outcomes[0],
                                          undecided=outcomes[None], games=len(games))
    # Equal weight for each competition. Unfinished games receive no win credit.
    def score(model):
        return sum((g["wins"] + .5*g["draws"])/g["games"] for g in results[model].values()) / len(prefixes)

    best = max(models, key=score)
    return dict(challenger=best, scores={m: score(m) for m in models}, results=results,
                validationPassed=all(g["wins"] > g["losses"] + g["undecided"] for g in results[best].values()))


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("models", nargs="+")
    parser.add_argument("--folder", type=Path, default=Path("artifacts/ZeroTrial/ladder10"))
    parser.add_argument("--prefixes", nargs="+", default=["league_valid_", "valid_"])
    args = parser.parse_args()
    result = compare(args.folder, args.models, args.prefixes)
    text = json.dumps(result, indent=2)
    (args.folder / "playoff.json").write_text(text, encoding="utf8")
    print(text)

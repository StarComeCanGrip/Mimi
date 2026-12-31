"""Allow a single controlled loadout change only inside a training pair."""


def independent_starts(meta, *, training=False):
    pairs = meta.get("pairedWith", {})
    if not pairs:
        return meta["starts"]
    if not training or not meta.get("ordinaryOnly") or meta.get("backend") != "cuda":
        raise ValueError("loadout pairs are only allowed within CUDA training")
    originals = []
    matched = 0
    for index, game in enumerate(meta["starts"]):
        if game["i"] != index:
            raise ValueError("unexpected paired game index")
        if str(index) not in pairs:
            originals.append(game)
            continue
        parent = pairs[str(index)]
        if type(parent) is not int or parent != index-1 or parent < 0 or str(parent) in pairs:
            raise ValueError("invalid or chained loadout pair")
        base = meta["starts"][parent]
        before, after = base["a"] + base["b"], game["a"] + game["b"]
        if (any(len(row[side]) != 6 for row in (base, game) for side in ("a", "b"))
                or base["seed"] != game["seed"]
                or [p["Id"] for p in before] != [p["Id"] for p in after]
                or sum((p["Talent"], p["Moves"]) != (q["Talent"], q["Moves"])
                       for p, q in zip(before, after)) != 1):
            raise ValueError("expected one changed loadout with identical seats and seed")
        matched += 1
    if matched != len(pairs):
        raise ValueError("unknown paired game")
    return originals

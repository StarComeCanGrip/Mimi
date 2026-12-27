"""Export Mimi's skill catalog with optional, user-supplied skill analyses."""

import argparse
import json
import sys
from pathlib import Path


DEFAULT_CATALOG = (
    Path(__file__).resolve().parents[2] / "content/protocol/combat/data/spirit_skills.json"
)


def read_json(path: Path):
    with path.open(encoding="utf-8-sig") as source:
        return json.load(source)


def read_analyses(path: Path) -> dict[int, dict]:
    data = read_json(path)
    if not isinstance(data, dict):
        raise ValueError("Analysis file must be a JSON object keyed by skill ID.")

    analyses = {}
    for key, entry in data.items():
        if not key.isascii() or not key.isdecimal() or int(key) <= 0:
            raise ValueError(f"Invalid skill ID: {key!r}")
        skill_id = int(key)
        if skill_id in analyses:
            raise ValueError(f"Duplicate skill ID: {skill_id}")
        if not isinstance(entry, dict) or not all(
            isinstance(entry.get(field), str) and entry[field].strip()
            for field in ("analysis", "source")
        ):
            raise ValueError(f"Skill {skill_id} needs nonempty analysis and source strings.")
        analyses[skill_id] = entry
    return analyses


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--catalog", type=Path, default=DEFAULT_CATALOG)
    parser.add_argument("--analysis", type=Path, help="Local JSON keyed by skill ID")
    parser.add_argument("--output", type=Path, required=True, help="New UTF-8 JSON file")
    args = parser.parse_args()

    try:
        catalog = read_json(args.catalog)
        if not isinstance(catalog, list) or not all(
            isinstance(row, dict) and type(row.get("id")) is int for row in catalog
        ):
            raise ValueError("Catalog must be an array of objects with integer IDs.")
        analyses = read_analyses(args.analysis) if args.analysis else {}
        skill_ids = {row["id"] for row in catalog}
        matched = skill_ids.intersection(analyses)
        result = {
            "catalogRows": len(catalog),
            "uniqueSkillIds": len(skill_ids),
            "skillsWithAnalysis": len(matched),
            "skillsWithoutAnalysis": len(skill_ids - matched),
            "unmatchedAnalysisIds": sorted(analyses.keys() - skill_ids),
            "skills": [
                {**row, "detailedAnalysis": analyses.get(row["id"])} for row in catalog
            ],
        }
        payload = json.dumps(result, ensure_ascii=False, indent=2)
        with args.output.open("x", encoding="utf-8") as output:
            output.write(payload + "\n")
    except (OSError, ValueError) as error:
        parser.exit(1, f"{error}\n")

    print(
        f"Exported {len(skill_ids)} unique skill IDs, including {len(matched)} with analysis.",
        file=sys.stderr,
    )


if __name__ == "__main__":
    main()

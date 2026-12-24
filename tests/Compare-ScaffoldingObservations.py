"""Compare behavior reports, accounting only for audited unused-member removals."""
import json
from pathlib import Path
import re
import sys

before_path, after_path, manifest_path, report_path = map(Path, sys.argv[1:])
before = json.loads(before_path.read_text(encoding="utf-8"))
after = json.loads(after_path.read_text(encoding="utf-8"))
manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
removed = {}
for file in manifest["files"]:
    for group in file["groups"]:
        entry = removed.setdefault(group["metadataType"], {"fields": set(), "methods": set()})
        entry["fields"].add(group["field"])
        entry["methods"].update(group["methods"])

removed_snapshot_fields = []
for result in before["results"]:
    if "snapshot" not in result:
        continue
    for name in removed.get(result["snapshot"], {}).get("fields", []):
        if name in result["values"]:
            assert result["values"][name] is None, (result["snapshot"], name)
            del result["values"][name]
            removed_snapshot_fields.append(result["snapshot"] + "::" + name)
removed_contract_members = []
for type_name, contract in before["contracts"].items():
    for kind in ("fields", "methods"):
        for name in removed.get(type_name, {}).get(kind, []):
            pattern = r" " + re.escape(name) + (r"\(" if kind == "methods" else r"$")
            matched = [item for item in contract[kind] if re.search(pattern, item)]
            for item in matched:
                contract[kind].remove(item)
                removed_contract_members.append(type_name + "::" + item)

assert before == after, "Unexpected behavior or contract difference remains."
report = {
    "passed": True,
    "observationsMatched": before["observations"],
    "typeContractsMatched": len(before["contracts"]),
    "approvedNullSnapshotFieldsRemoved": removed_snapshot_fields,
    "approvedContractMembersRemoved": removed_contract_members,
}
report_path.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
print(f"PASS: {before['observations']} observations, {len(before['contracts'])} contracts; only audited unused members excluded.")

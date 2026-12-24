"""Compare extracted original/restored routine bodies, without a game connection."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import subprocess

parser = argparse.ArgumentParser()
parser.add_argument('original', type=Path)
parser.add_argument('restored', type=Path)
parser.add_argument('stage', type=Path)
parser.add_argument('report', type=Path)
parser.add_argument('--names', type=Path)
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
results = []
provenance = {}
for label, source, name in [('original', args.original, 'A4RaVOMZtk'), ('restored', args.restored, 'RunBattleRoutineAsync')]:
    text = source.read_text(encoding='utf-8-sig')
    pattern = (r'(?m)^(?:(?:\t| {4})\[[^\n]*\]\n)*(?:\t| {4})private (?:async )?Task '
               + name + r'\([^\n]*\)\s*\n(?:\t| {4})\{.*?\n(?:\t| {4})}')
    match = re.search(pattern, text, re.S)
    if not match:
        raise ValueError(f'Missing method: {label}')
    members = [match[0]]
    if label == 'original':
        for type_name in ['RunRoutineStateMachine', 'CallbackScope457_0', 'CallbackScope457_1']:
            match = re.search(r'(?m)^(?:\t\[[^\n]*\]\n)*\tprivate (?:sealed )?(?:class|struct) '
                              + type_name + r'\b.*?\n\t}', text, re.S)
            if not match:
                raise ValueError('Missing type: ' + type_name)
            members.append(match[0])
    folder = args.stage.resolve() / label
    folder.mkdir(parents=True, exist_ok=True)
    (folder / 'Fixture.csproj').write_text('''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>
<OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><LangVersion>12</LangVersion>
<ImplicitUsings>enable</ImplicitUsings><Nullable>annotations</Nullable><UseSharedCompilation>false</UseSharedCompilation>
</PropertyGroup></Project>''', encoding='utf-8')
    fixture = (root / 'tests/BattleRoutineRestoration/BoundaryFixture.cs').read_text(encoding='utf-8-sig')
    fixture = fixture.replace('InvokeRoutineEntry', name)
    if label == 'restored' and args.names:
        names = json.loads(args.names.read_text(encoding='utf-8-sig'))
        fixture = re.sub(r'\b(?:' + '|'.join(map(re.escape, names)) + r')\b', lambda m: names[m[0]], fixture)
    (folder / 'BoundaryFixture.cs').write_text(fixture, encoding='utf-8')
    extracted = ('using System.Diagnostics;\nusing System.Runtime.CompilerServices;\nusing System.Runtime.InteropServices;\n'
                 'using System.Runtime.ExceptionServices;\nnamespace MxClient.UI;\n'
                 'internal partial class GameForm\n{\n' + '\n\n'.join(members) + '\n}\n')
    (folder / 'Extracted.cs').write_text(extracted, encoding='utf-8')
    output = folder / 'observations.json'
    run = subprocess.run(['dotnet', 'run', '--project', str(folder / 'Fixture.csproj'), '-c', 'Debug', '--', str(output)],
                         cwd=root, capture_output=True, text=True, encoding='utf-8', errors='replace', timeout=180)
    (folder / 'run.log').write_text(run.stdout + run.stderr, encoding='utf-8')
    if run.returncode:
        print((run.stdout + run.stderr)[-10000:])
        raise RuntimeError(f'{label} fixture failed')
    results.append(json.loads(output.read_text(encoding='utf-8-sig')))
    provenance[label] = {'file': str(source), 'sha256': hashlib.sha256(source.read_bytes()).hexdigest(),
                         'extractedSha256': hashlib.sha256(extracted.encode()).hexdigest()}
if len(results[0]) != len(results[1]):
    raise RuntimeError('Scenario inventory differs')
differences = [{'index': i, 'before': a, 'after': b} for i, (a, b) in enumerate(zip(*results)) if a != b]
report = {'passed': not differences, 'scenarios': len(results[0]), 'provenance': provenance,
          'scope': 'Exact production method bodies at controlled dependencies, including synchronous/deferred awaits, failures and identity changes. No live game or UI timing.',
          'differences': differences}
args.report.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({k: v for k, v in report.items() if k != 'differences'}, ensure_ascii=False))
if differences:
    raise RuntimeError(f'{len(differences)} observations differ; inspect {args.report}')

"""Compare actual old/new method bodies at controlled UI/disk/service boundaries."""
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
parser.add_argument('--names', type=Path, action='append', default=[], help='Old-to-readable mapping; repeat for successive restoration batches')
parser.add_argument('--profile', choices=['window', 'loading-core', 'login-init'], default='window')
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
renames = {}
for mapping_file in args.names:
    for old_name, new_name in json.loads(mapping_file.read_text(encoding='utf-8-sig')).items():
        if old_name in renames and renames[old_name] != new_name:
            raise ValueError('Conflicting identifier mapping: ' + old_name)
        renames[old_name] = new_name
names = ['pyi7UsF0HM', 'rDM7m3BlcT', 'BbxnJKHWDh', 'IoZ3grrFQW', 'eLUV3KwUS2',
         'ru3l5gOuuL', 'sFJlqW99MU', 'X2GlzjPG9s', 'H74Wsm5pNL', 'oTpWT7LVPw',
         'E85q8xd6qH', 'sOv3zUc8xd', 'BjEIiQgqAm']
support = ['CallbackScope314_0', 'CallbackScope560_0', 'CallbackScope1148_0', 'CallbackScope712_0']
fixture_file = root / 'tests/AsyncMethodRestoration/BoundaryFixture.cs'
if args.profile == 'loading-core':
    names = ['LQ77tQNuXQ', 'R1SlI7flO4']
    support = ['CallbackScope246_0', 'CallbackScope246_1']
    fixture_file = root / 'tests/LoadingRestoration/BoundaryFixture.cs'
elif args.profile == 'login-init':
    names = ['rgiIMZbOM8']
    support = ['CallbackScope806_0', 'CallbackScope806_1', 'CallbackScope806_2']
    fixture_file = root / 'tests/LoginInitializationRestoration/BoundaryFixture.cs'
results = []
for label, source in [('original', args.original), ('restored', args.restored)]:
    source_files = sorted(source.glob('GameForm*.cs')) if source.is_dir() else [source]
    text = '\n'.join(p.read_text(encoding='utf-8-sig') for p in source_files)
    members = []
    machines = []
    for old_name in names:
        name = renames.get(old_name, old_name) if label == 'restored' else old_name
        match = re.search(r'(?m)^(?:(?:\t| {4})\[[^\n]*\]\n)*(?:\t| {4})(?:private|internal) (?:async )?[^\n]*\b'
                          + re.escape(name) + r'\([^\n]*\)\s*\n(?:\t| {4})\{.*?\n(?:\t| {4})}', text, re.S)
        if not match:
            raise RuntimeError(f'Missing exact member: {label} {name}')
        members.append(match.group(0))
        machine = re.search(r'AsyncStateMachine\(typeof\((\w+)\)\)', match.group(0))
        if machine:
            machines.append(machine.group(1))
    for name in machines + support:
        match = re.search(r'(?m)^(?:(?:\t| {4})\[[^\n]*\]\n)*(?:\t| {4})private (?:sealed )?(?:class|struct) '
                          + re.escape(name) + r'\b.*?\n(?:\t| {4})}', text, re.S)
        if not match and label == 'restored' and name in support:
            continue
        if not match:
            raise RuntimeError(f'Missing support type: {name}')
        members.append(match.group(0))
    folder = args.stage / label
    folder.mkdir(parents=True, exist_ok=True)
    (folder / 'Fixture.csproj').write_text('''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>
<OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><LangVersion>12</LangVersion>
<ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><UseSharedCompilation>false</UseSharedCompilation>
</PropertyGroup></Project>''', encoding='utf-8')
    fixture = fixture_file.read_text(encoding='utf-8-sig')
    if label == 'restored' and renames:
        fixture = re.sub(r'\b(?:' + '|'.join(map(re.escape, renames)) + r')\b', lambda m: renames[m[0]], fixture)
    (folder / 'BoundaryFixture.cs').write_text(fixture, encoding='utf-8')
    (folder / 'Extracted.cs').write_text('using System.Diagnostics;\nusing System.Runtime.CompilerServices;\n'
        'using System.Runtime.InteropServices;\nusing System.Text;\nusing System.Net.Sockets;\n'
        'using System.Xml;\nnamespace MxClient.UI;\ninternal partial class GameForm\n{\n'
        + '\n\n'.join(members) + '\n}\n', encoding='utf-8')
    output = folder.resolve() / 'observations.json'
    command = ['dotnet', 'run', '--project', str(folder / 'Fixture.csproj'), '-c', 'Release', '--', str(output)]
    run = subprocess.run(command, cwd=root, capture_output=True, text=True, encoding='utf-8', errors='replace', timeout=120)
    (folder / 'run.log').write_text(run.stdout + run.stderr, encoding='utf-8')
    if run.returncode:
        print('\n'.join(line for line in (run.stdout + run.stderr).splitlines() if 'error' in line.lower())[:5000])
        raise RuntimeError(f'{label} fixture failed; see {folder / "run.log"}')
    observations = json.loads(output.read_text(encoding='utf-8-sig'))
    for item in observations:
        if args.profile != 'window':
            if item['error'] == 'System.TimeoutException':
                raise RuntimeError(f'Loading scenario timed out: {label} {item}')
            if item['normalSuccess'] and item['error'] is not None:
                raise RuntimeError(f'Loading success path failed: {label} {item}')
            if item['normalSuccess'] and item['boundaryCalls'] == 0:
                raise RuntimeError(f'Loading scenario skipped all dependencies: {label} {item}')
            if item['normalSuccess'] and item['delayed'] and not item['suspensions']:
                raise RuntimeError(f'Loading scenario did not suspend: {label} {item}')
            if item['injectedBoundary'] and not item['injectionApplied']:
                raise RuntimeError(f'Specified injection was never exercised: {label} {item}')
            continue
        if item['Variant'] == 'normal':
            if item['boundaryCalls'] == 0:
                raise RuntimeError(f'Method never reached its dependency: {label} {item}')
            if item['Outcome'] == 'success' and item['error'] is not None:
                raise RuntimeError(f'Success path failed: {label} {item}')
            if item['Delayed'] and item['pending'] is None:
                raise RuntimeError(f'Delayed path never suspended: {label} {item}')
        if any(t.startswith('closed-after-task:') for t in item['trace']):
            raise RuntimeError(f'Event handler leaked: {label} {item}')
    results.append(observations)
if len(results[0]) != len(results[1]):
    raise RuntimeError('Scenario inventory changed')
differences = [{'index': i, 'before': a, 'after': b}
               for i, (a, b) in enumerate(zip(*results)) if a != b]
restored_files = sorted(args.restored.glob('GameForm*.cs')) if args.restored.is_dir() else [args.restored]
report = {'passed': not differences, 'profile': args.profile, 'methods': len(names), 'scenarios': len(results[0]),
          'originalSha256': hashlib.sha256(args.original.read_bytes()).hexdigest(),
          'restoredFiles': [{'file': p.name, 'sha256': hashlib.sha256(p.read_bytes()).hexdigest()} for p in restored_files],
          'scope': 'Extracted production method bodies; controlled UI/disk/service boundaries, no live game or real UI timing.',
          'differences': differences}
args.report.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({k: v for k, v in report.items() if k != 'differences'}, ensure_ascii=False))
if differences:
    raise RuntimeError(f'{len(differences)} method observations differ; see {args.report}')
